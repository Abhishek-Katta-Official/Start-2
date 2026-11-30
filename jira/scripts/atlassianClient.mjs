import '../../scripts/readSecrets.mjs';

const minimumIntervalMilliseconds = 400;
const maximumRetries = 5;

let lastRequestTime = 0;
let requestCount = 0;

const wait = (milliseconds) => new Promise((resolve) => setTimeout(resolve, milliseconds));

function readSettings() {
  const baseUrl = process.env.ATLASSIAN_BASE_URL;
  const email = process.env.ATLASSIAN_EMAIL;
  const apiToken = process.env.ATLASSIAN_API_TOKEN;

  if (!baseUrl || !email || !apiToken) {
    throw new Error('Fill the Atlassian section of appsettings.Secrets.json at the repo root');
  }

  return {
    baseUrl: baseUrl.replace(/\/$/, ''),
    authorization: `Basic ${Buffer.from(`${email}:${apiToken}`).toString('base64')}`,
  };
}

async function throttle() {
  const elapsed = Date.now() - lastRequestTime;
  if (elapsed < minimumIntervalMilliseconds) {
    await wait(minimumIntervalMilliseconds - elapsed);
  }
  lastRequestTime = Date.now();
}

export async function requestAtlassian(path, { method = 'GET', body } = {}) {
  const { baseUrl, authorization } = readSettings();

  for (let attempt = 0; attempt <= maximumRetries; attempt += 1) {
    await throttle();
    requestCount += 1;

    const response = await fetch(`${baseUrl}${path}`, {
      method,
      headers: {
        Authorization: authorization,
        Accept: 'application/json',
        ...(body ? { 'Content-Type': 'application/json' } : {}),
      },
      body: body ? JSON.stringify(body) : undefined,
    });

    if (response.status === 429 || response.status === 503) {
      const retryAfterSeconds = Number(response.headers.get('retry-after')) || 2 ** attempt;
      console.warn(`Rate limited on ${path}; waiting ${retryAfterSeconds}s (attempt ${attempt + 1})`);
      await wait(retryAfterSeconds * 1000);
      continue;
    }

    const text = await response.text();

    if (!response.ok) {
      throw new Error(`${method} ${path} failed with ${response.status}: ${text.slice(0, 500)}`);
    }

    return text ? JSON.parse(text) : undefined;
  }

  throw new Error(`${method} ${path} kept hitting the rate limit after ${maximumRetries} retries`);
}

export function countRequests() {
  return requestCount;
}
