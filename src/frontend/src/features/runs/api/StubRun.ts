import type { Run, SendMessage, ThreadEntry, ThreadEntryKind, ThreadFollower } from './runTypes';

type EntryContent = Partial<Pick<ThreadEntry, 'text' | 'questionId' | 'revision'>>;

/** One scripted conversation in memory. */
export class StubRun {
  readonly run: Run;
  private readonly entries: ThreadEntry[] = [];
  private readonly followers = new Set<ThreadFollower>();

  constructor(run: Run) {
    this.run = run;
    this.add('plan', { revision: 1, text: `Stub plan for: ${run.objective}` });
    this.add('question', { questionId: crypto.randomUUID(), text: 'Stub question. Which way?' });
  }

  follow(follower: ThreadFollower): () => void {
    this.followers.add(follower);
    follower.onConnection('live');
    this.entries.forEach(follower.onEntry);
    return () => {
      this.followers.delete(follower);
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

  private add(kind: ThreadEntryKind, content: EntryContent): ThreadEntry {
    const entry: ThreadEntry = {
      kind,
      sequence: this.entries.length + 1,
      time: new Date().toISOString(),
      stage: this.run.stage,
      isSimulated: kind !== 'answer' && kind !== 'note',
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
