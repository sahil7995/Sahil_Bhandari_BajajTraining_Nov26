"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Collection = void 0;
class Collection {
    items = [];
    add(item) {
        if (!this.items.includes(item)) {
            this.items.push(item);
        }
    }
    getAll() {
        return this.items;
    }
    getById(id) {
        return this.items.find((item) => item.id === id);
    }
    get count() {
        return this.items.length;
    }
    display(label) {
        console.log(`\n--- ${label} (${this.items.length}) ---`);
        for (const item of this.items) {
            console.log(item.showDetails());
        }
    }
}
exports.Collection = Collection;
//# sourceMappingURL=Collection.js.map