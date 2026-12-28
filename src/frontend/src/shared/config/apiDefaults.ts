export const RUNTIME_CONFIG_PATH = '/config.json';
export const RUNTIME_CONFIG_TIMEOUT_MS = 5000;
export const API_BASE_URL_SETTING = 'apiBaseUrl';
/** The address in the shipped config.json, and the prefix the dev proxy forwards. */
export const DEFAULT_API_BASE_URL = '/api';
export const API_CLIENT_VARIABLE = 'VITE_API_CLIENT';
export const API_CLIENT_MODES = ['http', 'stub'] as const;
export const DEFAULT_API_CLIENT_MODE = 'http' satisfies (typeof API_CLIENT_MODES)[number];
