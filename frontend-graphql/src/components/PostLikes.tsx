import { graphql, useFragment } from "react-relay";
import type { PostLikes_post$key } from "./__generated__/PostLikes_post.graphql";

export default function PostLikes({ $ref }: { $ref: PostLikes_post$key }) {
  const data = useFragment(graphql`
    fragment PostLikes_post on Post {
      likes {
        id
        name
        avatar
      }
    }
  `, $ref);

  if (data.likes.length === 0) return null;

  const othersCount = data.likes.length > 3 ? data.likes.length - 3 : 0;
  const displayedLikers = data.likes.slice(0, 3);

  return (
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
  );
}
