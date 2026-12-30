import { expect, test } from 'vitest';
import { splitIntoParts } from '../../../../src/features/runs/rules/splitIntoParts';
import { entryWith } from '../../../support/entryWith';

const PLANNING = { id: 'stage-1', name: 'Planning' };
const TESTING = { id: 'stage-2', name: 'Testing' };
const PLANNING_AGAIN = { id: 'stage-3', name: 'Planning' };

test('a stage that runs again starts a new part and leaves the first one as it was', () => {
  const stages = [PLANNING, PLANNING, TESTING, PLANNING_AGAIN];
  const entries = stages.map((stage, index) => entryWith({ stage, sequence: index + 1 }));

  const parts = splitIntoParts(entries);

  expect(parts.map(({ id, visit, stage }) => [id, visit, stage.id])).toEqual([
    [1, 1, 'stage-1'],
    [3, 1, 'stage-2'],
    [4, 2, 'stage-3'],
  ]);
  expect(parts[0]?.entries).toEqual(entries.slice(0, 2));
});

test('an empty conversation has no part', () => {
  expect(splitIntoParts([])).toEqual([]);
});
