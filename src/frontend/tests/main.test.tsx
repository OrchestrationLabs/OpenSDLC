import { readFileSync } from 'node:fs';
import { screen } from '@testing-library/react';
import { afterEach, expect, test, vi } from 'vitest';
import { RUNTIME_CONFIG_PATH } from '../src/shared/config/configSettings';

const PAGE = readFileSync('index.html', 'utf8');
const SHIPPED_CONFIG = readFileSync(`public${RUNTIME_CONFIG_PATH}`, 'utf8');

afterEach(() => {
  vi.unstubAllGlobals();
});

test('shows that the page is loading until the configuration arrives', async () => {
  let answerConfig: (response: Response) => void = () => undefined;
  const config = new Promise<Response>((resolve) => {
    answerConfig = resolve;
  });
  vi.stubGlobal('fetch', (address: string) =>
    address === RUNTIME_CONFIG_PATH ? config : Promise.resolve(Response.json({ csrfToken: '' })),
  );
  document.body.innerHTML = new DOMParser().parseFromString(PAGE, 'text/html').body.innerHTML;

  const started = import('../src/main');
  expect(screen.getByRole('status')).toHaveTextContent('Loading…');

  answerConfig(new Response(SHIPPED_CONFIG));
  await started;
  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
  expect(screen.queryByText('Loading…')).not.toBeInTheDocument();
});
