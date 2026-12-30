import type { ApiFailure, ApiFailureReason } from '../../../shared/api';

const DETAILS: Record<ApiFailureReason, string> = {
  unreachable: 'The API could not be reached. Start it, then try again.',
  'timed-out': 'The API did not answer in time. Try again. Nothing is stored twice.',
  'unexpected-response': 'The API, or a proxy in front of it, gave an unexpected answer. Try again.',
  'not-found': 'The API does not know this run. It was removed, or the API restarted.',
  refused: 'The API refused this.',
  'signed-out': 'Your session ended. Sign in again.',
};

export function describeFailure(failure: ApiFailure): string {
  return failure.detail ?? DETAILS[failure.reason];
}
