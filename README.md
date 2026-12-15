# IntelliQuery

**Secure natural-language database analytics with governed AI-assisted SQL.**

IntelliQuery is an AI engineering portfolio project designed to let business users ask questions about approved datasets in everyday language. It will translate questions into structured analytical intent, generate and validate a query plan, and execute authorized read-only queries through a controlled application gateway.

> **Status:** Architecture designed; implementation planned. This repository currently contains the project overview only.

## Planned capabilities

- Define approved datasets, fields, joins, metric definitions and access policies in a semantic catalog.
- Translate natural-language questions into structured intent and dialect-aware SQL, asking for clarification when needed.
- Preview query plans, validate allowed SQL operations and bind typed parameters.
- Execute only authorized, bounded, read-only queries through least-privilege database connections.
- Present typed result tables, charts, provenance and query history.

## Proposed architecture

```mermaid
flowchart TD
    UI["React + TypeScript"] --> API["ASP.NET Core — identity, catalog, plans"]
    API --> AI["Python / FastAPI — intent and SQL generation"]
    AI --> MODEL["LLM provider"]
    API --> META["Internal persistence adapter"]
    META --> DB["PostgreSQL — catalog, plans, audit"]
    API --> GW[".NET policy and execution gateway"]
    GW --> CONN["Read-only database connector"]
    CONN --> EXT["Approved analytics database"]
```

Python receives only approved schema information and produces a candidate plan; it never holds database credentials or executes SQL. C# reauthorizes the plan, enforces policy, binds parameters and runs the approved query. Internal application storage and external analytics connections are independent provider families.

## Planned technology stack

| Layer | Technologies |
| --- | --- |
| Frontend | React, TypeScript, Vite, Monaco Editor, TanStack Table/Query, Plotly.js, Zod |
| Application API | C#, ASP.NET Core, EF Core, Npgsql, authorization policies |
| AI and query planning | Python, FastAPI, Pydantic, SQLGlot, LLM provider SDK; optional catalog embeddings |
| Databases | Separate PostgreSQL metadata and analytics databases, approved views, read-only roles, row-level security; SQL Server adapter planned next |
| Engineering and testing | Docker Compose, pytest, xUnit, Testcontainers, Playwright |

## Engineering approach

- Provider-independent metadata persistence and analytics connector interfaces; SQL Server is the next planned connector, with MySQL/MariaDB and Oracle considered later.
- Treat generated SQL as untrusted: validate the selected dialect, enforce database-level permissions, reject unsupported operations, and cap execution time and results.
- Bind query plans to user, tenant, connection, catalog and policy version; revalidate before execution.
- Evaluate correctness against reference queries and test unsafe SQL, cross-tenant access, ambiguous requests and plan replay. SQL parsing is defense in depth, not a security sandbox.

## Initial milestone

Seed synthetic orders and products for two tenants, compile an approved monthly revenue intent into parameterized PostgreSQL SQL, verify tenant isolation, and display the results in React.

Source code and implementation documentation will be added incrementally.
