import type { Plugin } from 'vite';

/** What the built page may load and call: only its own origin, and no inline script or style. */
const CONTENT_SECURITY_POLICY = [
  "default-src 'none'",
  "script-src 'self'",
  "style-src 'self'",
  "img-src 'self'",
  "connect-src 'self'",
  "base-uri 'none'",
  "form-action 'none'",
].join('; ');

/** Keeps every page from showing this one in a frame. Browsers ignore this rule inside a page. */
export const FRAME_HEADERS = { 'Content-Security-Policy': "frame-ancestors 'none'" };

/** Writes the policy into the built index.html, before anything it applies to. The dev server goes without. */
export function contentSecurityPolicy(): Plugin {
  return {
    name: 'opensdlc:content-security-policy',
    apply: 'build',
    transformIndexHtml: () => [
      {
        tag: 'meta',
        attrs: { 'http-equiv': 'Content-Security-Policy', content: CONTENT_SECURITY_POLICY },
        injectTo: 'head-prepend',
      },
    ],
  };
}
