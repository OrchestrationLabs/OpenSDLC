import type { ApiFailure } from '../../../shared/api';

export interface Draft {
  readonly text: string;
  readonly isSending: boolean;
  readonly failure: ApiFailure | undefined;
  readonly write: (text: string) => void;
  readonly submit: () => void;
}
