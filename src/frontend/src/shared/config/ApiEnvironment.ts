import type { API_CLIENT_VARIABLE } from './apiDefaults';

export type ApiEnvironment = Readonly<Partial<Record<typeof API_CLIENT_VARIABLE, string>>>;
