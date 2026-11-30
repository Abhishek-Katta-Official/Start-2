import { countRequests } from './atlassianClient.mjs';
import { announceMode, isApplyMode, projectKey, recordUpdate, searchIssues, transitionIssue } from './jiraOperations.mjs';

const readArgument = (name) => process.argv.find((argument) => argument.startsWith(`--${name}=`))?.split('=')[1];

const epicKey = readArgument('epic');
const fromStatus = readArgument('from') ?? 'Idea';
const toStatus = readArgument('to') ?? 'To Do';

if (!epicKey) {
  throw new Error('Usage: moveEpicStories.mjs --epic=SCRUM-9 [--from=Idea] [--to="To Do"] [--apply]');
}

announceMode();

const stories = await searchIssues(`project = ${projectKey} AND parent = ${epicKey} AND status = "${fromStatus}" ORDER BY key ASC`);
console.log(`${stories.length} issues under ${epicKey} are in "${fromStatus}".`);

const moved = [];

for (const story of stories) {
  if (!isApplyMode) {
    console.log(`would move ${story.key} ${story.fields.summary} -> ${toStatus}`);
    continue;
  }

  await transitionIssue(story.key, story.fields.issuetype.name, toStatus);
  moved.push(story.key);
}

if (moved.length > 0) {
  recordUpdate(`Move ${epicKey} stories from ${fromStatus} to ${toStatus}`, [`Moved ${moved.length} issues: ${moved[0]} to ${moved.at(-1)}`]);
}

console.log(`${isApplyMode ? 'Moved' : 'Would move'} ${isApplyMode ? moved.length : stories.length} issues with ${countRequests()} requests.`);
