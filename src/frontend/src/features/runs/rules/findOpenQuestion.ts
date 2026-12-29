import type { ThreadEntry } from '../api';

/** Returns the question that still waits for its answer, if any. */
export function findOpenQuestion(entries: readonly ThreadEntry[]): ThreadEntry | undefined {
  const last = entries.findLast((entry) => entry.kind !== 'plan' && entry.kind !== 'note');
  return last?.kind === 'question' ? last : undefined;
}
