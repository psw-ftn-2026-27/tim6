import assert from 'node:assert/strict';
import { test } from 'node:test';
import { classify } from './classification.mjs';

const finding = (exception = null) => ({ file: 'tour.scss', line: 5, kind: 'token', exception });
const changed = (...lines) => new Map([['tour.scss', new Set(lines)]]);

test('a finding is new only when its own line is changed', () => {
  assert.equal(classify([finding()], changed(5)).new.length, 1);

  const untouched = classify([finding()], changed(4, 6));
  assert.equal(untouched.new.length, 0);
  assert.equal(untouched.existing.length, 1);
});

test('a justified deviation is neither new nor existing', () => {
  const result = classify([finding({ line: 4, endLine: 4, reason: 'thin line' })], changed(5));

  assert.deepEqual([result.new.length, result.existing.length], [0, 0]);
  assert.deepEqual(result.justified, [
    { file: 'tour.scss', line: 5, reason: 'thin line', belongsToChange: true },
  ]);
});

test('a justification belongs to the change when only the line of its comment is changed', () => {
  const justified = finding({ line: 4, endLine: 4, reason: 'thin line' });

  assert.equal(classify([justified], changed(4)).justified[0].belongsToChange, true);
  assert.equal(classify([justified], changed(9)).justified[0].belongsToChange, false);
});

test('a comment without a reason leaves the finding, with a note that the reason is missing', () => {
  const result = classify([finding({ line: 4, endLine: 4, reason: '' })], changed(5));

  assert.equal(result.justified.length, 0);
  assert.match(result.new[0].note, /nije upisan razlog/);
});
