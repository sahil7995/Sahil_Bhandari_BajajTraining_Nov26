"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
class User {
    id;
    name;
    email;
    constructor(id, name, email = "") {
        this.id = id;
        this.name = name;
        this.email = email;
    }
    updateProfile(name, email) {
        this.name = name;
        this.email = email;
    }
    showDetails() {
        return `User ${this.id} | Name: ${this.name} | Email: ${this.email}`;
    }
}
class Post {
    userId;
    id;
    title;
    body;
    constructor(userId, id, title, body = "") {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.body = body;
    }
    updateContent(title, body) {
        this.title = title;
        this.body = body;
    }
    showDetails() {
        return `Post ${this.id} (by User ${this.userId}) | Title: ${this.title} | Body: ${this.body}`;
    }
}
class UserComment {
    postId;
    userId;
    id;
    name;
    body;
    constructor(postId, userId, id, name, body = "") {
        this.postId = postId;
        this.userId = userId;
        this.id = id;
        this.name = name;
        this.body = body;
    }
    edit(name, body) {
        this.name = name;
        this.body = body;
    }
    showDetails() {
        return `Comment ${this.id} on Post ${this.postId} (by User ${this.userId}) | Name: ${this.name} | Body: ${this.body}`;
    }
}
class Todo {
    userId;
    id;
    title;
    completed;
    constructor(userId, id, title, completed = false) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.completed = completed;
    }
    markComplete() {
        this.completed = true;
    }
    rename(newTitle) {
        this.title = newTitle;
    }
    showDetails() {
        return `Todo ${this.id} (User ${this.userId}) | Title: ${this.title} | Completed: ${this.completed}`;
    }
}
const user = new User(1, "Aarav", "aarav@example.com");
user.updateProfile("Aarav Sharma", "aarav.sharma@example.com");
console.log(user.showDetails());
const post1 = new Post(user.id, 101, "First Post", "Hello");
console.log(post1.showDetails());
const post2 = new Post(user.id, 102, "Second Post");
post2.updateContent("Second Post Updated", "Adding body");
console.log(post2.showDetails());
const comment1 = new UserComment(post1.id, user.id, 1, "Great", "Excited");
comment1.edit("Great start!", "Updated comment body.");
console.log(comment1.showDetails());
const todo1 = new Todo(user.id, 201, "Finish ");
todo1.rename("Finish");
todo1.markComplete();
console.log(todo1.showDetails());
//# sourceMappingURL=Classes.js.map