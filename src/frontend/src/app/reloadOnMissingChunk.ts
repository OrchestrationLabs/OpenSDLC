const RELOADED_AT_KEY = 'opensdlc.reloaded-at';
/** A second failure within this time is not caused by an older build. */
export const RELOAD_PAUSE_MS = 60_000;

/** Vite raises this event when a page's code cannot be loaded, as after a new build. */
export const MISSING_CHUNK_EVENT = 'vite:preloadError';

/** Reloads the page once when its build is older than the one on the server. */
export function reloadOnMissingChunk(reload: () => void): void {
  window.addEventListener(MISSING_CHUNK_EVENT, () => {
    const reloadedAt = Number(sessionStorage.getItem(RELOADED_AT_KEY));
    if (Date.now() - reloadedAt > RELOAD_PAUSE_MS) {
      sessionStorage.setItem(RELOADED_AT_KEY, String(Date.now()));
      reload();
    }
  });
}
