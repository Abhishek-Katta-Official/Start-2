export const toggleSelection = (selected: readonly string[], option: string) =>
  selected.includes(option) ? selected.filter((value) => value !== option) : [...selected, option];
