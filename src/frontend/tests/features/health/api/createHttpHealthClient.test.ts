import { expect, test } from 'vitest';
import {
  CONNECTED,
  createHttpHealthClient,
  HEALTH_OK_STATUS,
  HEALTH_PATH,
  HEALTHY_STATUS,
  unavailable,
} from '../../../../src/features/health/api';
import {
  fetchAnswering,
  fetchFailing,
  fetchHanging,
  fetchStallingBody,
} from '../../../support/fakeFetch';

const BASE_URL = 'http://api.test';
const HEALTHY_BODY = JSON.stringify({ status: HEALTHY_STATUS });
const SHORT_TIMEOUT_MS = 10;

function check(fetch: typeof globalThis.fetch, signal = new AbortController().signal) {
  const client = createHttpHealthClient({ baseUrl: BASE_URL, fetch, timeoutMs: SHORT_TIMEOUT_MS });
  return client.check(signal);
}

test('reports connected when the API answers OK with a healthy body', async () => {
  const fetch = fetchAnswering(HEALTH_OK_STATUS, HEALTHY_BODY);

  await expect(check(fetch)).resolves.toEqual(CONNECTED);
  expect(fetch).toHaveBeenCalledWith(`${BASE_URL}${HEALTH_PATH}`, expect.anything());
});

test.each([
  ['a server error', 503, HEALTHY_BODY],
  ['a missing endpoint', 404, HEALTHY_BODY],
  ['another status value', HEALTH_OK_STATUS, '{"status":"degraded"}'],
  ['a body that is not JSON', HEALTH_OK_STATUS, '<html></html>'],
  ['an empty body', HEALTH_OK_STATUS, ''],
  ['a JSON body without a status', HEALTH_OK_STATUS, 'null'],
])('reports an unexpected response for %s', async (_case, status, body) => {
  const result = await check(fetchAnswering(status, body));

  expect(result).toEqual(unavailable('unexpected-response'));
});

test('reports unreachable when the request fails', async () => {
  await expect(check(fetchFailing())).resolves.toEqual(unavailable('unreachable'));
});

test.each([
  ['does not answer', fetchHanging()],
  ['sends the headers but stalls the body', fetchStallingBody(HEALTH_OK_STATUS)],
])('reports a timeout when the API %s in time', async (_case, fetch) => {
  await expect(check(fetch)).resolves.toEqual(unavailable('timed-out'));
});

test.each([
  ['before the headers arrive', fetchHanging()],
  ['while the body is still arriving', fetchStallingBody(HEALTH_OK_STATUS)],
])('stops the request when the caller cancels %s', async (_case, fetch) => {
  const controller = new AbortController();
  const result = check(fetch, controller.signal);
  await Promise.resolve();

  controller.abort();

  await expect(result).resolves.toEqual(unavailable('unreachable'));
});
