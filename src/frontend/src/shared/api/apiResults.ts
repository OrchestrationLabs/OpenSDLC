import type { ApiFailure, ApiFailureReason, ApiResult } from './apiTypes';

export function ok<T>(value: T): ApiResult<T> {
  return { kind: 'ok', value };
}

export function failed(reason: ApiFailureReason, detail?: string): ApiFailure {
  return detail === undefined ? { kind: 'failed', reason } : { kind: 'failed', reason, detail };
}
