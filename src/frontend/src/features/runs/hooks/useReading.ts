import { useState } from 'react';
import type { ThreadEntry } from '../api';
import { splitIntoParts } from '../rules/splitIntoParts';
import { filterParts, isFiltering, NO_FILTER, type ThreadFilter } from '../rules/threadFilter';

/** Where the reader left the end of the conversation. */
interface LeftEnd {
  readonly sequence: number;
  readonly partId: number | undefined;
}

/** A request to show one part. A new object repeats it. */
export interface Jump {
  readonly partId: number;
}

/**
 * Holds what one reader sees of a conversation: the filter, the opened parts and their place.
 * Nothing here changes the run or who receives a message.
 */
export function useReading(entries: readonly ThreadEntry[]) {
  const [filter, setFilter] = useState(NO_FILTER);
  const [opened, setOpened] = useState<ReadonlyMap<number, boolean>>(new Map());
  const [leftEnd, setLeftEnd] = useState<LeftEnd>();
  const [jump, setJump] = useState<Jump>();

  const parts = splitIntoParts(entries);
  const shown = filterParts(parts, filter);
  const lastPartId = parts.at(-1)?.id;
  const newest = shown.at(-1)?.entries.at(-1)?.sequence ?? 0;

  const open = (partId: number, isOpen: boolean) => {
    setOpened((current) => new Map(current).set(partId, isOpen));
  };
  const leaveEnd = () => {
    setLeftEnd((left) => left ?? { sequence: entries.length, partId: lastPartId });
  };
  const returnToEnd = () => {
    if (leftEnd?.partId !== undefined && leftEnd.partId !== lastPartId) {
      open(leftEnd.partId, true);
    }
    setLeftEnd(undefined);
  };

  return {
    parts,
    shown,
    filter,
    jump,
    newest,
    isAtEnd: leftEnd === undefined,
    hasNew: leftEnd !== undefined && newest > leftEnd.sequence,
    /** An earlier part is folded until the reader opens it, or while they still read it. */
    isOpen: (partId: number) =>
      isFiltering(filter) ||
      partId === lastPartId ||
      (opened.get(partId) ?? partId === leftEnd?.partId),
    canFold: (partId: number) => !isFiltering(filter) && partId !== lastPartId,
    open,
    leaveEnd,
    returnToEnd,
    choose: (chosen: ThreadFilter) => {
      setJump(undefined);
      setFilter(chosen);
    },
    /** Opens the latest visit to a stage and moves the reader there. */
    goTo: (stageName: string) => {
      const part = parts.findLast((candidate) => candidate.stage.name === stageName);
      if (part) {
        setFilter(NO_FILTER);
        if (part.id !== lastPartId) {
          open(part.id, true);
          leaveEnd();
        }
        setJump({ partId: part.id });
      }
    },
  };
}

export type Reading = ReturnType<typeof useReading>;
