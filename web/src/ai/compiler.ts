export class SqlCompiler {
  compile(intent: any, params: any): string {
    return `SELECT SUM(revenue) FROM orders WHERE tenant_id = ${params.tenant_id}`;
  }
}
