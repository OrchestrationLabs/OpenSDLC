import type { ThreadEntry } from '../api';

export const THREAD_FILTERS = ['All', 'Plan', 'Activity'] as const;

export type ThreadFilter = (typeof THREAD_FILTERS)[number];

export function matchesFilter(entry: ThreadEntry, filter: ThreadFilter): boolean {
  return filter === 'All' || (entry.kind === 'plan') === (filter === 'Plan');
}
