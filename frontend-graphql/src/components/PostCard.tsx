import { useState } from "react";
import { graphql, useFragment } from "react-relay";
import type { PostCard_post$key } from "./__generated__/PostCard_post.graphql";
import PostAuthor from "./PostAuthor";
import PostLikes from "./PostLikes";
import CommentsList from "./CommentsList";
import CommentComposer from "./CommentComposer";

export default function PostCard({ $ref }: { $ref: PostCard_post$key }) {
  const data = useFragment(graphql`
    fragment PostCard_post on Post {
      id
      imageUrl
      imageCaption
      createdAt
      ...PostAuthor_post
      ...PostLikes_post
      ...CommentsList_post
    }
  `, $ref);

  const [liked, setLiked] = useState(false);

  return (
    <div className="post-card card">
      <PostAuthor $ref={data} />

      {data.imageUrl && (
        <div className="post-image">
          <img src={data.imageUrl} alt={data.imageCaption || "Post image"} />
          {data.imageCaption && (
            <span className="image-caption">{data.imageCaption}</span>
          )}
        </div>
      )}

      <div className="post-actions-bar">
        <span className="post-timestamp">{data.createdAt}</span>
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

      <PostLikes $ref={data} />
      <CommentsList $ref={data} />
      <CommentComposer postId={data.id} />
    </div>
  );
}
