import { ok } from '../../../shared/api';
import type { SessionClient } from './sessionTypes';

/** Stands in for the API. The operator starts signed in, and any secret or link signs in again. */
export function createStubSessionClient(): SessionClient {
  const done = () => Promise.resolve(ok(undefined));
  const neverCalls = () => () => undefined;
  return {
    find: done,
    signIn: done,
    signInWithCode: done,
    signOut: done,
    onSignedOut: neverCalls,
    onChangedElsewhere: neverCalls,
  };
}
