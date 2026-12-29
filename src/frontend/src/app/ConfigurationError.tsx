import { API_BASE_URL_SETTING, RUNTIME_CONFIG_PATH } from '../shared/config/configSettings';
import { AppFrame } from './AppFrame';

export function ConfigurationError() {
  return (
    <AppFrame>
      <section className="panel" role="alert">
        <h2>Configuration error</h2>
        <p>
          No valid API address could be read from <code>{RUNTIME_CONFIG_PATH}</code>, so the API was
          not called.
        </p>
        <p>
          Set <code>{API_BASE_URL_SETTING}</code> to a path such as <code>/api</code>, or to an http
          or https URL without credentials, query or fragment. Then reload the page.
        </p>
      </section>
    </AppFrame>
  );
}
