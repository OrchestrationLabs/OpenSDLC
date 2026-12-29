import { API_TIMEOUT_MS } from '../../../shared/api';
import type { ApiClientMode } from '../../../shared/config/ApiClientMode';
import { API_CLIENT_VARIABLE } from '../../../shared/config/configSettings';
import type { UnavailableReason } from '../api';
import type { HealthCheckState } from '../hooks/HealthCheckState';
import type { ConnectivityMessage } from './ConnectivityMessage';

const MILLISECONDS_PER_SECOND = 1000;

const UNAVAILABLE_DETAILS: Record<UnavailableReason, string> = {
  unreachable: 'The request failed before the API answered.',
  'timed-out': `The API did not answer within ${String(API_TIMEOUT_MS / MILLISECONDS_PER_SECOND)} seconds.`,
  'unexpected-response': 'The API, or a proxy in front of it, answered without a healthy status.',
};

const STUB_DETAIL = `The stub client answers in place of the API. Set ${API_CLIENT_VARIABLE}=http to call the API.`;

function describeApi(state: HealthCheckState): ConnectivityMessage {
  switch (state.kind) {
    case 'checking':
      return { label: 'Checking', detail: 'Waiting for the API to answer.' };
    case 'connected':
      return { label: 'Connected', detail: 'The API is reachable and reports healthy.' };
    case 'unavailable':
      return {
        label: 'Unavailable',
        detail: `${UNAVAILABLE_DETAILS[state.reason]} Start the API, then retry.`,
      };
  }
}

export function describeConnectivity(
  state: HealthCheckState,
  mode: ApiClientMode,
): ConnectivityMessage {
  const message = describeApi(state);
  return mode === 'stub' ? { label: `${message.label} (stub)`, detail: STUB_DETAIL } : message;
}
