/** What the `sign-in-link` command of the API puts before the code. */
export const CODE_FRAGMENT = '#sign-in-code=';

/** Returns the code of a sign-in link and removes it from the address, so that no reload or history entry keeps it. */
export function takeSignInCode(): string | undefined {
  const { hash, pathname, search } = window.location;
  if (!hash.startsWith(CODE_FRAGMENT)) {
    return undefined;
  }
  window.history.replaceState(window.history.state, '', `${pathname}${search}`);
  return hash.slice(CODE_FRAGMENT.length);
}
