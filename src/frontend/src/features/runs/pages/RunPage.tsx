import { Link, useParams } from 'react-router';
import { START_PATH } from '../../../shared/routes';
import type { RunClient } from '../api';
import { describeFailure } from '../components/describeFailure';
import { describeProgress } from '../components/describeProgress';
import { findOpenQuestion } from '../components/findOpenQuestion';
import { MessageForm } from '../components/MessageForm';
import { Thread } from '../components/Thread';
import { useRunThread } from '../hooks/useRunThread';

/** One run: its objective, its conversation and the form for the current stage. */
export function RunPage({ client }: { readonly client: RunClient }) {
  const { runId = '' } = useParams();
  const { thread, retry } = useRunThread(client, runId);

  if (thread.kind === 'loading') {
    return <p role="status">Loading the run…</p>;
  }
  if (thread.kind === 'failed') {
    return (
      <section role="alert">
        <h2>The run could not be opened</h2>
        <p>{describeFailure(thread.failure)}</p>
        <button type="button" onClick={retry}>
          Retry
        </button>{' '}
        <Link to={START_PATH}>Start a run</Link>
      </section>
    );
  }

  const { run, entries, connection } = thread;
  const isGone = connection === 'gone';
  return (
    <section>
      <h2>{run.stage.name}</h2>
      <p>{run.objective}</p>
      <p role="status">{describeProgress(entries, connection)}</p>
      <Thread entries={entries} />
      {isGone ? (
        <Link to={START_PATH}>Start a run</Link>
      ) : (
        <MessageForm
          client={client}
          run={run}
          openQuestionId={findOpenQuestion(entries)?.questionId ?? null}
        />
      )}
    </section>
  );
}
