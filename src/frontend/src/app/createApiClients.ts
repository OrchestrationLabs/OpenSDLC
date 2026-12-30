import { createHttpHealthClient, createStubHealthClient } from '../features/health/api';
import { createHttpRunClient, createStubRunClient } from '../features/runs/api';
import { createHttpSessionClient, createStubSessionClient } from '../features/session/api';
import { createApiClient } from '../shared/api';
import type { ApiConfig } from '../shared/config/ApiConfig';
import type { ApiClients } from './ApiClients';

/** The build replaces the variable, so a bundle for the API holds no stub code. */
export function createApiClients(config: ApiConfig): ApiClients {
  if (import.meta.env.VITE_API_CLIENT === 'stub') {
    return {
      health: createStubHealthClient(),
      runs: createStubRunClient(),
      session: createStubSessionClient(),
    };
  }
  const api = createApiClient({ baseUrl: config.baseUrl });
  return {
    health: createHttpHealthClient(api),
    runs: createHttpRunClient(api),
    session: createHttpSessionClient(api),
  };
}
