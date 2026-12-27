import { expect, test } from 'vitest';
import { CONNECTED, createStubHealthClient, unavailable } from '../../../../src/features/health/api';

const signal = new AbortController().signal;

test('answers connected when no status is given', async () => {
  const client = createStubHealthClient();

  await expect(client.check(signal)).resolves.toEqual(CONNECTED);
});

test('answers the given statuses in order and repeats the last', async () => {
  const down = unavailable('unreachable');
  const client = createStubHealthClient(down, CONNECTED);

  const answers = [await client.check(signal), await client.check(signal), await client.check(signal)];

  expect(answers).toEqual([down, CONNECTED, CONNECTED]);
});
