"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.JsonPlaceholderClient = void 0;
const JSON_PLACEHOLDER_BASE_URL = "https://jsonplaceholder.typicode.com";
class JsonPlaceholderClient {
    resource;
    constructor(resource) {
        this.resource = resource;
    }
    async getAll() {
        const response = await fetch(`${JSON_PLACEHOLDER_BASE_URL}/${this.resource}`);
        if (!response.ok) {
            throw new Error(`Failed to fetch ${this.resource}: ${response.status} ${response.statusText}`);
        }
        return response.json();
    }
    async getById(id) {
        const response = await fetch(`${JSON_PLACEHOLDER_BASE_URL}/${this.resource}/${id}`);
        if (!response.ok) {
            throw new Error(`Failed to fetch ${this.resource}/${id}: ${response.status} ${response.statusText}`);
        }
        return response.json();
    }
}
exports.JsonPlaceholderClient = JsonPlaceholderClient;
//# sourceMappingURL=JsonPlaceholderClient.js.map