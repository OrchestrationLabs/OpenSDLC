import { act, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import {
  createStubRunClient,
  type ThreadConnection,
  type ThreadFollower,
} from '../../../../src/features/runs/api';
import { failed } from '../../../../src/shared/api';
import { entryWith } from '../../../support/entryWith';
import {
  ANSWER_FIELD,
  entries,
  IMPLEMENTATION_NOTE_FIELD,
  openRun,
  PLANNING_NOTE_FIELD,
  RUN_ID,
  stageSection,
} from '../../../support/openRun';

const APPROVE = { name: 'Approve revision 2' };
const CONNECT = { name: 'Connect now' };
const REMOVE = { name: 'Remove run' };
const KEEP = { name: 'Keep it' };
const DELETE = { name: 'Delete for good' };

function column(stage: string) {
  const heading = within(screen.getByRole('list', { name: 'Board' })).getByRole('heading', {
    name: stage,
  });
  return within(heading.closest('li') ?? heading);
}

function cardIn(stage: string) {
  return column(stage).queryByRole('article', { name: 'Card' });
}

async function openFinishedPlan() {
  const user = userEvent.setup();
  const runs = await openRun();
  await user.type(screen.getByLabelText(ANSWER_FIELD), 'Use the event id');
  await user.click(screen.getByRole('button', { name: 'Send answer' }));
  await screen.findByRole('button', APPROVE);
  return { user, runs };
}

test('a new run is one card in Planning', async () => {
  await openRun();

  expect(cardIn('Planning')).toHaveTextContent('Send one notificationNeeds input');
  expect(cardIn('Implementation')).not.toBeInTheDocument();
  expect(column('Implementation').getByText('Not started')).toBeVisible();
  expect(screen.queryByRole('button', { name: /approve/i })).not.toBeInTheDocument();
});

test('approves the plan with the keyboard and shows the patch in Implementation', async () => {
  const { user } = await openFinishedPlan();
  expect(cardIn('Planning')).toHaveTextContent('Needs approval');

  screen.getByRole('button', APPROVE).focus();
  await user.keyboard('{Enter}');

  expect(await screen.findByRole('region', { name: 'Patch' })).toHaveTextContent('+ Stub patch');
  expect(entries()).toEqual(['Implementation started', 'Proposed patch', 'Implementation finished']);
  expect(cardIn('Planning')).not.toBeInTheDocument();
  expect(cardIn('Implementation')).toHaveTextContent('Completed');
  expect(screen.queryByRole('button', APPROVE)).not.toBeInTheDocument();
  expect(screen.getByRole('heading', { name: 'Conversation' })).toHaveFocus();
});

test('shows the whole objective beside the conversation, because the card clips a long one', async () => {
  await openRun();

  expect(screen.getByRole('region', { name: 'Objective' })).toHaveTextContent(
    'Send one notification',
  );
});

test('links to the question and then to the plan that waits', async () => {
  await openRun();
  expect(screen.getByRole('link', { name: 'Answer the question' })).toHaveAttribute(
    'href',
    `#${screen.getByRole('region', { name: 'Planning agent asks' }).id}`,
  );

  await userEvent.type(screen.getByLabelText(ANSWER_FIELD), 'Use the event id');
  await userEvent.click(screen.getByRole('button', { name: 'Send answer' }));

  expect(await screen.findByRole('link', { name: 'Review the plan' })).toHaveAttribute(
    'href',
    `#${screen.getByRole('region', { name: 'Planning · Approve plan revision 2' }).id}`,
  );
});

test('writing approved as a note does not move the card', async () => {
  const { user } = await openFinishedPlan();

  await user.type(screen.getByLabelText(PLANNING_NOTE_FIELD), 'approved');
  await user.click(screen.getByRole('button', { name: 'Add note' }));

  expect(await screen.findByText('approved')).toBeVisible();
  expect(cardIn('Planning')).toHaveTextContent('Needs approval');
});

test('says why an approval was refused and lets the operator try again', async () => {
  const { user, runs } = await openFinishedPlan();
  vi.spyOn(runs, 'approve').mockResolvedValueOnce(failed('refused', 'Another revision waits.'));

  await user.click(screen.getByRole('button', APPROVE));

  expect(await screen.findByRole('alert')).toHaveTextContent('Another revision waits.');
  expect(cardIn('Planning')).toHaveTextContent('Needs approval');

  await user.click(screen.getByRole('button', APPROVE));

  expect(cardIn('Implementation')).toBeVisible();
});

test('an unsent note stays with Planning after the approval, until the operator sends it on', async () => {
  const { user, runs } = await openFinishedPlan();
  await user.type(screen.getByLabelText(PLANNING_NOTE_FIELD), 'About the plan');
  await user.click(screen.getByRole('button', APPROVE));

  expect(await screen.findByRole('alert')).toHaveTextContent('The card left Planning');
  expect(screen.getByLabelText(PLANNING_NOTE_FIELD)).toHaveValue('About the plan');
  await user.click(screen.getByRole('button', { name: 'Add note' }));
  expect(await screen.findByText('The card has left this stage.')).toBeVisible();
  expect(entries()).not.toContain('Note');

  const send = vi.spyOn(runs, 'send');
  await user.click(screen.getByRole('radio', { name: 'Note' }));
  await user.click(screen.getByRole('button', { name: 'Add note' }));

  expect(send.mock.calls[0]?.[0].stage.name).toBe('Implementation');
  expect(entries()).toContain('Note');
  expect(screen.queryByRole('alert')).not.toBeInTheDocument();
});

test('a finished stage folds to one line and opens on demand', async () => {
  const { user } = await openFinishedPlan();
  await user.click(screen.getByRole('button', APPROVE));
  expect(stageSection('Planning')).toHaveTextContent('Plan revision 2 approved');
  expect(entries()).not.toContain('Answer');

  screen.getByRole('button', { name: 'Planning', expanded: false }).focus();
  await user.keyboard('{Enter}');

  expect(entries()).toContain('Answer');
  expect(entries()).toContain('Proposed patch');
});

test('reading Planning from the board moves only the reader', async () => {
  const { user } = await openFinishedPlan();
  await user.click(screen.getByRole('button', APPROVE));
  await user.type(await screen.findByLabelText(IMPLEMENTATION_NOTE_FIELD), 'Looks good');
  await user.selectOptions(screen.getByRole('combobox', { name: 'Stage' }), 'Implementation');

  await user.click(screen.getByRole('button', { name: 'Read Planning' }));

  expect(within(stageSection('Planning')).getByRole('heading')).toHaveFocus();
  expect(entries()).toContain('Plan revision 2 approved');
  expect(entries()).toContain('Proposed patch');
  expect(cardIn('Implementation')).toBeVisible();
  expect(screen.getByLabelText(IMPLEMENTATION_NOTE_FIELD)).toHaveValue('Looks good');
});

/** Opens a run whose stream the test drives by hand. */
async function openDrivenRun(plan = 'A plan') {
  const runs = createStubRunClient();
  const followers: ThreadFollower[] = [];
  const reconnect = vi.fn();
  vi.spyOn(runs, 'follow').mockImplementation((_id, follower) => {
    followers.push(follower);
    return { reconnect, stop: () => undefined };
  });
  await openRun(runs);
  const drive = (connection: ThreadConnection) => {
    act(() => {
      followers.at(-1)?.onEntry(entryWith({ kind: 'plan', revision: 2, text: plan }));
      followers.at(-1)?.onEntry(entryWith({ kind: 'stageFinished', sequence: 2 }));
      followers.at(-1)?.onConnection(connection);
    });
    return followers.at(-1);
  };
  return { drive, reconnect, runs };
}

test('an agent that stops with an error is shown', async () => {
  const { drive } = await openDrivenRun();
  const follower = drive('live');

  act(() => {
    follower?.onEntry(entryWith({ kind: 'agentStopped', sequence: 3 }));
  });

  expect(screen.getByRole('status')).toHaveTextContent('stopped with an error');
  expect(cardIn('Planning')).toHaveTextContent('Failed');
  expect(screen.queryByRole('button', APPROVE)).not.toBeInTheDocument();
});

test('an approval that the conversation has not confirmed yet says so and cannot be sent again', async () => {
  const { drive } = await openDrivenRun();
  drive('reconnecting');

  await userEvent.click(screen.getByRole('button', APPROVE));

  expect(await screen.findByText(/Revision 2 is approved/)).toHaveRole('status');
  expect(screen.queryByRole('button', APPROVE)).not.toBeInTheDocument();
  expect(cardIn('Planning')).toBeVisible();
});

test('removes a finished run with the keyboard and opens the start page', async () => {
  const { user, runs } = await openFinishedPlan();
  expect(screen.queryByRole('button', REMOVE)).not.toBeInTheDocument();
  await user.click(screen.getByRole('button', APPROVE));

  (await screen.findByRole('button', REMOVE)).focus();
  await user.keyboard('{Enter}');
  expect(screen.getByRole('button', KEEP)).toHaveFocus();
  await user.keyboard('{Tab}{Enter}');

  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
  await expect(runs.find(RUN_ID)).resolves.toEqual(failed('not-found'));
});

test('a run is kept when the operator changes their mind', async () => {
  const { user, runs } = await openFinishedPlan();
  await user.click(screen.getByRole('button', APPROVE));
  const remove = vi.spyOn(runs, 'remove');

  await user.click(await screen.findByRole('button', REMOVE));
  await user.keyboard('{Enter}');

  expect(screen.queryByRole('button', DELETE)).not.toBeInTheDocument();
  expect(screen.getByRole('button', REMOVE)).toHaveFocus();
  expect(remove).not.toHaveBeenCalled();
});

test('a removal under way can no longer be called off', async () => {
  const { user, runs } = await openFinishedPlan();
  await user.click(screen.getByRole('button', APPROVE));
  vi.spyOn(runs, 'remove').mockReturnValueOnce(new Promise(() => undefined));

  await user.click(await screen.findByRole('button', REMOVE));
  await user.click(screen.getByRole('button', DELETE));
  await user.click(screen.getByRole('button', KEEP));

  expect(screen.getByRole('button', DELETE)).toBeVisible();
  expect(screen.getByRole('button', KEEP)).toHaveAttribute('aria-disabled', 'true');
});

test('a run that is already gone counts as removed', async () => {
  const { user, runs } = await openFinishedPlan();
  await user.click(screen.getByRole('button', APPROVE));
  await runs.remove(RUN_ID);

  await user.click(await screen.findByRole('button', REMOVE));
  await user.click(screen.getByRole('button', DELETE));

  expect(await screen.findByRole('heading', { name: 'Start a run' })).toBeVisible();
});

test('says why a run was not removed and keeps it', async () => {
  const { user, runs } = await openFinishedPlan();
  await user.click(screen.getByRole('button', APPROVE));
  vi.spyOn(runs, 'remove').mockResolvedValueOnce(failed('refused', 'Still running.'));

  await user.click(await screen.findByRole('button', REMOVE));
  await user.click(screen.getByRole('button', DELETE));

  expect(await screen.findByRole('alert')).toHaveTextContent('Still running.');
  expect(cardIn('Implementation')).toBeVisible();
});

test.each([
  ['reconnecting', 'The connection was lost'],
  ['unreadable', 'cannot read'],
] as const)('an operator can connect at once while the conversation is %s', async (connection, reason) => {
  const { drive, reconnect } = await openDrivenRun();
  drive(connection);
  expect(screen.getByRole('status')).toHaveTextContent(reason);
  expect(entries()).toEqual(['Plan, revision 2', 'Planning finished']);

  screen.getByRole('button', CONNECT).focus();
  await userEvent.keyboard('{Enter}');

  expect(reconnect).toHaveBeenCalledTimes(1);
  expect(screen.getByRole('status')).toHaveFocus();
});

test('a live conversation needs no button to connect', async () => {
  const { drive } = await openDrivenRun();

  drive('live');

  expect(screen.queryByRole('button', CONNECT)).not.toBeInTheDocument();
});

test('shows hidden characters of a plan as codes, and approves the revision as it is', async () => {
  const { drive, runs } = await openDrivenRun('Pay \u202Eeno\u202C\u200B now');
  const approve = vi.spyOn(runs, 'approve');
  drive('live');
  const shown = 'Pay [U+202E]eno[U+202C][U+200B] now';
  expect(screen.getByRole('region', { name: 'Plan to approve' }).textContent).toBe(shown);
  expect(within(screen.getByRole('log')).getByText(shown)).toBeVisible();

  await userEvent.click(screen.getByRole('button', APPROVE));

  expect(approve).toHaveBeenCalledWith(expect.objectContaining({ id: RUN_ID }), 2);
});

test.each(['question', 'patch'] as const)('shows hidden characters of a %s as codes', async (kind) => {
  const { drive } = await openDrivenRun();
  const follower = drive('live');

  act(() => {
    follower?.onEntry(entryWith({ kind, sequence: 3, questionId: 'q', text: '+ a\u2066b\r\n+\tc\n' }));
  });

  expect(screen.getByRole('log').textContent).toContain('a[U+2066]b\r\n+\tc');
  expect(document.body.textContent).not.toContain('\u2066');
});

test('shows hidden characters of the objective as codes', async () => {
  await openRun(undefined, 'Pay \u202Eeno');

  expect(cardIn('Planning')).toHaveTextContent('Pay [U+202E]eno');
  expect(screen.getByRole('region', { name: 'Objective' })).toHaveTextContent('Pay [U+202E]eno');
});

test('says why the output of an agent was refused', async () => {
  const { drive } = await openDrivenRun();
  const follower = drive('live');
  const reason = 'The plan was refused, because it is longer than 20,000 characters.';

  act(() => {
    follower?.onEntry(entryWith({ kind: 'agentStopped', sequence: 3, text: reason }));
  });

  expect(within(screen.getByRole('log')).getByText(reason)).toBeVisible();
  expect(screen.queryByRole('button', APPROVE)).not.toBeInTheDocument();
});

test('a run that is gone cannot be approved', async () => {
  const { drive } = await openDrivenRun();

  drive('gone');

  expect(screen.queryByRole('button', APPROVE)).not.toBeInTheDocument();
});
