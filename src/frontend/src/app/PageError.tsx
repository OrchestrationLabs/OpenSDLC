import { START_PATH } from '../shared/routes';

/** Shown when a page cannot be loaded or fails to render. */
export function PageError() {
  return (
    <main>
      <h1>OpenSDLC</h1>
      <section role="alert">
        <h2>This page could not be shown</h2>
        <p>
          Reload the page, or <a href={START_PATH}>start a run</a>.
        </p>
      </section>
    </main>
  );
}
