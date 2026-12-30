import { failed } from './apiResults';
import type { ApiResult } from './apiTypes';

/** Passes on a reply of the expected shape. Any other reply is a failure. */
export function checkReply<T>(
  result: ApiResult<unknown>,
  hasShape: (value: unknown) => value is T,
): ApiResult<T> {
  if (result.kind === 'failed') {
    return result;
  }
  return hasShape(result.value) ? { ...result, value: result.value } : failed('unexpected-response');
}
