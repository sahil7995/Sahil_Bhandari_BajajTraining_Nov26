"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.User = void 0;
const Collection_js_1 = require("./Collection.js");
const Posts_js_1 = require("./Posts.js");
const ToDo_js_1 = require("./ToDo.js");
class User {
    id;
    name;
    username;
    email;
    address;
    phone;
    website;
    company;
    posts = new Collection_js_1.Collection();
    todos = new Collection_js_1.Collection();
    constructor(data) {
        this.id = data.id;
        this.name = data.name;
        this.username = data.username;
        this.email = data.email;
        this.address = data.address;
        this.phone = data.phone;
        this.website = data.website;
        this.company = data.company;
    }
    createPost(data) {
        const post = new Posts_js_1.Post({
            ...data,
            userId: this.id,
            author: this,
        });
        this.addPost(post);
        return post;
    }
    addPost(post) {
        post.userId = this.id;
        post.author = this;
        this.posts.add(post);
    }
    createTodo(data) {
        const todo = new ToDo_js_1.Todo({
            userId: this.id,
            id: data.id,
            title: data.title,
            completed: data.completed ?? false,
            user: this,
        });
        this.addTodo(todo);
        return todo;
    }
    addTodo(todo) {
        todo.userId = this.id;
        todo.user = this;
        this.todos.add(todo);
    }
    showDetails() {
        return `User ${this.id} | ${this.name} ${this.username} | ${this.email} | Posts: ${this.posts.count}, Todos: ${this.todos.count}`;
    }
}
exports.User = User;
//# sourceMappingURL=Users.js.map