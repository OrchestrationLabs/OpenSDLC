import type { ThreadConnection, ThreadEntry } from '../api';
import { findRunState, type RunState } from '../rules/findRunState';

const PROGRESS: Record<RunState, string> = {
  running: 'The agent is working…',
  needsInput: 'The agent waits for your answer.',
  needsApproval: 'The plan waits for your approval.',
  completed: 'The agent finished. No file was changed.',
  failed: 'The agent stopped with an error. Start a new run to try again.',
};

/** Says in one line what the run waits for. */
export function describeProgress(
  entries: readonly ThreadEntry[],
  connection: ThreadConnection,
): string {
  if (connection === 'gone') {
    return 'This run is gone. The demo forgets its runs when the API restarts.';
  }
  if (connection === 'reconnecting') {
    return 'Connecting to the conversation…';
  }
  return PROGRESS[findRunState(entries)];
}
