"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Todo = void 0;
class Todo {
    userId;
    id;
    title;
    completed;
    user;
    constructor(data) {
        this.userId = data.userId;
        this.id = data.id;
        this.title = data.title;
        this.completed = data.completed;
        this.user = data.user;
    }
    toggle() {
        this.completed = !this.completed;
    }
    showDetails() {
        const status = this.completed ? "Completed" : "Pending";
        return `Todo ${this.id} ${this.userId} | ${this.title} [${status}]`;
    }
}
exports.Todo = Todo;
//# sourceMappingURL=ToDo.js.map