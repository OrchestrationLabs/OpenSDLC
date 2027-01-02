import type { ThreadEntry } from '../../src/features/runs/api';

/** A stream that the test drives by hand. */
export class FakeEventSource {
  readonly CLOSED = 2;
  readyState = 1;
  onopen: (() => void) | null = null;
  onerror: (() => void) | null = null;
  onmessage: ((event: { data: string }) => void) | null = null;
  private readonly listeners = new Map<string, () => void>();

  addEventListener(type: string, listener: () => void) {
    this.listeners.set(type, listener);
  }

  close() {
    this.readyState = this.CLOSED;
  }

  deliver(...entries: ThreadEntry[]) {
    entries.forEach((entry) => this.onmessage?.({ data: JSON.stringify(entry) }));
  }

  /** Delivers a message whatever it holds. */
  deliverText(data: string) {
    this.onmessage?.({ data });
  }

  /** Sends an event of another type than a message. */
  signal(type: string) {
    this.listeners.get(type)?.();
  }

  /** The connection drops and the browser tries again by itself. */
  drop() {
    this.readyState = 0;
    this.onerror?.();
  }

  /** The server refuses the connection, so the browser gives up. */
  refuse() {
    this.close();
    this.onerror?.();
  }
}
