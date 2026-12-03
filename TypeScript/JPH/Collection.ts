export interface Entity {
  id: number;
  showDetails(): string;
}

export class Collection<T extends Entity> {
  private items: T[] = [];

  add(item: T): void {
    if (!this.items.includes(item)) {
      this.items.push(item);
    }
  }

  getAll(): readonly T[] {
    return this.items;
  }

  getById(id: number): T | undefined {
    return this.items.find((item) => item.id === id);
  }

  get count(): number {
    return this.items.length;
  }

  display(label: string): void {
    console.log(`\n--- ${label} (${this.items.length}) ---`);
    for (const item of this.items) {
      console.log(item.showDetails());
    }
  }
}
