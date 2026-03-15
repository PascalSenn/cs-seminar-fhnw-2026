import { graphql, useFragment } from "react-relay";
import type { CommentsList_post$key } from "./__generated__/CommentsList_post.graphql";
import Comment from "./Comment";

export default function CommentsList({ $ref }: { $ref: CommentsList_post$key }) {
  const data = useFragment(graphql`
    fragment CommentsList_post on Post {
      comments(first: 10) @connection(key: "CommentsList_comments") {
        edges {
          node {
            id
            ...Comment_comment
          }
        }
      }
    }
  `, $ref);

  const comments = data.comments?.edges ?? [];

  if (comments.length === 0) return null;

  return (
    <div className="comments-section">
      {comments.map((edge) => (
        <Comment key={edge.node.id} $ref={edge.node} />
      ))}
    </div>
  );
}
