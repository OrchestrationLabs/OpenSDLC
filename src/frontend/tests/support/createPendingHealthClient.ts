import { vi } from 'vitest';
import type { HealthClient } from '../../src/features/health/api';

/** A client whose check never settles, to hold the page in the checking state. */
export function createPendingHealthClient(): HealthClient {
  const check = vi.fn<HealthClient['check']>(() => new Promise(() => undefined));
  return { mode: 'http', check };
}
