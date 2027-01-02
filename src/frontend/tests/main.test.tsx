import { readFileSync } from 'node:fs';
import { act, screen } from '@testing-library/react';
import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import { CODE_FRAGMENT, SESSION_PATH } from '../src/features/session/api';
import { PROBLEM_TYPE, SIGNED_OUT_STATUS } from '../src/shared/api';
import { DEFAULT_API_BASE_URL, RUNTIME_CONFIG_PATH } from '../src/shared/config/configSettings';
import { START_PATH } from '../src/shared/routes';
import { CODE, DEAD_LINK } from './support/FakeSessionClient';

const PAGE = readFileSync('index.html', 'utf8');
const SHIPPED_CONFIG = readFileSync(`public${RUNTIME_CONFIG_PATH}`, 'utf8');

type Answer = (init?: RequestInit) => Response;

/** Loads the page from `index.html`. The API answers once the returned function hands over the configuration. */
function openPage(answer: Answer) {
  let sendConfig: (response: Response) => void = () => undefined;
  const config = new Promise<Response>((resolve) => {
    sendConfig = resolve;
  });
  const fetch = vi.fn((address: string, init?: RequestInit) =>
    address === RUNTIME_CONFIG_PATH ? config : Promise.resolve(answer(init)),
  );
  vi.stubGlobal('fetch', fetch);
  document.body.innerHTML = new DOMParser().parseFromString(PAGE, 'text/html').body.innerHTML;

  const started = import('../src/main');
  const answerConfig = async () => {
    await act(async () => {
      sendConfig(new Response(SHIPPED_CONFIG));
      await started;
    });
  };
  return { fetch, answerConfig };
}

beforeEach(() => {
  vi.resetModules();
});

afterEach(() => {
  vi.unstubAllGlobals();
  window.history.replaceState(null, '', START_PATH);
});

test('shows that the page is loading until the configuration arrives', async () => {
  const { answerConfig } = openPage(() => Response.json({ csrfToken: '' }));
  expect(screen.getByRole('status')).toHaveTextContent('Loading…');

  await answerConfig();

  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
  expect(screen.queryByText('Loading…')).not.toBeInTheDocument();
});

test('a sign-in link opens a session, and its code leaves the address before anything loads', async () => {
  window.history.replaceState(null, '', `${START_PATH}${CODE_FRAGMENT}${CODE}`);
  const { fetch, answerConfig } = openPage(() => Response.json({ csrfToken: '' }));
  await vi.waitFor(() => {
    expect(fetch).toHaveBeenCalledOnce();
  });
  expect(window.location.href).not.toContain(CODE);

  await answerConfig();

  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
  expect(fetch).toHaveBeenCalledWith(
    `${DEFAULT_API_BASE_URL}${SESSION_PATH}`,
    expect.objectContaining({ method: 'POST', body: JSON.stringify({ code: CODE }) }),
  );
  const withCode = fetch.mock.calls.filter((call) => JSON.stringify(call).includes(CODE));
  expect(withCode).toHaveLength(1);
});

/** The API gives one answer for a used, an expired and a wrong code. */
test('a link that does not work says so and asks for the secret', async () => {
  window.history.replaceState(null, '', `${START_PATH}${CODE_FRAGMENT}used-code`);
  const { answerConfig } = openPage((init) =>
    init?.method === 'POST'
      ? new Response(JSON.stringify({ detail: DEAD_LINK }), {
          status: 403,
          headers: { 'Content-Type': PROBLEM_TYPE },
        })
      : new Response(null, { status: SIGNED_OUT_STATUS }),
  );

  await answerConfig();

  expect(await screen.findByRole('alert')).toHaveTextContent(DEAD_LINK);
  expect(screen.getByLabelText('Secret')).toBeVisible();
});
