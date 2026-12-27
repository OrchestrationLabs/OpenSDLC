import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import { CONNECTED, createStubHealthClient, unavailable } from '../../../../src/features/health/api';
import { ConnectivityPage } from '../../../../src/features/health/pages/ConnectivityPage';
import { createPendingHealthClient } from '../../../support/createPendingHealthClient';

const DOWN = unavailable('unreachable');

function status() {
  return within(screen.getByRole('status'));
}

test('shows connected when the health check succeeds', async () => {
  render(<ConnectivityPage client={createStubHealthClient(CONNECTED)} />);

  expect(await status().findByText('Connected (stub)')).toBeVisible();
  expect(screen.getByRole('button', { name: 'Check again' })).toBeVisible();
});

test('shows unavailable with a retry control when the health check fails', async () => {
  render(<ConnectivityPage client={createStubHealthClient(DOWN)} />);

  expect(await status().findByText('Unavailable (stub)')).toBeVisible();
  expect(screen.getByRole('button', { name: 'Retry' })).toBeVisible();
});

test('recovers from unavailable to connected with the keyboard alone', async () => {
  const user = userEvent.setup();
  render(<ConnectivityPage client={createStubHealthClient(DOWN, CONNECTED)} />);
  await status().findByText('Unavailable (stub)');

  await user.tab();
  expect(screen.getByRole('button', { name: 'Retry' })).toHaveFocus();
  await user.keyboard('{Enter}');

  expect(await status().findByText('Connected (stub)')).toBeVisible();
  expect(screen.getByRole('button', { name: 'Check again' })).toHaveFocus();
});

test('stays unavailable when the retry fails too', async () => {
  const user = userEvent.setup();
  const client = createStubHealthClient(DOWN);
  const check = vi.spyOn(client, 'check');
  render(<ConnectivityPage client={client} />);
  await status().findByText('Unavailable (stub)');

  await user.click(screen.getByRole('button', { name: 'Retry' }));

  await waitFor(() => {
    expect(check).toHaveBeenCalledTimes(2);
  });
  expect(await status().findByText('Unavailable (stub)')).toBeVisible();
});

test('reports a check in progress and ignores the retry control until it ends', async () => {
  const user = userEvent.setup();
  const client = createPendingHealthClient();
  render(<ConnectivityPage client={client} />);
  const button = screen.getByRole('button', { name: 'Check again' });

  await user.click(button);

  expect(status().getByText('Checking')).toBeVisible();
  expect(button).toHaveAttribute('aria-disabled', 'true');
  expect(client.check).toHaveBeenCalledTimes(1);
});
