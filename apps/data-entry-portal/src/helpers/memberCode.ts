export const memberCode = (accountId: string, branchName: string | null) =>
  `MBR-${branchName ? branchName.slice(0, 3).toUpperCase() : 'ONL'}-${accountId.replace(/-/g, '').slice(-6).toUpperCase()}`;
