import { Link } from 'react-router';
import { START_PATH } from '../../../shared/routes';
import type { RunClient } from '../api';
import { useRunThread } from '../hooks/useRunThread';
import { describeFailure } from './describeFailure';
import { LoadedRun } from './LoadedRun';

interface RunViewProps {
  readonly client: RunClient;
  readonly runId: string;
}

/** Loads one run and shows it, or says why it could not be opened. */
export function RunView({ client, runId }: RunViewProps) {
  const { thread, retry, reconnect } = useRunThread(client, runId);

  if (thread.kind === 'loading') {
    return <p role="status">Loading the run…</p>;
  }
  if (thread.kind === 'failed') {
    return (
      <section className="panel" role="alert">
        <h2>The run could not be opened</h2>
        <p>{describeFailure(thread.failure)}</p>
        <button type="button" onClick={retry}>
          Retry
        </button>{' '}
        <Link to={START_PATH}>Start a run</Link>
      </section>
    );
  }
  return <LoadedRun client={client} thread={thread} onReconnect={reconnect} />;
}
