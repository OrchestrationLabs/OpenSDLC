import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import { SignInCommand } from '../../../../src/features/session/components/SignInCommand';

test('copies the command with the keyboard and says so', async () => {
  const user = userEvent.setup();
  render(<SignInCommand />);

  await user.tab();
  expect(screen.getByRole('button', { name: 'Copy' })).toHaveFocus();
  await user.keyboard('{Enter}');

  expect(await screen.findByText('Copied.')).toHaveAttribute('role', 'status');
  const command = await navigator.clipboard.readText();
  expect(command).toMatch(/ -- sign-in-link$/);
  expect(screen.getByText(command)).toBeVisible();
});

test('says when the browser refuses to copy', async () => {
  const user = userEvent.setup();
  render(<SignInCommand />);
  vi.spyOn(navigator.clipboard, 'writeText').mockRejectedValue(new Error('denied'));

  await user.click(screen.getByRole('button', { name: 'Copy' }));

  expect(await screen.findByRole('status')).toHaveTextContent('did not copy');
});
