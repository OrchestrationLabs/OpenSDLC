import type { UnavailableReason } from './UnavailableReason';

export type HealthStatus =
  | { readonly kind: 'connected' }
  | { readonly kind: 'unavailable'; readonly reason: UnavailableReason };
