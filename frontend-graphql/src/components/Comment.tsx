import { graphql, useFragment } from "react-relay";
import type { Comment_comment$key } from "./__generated__/Comment_comment.graphql";

export default function Comment({ $ref }: { $ref: Comment_comment$key }) {
  const comment = useFragment(graphql`
    fragment Comment_comment on Comment {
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
  `, $ref);

  return (
    <div className="comment">
      <img
        src={comment.author.avatar}
        alt={comment.author.name}
        className="comment-avatar"
      />
      <div className="comment-body">
        <div className="comment-content">
          <a href="#" className="user-name">
            {comment.author.name}
          </a>{" "}
          {comment.text}
        </div>
        <div className="comment-meta">
          <span className="comment-timestamp">{comment.createdAt}</span>
          <span className="action-separator">·</span>
          <button className="action-btn small">Like</button>
          {comment.likeCount > 0 && (
            <span className="comment-likes">
              👍 {comment.likeCount}{" "}
              {comment.likeCount === 1 ? "person" : "people"}
            </span>
          )}
        </div>
      </div>
    </div>
  );
}
