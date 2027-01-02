import { useId, useState } from 'react';
import type { SessionControl } from '../hooks/SessionControl';
import { useSessionAction } from '../hooks/useSessionAction';
import { describeSessionFailure } from './describeSessionFailure';
import { SignInCommand } from './SignInCommand';
import './SignInForm.css';

/** Where the API keeps the secret unless its settings name another file. */
const SECRET_FILE = '~/.opensdlc/operator-secret';

/** Shows how to get a sign-in link, or takes the secret of this installation. The field for it has the focus. */
export function SignInForm({ session }: { readonly session: SessionControl }) {
  const secretId = useId();
  const [secret, setSecret] = useState('');
  const { run, isSending, failure } = useSessionAction(() => session.signIn(secret));
  const problem = failure ?? session.linkFailure;
  return (
    <form
      className="sign-in-form panel"
      onSubmit={(event) => {
        event.preventDefault();
        run();
      }}
    >
      <h2>Sign in</h2>
      {session.state === 'expired' && (
        <p role="alert">Your session ended. Sign in again to continue where you were.</p>
      )}
      <p>Run this command in the OpenSDLC folder. It prints a link that signs you in once.</p>
      <SignInCommand />
      <p>
        Or paste the secret of this installation. The API keeps it in <code>{SECRET_FILE}</code> on
        the computer that runs it.
      </p>
      <label htmlFor={secretId}>Secret</label>
      <input
        id={secretId}
        type="password"
        autoComplete="current-password"
        autoFocus
        required
        value={secret}
        readOnly={isSending}
        onChange={(event) => {
          setSecret(event.target.value);
        }}
      />
      {problem && <p role="alert">{describeSessionFailure(problem)}</p>}
      <button type="submit" data-primary="true" aria-disabled={isSending}>
        Sign in
      </button>
    </form>
  );
}
