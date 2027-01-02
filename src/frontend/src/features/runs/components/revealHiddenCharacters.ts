/**
 * Every character that a reader cannot see or that changes the direction of text: control, format
 * and unassigned characters, every separator but the plain space, characters that a font may leave
 * out, and three symbols that look empty. A line break and a tab stay as they are.
 */
const HIDDEN_CHARACTERS =
  /(?![ \t\n]|\r\n)[\p{C}\p{Z}\p{Default_Ignorable_Code_Point}\u2800\uFFFC\u{1D159}]/gu;

const HEXADECIMAL = 16;
const SHORTEST_CODE = 4;

function codeOf(character: string): string {
  const code = (character.codePointAt(0) ?? 0).toString(HEXADECIMAL).toUpperCase();
  return `[U+${code.padStart(SHORTEST_CODE, '0')}]`;
}

/** Returns the text for display, with a code such as `[U+202E]` in place of each hidden character. */
export function revealHiddenCharacters(text: string): string {
  return text.replace(HIDDEN_CHARACTERS, codeOf);
}
