import type { HealthStatus, UnavailableReason } from './healthTypes';

export const CONNECTED: HealthStatus = { kind: 'connected' };

export function unavailable(reason: UnavailableReason): HealthStatus {
  return { kind: 'unavailable', reason };
}
