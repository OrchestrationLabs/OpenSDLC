import { isRecord } from './isRecord';

/** Returns the first explanation in an API error, or undefined when it holds none that can be read. */
export function readProblem(body: unknown): string | undefined {
  if (!isRecord(body)) {
    return undefined;
  }
  const fieldErrors: unknown = isRecord(body.errors) ? Object.values(body.errors)[0] : undefined;
  const fieldError: unknown = Array.isArray(fieldErrors) ? fieldErrors[0] : undefined;
  return [fieldError, body.detail].find((text) => typeof text === 'string');
}
