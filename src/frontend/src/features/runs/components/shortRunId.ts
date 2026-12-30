const SHORT_ID_LENGTH = 8;

/** The name of a card until cards have keys of their own. */
export function shortRunId(runId: string): string {
  return `Run ${runId.slice(0, SHORT_ID_LENGTH)}`;
}
