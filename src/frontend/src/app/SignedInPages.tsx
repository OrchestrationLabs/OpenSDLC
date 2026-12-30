import { Outlet, useOutletContext } from 'react-router';
import { SessionGate } from '../features/session/components/SessionGate';
import type { SessionControl } from '../features/session/hooks/SessionControl';

/** The part of the layout whose pages need a session. The layout hands the session down. */
export function SignedInPages() {
  const session = useOutletContext<SessionControl>();
  return (
    <SessionGate session={session}>
      <Outlet />
    </SessionGate>
  );
}
