import { expect, test, vi } from 'vitest';
import {
  createApiClient,
  CSRF_HEADER,
  failed,
  NO_CONTENT_STATUS,
  NOT_FOUND_STATUS,
  ok,
  PROBLEM_TYPE,
  SIGNED_OUT_STATUS,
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
  ['post', 'POST'],
  ['delete', 'DELETE'],
] as const)('sends the CSRF token with a %s', async (write, method) => {
  const fetch = fetchAnswering(200, '{}');
  const client = clientWith(fetch);
  client.setCsrfToken('token-1');

  await client[write]('/things', {});

  const init = fetch.mock.calls[0]?.[1];
  expect(init?.method).toBe(method);
  expect(new Headers(init?.headers).get(CSRF_HEADER)).toBe('token-1');
});

test('sends no CSRF token with a read', async () => {
  const fetch = fetchAnswering(200, '{}');
  const client = clientWith(fetch);
  client.setCsrfToken('token-1');

  await client.get('/things');

  expect(new Headers(fetch.mock.calls[0]?.[1]?.headers).has(CSRF_HEADER)).toBe(false);
});

test('accepts an answer without content', async () => {
  const fetch = () => Promise.resolve(new Response(null, { status: NO_CONTENT_STATUS }));

  await expect(clientWith(fetch).delete('/things')).resolves.toEqual(ok(undefined));
});

test('tells its listeners that no session is open until they stop listening', async () => {
  const client = clientWith(fetchAnswering(SIGNED_OUT_STATUS, ''));
  const listener = vi.fn();
  const stop = client.onSignedOut(listener);

  await expect(client.get('/things')).resolves.toEqual(failed('signed-out'));
  stop();
  await client.get('/things');

  expect(listener).toHaveBeenCalledTimes(1);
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
  ['fields of the wrong type', '{"errors":{"text":[{"a":1}]},"detail":{"b":2}}', undefined],
  ['field errors that cannot be read', '{"errors":{"text":null},"detail":"No."}', 'No.'],
  ['no object', '["No."]', undefined],
])('a refusal with %s never passes on anything but text', async (_case, body, detail) => {
  const result = await clientWith(fetchAnswering(409, body, PROBLEM_TYPE)).get('/things');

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
