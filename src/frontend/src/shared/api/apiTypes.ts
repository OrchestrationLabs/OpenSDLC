export type ApiFailureReason =
  | 'unreachable'
  | 'timed-out'
  | 'unexpected-response'
  | 'not-found'
  | 'refused'
  /** No session is open, or it ended. */
  | 'signed-out';

export interface ApiFailure {
  readonly kind: 'failed';
  readonly reason: ApiFailureReason;
  /** What the API said about a refusal, in words for the reader. */
  readonly detail?: string;
}

export type ApiResult<T> = { readonly kind: 'ok'; readonly value: T } | ApiFailure;

/** Calls the API. Expected failures come back as a result, never as a rejection. */
export interface ApiClient {
  readonly url: (path: string) => string;
  readonly get: (path: string, signal?: AbortSignal) => Promise<ApiResult<unknown>>;
  readonly post: (path: string, body: unknown) => Promise<ApiResult<unknown>>;
  readonly delete: (path: string) => Promise<ApiResult<unknown>>;
  /** Sends this token with every write from now on. */
  readonly setCsrfToken: (token: string) => void;
  /** Calls the listener each time the API answers that no session is open. Call the returned function to stop. */
  readonly onSignedOut: (listener: () => void) => () => void;
}

export interface ApiClientOptions {
  readonly baseUrl: string;
  readonly fetch?: typeof fetch;
  readonly timeoutMs?: number;
}
