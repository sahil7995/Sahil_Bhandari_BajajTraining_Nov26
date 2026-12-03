export type JsonPlaceholderResource = "posts" | "comments" | "albums" | "photos" | "todos" | "users";

const JSON_PLACEHOLDER_BASE_URL = "https://jsonplaceholder.typicode.com";

export class JsonPlaceholderClient<T> {
  constructor(private readonly resource: JsonPlaceholderResource) {}

  async getAll(): Promise<T[]> {
    const response = await fetch(`${JSON_PLACEHOLDER_BASE_URL}/${this.resource}`);
    if (!response.ok) {
      throw new Error(`Failed to fetch ${this.resource}: ${response.status} ${response.statusText}`);
    }

    return response.json() as Promise<T[]>;
  }

  async getById(id: number): Promise<T> {
    const response = await fetch(`${JSON_PLACEHOLDER_BASE_URL}/${this.resource}/${id}`);
    if (!response.ok) {
      throw new Error(`Failed to fetch ${this.resource}/${id}: ${response.status} ${response.statusText}`);
    }

    return response.json() as Promise<T>;
  }
}
