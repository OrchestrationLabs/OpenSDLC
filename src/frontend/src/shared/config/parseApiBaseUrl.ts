const PATH_ON_THIS_ORIGIN = /^\/(?!\/)/;
const HTTP_URL = /^https?:\/\/[^/]/i;
// Whitespace, backslash, query, fragment and the @ that ends credentials.
const FORBIDDEN_CHARACTERS = /[\s\\?#@]/;

/** Returns the address without trailing slashes, or undefined when it is not valid. */
export function parseApiBaseUrl(value: unknown): string | undefined {
  if (typeof value !== 'string' || FORBIDDEN_CHARACTERS.test(value)) {
    return undefined;
  }
  const valid = PATH_ON_THIS_ORIGIN.test(value) || (HTTP_URL.test(value) && URL.canParse(value));
  return valid ? value.replace(/\/+$/, '') : undefined;
}
