import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import { createStubRunClient } from '../../../../src/features/runs/api';
import { failed } from '../../../../src/shared/api';
import { START_PATH } from '../../../../src/shared/routes';
import { renderApp } from '../../../support/renderApp';
import { stubClients } from '../../../support/stubClients';

const OBJECTIVE = 'Send one notification';

async function submit(text: string) {
  const user = userEvent.setup();
  await user.type(await screen.findByLabelText('What should the agent plan?'), text);
  await user.tab();
  await user.keyboard('{Enter}');
}

test('starts a run with the keyboard and opens its conversation', async () => {
  renderApp(START_PATH, stubClients());

  await submit(OBJECTIVE);

  expect(await screen.findByRole('heading', { name: 'Planning conversation' })).toBeVisible();
  expect(screen.getByRole('article', { name: 'Card' })).toHaveTextContent(OBJECTIVE);
});

test('keeps the text after a failure and repeats the same id on a retry', async () => {
  const runs = createStubRunClient();
  const start = vi.spyOn(runs, 'start').mockResolvedValueOnce(failed('timed-out'));
  renderApp(START_PATH, stubClients({ runs }));

  await submit(OBJECTIVE);
  expect(await screen.findByRole('alert')).toHaveTextContent(/did not answer in time/);
  expect(screen.getByLabelText('What should the agent plan?')).toHaveValue(OBJECTIVE);
  await userEvent.click(screen.getByRole('button', { name: 'Start planning' }));

  expect(await screen.findByRole('heading', { name: 'Planning conversation' })).toBeVisible();
  expect(start.mock.calls[1]).toEqual(start.mock.calls[0]);
});

test('uses a new id when the text changed after a failure', async () => {
  const runs = createStubRunClient();
  const start = vi.spyOn(runs, 'start').mockResolvedValueOnce(failed('refused', 'Too short.'));
  renderApp(START_PATH, stubClients({ runs }));

  await submit(OBJECTIVE);
  expect(await screen.findByRole('alert')).toHaveTextContent('Too short.');
  await submit(' per event');

  await screen.findByRole('heading', { name: 'Planning conversation' });
  expect(start.mock.calls[1]?.[0].id).not.toBe(start.mock.calls[0]?.[0].id);
});
