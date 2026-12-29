interface Problem {
  readonly detail?: string;
  readonly errors?: Readonly<Record<string, readonly string[]>>;
}

/** Returns the first explanation in an API error, or undefined when it holds none. */
export function readProblem(body: unknown): string | undefined {
  const problem = body as Problem | null;
  return Object.values(problem?.errors ?? {})[0]?.[0] ?? problem?.detail;
}
