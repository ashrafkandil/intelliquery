export interface CatalogTable {
  id: string;
  name: string;
  columns: string[];
}

export interface Catalog {
  tables: CatalogTable[];
  relationships: any[];
}
