import { THREAD_FILTERS, type ThreadFilter } from './threadFilters';

interface ThreadFilterBarProps {
  readonly selected: ThreadFilter;
  readonly onSelect: (filter: ThreadFilter) => void;
}

export function ThreadFilterBar({ selected, onSelect }: ThreadFilterBarProps) {
  return (
    <div className="thread-filters" role="group" aria-label="Show">
      {THREAD_FILTERS.map((filter) => (
        <button
          key={filter}
          type="button"
          aria-pressed={filter === selected}
          onClick={() => {
            onSelect(filter);
          }}
        >
          {filter}
        </button>
      ))}
    </div>
  );
}
