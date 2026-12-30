import { NavLink, Outlet } from 'react-router';
import type { SessionClient } from '../features/session/api';
import { SignOutButton } from '../features/session/components/SignOutButton';
import { useSession } from '../features/session/hooks/useSession';
import { CONNECTIVITY_PATH, START_PATH } from '../shared/routes';
import { AppFrame } from './AppFrame';

export function Layout({ client }: { readonly client: SessionClient }) {
  const session = useSession(client);
  return (
    <AppFrame
      navigation={
        <>
          <nav aria-label="Pages">
            <NavLink to={START_PATH}>Start a run</NavLink>
            <NavLink to={CONNECTIVITY_PATH}>API connectivity</NavLink>
          </nav>
          {session.state === 'signedIn' && <SignOutButton session={session} />}
        </>
      }
    >
      <Outlet context={session} />
    </AppFrame>
  );
}
