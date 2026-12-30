import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { createBrowserRouter } from 'react-router';
import { App } from './app/App';
import './app/app.css';
import { createApiClients } from './app/createApiClients';
import { createAppRoutes } from './app/createAppRoutes';
import { reloadOnMissingChunk } from './app/reloadOnMissingChunk';
import { takeSignInCode } from './features/session/api';
import { loadApiConfig } from './shared/config/loadApiConfig';

const ROOT_ELEMENT_ID = 'root';

// First of all, so that the code of a sign-in link leaves the address whatever happens next.
const signInCode = takeSignInCode();

const container = document.getElementById(ROOT_ELEMENT_ID);
if (!container) {
  throw new Error(`index.html has no #${ROOT_ELEMENT_ID} element`);
}

reloadOnMissingChunk(() => {
  window.location.reload();
});

const config = await loadApiConfig();
const clients = config && createApiClients(config);
const opened =
  signInCode === undefined ? undefined : await clients?.session.signInWithCode(signInCode);
const linkFailure = opened?.kind === 'failed' ? opened : undefined;
const router = clients && createBrowserRouter(createAppRoutes(clients, linkFailure));

createRoot(container).render(
  <StrictMode>
    <App router={router} />
  </StrictMode>,
);
