const runner = require('../../utils/runner');

const parse = (x) => {
  const lines = x.split('\n');
  const result = [];
  for (const line of lines) {
    if (!line) continue;
    result.push(line.split(''));
  }
  return result;
};

const isTree = (grid, [i, j]) => {
  return grid[i]?.[j] === '#';
};

const squares = (grid, maxX, maxY, [i, j]) => {
  const result = [];
  let size = 1; // size of 1 gives 2x2
  // keep making squares until they won't fit
  while (true) {
    if (i + size > maxY || j + size > maxX) {
      break;
    }
    const square = [
      [i, j],
      [i, j + size],
      [i + size, j + size],
      [i + size, j],
    ];

    if (square.every((coord) => isTree(grid, coord))) {
      result.push(square);
    }
    size++;
  }

  return result;
};

const partOne = (data) => {
  let count = 0;
  const maxY = data.length - 1;
  // only go to second last row. can't make a square from the last one.
  for (let i = 0; i < data.length - 1; i++) {
    const row = data[i];
    const maxX = row.length - 1;
    // only go to second last cell. can't make a square from the last one.
    for (let j = 0; j < row.length - 1; j++) {
      const cell = row[j];
      if (cell !== '#') continue;
      // treat cell as top-left of potential square.

      const sqs = squares(data, maxX, maxY, [i, j]);

      count += sqs.length;
    }
  }
  return count;
};

const partTwo = (data) => -1;
runner(parse, partOne, partTwo);
