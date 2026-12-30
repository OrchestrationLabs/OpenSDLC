import type { RunState } from '../rules/findRunState';
import { WAITING_SECTION_ID } from './forms/waitingSection';

const LABELS: Partial<Record<RunState, string>> = {
  needsInput: 'Answer the question',
  needsApproval: 'Review the plan',
};

/** Leads to what the operator must decide, if anything waits. */
export function WaitingLink({ state }: { readonly state: RunState }) {
  const label = LABELS[state];
  return label === undefined ? null : <a href={`#${WAITING_SECTION_ID}`}>{label}</a>;
}
