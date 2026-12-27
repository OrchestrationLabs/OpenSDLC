export const API_BASE_URL_VARIABLE = 'VITE_API_BASE_URL';
export const API_CLIENT_VARIABLE = 'VITE_API_CLIENT';
export const DEFAULT_API_BASE_URL = '/api';
export const API_CLIENT_MODES = ['http', 'stub'] as const;
export const DEFAULT_API_CLIENT_MODE = 'http' satisfies (typeof API_CLIENT_MODES)[number];
