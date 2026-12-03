"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.JsonPlaceholderClient = exports.User = exports.Collection = void 0;
const Collection_js_1 = require("./Collection.js");
Object.defineProperty(exports, "Collection", { enumerable: true, get: function () { return Collection_js_1.Collection; } });
const Users_js_1 = require("./Users.js");
Object.defineProperty(exports, "User", { enumerable: true, get: function () { return Users_js_1.User; } });
const JsonPlaceholderClient_js_1 = require("./JsonPlaceholderClient.js");
Object.defineProperty(exports, "JsonPlaceholderClient", { enumerable: true, get: function () { return JsonPlaceholderClient_js_1.JsonPlaceholderClient; } });
const users = new Collection_js_1.Collection();
const user = new Users_js_1.User({
    id: 1,
    name: "Manish",
    username: "Sharma",
    email: "manish@gmail.com",
});
users.add(user);
const post1 = user.createPost({
    id: 1,
    title: "first post",
    body: "Hello World",
});
post1.createComment({
    id: 1,
    name: "shubham",
    email: "shubh@gmail.com",
    body: "Amazing",
});
const todo1 = user.createTodo({
    id: 1,
    title: "Amazing",
    completed: false,
});
todo1.toggle();
const userClient = new JsonPlaceholderClient_js_1.JsonPlaceholderClient("users");
console.log("Client initialized for resource:", userClient !== undefined);
users.display("Users");
user.posts.display("Posts");
post1.comments.display("Comments");
user.todos.display("Todos");
//# sourceMappingURL=index.js.map