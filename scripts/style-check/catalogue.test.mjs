import assert from 'node:assert/strict';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { readCatalogue, requireContent } from './catalogue.mjs';

test('the catalogue of this repository has a known class, token and shared component', () => {
  const catalogue = readCatalogue(fileURLToPath(new URL('../../', import.meta.url)));

  const filters = catalogue.classes.find((globalClass) => globalClass.selector === '.filters');
  assert.ok(filters.properties.includes('gap'));
  assert.ok(catalogue.tokens.some((token) => token.name === '--space-4' && token.value === '1rem'));
  const pagination = catalogue.components.find(
    (component) => component.selector === 'app-pagination',
  );
  assert.equal(pagination.guide, 'frontend/src/app/shared/pagination/README.md');
});

test('a catalogue without classes, tokens or components is an error', () => {
  const full = { classes: ['.card'], tokens: ['--space-1'], components: ['app-pagination'] };

  for (const part of Object.keys(full)) {
    assert.throws(() => requireContent({ ...full, [part]: [] }), /Katalog je prazan/);
  }
});
