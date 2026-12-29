import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import { followThread, RECONNECT_DELAY_MS } from '../../../../src/features/runs/api/followThread';
import { entryWith } from '../../../support/entryWith';
import { FakeEventSource } from '../../../support/FakeEventSource';

const [ONE, TWO, THREE] = [1, 2, 3].map((sequence) => entryWith({ sequence })) as [
  ReturnType<typeof entryWith>,
  ReturnType<typeof entryWith>,
  ReturnType<typeof entryWith>,
];

beforeEach(() => {
  vi.useFakeTimers();
});

afterEach(() => {
  vi.useRealTimers();
});

function follow(exists = true) {
  const streams: FakeEventSource[] = [];
  const open = vi.fn<(after: number) => EventSource>(() => {
    const stream = new FakeEventSource();
    streams.push(stream);
    return stream as unknown as EventSource;
  });
  const follower = { onEntry: vi.fn(), onConnection: vi.fn() };
  const stop = followThread({ open, exists: () => Promise.resolve(exists) }, follower);
  const latest = () => streams.at(-1) as FakeEventSource;
  const received = () => follower.onEntry.mock.calls.map(([entry]) => entry as unknown);
  return { open, follower, stop, latest, received };
}

test('hands over a repeated entry once after the browser reconnects', () => {
  const { open, latest, received } = follow();
  latest().deliver(ONE);
  latest().drop();

  latest().deliver(ONE, TWO, TWO);

  expect(received()).toEqual([ONE, TWO]);
  expect(open).toHaveBeenCalledTimes(1);
});

test('asks again for entries that the stream skipped', async () => {
  const { open, latest, received } = follow();
  latest().deliver(ONE, THREE);

  await vi.advanceTimersByTimeAsync(RECONNECT_DELAY_MS);
  latest().deliver(TWO, THREE);

  expect(open).toHaveBeenLastCalledWith(ONE.sequence);
  expect(received()).toEqual([ONE, TWO, THREE]);
});

test('opens a refused stream again after a pause and continues where it stopped', async () => {
  const { open, follower, latest } = follow();
  latest().deliver(ONE);

  latest().refuse();
  await vi.advanceTimersByTimeAsync(RECONNECT_DELAY_MS);
  latest().onopen?.();

  expect(open.mock.calls).toEqual([[0], [ONE.sequence]]);
  expect(follower.onConnection).toHaveBeenLastCalledWith('live');
});

test('gives up when the API no longer knows the run', async () => {
  const { open, follower, latest } = follow(false);

  latest().refuse();
  await vi.advanceTimersByTimeAsync(RECONNECT_DELAY_MS);

  expect(follower.onConnection).toHaveBeenLastCalledWith('gone');
  expect(open).toHaveBeenCalledTimes(1);
});

test('stays closed after it is stopped during a reconnect', async () => {
  const { open, stop, latest } = follow();
  latest().refuse();

  stop();
  await vi.advanceTimersByTimeAsync(RECONNECT_DELAY_MS);

  expect(open).toHaveBeenCalledTimes(1);
});
