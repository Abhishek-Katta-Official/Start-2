const runSeconds = String(Math.floor(Date.now() / 1000)).slice(-7);
const toLetters = (digits: string) => digits.replace(/\d/g, (digit) => 'abcdefghij'[Number(digit)]);
let counter = 0;

function nextPhone() {
  counter += 1;
  if (counter > 99) throw new Error('A QA run can create at most 99 people.');
  return `9${runSeconds}${String(counter).padStart(2, '0')}`;
}

export const qaRun = {
  id: runSeconds,
  surname: 'Qatest',
  suffix: toLetters(runSeconds),
  nextPhone,
};
