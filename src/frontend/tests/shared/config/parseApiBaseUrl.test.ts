import { expect, test } from 'vitest';
import { parseApiBaseUrl } from '../../../src/shared/config/parseApiBaseUrl';

test.each([
  ['a path', '/api', '/api'],
  ['a path that ends with slashes', '/api//', '/api'],
  ['the origin root', '/', ''],
  ['an http URL', 'http://localhost:5000', 'http://localhost:5000'],
  ['an https URL with a path', 'https://api.test/v1/', 'https://api.test/v1'],
])('accepts %s', (_case, value, expected) => {
  expect(parseApiBaseUrl(value)).toBe(expected);
});

test.each([
  ['a missing value', undefined],
  ['a value that is not text', 5000],
  ['an empty value', ''],
  ['a blank value', '  '],
  ['a path without a leading slash', 'api'],
  ['a host without a scheme', 'localhost:5000'],
  ['a URL that borrows the page scheme', '//api.test'],
  ['a backslash that browsers read as a slash', '/\\api.test'],
  ['another scheme', 'ftp://api.test'],
  ['a script URL', 'javascript:alert(1)'],
  ['a URL without a host', 'http:///health'],
  ['a port out of range', 'http://api.test:99999'],
  ['credentials', 'https://user:password@api.test'],
  ['a query', 'https://api.test?key=1'],
  ['a fragment', '/api#top'],
  ['surrounding whitespace', ' /api '],
])('rejects %s', (_case, value) => {
  expect(parseApiBaseUrl(value)).toBeUndefined();
});
