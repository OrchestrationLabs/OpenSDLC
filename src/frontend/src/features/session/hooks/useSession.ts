import { useCallback, useEffect, useRef, useState } from 'react';
import type { ApiFailure, ApiResult } from '../../../shared/api';
import { type SessionClient, takeSignInCode } from '../api';
import type { SessionControl, SessionState } from './SessionControl';

const CHECKING: SessionState = 'checking';

/** Keeps an open page loaded whatever the answer is, because it may hold unsent text. */
function stateAfter(current: SessionState, found: ApiResult<unknown>): SessionState {
  if (found.kind === 'ok') {
    return 'signedIn';
  }
  const isSignedOut = found.reason === 'signed-out';
  if (current === 'signedIn' || current === 'expired') {
    return isSignedOut ? 'expired' : current;
  }
  return isSignedOut ? 'signedOut' : 'unavailable';
}

/**
 * Finds the session of this browser and follows it until it ends, also when another tab changes it.
 * Signs in with each link that is opened while the page is loaded. `firstLinkFailure` is why the link that loaded it failed.
 */
export function useSession(client: SessionClient, firstLinkFailure?: ApiFailure): SessionControl {
  const [attempt, setAttempt] = useState(0);
  const [state, setState] = useState(CHECKING);
  const [linkFailure, setLinkFailure] = useState(firstLinkFailure);
  const search = useRef<AbortController>(undefined);

  useEffect(() => {
    const controller = new AbortController();
    search.current = controller;
    void client.find(controller.signal).then((found) => {
      if (!controller.signal.aborted) {
        setState((current) => stateAfter(current, found));
      }
    });
    return () => {
      controller.abort();
    };
  }, [client, attempt]);

  useEffect(
    () =>
      client.onSignedOut(() => {
        setState((current) => (current === 'signedIn' ? 'expired' : current));
      }),
    [client],
  );

  useEffect(
    () =>
      client.onChangedElsewhere(() => {
        setAttempt((count) => count + 1);
      }),
    [client],
  );

  /** Settles the state. An answer to an older question about the session no longer counts. */
  const settle = useCallback((next: SessionState) => {
    search.current?.abort();
    setState(next);
  }, []);

  const finishSignIn = useCallback(
    async (answer: Promise<ApiResult<unknown>>) => {
      setLinkFailure(undefined);
      const result = await answer;
      if (result.kind === 'failed') {
        return result;
      }
      settle('signedIn');
      return undefined;
    },
    [settle],
  );

  useEffect(() => {
    const openLink = () => {
      const code = takeSignInCode();
      if (code !== undefined) {
        void finishSignIn(client.signInWithCode(code)).then(setLinkFailure);
      }
    };
    window.addEventListener('hashchange', openLink);
    return () => {
      window.removeEventListener('hashchange', openLink);
    };
  }, [client, finishSignIn]);

  const retry = useCallback(() => {
    setState(CHECKING);
    setAttempt((count) => count + 1);
  }, []);

  const signIn = (secret: string) => finishSignIn(client.signIn(secret));

  const signOut = async () => {
    const result = await client.signOut();
    if (result.kind === 'failed' && result.reason !== 'signed-out') {
      return result;
    }
    settle('signedOut');
    return undefined;
  };

  return { state, linkFailure, retry, signIn, signOut };
}
