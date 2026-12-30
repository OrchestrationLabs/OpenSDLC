import { useCallback, useEffect, useRef, useState } from 'react';
import type { RunClient, ThreadSubscription } from '../api';
import type { OpenRunThread, RunThread } from './RunThread';

const LOADING: RunThread = { kind: 'loading' };

/** Loads a run and follows its conversation while the page is open. */
export function useRunThread(client: RunClient, runId: string) {
  const [attempt, setAttempt] = useState(0);
  const [thread, setThread] = useState(LOADING);
  const subscription = useRef<ThreadSubscription>(undefined);

  useEffect(() => {
    const controller = new AbortController();
    const update = (change: (open: OpenRunThread) => OpenRunThread) => {
      setThread((current) => (current.kind === 'open' ? change(current) : current));
    };

    void client.find(runId, controller.signal).then((result) => {
      if (controller.signal.aborted) {
        return;
      }
      if (result.kind === 'failed') {
        setThread({ kind: 'failed', failure: result });
        return;
      }
      setThread({ kind: 'open', run: result.value, entries: [], connection: 'connecting' });
      subscription.current = client.follow(runId, {
        onEntry: (entry) => {
          update((open) => ({ ...open, entries: [...open.entries, entry] }));
        },
        onConnection: (connection) => {
          update((open) => ({ ...open, connection }));
        },
      });
    });

    return () => {
      controller.abort();
      subscription.current?.stop();
      subscription.current = undefined;
    };
  }, [client, runId, attempt]);

  const retry = useCallback(() => {
    setThread(LOADING);
    setAttempt((count) => count + 1);
  }, []);
  const reconnect = useCallback(() => {
    subscription.current?.reconnect();
  }, []);
  return { thread, retry, reconnect };
}
