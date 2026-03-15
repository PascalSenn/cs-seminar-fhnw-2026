import type { ApiUser, ApiPost, ApiComment } from "./types";

const BASE_URL = "/api";

let requestCounter = 0;

function logRequest(method: string, url: string, label: string): number {
  const id = ++requestCounter;
  console.log(
    `%c[REST #${id}] ${method} ${url} %c(${label})`,
    "color: #3b5998; font-weight: bold",
    "color: #999"
  );
  return id;
}

function logResponse(id: number, url: string, durationMs: number): void {
  console.log(
    `%c[REST #${id}] completed in ${durationMs.toFixed(0)}ms %c${url}`,
    "color: #27ae60; font-weight: bold",
    "color: #999"
  );
}

async function fetchJson<T>(url: string, label: string): Promise<T> {
  const id = logRequest("GET", url, label);
  const start = performance.now();
  const res = await fetch(url);
  if (!res.ok) throw new Error(`HTTP ${res.status}: ${url}`);
  const data = await res.json();
  logResponse(id, url, performance.now() - start);
  return data as T;
}

// ── Individual API calls ──

export async function fetchPosts(): Promise<ApiPost[]> {
  return fetchJson<ApiPost[]>(`${BASE_URL}/posts`, "fetch posts list");
}

export async function fetchUser(userId: number): Promise<ApiUser> {
  return fetchJson<ApiUser>(
    `${BASE_URL}/users/${userId}`,
    `fetch user ${userId}`
  );
}

export async function fetchPostComments(
  postId: number
): Promise<ApiComment[]> {
  return fetchJson<ApiComment[]>(
    `${BASE_URL}/posts/${postId}/comments`,
    `fetch comments for post ${postId}`
  );
}

export async function createPost(text: string): Promise<ApiPost> {
  const id = logRequest("POST", `${BASE_URL}/posts`, "create post");
  const start = performance.now();
  const res = await fetch(`${BASE_URL}/posts`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ authorId: 1, text }),
  });
  if (!res.ok) throw new Error(`HTTP ${res.status}: POST /api/posts`);
  const data = await res.json();
  logResponse(id, `${BASE_URL}/posts`, performance.now() - start);
  return data as ApiPost;
}

export async function createComment(
  postId: number,
  text: string
): Promise<ApiComment> {
  const url = `${BASE_URL}/posts/${postId}/comments`;
  const id = logRequest("POST", url, `add comment to post ${postId}`);
  const start = performance.now();
  const res = await fetch(url, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ authorId: 1, text }),
  });
  if (!res.ok) throw new Error(`HTTP ${res.status}: POST ${url}`);
  const data = await res.json();
  logResponse(id, url, performance.now() - start);
  return data as ApiComment;
}
