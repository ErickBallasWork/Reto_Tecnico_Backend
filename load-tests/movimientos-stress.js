import http from 'k6/http';
import { check, sleep } from 'k6';
import { Counter } from 'k6/metrics';

const unexpectedMovementResponses = new Counter('unexpected_movement_responses');
const cuentasUrl = (__ENV.K6_BASE_URL || 'http://host.docker.internal:5002').replace(/\/$/, '');
const clienteId = Number(__ENV.K6_CLIENTE_ID || '1');

http.setResponseCallback(http.expectedStatuses(200, 201, 204, 400));

export const options = {
  discardResponseBodies: true,
  vus: 20,
  duration: '30s',
  thresholds: {
    http_req_duration: ['p(95)<300'],
    http_req_failed: ['rate<0.01'],
    checks: ['rate>0.99'],
    unexpected_movement_responses: ['count==0'],
  },
};

export function setup() {
  const numeroCuenta = `K6-${Date.now()}`;
  const response = http.post(
    `${cuentasUrl}/api/cuentas`,
    JSON.stringify({
      numeroCuenta,
      tipoCuenta: 'Ahorro',
      saldoInicial: 100,
      clienteId,
      estado: true,
    }),
    {
      headers: { 'Content-Type': 'application/json' },
      responseType: 'text',
      tags: { name: 'setup create account' },
    },
  );

  const created = check(response, {
    'stress account created': (res) => res.status === 201,
  });
  if (!created) {
    throw new Error(`Could not create stress account: HTTP ${response.status}`);
  }

  const account = JSON.parse(response.body);
  return {
    accountId: account.id,
    clienteId,
    movementDate: new Date().toISOString(),
    reportDate: new Date().toISOString().slice(0, 10),
  };
}

export default function (data) {
  const accountsResponse = http.get(`${cuentasUrl}/api/cuentas`, {
    tags: { name: 'GET /api/cuentas' },
  });
  check(accountsResponse, {
    'accounts query returns 200': (response) => response.status === 200,
  });

  const reportResponse = http.get(
    `${cuentasUrl}/api/reportes?fecha=${data.reportDate},${data.reportDate}&clienteId=${data.clienteId}`,
    { tags: { name: 'GET /api/reportes' } },
  );
  check(reportResponse, {
    'report query returns 200': (response) => response.status === 200,
  });

  const movementResponse = http.post(
    `${cuentasUrl}/api/movimientos`,
    JSON.stringify({
      cuentaId: data.accountId,
      tipoMovimiento: 'Retiro',
      valor: -75,
      fecha: data.movementDate,
    }),
    {
      headers: { 'Content-Type': 'application/json' },
      responseType: 'text',
      tags: { name: 'POST /api/movimientos concurrent withdrawal' },
    },
  );

  const validMovementResponse = check(movementResponse, {
    'withdrawal succeeds or returns the expected insufficient-balance error': (response) => {
      if (response.status === 201) {
        return Number(JSON.parse(response.body).saldo) >= 0;
      }

      if (response.status === 400) {
        return JSON.parse(response.body).detail === 'Saldo no disponible';
      }

      return false;
    },
  });
  if (!validMovementResponse) {
    unexpectedMovementResponses.add(1);
  }

  sleep(0.1);
}

export function teardown(data) {
  const accountResponse = http.get(`${cuentasUrl}/api/cuentas/${data.accountId}`, {
    responseType: 'text',
    tags: { name: 'teardown verify account balance' },
  });
  const balanceIsNonNegative = check(accountResponse, {
    'account balance remains non-negative after concurrent withdrawals': (response) =>
      response.status === 200 && Number(JSON.parse(response.body).saldoActual) >= 0,
  });
  if (!balanceIsNonNegative) {
    unexpectedMovementResponses.add(1);
  }

  const deleteResponse = http.del(`${cuentasUrl}/api/cuentas/${data.accountId}`, null, {
    responseType: 'text',
    tags: { name: 'teardown delete stress account' },
  });
  check(deleteResponse, {
    'stress account is cleaned up': (response) => response.status === 204,
  });
}
