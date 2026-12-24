import { hideQaMembers } from '../data/qa/hideQaMembers';

export default async function qaTeardown() {
  if (process.env.QA_KEEP_MEMBERS === '1') return;
  console.log(`QA teardown: hid ${await hideQaMembers()} QA members from search and matches.`);
}
