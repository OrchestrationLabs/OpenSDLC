import type { ApiConfig } from '../../../shared/config/ApiConfig';
import type { HealthClient } from './HealthClient';
import { createHttpHealthClient } from './createHttpHealthClient';
import { createStubHealthClient } from './createStubHealthClient';

export function createHealthClient(config: ApiConfig): HealthClient {
  return config.clientMode === 'stub'
    ? createStubHealthClient()
    : createHttpHealthClient({ baseUrl: config.baseUrl });
}
