import type { ThreadEntry } from '../api';

export interface WaitingPlan {
  readonly revision: number;
  readonly text: string;
}

/** Returns the plan that waits for approval, if any. The agent must have finished it. */
export function findWaitingPlan(entries: readonly ThreadEntry[]): WaitingPlan | undefined {
  const last = entries.findLast((entry) => entry.kind !== 'note');
  if (last?.kind !== 'stageFinished') {
    return undefined;
  }
  const plan = entries.findLast(
    (entry) => entry.kind === 'plan' && entry.stage.id === last.stage.id,
  );
  return typeof plan?.revision === 'number'
    ? { revision: plan.revision, text: plan.text ?? '' }
    : undefined;
}
