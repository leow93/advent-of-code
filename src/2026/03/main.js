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

function* trees(grid) {
  for (let i = 0; i < grid.length; i++) {
    const row = grid[i];
    for (let j = 0; j < row.length; j++) {
      const cell = row[j];
      if (cell !== '#') continue;
      yield [i, j];
    }
  }
}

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
  const maxX = data[0].length - 1;
  // only go to second last row. can't make a square from the last one.
  for (const [i, j] of trees(data)) {
    const sqs = squares(data, maxX, maxY, [i, j]);
    count += sqs.length;
  }
  return count;
};

class SquareSet {
  squares = [];

  has(square) {
    for (const sq of this.squares) {
      const exists = sq.every((a) =>
        square.some((b) => a[0] === b[0] && a[1] === b[1])
      );
      if (exists) return true;
    }

    return false;
  }

  add(square) {
    if (this.has(square)) return;
    this.squares.push(square);
  }

  get length() {
    return this.squares.length;
  }
}

const vector = (a, b) => {
  const dx = b[0] - a[0];
  const dy = b[1] - a[1];
  return {
    direction: [dx, dy],
  };
};

const partTwo = (data) => {
  // for each tree, find every other tree.
  // Create a line between them and compute its direction.
  // Use that to construct a square, finding the other two corners.
  // Check if that's a square. If it is, add it to a set of squares so we don't double count.
  const ss = new SquareSet();

  for (const [x1, y1] of trees(data)) {
    for (const [x2, y2] of trees(data)) {
      if (x1 === x2 && y1 === y2) continue;
      const {
        direction: [dx, dy],
      } = vector([x1, y1], [x2, y2]);
      const [x1_, y1_] = [x1 + dy, y1 - dx];
      const [x2_, y2_] = [x1_ + dx, y1_ + dy];
      if (!isTree(data, [x1_, y1_]) || !isTree(data, [x2_, y2_])) {
        continue;
      }
      ss.add([
        [x1, y1],
        [x2, y2],
        [x1_, y1_],
        [x2_, y2_],
      ]);
    }
  }
  return ss.length;
};

runner(parse, partOne, partTwo);
