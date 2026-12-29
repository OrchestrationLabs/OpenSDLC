import type { RunState } from '../../rules/findRunState';

/** The one label a card shows. */
export const CARD_STATUS: Record<RunState, string> = {
  running: 'Running',
  needsInput: 'Needs input',
  needsApproval: 'Needs approval',
  completed: 'Completed',
  failed: 'Failed',
};
