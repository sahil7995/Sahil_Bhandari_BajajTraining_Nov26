import { Collection, type Entity } from "./Collection.js";
import { User, type Address, type Company, type Geo } from "./Users.js";
import { JsonPlaceholderClient, type JsonPlaceholderResource } from "./JsonPlaceholderClient.js";

export {
  Collection,
  User,
  JsonPlaceholderClient,
  type Entity,
  type Address,
  type Company,
  type Geo,
  type JsonPlaceholderResource,
};

const users = new Collection<User>();

const user = new User({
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

const userClient = new JsonPlaceholderClient<User>("users");
console.log("Client initialized for resource:", userClient !== undefined);

users.display("Users");
user.posts.display("Posts");
post1.comments.display("Comments");
user.todos.display("Todos");
