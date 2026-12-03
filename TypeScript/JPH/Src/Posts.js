"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Post = void 0;
const Collection_js_1 = require("./Collection.js");
const Comments_js_1 = require("./Comments.js");
class Post {
    userId;
    id;
    title;
    body;
    author;
    comments = new Collection_js_1.Collection();
    constructor(data) {
        this.userId = data.userId;
        this.id = data.id;
        this.title = data.title;
        this.body = data.body;
        this.author = data.author;
    }
    createComment(data) {
        const comment = new Comments_js_1.Comment({
            ...data,
            postId: this.id,
            post: this,
        });
        this.addComment(comment);
        return comment;
    }
    addComment(comment) {
        comment.postId = this.id;
        comment.post = this;
        this.comments.add(comment);
    }
    showDetails() {
        const authorName = this.author ? this.author.name : `User #${this.userId}`;
        return `Post ${this.id} by ${authorName} | "${this.title}" (${this.comments.count} comment(s))`;
    }
}
exports.Post = Post;
//# sourceMappingURL=Posts.js.map