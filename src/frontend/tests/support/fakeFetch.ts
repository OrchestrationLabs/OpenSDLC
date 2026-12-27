import { vi } from 'vitest';

/** A fetch that answers every request with the given status and body. */
export function fetchAnswering(status: number, body: string) {
  return vi.fn<typeof fetch>(() => Promise.resolve(new Response(body, { status })));
}

/** A fetch that fails the way a refused connection does. */
export function fetchFailing() {
  return vi.fn<typeof fetch>(() => Promise.reject(new TypeError('fetch failed')));
}

/** A fetch that never answers and rejects only when its signal aborts. */
export function fetchHanging() {
  return vi.fn<typeof fetch>((_input, init) => {
    const signal = init?.signal;
    return new Promise((_resolve, reject) => {
      signal?.addEventListener('abort', () => {
        reject(signal.reason as Error);
      });
    });
  });
}
