import { useState } from "react";

const shareTypes = [
  { icon: "📝", label: "Status" },
  { icon: "📷", label: "Photo" },
  { icon: "🔗", label: "Link" },
  { icon: "🎥", label: "Video" },
  { icon: "❓", label: "Question" },
];

interface ShareBoxProps {
  onSubmit: (text: string) => Promise<void>;
}

export default function ShareBox({ onSubmit }: ShareBoxProps) {
  const [activeType, setActiveType] = useState("Status");
  const [text, setText] = useState("");
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async () => {
    if (!text.trim() || submitting) return;
    setSubmitting(true);
    try {
      await onSubmit(text.trim());
      setText("");
    } finally {
      setSubmitting(false);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Enter") {
      handleSubmit();
    }
  };

  return (
    <div className="share-box card">
      <div className="share-tabs">
        <span className="share-label">Share:</span>
        {shareTypes.map((type) => (
          <button
            key={type.label}
            className={`share-type ${activeType === type.label ? "active" : ""}`}
            onClick={() => setActiveType(type.label)}
          >
            <span className="share-icon">{type.icon}</span>
            {type.label}
          </button>
        ))}
      </div>
      <div className="share-input">
        <input
          type="text"
          placeholder="What's on your mind?"
          value={text}
          onChange={(e) => setText(e.target.value)}
          onKeyDown={handleKeyDown}
          disabled={submitting}
        />
        {text.trim() && (
          <button
            className="share-submit"
            onClick={handleSubmit}
            disabled={submitting}
          >
            {submitting ? "Posting..." : "Post"}
          </button>
        )}
      </div>
    </div>
  );
}
