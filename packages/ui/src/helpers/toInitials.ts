export const toInitials = (firstName: string | null | undefined, lastName: string | null | undefined) =>
  `${firstName?.trim()[0] ?? ''}${lastName?.trim()[0] ?? ''}`.toUpperCase() || '?';
