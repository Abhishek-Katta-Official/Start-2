import type { DemoStop } from './DemoStop';

export interface DemoTour {
  portal: string;
  baseUrl: string;
  stops: readonly DemoStop[];
}
