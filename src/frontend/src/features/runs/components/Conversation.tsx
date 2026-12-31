import { useRef } from 'react';
import { Link } from 'react-router';
import { START_PATH } from '../../../shared/routes';
import type { Run, RunClient, ThreadEntry } from '../api';
import type { Reading } from '../hooks/useReading';
import { findOpenQuestion } from '../rules/findOpenQuestion';
import { findWaitingPlan } from '../rules/findWaitingPlan';
import './Conversation.css';
import { ApprovalForm } from './forms/ApprovalForm';
import { MessageForm } from './forms/MessageForm';
import { OpenQuestion } from './forms/OpenQuestion';
import { revealHiddenCharacters } from './revealHiddenCharacters';
import { Thread } from './thread/Thread';

const TITLE_ID = 'conversation-title';

interface ConversationProps {
  readonly client: RunClient;
  /** The run in its current stage. */
  readonly run: Run;
  readonly entries: readonly ThreadEntry[];
  readonly reading: Reading;
  /** True when the API no longer knows the run. Nothing can be sent then. */
  readonly isGone: boolean;
}

/** Everything said on one card. What waits for the operator stays above the text field. */
export function Conversation({ client, run, entries, reading, isGone }: ConversationProps) {
  const title = useRef<HTMLHeadingElement>(null);
  const question = findOpenQuestion(entries);
  const plan = findWaitingPlan(entries);
  return (
    <section className="panel" aria-labelledby={TITLE_ID}>
      <header className="conversation__header">
        <h2 id={TITLE_ID} ref={title} tabIndex={-1}>
          Conversation
        </h2>
        <p className="conversation__objective" role="region" aria-label="Objective" tabIndex={0}>
          {revealHiddenCharacters(run.objective)}
        </p>
      </header>
      <Thread reading={reading} openQuestion={question} />
      {isGone ? (
        <Link to={START_PATH}>Start a run</Link>
      ) : (
        <>
          {question && <OpenQuestion question={question} />}
          {plan && (
            <ApprovalForm
              key={plan.revision}
              client={client}
              run={run}
              plan={plan}
              onApproved={() => title.current?.focus()}
            />
          )}
          <MessageForm client={client} run={run} openQuestionId={question?.questionId ?? null} />
        </>
      )}
    </section>
  );
}
