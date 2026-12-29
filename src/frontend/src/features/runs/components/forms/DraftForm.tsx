import { useId, type ReactNode } from 'react';
import type { Draft } from '../../hooks/Draft';
import { describeFailure } from '../describeFailure';
import './DraftForm.css';

const ROWS = 4;

interface DraftFormProps {
  readonly draft: Draft;
  readonly label: string;
  readonly action: string;
  /** True when the page waits for this text. */
  readonly isPrimary: boolean;
  readonly children?: ReactNode;
}

/** A text and one button. The text stays when sending fails. */
export function DraftForm({ draft, label, action, isPrimary, children }: DraftFormProps) {
  const textId = useId();
  return (
    <form
      className="draft-form"
      onSubmit={(event) => {
        event.preventDefault();
        draft.submit();
      }}
    >
      {children}
      <label htmlFor={textId}>{label}</label>
      <textarea
        id={textId}
        rows={ROWS}
        value={draft.text}
        readOnly={draft.isSending}
        onChange={(event) => {
          draft.write(event.target.value);
        }}
      />
      {draft.failure && <p role="alert">{describeFailure(draft.failure)}</p>}
      <button type="submit" data-primary={isPrimary} aria-disabled={draft.isSending}>
        {action}
      </button>
    </form>
  );
}
