import type { ApiFailure } from '../../../shared/api';

/** `expired` means that the session ended while a page was open. */
export type SessionState = 'checking' | 'unavailable' | 'signedOut' | 'expired' | 'signedIn';

export interface SessionControl {
  readonly state: SessionState;
  /** Why the last sign-in link opened no session, until the next attempt. */
  readonly linkFailure: ApiFailure | undefined;
  /** Looks for the session again after the API could not be asked. */
  readonly retry: () => void;
  /** Returns why it failed, or nothing. */
  readonly signIn: (secret: string) => Promise<ApiFailure | undefined>;
  /** Returns why it failed, or nothing. */
  readonly signOut: () => Promise<ApiFailure | undefined>;
}
