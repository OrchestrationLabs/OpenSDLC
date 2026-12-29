import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test } from 'vitest';
import { App } from '../../src/app/App';
import { API_BASE_URL_SETTING, RUNTIME_CONFIG_PATH } from '../../src/shared/config/configSettings';
import { CONNECTIVITY_PATH, START_PATH } from '../../src/shared/routes';
import { renderApp } from '../support/renderApp';
import { stubClients } from '../support/stubClients';

test.each([
  [START_PATH, 'Start a run'],
  [CONNECTIVITY_PATH, 'API connectivity'],
  ['/nowhere', 'Page not found'],
])('shows the page for %s', async (address, heading) => {
  renderApp(address, stubClients());

  expect(await screen.findByRole('heading', { name: heading })).toBeVisible();
});

test('opens another page from the navigation', async () => {
  renderApp(START_PATH, stubClients());

  await userEvent.click(await screen.findByRole('link', { name: 'API connectivity' }));

  expect(await screen.findByText('Connected (stub)')).toBeVisible();
});

test('shows an error that names the setting when there is no valid configuration', () => {
  render(<App router={undefined} />);

  const alert = screen.getByRole('alert');
  expect(alert).toBeVisible();
  expect(alert).toHaveTextContent(RUNTIME_CONFIG_PATH);
  expect(alert).toHaveTextContent(API_BASE_URL_SETTING);
  expect(screen.queryByRole('status')).not.toBeInTheDocument();
});
