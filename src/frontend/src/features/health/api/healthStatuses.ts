import type { HealthStatus } from './HealthStatus';
import type { UnavailableReason } from './UnavailableReason';

export const CONNECTED: HealthStatus = { kind: 'connected' };

export function unavailable(reason: UnavailableReason): HealthStatus {
  return { kind: 'unavailable', reason };
}
