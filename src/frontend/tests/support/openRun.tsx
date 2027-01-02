import { screen, within } from '@testing-library/react';
import { createStubRunClient, type RunClient } from '../../src/features/runs/api';
import { runPath } from '../../src/shared/routes';
import { renderApp } from './renderApp';
import { stubClients } from './stubClients';

export const RUN_ID = 'run-1';

/** The label of the text field, which names who receives the message. */
export const ANSWER_FIELD = 'To: Planning agent · Run run-1';
export const PLANNING_NOTE_FIELD = 'Note on Run run-1 · Planning';
export const IMPLEMENTATION_NOTE_FIELD = 'Note on Run run-1 · Implementation';

/** Starts a run and opens its page. */
export async function openRun(
  runs: RunClient = createStubRunClient(),
  objective = 'Send one notification',
) {
  await runs.start({ id: RUN_ID, objective });
  renderApp(runPath(RUN_ID), stubClients({ runs }));
  await screen.findByRole('log');
  return runs;
}

/** One stage of the conversation. */
export function stageSection(name: string) {
  return within(screen.getByRole('log')).getByRole('region', { name });
}

/** The title of every entry the conversation shows. */
export function entries() {
  return within(screen.getByRole('log'))
    .queryAllByRole('listitem')
    .map((item) => within(item).getByRole('strong').textContent);
}
