import type { Run } from '../../api';
import type { RunState } from '../../rules/findRunState';
import { revealHiddenCharacters } from '../revealHiddenCharacters';
import { shortRunId } from '../shortRunId';
import { CARD_STATUS } from './cardStatus';

/** The run as a card. It clips a long objective, which the conversation shows in full. */
export function BoardCard({ run, state }: { readonly run: Run; readonly state: RunState }) {
  return (
    <article className="board-card" data-state={state} aria-label="Card">
      <p className="board-card__id">{shortRunId(run.id)}</p>
      <p className="board-card__objective">{revealHiddenCharacters(run.objective)}</p>
      <strong className="board-card__status">{CARD_STATUS[state]}</strong>
    </article>
  );
}
