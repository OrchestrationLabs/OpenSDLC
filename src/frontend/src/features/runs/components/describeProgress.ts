import type { ThreadConnection, ThreadEntry } from '../api';
import { findOpenQuestion } from './findOpenQuestion';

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
  if (findOpenQuestion(entries)) {
    return 'The agent waits for your answer.';
  }
  return entries.some((entry) => entry.kind === 'stageFinished')
    ? 'The agent finished. No plan is approved.'
    : 'The agent is working…';
}
