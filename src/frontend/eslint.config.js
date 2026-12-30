import js from '@eslint/js';
import { defineConfig, globalIgnores } from 'eslint/config';
import reactHooks from 'eslint-plugin-react-hooks';
import path from 'node:path';
import tseslint from 'typescript-eslint';
import importBoundaries from './eslint/importBoundaries.js';

export const LINT_FIXTURES = 'tests/lint/fixtures';
const MAX_PARAMETERS = 4;

const opensdlc = { rules: { 'import-boundaries': importBoundaries } };

/**
 * Applies the import boundaries to one source root, given relative to this file.
 * @param {string} root
 * @returns {import('eslint').Linter.Config}
 */
function withImportBoundaries(root) {
  return {
    files: [`${root}/**`],
    plugins: { opensdlc },
    rules: {
      'opensdlc/import-boundaries': ['error', { root: path.join(import.meta.dirname, root) }],
    },
  };
}

export default defineConfig([
  globalIgnores(['dist', 'coverage', '.stryker-tmp', `${LINT_FIXTURES}/**`]),
  {
    files: ['**/*.{js,ts,tsx}'],
    extends: [js.configs.recommended],
    rules: { 'max-params': ['error', MAX_PARAMETERS] },
  },
  {
    files: ['**/*.{ts,tsx}'],
    extends: [tseslint.configs.strictTypeChecked],
    languageOptions: {
      parserOptions: { projectService: true, tsconfigRootDir: import.meta.dirname },
    },
  },
  {
    files: ['src/**/*.{ts,tsx}'],
    extends: [reactHooks.configs.flat.recommended],
  },
  withImportBoundaries('src'),
  withImportBoundaries(`${LINT_FIXTURES}/import-boundaries`),
]);
