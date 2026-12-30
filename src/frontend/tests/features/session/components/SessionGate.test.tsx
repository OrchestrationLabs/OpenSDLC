import { act, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import { failed } from '../../../../src/shared/api';
import { CONNECTIVITY_PATH, START_PATH } from '../../../../src/shared/routes';
import { FakeSessionClient, SECRET, WRONG_SECRET } from '../../../support/FakeSessionClient';
import { renderApp } from '../../../support/renderApp';
import { stubClients } from '../../../support/stubClients';

const OBJECTIVE = 'What should the agent plan?';

function openStartPage(isSignedIn: boolean) {
  const session = new FakeSessionClient(isSignedIn);
  renderApp(START_PATH, stubClients({ session }));
  return session;
}

test('signs in with the keyboard after a wrong secret', async () => {
  const user = userEvent.setup();
  openStartPage(false);
  const field = await screen.findByLabelText('Secret');
  expect(field).toHaveFocus();
  expect(field).toHaveAttribute('type', 'password');
  expect(screen.queryByRole('heading', { name: 'Start a run' })).not.toBeInTheDocument();

  await user.keyboard('guess{Enter}');
  expect(await screen.findByRole('alert')).toHaveTextContent(WRONG_SECRET);

  await user.clear(field);
  await user.keyboard(`${SECRET}{Enter}`);
  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
  expect(screen.queryByLabelText('Secret')).not.toBeInTheDocument();
});

test('an expired session asks for the secret and keeps the unsent text', async () => {
  const user = userEvent.setup();
  const session = openStartPage(true);
  await user.type(await screen.findByLabelText(OBJECTIVE), 'Unsent text');

  act(() => {
    session.expire();
  });
  expect(screen.getByRole('alert')).toHaveTextContent('Your session ended');
  expect(screen.getByLabelText(OBJECTIVE)).not.toBeVisible();

  await user.type(screen.getByLabelText('Secret'), `${SECRET}{Enter}`);
  expect(await screen.findByLabelText(OBJECTIVE)).toBeVisible();
  expect(screen.getByLabelText(OBJECTIVE)).toHaveValue('Unsent text');
});

test('signing out removes the page and calls it no error', async () => {
  openStartPage(true);

  await userEvent.click(await screen.findByRole('button', { name: 'Sign out' }));

  expect(await screen.findByLabelText('Secret')).toBeVisible();
  expect(screen.queryByLabelText(OBJECTIVE)).not.toBeInTheDocument();
  expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  expect(screen.queryByRole('button', { name: 'Sign out' })).not.toBeInTheDocument();
});

test('a failed sign-out says that the operator is still signed in', async () => {
  const session = new FakeSessionClient(true);
  vi.spyOn(session, 'signOut').mockResolvedValue(failed('unreachable'));
  renderApp(START_PATH, stubClients({ session }));

  await userEvent.click(await screen.findByRole('button', { name: 'Sign out' }));

  expect(await screen.findByRole('alert')).toHaveTextContent('You are still signed in.');
  expect(screen.getByLabelText(OBJECTIVE)).toBeVisible();
});

test('asks again for the session after the API could not be reached', async () => {
  const session = new FakeSessionClient(true);
  vi.spyOn(session, 'find').mockResolvedValueOnce(failed('unreachable'));
  renderApp(START_PATH, stubClients({ session }));

  await userEvent.click(await screen.findByRole('button', { name: 'Retry' }));

  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
});

test('shows the connectivity page without a session', async () => {
  renderApp(CONNECTIVITY_PATH, stubClients({ session: new FakeSessionClient(false) }));

  expect(await screen.findByText('Connected (stub)')).toBeVisible();
  expect(screen.queryByLabelText('Secret')).not.toBeInTheDocument();
});

test('the stub client signs in again with any secret', async () => {
  const user = userEvent.setup();
  renderApp(START_PATH, stubClients());
  await user.click(await screen.findByRole('button', { name: 'Sign out' }));

  await user.type(await screen.findByLabelText('Secret'), 'anything{Enter}');

  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
});
