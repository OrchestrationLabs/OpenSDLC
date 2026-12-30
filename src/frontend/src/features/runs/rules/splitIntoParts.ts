import type { Stage, ThreadEntry } from '../api';

/** One visit to a stage, with everything said during it. */
export interface StagePart {
  /** The sequence of its first entry, which no other part has. */
  readonly id: number;
  readonly stage: Stage;
  /** 1 for the first visit to a stage of this name. */
  readonly visit: number;
  readonly entries: readonly ThreadEntry[];
}

/** Divides a conversation by stage, in order. A stage that runs again starts a new part. */
export function splitIntoParts(entries: readonly ThreadEntry[]): readonly StagePart[] {
  const parts: (StagePart & { readonly entries: ThreadEntry[] })[] = [];
  for (const entry of entries) {
    const last = parts.at(-1);
    if (last?.stage.id === entry.stage.id) {
      last.entries.push(entry);
    } else {
      const earlier = parts.filter((part) => part.stage.name === entry.stage.name);
      parts.push({
        id: entry.sequence,
        stage: entry.stage,
        visit: earlier.length + 1,
        entries: [entry],
      });
    }
  }
  return parts;
}
