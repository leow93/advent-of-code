const runner = require('../../utils/runner');

const parse = (x) => x.split('');

const PATTERN = ['r', 'o', 'y', 'g', 'b', 'v'];

const distanceToNext = (curr, next) => {
  if (curr === next) return PATTERN.length;

  const i = PATTERN.indexOf(curr);
  const j = PATTERN.indexOf(next);
  if (i < 0 || j < 0) throw new Error('Unknown distance');

  // simple case where we only look forwards
  if (i < j) return j - i;

  // we need to loop back around to the front of the array to get the end
  return PATTERN.length - i + j;
};

const partOne = (waypoints) => {
  let curr = 'r';
  let distance = 0;
  for (const next of waypoints) {
    const d = distanceToNext(curr, next);
    distance += d;
    curr = next;
  }
  return distance;
};

const maximalOptions = {
  r: ['r', 'v', 'b', 'g', 'y', 'o'],
  o: ['o', 'r', 'v', 'b', 'g', 'y'],
  y: ['y', 'o', 'r', 'v', 'b', 'g'],
  g: ['g', 'y', 'o', 'r', 'v', 'b'],
  b: ['b', 'g', 'y', 'o', 'r', 'v'],
  v: ['v', 'b', 'g', 'y', 'o', 'r'],
};

const getMaximalWaypoint = (curr, waypoints) => {
  if (waypoints.length === 0) return null;
  const opts = maximalOptions[curr];
  if (!opts) return null;

  for (let i = 0; i < opts.length; i++) {
    const opt = opts[i];
    const waypointIdx = waypoints.indexOf(opt);
    if (waypointIdx >= 0) {
      return {
        idx: waypointIdx,
        distance: PATTERN.length - i,
      };
    }
  }

  return null;
};

const partTwo = (waypoints) => {
  const q = waypoints.slice();
  const solution = [];
  let curr = 'r';
  let d = 0;

  while (q.length) {
    const wp = getMaximalWaypoint(curr, q);
    if (!wp) throw new Error('woopsie');
    const { idx, distance } = wp;
    d += distance;
    // this item is no longer available so remove it
    const [item] = q.splice(idx, 1);
    solution.push(item);
  }
  return partOne(solution);
};

runner(parse, partOne, partTwo);
