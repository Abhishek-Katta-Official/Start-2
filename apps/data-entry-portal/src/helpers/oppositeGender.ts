const opposites: Readonly<Record<string, string>> = { Female: 'Male', Male: 'Female' };

export const oppositeGender = (gender: string | null | undefined): string | undefined => opposites[gender ?? ''];
