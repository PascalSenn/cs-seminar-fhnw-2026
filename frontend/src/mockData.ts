import type { Post, User } from "./types";

const users: Record<string, User> = {
  paul: {
    id: "1",
    name: "Paul McDonald",
    avatar: "https://i.pravatar.cc/40?img=11",
  },
  chad: {
    id: "2",
    name: "Chad Little",
    avatar: "https://i.pravatar.cc/40?img=12",
  },
  ola: {
    id: "3",
    name: "Ola Okelola",
    avatar: "https://i.pravatar.cc/40?img=33",
  },
  eric: {
    id: "4",
    name: "Eric Zamore",
    avatar: "https://i.pravatar.cc/40?img=53",
  },
  chris: {
    id: "5",
    name: "Chris Piro",
    avatar: "https://i.pravatar.cc/40?img=51",
  },
  blaise: {
    id: "6",
    name: "Blaise DiPersia",
    avatar: "https://i.pravatar.cc/40?img=14",
  },
  josh: {
    id: "7",
    name: "Josh Pyles",
    avatar: "https://i.pravatar.cc/40?img=15",
  },
  me: {
    id: "8",
    name: "You",
    avatar: "https://i.pravatar.cc/40?img=68",
  },
};

export const currentUser = users.me;

export const posts: Post[] = [
  {
    id: "1",
    user: users.paul,
    text: "Great trivia question, Hova",
    image: "https://picsum.photos/seed/wallphotos/200/150",
    imageCaption: "Wall Photos",
    timestamp: "44 minutes ago",
    likes: [users.ola, users.eric, users.chris],
    comments: [],
  },
  {
    id: "2",
    user: users.chad,
    text: "Back in my day, we had to be friends with someone to get their posts on Facebook.",
    timestamp: "about an hour ago",
    likes: [users.blaise, users.josh],
    comments: [
      {
        id: "c1",
        user: users.josh,
        text: "Talking about the crazy state where they haven't added you as a friend yet but you see them posting stuff anyway!",
        timestamp: "about an hour ago",
        likes: 0,
      },
      {
        id: "c2",
        user: users.chad,
        text: "subscribe.",
        timestamp: "about an hour ago",
        likes: 0,
      },
      {
        id: "c3",
        user: users.chad,
        text: "you mettling kids!",
        timestamp: "about an hour ago",
        likes: 1,
      },
    ],
  },
  {
    id: "3",
    user: users.eric,
    text: "Just shipped a new feature to production. Feels good when everything works on the first deploy! 🚀",
    timestamp: "2 hours ago",
    likes: [users.paul, users.chad, users.chris, users.blaise],
    comments: [
      {
        id: "c4",
        user: users.chris,
        text: "No way it worked first try 😂",
        timestamp: "about an hour ago",
        likes: 3,
      },
    ],
  },
];
