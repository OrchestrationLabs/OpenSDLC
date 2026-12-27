import type { ApiClientMode } from './ApiClientMode';

export interface ApiConfig {
  readonly baseUrl: string;
  readonly clientMode: ApiClientMode;
}
