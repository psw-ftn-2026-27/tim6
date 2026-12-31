import assert from 'node:assert/strict';
import { test } from 'node:test';
import { sortFindings } from './output.mjs';

test('findings go by kind: component, class, token, and then by file and line', () => {
  const findings = [
    { kind: 'token', file: 'a.scss', line: 1 },
    { kind: 'class', file: 'b.scss', line: 2 },
    { kind: 'class', file: 'a.scss', line: 10 },
    { kind: 'class', file: 'a.scss', line: 9 },
    { kind: 'component', file: 'z.html', line: 7 },
  ];

  assert.deepEqual(
    sortFindings(findings).map(({ file, line }) => `${file}:${line}`),
    ['z.html:7', 'a.scss:9', 'a.scss:10', 'b.scss:2', 'a.scss:1'],
  );
});
