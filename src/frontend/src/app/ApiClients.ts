import type { HealthClient } from '../features/health/api';
import type { RunClient } from '../features/runs/api';

export interface ApiClients {
  readonly health: HealthClient;
  readonly runs: RunClient;
}
