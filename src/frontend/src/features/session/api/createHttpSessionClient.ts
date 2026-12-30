import type { ApiClient, ApiResult } from '../../../shared/api';
import type { Session, SessionClient } from './sessionTypes';

export const SESSION_PATH = '/session';

export function createHttpSessionClient(api: ApiClient): SessionClient {
  /** Lets every later write of the shared client carry the token of this session. */
  const keepToken = (result: ApiResult<unknown>) => {
    if (result.kind === 'ok') {
      api.setCsrfToken((result.value as Session).csrfToken);
    }
    return result;
  };

  return {
    find: async (signal) => keepToken(await api.get(SESSION_PATH, signal)),
    signIn: async (secret) => keepToken(await api.post(SESSION_PATH, { secret })),
    signOut: () => api.delete(SESSION_PATH),
    onSignedOut: api.onSignedOut,
  };
}
