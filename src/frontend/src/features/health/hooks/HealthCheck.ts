import type { HealthCheckState } from './HealthCheckState';

export interface HealthCheck {
  readonly state: HealthCheckState;
  readonly retry: () => void;
}
