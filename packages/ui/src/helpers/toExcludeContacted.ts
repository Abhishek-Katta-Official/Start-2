export const toExcludeContacted = (choice: readonly string[]): boolean | undefined =>
  choice[0] === 'Hide' ? true : choice[0] === 'Show' ? false : undefined;
