import { useState } from 'react';

interface ClarificationModalProps {
  question: string;
  clarificationQuestion: string;
  onConfirm: (answer: string) => Promise<void>;
  onCancel: () => void;
}

export default function ClarificationModal({
  question,
  clarificationQuestion,
  onConfirm,
  onCancel
}: ClarificationModalProps) {
  const [answer, setAnswer] = useState('');

  return (
    <div className="modal-overlay">
      <div className="modal-content">
        <h3>Clarification Needed</h3>
        <p><strong>Your question:</strong> {question}</p>
        <p>{clarificationQuestion}</p>
        <input
          type="text"
          placeholder="Your answer..."
          value={answer}
          onChange={(e) => setAnswer(e.target.value)}
        />
        <div className="modal-actions">
          <button onClick={() => onConfirm(answer)}>Continue</button>
          <button onClick={onCancel}>Skip</button>
        </div>
      </div>
    </div>
  );
}
