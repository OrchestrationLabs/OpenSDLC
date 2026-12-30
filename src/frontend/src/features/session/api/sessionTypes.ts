import type { ApiResult } from '../../../shared/api';

/** The open session as the API describes it. */
export interface Session {
  /** Every write sends it back. */
  readonly csrfToken: string;
}

/** Signs the operator in and out. The browser keeps the session itself in a cookie that no script can read. */
export interface SessionClient {
  /** Looks for a session that this browser already has. */
  readonly find: (signal: AbortSignal) => Promise<ApiResult<unknown>>;
  readonly signIn: (secret: string) => Promise<ApiResult<unknown>>;
  readonly signOut: () => Promise<ApiResult<unknown>>;
  /** Calls the listener when the API answers that no session is open. Call the returned function to stop. */
  readonly onSignedOut: (listener: () => void) => () => void;
}
