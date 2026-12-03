import type { User } from "./Users.js";

export class Todo {
  userId: number;
  id: number;
  title: string;
  completed: boolean;

  user?: User;

  constructor(data: {
    userId: number;
    id: number;
    title: string;
    completed: boolean;
    user?: User;
  }) {
    this.userId = data.userId;
    this.id = data.id;
    this.title = data.title;
    this.completed = data.completed;
    this.user = data.user;
  }

  toggle(): void {
    this.completed = !this.completed;
  }

  showDetails(): string {
    const status = this.completed ? "Completed" : "Pending";
    return `Todo ${this.id} ${this.userId} | ${this.title} [${status}]`;
  }
}