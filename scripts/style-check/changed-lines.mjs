// Asks git which lines differ from the place where the branch left its base.

import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';

// These options cancel the user's own diff settings, so everyone gets the same text to parse.
const DIFF = [
  'diff',
  '--unified=0',
  '--inter-hunk-context=0',
  '--diff-algorithm=myers',
  '--find-renames',
  '--no-ext-diff',
  '--no-textconv',
  '--no-color',
  '--no-relative',
  '--src-prefix=a/',
  '--dst-prefix=b/',
];

// Returns a Map from each changed file to the Set of its added or changed lines.
export function readChangedLines(root, base, folder) {
  const start = findStart(root, base);
  const changed = parseDiff(git(root, [...DIFF, start, '--', folder]));

  const untracked = git(root, ['ls-files', '--others', '--exclude-standard', '-z', '--', folder]);
  for (const file of untracked.split('\0').filter((name) => name !== '')) {
    const lineCount = readFileSync(join(root, file), 'utf8').split('\n').length;
    changed.set(file, lineRange(1, lineCount));
  }
  return changed;
}

function findStart(root, base) {
  try {
    return git(root, ['merge-base', base, 'HEAD']).trim();
  } catch {
    throw new Error(
      `Nije nađeno mesto gde se grana odvojila od \`${base}\`. Proveri naziv osnovne grane i pokreni \`git fetch origin\`.`,
    );
  }
}

function git(root, args) {
  try {
    return execFileSync('git', ['-c', 'core.quotepath=false', ...args], {
      cwd: root,
      encoding: 'utf8',
      maxBuffer: Infinity,
      stdio: ['ignore', 'pipe', 'pipe'],
    });
  } catch (error) {
    throw new Error(
      `Komanda \`git ${args[0]}\` nije uspela: ${(error.stderr || error.message).trim()}`,
    );
  }
}

export function parseDiff(diff) {
  const changed = new Map();
  let file = null;
  let hunkLines = 0;

  for (const line of diff.split('\n')) {
    // The text of a changed line can itself look like a header, so lines of a hunk are counted off.
    if (hunkLines > 0) {
      if (!line.startsWith('\\')) hunkLines--;
      continue;
    }

    // A renamed file without other changes has no "+++" line.
    const name = line.match(/^(?:rename to |\+\+\+ b\/)([^\t\r]+)/)?.[1];
    if (name) {
      file = name;
      if (!changed.has(file)) changed.set(file, new Set());
      continue;
    }

    const hunk = line.match(/^@@ -\d+(?:,(\d+))? \+(\d+)(?:,(\d+))? @@/);
    if (hunk) {
      const removed = Number(hunk[1] ?? 1);
      const added = Number(hunk[3] ?? 1);
      hunkLines = removed + added;
      // A deleted file has "+++ /dev/null" and only removed lines, so nothing is added here.
      for (const number of lineRange(Number(hunk[2]), added)) changed.get(file).add(number);
    }
  }
  return changed;
}

function lineRange(first, count) {
  return new Set(Array.from({ length: count }, (_, index) => first + index));
}
