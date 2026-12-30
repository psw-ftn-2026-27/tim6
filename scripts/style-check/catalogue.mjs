// The catalogue lists what the application already shares. It is read from the code at each run,
// so a new global class, token or shared component needs no change here.

import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { join, posix } from 'node:path';
import { readScss } from './scss.mjs';

const CLASS_FILES = ['frontend/src/styles/_components.scss', 'frontend/src/styles/_layout.scss'];
const TOKEN_FILE = 'frontend/src/styles/_tokens.scss';
const SHARED_FOLDER = 'frontend/src/app/shared';
export const SHARED_GUIDE = `${SHARED_FOLDER}/README.md`;

export function readCatalogue(root) {
  const read = (file) => readFileSync(join(root, file), 'utf8');

  const catalogue = {
    classes: CLASS_FILES.flatMap((file) => readClasses(file, read(file))),
    tokens: readTokens(TOKEN_FILE, read(TOKEN_FILE)),
    components: readComponents(root, read),
  };
  requireContent(catalogue);
  return catalogue;
}

// `file` and `folder` say where each part is defined, because a definition is not a deviation.
export function readClasses(file, text) {
  return readScss(text)
    .blocks.filter((block) => !block.insideAtRule)
    .flatMap((block) =>
      block.selectors
        .filter((selector) => selector.includes('.'))
        .map((selector) => ({
          selector,
          properties: block.declarations.map((declaration) => declaration.property),
          file,
        })),
    );
}

export function readTokens(file, text) {
  return readScss(text)
    .blocks.flatMap((block) => block.declarations)
    .filter((declaration) => declaration.property.startsWith('--'))
    .map((declaration) => ({ name: declaration.property, value: declaration.value, file }));
}

function readComponents(root, read) {
  return readdirSync(join(root, SHARED_FOLDER), { recursive: true })
    .map((name) => posix.join(SHARED_FOLDER, name.replaceAll('\\', '/')))
    .filter((file) => file.endsWith('.ts'))
    .flatMap((file) => {
      const selector = read(file).match(/selector:\s*['"](app-[\w-]+)['"]/)?.[1];
      if (!selector) return [];
      const folder = posix.dirname(file);
      const readme = `${folder}/README.md`;
      return [{ selector, folder, guide: existsSync(join(root, readme)) ? readme : SHARED_GUIDE }];
    });
}

export function requireContent({ classes, tokens, components }) {
  if (classes.length === 0)
    throw new Error('Katalog je prazan: nije nađena nijedna globalna klasa.');
  if (tokens.length === 0) throw new Error('Katalog je prazan: nije nađen nijedan token.');
  if (components.length === 0)
    throw new Error('Katalog je prazan: nije nađena nijedna deljena komponenta.');
}
