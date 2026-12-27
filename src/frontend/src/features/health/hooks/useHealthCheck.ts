import { useCallback, useEffect, useState } from 'react';
import type { HealthClient } from '../api';
import type { HealthCheck } from './HealthCheck';
import type { HealthCheckState } from './HealthCheckState';

const CHECKING: HealthCheckState = { kind: 'checking' };

/** Checks the API on mount and again on every retry. */
export function useHealthCheck(client: HealthClient): HealthCheck {
  const [attempt, setAttempt] = useState(0);
  const [state, setState] = useState(CHECKING);
  useEffect(() => {
    const controller = new AbortController();
    void client.check(controller.signal).then((status) => {
      if (!controller.signal.aborted) {
        setState(status);
      }
    });
    return () => {
      controller.abort();
    };
  }, [client, attempt]);
  const retry = useCallback(() => {
    setState(CHECKING);
    setAttempt((count) => count + 1);
  }, []);
  return { state, retry };
}
