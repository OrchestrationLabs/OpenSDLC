import type { RouteObject } from 'react-router';
import { CONNECTIVITY_PATH, RUN_PATTERN, START_PATH } from '../shared/routes';
import type { ApiClients } from './ApiClients';
import { Layout } from './Layout';
import { Loading } from './Loading';
import { PageError } from './PageError';
import { PageNotFound } from './PageNotFound';
import { SignedInPages } from './SignedInPages';

/** Maps each URL to its page. The browser loads a page's code when it is first opened. */
export function createAppRoutes(clients: ApiClients): RouteObject[] {
  return [
    {
      element: <Layout client={clients.session} />,
      errorElement: <PageError />,
      hydrateFallbackElement: <Loading />,
      children: [
        {
          element: <SignedInPages />,
          children: [
            {
              path: START_PATH,
              lazy: async () => {
                const { StartRunPage } = await import('../features/runs/pages/StartRunPage');
                return { element: <StartRunPage client={clients.runs} /> };
              },
            },
            {
              path: RUN_PATTERN,
              lazy: async () => {
                const { RunPage } = await import('../features/runs/pages/RunPage');
                return { element: <RunPage client={clients.runs} /> };
              },
            },
          ],
        },
        {
          path: CONNECTIVITY_PATH,
          lazy: async () => {
            const { ConnectivityPage } = await import('../features/health/pages/ConnectivityPage');
            return { element: <ConnectivityPage client={clients.health} /> };
          },
        },
        { path: '*', element: <PageNotFound /> },
      ],
    },
  ];
}
