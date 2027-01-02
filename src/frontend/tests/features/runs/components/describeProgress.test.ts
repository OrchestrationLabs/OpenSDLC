import { expect, test } from 'vitest';
import { describeProgress } from '../../../../src/features/runs/components/describeProgress';
import { entryWith } from '../../../support/entryWith';

const QUESTION = [entryWith({ kind: 'question' })];

test.each([
  ['live', /waits for your answer/],
  ['connecting', /Connecting to/],
  ['reconnecting', /was lost/],
  ['unreadable', /cannot read/],
  ['gone', /is gone/],
] as const)('says what the run waits for while the connection is %s', (connection, expected) => {
  expect(describeProgress(QUESTION, connection)).toMatch(expected);
});
