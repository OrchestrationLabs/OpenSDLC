import type { HealthClient } from '../api';
import { ConnectivityStatus } from '../components/ConnectivityStatus';
import { useHealthCheck } from '../hooks/useHealthCheck';

export function ConnectivityPage({ client }: { client: HealthClient }) {
  const check = useHealthCheck(client);
  return (
    <main>
      <h1>OpenSDLC</h1>
      <ConnectivityStatus check={check} mode={client.mode} />
    </main>
  );
}
