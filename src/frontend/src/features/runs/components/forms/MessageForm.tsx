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
  const { draft, questionId, isClosed, sendAs } = useMessageDraft(client, run, openQuestionId);
  const isAnswer = questionId !== null;
  const targets = [
    ...(isClosed ? [{ id: questionId, label: 'Answer to the closed question' }] : []),
    ...(openQuestionId === null ? [] : [{ id: openQuestionId, label: 'Answer' }]),
    { id: null, label: 'Note' },
  ];
  return (
    <DraftForm
      draft={draft}
      label={`${isAnswer ? 'Your answer' : 'Your note'} to ${run.stage.name}`}
      action={isAnswer ? 'Send answer' : 'Add note'}
      isPrimary={isAnswer}
    >
      {isClosed && (
        <p role="alert">
          The question closed before this answer was confirmed. Choose Note to send the text as a
          note.
        </p>
      )}
      {targets.length > 1 && (
        <fieldset disabled={draft.isSending}>
          <legend>Send as</legend>
          {targets.map(({ id, label }) => (
            <label key={label}>
              <input
                type="radio"
                name="message-kind"
                checked={questionId === id}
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
