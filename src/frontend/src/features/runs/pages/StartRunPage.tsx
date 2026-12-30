import { useNavigate } from 'react-router';
import { runPath } from '../../../shared/routes';
import type { RunClient } from '../api';
import { DraftForm } from '../components/forms/DraftForm';
import { useDraft } from '../hooks/useDraft';

const START_TARGET = 'start';
const ROWS = 4;

export function StartRunPage({ client }: { readonly client: RunClient }) {
  const navigate = useNavigate();
  const draft = useDraft(START_TARGET, async (id, objective) => {
    const result = await client.start({ id, objective });
    if (result.kind === 'ok') {
      await navigate(runPath(result.value.id));
    }
    return result;
  });
  return (
    <section className="panel start-run">
      <h2>Start a run</h2>
      <DraftForm
        draft={draft}
        label="What should the agent plan?"
        action="Start planning"
        rows={ROWS}
        isPrimary
      >
        <p>
          The agent plans, asks you a question and waits for your approval. For example: stop
          duplicate payment notifications.
        </p>
        <p>A simulated agent answers. It calls no model and changes no files.</p>
      </DraftForm>
    </section>
  );
}
