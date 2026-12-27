import js from '@eslint/js';
import { defineConfig, globalIgnores } from 'eslint/config';
import reactHooks from 'eslint-plugin-react-hooks';
import tseslint from 'typescript-eslint';
import featureBoundaries from './eslint/featureBoundaries.js';

export const LINT_FIXTURES = 'tests/lint/fixtures';
const MAX_FUNCTION_LINES = 20;
const MAX_PARAMETERS = 4;

const opensdlc = { rules: { 'feature-boundaries': featureBoundaries } };

export default defineConfig([
  globalIgnores(['dist', 'coverage', `${LINT_FIXTURES}/**`]),
  {
    files: ['**/*.{js,ts,tsx}'],
    extends: [js.configs.recommended],
    rules: {
      'max-lines-per-function': [
        'error',
        { max: MAX_FUNCTION_LINES, skipBlankLines: true, skipComments: true },
      ],
      'max-params': ['error', MAX_PARAMETERS],
    },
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
  {
    files: ['src/features/**', `${LINT_FIXTURES}/feature-boundary/features/**`],
    plugins: { opensdlc },
    rules: { 'opensdlc/feature-boundaries': 'error' },
  },
]);
