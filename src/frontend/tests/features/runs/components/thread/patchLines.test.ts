import { expect, test } from 'vitest';
import { patchLineKind } from '../../../../../src/features/runs/components/thread/patchLines';

test.each([
  ['--- a/notifier.js', 'file'],
  ['+++ b/notifier.js', 'file'],
  ['--- /dev/null', 'file'],
  ['@@ -1,5 +1,9 @@', 'range'],
  ['+  return;', 'added'],
  ['-  return;', 'removed'],
  ['--- an SQL comment that was removed', 'removed'],
  ['   sent.push(event.id);', 'context'],
  ['', 'context'],
])('tells what the patch line "%s" is', (line, expected) => {
  expect(patchLineKind(line)).toBe(expected);
});
