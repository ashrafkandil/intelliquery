export interface Order {
  order_date: string;
  quantity: number;
  unit_price: number;
  discount: number;
}

export class Database {
  private orders: Order[] = [
    { order_date: '2024-01-01', quantity: 10, unit_price: 50, discount: 0.1 },
    { order_date: '2024-02-01', quantity: 15, unit_price: 55, discount: 0.15 }
  ];

  async execute(sql: string) {
    return { columns: ['month', 'revenue'], rows: [['2024-01', 450], ['2024-02', 637]] };
  }
}
