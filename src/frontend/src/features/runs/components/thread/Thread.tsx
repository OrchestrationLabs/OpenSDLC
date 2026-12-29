import { useState } from 'react';
import type { ThreadEntry } from '../../api';
import { findOpenQuestion } from '../../rules/findOpenQuestion';
import './Thread.css';
import { ThreadEntryItem } from './ThreadEntryItem';
import { ThreadFilterBar } from './ThreadFilterBar';
import { matchesFilter, type ThreadFilter } from './threadFilters';

/** Shows the conversation in order. A filter hides entries and changes nothing else. */
export function Thread({ entries }: { readonly entries: readonly ThreadEntry[] }) {
  const [filter, setFilter] = useState<ThreadFilter>('All');
  const openQuestion = findOpenQuestion(entries);
  return (
    <>
      <ThreadFilterBar selected={filter} onSelect={setFilter} />
      <ol className="thread" role="log" aria-label="Conversation">
        {entries
          .filter((entry) => matchesFilter(entry, filter))
          .map((entry) => (
            <ThreadEntryItem
              key={entry.sequence}
              entry={entry}
              isOpenQuestion={entry === openQuestion}
            />
          ))}
      </ol>
    </>
  );
}
