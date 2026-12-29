import { expect, test } from 'vitest';
import { CONNECTED, unavailable } from '../../../../src/features/health/api';
import { describeConnectivity } from '../../../../src/features/health/components/describeConnectivity';
import { API_CLIENT_VARIABLE } from '../../../../src/shared/config/configSettings';

test.each([
  [{ kind: 'checking' } as const, 'Checking'],
  [CONNECTED, 'Connected'],
  [unavailable('unreachable'), 'Unavailable'],
])('labels the state %o as %s', (state, label) => {
  expect(describeConnectivity(state, 'http').label).toBe(label);
  expect(describeConnectivity(state, 'stub').label).toBe(`${label} (stub)`);
});

test.each([
  ['unreachable', /failed before the API answered/],
  ['timed-out', /did not answer within 5 seconds/],
  ['unexpected-response', /answered without a healthy status/],
] as const)('explains the %s reason and how to recover', (reason, explanation) => {
  const { detail } = describeConnectivity(unavailable(reason), 'http');

  expect(detail).toMatch(explanation);
  expect(detail).toMatch(/Start the API, then retry\.$/);
});

test('says that the stub answered and how to call the API', () => {
  const { detail } = describeConnectivity(CONNECTED, 'stub');

  expect(detail).toContain('stub client answers in place of the API');
  expect(detail).toContain(`${API_CLIENT_VARIABLE}=http`);
});
