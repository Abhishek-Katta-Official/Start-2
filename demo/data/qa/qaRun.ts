import { randomInt } from 'node:crypto';

const runNumber = String(randomInt(1_000_000, 10_000_000));
const toLetters = (digits: string) => digits.replace(/\d/g, (digit) => 'abcdefghij'[Number(digit)]);
let counter = 0;

function nextPhone() {
  counter += 1;
  if (counter > 99) throw new Error('A QA run can create at most 99 people.');
  return `9${runNumber}${String(counter).padStart(2, '0')}`;
}

export const qaRun = {
  id: runNumber,
  surname: 'Qatest',
  suffix: toLetters(runNumber),
  nextPhone,
};
