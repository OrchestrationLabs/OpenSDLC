import type { ApiFailure } from '../../../shared/api';
import type { Run, ThreadConnection, ThreadEntry } from '../api';

export interface OpenRunThread {
  readonly kind: 'open';
  /** The run as it was loaded. */
  readonly run: Run;
  readonly entries: readonly ThreadEntry[];
  readonly connection: ThreadConnection;
}

export type RunThread =
  | { readonly kind: 'loading' }
  | { readonly kind: 'failed'; readonly failure: ApiFailure }
  | OpenRunThread;
