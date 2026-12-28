import type { ApiClientMode } from './ApiClientMode';
import type { ApiConfig } from './ApiConfig';
import type { ApiEnvironment } from './ApiEnvironment';
import {
  API_BASE_URL_SETTING,
  API_CLIENT_MODES,
  API_CLIENT_VARIABLE,
  DEFAULT_API_CLIENT_MODE,
  RUNTIME_CONFIG_PATH,
  RUNTIME_CONFIG_TIMEOUT_MS,
} from './apiDefaults';
import { parseApiBaseUrl } from './parseApiBaseUrl';

function readClientMode(value: string | undefined): ApiClientMode {
  return API_CLIENT_MODES.find((mode) => mode === value) ?? DEFAULT_API_CLIENT_MODE;
}

async function loadBaseUrl(send: typeof fetch): Promise<string | undefined> {
  try {
    const response = await send(RUNTIME_CONFIG_PATH, {
      cache: 'no-store',
      signal: AbortSignal.timeout(RUNTIME_CONFIG_TIMEOUT_MS),
    });
    const settings = (await response.json()) as Record<string, unknown> | null;
    return response.ok ? parseApiBaseUrl(settings?.[API_BASE_URL_SETTING]) : undefined;
  } catch {
    return undefined;
  }
}

/** Reads the API address from config.json. Returns undefined when it is missing or not valid. */
export async function loadApiConfig(
  environment: ApiEnvironment,
  send: typeof fetch = fetch,
): Promise<ApiConfig | undefined> {
  const baseUrl = await loadBaseUrl(send);
  return baseUrl === undefined
    ? undefined
    : { baseUrl, clientMode: readClientMode(environment[API_CLIENT_VARIABLE]) };
}
