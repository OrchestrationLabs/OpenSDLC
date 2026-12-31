import { expect, test } from 'vitest';
import type { ThreadEntry } from '../../../../src/features/runs/api';
import { findCurrentStage } from '../../../../src/features/runs/rules/findCurrentStage';
import { entryWith } from '../../../support/entryWith';

const PLANNING = { id: 'stage-1', name: 'Planning' };
const IMPLEMENTATION = { id: 'stage-2', name: 'Implementation' };

const PLAN = entryWith({ kind: 'plan', stage: PLANNING });
const ENTERED = entryWith({ kind: 'stageEntered', stage: IMPLEMENTATION });

test.each<[string, ThreadEntry[]]>([
  ['before the run moved', [PLAN, ENTERED]],
  ['before the run moved, with a later entry', [PLAN, ENTERED, entryWith({ stage: IMPLEMENTATION })]],
])('follows the conversation of a run loaded %s', (_case, entries) => {
  expect(findCurrentStage(runIn(PLANNING), entries)).toEqual(IMPLEMENTATION);
});

test.each<[string, ThreadEntry[]]>([
  ['nothing', []],
  ['only an earlier stage', [PLAN]],
])('keeps the loaded stage while the conversation shows %s', (_case, entries) => {
  expect(findCurrentStage(runIn(IMPLEMENTATION), entries)).toEqual(IMPLEMENTATION);
});

function runIn(stage: typeof PLANNING) {
  return { id: 'run-1', objective: 'Send one notification', stage };
}
