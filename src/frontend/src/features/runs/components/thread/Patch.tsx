import { patchLineKind } from './patchLines';

/** Shows a unified diff as proposed, with one colour for each kind of line. */
export function Patch({ text }: { readonly text: string }) {
  return (
    <pre className="patch" role="region" aria-label="Patch" tabIndex={0}>
      {text.replace(/\n$/, '').split('\n').map((line, index) => (
        <span key={index} data-line={patchLineKind(line)}>
          {line}
          {'\n'}
        </span>
      ))}
    </pre>
  );
}
