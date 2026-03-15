import { graphql, useFragment } from "react-relay";
import type { PostAuthor_post$key } from "./__generated__/PostAuthor_post.graphql";

export default function PostAuthor({ $ref }: { $ref: PostAuthor_post$key }) {
  const data = useFragment(graphql`
    fragment PostAuthor_post on Post {
      author {
        id
        name
        avatar
      }
      text
    }
  `, $ref);

  return (
    <div className="post-header">
      <img
        src={data.author.avatar}
        alt={data.author.name}
        className="avatar"
      />
      <div className="post-meta">
        <a href="#" className="user-name">
          {data.author.name}
        </a>
        <div className="post-text">{data.text}</div>
      </div>
    </div>
  );
}
