import type { ApiFailure } from '../../../shared/api';

const NO_ANSWER = 'The API gave no usable answer. Start it, then try again.';

export function describeSessionFailure(failure: ApiFailure): string {
  return failure.detail ?? NO_ANSWER;
}
