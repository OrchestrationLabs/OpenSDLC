import { RouterProvider } from 'react-router/dom';
import type { DataRouter } from 'react-router';
import { ConfigurationError } from './ConfigurationError';

export function App({ router }: { readonly router: DataRouter | undefined }) {
  return router ? <RouterProvider router={router} /> : <ConfigurationError />;
}
