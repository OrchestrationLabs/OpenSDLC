import { afterEach, expect, test, vi } from 'vitest';
import { createApiClients } from '../../src/app/createApiClients';
import { API_CLIENT_VARIABLE, DEFAULT_API_BASE_URL } from '../../src/shared/config/configSettings';

afterEach(() => {
  vi.unstubAllEnvs();
});

test.each([
  ['is missing', undefined, 'http'],
  ['is unknown', 'mock', 'http'],
  ['differs in case', 'STUB', 'http'],
  ['selects HTTP', 'http', 'http'],
  ['selects the stub', 'stub', 'stub'],
])('chooses the clients when the variable %s', (_case, value, expected) => {
  vi.stubEnv(API_CLIENT_VARIABLE, value);

  expect(createApiClients({ baseUrl: DEFAULT_API_BASE_URL }).health.mode).toBe(expected);
});
