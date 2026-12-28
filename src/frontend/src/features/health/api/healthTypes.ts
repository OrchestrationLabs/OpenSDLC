import type { ApiClientMode } from '../../../shared/config/ApiClientMode';

export type UnavailableReason = 'unreachable' | 'timed-out' | 'unexpected-response';

export type HealthStatus =
  | { readonly kind: 'connected' }
  | { readonly kind: 'unavailable'; readonly reason: UnavailableReason };

/** Checks the API. Expected failures come back as a status, never as a rejection. */
export interface HealthClient {
  readonly mode: ApiClientMode;
  readonly check: (signal: AbortSignal) => Promise<HealthStatus>;
}

export interface HttpHealthClientOptions {
  readonly baseUrl: string;
  readonly fetch?: typeof fetch;
  readonly timeoutMs?: number;
}
