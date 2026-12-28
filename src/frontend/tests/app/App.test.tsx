import { render, screen } from '@testing-library/react';
import { expect, test } from 'vitest';
import { App } from '../../src/app/App';
import {
  API_BASE_URL_SETTING,
  DEFAULT_API_BASE_URL,
  RUNTIME_CONFIG_PATH,
} from '../../src/shared/config/apiDefaults';

test('checks the API when the configuration is valid', async () => {
  render(<App config={{ baseUrl: DEFAULT_API_BASE_URL, clientMode: 'stub' }} />);

  expect(await screen.findByText('Connected (stub)')).toBeVisible();
  expect(screen.queryByRole('alert')).not.toBeInTheDocument();
});

test('shows an error that names the setting when there is no valid configuration', () => {
  render(<App config={undefined} />);

  const alert = screen.getByRole('alert');
  expect(alert).toBeVisible();
  expect(alert).toHaveTextContent(RUNTIME_CONFIG_PATH);
  expect(alert).toHaveTextContent(API_BASE_URL_SETTING);
  expect(screen.queryByRole('status')).not.toBeInTheDocument();
});
