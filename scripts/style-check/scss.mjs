// Reads SCSS text into a list of blocks. This is not a full SCSS parser: it follows only what the
// check needs, which is nesting, comments and the line where something starts.

import { lineAt } from './line-at.mjs';

const COMMENT_OR_LITERAL =
  /"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|url\([^"')]*\)|\/\*[\s\S]*?\*\/|\/\/[^\r\n]*/g;
const TOKEN = /"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|url\([^"')]*\)|#\{[^}]*\}|[{};]/g;
const DECLARATION = /^([$\w-]+)\s*:\s*([\s\S]+)$/;

// Every block has its resolved selectors (nesting and `&` applied) and its own declarations.
// An at-rule block, such as @media, keeps the selectors of the rule it stands in.
export function readScss(text) {
  const comments = [];
  const code = text.replace(COMMENT_OR_LITERAL, (match, index) => {
    if (!match.startsWith('/')) return match;
    comments.push({
      line: lineAt(text, index),
      endLine: lineAt(text, index + match.length),
      text: match.startsWith('//') ? match.slice(2) : match.slice(2, -2),
    });
    // Same length and same line breaks, so every position still matches the original text.
    return match.replace(/[^\r\n]/g, ' ');
  });

  const root = { line: 1, selectors: [''], insideAtRule: false, declarations: [] };
  const blocks = [root];
  const open = [root];
  let start = 0;

  for (const token of code.matchAll(TOKEN)) {
    if (!['{', '}', ';'].includes(token[0])) continue;

    const segment = code.slice(start, token.index);
    const content = segment.trim();
    const line = lineAt(code, start + segment.length - segment.trimStart().length);
    const current = open.at(-1);
    start = token.index + 1;

    if (token[0] === '{') {
      const isAtRule = content.startsWith('@');
      const block = {
        line,
        selectors: isAtRule ? current.selectors : nestedSelectors(current.selectors, content),
        insideAtRule: isAtRule || current.insideAtRule,
        declarations: [],
      };
      blocks.push(block);
      open.push(block);
      continue;
    }

    const declaration = content.match(DECLARATION);
    if (declaration) {
      current.declarations.push({ property: declaration[1], value: declaration[2].trim(), line });
    }
    if (token[0] === '}' && open.length > 1) open.pop();
  }

  return { blocks, comments };
}

function nestedSelectors(parents, header) {
  const own = splitOutsideParentheses(header, /,/).map((selector) => selector.replace(/\s+/g, ' '));
  return parents.flatMap((parent) =>
    own.map((selector) =>
      selector.includes('&') ? selector.replaceAll('&', parent) : `${parent} ${selector}`.trim(),
    ),
  );
}

export function splitOutsideParentheses(text, separator) {
  const parts = [''];
  let depth = 0;
  for (const character of text) {
    if ('(['.includes(character)) depth++;
    if (')]'.includes(character)) depth--;
    if (depth === 0 && separator.test(character)) parts.push('');
    else parts[parts.length - 1] += character;
  }
  return parts.map((part) => part.trim()).filter((part) => part !== '');
}
