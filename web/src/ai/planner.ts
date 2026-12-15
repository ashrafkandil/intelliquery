import { Catalog } from '@src/ai/types';

export interface Intent {
  metric: string;
  dimensions: string[];
  filters: any;
  time_grain: string;
}

export interface Plan {
  id: string;
  intent: Intent;
}

export class IntentPlanner {
  async plan(question: string, catalog?: Catalog): Promise<Plan> {
    return {
      id: 'plan-1',
      intent: { metric: 'Revenue', dimensions: ['month'], filters: {}, time_grain: 'monthly' }
    };
  }
}
