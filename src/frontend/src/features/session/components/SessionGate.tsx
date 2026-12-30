import type { ReactNode } from 'react';
import type { SessionControl } from '../hooks/SessionControl';
import { SignInForm } from './SignInForm';

interface SessionGateProps {
  readonly session: SessionControl;
  readonly children: ReactNode;
}

/**
 * Shows a page only while the operator is signed in, and the sign-in form in its place otherwise.
 * A page whose session expired stays loaded but hidden, so no unsent text is lost.
 */
export function SessionGate({ session, children }: SessionGateProps) {
  const { state, retry } = session;

  if (state === 'checking') {
    return <p role="status">Loading…</p>;
  }
  if (state === 'unavailable') {
    return (
      <section className="panel" role="alert">
        <h2>The API could not be reached</h2>
        <p>Start it, then try again.</p>
        <button type="button" onClick={retry}>
          Retry
        </button>
      </section>
    );
  }
  return (
    <>
      {state !== 'signedIn' && <SignInForm session={session} />}
      {state !== 'signedOut' && <div hidden={state === 'expired'}>{children}</div>}
    </>
  );
}
