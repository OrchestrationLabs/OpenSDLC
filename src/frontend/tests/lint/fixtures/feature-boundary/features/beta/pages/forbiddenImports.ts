// Deliberate violations: another feature's internals and the app layer.
import { shell } from '../../../app/shell';
import { alphaPanel } from '../../alpha/components/alphaPanel';

export const forbidden = [shell, alphaPanel];
