import { useCallback, useEffect, useState } from 'react';
import type { ApiResult } from '../../../shared/api';
import type { SessionClient } from '../api';
import type { SessionControl, SessionState } from './SessionControl';

const CHECKING: SessionState = 'checking';

function stateAfter(found: ApiResult<unknown>): SessionState {
  if (found.kind === 'ok') {
    return 'signedIn';
  }
  return found.reason === 'signed-out' ? 'signedOut' : 'unavailable';
}

/** Finds the session of this browser and follows it until it ends. */
export function useSession(client: SessionClient): SessionControl {
  const [attempt, setAttempt] = useState(0);
  const [state, setState] = useState(CHECKING);

  useEffect(() => {
    const controller = new AbortController();
    void client.find(controller.signal).then((found) => {
      if (!controller.signal.aborted) {
        setState(stateAfter(found));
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

  const retry = useCallback(() => {
    setState(CHECKING);
    setAttempt((count) => count + 1);
  }, []);

  const signIn = async (secret: string) => {
    const result = await client.signIn(secret);
    if (result.kind === 'failed') {
      return result;
    }
    setState('signedIn');
    return undefined;
  };

  const signOut = async () => {
    const result = await client.signOut();
    if (result.kind === 'failed' && result.reason !== 'signed-out') {
      return result;
    }
    setState('signedOut');
    return undefined;
  };

  return { state, retry, signIn, signOut };
}
