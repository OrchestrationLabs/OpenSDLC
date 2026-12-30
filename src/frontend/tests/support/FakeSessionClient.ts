import type { SessionClient } from '../../src/features/session/api';
import { type ApiResult, failed, ok } from '../../src/shared/api';

export const SECRET = 'the-secret';
export const WRONG_SECRET = 'This is not the secret of this installation.';

/** A session that accepts one secret and that the test can end. */
export class FakeSessionClient implements SessionClient {
  private readonly listeners = new Set<() => void>();
  private isOpen: boolean;

  constructor(isOpen: boolean) {
    this.isOpen = isOpen;
  }

  readonly find = (): Promise<ApiResult<unknown>> =>
    Promise.resolve(this.isOpen ? ok(undefined) : failed('signed-out'));

  readonly signIn = (secret: string): Promise<ApiResult<unknown>> => {
    this.isOpen = secret === SECRET;
    return Promise.resolve(this.isOpen ? ok(undefined) : failed('refused', WRONG_SECRET));
  };

  readonly signOut = (): Promise<ApiResult<unknown>> => {
    this.isOpen = false;
    return Promise.resolve(ok(undefined));
  };

  readonly onSignedOut = (listener: () => void) => {
    this.listeners.add(listener);
    return () => {
      this.listeners.delete(listener);
    };
  };

  /** The API ends the session, and the next request finds out. */
  expire() {
    this.isOpen = false;
    this.listeners.forEach((listener) => {
      listener();
    });
  }
}
