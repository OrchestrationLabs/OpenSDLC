import type { HealthStatus } from '../api';

export type HealthCheckState = { readonly kind: 'checking' } | HealthStatus;
