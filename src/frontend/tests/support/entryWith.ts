import type { ThreadEntry } from '../../src/features/runs/api';

/** An entry with the given fields. Everything else has a plain value. */
export function entryWith(fields: Partial<ThreadEntry>): ThreadEntry {
  return {
    kind: 'note',
    sequence: 1,
    time: '2026-01-01T00:00:00Z',
    stage: { id: 'stage-1', name: 'Planning' },
    isSimulated: false,
    text: null,
    questionId: null,
    revision: null,
    ...fields,
  };
}
