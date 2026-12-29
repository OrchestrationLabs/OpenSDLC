import type { Run, RunClient } from '../../api';
import { useApproval } from '../../hooks/useApproval';
import type { WaitingPlan } from '../../rules/findWaitingPlan';
import { describeFailure } from '../describeFailure';
import './ApprovalForm.css';
import { APPROVAL_SECTION_ID } from './approvalSection';

const TITLE_ID = 'approval-title';

interface ApprovalFormProps {
  readonly client: RunClient;
  readonly run: Run;
  readonly plan: WaitingPlan;
  readonly onApproved: () => void;
}

/** The only control that approves a plan. It shows the exact revision it approves. */
export function ApprovalForm({ client, run, plan, onApproved }: ApprovalFormProps) {
  const { approve, isSending, isApproved, failure } = useApproval(client, run, onApproved);
  return (
    <section id={APPROVAL_SECTION_ID} className="approval-form" aria-labelledby={TITLE_ID}>
      <h2 id={TITLE_ID}>
        {run.stage.name} · Approve plan revision {plan.revision}
      </h2>
      <p className="approval-form__plan" role="region" aria-label="Plan to approve" tabIndex={0}>
        {plan.text}
      </p>
      {failure && <p role="alert">{describeFailure(failure)}</p>}
      {isApproved ? (
        <p role="status">
          Revision {plan.revision} is approved. The card moves as soon as the conversation is up to
          date.
        </p>
      ) : (
        <div className="approval-form__decision">
          <p>
            The coding agent waits for your decision. It will propose a patch and change no file.
          </p>
          <button
            type="button"
            data-primary="true"
            aria-disabled={isSending}
            onClick={() => {
              approve(plan.revision);
            }}
          >
            Approve revision {plan.revision}
          </button>
        </div>
      )}
    </section>
  );
}
