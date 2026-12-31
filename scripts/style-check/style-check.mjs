// Finds deviations from the shared look in the frontend files this branch changes.
//
//   node style-check.mjs [--all] [--base <ref>] [--json <file>]
//
//   --all    also lists the deviations that were there before the branch
//   --base   the branch to compare with, origin/development by default
//   --json   writes the result to a file, for the PR comment, instead of the terminal

import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { parseArgs } from 'node:util';
import { readCatalogue } from './catalogue.mjs';
import { readChangedLines } from './changed-lines.mjs';
import { classify } from './classification.mjs';
import { detect } from './detector.mjs';
import { toErrorJson, toJson, toTerminal } from './output.mjs';

const ROOT = fileURLToPath(new URL('../../', import.meta.url));
const FRONTEND_FOLDER = 'frontend';
const CHECKED_FILE = /^frontend\/src\/app\/.*\.(scss|html)$/;

function check(base) {
  const catalogue = readCatalogue(ROOT);
  const changedLines = readChangedLines(ROOT, base, FRONTEND_FOLDER);
  // A deleted file is in the diff, but there is nothing left to check in it.
  const files = [...changedLines.keys()].filter(
    (file) => CHECKED_FILE.test(file) && existsSync(join(ROOT, file)),
  );
  const findings = files.flatMap((file) =>
    detect(file, readFileSync(join(ROOT, file), 'utf8'), catalogue),
  );
  return { result: classify(findings, changedLines), frontendChanged: changedLines.size > 0 };
}

function readOptions() {
  try {
    return parseArgs({
      options: {
        all: { type: 'boolean', default: false },
        base: { type: 'string', default: 'origin/development' },
        json: { type: 'string' },
      },
    }).values;
  } catch {
    console.error('Neispravne opcije. Dozvoljene su: --all, --base <grana>, --json <fajl>.');
    process.exit(1);
  }
}

const options = readOptions();
const writeJson = (content) => writeFileSync(options.json, `${JSON.stringify(content, null, 2)}\n`);

try {
  const { result, frontendChanged } = check(options.base);
  if (options.json) writeJson(toJson(result, frontendChanged));
  else console.log(toTerminal(result, options.all));
} catch (error) {
  // In CI a check that did not run must not fail the PR; the comment says it was not measured.
  if (options.json) {
    writeJson(toErrorJson(error.message));
  } else {
    console.error(`Provera nije izvršena. ${error.message}`);
    process.exitCode = 1;
  }
}
