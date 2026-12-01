export interface AsyncAction {
  error: string | null;
  isBusy: boolean;
  run: (action: () => Promise<void>) => Promise<void>;
}
