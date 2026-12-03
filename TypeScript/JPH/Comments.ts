import type { Post } from "./Posts.js";

export class Comment {
  postId: number;
  id: number;
  name: string;
  email: string;
  body: string;

  post?: Post;

  constructor(data: {
    postId: number;
    id: number;
    name: string;
    email: string;
    body: string;
    post?: Post;
  }) {
    this.postId = data.postId;
    this.id = data.id;
    this.name = data.name;
    this.email = data.email;
    this.body = data.body;
    this.post = data.post;
  }

  showDetails(): string {
    return `Comment ${this.id} on Post ${this.postId} | ${this.name} (${this.email}): ${this.body}`;
  }
}