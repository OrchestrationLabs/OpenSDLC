import { useState } from 'react';
import type { ApiFailure } from '../../../shared/api';
import type { Run, RunClient } from '../api';

/** Approves one plan revision. After a failure it can be sent again, and the API starts one patch. */
export function useApproval(client: RunClient, run: Run, onApproved: () => void) {
  const [isSending, setIsSending] = useState(false);
  const [failure, setFailure] = useState<ApiFailure>();

  const send = async (revision: number) => {
    setIsSending(true);
    setFailure(undefined);
    const result = await client.approve(run, revision);
    if (result.kind === 'failed') {
      setIsSending(false);
      setFailure(result);
      return;
    }
    onApproved();
  };

  const approve = (revision: number) => {
    if (!isSending) {
      void send(revision);
    }
  };
  return { approve, isSending, failure };
}
