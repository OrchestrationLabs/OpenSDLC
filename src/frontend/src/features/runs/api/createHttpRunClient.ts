import type { ApiClient, ApiResult } from '../../../shared/api';
import type { Run, RunClient, ThreadEntry } from './runTypes';
import { followThread } from './followThread';
import { eventsEndpoint, messagesEndpoint, runEndpoint, RUNS_PATH } from './runEndpoints';

/** The contract snapshot of the API guards the shapes that this client assumes. */
export function createHttpRunClient(api: ApiClient): RunClient {
  const find = async (runId: string, signal?: AbortSignal) =>
    (await api.get(runEndpoint(runId), signal)) as ApiResult<Run>;

  const exists = async (runId: string) => {
    const result = await find(runId);
    return result.kind === 'ok' || result.reason !== 'not-found';
  };

  return {
    find,
    start: async (run) => (await api.post(RUNS_PATH, run)) as ApiResult<Run>,
    send: async (run, message) =>
      (await api.post(messagesEndpoint(run), message)) as ApiResult<ThreadEntry>,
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
