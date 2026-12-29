import type { ApiConfig } from './ApiConfig';
import { API_BASE_URL_SETTING, RUNTIME_CONFIG_PATH, RUNTIME_CONFIG_TIMEOUT_MS } from './configSettings';
import { parseApiBaseUrl } from './parseApiBaseUrl';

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
export async function loadApiConfig(send: typeof fetch = fetch): Promise<ApiConfig | undefined> {
  const baseUrl = await loadBaseUrl(send);
  return baseUrl === undefined ? undefined : { baseUrl };
}
