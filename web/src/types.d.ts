import { Intent, Plan } from '@src/ai/planner';

export interface CatalogTable {
  id: string;
  name: string;
  columns: string[];
}

export interface Catalog {
  tables: CatalogTable[];
  relationships: any[];
}

interface Request {
  json(): Promise<any>;
}

interface Response {
  json(data: any): void;
}
