export interface BoardStage {
  readonly name: string;
  readonly agent: string;
}

/** The two fixed columns of the Phase 0 demo, in order. */
export const BOARD_STAGES: readonly BoardStage[] = [
  { name: 'Planning', agent: 'Planning agent' },
  { name: 'Implementation', agent: 'Coding agent' },
];
