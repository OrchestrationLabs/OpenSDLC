import { useState } from 'react';
import './SignInCommand.css';

/** Asks the running API for a one-time link. The API was built when it started, so nothing is built again. */
const COMMAND = 'dotnet run --no-build --project src/backend/OpenSDLC.Api -- sign-in-link';

/** Shows the command that prints a sign-in link. The page cannot create a link itself. */
export function SignInCommand() {
  const [outcome, setOutcome] = useState('');

  const copy = async () => {
    try {
      await navigator.clipboard.writeText(COMMAND);
      setOutcome('Copied.');
    } catch {
      setOutcome('The browser did not copy it. Select the command and copy it yourself.');
    }
  };

  return (
    <div className="sign-in-command">
      <code>{COMMAND}</code>
      <button type="button" onClick={() => void copy()}>
        Copy
      </button>
      <span role="status">{outcome}</span>
    </div>
  );
}
