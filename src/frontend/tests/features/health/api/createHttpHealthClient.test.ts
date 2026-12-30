import { expect, test, vi } from 'vitest';
import {
  CONNECTED,
  createHttpHealthClient,
  HEALTH_PATH,
  HEALTHY_STATUS,
  unavailable,
} from '../../../../src/features/health/api';
import { type ApiResult, failed, ok } from '../../../../src/shared/api';
import { apiClientWith } from '../../../support/apiClientWith';

const signal = new AbortController().signal;

function checkAfter(result: ApiResult<unknown>) {
  const get = vi.fn(() => Promise.resolve(result));
  const client = createHttpHealthClient(apiClientWith({ get }));
  return { get, status: client.check(signal) };
}

test('reports connected when the API answers with a healthy body', async () => {
  const { get, status } = checkAfter(ok({ status: HEALTHY_STATUS }));

  await expect(status).resolves.toEqual(CONNECTED);
  expect(get).toHaveBeenCalledWith(HEALTH_PATH, signal);
});

test.each([
  ['another status value', ok({ status: 'degraded' }), 'unexpected-response'],
  ['a body without a status', ok(null), 'unexpected-response'],
  ['a missing endpoint', failed('not-found'), 'unexpected-response'],
  ['a refusal', failed('refused'), 'unexpected-response'],
  ['a closed session', failed('signed-out'), 'unexpected-response'],
  ['an unexpected response', failed('unexpected-response'), 'unexpected-response'],
  ['a timeout', failed('timed-out'), 'timed-out'],
  ['no connection', failed('unreachable'), 'unreachable'],
] as const)('reports unavailable for %s', async (_case, result, reason) => {
  await expect(checkAfter(result).status).resolves.toEqual(unavailable(reason));
});
