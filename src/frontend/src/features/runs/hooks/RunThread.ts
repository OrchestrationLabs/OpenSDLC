import type { ApiFailure } from '../../../shared/api';
import type { Run, ThreadConnection, ThreadEntry } from '../api';

export type RunThread =
  | { readonly kind: 'loading' }
  | { readonly kind: 'failed'; readonly failure: ApiFailure }
  | {
      readonly kind: 'open';
      readonly run: Run;
      readonly entries: readonly ThreadEntry[];
      readonly connection: ThreadConnection;
    };
