import { ESLint } from 'eslint';
import { expect, test } from 'vitest';
import { fixturePath, lintFixture, PROJECT_ROOT } from '../support/lintFixture';

const BOUNDARY_RULE = 'opensdlc/feature-boundaries';
const FORBIDDEN_IMPORTS = 'feature-boundary/features/beta/pages/forbiddenImports.ts';
const ALLOWED_IMPORTS = 'feature-boundary/features/beta/pages/allowedImports.ts';

test('lint rejects a feature that imports the app layer or another feature’s internals', async () => {
  await expect(lintFixture(FORBIDDEN_IMPORTS)).resolves.toEqual([BOUNDARY_RULE, BOUNDARY_RULE]);
});

test('lint accepts imports from shared, another feature’s api and the same feature', async () => {
  await expect(lintFixture(ALLOWED_IMPORTS)).resolves.toEqual([]);
});

test('lint accepts a function of 20 lines with four parameters', async () => {
  await expect(lintFixture('code-limits/atTheLimits.ts')).resolves.toEqual([]);
});

test.each([
  ['code-limits/longFunction.ts', 'max-lines-per-function'],
  ['code-limits/tooManyParameters.ts', 'max-params'],
])('lint rejects %s with %s', async (fixture, rule) => {
  await expect(lintFixture(fixture)).resolves.toEqual([rule]);
});

test('the normal lint run leaves the fixtures out', async () => {
  const eslint = new ESLint({ cwd: PROJECT_ROOT });

  await expect(eslint.isPathIgnored(fixturePath(FORBIDDEN_IMPORTS))).resolves.toBe(true);
});
