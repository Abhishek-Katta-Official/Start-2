import { hideQaMembers } from '../data/qa/hideQaMembers';

export default async function qaTeardown() {
  console.log(`QA teardown: hid ${await hideQaMembers()} QA members from search and matches.`);
}
