import { useId } from 'react';
import type { ApiClientMode } from '../../../shared/config/ApiClientMode';
import type { HealthCheck } from '../hooks/HealthCheck';
import './ConnectivityStatus.css';
import { describeConnectivity } from './describeConnectivity';

/**
 * Shows the result in a live status region. The retry control stays mounted
 * in every state so keyboard focus survives a retry.
 */
export function ConnectivityStatus({ check, mode }: { check: HealthCheck; mode: ApiClientMode }) {
  const headingId = useId();
  const { state, retry } = check;
  const message = describeConnectivity(state, mode);
  const checking = state.kind === 'checking';
  return (
    <section className="connectivity panel" data-state={state.kind} aria-labelledby={headingId}>
      <h2 id={headingId}>API connectivity</h2>
      <div role="status">
        <p className="connectivity__label">{message.label}</p>
        <p>{message.detail}</p>
      </div>
      <button type="button" aria-disabled={checking} onClick={checking ? undefined : retry}>
        {state.kind === 'unavailable' ? 'Retry' : 'Check again'}
      </button>
    </section>
  );
}
