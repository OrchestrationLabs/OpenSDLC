import { ESLint } from 'eslint';
import path from 'node:path';
import { LINT_FIXTURES } from '../../eslint.config.js';

export const PROJECT_ROOT = path.resolve(import.meta.dirname, '../..');

export function fixturePath(fixture: string): string {
  return path.join(PROJECT_ROOT, LINT_FIXTURES, fixture);
}

/** Lints one fixture with the project config and returns the rules that reported an error. */
export async function lintFixture(fixture: string): Promise<(string | null)[]> {
  const eslint = new ESLint({ cwd: PROJECT_ROOT, ignore: false });
  const results = await eslint.lintFiles([fixturePath(fixture)]);
  return results.flatMap((result) => result.messages.map((message) => message.ruleId));
}
