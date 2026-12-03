\connect db_cuentas

ALTER TABLE clientes_replica
    ADD COLUMN IF NOT EXISTS estado BOOLEAN NOT NULL DEFAULT TRUE;

ALTER TABLE clientes_replica
    ALTER COLUMN identificacion DROP NOT NULL,
    ALTER COLUMN direccion DROP NOT NULL,
    ALTER COLUMN telefono DROP NOT NULL;

CREATE TABLE IF NOT EXISTS eventos_procesados (
    event_id UUID PRIMARY KEY,
    occurred_on TIMESTAMPTZ NOT NULL,
    processed_on TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
