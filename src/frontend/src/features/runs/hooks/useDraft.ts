import { useRef, useState } from 'react';
import type { ApiFailure, ApiResult } from '../../../shared/api';
import type { Draft } from './Draft';

type Send = (id: string, text: string) => Promise<ApiResult<unknown>>;

/**
 * Holds a text until the API takes it. Sending the same text to the same target again
 * repeats its id, so a retry after a lost reply stores it once.
 */
export function useDraft(target: string, send: Send): Draft {
  const [text, setText] = useState('');
  const [isSending, setIsSending] = useState(false);
  const [failure, setFailure] = useState<ApiFailure>();
  const attempt = useRef({ id: '', content: '' });

  const submit = async () => {
    const content = JSON.stringify([target, text]);
    if (attempt.current.content !== content) {
      attempt.current = { id: crypto.randomUUID(), content };
    }
    setIsSending(true);
    setFailure(undefined);
    const result = await send(attempt.current.id, text);
    setIsSending(false);
    if (result.kind === 'failed') {
      setFailure(result);
      return;
    }
    attempt.current = { id: '', content: '' };
    setText('');
  };

  return {
    text,
    isSending,
    failure,
    write: setText,
    submit: () => {
      if (!isSending) {
        void submit();
      }
    },
  };
}
