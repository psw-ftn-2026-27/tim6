import assert from 'node:assert/strict';
import { test } from 'node:test';
import { parseDiff } from './changed-lines.mjs';

const linesOf = (changed, file) => [...changed.get(file)];

test('added and changed lines are read from every hunk, with their new numbers', () => {
  const changed = parseDiff(
    [
      'diff --git a/tours/tour.scss b/tours/tour.scss',
      '--- a/tours/tour.scss',
      '+++ b/tours/tour.scss',
      '@@ -3 +3 @@ .tour {',
      '-  gap: 1rem;',
      '+  gap: 2rem;',
      '@@ -10,0 +11,2 @@',
      '+.price {',
      // An added line whose own text begins with "++ b/" is not a file header.
      '+++ b/other.scss',
      '\\ No newline at end of file',
      'diff --git a/tours/tour.html b/tours/tour.html',
      '--- a/tours/tour.html',
      '+++ b/tours/tour.html',
      '@@ -1 +1 @@',
      '-<p>Old</p>',
      '+<p>New</p>',
    ].join('\n'),
  );

  assert.deepEqual(linesOf(changed, 'tours/tour.scss'), [3, 11, 12]);
  assert.deepEqual(linesOf(changed, 'tours/tour.html'), [1]);
});

test('deleted lines give no changed line', () => {
  const changed = parseDiff(
    [
      '--- a/tour.scss',
      '+++ b/tour.scss',
      '@@ -4,2 +3,0 @@',
      '-  gap: 1rem;',
      '-  margin: 0;',
    ].join('\n'),
  );

  assert.deepEqual(linesOf(changed, 'tour.scss'), []);
});
