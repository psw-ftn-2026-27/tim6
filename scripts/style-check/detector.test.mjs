import assert from 'node:assert/strict';
import { test } from 'node:test';
import { readClasses, readTokens } from './catalogue.mjs';
import { detect } from './detector.mjs';

const CATALOGUE = {
  classes: readClasses(
    'styles/_components.scss',
    `.card { background: var(--color-surface); padding: var(--space-4); }
     .filters { display: flex; gap: var(--space-4); }`,
  ),
  tokens: readTokens(
    'styles/_tokens.scss',
    ':root { --color-surface: #ffffff; --space-4: 1rem; --font-size-md: 1rem; }',
  ),
  components: ['pagination', 'confirmation', 'empty-state'].map((name) => ({
    selector: `app-${name}`,
    folder: `shared/${name}`,
    guide: `shared/${name}/README.md`,
  })),
};

const detectScss = (text) => detect('tours/tour.scss', text, CATALOGUE);
const detectHtml = (text) => detect('tours/tour.html', text, CATALOGUE);

test('a local class that sets a property of the global class is a finding', () => {
  const [finding, ...others] = detectScss(
    '.wide { width: 100%; }\n\n.filters {\n  display: flex;\n}\n',
  );

  assert.equal(others.length, 0);
  assert.equal(finding.kind, 'class');
  assert.equal(finding.line, 3);
  assert.match(finding.noticed, /`\.filters`.*`display`/);
});

test('a local class that adds only its own difference is not a finding', () => {
  const rules = [
    '.filters { margin-bottom: var(--space-4); }',
    '.card:hover { background: var(--color-surface); }',
    '.card { &.selected { background: var(--color-surface); } }',
    '.card h2 { padding: 0; }',
    '@media (max-width: 40rem) { .card { padding: 0; } }',
  ];

  for (const rule of rules) assert.deepEqual(detectScss(rule), [], rule);
});

test('a direct value is a finding that names the token of the same value and kind', () => {
  const [color, padding, fontSize] = detectScss(
    '.tour {\n  color: #FFF;\n  padding: 0 1rem;\n  font-size: 1rem;\n}',
  );

  assert.deepEqual([color.line, color.kind], [2, 'token']);
  assert.match(color.use, /`var\(--color-surface\)`/);
  assert.match(padding.use, /`var\(--space-4\)`/);
  assert.match(fontSize.use, /`var\(--font-size-md\)`/);
});

test('tokens, values computed from tokens and neutral values are not findings', () => {
  const declarations = [
    'padding: var(--space-4)',
    'background: color-mix(in srgb, var(--color-surface) 8%, transparent)',
    'margin-top: calc(var(--space-4) * -1)',
    'margin: 0 auto',
    'padding-left: 5%',
    'color: inherit',
    'white-space: nowrap',
    'background: url("data:image/svg+xml;fill=#fff")',
  ];

  for (const declaration of declarations) {
    assert.deepEqual(detectScss(`.tour { ${declaration}; }`), [], declaration);
  }
});

test('a pair of Previous and Next buttons is one pagination finding', () => {
  const findings = detectHtml(`
    <p>
      <button (click)="previous()">
        Previous
      </button>
      <span>Page {{ page() }}</span>
      <button (click)="next()">Next</button>
    </p>`);

  assert.equal(findings.length, 1);
  assert.equal(findings[0].line, 3);
  assert.equal(findings[0].guide, 'shared/pagination/README.md');
});

test('Previous story and Next story in the story viewer are not pagination', () => {
  const button = (name, icon) => `
    <button class="icon-button" title="${name}" aria-label="${name}">
      <span class="material-symbols-outlined" aria-hidden="true">${icon}</span>
    </button>`;

  assert.deepEqual(
    detectHtml(button('Previous story', 'chevron_left') + button('Next story', 'chevron_right')),
    [],
  );
});

test('a confirmation with several questions is one finding on the start of its block', () => {
  const findings = detectHtml(`
    @if (confirming()) {
      <p>
        @switch (confirming()) {
          @case ('publish') { Are you sure you want to publish “{{ tour().name }}”? }
          @case ('delete') { Are you sure you want to delete “{{ tour().name }}”? }
        }
      </p>
      <div class="actions">
        <button (click)="cancel()">Cancel</button>
        <button (click)="confirm()">Confirm</button>
      </div>
    } @else {
      <button (click)="ask()">Delete</button>
    }`);

  assert.equal(findings.length, 1);
  assert.equal(findings[0].line, 2);
  assert.equal(findings[0].guide, 'shared/confirmation/README.md');
});

test('the Confirm and Cancel buttons of a form with a field are not a confirmation', () => {
  assert.deepEqual(
    detectHtml(`
    <form>
      <input id="name" />
      <div class="actions"><button>Confirm</button><button>Cancel</button></div>
    </form>`),
    [],
  );
});

test('an empty state without the shared component is a finding', () => {
  const [finding] = detectHtml(
    '<div class="stack">\n  <div class="empty"><p>No tours.</p></div>\n</div>',
  );

  assert.equal(finding.line, 2);
  assert.equal(finding.guide, 'shared/empty-state/README.md');
});

test('an empty item inside a list is not a finding', () => {
  assert.deepEqual(detectHtml('<ul><li class="empty">No comments yet.</li></ul>'), []);
});

test('a tag over several lines is found on its first line, where a reason above it applies', () => {
  const [finding] = detectHtml(
    '<!-- style-exception: the frame is part of the map -->\n<div\n  id="map"\n  class="empty"\n></div>',
  );

  assert.equal(finding.line, 2);
  assert.equal(finding.exception.reason, 'the frame is part of the map');
});

test('the places of definition do not report what they define', () => {
  const pagination = '<button>Previous</button><button>Next</button>';

  assert.deepEqual(detect('styles/_components.scss', '.card { padding: 0; }', CATALOGUE), []);
  assert.deepEqual(
    detect('styles/_tokens.scss', ':root { --color-surface: #ffffff; }', CATALOGUE),
    [],
  );
  assert.deepEqual(detect('shared/pagination/pagination.html', pagination, CATALOGUE), []);
});
