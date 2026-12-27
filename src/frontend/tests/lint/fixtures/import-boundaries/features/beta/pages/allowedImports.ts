// Allowed: shared/, another feature's api/ and the feature's own folders.
import { text } from '../../../shared/text';
import { alphaApi } from '../../alpha/api';
import { betaPanel } from '../components/betaPanel';

export const allowed = [text, alphaApi, betaPanel];
