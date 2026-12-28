import { readFileSync } from 'node:fs';
import { screen } from '@testing-library/react';
import { afterEach, expect, test, vi } from 'vitest';
import { HEALTHY_STATUS } from '../src/features/health/api/healthEndpoint';
import { RUNTIME_CONFIG_PATH } from '../src/shared/config/apiSettings';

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
  vi.stubGlobal('fetch', (input: string) =>
    input === RUNTIME_CONFIG_PATH
      ? config
      : Promise.resolve(Response.json({ status: HEALTHY_STATUS })),
  );
  document.body.innerHTML = new DOMParser().parseFromString(PAGE, 'text/html').body.innerHTML;

  const started = import('../src/main');
  expect(screen.getByRole('status')).toHaveTextContent('Loading…');

  answerConfig(new Response(SHIPPED_CONFIG));
  await started;
  expect(await screen.findByText('Connected')).toBeVisible();
  expect(screen.queryByText('Loading…')).not.toBeInTheDocument();
});
