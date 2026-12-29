import type { Run, ThreadEntry } from '../../api';
import { findRunState } from '../../rules/findRunState';
import './Board.css';
import { BoardCard } from './BoardCard';
import { BoardColumn } from './BoardColumn';
import { BOARD_STAGES } from './boardStages';

interface BoardProps {
  /** The run in its current stage. */
  readonly run: Run;
  readonly entries: readonly ThreadEntry[];
  /** The stage whose conversation is open. */
  readonly openStage: string;
  readonly onOpen: (stage: string) => void;
}

/** Shows the run as one card in its current column. Opening a column never moves the card. */
export function Board({ run, entries, openStage, onOpen }: BoardProps) {
  const visited = new Set([run.stage.name, ...entries.map((entry) => entry.stage.name)]);
  return (
    <ol className="board" aria-label="Board">
      {BOARD_STAGES.map((stage) => (
        <BoardColumn
          key={stage.name}
          stage={stage}
          isOpen={stage.name === openStage}
          onOpen={visited.has(stage.name) ? onOpen : undefined}
        >
          {stage.name === run.stage.name && <BoardCard run={run} state={findRunState(entries)} />}
        </BoardColumn>
      ))}
    </ol>
  );
}
