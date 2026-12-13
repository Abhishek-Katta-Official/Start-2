export const toMonogram = (label: string) => {
  const words = label.trim().split(/\s+/);
  return (words.length > 1 ? `${words[0][0]}${words[1][0]}` : label.slice(0, 2)).toUpperCase();
};
