// Allowed: the app layer is the composition root and imports any layer.
import { alphaPanel } from '../features/alpha/components/alphaPanel';
import { betaPanel } from '../features/beta/components/betaPanel';
import { text } from '../shared/text';
import { shell } from './shell';

export const composition = [alphaPanel, betaPanel, text, shell];
