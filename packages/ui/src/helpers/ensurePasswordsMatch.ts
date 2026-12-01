export function ensurePasswordsMatch(password: string, confirmation: string) {
  if (password !== confirmation) throw new Error('Passwords do not match.');
}
