import { afterEach, expect, test, vi } from 'vitest';
import {
  MISSING_CHUNK_EVENT,
  RELOAD_PAUSE_MS,
  reloadOnMissingChunk,
} from '../../src/app/reloadOnMissingChunk';

afterEach(() => {
  vi.useRealTimers();
});

test('reloads once when code is missing, and again only after a pause', () => {
  vi.useFakeTimers();
  const reload = vi.fn();
  reloadOnMissingChunk(reload);

  window.dispatchEvent(new Event(MISSING_CHUNK_EVENT));
  window.dispatchEvent(new Event(MISSING_CHUNK_EVENT));
  expect(reload).toHaveBeenCalledTimes(1);

  vi.advanceTimersByTime(RELOAD_PAUSE_MS + 1);
  window.dispatchEvent(new Event(MISSING_CHUNK_EVENT));
  expect(reload).toHaveBeenCalledTimes(2);
});
