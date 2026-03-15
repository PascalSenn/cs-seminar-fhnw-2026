export interface User {
  id: string;
  name: string;
  avatar: string;
}

export interface Comment {
  id: string;
  user: User;
  text: string;
  timestamp: string;
  likes: number;
}

export interface Post {
  id: string;
  user: User;
  text: string;
  image?: string;
  imageCaption?: string;
  timestamp: string;
  likes: User[];
  comments: Comment[];
}
