import { type ApiClient, checkReply } from '../../../shared/api';
import type { RunClient } from './runTypes';
import { followThread } from './followThread';
import {
  approvalEndpoint,
  eventsEndpoint,
  messagesEndpoint,
  runEndpoint,
  RUNS_PATH,
} from './runEndpoints';
import { isRun, isThreadEntry } from './runShapes';

export function createHttpRunClient(api: ApiClient): RunClient {
  const find = async (runId: string, signal?: AbortSignal) =>
    checkReply(await api.get(runEndpoint(runId), signal), isRun);

  const exists = async (runId: string) => {
    const result = await find(runId);
    return result.kind === 'ok' || result.reason !== 'not-found';
  };

  return {
    find,
    start: async (run) => checkReply(await api.post(RUNS_PATH, run), isRun),
    send: async (run, message) =>
      checkReply(await api.post(messagesEndpoint(run), message), isThreadEntry),
    approve: async (run, revision) =>
      checkReply(await api.post(approvalEndpoint(run), { revision }), isRun),
    remove: (runId) => api.delete(runEndpoint(runId)),
    follow: (runId, follower) =>
      followThread(
        {
          open: (after) => new EventSource(api.url(eventsEndpoint(runId, after))),
          exists: () => exists(runId),
        },
        follower,
      ),
  };
}
