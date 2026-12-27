// Deliberate violation: shared/ reaches into a feature, even through its api/.
import { alphaApi } from '../features/alpha/api';

export const forbidden = [alphaApi];
