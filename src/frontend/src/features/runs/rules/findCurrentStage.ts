import type { Run, Stage, ThreadEntry } from '../api';

/** Returns the stage the run entered last. The run itself may have been loaded before that. */
export function findCurrentStage(run: Run, entries: readonly ThreadEntry[]): Stage {
  return entries.findLast((entry) => entry.kind === 'stageEntered')?.stage ?? run.stage;
}
