import type { ApiClientMode } from '../../../shared/config/ApiClientMode';
import type { HealthStatus } from './HealthStatus';

/** Checks the API. Expected failures come back as a status, never as a rejection. */
export interface HealthClient {
  readonly mode: ApiClientMode;
  readonly check: (signal: AbortSignal) => Promise<HealthStatus>;
}
