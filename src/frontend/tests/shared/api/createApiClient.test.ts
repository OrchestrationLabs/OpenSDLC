import { expect, test } from 'vitest';
import {
  createApiClient,
  failed,
  NOT_FOUND_STATUS,
  ok,
  PROBLEM_TYPE,
} from '../../../src/shared/api';
import {
  fetchAnswering,
  fetchFailing,
  fetchHanging,
  fetchStallingBody,
} from '../../support/fakeFetch';

const BASE_URL = 'http://api.test';
const SHORT_TIMEOUT_MS = 10;

function clientWith(fetch: typeof globalThis.fetch) {
  return createApiClient({ baseUrl: BASE_URL, fetch, timeoutMs: SHORT_TIMEOUT_MS });
}

test('reads JSON from the base address', async () => {
  const fetch = fetchAnswering(200, '{"id":1}');

  await expect(clientWith(fetch).get('/things')).resolves.toEqual(ok({ id: 1 }));
  expect(fetch).toHaveBeenCalledWith(`${BASE_URL}/things`, expect.anything());
});

test('posts a body as JSON', async () => {
  const fetch = fetchAnswering(200, '{}');

  await clientWith(fetch).post('/things', { name: 'one' });

  const init = fetch.mock.calls[0]?.[1];
  expect(init).toMatchObject({ method: 'POST', body: '{"name":"one"}' });
  expect(new Headers(init?.headers).get('Content-Type')).toBe('application/json');
});

test.each([
  ['a field error', 400, '{"errors":{"text":["Write more."]}}', 'Write more.'],
  ['a detail', 409, '{"detail":"Already answered."}', 'Already answered.'],
  ['a server refusal', 503, '{"detail":"No more runs."}', 'No more runs.'],
])('passes on the explanation of %s', async (_case, status, body, detail) => {
  const result = await clientWith(fetchAnswering(status, body, PROBLEM_TYPE)).get('/things');

  expect(result).toEqual(failed('refused', detail));
});

test.each([
  ['a missing thing', fetchAnswering(NOT_FOUND_STATUS, ''), 'not-found'],
  ['a server error', fetchAnswering(500, 'oops', 'text/plain'), 'unexpected-response'],
  ['a body that is not JSON', fetchAnswering(200, '<html></html>'), 'unexpected-response'],
  ['an empty body', fetchAnswering(200, ''), 'unexpected-response'],
  ['a request that fails', fetchFailing(), 'unreachable'],
  ['no answer in time', fetchHanging(), 'timed-out'],
  ['a body that stalls', fetchStallingBody(200), 'timed-out'],
] as const)('reports %s', async (_case, fetch, reason) => {
  await expect(clientWith(fetch).get('/things')).resolves.toEqual(failed(reason));
});

test.each([
  ['before the headers arrive', fetchHanging()],
  ['while the body is still arriving', fetchStallingBody(200)],
])('stops the request when the caller cancels %s', async (_case, fetch) => {
  const controller = new AbortController();
  const result = clientWith(fetch).get('/things', controller.signal);
  await Promise.resolve();

  controller.abort();

  await expect(result).resolves.toEqual(failed('unreachable'));
});
