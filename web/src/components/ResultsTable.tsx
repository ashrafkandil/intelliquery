import * as Plot from '@plotly/plotly.js';

export interface ResultsTableProps {
  columns: string[];
  rows: any[][];
  chartHint?: string | null;
}

export default function ResultsTable({ columns, rows, chartHint }: ResultsTableProps) {
  const generateChartData = () => {
    if (!chartHint || rows.length === 0) return null;
    const data = [{ x: rows.map((r, i) => r[0] ?? `Month ${i + 1}`), y: rows.map(r => Number(r[1] || 0)) }];
    return { data: [data], layout: { title: chartHint } };
  };

  return (
    <div className="results-table">
      <table>
        <thead><tr>{columns.map((col, i) => <th key={i}>{col}</th>)}</tr></thead>
        <tbody>
          {rows.slice(0, 100).map((row, i) => (
            <tr key={i}><td>{row[0] ?? ''}</td><td>{row[1] ?? ''}</td></tr>
          ))}
        </tbody>
      </table>
      {chartHint && rows.length > 0 && <Plot.Plot data=generateChartData() />}
    </div>
  );
}
