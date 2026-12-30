import type { ReactNode } from 'react';
import type { BoardStage } from '../boardStages';

interface BoardColumnProps {
  readonly stage: BoardStage;
  /** Missing while the run has not reached this stage. */
  readonly onOpen: ((stage: string) => void) | undefined;
  readonly children: ReactNode;
}

export function BoardColumn({ stage, onOpen, children }: BoardColumnProps) {
  return (
    <li className="board-column" data-stage={stage.name}>
      <h3>{stage.name}</h3>
      <p className="board-column__agent">{stage.agent}</p>
      {children}
      {onOpen ? (
        <button
          type="button"
          onClick={() => {
            onOpen(stage.name);
          }}
        >
          Read {stage.name}
        </button>
      ) : (
        <p className="board-column__empty">Not started</p>
      )}
    </li>
  );
}
