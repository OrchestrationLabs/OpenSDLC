import { useNavigate } from 'react-router';
import { START_PATH } from '../../../shared/routes';
import type { RunClient } from '../api';
import { useRunRemoval } from '../hooks/useRunRemoval';
import { describeFailure } from './describeFailure';

interface RunRemovalProps {
  readonly client: RunClient;
  readonly runId: string;
}

/** Removes a finished run and opens the start page. */
export function RunRemoval({ client, runId }: RunRemovalProps) {
  const navigate = useNavigate();
  const { remove, isSending, failure } = useRunRemoval(client, runId, () => {
    void navigate(START_PATH);
  });
  return (
    <section className="panel" aria-labelledby="removal-title">
      <h2 id="removal-title">Remove this run</h2>
      <p>The run is finished. Removing it deletes its conversation for good and makes room for another run.</p>
      {failure && <p role="alert">{describeFailure(failure)}</p>}
      <button type="button" aria-disabled={isSending} onClick={remove}>
        Remove run
      </button>
    </section>
  );
}
