import type { ThreadEntry } from '../../api';

export const THREAD_FILTERS = ['All', 'Plan', 'Changes', 'Activity'] as const;

export type ThreadFilter = (typeof THREAD_FILTERS)[number];

function filterOf(entry: ThreadEntry): ThreadFilter {
  if (entry.kind === 'plan') {
    return 'Plan';
  }
  return entry.kind === 'patch' ? 'Changes' : 'Activity';
}

export function matchesFilter(entry: ThreadEntry, filter: ThreadFilter): boolean {
  return filter === 'All' || filter === filterOf(entry);
}
