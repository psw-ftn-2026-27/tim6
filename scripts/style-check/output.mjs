// Turns the classified findings into text for the terminal or an object for the PR comment.

const KIND_ORDER = ['component', 'class', 'token'];

export function sortFindings(findings) {
  return [...findings].sort(
    (first, second) =>
      KIND_ORDER.indexOf(first.kind) - KIND_ORDER.indexOf(second.kind) || byPlace(first, second),
  );
}

function byPlace(first, second) {
  if (first.file !== second.file) return first.file < second.file ? -1 : 1;
  return first.line - second.line;
}

export function toTerminal(result, showExisting) {
  const lines = sortFindings(result.new).map(toLine);
  if (showExisting && result.existing.length > 0) {
    if (lines.length > 0) lines.push('');
    lines.push(
      'Zatečena odstupanja u izmenjenim fajlovima:',
      ...sortFindings(result.existing).map(toLine),
    );
  }
  if (lines.length > 0) lines.push('');
  lines.push(
    `Nova odstupanja: ${result.new.length}, zatečena: ${result.existing.length}, opravdana: ${result.justified.length}`,
  );
  return lines.join('\n');
}

function toLine({ file, line, noticed, use, guide, note }) {
  return `${file}:${line}: ${noticed}. Koristi ${use}.${note ? ` Napomena: ${note}.` : ''} Uputstvo: ${guide}`;
}

// `justified` lists only what this change adds or edits; the counts include the rest.
export function toJson(result, frontendChanged) {
  return {
    status: result.new.length > 0 ? 'warn' : 'ok',
    frontendChanged,
    counts: {
      new: result.new.length,
      existing: result.existing.length,
      justified: result.justified.length,
    },
    findings: sortFindings(result.new),
    justified: result.justified
      .filter((deviation) => deviation.belongsToChange)
      .sort(byPlace)
      .map(({ file, line, reason }) => ({ file, line, reason })),
  };
}

export function toErrorJson(reason) {
  return {
    status: 'error',
    reason,
    frontendChanged: null,
    counts: { new: 0, existing: 0, justified: 0 },
    findings: [],
    justified: [],
  };
}
