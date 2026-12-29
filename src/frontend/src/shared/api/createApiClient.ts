import type { ApiClient, ApiClientOptions, ApiResult } from './apiTypes';
import { failed, ok } from './apiResults';
import { API_TIMEOUT_MS, JSON_TYPE, NOT_FOUND_STATUS, PROBLEM_TYPE } from './apiSettings';
import { readProblem } from './readProblem';

async function readResult(response: Response): Promise<ApiResult<unknown>> {
  if (response.ok) {
    return ok(await response.json());
  }
  if (response.status === NOT_FOUND_STATUS) {
    return failed('not-found');
  }
  return response.headers.get('Content-Type')?.startsWith(PROBLEM_TYPE)
    ? failed('refused', readProblem(await response.json()))
    : failed('unexpected-response');
}

export function createApiClient(options: ApiClientOptions): ApiClient {
  const { baseUrl, timeoutMs = API_TIMEOUT_MS } = options;
  const send = options.fetch ?? ((input, init) => fetch(input, init));

  const request = async (path: string, init: RequestInit): Promise<ApiResult<unknown>> => {
    const timeout = AbortSignal.timeout(timeoutMs);
    const signal = init.signal ? AbortSignal.any([init.signal, timeout]) : timeout;
    try {
      return await readResult(await send(`${baseUrl}${path}`, { ...init, signal }));
    } catch (error) {
      if (error instanceof SyntaxError) {
        return failed('unexpected-response');
      }
      return failed(timeout.aborted ? 'timed-out' : 'unreachable');
    }
  };

  return {
    url: (path) => `${baseUrl}${path}`,
    get: (path, signal) => request(path, { headers: { Accept: JSON_TYPE }, signal: signal ?? null }),
    post: (path, body) =>
      request(path, {
        method: 'POST',
        headers: { Accept: JSON_TYPE, 'Content-Type': JSON_TYPE },
        body: JSON.stringify(body),
      }),
  };
}
