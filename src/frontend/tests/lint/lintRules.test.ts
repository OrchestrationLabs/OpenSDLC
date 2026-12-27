import { ESLint } from 'eslint';
import { expect, test } from 'vitest';
import { fixturePath, lintFixture, PROJECT_ROOT } from '../support/lintFixture';

const BOUNDARY_RULE = 'opensdlc/import-boundaries';
const BOUNDARY_FIXTURES = 'import-boundaries';

test.each([
  'features/beta/pages/importsAnotherFeaturesInternals.ts',
  'features/beta/pages/importsTheApp.ts',
  'shared/importsAFeature.ts',
  'shared/importsTheApp.ts',
])('lint rejects the forbidden import in %s', async (fixture) => {
  const reported = await lintFixture(`${BOUNDARY_FIXTURES}/${fixture}`);

  expect(reported).toEqual([BOUNDARY_RULE]);
});

test.each([
  'features/beta/pages/allowedImports.ts',
  'shared/allowedImports.ts',
  'app/composition.ts',
])('lint accepts the imports in %s', async (fixture) => {
  await expect(lintFixture(`${BOUNDARY_FIXTURES}/${fixture}`)).resolves.toEqual([]);
});

test('lint accepts a function with four parameters', async () => {
  await expect(lintFixture('code-limits/fourParameters.ts')).resolves.toEqual([]);
});

test('lint rejects a function with five parameters', async () => {
  const reported = await lintFixture('code-limits/tooManyParameters.ts');

  expect(reported).toEqual(['max-params']);
});

test('the normal lint run leaves the fixtures out', async () => {
  const eslint = new ESLint({ cwd: PROJECT_ROOT });
  const fixture = fixturePath('code-limits/tooManyParameters.ts');

  await expect(eslint.isPathIgnored(fixture)).resolves.toBe(true);
});
