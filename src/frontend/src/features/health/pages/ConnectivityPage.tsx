import type { HealthClient } from '../api';
import { ConnectivityStatus } from '../components/ConnectivityStatus';
import { useHealthCheck } from '../hooks/useHealthCheck';

export function ConnectivityPage({ client }: { client: HealthClient }) {
  const check = useHealthCheck(client);
  return <ConnectivityStatus check={check} mode={client.mode} />;
}
