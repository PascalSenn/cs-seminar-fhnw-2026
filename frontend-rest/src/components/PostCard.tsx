import { useState } from "react";
import type { Post } from "../types";
import { createComment } from "../api";

interface PostCardProps {
  post: Post;
  onRefresh: () => void;
}

export default function PostCard({ post, onRefresh }: PostCardProps) {
  const [liked, setLiked] = useState(false);
  const [commentText, setCommentText] = useState("");
  const [submittingComment, setSubmittingComment] = useState(false);

  const handleAddComment = async () => {
    if (!commentText.trim() || submittingComment) return;
    setSubmittingComment(true);
    try {
      await createComment(post.id, commentText.trim());
      setCommentText("");
      // Reload feed to show new comment (triggers more cascading fetches)
      onRefresh();
    } finally {
      setSubmittingComment(false);
    }
  };

  const handleCommentKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Enter") {
      handleAddComment();
    }
  };

  return (
    <div className="post-card card">
      <div className="post-header">
        <img
          src={post.user.avatar}
          alt={post.user.name}
          className="avatar"
        />
        <div className="post-meta">
          <a href="#" className="user-name">
            {post.user.name}
          </a>
          <div className="post-text">{post.text}</div>
        </div>
      </div>

      {post.image && (
        <div className="post-image">
          <img src={post.image} alt={post.imageCaption || "Post image"} />
          {post.imageCaption && (
            <span className="image-caption">{post.imageCaption}</span>
          )}
        </div>
      )}

      <div className="post-actions-bar">
        <span className="post-timestamp">{post.timestamp}</span>
        <span className="action-separator">·</span>
        <button
          className={`action-btn ${liked ? "liked" : ""}`}
          onClick={() => setLiked(!liked)}
        >
          Like
        </button>
        <span className="action-separator">·</span>
        <button className="action-btn">Comment</button>
        <span className="action-separator">·</span>
        <button className="action-btn">Share</button>
      </div>

      {post.likeCount > 0 && (
        <div className="post-likes">
          <span className="like-icon">👍</span>
          <span>
            {post.likeCount} {post.likeCount === 1 ? "person likes" : "people like"} this.
          </span>
        </div>
      )}

      {post.comments.length > 0 && (
        <div className="comments-section">
          {post.comments.map((comment) => (
            <div key={comment.id} className="comment">
              <img
                src={comment.user.avatar}
                alt={comment.user.name}
                className="comment-avatar"
              />
              <div className="comment-body">
                <div className="comment-content">
                  <a href="#" className="user-name">
                    {comment.user.name}
                  </a>{" "}
                  {comment.text}
                </div>
                <div className="comment-meta">
                  <span className="comment-timestamp">
                    {comment.timestamp}
                  </span>
                  <span className="action-separator">·</span>
                  <button className="action-btn small">Like</button>
                  {comment.likes > 0 && (
                    <span className="comment-likes">
                      👍 {comment.likes}{" "}
                      {comment.likes === 1 ? "person" : "people"}
                    </span>
                  )}
                </div>
              </div>
            </div>
          ))}
        </div>
      )}

      <div className="comment-input">
        <input
          type="text"
          placeholder="Write a comment..."
          value={commentText}
          onChange={(e) => setCommentText(e.target.value)}
          onKeyDown={handleCommentKeyDown}
          disabled={submittingComment}
        />
      </div>
    </div>
  );
}
