const runner = require('../../utils/runner');

const parse = (x) => x.split('\n').map(Number);

const count = (xs) => {
  const bins = {};
  for (const x of xs) {
    if (bins[x] != null) bins[x]++;
    else bins[x] = 1;
  }
  return bins;
};

const sortBins = (bins) =>
  Object.entries(bins).sort((a, b) => {
    return a[1] - b[1];
  });

const head = (xs, n) => xs.slice(0, n);
const tail = (xs, n) => xs.slice(xs.length - n, xs.length);

const multiply = (x, y) => x * y;

const run = (selector) => (x) => {
  const counted = count(x);
  const sorted = sortBins(counted);
  return selector(sorted).reduce(
    (result, [k]) => multiply(result, Number(k)),
    1
  );
};

const partOne = run((xs) => tail(xs, 3));
const partTwo = run((xs) => head(xs, 3));

runner(parse, partOne, partTwo);
