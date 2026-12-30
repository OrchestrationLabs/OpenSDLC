import { useRef } from 'react';
import type { ThreadConnection, ThreadEntry } from '../api';
import { describeProgress } from './describeProgress';

interface ConnectionStatusProps {
  readonly entries: readonly ThreadEntry[];
  readonly connection: ThreadConnection;
  readonly onReconnect: () => void;
}

/** Says what the run waits for. While the conversation is interrupted, a button connects at once. */
export function ConnectionStatus({ entries, connection, onReconnect }: ConnectionStatusProps) {
  const status = useRef<HTMLSpanElement>(null);
  const isInterrupted = connection === 'reconnecting' || connection === 'unreadable';
  return (
    <>
      <span role="status" ref={status} tabIndex={-1}>
        {describeProgress(entries, connection)}
      </span>
      {isInterrupted && (
        <>
          {' '}
          <button
            type="button"
            onClick={() => {
              // The button goes away once the connection works. The status stays and keeps the focus.
              status.current?.focus();
              onReconnect();
            }}
          >
            Connect now
          </button>
        </>
      )}
    </>
  );
}
