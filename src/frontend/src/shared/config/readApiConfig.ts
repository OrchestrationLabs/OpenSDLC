import type { ApiClientMode } from './ApiClientMode';
import type { ApiConfig } from './ApiConfig';
import type { ApiEnvironment } from './ApiEnvironment';
import {
  API_BASE_URL_VARIABLE,
  API_CLIENT_MODES,
  API_CLIENT_VARIABLE,
  DEFAULT_API_BASE_URL,
  DEFAULT_API_CLIENT_MODE,
} from './apiDefaults';

function readBaseUrl(value: string | undefined): string {
  const trimmed = value?.trim();
  return trimmed ? trimmed.replace(/\/+$/, '') : DEFAULT_API_BASE_URL;
}

function readClientMode(value: string | undefined): ApiClientMode {
  return API_CLIENT_MODES.find((mode) => mode === value) ?? DEFAULT_API_CLIENT_MODE;
}

export function readApiConfig(environment: ApiEnvironment): ApiConfig {
  return {
    baseUrl: readBaseUrl(environment[API_BASE_URL_VARIABLE]),
    clientMode: readClientMode(environment[API_CLIENT_VARIABLE]),
  };
}
