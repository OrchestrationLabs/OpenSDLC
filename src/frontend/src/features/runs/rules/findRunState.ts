import type { ThreadEntry } from '../api';
import { findOpenQuestion } from './findOpenQuestion';
import { findWaitingPlan } from './findWaitingPlan';

export type RunState = 'running' | 'needsInput' | 'needsApproval' | 'completed' | 'failed';

/** Tells what the run waits for, or how it ended. */
export function findRunState(entries: readonly ThreadEntry[]): RunState {
  if (findOpenQuestion(entries)) {
    return 'needsInput';
  }
  if (findWaitingPlan(entries)) {
    return 'needsApproval';
  }
  const last = entries.findLast((entry) => entry.kind !== 'note');
  if (last?.kind === 'agentStopped') {
    return 'failed';
  }
  return last?.kind === 'stageFinished' ? 'completed' : 'running';
}
