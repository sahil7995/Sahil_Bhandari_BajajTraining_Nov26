import { Collection } from "./Collection.js";
import { Comment } from "./Comments.js";
import type { User } from "./Users.js";

export class Post {
  userId: number;
  id: number;
  title: string;
  body: string;

  author?: User;
  readonly comments = new Collection<Comment>();

  constructor(data: {
    userId: number;
    id: number;
    title: string;
    body: string;
    author?: User;
  }) {
    this.userId = data.userId;
    this.id = data.id;
    this.title = data.title;
    this.body = data.body;
    this.author = data.author;
  }

  createComment(data: {
    id: number;
    name: string;
    email: string;
    body: string;
  }): Comment {
    const comment = new Comment({
      ...data,
      postId: this.id,
      post: this,
    });
    this.addComment(comment);
    return comment;
  }

  addComment(comment: Comment): void {
    comment.postId = this.id;
    comment.post = this;
    this.comments.add(comment);
  }

  showDetails(): string {
    const authorName = this.author ? this.author.name : `User #${this.userId}`;
    return `Post ${this.id} by ${authorName} | "${this.title}" (${this.comments.count} comment(s))`;
  }
}