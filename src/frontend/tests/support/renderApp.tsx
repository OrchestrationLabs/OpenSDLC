import { render } from '@testing-library/react';
import { createMemoryRouter } from 'react-router';
import { App } from '../../src/app/App';
import type { ApiClients } from '../../src/app/ApiClients';
import { createAppRoutes } from '../../src/app/createAppRoutes';

/** Renders the whole UI at an address and returns its router. */
export function renderApp(address: string, clients: ApiClients) {
  const router = createMemoryRouter(createAppRoutes(clients), { initialEntries: [address] });
  render(<App router={router} />);
  return router;
}
