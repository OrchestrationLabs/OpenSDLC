import { afterEach, expect, test, vi } from 'vitest';
import { reconnectDelay } from '../../../src/shared/api';

afterEach(() => {
  vi.restoreAllMocks();
});

test.each([
  [0, 0, 2000],
  [0, 0.5, 1500],
  [1, 0.5, 3000],
  [20, 0, 30_000],
  [20, 0.5, 22_500],
])('after %i failures and with chance at %d it waits %i ms', (failures, chance, expected) => {
  vi.spyOn(Math, 'random').mockReturnValue(chance);

  expect(reconnectDelay(failures)).toBe(expected);
});
