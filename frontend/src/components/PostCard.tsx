import { useState } from "react";
import type { Post } from "../types";

interface PostCardProps {
  post: Post;
}

export default function PostCard({ post }: PostCardProps) {
  const [liked, setLiked] = useState(false);
  const [commentText, setCommentText] = useState("");

  const othersCount = post.likes.length > 3 ? post.likes.length - 3 : 0;
  const displayedLikers = post.likes.slice(0, 3);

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

      {post.likes.length > 0 && (
        <div className="post-likes">
          <span className="like-icon">👍</span>
          {displayedLikers.map((user, i) => (
            <span key={user.id}>
              <a href="#" className="liker-name">
                {user.name}
              </a>
              {i < displayedLikers.length - 1 && ", "}
            </span>
          ))}
          {othersCount > 0 && (
            <span>
              {" "}
              and <a href="#">{othersCount} others</a>
            </span>
          )}{" "}
          like this.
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
                      👍 {comment.likes} {comment.likes === 1 ? "person" : "people"}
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
        />
      </div>
    </div>
  );
}
