// Deliberate violation: shared/ reaches up into the app layer.
import { shell } from '../app/shell';

export const forbidden = [shell];
