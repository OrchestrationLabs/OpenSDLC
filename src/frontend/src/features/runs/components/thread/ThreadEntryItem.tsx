import { memo } from 'react';
import type { ThreadEntry } from '../../api';
import { describeEntry } from './describeEntry';
import { Patch } from './Patch';

interface ThreadEntryItemProps {
  readonly entry: ThreadEntry;
  readonly isOpenQuestion: boolean;
}

function authorOf(entry: ThreadEntry): string {
  switch (entry.kind) {
    case 'answer':
    case 'note':
    case 'planApproved':
      return 'You';
    case 'stageEntered':
    case 'agentStopped':
      return 'OpenSDLC';
    default:
      return entry.isSimulated ? 'Agent (simulated)' : 'Agent';
  }
}

function EntryText({ entry }: { readonly entry: ThreadEntry }) {
  if (entry.text === null) {
    return null;
  }
  return entry.kind === 'patch' ? (
    <Patch text={entry.text} />
  ) : (
    <p className="thread-entry__text">{entry.text}</p>
  );
}

/** Renders again only when its entry changes, so a long conversation stays fast while it grows. */
export const ThreadEntryItem = memo(function ThreadEntryItem({
  entry,
  isOpenQuestion,
}: ThreadEntryItemProps) {
  return (
    <li className="thread-entry" data-kind={entry.kind}>
      <p className="thread-entry__header">
        <strong>{describeEntry(entry, isOpenQuestion)}</strong>
        <span>{authorOf(entry)}</span>
        <time dateTime={entry.time}>{new Date(entry.time).toLocaleTimeString()}</time>
      </p>
      <EntryText entry={entry} />
    </li>
  );
});
