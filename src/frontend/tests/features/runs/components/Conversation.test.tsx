import { act, fireEvent, render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import { createStubRunClient, type Run, type ThreadEntry } from '../../../../src/features/runs/api';
import { Conversation } from '../../../../src/features/runs/components/Conversation';
import { useReading } from '../../../../src/features/runs/hooks/useReading';
import { entryWith } from '../../../support/entryWith';
import { entries as shownEntries, stageSection } from '../../../support/openRun';

const PLANNING = { id: 'stage-1', name: 'Planning' };
const CODING = { id: 'stage-2', name: 'Implementation' };
const PLANNING_AGAIN = { id: 'stage-3', name: 'Planning' };
const RUN: Run = { id: 'run-1', objective: 'Send one notification', stage: PLANNING };
const NEW_MESSAGES = { name: 'New messages' };

const QUESTION = entryWith({ kind: 'question', questionId: 'q', text: 'Which way?', sequence: 3 });

const TWO_STAGES: readonly ThreadEntry[] = [
  entryWith({ kind: 'plan', revision: 1, text: 'First plan' }),
  entryWith({ kind: 'planApproved', revision: 1, sequence: 2 }),
  entryWith({ kind: 'patch', text: '+ a line', stage: CODING, sequence: 3 }),
];

const VIEW_HEIGHT = 100;

interface PageProps {
  readonly entries: readonly ThreadEntry[];
}

function Page({ entries }: PageProps) {
  const client = createStubRunClient();
  const stage = entries.at(-1)?.stage ?? RUN.stage;
  return (
    <Conversation
      client={client}
      run={{ ...RUN, stage }}
      entries={entries}
      reading={useReading(entries)}
      isGone={false}
    />
  );
}

/** Shows a conversation in a box that is lower than its content. */
function show(entries: readonly ThreadEntry[]) {
  const { rerender } = render(<Page entries={entries} />);
  const log = screen.getByRole('log');
  vi.spyOn(log, 'scrollHeight', 'get').mockReturnValue(1000);
  vi.spyOn(log, 'clientHeight', 'get').mockReturnValue(VIEW_HEIGHT);
  return {
    log,
    scrollTo: (top: number) => {
      log.scrollTop = top;
      fireEvent.scroll(log);
    },
    receive: (next: readonly ThreadEntry[]) => {
      act(() => {
        rerender(<Page entries={next} />);
      });
    },
  };
}

test('a new message scrolls into view while the reader is at the end', () => {
  const { log, receive } = show(TWO_STAGES.slice(0, 1));

  receive(TWO_STAGES.slice(0, 2));

  expect(log.scrollTop).toBe(1000);
  expect(screen.queryByRole('button', NEW_MESSAGES)).not.toBeInTheDocument();
});

test('a question that arrives while older messages are read shows above the field and moves nothing', async () => {
  const { log, scrollTo, receive } = show(TWO_STAGES.slice(0, 1));
  scrollTo(200);

  receive([...TWO_STAGES.slice(0, 1), { ...QUESTION, sequence: 2 }]);

  expect(log.scrollTop).toBe(200);
  expect(screen.getByRole('region', { name: 'Planning agent asks' })).toHaveTextContent(
    'Which way?',
  );

  await userEvent.click(screen.getByRole('button', NEW_MESSAGES));

  expect(log.scrollTop).toBe(1000);
  expect(log).toHaveFocus();
  expect(screen.queryByRole('button', NEW_MESSAGES)).not.toBeInTheDocument();
});

test('a stage stays open when it ends while it is read, also after the reader returns to the end', () => {
  const { scrollTo, receive } = show(TWO_STAGES.slice(0, 2));
  scrollTo(200);

  receive(TWO_STAGES);
  expect(shownEntries()).toContain('Plan, revision 1');

  scrollTo(1000 - VIEW_HEIGHT);
  expect(shownEntries()).toContain('Plan, revision 1');
});

test('a stage that runs again appears at the end under a heading of its own', () => {
  show([...TWO_STAGES, entryWith({ kind: 'plan', revision: 2, stage: PLANNING_AGAIN, sequence: 4 })]);

  expect(
    within(screen.getByRole('log'))
      .getAllByRole('heading')
      .map((heading) => heading.textContent),
  ).toEqual(['Planning', 'Implementation', 'Planning, visit 2']);
  expect(within(stageSection('Planning, visit 2')).getByText('Plan, revision 2')).toBeVisible();
});

test.each([
  ['All stages', 'Plan', ['Plan, revision 1']],
  ['All stages', 'Changes', ['Proposed patch']],
  ['Planning', 'All', ['Plan, revision 1', 'Plan revision 1 approved']],
  ['Implementation', 'Plan', []],
])('filtering %s by %s only hides entries', async (stage, filter, expected) => {
  show(TWO_STAGES);

  await userEvent.selectOptions(screen.getByRole('combobox', { name: 'Stage' }), stage);
  await userEvent.click(screen.getByRole('button', { name: filter }));

  expect(shownEntries()).toEqual(expected);
  expect(screen.getByLabelText('Note on Run run-1 · Implementation')).toBeVisible();
});

test('a question that a filter hides still shows above the field', async () => {
  const { receive } = show(TWO_STAGES.slice(0, 1));
  await userEvent.click(screen.getByRole('button', { name: 'Changes' }));

  receive([...TWO_STAGES.slice(0, 1), { ...QUESTION, sequence: 2 }]);

  expect(shownEntries()).toEqual([]);
  expect(screen.getByText('No message matches the filter.')).toBeVisible();
  expect(screen.getByRole('region', { name: 'Planning agent asks' })).toBeVisible();
});

test('shows a conversation of 1,000 entries', () => {
  const many = Array.from({ length: 1000 }, (_, index) =>
    entryWith({ sequence: index + 1, text: `Note ${String(index + 1)}` }),
  );

  show(many);

  expect(shownEntries()).toHaveLength(1000);
});
