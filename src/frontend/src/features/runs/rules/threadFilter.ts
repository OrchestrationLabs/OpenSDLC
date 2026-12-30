import type { ThreadEntry } from '../api';
import type { StagePart } from './splitIntoParts';

export const ENTRY_FILTERS = ['All', 'Plan', 'Changes', 'Activity'] as const;

export type EntryFilter = (typeof ENTRY_FILTERS)[number];

export interface ThreadFilter {
  /** Null shows every stage. */
  readonly stageName: string | null;
  readonly entries: EntryFilter;
}

export const NO_FILTER: ThreadFilter = { stageName: null, entries: 'All' };

export function isFiltering(filter: ThreadFilter): boolean {
  return filter.stageName !== null || filter.entries !== 'All';
}

/** Returns the parts and entries that match. A part without a match is left out. */
export function filterParts(
  parts: readonly StagePart[],
  filter: ThreadFilter,
): readonly StagePart[] {
  if (!isFiltering(filter)) {
    return parts;
  }
  return parts
    .filter((part) => filter.stageName === null || part.stage.name === filter.stageName)
    .map((part) => ({ ...part, entries: part.entries.filter((entry) => matches(entry, filter)) }))
    .filter((part) => part.entries.length > 0);
}

function matches(entry: ThreadEntry, filter: ThreadFilter): boolean {
  return filter.entries === 'All' || filter.entries === kindOf(entry);
}

function kindOf(entry: ThreadEntry): EntryFilter {
  if (entry.kind === 'plan') {
    return 'Plan';
  }
  return entry.kind === 'patch' ? 'Changes' : 'Activity';
}
