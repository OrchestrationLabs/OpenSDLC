import type { API_BASE_URL_VARIABLE, API_CLIENT_VARIABLE } from './apiDefaults';

export type ApiEnvironment = Readonly<
  Partial<Record<typeof API_BASE_URL_VARIABLE | typeof API_CLIENT_VARIABLE, string>>
>;
