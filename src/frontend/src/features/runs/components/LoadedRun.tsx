import { useRef, useState } from 'react';
import { Link } from 'react-router';
import { START_PATH } from '../../../shared/routes';
import type { RunClient } from '../api';
import type { OpenRunThread } from '../hooks/RunThread';
import { findCurrentStage } from '../rules/findCurrentStage';
import { findOpenQuestion } from '../rules/findOpenQuestion';
import { findRunState } from '../rules/findRunState';
import { findWaitingPlan } from '../rules/findWaitingPlan';
import { Board } from './board/Board';
import { describeProgress } from './describeProgress';
import { ApprovalForm } from './forms/ApprovalForm';
import { APPROVAL_SECTION_ID } from './forms/approvalSection';
import { MessageForm } from './forms/MessageForm';
import './LoadedRun.css';
import { RunRemoval } from './RunRemoval';
import { Thread } from './thread/Thread';

interface LoadedRunProps {
  readonly client: RunClient;
  readonly thread: OpenRunThread;
}

/** One run: its board, the decision that waits and the conversation of one stage. */
export function LoadedRun({ client, thread }: LoadedRunProps) {
  const { entries, connection } = thread;
  const run = { ...thread.run, stage: findCurrentStage(thread.run, entries) };
  const [earlierStage, setEarlierStage] = useState<string>();
  const title = useRef<HTMLHeadingElement>(null);
  const openStage = earlierStage ?? run.stage.name;
  const isCurrent = openStage === run.stage.name;
  const isGone = connection === 'gone';
  const state = findRunState(entries);
  const isFinished = !isGone && (state === 'completed' || state === 'failed');
  const plan = isGone ? undefined : findWaitingPlan(entries);

  return (
    <div className="loaded-run">
      <header className="loaded-run__header">
        <h2>Board</h2>
        <p role="status">{describeProgress(entries, connection)}</p>
      </header>
      <Board
        run={run}
        entries={entries}
        openStage={openStage}
        onOpen={(stage) => {
          setEarlierStage(stage === run.stage.name ? undefined : stage);
        }}
      />
      {plan && (
        <ApprovalForm
          key={plan.revision}
          client={client}
          run={run}
          plan={plan}
          onApproved={() => title.current?.focus()}
        />
      )}
      <section className="panel" aria-labelledby="conversation-title">
        <h2 id="conversation-title" ref={title} tabIndex={-1}>
          {openStage} conversation
        </h2>
        {!isCurrent && <p>You are reading an earlier stage. The card stays in {run.stage.name}.</p>}
        <p className="loaded-run__objective">
          <strong>Objective</strong> {run.objective}
        </p>
        <Thread
          key={openStage}
          entries={entries.filter((entry) => entry.stage.name === openStage)}
        />
        {plan && (
          <p>
            <a href={`#${APPROVAL_SECTION_ID}`}>Plan revision {plan.revision} waits for approval</a>
          </p>
        )}
        {isGone ? (
          <Link to={START_PATH}>Start a run</Link>
        ) : (
          <div hidden={!isCurrent}>
            <MessageForm
              client={client}
              run={run}
              openQuestionId={findOpenQuestion(entries)?.questionId ?? null}
            />
          </div>
        )}
      </section>
      {isFinished && <RunRemoval client={client} runId={run.id} />}
    </div>
  );
}
