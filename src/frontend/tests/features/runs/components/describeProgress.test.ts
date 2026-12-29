import { expect, test } from 'vitest';
import type { ThreadEntry, ThreadEntryKind } from '../../../../src/features/runs/api';
import { describeProgress } from '../../../../src/features/runs/components/describeProgress';
import { entryWith } from '../../../support/entryWith';

function threadOf(...kinds: ThreadEntryKind[]): ThreadEntry[] {
  return kinds.map((kind, index) => entryWith({ kind, sequence: index + 1 }));
}

test.each([
  ['nothing yet', threadOf(), /working/],
  ['a question', threadOf('plan', 'question'), /waits for your answer/],
  ['a question and a note', threadOf('plan', 'question', 'note'), /waits for your answer/],
  ['an answer', threadOf('plan', 'question', 'answer'), /working/],
  ['a finished stage', threadOf('question', 'answer', 'plan', 'stageFinished'), /No plan is approved/],
])('says what the run waits for after %s', (_case, entries, expected) => {
  expect(describeProgress(entries, 'live')).toMatch(expected);
});

test.each([
  ['reconnecting', /Connecting/],
  ['gone', /is gone/],
] as const)('says when the connection is %s', (connection, expected) => {
  expect(describeProgress(threadOf('plan', 'question'), connection)).toMatch(expected);
});
