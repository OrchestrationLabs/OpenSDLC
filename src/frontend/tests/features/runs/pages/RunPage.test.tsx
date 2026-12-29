import { act, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import {
  createStubRunClient,
  type RunClient,
  type ThreadFollower,
} from '../../../../src/features/runs/api';
import { failed } from '../../../../src/shared/api';
import { runPath } from '../../../../src/shared/routes';
import { renderApp } from '../../../support/renderApp';
import { stubClients } from '../../../support/stubClients';

const RUN_ID = 'run-1';

const ANSWER = 'Use PostgreSQL';

/** Closes the open question the way another browser tab would. */
async function answerElsewhere(runs: RunClient) {
  const run = await runs.start({ id: RUN_ID, objective: '' });
  const asked: (string | null)[] = [];
  const stop = runs.follow(RUN_ID, {
    onEntry: (entry) => asked.push(entry.questionId),
    onConnection: () => undefined,
  });
  stop();
  if (run.kind === 'ok') {
    const questionId = asked.find((id) => id !== null) ?? null;
    await act(() => runs.send(run.value, { id: 'elsewhere', questionId, text: 'Use Redis' }));
  }
}

async function openRun(runs: RunClient = createStubRunClient()) {
  await runs.start({ id: RUN_ID, objective: 'Send one notification' });
  renderApp(runPath(RUN_ID), stubClients({ runs }));
  await screen.findByRole('log');
  return runs;
}

function entries() {
  return within(screen.getByRole('log'))
    .getAllByRole('listitem')
    .map((item) => within(item).getByRole('strong').textContent);
}

test('answers the question with the keyboard and shows the revised plan', async () => {
  const user = userEvent.setup();
  await openRun();
  expect(screen.getByRole('status')).toHaveTextContent('waits for your answer');

  await user.type(screen.getByLabelText('Your answer to Planning'), 'Use PostgreSQL');
  await user.tab();
  await user.keyboard('{Enter}');

  expect(await screen.findByText('Stub plan that follows: Use PostgreSQL')).toBeVisible();
  expect(entries()).toEqual([
    'Plan, revision 1',
    'Question, closed',
    'Answer',
    'Plan, revision 2',
    'Planning finished',
  ]);
  expect(screen.getByLabelText('Your note to Planning')).toHaveValue('');
});

test('writing approved as a note leaves the question open and approves nothing', async () => {
  const user = userEvent.setup();
  await openRun();

  await user.click(screen.getByRole('radio', { name: 'Note' }));
  await user.type(screen.getByLabelText('Your note to Planning'), 'approved');
  await user.click(screen.getByRole('button', { name: 'Add note' }));

  expect(await screen.findByText('approved')).toBeVisible();
  expect(entries()).toEqual(['Plan, revision 1', 'Question, waiting for your answer', 'Note']);
  expect(screen.queryByRole('button', { name: /approve/i })).not.toBeInTheDocument();
});

test('keeps the answer and says why when the API refuses it', async () => {
  const user = userEvent.setup();
  const runs = await openRun();
  vi.spyOn(runs, 'send').mockResolvedValueOnce(failed('refused', 'No longer waits.'));

  await user.type(screen.getByLabelText('Your answer to Planning'), 'Use PostgreSQL');
  await user.click(screen.getByRole('button', { name: 'Send answer' }));

  expect(await screen.findByRole('alert')).toHaveTextContent('No longer waits.');
  expect(screen.getByLabelText('Your answer to Planning')).toHaveValue('Use PostgreSQL');
});

test('an answer stays an answer when its question closes, until the operator chooses a note', async () => {
  const user = userEvent.setup();
  const runs = await openRun();
  await user.type(screen.getByLabelText('Your answer to Planning'), ANSWER);

  await answerElsewhere(runs);

  expect(screen.getByLabelText('Your answer to Planning')).toHaveValue(ANSWER);
  expect(screen.getByRole('alert')).toHaveTextContent('question closed');
  expect(entries()).not.toContain('Note');

  await user.click(screen.getByRole('radio', { name: 'Note' }));
  await user.click(screen.getByRole('button', { name: 'Add note' }));

  expect(entries()).toContain('Note');
  expect(screen.queryByRole('alert')).not.toBeInTheDocument();
});

test('a retry after a lost reply repeats the answer with the same id', async () => {
  const user = userEvent.setup();
  const runs = await openRun();
  const send = vi.spyOn(runs, 'send').mockResolvedValue(failed('timed-out'));
  await user.type(screen.getByLabelText('Your answer to Planning'), ANSWER);
  await user.click(screen.getByRole('button', { name: 'Send answer' }));
  const first = send.mock.calls[0]?.[1];
  send.mockRestore();
  await answerElsewhere(runs);
  const retry = vi.spyOn(runs, 'send');

  await user.click(screen.getByRole('button', { name: 'Send answer' }));

  expect(retry.mock.calls[0]?.[1]).toEqual(first);
  expect(first?.questionId).not.toBeNull();
});

test('another run starts without the conversation and the draft of the first', async () => {
  const user = userEvent.setup();
  const runs = createStubRunClient();
  await runs.start({ id: RUN_ID, objective: 'First objective' });
  await runs.start({ id: 'run-2', objective: 'Second objective' });
  const router = renderApp(runPath(RUN_ID), stubClients({ runs }));
  await user.type(await screen.findByLabelText('Your answer to Planning'), ANSWER);
  let load: () => void = () => undefined;
  const found = await runs.find('run-2');
  vi.spyOn(runs, 'find').mockReturnValueOnce(
    new Promise((resolve) => {
      load = () => {
        resolve(found);
      };
    }),
  );

  await act(() => router.navigate(runPath('run-2')));
  expect(screen.getByRole('status')).toHaveTextContent('Loading the run');
  expect(screen.queryByText('First objective')).not.toBeInTheDocument();
  act(load);

  expect(await screen.findByText('Second objective')).toBeVisible();
  expect(screen.getByLabelText('Your answer to Planning')).toHaveValue('');
});

test.each([
  ['All', ['Plan, revision 1', 'Question, waiting for your answer']],
  ['Plan', ['Plan, revision 1']],
  ['Activity', ['Question, waiting for your answer']],
])('the filter %s only hides entries', async (filter, expected) => {
  await openRun();

  await userEvent.click(screen.getByRole('button', { name: filter }));

  expect(entries()).toEqual(expected);
  expect(screen.getByLabelText('Your answer to Planning')).toBeVisible();
});

test('says that the run is gone and takes no more messages', async () => {
  const runs = createStubRunClient();
  const followers: ThreadFollower[] = [];
  vi.spyOn(runs, 'follow').mockImplementation((_id, follower) => {
    followers.push(follower);
    return () => undefined;
  });
  await openRun(runs);

  act(() => {
    followers.at(-1)?.onConnection('gone');
  });

  expect(screen.getByRole('status')).toHaveTextContent('This run is gone');
  expect(screen.queryByRole('textbox')).not.toBeInTheDocument();
});

test('recovers with a retry when the run could not be loaded', async () => {
  const runs = createStubRunClient();
  vi.spyOn(runs, 'find').mockResolvedValueOnce(failed('unreachable'));
  await runs.start({ id: RUN_ID, objective: 'Send one notification' });
  renderApp(runPath(RUN_ID), stubClients({ runs }));
  expect(await screen.findByRole('alert')).toHaveTextContent('could not be reached');

  await userEvent.click(screen.getByRole('button', { name: 'Retry' }));

  expect(await screen.findByRole('log')).toBeVisible();
});

test('explains an unknown run', async () => {
  renderApp(runPath('unknown'), stubClients());

  expect(await screen.findByRole('alert')).toHaveTextContent('does not know this run');
});
