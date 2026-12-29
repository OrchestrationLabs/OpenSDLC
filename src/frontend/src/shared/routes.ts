/** Every URL of the UI. A pattern holds the parameters that the router fills in. */
export const START_PATH = '/';
export const CONNECTIVITY_PATH = '/connectivity';
export const RUN_PATTERN = '/runs/:runId';

export function runPath(runId: string): string {
  return `/runs/${encodeURIComponent(runId)}`;
}
