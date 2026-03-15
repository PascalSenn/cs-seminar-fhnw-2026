import { graphql, useLazyLoadQuery, usePaginationFragment } from "react-relay";
import type { NewsFeedQuery } from "./__generated__/NewsFeedQuery.graphql";
import type { NewsFeed_timeline$key } from "./__generated__/NewsFeed_timeline.graphql";
import type { NewsFeedPaginationQuery } from "./__generated__/NewsFeedPaginationQuery.graphql";
import NewsFeedHeader from "./NewsFeedHeader";
import ShareBox from "./ShareBox";
import PostCard from "./PostCard";
import { useCallback } from "react";

const NewsFeedQueryNode = graphql`
  query NewsFeedQuery($count: Int!, $cursor: String) {
    ...NewsFeed_timeline @arguments(count: $count, cursor: $cursor)
  }
`;

function NewsFeedContent({
  $ref,
}: {
  $ref: NewsFeed_timeline$key;
}) {
  const { data, loadNext, hasNext, isLoadingNext } = usePaginationFragment<
    NewsFeedPaginationQuery,
    NewsFeed_timeline$key
  >(graphql`
    fragment NewsFeed_timeline on Query
    @refetchable(queryName: "NewsFeedPaginationQuery")
    @argumentDefinitions(
      count: { type: "Int", defaultValue: 10 }
      cursor: { type: "String" }
    ) {
      timeline(first: $count, after: $cursor)
        @connection(key: "NewsFeed_timeline") {
        edges {
          node {
            id
            ...PostCard_post
          }
        }
      }
    }
  `, $ref);

  const posts = data.timeline?.edges ?? [];

  const handleLoadMore = useCallback(() => {
    loadNext(5);
  }, [loadNext]);

  return (
    <>
      {posts.map((edge) => (
        <PostCard key={edge.node.id} $ref={edge.node} />
      ))}
      {hasNext && (
        <div className="load-more">
          <button
            className="load-more-btn"
            onClick={handleLoadMore}
            disabled={isLoadingNext}
          >
            {isLoadingNext ? "Loading..." : "Load More Posts"}
          </button>
        </div>
      )}
    </>
  );
}

export default function NewsFeed() {
  const data = useLazyLoadQuery<NewsFeedQuery>(NewsFeedQueryNode, {
    count: 10,
  });

  return (
    <div className="newsfeed">
      <NewsFeedHeader />
      <div className="graphql-badge">
        Loaded with a single GraphQL query via Relay
      </div>
      <ShareBox />
      <NewsFeedContent $ref={data} />
    </div>
  );
}
