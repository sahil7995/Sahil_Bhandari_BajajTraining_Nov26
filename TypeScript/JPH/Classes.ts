class User {
  constructor(
    public id: number,
    public name: string,
    public email: string = "",
  ) {

  }

  public updateProfile(name: string, email: string): void {
    this.name = name;
    this.email = email;
  }

  public showDetails(): string {
    return `User ${this.id} | Name: ${this.name} | Email: ${this.email}`;
  }
}

class Post {
  constructor(
    public userId: number,
    public id: number,
    public title: string,
    public body: string = ""
  ) {

  }

  public updateContent(title: string, body: string): void {
    this.title = title;
    this.body = body;
  }

  public showDetails(): string {
    return `Post ${this.id} (by User ${this.userId}) | Title: ${this.title} | Body: ${this.body}`;
  }
}

class UserComment {
  constructor(
    public postId: number,
    public userId: number,
    public id: number,
    public name: string,
    public body: string = ""
  ) {

  }

  public edit(name: string, body: string): void {
    this.name = name;
    this.body = body;
  }

  public showDetails(): string {
    return `Comment ${this.id} on Post ${this.postId} (by User ${this.userId}) | Name: ${this.name} | Body: ${this.body}`;
  }
}

class Todo {
  constructor(
    public userId: number,
    public id: number,
    public title: string,
    public completed: boolean = false
  ) {

  }

  public markComplete(): void {
    this.completed = true;
  }

  public rename(newTitle: string): void {
    this.title = newTitle;
  }

  public showDetails(): string {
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