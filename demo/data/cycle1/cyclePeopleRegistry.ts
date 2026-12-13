const phones = new Set<string>();

export const cyclePeopleRegistry = {
  add: (phone: string) => phones.add(phone),
  list: () => [...phones],
};
