export async function readJsonBody<TResponse>(response: Response): Promise<TResponse> {
  const text = await response.text();
  return (text ? JSON.parse(text) : null) as TResponse;
}
