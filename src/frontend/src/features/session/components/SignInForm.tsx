import { useId, useState } from 'react';
import type { SessionControl } from '../hooks/SessionControl';
import { useSessionAction } from '../hooks/useSessionAction';
import { describeSessionFailure } from './describeSessionFailure';
import './SignInForm.css';

/** Where the API keeps the secret unless its settings name another file. */
const SECRET_FILE = '~/.opensdlc/operator-secret';

/** Asks for the secret of this installation. The field takes the focus, because nothing else can be done here. */
export function SignInForm({ session }: { readonly session: SessionControl }) {
  const secretId = useId();
  const [secret, setSecret] = useState('');
  const { run, isSending, failure } = useSessionAction(() => session.signIn(secret));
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
      <p>
        Paste the secret of this installation. The API keeps it in <code>{SECRET_FILE}</code> on the
        computer that runs it.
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
      {failure && <p role="alert">{describeSessionFailure(failure)}</p>}
      <button type="submit" data-primary="true" aria-disabled={isSending}>
        Sign in
      </button>
    </form>
  );
}
