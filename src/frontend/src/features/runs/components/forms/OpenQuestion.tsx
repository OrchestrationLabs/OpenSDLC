import type { ThreadEntry } from '../../api';
import { agentOf } from '../boardStages';
import { revealHiddenCharacters } from '../revealHiddenCharacters';
import './WaitingBox.css';
import { WAITING_SECTION_ID } from './waitingSection';

const TITLE_ID = 'open-question-title';

/** Repeats the question that waits, so that it stays beside the answer field. */
export function OpenQuestion({ question }: { readonly question: ThreadEntry }) {
  return (
    <section id={WAITING_SECTION_ID} className="waiting-box" aria-labelledby={TITLE_ID}>
      <h3 id={TITLE_ID}>{agentOf(question.stage.name)} asks</h3>
      <p className="waiting-box__text" role="region" aria-label="Open question" tabIndex={0}>
        {revealHiddenCharacters(question.text ?? '')}
      </p>
    </section>
  );
}
