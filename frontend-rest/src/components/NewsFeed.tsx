import { useState, useEffect, useCallback } from "react";
import NewsFeedHeader from "./NewsFeedHeader";
import ShareBox from "./ShareBox";
import PostCard from "./PostCard";
import LoadingTimer from "./LoadingTimer";
import {
  fetchPosts,
  fetchUser,
  fetchPostComments,
  createPost,
} from "../api";
import type { Post, User, Comment } from "../types";

export default function NewsFeed() {
  const [posts, setPosts] = useState<Post[]>([]);
  const [loading, setLoading] = useState(true);
  const [startTime, setStartTime] = useState<number | null>(null);
  const [endTime, setEndTime] = useState<number | null>(null);
  const [requestCount, setRequestCount] = useState(0);

  // Cache users to avoid duplicate fetches within a load cycle
  const userCacheRef = { current: new Map<number, User>() };

  const fetchUserCached = useCallback(
    async (userId: number): Promise<User> => {
      if (userCacheRef.current.has(userId)) {
        return userCacheRef.current.get(userId)!;
      }
      const apiUser = await fetchUser(userId);
      setRequestCount((c) => c + 1);
      const user: User = {
        id: apiUser.id,
        name: apiUser.name,
        avatar: apiUser.avatar,
      };
      userCacheRef.current.set(userId, user);
      return user;
    },
    []
  );

  const loadFeed = useCallback(async () => {
    const start = performance.now();
    setStartTime(start);
    setEndTime(null);
    setLoading(true);
    setRequestCount(0);
    userCacheRef.current.clear();

    console.group(
      "%c[REST Cascade] Starting newsfeed load...",
      "color: #e74c3c; font-weight: bold; font-size: 14px"
    );

    try {
      // ── Step 1: Fetch posts (flat array) ──
      console.log(
        "%c── Step 1: Fetch post list ──",
        "color: #e67e22; font-weight: bold"
      );
      const apiPosts = await fetchPosts();
      setRequestCount((c) => c + 1);

      // ── Step 2: For each post, fetch author (N+1 pattern) ──
      console.log(
        "%c── Step 2: Fetch author for each post (N requests) ──",
        "color: #e67e22; font-weight: bold"
      );
      const postAuthors = await Promise.all(
        apiPosts.map((p) => fetchUserCached(p.authorId))
      );

      // ── Step 3: For each post, fetch comments (N more requests) ──
      console.log(
        "%c── Step 3: Fetch comments for each post (N requests) ──",
        "color: #e67e22; font-weight: bold"
      );
      const postComments = await Promise.all(
        apiPosts.map((p) => {
          setRequestCount((c) => c + 1);
          return fetchPostComments(p.id);
        })
      );

      // ── Step 4: For each comment, fetch commenter details (M requests) ──
      console.log(
        "%c── Step 4: Fetch author for each comment (M requests) ──",
        "color: #e67e22; font-weight: bold"
      );
      const resolvedComments: Comment[][] = await Promise.all(
        postComments.map(async (comments) => {
          return Promise.all(
            comments.map(async (c) => {
              const user = await fetchUserCached(c.authorId);
              return {
                id: c.id,
                user,
                text: c.text,
                timestamp: c.createdAt,
                likes: c.likeCount,
              };
            })
          );
        })
      );

      // ── Assemble full Post objects ──
      const assembledPosts: Post[] = apiPosts.map((p, i) => ({
        id: p.id,
        user: postAuthors[i],
        text: p.text,
        image: p.imageUrl,
        imageCaption: p.imageCaption,
        timestamp: p.createdAt,
        likeCount: p.likeCount,
        comments: resolvedComments[i],
      }));

      setPosts(assembledPosts);
    } catch (err) {
      console.error("[REST Cascade] Error loading feed:", err);
    } finally {
      const end = performance.now();
      setEndTime(end);
      setLoading(false);
      console.groupEnd();
      console.log(
        `%c[REST Cascade] Total load time: ${(end - start).toFixed(0)}ms`,
        "color: #e74c3c; font-weight: bold; font-size: 14px"
      );
    }
  }, [fetchUserCached]);

  useEffect(() => {
    loadFeed();
  }, [loadFeed]);

  const handleCreatePost = useCallback(
    async (text: string) => {
      await createPost(text);
      // Reload entire feed to show the new post (more cascading!)
      await loadFeed();
    },
    [loadFeed]
  );

  return (
    <div className="newsfeed">
      <NewsFeedHeader />
      <LoadingTimer
        loading={loading}
        startTime={startTime}
        endTime={endTime}
        requestCount={requestCount}
      />
      <ShareBox onSubmit={handleCreatePost} />
      {loading && posts.length === 0 ? (
        <div className="feed-loading">
          <div className="loading-spinner" />
          <p>Fetching posts, users, comments...</p>
          <p className="loading-detail">
            Watch the console and network tab for the cascade!
          </p>
        </div>
      ) : (
        posts.map((post) => (
          <PostCard key={post.id} post={post} onRefresh={loadFeed} />
        ))
      )}
    </div>
  );
}
