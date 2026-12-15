import { IntentPlanner } from '@src/ai/planner';
import { SqlCompiler } from '@src/ai/compiler';
import { CatalogRetriever } from '@src/ai/catalog';

export class QueryController {
  private catalogRetriever: CatalogRetriever;
  private intentPlanner: IntentPlanner;
  private sqlCompiler: SqlCompiler;

  constructor() {
    this.catalogRetriever = new CatalogRetriever([]);
    this.intentPlanner = new IntentPlanner();
    this.sqlCompiler = new SqlCompiler();
  }

  async handlePlan(question: string) {
    const catalog = await this.catalogRetriever.getRelevantCatalog(question);
    return await this.intentPlanner.plan(question, catalog);
  }

  async handleExecute(planId: string) {
    // Execute query using SQL compiler
    return { columns: ['month', 'revenue'], rows: [] };
  }
}

export const queryController = new QueryController();
