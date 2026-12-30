import { vi } from 'vitest';
import type { ApiClient } from '../../src/shared/api';

/** An API client with the given functions. The others answer nothing. */
export function apiClientWith(functions: Partial<ApiClient>): ApiClient {
  return {
    get: vi.fn(),
    post: vi.fn(),
    delete: vi.fn(),
    setCsrfToken: vi.fn(),
    onSignedOut: vi.fn(),
    url: (path) => path,
    ...functions,
  };
}
