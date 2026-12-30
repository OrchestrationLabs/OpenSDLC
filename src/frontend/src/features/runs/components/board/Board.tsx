import type { Run, ThreadEntry } from '../../api';
import { findRunState } from '../../rules/findRunState';
import { BOARD_STAGES } from '../boardStages';
import '../stageAccent.css';
import './Board.css';
import { BoardCard } from './BoardCard';
import { BoardColumn } from './BoardColumn';

interface BoardProps {
  /** The run in its current stage. */
  readonly run: Run;
  readonly entries: readonly ThreadEntry[];
  /** Shows a stage in the conversation. */
  readonly onOpen: (stage: string) => void;
}

/** Shows the run as one card in its current column. Opening a column never moves the card. */
export function Board({ run, entries, onOpen }: BoardProps) {
  const visited = new Set([run.stage.name, ...entries.map((entry) => entry.stage.name)]);
  return (
    <ol className="board" aria-label="Board">
      {BOARD_STAGES.map((stage) => (
        <BoardColumn
          key={stage.name}
          stage={stage}
          onOpen={visited.has(stage.name) ? onOpen : undefined}
        >
          {stage.name === run.stage.name && <BoardCard run={run} state={findRunState(entries)} />}
        </BoardColumn>
      ))}
    </ol>
  );
}
