import { useEffect, useId, useRef, type ReactNode } from 'react';
import type { Jump } from '../../hooks/useReading';
import type { StagePart } from '../../rules/splitIntoParts';
import { agentOf } from '../boardStages';

interface StageSectionProps {
  readonly part: StagePart;
  readonly result: string;
  readonly isOpen: boolean;
  /** Missing when the part cannot be folded. */
  readonly onOpen: ((isOpen: boolean) => void) | undefined;
  /** Set when the reader asked to come here. */
  readonly jump: Jump | undefined;
  readonly children: ReactNode;
}

/** One visit to a stage under its own heading. */
export function StageSection({
  part,
  result,
  isOpen,
  onOpen,
  jump,
  children,
}: StageSectionProps) {
  const titleId = useId();
  const title = useRef<HTMLHeadingElement>(null);
  const { name } = part.stage;
  const label = part.visit > 1 ? `${name}, visit ${String(part.visit)}` : name;

  useEffect(() => {
    if (jump) {
      title.current?.focus();
    }
  }, [jump]);

  return (
    <section className="stage-section" data-stage={name} aria-labelledby={titleId}>
      <header className="stage-section__header">
        <h3 id={titleId} ref={title} tabIndex={-1}>
          {onOpen ? (
            <button
              type="button"
              aria-expanded={isOpen}
              onClick={() => {
                onOpen(!isOpen);
              }}
            >
              {label}
            </button>
          ) : (
            label
          )}
        </h3>
        <p>
          {agentOf(name)} · {result}
        </p>
      </header>
      {isOpen && children}
    </section>
  );
}
