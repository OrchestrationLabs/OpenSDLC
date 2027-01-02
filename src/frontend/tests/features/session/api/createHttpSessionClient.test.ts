import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import {
  createHttpSessionClient,
  SESSION_CHANNEL,
  SESSION_PATH,
} from '../../../../src/features/session/api';
import { type ApiClient, failed, ok } from '../../../../src/shared/api';
import { apiClientWith } from '../../../support/apiClientWith';

const signal = new AbortController().signal;
const TOKEN = 'token-1';
const OPEN = ok({ csrfToken: TOKEN });

let thisTab: BroadcastChannel;
let otherTab: BroadcastChannel;

beforeEach(() => {
  thisTab = new BroadcastChannel(SESSION_CHANNEL);
  otherTab = new BroadcastChannel(SESSION_CHANNEL);
});

afterEach(() => {
  thisTab.close();
  otherTab.close();
});

function clientWith(functions: Partial<ApiClient>) {
  return createHttpSessionClient(apiClientWith(functions), thisTab);
}

test.each([
  ['signIn', 'secret'],
  ['signInWithCode', 'code'],
] as const)('%s sends the %s in the body, never in the address', async (signIn, field) => {
  const post = vi.fn(() => Promise.resolve(OPEN));
  const setCsrfToken = vi.fn();

  await clientWith({ post, setCsrfToken })[signIn]('typed');

  expect(post).toHaveBeenCalledWith(SESSION_PATH, { [field]: 'typed' });
  expect(setCsrfToken).toHaveBeenCalledWith(TOKEN);
});

test('hands the token of an open session to the shared client', async () => {
  const setCsrfToken = vi.fn();
  const get = () => Promise.resolve(OPEN);

  await clientWith({ get, setCsrfToken }).find(signal);

  expect(setCsrfToken).toHaveBeenCalledWith(TOKEN);
});

test('a search that was given up leaves the token of a newer session alone', async () => {
  const setCsrfToken = vi.fn();
  const search = new AbortController();
  const get = () => {
    search.abort();
    return Promise.resolve(OPEN);
  };

  await clientWith({ get, setCsrfToken }).find(search.signal);

  expect(setCsrfToken).not.toHaveBeenCalled();
});

test('keeps no token when no session is open', async () => {
  const setCsrfToken = vi.fn();
  const get = () => Promise.resolve(failed('signed-out'));
  const client = clientWith({ get, setCsrfToken });

  await expect(client.find(signal)).resolves.toEqual(failed('signed-out'));
  expect(setCsrfToken).not.toHaveBeenCalled();
});

test('signs out by deleting the session', async () => {
  const remove = vi.fn(() => Promise.resolve(ok(undefined)));

  await clientWith({ delete: remove }).signOut();

  expect(remove).toHaveBeenCalledWith(SESSION_PATH);
});

test.each(['signIn', 'signInWithCode', 'signOut'] as const)(
  '%s tells the other tabs without the token',
  async (change) => {
    const received = new Promise((resolve) => {
      otherTab.onmessage = (event) => {
        resolve(event.data);
      };
    });
    const answer = () => Promise.resolve(OPEN);

    await clientWith({ post: answer, delete: answer })[change]('typed');

    await expect(received).resolves.toBeNull();
  },
);

test('hears of a change in another tab until it stops listening', async () => {
  const listener = vi.fn();
  const stop = clientWith({}).onChangedElsewhere(listener);

  otherTab.postMessage(null);
  await vi.waitFor(() => {
    expect(listener).toHaveBeenCalledOnce();
  });

  stop();
  const passed = new Promise((resolve) => {
    thisTab.onmessage = resolve;
  });
  otherTab.postMessage(null);
  await passed;
  expect(listener).toHaveBeenCalledOnce();
});
