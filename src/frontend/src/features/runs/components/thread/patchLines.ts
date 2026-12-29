export type PatchLineKind = 'file' | 'range' | 'added' | 'removed' | 'context';

const FILE_LINE = /^(---|\+\+\+) (a\/|b\/|\/dev\/null)/;

/** Tells what a line of a unified diff is. Only its colour depends on this. */
export function patchLineKind(line: string): PatchLineKind {
  if (FILE_LINE.test(line)) {
    return 'file';
  }
  if (line.startsWith('@@')) {
    return 'range';
  }
  if (line.startsWith('+')) {
    return 'added';
  }
  return line.startsWith('-') ? 'removed' : 'context';
}
