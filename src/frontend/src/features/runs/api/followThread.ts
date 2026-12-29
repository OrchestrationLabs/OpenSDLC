import type { ThreadEntry, ThreadFollower } from './runTypes';

export const RECONNECT_DELAY_MS = 2000;

export interface ThreadSource {
  /** Opens the stream after the given sequence. */
  readonly open: (after: number) => EventSource;
  /** Tells whether the API still knows the run. An API that does not answer counts as yes. */
  readonly exists: () => Promise<boolean>;
}

/**
 * Hands over every entry once and in order, whatever the connection repeats or skips.
 * The browser resumes a dropped stream by itself. A refused one is opened again here.
 */
export function followThread(source: ThreadSource, follower: ThreadFollower): () => void {
  let seen = 0;
  let stopped = false;
  let stream: EventSource | undefined;
  let timer: ReturnType<typeof setTimeout> | undefined;

  const reconnectLater = () => {
    stream?.close();
    follower.onConnection('reconnecting');
    timer = setTimeout(connect, RECONNECT_DELAY_MS);
  };

  const receive = (entry: ThreadEntry) => {
    if (entry.sequence > seen + 1) {
      reconnectLater();
    } else if (entry.sequence === seen + 1) {
      seen = entry.sequence;
      follower.onEntry(entry);
    }
  };

  const recover = async () => {
    const exists = await source.exists();
    if (stopped) {
      return;
    }
    if (exists) {
      reconnectLater();
    } else {
      follower.onConnection('gone');
    }
  };

  function connect() {
    const current = source.open(seen);
    stream = current;
    current.onopen = () => {
      follower.onConnection('live');
    };
    current.onmessage = (event: MessageEvent<string>) => {
      receive(JSON.parse(event.data) as ThreadEntry);
    };
    current.onerror = () => {
      follower.onConnection('reconnecting');
      if (current.readyState === current.CLOSED) {
        void recover();
      }
    };
  }

  connect();
  return () => {
    stopped = true;
    clearTimeout(timer);
    stream?.close();
  };
}
