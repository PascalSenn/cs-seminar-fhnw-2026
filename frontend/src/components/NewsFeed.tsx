import NewsFeedHeader from "./NewsFeedHeader";
import ShareBox from "./ShareBox";
import PostCard from "./PostCard";
import { posts } from "../mockData";

export default function NewsFeed() {
  return (
    <div className="newsfeed">
      <NewsFeedHeader />
      <ShareBox />
      {posts.map((post) => (
        <PostCard key={post.id} post={post} />
      ))}
    </div>
  );
}
