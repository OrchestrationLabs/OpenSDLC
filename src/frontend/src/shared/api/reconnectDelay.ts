export const FIRST_RECONNECT_DELAY_MS = 2000;
export const LONGEST_RECONNECT_DELAY_MS = 30_000;
/** The part of a wait that chance decides. */
const RANDOM_SHARE = 0.5;

/** Returns the wait before the next try. It doubles with every failure in a row, up to the limit. */
export function reconnectDelay(failures: number): number {
  const longest = Math.min(FIRST_RECONNECT_DELAY_MS * 2 ** failures, LONGEST_RECONNECT_DELAY_MS);
  return longest * (1 - RANDOM_SHARE * Math.random());
}
