export const nameOf = <TItem extends { id: string }>(items: TItem[], id: string, read: (item: TItem) => string) =>
  items.filter((item) => item.id === id).map(read);

export const idOf = <TItem extends { id: string }>(items: TItem[], name: string | undefined, read: (item: TItem) => string) =>
  items.find((item) => read(item) === name)?.id ?? '';
