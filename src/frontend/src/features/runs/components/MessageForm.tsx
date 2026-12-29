import { useState } from 'react';
import type { Run, RunClient } from '../api';
import { useDraft } from '../hooks/useDraft';
import { DraftForm } from './DraftForm';

const NOTE_TARGET = 'note';

interface MessageFormProps {
  readonly client: RunClient;
  readonly run: Run;
  /** The question that waits for an answer. */
  readonly openQuestionId: string | null;
}

/** Sends an answer or a note to the current stage. Neither approves a plan. */
export function MessageForm({ client, run, openQuestionId }: MessageFormProps) {
  const [prefersNote, setPrefersNote] = useState(false);
  const questionId = prefersNote ? null : openQuestionId;
  const draft = useDraft(questionId ?? NOTE_TARGET, (id, text) =>
    client.send(run, { id, questionId, text }),
  );
  const isAnswer = questionId !== null;
  return (
    <DraftForm
      draft={draft}
      label={`${isAnswer ? 'Your answer' : 'Your note'} to ${run.stage.name}`}
      action={isAnswer ? 'Send answer' : 'Add note'}
    >
      {openQuestionId !== null && (
        <fieldset disabled={draft.isSending}>
          <legend>Send as</legend>
          {[false, true].map((isNote) => (
            <label key={String(isNote)}>
              <input
                type="radio"
                name="message-kind"
                checked={prefersNote === isNote}
                onChange={() => {
                  setPrefersNote(isNote);
                }}
              />{' '}
              {isNote ? 'Note' : 'Answer'}
            </label>
          ))}
        </fieldset>
      )}
      <p>A message never approves a plan.</p>
    </DraftForm>
  );
}
