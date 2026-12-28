import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { App } from './app/App';
import './app/app.css';
import { loadApiConfig } from './shared/config/loadApiConfig';

const ROOT_ELEMENT_ID = 'root';

const container = document.getElementById(ROOT_ELEMENT_ID);
if (!container) {
  throw new Error(`index.html has no #${ROOT_ELEMENT_ID} element`);
}

const config = await loadApiConfig(import.meta.env);

createRoot(container).render(
  <StrictMode>
    <App config={config} />
  </StrictMode>,
);
