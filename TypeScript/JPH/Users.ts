import { Collection } from "./Collection.js";
import { Post } from "./Posts.js";
import { Todo } from "./ToDo.js";

export interface Geo {
  lat: string;
  lng: string;
}

export interface Address {
  street: string;
  suite: string;
  city: string;
  zipcode: string;
  geo: Geo;
}

export interface Company {
  name: string;
  catchPhrase: string;
  bs: string;
}

export class User {
  id: number;
  name: string;
  username: string;
  email: string;
  address?: Address;
  phone?: string;
  website?: string;
  company?: Company;

  readonly posts = new Collection<Post>();
  readonly todos = new Collection<Todo>();

  constructor(data: {
    id: number;
    name: string;
    username: string;
    email: string;
    address?: Address;
    phone?: string;
    website?: string;
    company?: Company;
  }) {
    this.id = data.id;
    this.name = data.name;
    this.username = data.username;
    this.email = data.email;
    this.address = data.address;
    this.phone = data.phone;
    this.website = data.website;
    this.company = data.company;
  }

  createPost(data: { id: number; title: string; body: string }): Post {
    const post = new Post({
      ...data,
      userId: this.id,
      author: this,
    });
    this.addPost(post);
    return post;
  }

  addPost(post: Post): void {
    post.userId = this.id;
    post.author = this;
    this.posts.add(post);
  }

  createTodo(data: { id: number; title: string; completed?: boolean }): Todo {
    const todo = new Todo({
      userId: this.id,
      id: data.id,
      title: data.title,
      completed: data.completed ?? false,
      user: this,
    });
    this.addTodo(todo);
    return todo;
  }

  addTodo(todo: Todo): void {
    todo.userId = this.id;
    todo.user = this;
    this.todos.add(todo);
  }

  showDetails(): string {
    return `User ${this.id} | ${this.name} ${this.username} | ${this.email} | Posts: ${this.posts.count}, Todos: ${this.todos.count}`;
  }
}