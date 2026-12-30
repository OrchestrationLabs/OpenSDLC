import { useState } from 'react';
import type { ApiFailure } from '../../../shared/api';

/** Runs one sign-in or sign-out at a time and keeps why the last one failed. */
export function useSessionAction(action: () => Promise<ApiFailure | undefined>) {
  const [isSending, setIsSending] = useState(false);
  const [failure, setFailure] = useState<ApiFailure>();

  const send = async () => {
    setIsSending(true);
    setFailure(undefined);
    setFailure(await action());
    setIsSending(false);
  };

  const run = () => {
    if (!isSending) {
      void send();
    }
  };
  return { run, isSending, failure };
}
