import { useCallback, useEffect, useState } from 'react';
import type { RunClient } from '../api';
import type { RunThread } from './RunThread';

type OpenThread = Extract<RunThread, { kind: 'open' }>;

const LOADING: RunThread = { kind: 'loading' };

/** Loads a run and follows its conversation while the page is open. */
export function useRunThread(client: RunClient, runId: string) {
  const [attempt, setAttempt] = useState(0);
  const [thread, setThread] = useState(LOADING);

  useEffect(() => {
    const controller = new AbortController();
    let stop: (() => void) | undefined;
    const update = (change: (open: OpenThread) => OpenThread) => {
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
      setThread({ kind: 'open', run: result.value, entries: [], connection: 'reconnecting' });
      stop = client.follow(runId, {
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
      stop?.();
    };
  }, [client, runId, attempt]);

  const retry = useCallback(() => {
    setThread(LOADING);
    setAttempt((count) => count + 1);
  }, []);
  return { thread, retry };
}
