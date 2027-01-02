import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import {
  followThread,
  HEARTBEAT_EVENT,
  SILENCE_LIMIT_MS,
} from '../../../../src/features/runs/api/followThread';
import { FIRST_RECONNECT_DELAY_MS, LONGEST_RECONNECT_DELAY_MS } from '../../../../src/shared/api';
import { entryWith } from '../../../support/entryWith';
import { FakeEventSource } from '../../../support/FakeEventSource';

const [ONE, TWO, THREE] = [1, 2, 3].map((sequence) => entryWith({ sequence, text: 'Hello' })) as [
  ReturnType<typeof entryWith>,
  ReturnType<typeof entryWith>,
  ReturnType<typeof entryWith>,
];

beforeEach(() => {
  vi.useFakeTimers();
  // Without the random part, every wait is the longest one.
  vi.spyOn(Math, 'random').mockReturnValue(0);
});

afterEach(() => {
  vi.restoreAllMocks();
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
  const subscription = followThread({ open, exists: () => Promise.resolve(exists) }, follower);
  const latest = () => streams.at(-1) as FakeEventSource;
  const received = () => follower.onEntry.mock.calls.map(([entry]) => entry as unknown);
  return { open, follower, latest, received, ...subscription };
}

/** Returns how long the page waits until it opens the next stream. */
async function waitForNextStream(open: ReturnType<typeof follow>['open']) {
  const opened = open.mock.calls.length;
  const start = Date.now();
  await vi.advanceTimersToNextTimerAsync();
  expect(open).toHaveBeenCalledTimes(opened + 1);
  return Date.now() - start;
}

test('hands over a repeated entry once after the connection dropped', async () => {
  const { open, latest, received } = follow();
  latest().deliver(ONE);
  latest().drop();
  await waitForNextStream(open);

  latest().deliver(ONE, TWO, TWO);

  expect(received()).toEqual([ONE, TWO]);
});

test('asks again for entries that the stream skipped', async () => {
  const { open, latest, received } = follow();
  latest().deliver(ONE, THREE);

  await waitForNextStream(open);
  latest().deliver(TWO, THREE);

  expect(open).toHaveBeenLastCalledWith(ONE.sequence);
  expect(received()).toEqual([ONE, TWO, THREE]);
});

test.each([
  ['drops', (stream: FakeEventSource) => { stream.drop(); }],
  ['is refused', (stream: FakeEventSource) => { stream.refuse(); }],
])('opens a stream that %s again after a pause and continues where it stopped', async (_case, lose) => {
  const { open, follower, latest } = follow();
  latest().deliver(ONE);

  lose(latest());
  expect(follower.onConnection).toHaveBeenLastCalledWith('reconnecting');
  await waitForNextStream(open);
  latest().onopen?.();

  expect(open.mock.calls).toEqual([[0], [ONE.sequence]]);
  expect(follower.onConnection).toHaveBeenLastCalledWith('live');
});

test('waits longer after each failure up to a limit', async () => {
  const { open, latest } = follow();
  const waits: number[] = [];

  for (let failure = 0; failure < 6; failure += 1) {
    // An open stream that delivers nothing has not worked.
    latest().onopen?.();
    latest().refuse();
    waits.push(await waitForNextStream(open));
  }

  expect(waits).toEqual([2000, 4000, 8000, 16_000, 30_000, 30_000]);
  expect(waits.at(0)).toBe(FIRST_RECONNECT_DELAY_MS);
  expect(waits.at(-1)).toBe(LONGEST_RECONNECT_DELAY_MS);
});

test.each([
  ['an entry', (stream: FakeEventSource) => { stream.deliver(ONE); }],
  ['a heartbeat', (stream: FakeEventSource) => { stream.signal(HEARTBEAT_EVENT); }],
])('starts again from the short wait after a connection that delivered %s', async (_case, deliver) => {
  const { open, latest } = follow();
  latest().refuse();
  await waitForNextStream(open);
  latest().refuse();
  await waitForNextStream(open);

  deliver(latest());
  latest().drop();

  await expect(waitForNextStream(open)).resolves.toBe(FIRST_RECONNECT_DELAY_MS);
});

test('replaces a silent connection, and a heartbeat proves that one is alive', async () => {
  const { open, follower, latest, received } = follow();
  const first = latest();
  first.onopen?.();
  await vi.advanceTimersByTimeAsync(SILENCE_LIMIT_MS - 1);
  first.signal(HEARTBEAT_EVENT);
  await vi.advanceTimersByTimeAsync(SILENCE_LIMIT_MS - 1);
  expect(follower.onConnection).toHaveBeenLastCalledWith('live');

  await vi.advanceTimersByTimeAsync(1);

  expect(follower.onConnection).toHaveBeenLastCalledWith('reconnecting');
  expect(first.readyState).toBe(first.CLOSED);
  await waitForNextStream(open);
  expect(open).toHaveBeenLastCalledWith(0);
  expect(received()).toEqual([]);
});

test.each([
  ['text that is not JSON', '{"kind":'],
  ['an entry without its fields', JSON.stringify({ sequence: 2 })],
])('stops at %s and continues there when the operator tries again', async (_case, data) => {
  const { open, follower, latest, received, reconnect } = follow();
  latest().deliver(ONE);

  latest().deliverText(data);
  await vi.advanceTimersByTimeAsync(LONGEST_RECONNECT_DELAY_MS + SILENCE_LIMIT_MS);

  expect(follower.onConnection).toHaveBeenLastCalledWith('unreadable');
  expect(open).toHaveBeenCalledTimes(1);

  reconnect();
  latest().deliver(TWO);

  expect(open).toHaveBeenLastCalledWith(ONE.sequence);
  expect(received()).toEqual([ONE, TWO]);
});

test('an operator who does not wait opens one stream, not two', async () => {
  const { open, latest, reconnect } = follow();
  latest().refuse();

  reconnect();
  await vi.advanceTimersByTimeAsync(FIRST_RECONNECT_DELAY_MS);

  expect(open).toHaveBeenCalledTimes(2);
});

test('gives up when the API no longer knows the run', async () => {
  const { open, follower, latest } = follow(false);

  latest().refuse();
  await vi.advanceTimersByTimeAsync(LONGEST_RECONNECT_DELAY_MS);

  expect(follower.onConnection).toHaveBeenLastCalledWith('gone');
  expect(open).toHaveBeenCalledTimes(1);
});

test('stays closed after it is stopped during a reconnect', async () => {
  const { open, stop, latest } = follow();
  latest().refuse();

  stop();
  await vi.advanceTimersByTimeAsync(LONGEST_RECONNECT_DELAY_MS);

  expect(open).toHaveBeenCalledTimes(1);
});
