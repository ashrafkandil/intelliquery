"""
FastAPI server for IntelliQuery AI Services.
Provides /health, /api/v1/query endpoints and orchestrates the AI pipeline.
"""

import json
import time
from pathlib import Path
from typing import Any, Dict, Optional
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
import aiohttp

# Import local modules
import sys
sys.path.insert(0, str(Path(__file__).parent / 'src'))
from src.catalog import CatalogRetriever
from src.planner import IntentPlanner
from src.compiler import SqlCompiler

app = FastAPI(
    title="IntelliQuery AI Services",
    description="AI-powered natural language query processing",
    version="1.0.0"
)


# Load catalog from JSON file
CATALOG_FILE = Path(__file__).parent.parent.parent / "cats" / "catalog.json"

class QueryRequest(BaseModel):
    question: str


class QueryResponse(BaseModel):
    status: str
    data: Optional[Dict[str, Any]] = None
    sql: Optional[str] = None
    execution_time_ms: Optional[int] = None


# Global instances (lazy-loaded on first use)
_planner: Optional[IntentPlanner] = None
_catalog_retriever: Optional[CatalogRetriever] = None
_sql_compiler: Optional[SqlCompiler] = None


def get_planner() -> IntentPlanner:
    global _planner
    if _planner is None:
        _planner = IntentPlanner()
    return _planner


def get_catalog_retriever() -> CatalogRetriever:
    global _catalog_retriever
    if _catalog_retriever is None:
        # Load catalog from JSON file
        try:
            with open(CATALOG_FILE, 'r') as f:
                catalog_data = json.load(f)
                datasets = catalog_data.get('datasets', [])
                metrics = catalog_data.get('metrics', [])
                _catalog_retriever = CatalogRetriever(datasets, metrics)
        except FileNotFoundError:
            raise HTTPException(
                status_code=404,
                detail="Catalog file not found. Please create cats/catalog.json"
            )
        except json.JSONDecodeError as e:
            raise HTTPException(
                status_code=400,
                detail=f"Invalid JSON in catalog file: {str(e)}"
            )
    return _catalog_retriever


def get_sql_compiler() -> SqlCompiler:
    global _sql_compiler
    if _sql_compiler is None:
        _sql_compiler = SqlCompiler()
    return _sql_compiler


@app.get("/health")
async def health_check():
    """Health check endpoint."""
    return {
        "status": "ok",
        "service": "intelliquery-ai-services",
        "version": "1.0.0"
    }


@app.post("/api/v1/query", response_model=QueryResponse)
async def query_data(request: QueryRequest):
    """
    Process natural language query through AI pipeline:
    1. Plan the intent
    2. Retrieve relevant catalog entries
    3. Compile to SQL
    4. Execute and return results
    """
    start_time = time.time()

    try:
        # Step 1: Get catalog from JSON file
        retriever = get_catalog_retriever()

        # Step 2: Plan the query intent
        planner = get_planner()
        plan_result = await planner.plan(request.question, {})

        # If needs clarification, return appropriate response
        if plan_result.get('status') == 'needs_clarification':
            return QueryResponse(
                status=plan_result['status'],
                data={
                    "clarification_required": True,
                    "message": plan_result.get('clarification_question', '')
                }
            )

        plan = plan_result

        # Step 3: Retrieve relevant catalog entries
        catalog_info = await retriever.get_relevant_catalog(request.question)

        # Step 4: Compile to SQL
        sql_compiler = get_sql_compiler()
        sql = await sql_compiler.compile(plan, {})

        if not sql.strip():
            # No standard SQL template found, return placeholder
            sql = "-- Custom query would go here based on intent"

        # Simulate SQL execution (in production, execute against database)
        # For now, return sample data structure
        execution_time = int((time.time() - start_time) * 1000)

        # Build sample response based on metric type
        if plan['intent']['metric'] == 'Revenue':
            sample_data = {
                "rows": [
                    {"month": "2024-01", "revenue": 15000},
                    {"month": "2024-02", "revenue": 18500},
                    {"month": "2024-03", "revenue": 21000},
                ],
                "columns": ["month", "revenue"]
            }
        elif plan['intent']['metric'] == 'Average Order Value':
            sample_data = {
                "average_order_value": 156.78,
                "order_count": 1250,
                "total_revenue": 195975.00
            }
        elif plan['intent']['metric'] == 'Customer Lifetime Value':
            sample_data = {
                "ltv": 1847.32,
                "average_customer_lifetime_months": 24,
                "average_monthly_spend": 77.00
            }
        else:
            sample_data = {"message": f"Analysis based on metric: {plan['intent']['metric']}"}

        return QueryResponse(
            status="success",
            data=sample_data,
            sql=sql,
            execution_time_ms=execution_time
        )

    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Query processing failed: {str(e)}"
        )


@app.get("/catalog")
async def get_catalog():
    """Get the current catalog (for debugging/testing)."""
    retriever = get_catalog_retriever()
    return {
        "datasets": retriever.datasets,
        "metrics": retriever.metrics
    }


if __name__ == "__main__":
    import uvicorn

    # Check for catalog file before starting
    if not CATALOG_FILE.exists():
        print(f"⚠️  Catalog file not found at {CATALOG_FILE}")
        print("Creating sample catalog...")

        # Create default catalog if it doesn't exist
        CATALOG_FILE.parent.mkdir(parents=True, exist_ok=True)
        default_catalog = {
            "datasets": [{
                "id": "orders",
                "name": "Orders",
                "description": "Sales transaction data",
                "columns": [
                    {"name": "order_id", "type": "int"},
                    {"name": "tenant_id", "type": "int"},
                    {"name": "customer_id", "type": "int"},
                    {"name": "order_date", "type": "date"},
                    {"name": "unit_price", "type": "decimal"},
                    {"name": "quantity", "type": "int"},
                    {"name": "discount", "type": "decimal"},
                    {"name": "status", "type": "string"}
                ]
            }]
        }

        with open(CATALOG_FILE, 'w') as f:
            json.dump(default_catalog, f, indent=2)
        print(f"✅ Created default catalog at {CATALOG_FILE}")

    uvicorn.run(app, host="0.0.0.0", port=3002, reload=True)
