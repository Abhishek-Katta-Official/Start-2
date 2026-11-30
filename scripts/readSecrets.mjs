import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

const secretsPath = join(import.meta.dirname, '..', 'appsettings.Secrets.json');

export function readSecrets() {
  if (!existsSync(secretsPath)) {
    throw new Error('Missing appsettings.Secrets.json at the repo root. Copy appsettings.Secrets.example.json and fill it in.');
  }

  return JSON.parse(readFileSync(secretsPath, 'utf8'));
}

export function applySecretsToEnvironment() {
  if (!existsSync(secretsPath)) {
    return;
  }

  const { Atlassian: atlassian = {}, Figma: figma = {} } = readSecrets();
  const values = {
    ATLASSIAN_BASE_URL: atlassian.BaseUrl,
    ATLASSIAN_EMAIL: atlassian.Email,
    ATLASSIAN_API_TOKEN: atlassian.ApiToken,
    JIRA_PROJECT_KEY: atlassian.JiraProjectKey,
    CONFLUENCE_SPACE_IDS: atlassian.ConfluenceSpaceIds,
    FIGMA_ACCESS_TOKEN: figma.AccessToken,
    FIGMA_FILE_KEY: figma.FileKey,
  };

  for (const [name, value] of Object.entries(values)) {
    if (value && !process.env[name]) {
      process.env[name] = value;
    }
  }
}

applySecretsToEnvironment();
