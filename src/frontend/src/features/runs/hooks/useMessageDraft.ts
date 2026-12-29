import { useState } from 'react';
import type { Run, RunClient } from '../api';
import type { Draft } from './Draft';
import { useDraft } from './useDraft';

const NOTE_TARGET = 'note';

/**
 * Holds a message and what it is for: the question it answers, or null for a note.
 * A text keeps its target from the first character. Only the operator changes it.
 */
export function useMessageDraft(client: RunClient, run: Run, openQuestionId: string | null) {
  const [prefersNote, setPrefersNote] = useState(false);
  const [kept, setKept] = useState<{ readonly questionId: string | null }>();
  const questionId = kept ? kept.questionId : prefersNote ? null : openQuestionId;

  const typed = useDraft(`${run.stage.id}/${questionId ?? NOTE_TARGET}`, async (id, text) => {
    const result = await client.send(run, { id, questionId, text });
    if (result.kind === 'ok') {
      setKept(undefined);
    }
    return result;
  });

  const draft: Draft = {
    ...typed,
    write: (text) => {
      setKept(text === '' ? undefined : { questionId });
      typed.write(text);
    },
  };
  const sendAs = (chosen: string | null) => {
    setPrefersNote(chosen === null);
    setKept(kept && { questionId: chosen });
  };
  const isClosed = !typed.isSending && questionId !== null && questionId !== openQuestionId;
  return { draft, questionId, isClosed, sendAs };
}
