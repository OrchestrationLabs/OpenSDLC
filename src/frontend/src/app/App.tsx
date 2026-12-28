import { useMemo } from 'react';
import { createHealthClient } from '../features/health/api';
import { ConnectivityPage } from '../features/health/pages/ConnectivityPage';
import type { ApiConfig } from '../shared/config/ApiConfig';
import { ConfigurationError } from './ConfigurationError';

export function App({ config }: { config: ApiConfig | undefined }) {
  const healthClient = useMemo(() => config && createHealthClient(config), [config]);
  return healthClient ? <ConnectivityPage client={healthClient} /> : <ConfigurationError />;
}
