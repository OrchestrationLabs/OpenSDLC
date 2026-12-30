import { expect, test } from 'vitest';
import { revealHiddenCharacters } from '../../../../src/features/runs/components/revealHiddenCharacters';

test.each([
  ['a direction override', 'a\u202Eb', 'a[U+202E]b'],
  ['a direction isolate', '\u2066a\u2069', '[U+2066]a[U+2069]'],
  ['a zero-width space', 'a\u200Bb', 'a[U+200B]b'],
  ['a byte order mark', '\uFEFFa', '[U+FEFF]a'],
  ['a soft hyphen', 'a\u00ADb', 'a[U+00AD]b'],
  ['a control character', 'a\u001B[2Kb\u0000', 'a[U+001B][2Kb[U+0000]'],
  ['a carriage return that breaks no line', 'a\rb', 'a[U+000D]b'],
  ['a space that is not the plain one', 'a\u00A0b\u3000c', 'a[U+00A0]b[U+3000]c'],
  ['a line separator', 'a\u2028b', 'a[U+2028]b'],
  ['a letter that shows nothing', 'a\u3164b', 'a[U+3164]b'],
  ['a symbol that looks empty', 'a\u2800b', 'a[U+2800]b'],
  ['a hidden tag', 'a\u{E0041}b', 'a[U+E0041]b'],
  ['half a character', 'a\uD83Db', 'a[U+D83D]b'],
  ['the joiner of an emoji', '👩\u200D💻', '👩[U+200D]💻'],
  ['the variation selector of an emoji', '❤\uFE0F', '❤[U+FE0F]'],
  ['the joiner of a Persian word', 'می\u200Cخواهم', 'می[U+200C]خواهم'],
])('shows %s as a code', (_case, text, expected) => {
  expect(revealHiddenCharacters(text)).toBe(expected);
});

test.each([
  ['spaces, tabs and line breaks', 'one two\n\tthree\r\nfour'],
  ['other scripts', 'Grüße Привет 你好 こんにちは שלום مرحبا हिन्दी'],
  ['an emoji without a joiner', '🎉👍🏽'],
])('leaves %s as they are', (_case, text) => {
  expect(revealHiddenCharacters(text)).toBe(text);
});
