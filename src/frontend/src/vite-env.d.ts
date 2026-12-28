// Keep this name equal to the constant in shared/config/apiDefaults.ts.
// main.tsx stops type-checking when they drift apart.
interface ImportMetaEnv {
  readonly VITE_API_CLIENT?: string;
}
