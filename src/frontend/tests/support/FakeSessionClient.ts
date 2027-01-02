import type { SessionClient } from '../../src/features/session/api';
import { type ApiResult, failed, ok } from '../../src/shared/api';

export const SECRET = 'the-secret';
export const WRONG_SECRET = 'This is not the secret of this installation.';

export const CODE = 'fresh-code';
export const DEAD_LINK = 'This sign-in link does not work any more.';

/** A session that accepts one secret or one code, and that the test can end or change from another tab. */
export class FakeSessionClient implements SessionClient {
  private readonly listeners = new Set<() => void>();
  private readonly tabListeners = new Set<() => void>();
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

  readonly signInWithCode = (code: string): Promise<ApiResult<unknown>> => {
    this.isOpen ||= code === CODE;
    return Promise.resolve(code === CODE ? ok(undefined) : failed('refused', DEAD_LINK));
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

  readonly onChangedElsewhere = (listener: () => void) => {
    this.tabListeners.add(listener);
    return () => {
      this.tabListeners.delete(listener);
    };
  };

  /** Another tab signs in or out. */
  changeElsewhere(isOpen: boolean) {
    this.isOpen = isOpen;
    this.tabListeners.forEach((listener) => {
      listener();
    });
  }

  /** The API ends the session, and the next request finds out. */
  expire() {
    this.isOpen = false;
    this.listeners.forEach((listener) => {
      listener();
    });
  }
}
