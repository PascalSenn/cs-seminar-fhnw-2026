import { useState } from "react";
import { graphql, useMutation } from "react-relay";
import type { CommentComposerMutation } from "./__generated__/CommentComposerMutation.graphql";
import { ConnectionHandler } from "relay-runtime";

interface CommentComposerProps {
  postId: string;
}

export default function CommentComposer({ postId }: CommentComposerProps) {
  const [text, setText] = useState("");
  const [commitAddComment, isInFlight] =
    useMutation<CommentComposerMutation>(graphql`
      mutation CommentComposerMutation(
        $input: AddCommentInput!
        $connections: [ID!]!
      ) {
        addComment(input: $input) {
          comment
            @appendNode(connections: $connections, edgeTypeName: "PostCommentsEdge") {
            id
            text
            createdAt
            likeCount
            author {
              id
              name
              avatar
            }
          }
        }
      }
    `);

  const handleSubmit = () => {
    if (!text.trim() || isInFlight) return;

    const connectionId = ConnectionHandler.getConnectionID(
      postId,
      "CommentsList_comments"
    );

    // Extract raw database ID from Relay's opaque ID (base64 of "Post:123")
    const rawPostId = parseInt(atob(postId).split(":")[1], 10);

    commitAddComment({
      variables: {
        input: { postId: rawPostId, authorId: 1, text: text.trim() },
        connections: [connectionId],
      },
      onCompleted: () => {
        setText("");
      },
      onError: (err) => {
        console.error("Failed to add comment:", err);
      },
    });
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Enter") {
      handleSubmit();
    }
  };

  return (
    <div className="comment-input">
      <input
        type="text"
        placeholder="Write a comment..."
        value={text}
        onChange={(e) => setText(e.target.value)}
        onKeyDown={handleKeyDown}
        disabled={isInFlight}
      />
    </div>
  );
}
