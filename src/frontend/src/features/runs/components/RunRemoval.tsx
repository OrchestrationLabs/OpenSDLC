import { useRef, useState } from 'react';
import { useNavigate } from 'react-router';
import { START_PATH } from '../../../shared/routes';
import type { RunClient } from '../api';
import { useRunRemoval } from '../hooks/useRunRemoval';
import { describeFailure } from './describeFailure';
import './RunRemoval.css';

interface RunRemovalProps {
  readonly client: RunClient;
  readonly runId: string;
}

const QUESTION_ID = 'removal-question';

/** Removes a finished run after a second confirmation and opens the start page. */
export function RunRemoval({ client, runId }: RunRemovalProps) {
  const navigate = useNavigate();
  const [isAsking, setIsAsking] = useState(false);
  const opener = useRef<HTMLButtonElement>(null);
  const { remove, isSending, failure } = useRunRemoval(client, runId, () => {
    void navigate(START_PATH);
  });
  const ask = () => {
    setIsAsking(true);
  };
  const keep = () => {
    if (!isSending) {
      setIsAsking(false);
      opener.current?.focus();
    }
  };
  return (
    <section className="panel run-removal" aria-labelledby="removal-title">
      <h2 id="removal-title">Remove this run</h2>
      <p>The run is finished. Removing it deletes its conversation for good and makes room for another run.</p>
      {failure && <p role="alert">{describeFailure(failure)}</p>}
      <button
        ref={opener}
        type="button"
        aria-expanded={isAsking}
        aria-disabled={isSending}
        onClick={isAsking ? keep : ask}
      >
        Remove run
      </button>
      {isAsking && (
        <div role="group" aria-labelledby={QUESTION_ID}>
          <p id={QUESTION_ID}>Delete this run and its conversation? This cannot be undone.</p>
          <div className="run-removal__choices">
            <button type="button" autoFocus aria-disabled={isSending} onClick={keep}>
              Keep it
            </button>
            <button type="button" aria-disabled={isSending} onClick={remove}>
              Delete for good
            </button>
          </div>
        </div>
      )}
    </section>
  );
}
