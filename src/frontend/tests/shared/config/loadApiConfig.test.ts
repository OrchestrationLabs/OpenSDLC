import { readFileSync } from 'node:fs';
import { expect, test } from 'vitest';
import {
  API_BASE_URL_SETTING,
  DEFAULT_API_BASE_URL,
  RUNTIME_CONFIG_PATH,
} from '../../../src/shared/config/configSettings';
import { loadApiConfig } from '../../../src/shared/config/loadApiConfig';
import { fetchAnswering, fetchFailing } from '../../support/fakeFetch';

const SHIPPED_CONFIG = readFileSync(
  new URL(`../../../public${RUNTIME_CONFIG_PATH}`, import.meta.url),
  'utf8',
);

function configWith(baseUrl: string) {
  return JSON.stringify({ [API_BASE_URL_SETTING]: baseUrl });
}

test.each([
  ['the shipped file', SHIPPED_CONFIG, DEFAULT_API_BASE_URL],
  ['a file with another address', configWith('https://api.test'), 'https://api.test'],
])('reads the base URL from %s', async (_case, body, baseUrl) => {
  const fetch = fetchAnswering(200, body);

  await expect(loadApiConfig(fetch)).resolves.toEqual({ baseUrl });
  expect(fetch).toHaveBeenCalledWith(RUNTIME_CONFIG_PATH, expect.anything());
});

test.each([
  ['the file is missing', fetchAnswering(404, SHIPPED_CONFIG)],
  ['a page is served in place of the file', fetchAnswering(200, '<html></html>')],
  ['the file holds no settings', fetchAnswering(200, 'null')],
  ['the address is missing', fetchAnswering(200, '{}')],
  ['the address is not valid', fetchAnswering(200, configWith('localhost:5000'))],
  ['the request fails', fetchFailing()],
])('returns no config when %s', async (_case, fetch) => {
  await expect(loadApiConfig(fetch)).resolves.toBeUndefined();
});
