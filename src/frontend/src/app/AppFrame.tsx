import type { ReactNode } from 'react';

const LOGO_PATH = '/logo.svg';

interface AppFrameProps {
  readonly navigation?: ReactNode;
  readonly children: ReactNode;
}

/** The header and the frame around every page. `index.html` shows the same one while the code loads. */
export function AppFrame({ navigation, children }: AppFrameProps) {
  return (
    <div className="app">
      <header className="app-header">
        <img src={LOGO_PATH} alt="" width="28" height="22" />
        <h1>OpenSDLC</h1>
        {navigation}
      </header>
      <main>{children}</main>
    </div>
  );
}
