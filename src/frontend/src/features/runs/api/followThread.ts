import { reconnectDelay } from '../../../shared/api';
import { isThreadEntry } from './runShapes';
import type { ThreadEntry, ThreadFollower, ThreadSubscription } from './runTypes';

/** The event that the API sends each time a stream stays quiet for the interval. It holds no data. */
export const HEARTBEAT_EVENT = 'heartbeat';
/** The same as `HeartbeatInterval` in the API. */
const HEARTBEAT_INTERVAL_MS = 15_000;
const HEARTBEATS_THAT_MAY_BE_MISSED = 2;
/** Time for a heartbeat that is only late. */
const SILENCE_MARGIN_MS = 10_000;
/** A stream that is silent for longer counts as lost. */
export const SILENCE_LIMIT_MS =
  HEARTBEATS_THAT_MAY_BE_MISSED * HEARTBEAT_INTERVAL_MS + SILENCE_MARGIN_MS;

export interface ThreadSource {
  /** Opens the stream after the given sequence. */
  readonly open: (after: number) => EventSource;
  /** Tells whether the API still knows the run. An API that does not answer counts as yes. */
  readonly exists: () => Promise<boolean>;
}

function readEntry(data: string): ThreadEntry | undefined {
  try {
    const value: unknown = JSON.parse(data);
    return isThreadEntry(value) ? value : undefined;
  } catch {
    return undefined;
  }
}

/**
 * Hands over every entry once and in order, whatever the connection repeats or skips.
 * It opens a lost, refused or silent stream again and waits longer after each failure in a row.
 */
export function followThread(source: ThreadSource, follower: ThreadFollower): ThreadSubscription {
  let seen = 0;
  let failures = 0;
  let stream: EventSource | undefined;
  /** Runs out when an open stream is silent for too long, or when a lost one is due again. */
  let timer: ReturnType<typeof setTimeout> | undefined;

  const close = () => {
    clearTimeout(timer);
    stream?.close();
    stream = undefined;
  };

  const recover = async (lost: EventSource) => {
    lost.close();
    clearTimeout(timer);
    follower.onConnection('reconnecting');
    const exists = await source.exists();
    if (stream !== lost) {
      return;
    }
    if (!exists) {
      follower.onConnection('gone');
      return;
    }
    timer = setTimeout(connect, reconnectDelay(failures));
    failures += 1;
  };

  const awaitSign = (current: EventSource) => {
    clearTimeout(timer);
    timer = setTimeout(() => void recover(current), SILENCE_LIMIT_MS);
  };

  const receive = (current: EventSource, entry: ThreadEntry | undefined) => {
    if (!entry) {
      close();
      follower.onConnection('unreadable');
      return;
    }
    if (entry.sequence > seen + 1) {
      void recover(current);
      return;
    }
    markWorking(current);
    if (entry.sequence === seen + 1) {
      seen = entry.sequence;
      follower.onEntry(entry);
    }
  };

  /** A stream has worked once it delivered something. An open one alone can still be useless. */
  const markWorking = (current: EventSource) => {
    failures = 0;
    awaitSign(current);
  };

  function connect() {
    close();
    const current = source.open(seen);
    stream = current;
    awaitSign(current);
    current.onopen = () => {
      follower.onConnection('live');
      awaitSign(current);
    };
    current.onmessage = (event: MessageEvent<string>) => {
      receive(current, readEntry(event.data));
    };
    current.addEventListener(HEARTBEAT_EVENT, () => {
      markWorking(current);
    });
    current.onerror = () => void recover(current);
  }

  connect();
  return {
    reconnect: () => {
      follower.onConnection('reconnecting');
      connect();
    },
    stop: close,
  };
}
