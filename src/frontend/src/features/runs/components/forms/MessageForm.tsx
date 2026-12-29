import type { Run, RunClient } from '../../api';
import { useMessageDraft } from '../../hooks/useMessageDraft';
import { DraftForm } from './DraftForm';

interface MessageFormProps {
  readonly client: RunClient;
  readonly run: Run;
  /** The question that waits for an answer. */
  readonly openQuestionId: string | null;
}

/** Sends an answer or a note to the current stage. Neither approves a plan. */
export function MessageForm({ client, run, openQuestionId }: MessageFormProps) {
  const { draft, target, isOutdated, sendAs } = useMessageDraft(client, run, openQuestionId);
  const isAnswer = target.questionId !== null;
  const outdatedLabel = isAnswer
    ? 'Answer to the closed question'
    : `Note to ${target.stage.name}, which the card has left`;
  const choices = [
    ...(openQuestionId === null ? [] : [{ id: openQuestionId, label: 'Answer' }]),
    { id: null, label: 'Note' },
  ];
  return (
    <DraftForm
      draft={draft}
      label={`${isAnswer ? 'Your answer' : 'Your note'} to ${target.stage.name}`}
      action={isAnswer ? 'Send answer' : 'Add note'}
      isPrimary={isAnswer}
    >
      {isOutdated && (
        <p role="alert">
          {isAnswer ? 'The question closed' : `The card left ${target.stage.name}`} before this text
          was confirmed. Choose Note to send it as a note to {run.stage.name}.
        </p>
      )}
      {(isOutdated || choices.length > 1) && (
        <fieldset disabled={draft.isSending}>
          <legend>Send as</legend>
          {isOutdated && (
            <label>
              <input type="radio" name="message-kind" checked readOnly /> {outdatedLabel}
            </label>
          )}
          {choices.map(({ id, label }) => (
            <label key={label}>
              <input
                type="radio"
                name="message-kind"
                checked={!isOutdated && target.questionId === id}
                onChange={() => {
                  sendAs(id);
                }}
              />{' '}
              {label}
            </label>
          ))}
        </fieldset>
      )}
      <p>A message never approves a plan.</p>
    </DraftForm>
  );
}
