import path from 'node:path';
import { build, resolveConfig } from 'vite';
import { expect, test } from 'vitest';

const ROOT = path.resolve(import.meta.dirname, '../..');
const POLICY =
  "default-src 'none'; script-src 'self'; style-src 'self'; img-src 'self'; connect-src 'self'; base-uri 'none'; form-action 'none'";
const OWN_ADDRESS = /^\/(?!\/)/;

/** Builds the UI in memory with the real configuration and returns its page. */
async function buildPage(): Promise<string> {
  const output = await build({
    root: ROOT,
    mode: 'production',
    logLevel: 'silent',
    build: { write: false },
  });
  const files = 'output' in output ? output.output : [];
  const page = files.find((file) => file.fileName === 'index.html');
  return page?.type === 'asset' ? String(page.source).replaceAll('&#39;', "'") : '';
}

test('the built page carries the policy and nothing that breaks it', async () => {
  const page = await buildPage();
  const scripts = [...page.matchAll(/<script\b([^>]*)>([^<]*)<\/script>/g)];
  const addresses = [...page.matchAll(/\s(?:src|href)="([^"]*)"/g)].map(([, address]) => address);

  expect(page).toContain(`<meta http-equiv="Content-Security-Policy" content="${POLICY}">`);
  expect(page.indexOf('Content-Security-Policy')).toBeLessThan(page.indexOf('<script'));
  expect(scripts.map(([, attributes, code]) => [attributes?.includes('src="'), code])).toEqual([[true, '']]);
  expect(addresses.every((address) => address !== undefined && OWN_ADDRESS.test(address))).toBe(true);
  expect(page).not.toMatch(/<style|\sstyle=|\son\w+=/);
}, 30_000);

test('the development server sends no policy that would block its inline script', async () => {
  const { plugins, server, preview } = await resolveConfig({ root: ROOT }, 'serve');

  expect(plugins.map(({ name }) => name)).not.toContain('opensdlc:content-security-policy');
  expect(server.headers).toEqual({ 'Content-Security-Policy': "frame-ancestors 'none'" });
  expect(preview.headers).toEqual(server.headers);
});
