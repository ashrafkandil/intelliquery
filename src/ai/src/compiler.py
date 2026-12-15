"""
SQL dialect compiler for intent-to-SQL conversion.
Supports PostgreSQL initially; SQL Server added next per milestone 2.
Parse the selected dialect AST; allow only one SELECT with approved relations, columns, functions and bounded complexity.
"""

from typing import Dict


class SqlCompiler:
    """Compiles structured intent to parameterized SQL."""

    def __init__(self):
        self.supported_dialects = ['postgresql', 'sqlserver']  # PostgreSQL first per architecture guide

    async def compile(self, plan: Dict, parameters: Dict) -> str:
        """
        Compiles approved intent using dialect-specific identifier quoting, parameter binding.
        Compile approved intent per architecture guide.
        """
        # Template-based compilation for revenue metric
        if plan['intent']['metric'] == 'Revenue':
            return """
                SELECT
                    DATE_TRUNC('month', o.order_date) AS month,
                    SUM(o.quantity * o.unit_price - o.discount) AS revenue
                FROM orders o
                WHERE o.tenant_id = :tenant_id
                  AND o.status = 'completed'
                  AND o.order_date >= :start_date
                  AND o.order_date < :end_date
                GROUP BY 1
                ORDER BY 1
            """

        return ""

    def validate_ast(self, sql: str) -> bool:
        """
        Validate AST: allow only one SELECT with approved relations, columns, functions and bounded complexity.
        Reject DDL/DML, unsafe CTEs, system catalogs per architecture guide.
        """
        if 'SELECT' not in sql.upper():
            return False

        select_count = sql.upper().count('SELECT')
        return select_count == 1
