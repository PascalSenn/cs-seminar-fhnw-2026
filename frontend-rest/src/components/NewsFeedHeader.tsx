import { useState } from "react";

export default function NewsFeedHeader() {
  const [activeTab, setActiveTab] = useState<"top" | "recent">("recent");

  return (
    <div className="feed-header">
      <h2>News Feed</h2>
      <div className="feed-tabs">
        <button
          className={`tab ${activeTab === "top" ? "active" : ""}`}
          onClick={() => setActiveTab("top")}
        >
          Top News
        </button>
        <button
          className={`tab ${activeTab === "recent" ? "active" : ""}`}
          onClick={() => setActiveTab("recent")}
        >
          Most Recent
          <span className="badge">300+</span>
        </button>
      </div>
    </div>
  );
}
