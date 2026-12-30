import type { ApiClients } from '../../src/app/ApiClients';
import { createStubHealthClient } from '../../src/features/health/api';
import { createStubRunClient } from '../../src/features/runs/api';
import { createStubSessionClient } from '../../src/features/session/api';

/** Clients that answer without an API. */
export function stubClients(changes: Partial<ApiClients> = {}): ApiClients {
  return {
    health: createStubHealthClient(),
    runs: createStubRunClient(),
    session: createStubSessionClient(),
    ...changes,
  };
}
