import type { HealthClient } from './HealthClient';
import type { HealthStatus } from './HealthStatus';
import type { HttpHealthClientOptions } from './HttpHealthClientOptions';
import { HEALTH_OK_STATUS, HEALTH_PATH, HEALTH_TIMEOUT_MS, HEALTHY_STATUS } from './healthEndpoint';
import { CONNECTED, unavailable } from './healthStatuses';

function isHealthy(body: unknown): boolean {
  return (
    typeof body === 'object' && body !== null && 'status' in body && body.status === HEALTHY_STATUS
  );
}

/**
 * Reads the body as JSON. Only a body that is not JSON counts as an unexpected
 * response. A read that is cut off by a timeout, a cancellation or the network
 * rejects, so the caller reports the real cause.
 */
async function readJson(response: Response): Promise<unknown> {
  try {
    return (await response.json()) as unknown;
  } catch (error) {
    if (error instanceof SyntaxError) {
      return undefined;
    }
    throw error;
  }
}

async function readStatus(response: Response): Promise<HealthStatus> {
  if (response.status !== HEALTH_OK_STATUS) {
    return unavailable('unexpected-response');
  }
  return isHealthy(await readJson(response)) ? CONNECTED : unavailable('unexpected-response');
}

async function requestHealth(
  options: Required<HttpHealthClientOptions>,
  signal: AbortSignal,
): Promise<HealthStatus> {
  const timeout = AbortSignal.timeout(options.timeoutMs);
  const { fetch: send } = options;
  try {
    const response = await send(`${options.baseUrl}${HEALTH_PATH}`, {
      headers: { Accept: 'application/json' },
      signal: AbortSignal.any([signal, timeout]),
    });
    return await readStatus(response);
  } catch {
    return unavailable(timeout.aborted ? 'timed-out' : 'unreachable');
  }
}

export function createHttpHealthClient(options: HttpHealthClientOptions): HealthClient {
  const settings: Required<HttpHealthClientOptions> = {
    baseUrl: options.baseUrl,
    fetch: options.fetch ?? ((input, init) => fetch(input, init)),
    timeoutMs: options.timeoutMs ?? HEALTH_TIMEOUT_MS,
  };
  return { mode: 'http', check: (signal) => requestHealth(settings, signal) };
}
