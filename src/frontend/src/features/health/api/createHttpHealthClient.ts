import type { ApiClient, ApiFailureReason } from '../../../shared/api';
import type { HealthClient, HealthStatus, UnavailableReason } from './healthTypes';
import { HEALTH_PATH, HEALTHY_STATUS } from './healthEndpoint';
import { CONNECTED, unavailable } from './healthStatuses';

function isHealthy(body: unknown): boolean {
  return (
    typeof body === 'object' && body !== null && 'status' in body && body.status === HEALTHY_STATUS
  );
}

function reasonFor(failure: ApiFailureReason): UnavailableReason {
  return failure === 'unreachable' || failure === 'timed-out' ? failure : 'unexpected-response';
}

export function createHttpHealthClient(api: ApiClient): HealthClient {
  const check = async (signal: AbortSignal): Promise<HealthStatus> => {
    const result = await api.get(HEALTH_PATH, signal);
    if (result.kind === 'failed') {
      return unavailable(reasonFor(result.reason));
    }
    return isHealthy(result.value) ? CONNECTED : unavailable('unexpected-response');
  };
  return { mode: 'http', check };
}
