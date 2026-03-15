import { useState } from "react";

const shareTypes = [
  { icon: "📝", label: "Status" },
  { icon: "📷", label: "Photo" },
  { icon: "🔗", label: "Link" },
  { icon: "🎥", label: "Video" },
  { icon: "❓", label: "Question" },
];

export default function ShareBox() {
  const [activeType, setActiveType] = useState("Status");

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
        <input type="text" placeholder="What's on your mind?" />
      </div>
    </div>
  );
}
