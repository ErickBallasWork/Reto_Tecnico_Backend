# Reto Técnico - Microservicios

Implementación de servicios REST para clientes, cuentas, movimientos y estados de cuenta, basada en .NET 10, PostgreSQL y RabbitMQ.

## Arquitectura

```text
                      +------------------------+
                      | Postman / Grafana k6   |
                      +-----------+------------+
                                  | HTTP
                 +----------------+----------------+
                 |                                 |
       +---------v---------+             +---------v---------+
       | ms-clientes API   |             | ms-cuentas API    |
       +---------+---------+             +----+----------+---+
                 |                            |          |
       +---------v---------+       +----------v--+  +----v-------------+
       | Clientes          |--->   | RabbitMQ    |  | Cuentas          |
       | Application       | events| clientes.   |  | Application      |
       | Domain            |       | events      |  | Domain           |
       | Infrastructure    |       +-------------+  | Infrastructure   |
       +---------+---------+                        +----+-------------+
                 |                                       |
                 +------------------+--------------------+
                                    |
                         +----------v-----------+
                         | PostgreSQL 17        |
                         | db_clientes          |
                         | db_cuentas           |
                         +----------------------+
```

Cada microservicio separa `Domain`, `Application`, `Infrastructure` y `Api`. Los contratos de eventos compartidos están en `src/BuildingBlocks/Contracts`.

## Decisiones técnicas

- **Clean Architecture:** el dominio contiene las reglas financieras y de identidad; Application coordina casos de uso; Infrastructure implementa persistencia y mensajería; Api expone minimal APIs y `ProblemDetails`.
- **Herencia TPT:** `Persona` y `Cliente` se persisten en las tablas `personas` y `clientes`, con índices únicos para identificación e identificador de cliente.
- **Eventos RabbitMQ:** `ms-clientes` publica eventos en el exchange durable `clientes.events`. `ms-cuentas` actualiza `clientes_replica` y registra `EventId` en `eventos_procesados` dentro de una transacción para procesar eventos idempotentemente.
- **Consistencia de movimientos:** el repositorio de cuentas usa una transacción y `SELECT ... FOR UPDATE` en PostgreSQL antes de calcular y guardar el saldo. No permite que un retiro deje el saldo negativo.
- **Optimización de contenedores:** PostgreSQL usa `postgres:17-alpine`, RabbitMQ usa `rabbitmq:4-management-alpine`, y los servicios usan imágenes .NET Alpine multi-stage. Compose limita memoria por contenedor y configura `DOTNET_GCHeapHardLimitPercent=65`.
- **Pruebas rápidas:** la prueba de integración usa `WebApplicationFactory` y SQLite en memoria; no necesita levantar Docker.

## Requisitos

- Docker Desktop con Docker Compose v2.
- .NET SDK 10 para compilar y ejecutar las pruebas desde el host.
- Postman para importar y ejecutar la colección.
- Docker para ejecutar k6 como contenedor.

## Levantar los servicios

Desde la raíz del repositorio:

```powershell
docker compose up --build -d
docker compose ps
```

Compose inicia PostgreSQL, RabbitMQ y ambos servicios. En un volumen PostgreSQL nuevo, `database/BaseDatos.sql` crea las dos bases de datos e inserta los datos iniciales.

Endpoints de disponibilidad:

- Clientes: <http://localhost:5001/health>
- Cuentas: <http://localhost:5002/health>
- RabbitMQ Management: <http://localhost:15672> (`reto` / `reto_local` por defecto)

Para detener los contenedores sin borrar la base de datos:

```powershell
docker compose down
```

El script SQL de inicialización no vuelve a ejecutarse sobre un volumen ya creado. Para reiniciar la base desde los datos iniciales, se puede borrar el volumen con `docker compose down -v`; esto **elimina permanentemente los datos guardados**.

## Pruebas automatizadas

Desde la raíz del repositorio:

```powershell
dotnet test .\RetoMicroservicios.sln
```

Las pruebas unitarias validan invariantes del dominio y las rutas HTTP mediante servicios sustitutos. La prueba F6 arranca `ms-cuentas` con `WebApplicationFactory`, procesa un evento de cliente y recorre creación de cuenta, depósito, retiro rechazado y reporte usando SQLite en memoria.

## Colección Postman

Importa [postman/RetoTecnicoMicroservicios.postman_collection.json](postman/RetoTecnicoMicroservicios.postman_collection.json) en Postman. Las variables de colección apuntan por defecto a:

- `urlClientes`: `http://localhost:5001`
- `urlCuentas`: `http://localhost:5002`

La colección cubre los endpoints CRUD de clientes, cuentas y movimientos, y valida estados HTTP y cuerpos JSON con `pm.test`. Ejecuta los elementos en orden con **Collection Runner**. Los casos financieros crean cuentas temporales para Jose Lema, Marianela Montalvo y Juan Osorio, prueban el error `"Saldo no disponible"`, consultan el reporte de febrero de 2022 y eliminan las cuentas temporales al final.

## Prueba de carga con Grafana k6

El script [load-tests/movimientos-stress.js](load-tests/movimientos-stress.js) ejecuta 20 VUs durante 30 segundos, consulta cuentas y reportes, y envía retiros concurrentes de `-75` a una cuenta temporal con saldo `100`. El primer retiro puede completarse; los siguientes deben responder con el error de saldo insuficiente. Al final consulta el saldo, comprueba que no sea negativo y elimina la cuenta de prueba.

Con los servicios arriba, ejecuta desde PowerShell:

```powershell
docker run --rm `
  --mount "type=bind,source=$($PWD.Path)\load-tests,target=/scripts,readonly" `
  -e K6_BASE_URL=http://host.docker.internal:5002 `
  -e K6_CLIENTE_ID=1 `
  grafana/k6 run /scripts/movimientos-stress.js
```

Desde Git Bash:

```bash
docker run --rm \
  -v "$PWD/load-tests:/scripts:ro" \
  -e K6_BASE_URL=http://host.docker.internal:5002 \
  -e K6_CLIENTE_ID=1 \
  grafana/k6 run /scripts/movimientos-stress.js
```

El script descarta cuerpos de respuesta por defecto y retiene solo los cuerpos pequeños necesarios para comprobar el resultado del movimiento y el saldo final. Los umbrales configurados son `p(95)<300 ms` para `http_req_duration` y una tasa de fallos HTTP inferior al `1 %`.
