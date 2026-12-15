import { useState } from 'react';

interface QueryInputProps {
  onPlan: (question: string) => Promise<{ clarification?: string; planId?: string; sqlPreview?: string }>;
  onExecute: (planId: string) => Promise<{ columns: string[]; rows: any[][]; chartHint?: string | null }>;
}

export default function QueryInput({ onPlan, onExecute }: QueryInputProps) {
  const [question, setQuestion] = useState('');
  const [clarification, setClarification] = useState('');
  const [sqlPreview, setSqlPreview] = useState('');
  const [columns, setColumns] = useState<string[]>([]);
  const [rows, setRows] = useState<any[][]>([]);
  const [chartHint, setChartHint] = useState<string | null>(null);

  const handlePlan = async () => {
    const result = await onPlan(question);
    if (result.clarification) {
      setClarification(result.clarification);
    } else if (result.planId) {
      setSqlPreview(result.sqlPreview || '');
      await onExecute(result.planId!);
    }
  };

  const handleExecute = async (planId: string) => {
    const result = await onExecute(planId);
    setColumns(result.columns);
    setRows(result.rows);
    setChartHint(result.chartHint || null);
  };

  return (
    <div className="query-input">
      <input
        type="text"
        placeholder="Ask a question about your data..."
        value={question}
        onChange={(e) => setQuestion(e.target.value)}
      />
      <button onClick={handlePlan}>Get Results</button>

      {clarification && (
        <div className="clarification">
          <p>{clarification}</p>
        </div>
      )}

      {sqlPreview && (
        <pre className="sql-preview">{sqlPreview}</pre>
      )}

      {(columns.length > 0 || rows.length > 0) && (
        <table className="results-table">
          <thead>
            <tr>{columns.map((col, i) => <th key={i}>{col}</th>)}</tr>
          </thead>
          <tbody>
            {rows.map((row, i) => (
              <tr key={i}>
                {row.map((cell: any, j) => (
                  <td key={j}>{cell ?? ''}</td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {chartHint && (
        <div className="chart-container">
          <h3>{chartHint}</h3>
        </div>
      )}
    </div>
  );
}
