import { useParams } from 'react-router';
import type { RunClient } from '../api';
import { RunView } from '../components/RunView';

/** Shows the run in the address. Another run starts with an empty view. */
export function RunPage({ client }: { readonly client: RunClient }) {
  const { runId = '' } = useParams();
  return <RunView key={runId} client={client} runId={runId} />;
}
