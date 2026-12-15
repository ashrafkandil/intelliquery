export default function LoadingIndicator() {
  return (
    <div className="loading-spinner">
      <svg className="spinner" viewBox="0 0 50 50">
        <circle cx="25" cy="25" r="20" fill="none" stroke="#eee"/>
        <circle cx="25" cy="25" r="20" fill="none" stroke="#007bff" strokeDasharray="8 16">
          <animateTransform attributeName="transform" type="rotate" from="0 25 25" to="360 25 25" dur="1s"/>
        </circle>
      </svg>
      <p>Analyzing your question...</p>
    </div>
  );
}
