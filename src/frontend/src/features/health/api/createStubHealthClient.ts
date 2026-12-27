import type { HealthClient } from './HealthClient';
import type { HealthStatus } from './HealthStatus';
import { CONNECTED } from './healthStatuses';

/**
 * Stands in for the API. Answers the given statuses in order and repeats the
 * last one. Without statuses it always answers connected.
 */
export function createStubHealthClient(...statuses: HealthStatus[]): HealthClient {
  let calls = 0;
  const next = (): HealthStatus => {
    const status = statuses[Math.min(calls, statuses.length - 1)] ?? CONNECTED;
    calls += 1;
    return status;
  };
  return { mode: 'stub', check: () => Promise.resolve(next()) };
}
