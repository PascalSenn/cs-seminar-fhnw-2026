import { useState } from "react";
import { graphql, useMutation } from "react-relay";
import type { ShareBoxMutation } from "./__generated__/ShareBoxMutation.graphql";
import { ConnectionHandler } from "relay-runtime";

const shareTypes = [
  { icon: "📝", label: "Status" },
  { icon: "📷", label: "Photo" },
  { icon: "🔗", label: "Link" },
  { icon: "🎥", label: "Video" },
  { icon: "❓", label: "Question" },
];

export default function ShareBox() {
  const [activeType, setActiveType] = useState("Status");
  const [text, setText] = useState("");
  const [commitCreatePost, isInFlight] =
    useMutation<ShareBoxMutation>(graphql`
      mutation ShareBoxMutation($input: CreatePostInput!, $connections: [ID!]!) {
        createPost(input: $input) {
          post @prependNode(connections: $connections, edgeTypeName: "PostEdge") {
            id
            text
            createdAt
            author {
              id
              name
              avatar
            }
            likes {
              id
              name
              avatar
            }
            ...PostCard_post
          }
        }
      }
    `);

  const handleSubmit = () => {
    if (!text.trim() || isInFlight) return;

    const connectionId = ConnectionHandler.getConnectionID(
      "client:root",
      "NewsFeed_timeline"
    );

    commitCreatePost({
      variables: {
        input: { authorId: 1, text: text.trim() },
        connections: [connectionId],
      },
      onCompleted: () => {
        setText("");
      },
      onError: (err) => {
        console.error("Failed to create post:", err);
      },
    });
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
          disabled={isInFlight}
        />
        {text.trim() && (
          <button
            className="share-submit"
            onClick={handleSubmit}
            disabled={isInFlight}
          >
            {isInFlight ? "Posting..." : "Post"}
          </button>
        )}
      </div>
    </div>
  );
}
