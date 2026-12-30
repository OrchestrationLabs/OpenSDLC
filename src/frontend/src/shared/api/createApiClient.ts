import type { ApiClient, ApiClientOptions, ApiResult } from './apiTypes';
import { failed, ok } from './apiResults';
import {
  API_TIMEOUT_MS,
  CSRF_HEADER,
  JSON_TYPE,
  NO_CONTENT_STATUS,
  NOT_FOUND_STATUS,
  PROBLEM_TYPE,
  SIGNED_OUT_STATUS,
} from './apiSettings';
import { readProblem } from './readProblem';

async function readResult(response: Response): Promise<ApiResult<unknown>> {
  if (response.status === NO_CONTENT_STATUS) {
    return ok(undefined);
  }
  if (response.ok) {
    return ok(await response.json());
  }
  if (response.status === SIGNED_OUT_STATUS) {
    return failed('signed-out');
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
  const signedOutListeners = new Set<() => void>();
  let csrfToken = '';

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

  const requestSignedIn = async (path: string, init: RequestInit) => {
    const result = await request(path, init);
    if (result.kind === 'failed' && result.reason === 'signed-out') {
      signedOutListeners.forEach((listener) => {
        listener();
      });
    }
    return result;
  };

  return {
    url: (path) => `${baseUrl}${path}`,
    get: (path, signal) =>
      requestSignedIn(path, { headers: { Accept: JSON_TYPE }, signal: signal ?? null }),
    post: (path, body) =>
      requestSignedIn(path, {
        method: 'POST',
        headers: { Accept: JSON_TYPE, 'Content-Type': JSON_TYPE, [CSRF_HEADER]: csrfToken },
        body: JSON.stringify(body),
      }),
    delete: (path) =>
      requestSignedIn(path, {
        method: 'DELETE',
        headers: { Accept: JSON_TYPE, [CSRF_HEADER]: csrfToken },
      }),
    setCsrfToken: (token) => {
      csrfToken = token;
    },
    onSignedOut: (listener) => {
      signedOutListeners.add(listener);
      return () => {
        signedOutListeners.delete(listener);
      };
    },
  };
}
