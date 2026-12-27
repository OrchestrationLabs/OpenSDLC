import { expect, test } from 'vitest';
import {
  API_BASE_URL_VARIABLE,
  API_CLIENT_VARIABLE,
  DEFAULT_API_BASE_URL,
  DEFAULT_API_CLIENT_MODE,
} from '../../../src/shared/config/apiDefaults';
import { readApiConfig } from '../../../src/shared/config/readApiConfig';

test.each([
  ['is missing', undefined, DEFAULT_API_BASE_URL],
  ['is blank', '  ', DEFAULT_API_BASE_URL],
  ['is an absolute URL', 'http://localhost:5000', 'http://localhost:5000'],
  ['ends with slashes', 'http://localhost:5000//', 'http://localhost:5000'],
  ['is the origin root', '/', ''],
])('reads the base URL when the variable %s', (_case, value, expected) => {
  const config = readApiConfig({ [API_BASE_URL_VARIABLE]: value });

  expect(config.baseUrl).toBe(expected);
});

test.each([
  ['is missing', undefined, DEFAULT_API_CLIENT_MODE],
  ['is unknown', 'mock', DEFAULT_API_CLIENT_MODE],
  ['differs in case', 'STUB', DEFAULT_API_CLIENT_MODE],
  ['selects the stub', 'stub', 'stub'],
  ['selects HTTP', 'http', 'http'],
])('reads the client mode when the variable %s', (_case, value, expected) => {
  const config = readApiConfig({ [API_CLIENT_VARIABLE]: value });

  expect(config.clientMode).toBe(expected);
});
