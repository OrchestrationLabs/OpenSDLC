import { expect, test } from 'vitest';
import { createHealthClient } from '../../../../src/features/health/api';
import { API_CLIENT_MODES, DEFAULT_API_BASE_URL } from '../../../../src/shared/config/apiSettings';

test.each(API_CLIENT_MODES)('creates the %s client for that mode', (clientMode) => {
  const client = createHealthClient({ baseUrl: DEFAULT_API_BASE_URL, clientMode });

  expect(client.mode).toBe(clientMode);
});
