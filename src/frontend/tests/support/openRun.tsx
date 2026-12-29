import { screen, within } from '@testing-library/react';
import { createStubRunClient, type RunClient } from '../../src/features/runs/api';
import { runPath } from '../../src/shared/routes';
import { renderApp } from './renderApp';
import { stubClients } from './stubClients';

export const RUN_ID = 'run-1';

/** Starts a run and opens its page. */
export async function openRun(runs: RunClient = createStubRunClient()) {
  await runs.start({ id: RUN_ID, objective: 'Send one notification' });
  renderApp(runPath(RUN_ID), stubClients({ runs }));
  await screen.findByRole('log');
  return runs;
}

/** The title of every entry the conversation shows. */
export function entries() {
  return within(screen.getByRole('log'))
    .queryAllByRole('listitem')
    .map((item) => within(item).getByRole('strong').textContent);
}
