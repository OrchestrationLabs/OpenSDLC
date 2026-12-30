import type { StagePart } from '../../rules/splitIntoParts';

/** Says in a few words how a visit to a stage ended, or that it has not. */
export function describeResult({ entries }: StagePart): string {
  const last = entries.findLast((entry) => entry.kind !== 'note');
  switch (last?.kind) {
    case 'planApproved':
      return `Plan revision ${String(last.revision)} approved`;
    case 'stageFinished':
      return 'Finished';
    case 'agentStopped':
      return 'Stopped with an error';
    default:
      return 'In progress';
  }
}
