import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { createBrowserRouter } from 'react-router';
import { App } from './app/App';
import './app/app.css';
import { createApiClients } from './app/createApiClients';
import { createAppRoutes } from './app/createAppRoutes';
import { reloadOnMissingChunk } from './app/reloadOnMissingChunk';
import { loadApiConfig } from './shared/config/loadApiConfig';

const ROOT_ELEMENT_ID = 'root';

const container = document.getElementById(ROOT_ELEMENT_ID);
if (!container) {
  throw new Error(`index.html has no #${ROOT_ELEMENT_ID} element`);
}

reloadOnMissingChunk(() => {
  window.location.reload();
});

const config = await loadApiConfig();
const router = config && createBrowserRouter(createAppRoutes(createApiClients(config)));

createRoot(container).render(
  <StrictMode>
    <App router={router} />
  </StrictMode>,
);
