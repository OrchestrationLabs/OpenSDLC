import { expect, test, vi } from 'vitest';
import { createHttpRunClient, type Run, type RunClient } from '../../../../src/features/runs/api';
import { failed, ok } from '../../../../src/shared/api';
import { apiClientWith } from '../../../support/apiClientWith';
import { entryWith } from '../../../support/entryWith';

const RUN: Run = { id: 'run-1', objective: 'Fix it', stage: { id: 'stage-1', name: 'Planning' } };
const MESSAGE = { id: 'message-1', questionId: null, text: 'Hello' };

test('uses the addresses of the API', async () => {
  const get = vi.fn(() => Promise.resolve(ok(RUN)));
  const post = vi.fn(() => Promise.resolve(ok(RUN)));
  const remove = vi.fn(() => Promise.resolve(ok(undefined)));
  const client = createHttpRunClient(apiClientWith({ get, post, delete: remove }));
  const start = { id: RUN.id, objective: RUN.objective };

  await client.start(start);
  await client.find(RUN.id);
  await client.send(RUN, MESSAGE);
  await client.approve(RUN, 2);
  await client.remove(RUN.id);

  expect(get).toHaveBeenCalledWith('/runs/run-1', undefined);
  expect(remove).toHaveBeenCalledWith('/runs/run-1');
  expect(post.mock.calls).toEqual([
    ['/runs', start],
    ['/runs/run-1/stages/stage-1/messages', MESSAGE],
    ['/runs/run-1/stages/stage-1/approval', { revision: 2 }],
  ]);
});

test.each<[string, (client: RunClient) => Promise<unknown>, unknown]>([
  ['start', (client) => client.start({ id: RUN.id, objective: RUN.objective }), RUN],
  ['find', (client) => client.find(RUN.id), RUN],
  ['send', (client) => client.send(RUN, MESSAGE), entryWith({ kind: 'note', text: 'Hello' })],
  ['approve', (client) => client.approve(RUN, 2), RUN],
])('%s passes on a reply of the right shape only', async (_name, call, reply) => {
  const answering = (body: unknown) => {
    const answer = () => Promise.resolve(ok(body));
    return createHttpRunClient(apiClientWith({ get: answer, post: answer }));
  };

  await expect(call(answering(reply))).resolves.toEqual(ok(reply));
  await expect(call(answering({ id: RUN.id }))).resolves.toEqual(failed('unexpected-response'));
});
