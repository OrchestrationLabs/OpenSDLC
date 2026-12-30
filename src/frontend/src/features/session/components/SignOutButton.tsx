import type { SessionControl } from '../hooks/SessionControl';
import { useSessionAction } from '../hooks/useSessionAction';
import { describeSessionFailure } from './describeSessionFailure';

/** Ends the session. After a failure it says that the operator is still signed in. */
export function SignOutButton({ session }: { readonly session: SessionControl }) {
  const { run, isSending, failure } = useSessionAction(session.signOut);
  return (
    <>
      <button type="button" aria-disabled={isSending} onClick={run}>
        Sign out
      </button>
      {failure && <p role="alert">You are still signed in. {describeSessionFailure(failure)}</p>}
    </>
  );
}
