export function diffSelection(previous: readonly string[], next: readonly string[]) {
  return {
    added: next.filter((value) => !previous.includes(value)),
    removed: previous.filter((value) => !next.includes(value)),
  };
}
