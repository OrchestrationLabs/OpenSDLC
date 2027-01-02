import { NavLink, Outlet } from 'react-router';
import type { SessionClient } from '../features/session/api';
import type { ApiFailure } from '../shared/api';
import { SignOutButton } from '../features/session/components/SignOutButton';
import { useSession } from '../features/session/hooks/useSession';
import { CONNECTIVITY_PATH, START_PATH } from '../shared/routes';
import { AppFrame } from './AppFrame';

interface LayoutProps {
  readonly client: SessionClient;
  readonly linkFailure: ApiFailure | undefined;
}

export function Layout({ client, linkFailure }: LayoutProps) {
  const session = useSession(client, linkFailure);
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
