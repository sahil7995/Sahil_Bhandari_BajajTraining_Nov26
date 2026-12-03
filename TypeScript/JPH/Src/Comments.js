"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Comment = void 0;
class Comment {
    postId;
    id;
    name;
    email;
    body;
    post;
    constructor(data) {
        this.postId = data.postId;
        this.id = data.id;
        this.name = data.name;
        this.email = data.email;
        this.body = data.body;
        this.post = data.post;
    }
    showDetails() {
        return `Comment ${this.id} on Post ${this.postId} | ${this.name} (${this.email}): ${this.body}`;
    }
}
exports.Comment = Comment;
//# sourceMappingURL=Comments.js.map