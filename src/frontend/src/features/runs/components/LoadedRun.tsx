import type { RunClient } from '../api';
import type { OpenRunThread } from '../hooks/RunThread';
import { useReading } from '../hooks/useReading';
import { findCurrentStage } from '../rules/findCurrentStage';
import { findRunState } from '../rules/findRunState';
import { Board } from './board/Board';
import { Conversation } from './Conversation';
import { ConnectionStatus } from './ConnectionStatus';
import './LoadedRun.css';
import { RunRemoval } from './RunRemoval';
import { WaitingLink } from './WaitingLink';

interface LoadedRunProps {
  readonly client: RunClient;
  readonly thread: OpenRunThread;
  /** Connects to the conversation again at once. */
  readonly onReconnect: () => void;
}

/** One run: its board and the conversation of its card. */
export function LoadedRun({ client, thread, onReconnect }: LoadedRunProps) {
  const { entries, connection } = thread;
  const reading = useReading(entries);
  const run = { ...thread.run, stage: findCurrentStage(thread.run, entries) };
  const isGone = connection === 'gone';
  const state = findRunState(entries);
  const isFinished = !isGone && (state === 'completed' || state === 'failed');

  return (
    <div className="loaded-run">
      <header className="loaded-run__header">
        <h2>Board</h2>
        <p>
          <ConnectionStatus entries={entries} connection={connection} onReconnect={onReconnect} />{' '}
          {!isGone && <WaitingLink state={state} />}
        </p>
      </header>
      <Board run={run} entries={entries} onOpen={reading.goTo} />
      <Conversation
        client={client}
        run={run}
        entries={entries}
        reading={reading}
        isGone={isGone}
      />
      {isFinished && <RunRemoval client={client} runId={run.id} />}
    </div>
  );
}
