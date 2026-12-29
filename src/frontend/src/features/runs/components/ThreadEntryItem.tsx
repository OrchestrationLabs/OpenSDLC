import type { ThreadEntry } from '../api';
import { describeEntry } from './describeEntry';

interface ThreadEntryItemProps {
  readonly entry: ThreadEntry;
  readonly isOpenQuestion: boolean;
}

function authorOf(entry: ThreadEntry): string {
  if (entry.kind === 'answer' || entry.kind === 'note') {
    return 'You';
  }
  return entry.isSimulated ? 'Agent (simulated)' : 'Agent';
}

export function ThreadEntryItem({ entry, isOpenQuestion }: ThreadEntryItemProps) {
  return (
    <li className="thread-entry" data-kind={entry.kind}>
      <p className="thread-entry__header">
        <strong>{describeEntry(entry, isOpenQuestion)}</strong>
        <span>{authorOf(entry)}</span>
        <time dateTime={entry.time}>{new Date(entry.time).toLocaleTimeString()}</time>
      </p>
      {entry.text !== null && <p className="thread-entry__text">{entry.text}</p>}
    </li>
  );
}
