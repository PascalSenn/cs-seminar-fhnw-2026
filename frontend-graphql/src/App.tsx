import { Suspense } from "react";
import NewsFeed from "./components/NewsFeed";
import "./App.css";

function App() {
  return (
    <div className="app">
      <Suspense
        fallback={
          <div className="newsfeed">
            <div className="feed-loading">
              <div className="loading-spinner" />
              <p>Loading feed...</p>
            </div>
          </div>
        }
      >
        <NewsFeed />
      </Suspense>
    </div>
  );
}

export default App;
