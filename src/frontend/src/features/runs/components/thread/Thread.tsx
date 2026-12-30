import type { ThreadEntry } from '../../api';
import type { Reading } from '../../hooks/useReading';
import { useScrollBox } from '../../hooks/useScrollBox';
import '../stageAccent.css';
import { describeResult } from './describeResult';
import { StageSection } from './StageSection';
import './Thread.css';
import { ThreadEntryItem } from './ThreadEntryItem';
import { ThreadFilterBar } from './ThreadFilterBar';

interface ThreadProps {
  readonly reading: Reading;
  readonly openQuestion: ThreadEntry | undefined;
}

/** Shows the whole conversation in order, divided by stage. */
export function Thread({ reading, openQuestion }: ThreadProps) {
  const { parts, shown, jump } = reading;
  const { box, onScroll } = useScrollBox(reading);
  const lastPart = parts.at(-1);
  return (
    <>
      <ThreadFilterBar parts={parts} selected={reading.filter} onSelect={reading.choose} />
      <div className="thread-box">
        <div
          className="thread"
          role="log"
          aria-label="Conversation"
          tabIndex={0}
          ref={box}
          onScroll={onScroll}
        >
          {shown.length === 0 && <p>{parts.length === 0 ? 'No messages yet.' : 'No message matches the filter.'}</p>}
          {shown.map((part) => (
            <StageSection
              key={part.id}
              part={part}
              result={describeResult(parts.find(({ id }) => id === part.id) ?? part)}
              isOpen={reading.isOpen(part.id)}
              onOpen={
                reading.canFold(part.id)
                  ? (isOpen) => {
                      reading.open(part.id, isOpen);
                    }
                  : undefined
              }
              jump={jump?.partId === part.id ? jump : undefined}
            >
              <ol aria-live={part.id === lastPart?.id ? undefined : 'off'}>
                {part.entries.map((entry) => (
                  <ThreadEntryItem
                    key={entry.sequence}
                    entry={entry}
                    isOpenQuestion={entry === openQuestion}
                  />
                ))}
              </ol>
            </StageSection>
          ))}
        </div>
        {reading.hasNew && (
          <button
            type="button"
            className="thread-box__new"
            onClick={() => {
              reading.returnToEnd();
              box.current?.focus({ preventScroll: true });
            }}
          >
            New messages
          </button>
        )}
      </div>
    </>
  );
}
