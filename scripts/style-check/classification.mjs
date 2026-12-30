// Decides what a finding means for this branch: new, existing or justified.

const MISSING_REASON =
  'uz `style-exception:` nije upisan razlog; upiši ga da bi odstupanje bilo opravdano';

// `changedLines` is a Map from a file to the Set of its added or changed lines.
export function classify(findings, changedLines) {
  const result = { new: [], existing: [], justified: [] };

  for (const { exception, ...finding } of findings) {
    const isChanged = (line) => changedLines.get(finding.file)?.has(line) ?? false;

    if (exception?.reason) {
      const commentLines = Array.from(
        { length: exception.endLine - exception.line + 1 },
        (_, index) => exception.line + index,
      );
      result.justified.push({
        file: finding.file,
        line: finding.line,
        reason: exception.reason,
        belongsToChange: [finding.line, ...commentLines].some(isChanged),
      });
      continue;
    }

    const noted = { ...finding, note: exception ? MISSING_REASON : null };
    (isChanged(finding.line) ? result.new : result.existing).push(noted);
  }
  return result;
}
