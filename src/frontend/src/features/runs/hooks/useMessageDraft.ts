import { useState } from 'react';
import type { Run, RunClient, Stage } from '../api';
import type { Draft } from './Draft';
import { useDraft } from './useDraft';

const NOTE_TARGET = 'note';

interface MessageTarget {
  readonly stage: Stage;
  /** The question it answers, or null for a note. */
  readonly questionId: string | null;
}

/**
 * Holds a message and what it is for: a stage, and the question it answers or none for a note.
 * A text keeps its target from the first character. Only the operator changes it.
 */
export function useMessageDraft(client: RunClient, run: Run, openQuestionId: string | null) {
  const [prefersNote, setPrefersNote] = useState(false);
  const [kept, setKept] = useState<MessageTarget>();
  const target = kept ?? { stage: run.stage, questionId: prefersNote ? null : openQuestionId };
  const { stage, questionId } = target;

  const typed = useDraft(`${stage.id}/${questionId ?? NOTE_TARGET}`, async (id, text) => {
    const result = await client.send({ ...run, stage }, { id, questionId, text });
    if (result.kind === 'ok') {
      setKept(undefined);
    }
    return result;
  });

  const draft: Draft = {
    ...typed,
    write: (text) => {
      setKept(text === '' ? undefined : target);
      typed.write(text);
    },
  };
  /** Aims the message at the current stage. */
  const sendAs = (chosen: string | null) => {
    setPrefersNote(chosen === null);
    setKept(kept && { stage: run.stage, questionId: chosen });
  };
  const hasLeftStage = stage.id !== run.stage.id;
  const isQuestionClosed = questionId !== null && questionId !== openQuestionId;
  const isOutdated = !typed.isSending && (hasLeftStage || isQuestionClosed);
  return { draft, target, isOutdated, sendAs };
}
