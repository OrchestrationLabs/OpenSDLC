import type { Run } from './runTypes';

export const RUNS_PATH = '/runs';

export function runEndpoint(runId: string): string {
  return `${RUNS_PATH}/${encodeURIComponent(runId)}`;
}

export function eventsEndpoint(runId: string, after: number): string {
  return `${runEndpoint(runId)}/events?after=${String(after)}`;
}

function stageEndpoint(run: Run): string {
  return `${runEndpoint(run.id)}/stages/${encodeURIComponent(run.stage.id)}`;
}

export function messagesEndpoint(run: Run): string {
  return `${stageEndpoint(run)}/messages`;
}

export function approvalEndpoint(run: Run): string {
  return `${stageEndpoint(run)}/approval`;
}
