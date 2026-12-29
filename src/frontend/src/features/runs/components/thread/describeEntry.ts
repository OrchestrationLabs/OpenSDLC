import type { ThreadEntry } from '../../api';

/** Names an entry, with its revision or the state of its question. */
export function describeEntry(entry: ThreadEntry, isOpenQuestion: boolean): string {
  switch (entry.kind) {
    case 'plan':
      return `Plan, revision ${String(entry.revision)}`;
    case 'question':
      return isOpenQuestion ? 'Question, waiting for your answer' : 'Question, closed';
    case 'answer':
      return 'Answer';
    case 'note':
      return 'Note';
    case 'stageFinished':
      return `${entry.stage.name} finished`;
    case 'planApproved':
      return `Plan revision ${String(entry.revision)} approved`;
    case 'stageEntered':
      return `${entry.stage.name} started`;
    case 'patch':
      return 'Proposed patch';
    case 'agentStopped':
      return 'The agent stopped with an error';
  }
}
