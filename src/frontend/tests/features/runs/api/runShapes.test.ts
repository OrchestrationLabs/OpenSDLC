import { expect, test } from 'vitest';
import type { ThreadEntryKind } from '../../../../src/features/runs/api';
import { isRun, isThreadEntry } from '../../../../src/features/runs/api/runShapes';
import { entryWith } from '../../../support/entryWith';

const RUN = { id: 'run-1', objective: 'Fix it', stage: { id: 'stage-1', name: 'Planning' } };
const PLAN = entryWith({ kind: 'plan', text: 'A plan', revision: 1 });

test('accepts a run and an entry as the API sends them', () => {
  expect(isRun(RUN)).toBe(true);
  expect(isThreadEntry(PLAN)).toBe(true);
  expect(isThreadEntry({ ...PLAN, addedLater: true })).toBe(true);
});

test.each([
  ['nothing', undefined],
  ['null', null],
  ['a list', [RUN]],
  ['a text', 'run-1'],
  ['no id', { ...RUN, id: undefined }],
  ['an objective that is no text', { ...RUN, objective: {} }],
  ['no stage', { ...RUN, stage: null }],
  ['a stage without a name', { ...RUN, stage: { id: 'stage-1' } }],
])('refuses %s as a run', (_case, value) => {
  expect(isRun(value)).toBe(false);
});

test.each([
  ['nothing', undefined],
  ['a kind it does not know', { ...PLAN, kind: 'toString' }],
  ['a sequence that is no whole number', { ...PLAN, sequence: 1.5 }],
  ['a sequence before the first', { ...PLAN, sequence: 0 }],
  ['a time that is no time', { ...PLAN, time: 'soon' }],
  ['no stage', { ...PLAN, stage: undefined }],
  ['a missing mark for a simulated entry', { ...PLAN, isSimulated: undefined }],
  ['a text that is no text', { ...PLAN, text: ['A plan'] }],
  ['a missing field', { ...PLAN, questionId: undefined }],
  ['a revision that is no number', { ...PLAN, revision: '1' }],
])('refuses %s as an entry', (_case, value) => {
  expect(isThreadEntry(value)).toBe(false);
});

test.each<[ThreadEntryKind, 'text' | 'questionId' | 'revision']>([
  ['plan', 'text'],
  ['plan', 'revision'],
  ['question', 'text'],
  ['question', 'questionId'],
  ['answer', 'questionId'],
  ['note', 'text'],
  ['planApproved', 'revision'],
  ['patch', 'text'],
])('refuses a %s without its %s', (kind, field) => {
  const complete = entryWith({ kind, text: 'Text', questionId: 'question-1', revision: 1 });

  expect(isThreadEntry(complete)).toBe(true);
  expect(isThreadEntry({ ...complete, [field]: null })).toBe(false);
});
