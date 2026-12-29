import { NavLink, Outlet } from 'react-router';
import { CONNECTIVITY_PATH, START_PATH } from '../shared/routes';

export function Layout() {
  return (
    <main>
      <h1>OpenSDLC</h1>
      <nav aria-label="Pages">
        <NavLink to={START_PATH}>Start a run</NavLink>{' '}
        <NavLink to={CONNECTIVITY_PATH}>API connectivity</NavLink>
      </nav>
      <Outlet />
    </main>
  );
}
