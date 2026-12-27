import react from '@vitejs/plugin-react';
import { loadEnv } from 'vite';
import { defineConfig, type TestProjectInlineConfiguration } from 'vitest/config';
import { DEFAULT_API_BASE_URL } from './src/shared/config/apiDefaults';

const API_PROXY_TARGET_VARIABLE = 'API_PROXY_TARGET';
const DEFAULT_API_PROXY_TARGET = 'http://localhost:5000';

// Component tests (*.test.tsx) need a DOM. Everything else runs in Node.
const COMPONENT_TESTS: TestProjectInlineConfiguration = {
  extends: true,
  test: {
    name: 'components',
    environment: 'jsdom',
    include: ['tests/**/*.test.tsx'],
    setupFiles: ['tests/support/setup.ts'],
  },
};

const UNIT_TESTS: TestProjectInlineConfiguration = {
  extends: true,
  test: { name: 'unit', environment: 'node', include: ['tests/**/*.test.ts'] },
};

// A key that starts with ^ is a pattern, so /api/health matches and /apiary does not.
function apiProxy(target: string) {
  return {
    [`^${DEFAULT_API_BASE_URL}/`]: {
      target,
      changeOrigin: true,
      rewrite: (path: string) => path.slice(DEFAULT_API_BASE_URL.length),
    },
  };
}

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, import.meta.dirname, API_PROXY_TARGET_VARIABLE);
  const proxy = apiProxy(env[API_PROXY_TARGET_VARIABLE] ?? DEFAULT_API_PROXY_TARGET);
  return {
    plugins: [react()],
    server: { proxy },
    preview: { proxy },
    test: { projects: [COMPONENT_TESTS, UNIT_TESTS] },
  };
});
