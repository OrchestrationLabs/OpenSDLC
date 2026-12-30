import type { ThreadConnection, ThreadEntry } from '../api';
import { findRunState, type RunState } from '../rules/findRunState';

const PROGRESS: Record<RunState, string> = {
  running: 'The agent is working…',
  needsInput: 'The agent waits for your answer.',
  needsApproval: 'The plan waits for your approval.',
  completed: 'The agent finished. No file was changed.',
  failed: 'The agent stopped with an error. Start a new run to try again.',
};

const INTERRUPTIONS: Record<Exclude<ThreadConnection, 'live'>, string> = {
  connecting: 'Connecting to the conversation…',
  reconnecting: 'The connection was lost. Connecting again…',
  unreadable: 'Error: the API sent a message that this page cannot read. Newer messages are missing.',
  gone: 'This run is gone. It was removed, or the API restarted.',
};

/** Says in one line what the run waits for. */
export function describeProgress(
  entries: readonly ThreadEntry[],
  connection: ThreadConnection,
): string {
  return connection === 'live' ? PROGRESS[findRunState(entries)] : INTERRUPTIONS[connection];
}
