const runner = require('../../utils/runner');
const { performance, PerformanceObserver } = require('node:perf_hooks');

const parseGrid = (grid) => grid.split('\n').map((x) => x.split(''));
const parse = (x) =>
  x.split('\n\n\n').map((y) => {
    const [room, recursive, mundane] = y.split('\n\n');
    const roomId = room[6];
    return {
      id: roomId,
      mundane: parseGrid(mundane),
      recursive: parseGrid(recursive),
    };
  });

const buildRanges = (gridSize, rangeSize, offset) => {
  const result = [];
  for (let i = 0; i <= gridSize; i++) {
    for (let j = 0; j <= gridSize; j++) {
      const loX = offset[0] + i * rangeSize;
      const hiX = offset[0] + (i + 1) * rangeSize;

      const loY = offset[1] + j * rangeSize;
      const hiY = offset[1] + (j + 1) * rangeSize;

      result.push({
        xrange: { lo: loX, hi: hiX },
        yrange: { lo: loY, hi: hiY },
      });
    }
  }
  return result;
};

const roomsMap = (data) => Object.fromEntries(data.map((x) => [x.id, x]));

const findRange = (ranges, gridSize, [x, y]) => {
  for (let i = 0; i < ranges.length; i++) {
    const r = ranges[i];

    const valid =
      r.xrange.lo <= x &&
      x < r.xrange.hi &&
      r.yrange.lo <= y &&
      y < r.yrange.hi;
    if (valid) {
      return {
        row: r,
        coords: [Math.floor(i / gridSize), i % gridSize],
      };
    }
  }

  return null;

  for (let i = 0; i < ranges.length; i++) {
    const row = ranges[i];
    for (let j = 0; j < row.length; j++) {
      const r = row[j];
      const valid =
        r.xrange.lo <= x &&
        x < r.xrange.hi &&
        r.yrange.lo <= y &&
        y < r.yrange.hi;
      if (valid) {
        return {
          row: r,
          coords: [i, j],
        };
      }
    }
  }
  return null;
};

// note: will need to memo this probably
const getCellOld = (rooms, initialRoomId, gridSize, recursiveSteps, [i, j]) => {
  const totalSize = Math.pow(gridSize, recursiveSteps + 2);

  const initialRoom = rooms[initialRoomId];
  if (!initialRoom) return null;
  let curr = {
    totalSize,
    room: initialRoom,
    ranges: buildRanges(gridSize, totalSize / gridSize, [0, 0]),
  };
  while (curr) {
    const { totalSize, room, ranges } = curr;
    const range = findRange(ranges, gridSize, [i, j]);
    if (!range) return null;
    const {
      coords: [x, y],
      row,
    } = range;

    const nextTotalSize = totalSize / gridSize;
    // reached the required resolution.
    if (totalSize === 1) {
      return room.mundane[x]?.[y];
    }
    const nextRoomId = room.recursive[x][y];
    const nextRoom = rooms[nextRoomId];
    if (!nextRoom) throw new Error('next room not found');

    const nextRanges = buildRanges(
      gridSize,
      nextTotalSize,
      // offset is the lo values
      [row.xrange.lo, row.yrange.lo]
    );
    curr = {
      totalSize: nextTotalSize,
      room: nextRoom,
      ranges: nextRanges,
    };
  }

  return null;
};

const getCell = (rooms, startId, S, R, [x, y]) => {
  let room = rooms[startId];
  let width = S ** (R + 1);

  while (width > 1) {
    const i = Math.floor(x / width);
    const j = Math.floor(y / width);
    room = rooms[room.recursive[i][j]];

    // make coords relative to that cell
    x %= width;
    y %= width;
    width /= S;
  }

  return room.mundane[x][y];
};

// always square
const gridSize = (data) => data[0].mundane.length;

const partOneTest = (data) => {
  const rooms = roomsMap(data);

  const tests = [
    [[0, 0], '#'],
    [[0, 2], '.'],
    [[2, 0], '.'],
    [[7, 0], '.'],
    [[2, 7], '#'],
    [[2, 70], '.'],
  ];

  for (const [t, expected] of tests) {
    const got = getCell(rooms, 'T', gridSize(data), 1, t);

    if (got !== expected) {
      console.log("TEST INPUT SHOULD GIVE THIS RESULT BUT DIDN'T", {
        t,
        expected,
        got,
      });
    }
  }
};

const getStartingCoords = (recursiveSteps, data) => {
  const start = performance.now();

  const rooms = roomsMap(data);
  const gs = gridSize(data);
  const totalSize = Math.pow(gs, recursiveSteps + 2);
  const startingPoints = [];
  for (let i = 0; i < totalSize; i++) {
    const coord = [i, 0];
    if (getCell(rooms, 'T', gs, recursiveSteps, coord) === '.') {
      startingPoints.push(coord);
    }
  }

  const duration = performance.now() - start;

  console.log(
    `${recursiveSteps} recursive steps took ${duration.toFixed(3)}ms`
  );
};

const partOne = (data) => {
  partOneTest(data);

  // find all the . on LHS. Observe from input that they are all in the middle of a wall.
  getStartingCoords(4, data);
  getStartingCoords(5, data);
  getStartingCoords(6, data);
  getStartingCoords(7, data);
  getStartingCoords(8, data);

  // console.log(startingPoints);
};

const partTwo = (x) => -1;
runner(parse, partOne, partTwo);
