export interface FormState<TValues extends object> {
  values: TValues;
  bind: <TKey extends keyof TValues>(key: TKey) => (value: TValues[TKey]) => void;
}
