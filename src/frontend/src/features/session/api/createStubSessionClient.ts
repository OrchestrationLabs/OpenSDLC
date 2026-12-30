import { ok } from '../../../shared/api';
import type { SessionClient } from './sessionTypes';

/** Stands in for the API. The operator starts signed in, and any secret signs in again. */
export function createStubSessionClient(): SessionClient {
  const done = () => Promise.resolve(ok(undefined));
  return { find: done, signIn: done, signOut: done, onSignedOut: () => () => undefined };
}
