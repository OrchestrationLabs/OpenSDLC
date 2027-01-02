import type {
  Run,
  SendMessage,
  ThreadEntry,
  ThreadEntryKind,
  ThreadFollower,
  ThreadSubscription,
} from './runTypes';

type EntryContent = Partial<Pick<ThreadEntry, 'text' | 'questionId' | 'revision'>>;

const AGENT_KINDS: readonly ThreadEntryKind[] = ['plan', 'question', 'stageFinished', 'patch'];

/** One scripted conversation in memory. */
export class StubRun {
  run: Run;
  private readonly entries: ThreadEntry[] = [];
  private readonly followers = new Set<ThreadFollower>();

  constructor(run: Run) {
    this.run = run;
    this.add('plan', { revision: 1, text: `Stub plan for: ${run.objective}` });
    this.add('question', { questionId: crypto.randomUUID(), text: 'Stub question. Which way?' });
  }

  follow(follower: ThreadFollower): ThreadSubscription {
    this.followers.add(follower);
    follower.onConnection('live');
    this.entries.forEach(follower.onEntry);
    return {
      reconnect: () => undefined,
      stop: () => {
        this.followers.delete(follower);
      },
    };
  }

  receive({ questionId, text }: SendMessage): ThreadEntry {
    if (questionId === null) {
      return this.add('note', { text });
    }
    const answer = this.add('answer', { questionId, text });
    this.add('plan', { revision: 2, text: `Stub plan that follows: ${text}` });
    this.add('stageFinished', {});
    return answer;
  }

  approve(revision: number): Run {
    if (!this.entries.some((entry) => entry.kind === 'planApproved')) {
      this.add('planApproved', { revision });
      this.run = { ...this.run, stage: { id: crypto.randomUUID(), name: 'Implementation' } };
      this.add('stageEntered', {});
      this.add('patch', { text: '+ Stub patch' });
      this.add('stageFinished', {});
    }
    return this.run;
  }

  private add(kind: ThreadEntryKind, content: EntryContent): ThreadEntry {
    const entry: ThreadEntry = {
      kind,
      sequence: this.entries.length + 1,
      time: new Date().toISOString(),
      stage: this.run.stage,
      isSimulated: AGENT_KINDS.includes(kind),
      text: null,
      questionId: null,
      revision: null,
      ...content,
    };
    this.entries.push(entry);
    this.followers.forEach((follower) => {
      follower.onEntry(entry);
    });
    return entry;
  }
}
