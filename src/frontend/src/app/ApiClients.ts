import type { HealthClient } from '../features/health/api';
import type { RunClient } from '../features/runs/api';
import type { SessionClient } from '../features/session/api';

export interface ApiClients {
  readonly health: HealthClient;
  readonly runs: RunClient;
  readonly session: SessionClient;
}
