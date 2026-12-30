import { useLayoutEffect, useRef } from 'react';
import type { Reading } from './useReading';

/** How close to the end still counts as being there. */
const END_MARGIN_PX = 24;

/** Keeps the newest entry in view while the reader is at the end, and never moves them otherwise. */
export function useScrollBox({ newest, isAtEnd, leaveEnd, returnToEnd }: Reading) {
  const box = useRef<HTMLDivElement>(null);

  useLayoutEffect(() => {
    if (isAtEnd && box.current) {
      box.current.scrollTop = box.current.scrollHeight;
    }
  }, [newest, isAtEnd]);

  const onScroll = () => {
    if (!box.current) {
      return;
    }
    const { scrollHeight, scrollTop, clientHeight } = box.current;
    if (scrollHeight - scrollTop - clientHeight > END_MARGIN_PX) {
      leaveEnd();
    } else {
      returnToEnd();
    }
  };
  return { box, onScroll };
}
