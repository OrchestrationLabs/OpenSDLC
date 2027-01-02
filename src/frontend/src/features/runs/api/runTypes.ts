import type { ApiResult } from '../../../shared/api';

export interface Stage {
  readonly id: string;
  readonly name: string;
}

export interface Run {
  readonly id: string;
  readonly objective: string;
  readonly stage: Stage;
}

export type ThreadEntryKind =
  | 'plan'
  | 'question'
  | 'answer'
  | 'note'
  | 'stageFinished'
  | 'planApproved'
  | 'stageEntered'
  | 'patch'
  | 'agentStopped';

/** One line of a run's conversation. The kind says which optional fields are set. */
export interface ThreadEntry {
  readonly kind: ThreadEntryKind;
  /** Starts at 1 and has no gaps. */
  readonly sequence: number;
  readonly time: string;
  readonly stage: Stage;
  readonly isSimulated: boolean;
  readonly text: string | null;
  readonly questionId: string | null;
  readonly revision: number | null;
}

/** The caller chooses the id and repeats it on a retry, so nothing starts twice. */
export interface StartRun {
  readonly id: string;
  readonly objective: string;
}

/** With a question id the message is its answer. Without one it is a note. */
export interface SendMessage {
  readonly id: string;
  readonly questionId: string | null;
  readonly text: string;
}

/**
 * `gone` means that the API no longer knows the run. `unreadable` means that it sent something
 * that is no entry. Then the conversation stands still until the operator tries again.
 */
export type ThreadConnection = 'connecting' | 'live' | 'reconnecting' | 'unreadable' | 'gone';

/** Receives every entry once and in order. */
export interface ThreadFollower {
  readonly onEntry: (entry: ThreadEntry) => void;
  readonly onConnection: (connection: ThreadConnection) => void;
}

/** A conversation that is being followed. */
export interface ThreadSubscription {
  /** Connects again at once and continues after the last entry. */
  readonly reconnect: () => void;
  readonly stop: () => void;
}

export interface RunClient {
  readonly start: (run: StartRun) => Promise<ApiResult<Run>>;
  readonly find: (runId: string, signal?: AbortSignal) => Promise<ApiResult<Run>>;
  readonly send: (run: Run, message: SendMessage) => Promise<ApiResult<ThreadEntry>>;
  /** Approves this plan revision of the run's stage. Repeating it starts nothing new. */
  readonly approve: (run: Run, revision: number) => Promise<ApiResult<Run>>;
  /** Removes a finished run and its conversation. */
  readonly remove: (runId: string) => Promise<ApiResult<unknown>>;
  /** Follows the conversation from its start until it is stopped. */
  readonly follow: (runId: string, follower: ThreadFollower) => ThreadSubscription;
}
