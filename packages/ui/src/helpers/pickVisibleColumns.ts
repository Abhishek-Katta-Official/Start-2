export const pickVisibleColumns = (columnCount: number, isMobile: boolean): number[] =>
  isMobile && columnCount > 2 ? [0, columnCount - 1] : Array.from({ length: columnCount }, (_, index) => index);
