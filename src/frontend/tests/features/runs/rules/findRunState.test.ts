import { expect, test } from 'vitest';
import type { ThreadEntry, ThreadEntryKind } from '../../../../src/features/runs/api';
import { findRunState } from '../../../../src/features/runs/rules/findRunState';
import { entryWith } from '../../../support/entryWith';

const IMPLEMENTATION = { id: 'stage-2', name: 'Implementation' };

const APPROVED: ThreadEntryKind[] = ['question', 'answer', 'plan', 'stageFinished', 'planApproved'];

function threadOf(planning: ThreadEntryKind[], implementation: ThreadEntryKind[] = []): ThreadEntry[] {
  return [
    ...planning.map((kind) => entryWith({ kind, revision: kind === 'plan' ? 1 : null })),
    ...implementation.map((kind) => entryWith({ kind, stage: IMPLEMENTATION })),
  ];
}

test.each([
  ['nothing yet', threadOf([]), 'running'],
  ['a question', threadOf(['plan', 'question']), 'needsInput'],
  ['a question and a note', threadOf(['plan', 'question', 'note']), 'needsInput'],
  ['a question and a revised plan', threadOf(['question', 'plan']), 'needsInput'],
  ['an answer', threadOf(['plan', 'question', 'answer']), 'running'],
  ['a finished plan', threadOf(['question', 'answer', 'plan', 'stageFinished']), 'needsApproval'],
  ['a finished plan and a note', threadOf(['plan', 'stageFinished', 'note']), 'needsApproval'],
  ['an approval', threadOf(APPROVED, ['stageEntered']), 'running'],
  ['a patch', threadOf(APPROVED, ['stageEntered', 'patch', 'stageFinished']), 'completed'],
  ['an error during a question', threadOf(['plan', 'question', 'agentStopped']), 'failed'],
  ['an error and a note', threadOf(['plan', 'agentStopped', 'note']), 'failed'],
  ['an error after the approval', threadOf(APPROVED, ['stageEntered', 'agentStopped']), 'failed'],
])('tells the state of the run after %s', (_case, entries, expected) => {
  expect(findRunState(entries)).toBe(expected);
});
