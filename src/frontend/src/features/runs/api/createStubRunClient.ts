import { failed, ok } from '../../../shared/api';
import type { RunClient } from './runTypes';
import { StubRun } from './StubRun';

/** Stands in for the API with a scripted conversation. Reloading the page clears it. */
export function createStubRunClient(): RunClient {
  const runs = new Map<string, StubRun>();
  return {
    start: ({ id, objective }) => {
      const stage = { id: crypto.randomUUID(), name: 'Planning' };
      const started = runs.get(id) ?? new StubRun({ id, objective, stage });
      runs.set(id, started);
      return Promise.resolve(ok(started.run));
    },
    find: (runId) => {
      const found = runs.get(runId);
      return Promise.resolve(found ? ok(found.run) : failed('not-found'));
    },
    send: (run, message) => {
      const found = runs.get(run.id);
      if (!found) {
        return Promise.resolve(failed('not-found'));
      }
      return Promise.resolve(
        found.run.stage.id === run.stage.id
          ? ok(found.receive(message))
          : failed('refused', 'The card has left this stage.'),
      );
    },
    approve: (run, revision) => {
      const found = runs.get(run.id);
      return Promise.resolve(found ? ok(found.approve(revision)) : failed('not-found'));
    },
    remove: (runId) => Promise.resolve(runs.delete(runId) ? ok(undefined) : failed('not-found')),
    follow: (runId, follower) => {
      const found = runs.get(runId);
      if (found) {
        return found.follow(follower);
      }
      follower.onConnection('gone');
      return { reconnect: () => undefined, stop: () => undefined };
    },
  };
}
