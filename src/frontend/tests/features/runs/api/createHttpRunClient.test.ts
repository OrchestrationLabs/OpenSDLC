import { expect, test, vi } from 'vitest';
import { createHttpRunClient, type Run } from '../../../../src/features/runs/api';
import { ok } from '../../../../src/shared/api';
import { apiClientWith } from '../../../support/apiClientWith';

const RUN: Run = { id: 'run-1', objective: 'Fix it', stage: { id: 'stage-1', name: 'Planning' } };

test('uses the addresses of the API', async () => {
  const get = vi.fn(() => Promise.resolve(ok(RUN)));
  const post = vi.fn(() => Promise.resolve(ok(RUN)));
  const remove = vi.fn(() => Promise.resolve(ok(undefined)));
  const client = createHttpRunClient(apiClientWith({ get, post, delete: remove }));
  const start = { id: RUN.id, objective: RUN.objective };
  const message = { id: 'message-1', questionId: null, text: 'Hello' };

  await client.start(start);
  await client.find(RUN.id);
  await client.send(RUN, message);
  await client.approve(RUN, 2);
  await client.remove(RUN.id);

  expect(get).toHaveBeenCalledWith('/runs/run-1', undefined);
  expect(remove).toHaveBeenCalledWith('/runs/run-1');
  expect(post.mock.calls).toEqual([
    ['/runs', start],
    ['/runs/run-1/stages/stage-1/messages', message],
    ['/runs/run-1/stages/stage-1/approval', { revision: 2 }],
  ]);
});
