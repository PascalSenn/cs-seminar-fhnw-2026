// ── Display types (used by components) ──

export interface User {
  id: number;
  name: string;
  avatar: string;
}

export interface Comment {
  id: number;
  user: User;
  text: string;
  timestamp: string;
  likes: number;
}

export interface Post {
  id: number;
  user: User;
  text: string;
  image?: string;
  imageCaption?: string;
  timestamp: string;
  likeCount: number;
  comments: Comment[];
}

// ── REST API response shapes ──

export interface ApiUser {
  id: number;
  name: string;
  username: string;
  avatar: string;
  bio?: string;
  location?: string;
  createdAt: string;
}

export interface ApiPost {
  id: number;
  authorId: number;
  text: string;
  imageUrl?: string;
  imageCaption?: string;
  createdAt: string;
  likeCount: number;
  commentCount: number;
}

export interface ApiComment {
  id: number;
  authorId: number;
  text: string;
  createdAt: string;
  likeCount: number;
}
