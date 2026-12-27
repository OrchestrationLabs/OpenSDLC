// Keep these names equal to the constants in shared/config/apiDefaults.ts.
// App.tsx stops type-checking when they drift apart.
interface ImportMetaEnv {
  readonly VITE_API_BASE_URL?: string;
  readonly VITE_API_CLIENT?: string;
}
