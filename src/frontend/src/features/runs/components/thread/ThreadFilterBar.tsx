import type { StagePart } from '../../rules/splitIntoParts';
import { ENTRY_FILTERS, type ThreadFilter } from '../../rules/threadFilter';

const EVERY_STAGE = '';

interface ThreadFilterBarProps {
  readonly parts: readonly StagePart[];
  readonly selected: ThreadFilter;
  readonly onSelect: (filter: ThreadFilter) => void;
}

/** Hides entries. It changes nothing else. */
export function ThreadFilterBar({ parts, selected, onSelect }: ThreadFilterBarProps) {
  const stageNames = [...new Set(parts.map((part) => part.stage.name))];
  return (
    <div className="thread-filters" role="group" aria-label="Show">
      {ENTRY_FILTERS.map((entries) => (
        <button
          key={entries}
          type="button"
          aria-pressed={entries === selected.entries}
          onClick={() => {
            onSelect({ ...selected, entries });
          }}
        >
          {entries}
        </button>
      ))}
      {stageNames.length > 1 && (
        <label>
          Stage{' '}
          <select
            value={selected.stageName ?? EVERY_STAGE}
            onChange={({ target }) => {
              onSelect({
                ...selected,
                stageName: target.value === EVERY_STAGE ? null : target.value,
              });
            }}
          >
            <option value={EVERY_STAGE}>All stages</option>
            {stageNames.map((name) => (
              <option key={name}>{name}</option>
            ))}
          </select>
        </label>
      )}
    </div>
  );
}
