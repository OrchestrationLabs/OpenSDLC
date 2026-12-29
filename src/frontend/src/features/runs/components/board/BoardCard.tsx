import type { Run } from '../../api';
import type { RunState } from '../../rules/findRunState';
import { CARD_STATUS } from './cardStatus';

const SHORT_ID_LENGTH = 8;

/** The run as a card. It clips a long objective, which the conversation shows in full. */
export function BoardCard({ run, state }: { readonly run: Run; readonly state: RunState }) {
  return (
    <article className="board-card" data-state={state} aria-label="Card">
      <p className="board-card__id">Run {run.id.slice(0, SHORT_ID_LENGTH)}</p>
      <p className="board-card__objective">{run.objective}</p>
      <strong className="board-card__status">{CARD_STATUS[state]}</strong>
    </article>
  );
}
