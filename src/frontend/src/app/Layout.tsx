import { NavLink, Outlet } from 'react-router';
import { CONNECTIVITY_PATH, START_PATH } from '../shared/routes';
import { AppFrame } from './AppFrame';

export function Layout() {
  return (
    <AppFrame
      navigation={
        <nav aria-label="Pages">
          <NavLink to={START_PATH}>Start a run</NavLink>
          <NavLink to={CONNECTIVITY_PATH}>API connectivity</NavLink>
        </nav>
      }
    >
      <Outlet />
    </AppFrame>
  );
}
