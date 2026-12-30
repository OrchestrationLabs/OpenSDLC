import { isRecord } from '../../../shared/api';
import type { Run, Stage, ThreadEntry, ThreadEntryKind } from './runTypes';

type OptionalField = 'text' | 'questionId' | 'revision';

/** The fields that an entry of each kind must hold. */
const REQUIRED_FIELDS: Record<ThreadEntryKind, readonly OptionalField[]> = {
  plan: ['text', 'revision'],
  question: ['text', 'questionId'],
  answer: ['text', 'questionId'],
  note: ['text'],
  stageFinished: [],
  planApproved: ['revision'],
  stageEntered: [],
  patch: ['text'],
  agentStopped: [],
};

function isKind(value: unknown): value is ThreadEntryKind {
  return typeof value === 'string' && Object.hasOwn(REQUIRED_FIELDS, value);
}

function isStage(value: unknown): value is Stage {
  return isRecord(value) && typeof value.id === 'string' && typeof value.name === 'string';
}

/** A whole number from 1. */
function isCount(value: unknown): boolean {
  return typeof value === 'number' && Number.isInteger(value) && value >= 1;
}

function isTextOrNull(value: unknown): boolean {
  return value === null || typeof value === 'string';
}

export function isRun(value: unknown): value is Run {
  return (
    isRecord(value) &&
    typeof value.id === 'string' &&
    typeof value.objective === 'string' &&
    isStage(value.stage)
  );
}

export function isThreadEntry(value: unknown): value is ThreadEntry {
  return (
    isRecord(value) &&
    isKind(value.kind) &&
    isCount(value.sequence) &&
    typeof value.time === 'string' &&
    !Number.isNaN(Date.parse(value.time)) &&
    isStage(value.stage) &&
    typeof value.isSimulated === 'boolean' &&
    isTextOrNull(value.text) &&
    isTextOrNull(value.questionId) &&
    (value.revision === null || isCount(value.revision)) &&
    REQUIRED_FIELDS[value.kind].every((field) => value[field] !== null)
  );
}
