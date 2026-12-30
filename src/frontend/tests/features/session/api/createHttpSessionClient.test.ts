import { expect, test, vi } from 'vitest';
import { createHttpSessionClient, SESSION_PATH } from '../../../../src/features/session/api';
import { failed, ok } from '../../../../src/shared/api';
import { apiClientWith } from '../../../support/apiClientWith';

const signal = new AbortController().signal;
const OPEN = ok({ csrfToken: 'token-1' });

test('sends the secret in the body, never in the address', async () => {
  const post = vi.fn(() => Promise.resolve(OPEN));

  await createHttpSessionClient(apiClientWith({ post })).signIn('the-secret');

  expect(post).toHaveBeenCalledWith(SESSION_PATH, { secret: 'the-secret' });
});

test('hands the token of an open session to the shared client', async () => {
  const setCsrfToken = vi.fn();
  const get = () => Promise.resolve(OPEN);

  await createHttpSessionClient(apiClientWith({ get, setCsrfToken })).find(signal);

  expect(setCsrfToken).toHaveBeenCalledWith('token-1');
});

test('keeps no token when no session is open', async () => {
  const setCsrfToken = vi.fn();
  const get = () => Promise.resolve(failed('signed-out'));
  const client = createHttpSessionClient(apiClientWith({ get, setCsrfToken }));

  await expect(client.find(signal)).resolves.toEqual(failed('signed-out'));
  expect(setCsrfToken).not.toHaveBeenCalled();
});

test('signs out by deleting the session', async () => {
  const remove = vi.fn(() => Promise.resolve(ok(undefined)));

  await createHttpSessionClient(apiClientWith({ delete: remove })).signOut();

  expect(remove).toHaveBeenCalledWith(SESSION_PATH);
});
