const runSeconds = String(Math.floor(Date.now() / 1000)).slice(-6);
let counter = 0;

function nextPhone() {
  counter += 1;
  if (counter > 99) throw new Error('A cycle 1 demo run can create at most 99 people.');
  return `93${runSeconds}${String(counter).padStart(2, '0')}`;
}

export const cycle1Run = {
  id: runSeconds,
  nextPhone,
};
