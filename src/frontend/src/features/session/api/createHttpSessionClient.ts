import type { ApiClient, ApiResult } from '../../../shared/api';
import type { Session, SessionClient } from './sessionTypes';

export const SESSION_PATH = '/session';
export const SESSION_CHANNEL = 'opensdlc.session';

/** Tells the other tabs only that the session may have changed. Each one asks the API for its own token. */
export function createHttpSessionClient(
  api: ApiClient,
  otherTabs = new BroadcastChannel(SESSION_CHANNEL),
): SessionClient {
  /** Lets every later write of the shared client carry the token of this session. */
  const keepToken = (result: ApiResult<unknown>) => {
    if (result.kind === 'ok') {
      api.setCsrfToken((result.value as Session).csrfToken);
    }
    return result;
  };

  const tellOtherTabs = (result: ApiResult<unknown>) => {
    otherTabs.postMessage(null);
    return result;
  };

  return {
    find: async (signal) => {
      const result = await api.get(SESSION_PATH, signal);
      // A sign-in that came in between has already set a newer token.
      return signal.aborted ? result : keepToken(result);
    },
    signIn: async (secret) => tellOtherTabs(keepToken(await api.post(SESSION_PATH, { secret }))),
    signInWithCode: async (code) =>
      tellOtherTabs(keepToken(await api.post(SESSION_PATH, { code }))),
    signOut: async () => tellOtherTabs(await api.delete(SESSION_PATH)),
    onSignedOut: api.onSignedOut,
    onChangedElsewhere: (listener) => {
      const listen = () => {
        listener();
      };
      otherTabs.addEventListener('message', listen);
      return () => {
        otherTabs.removeEventListener('message', listen);
      };
    },
  };
}
