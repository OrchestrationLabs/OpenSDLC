import { createHealthClient } from '../features/health/api';
import { ConnectivityPage } from '../features/health/pages/ConnectivityPage';
import { readApiConfig } from '../shared/config/readApiConfig';

const healthClient = createHealthClient(readApiConfig(import.meta.env));

export function App() {
  return <ConnectivityPage client={healthClient} />;
}
