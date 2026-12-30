import { useState } from 'react';
import type { ApiFailure } from '../../../shared/api';
import type { RunClient } from '../api';

/** Removes a finished run. A run that is already gone counts as removed, so a retry is safe. */
export function useRunRemoval(client: RunClient, runId: string, onRemoved: () => void) {
  const [isSending, setIsSending] = useState(false);
  const [failure, setFailure] = useState<ApiFailure>();

  const send = async () => {
    setIsSending(true);
    setFailure(undefined);
    const result = await client.remove(runId);
    setIsSending(false);
    if (result.kind === 'failed' && result.reason !== 'not-found') {
      setFailure(result);
      return;
    }
    onRemoved();
  };

  const remove = () => {
    if (!isSending) {
      void send();
    }
  };
  return { remove, isSending, failure };
}
