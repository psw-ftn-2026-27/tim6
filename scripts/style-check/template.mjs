// Reads an Angular template into a tree of tags, control-flow blocks (@if, @for...) and texts.

import { lineAt } from './line-at.mjs';

const VOID_TAGS = [
  'area',
  'br',
  'col',
  'embed',
  'hr',
  'img',
  'input',
  'link',
  'meta',
  'source',
  'track',
  'wbr',
];

const COMMENT = '<!--[\\s\\S]*?-->';
const INTERPOLATION = '\\{\\{[\\s\\S]*?\\}\\}';
const TAG = '<\\/?[a-zA-Z](?:"[^"]*"|\'[^\']*\'|[^"\'>])*>';
const BLOCK = `@[a-z][a-z ]*(?:\\(${nestedParentheses(5)}\\))?\\s*\\{`;
const TOKEN = new RegExp([COMMENT, INTERPOLATION, TAG, BLOCK, '\\}'].join('|'), 'g');
const ATTRIBUTE = /([^\s=>"'/]+)(?:\s*=\s*(?:"([^"]*)"|'([^']*)'|([^\s"'>]+)))?/g;

// A regular expression cannot count parentheses, so the allowed depth is written out.
function nestedParentheses(depth) {
  return depth === 0 ? '[^()]*' : `(?:[^()]|\\(${nestedParentheses(depth - 1)}\\))*`;
}

export function readTemplate(text) {
  const comments = [];
  const root = { type: 'root', line: 1, parent: null, children: [] };
  let current = root;
  let start = 0;

  const add = (node) => {
    const added = { ...node, parent: current, children: [] };
    current.children.push(added);
    return added;
  };
  const close = (isClosed) => {
    let node = current;
    while (node.parent && !isClosed(node)) node = node.parent;
    if (node.parent) current = node.parent;
  };

  for (const token of text.matchAll(TOKEN)) {
    add({ type: 'text', text: text.slice(start, token.index) });
    start = token.index + token[0].length;
    const line = lineAt(text, token.index);

    if (token[0].startsWith('<!--')) {
      comments.push({ line, endLine: lineAt(text, start), text: token[0].slice(4, -3) });
    } else if (token[0].startsWith('{{')) {
      // Kept as a neutral word: a `?` inside an expression is not a question.
      add({ type: 'text', text: '…' });
    } else if (token[0].startsWith('</')) {
      const name = tagName(token[0]);
      close((node) => node.type === 'tag' && node.name === name);
    } else if (token[0].startsWith('<')) {
      const name = tagName(token[0]);
      const tag = add({ type: 'tag', name, line, attributes: readAttributes(token[0]) });
      if (!token[0].endsWith('/>') && !VOID_TAGS.includes(name)) current = tag;
    } else if (token[0] === '}') {
      close((node) => node.type === 'block');
    } else {
      current = add({ type: 'block', line });
    }
  }
  add({ type: 'text', text: text.slice(start) });

  return { root, comments };
}

function tagName(tag) {
  return tag.match(/[a-zA-Z][\w:-]*/)[0].toLowerCase();
}

function readAttributes(tag) {
  const attributes = {};
  const inside = tag.replace(/^<[a-zA-Z][\w:-]*/, '').replace(/\/?>$/, '');
  for (const [, name, double, single, bare] of inside.matchAll(ATTRIBUTE)) {
    attributes[name] = double ?? single ?? bare ?? '';
  }
  return attributes;
}

export function descendants(node) {
  return node.children.flatMap((child) => [child, ...descendants(child)]);
}

// The text a user sees; an icon is written as text, but it is hidden from readers.
export function visibleText(node) {
  if (node.type === 'text') return node.text;
  if (node.attributes?.['aria-hidden'] === 'true') return '';
  return node.children.map(visibleText).join(' ').replace(/\s+/g, ' ').trim();
}

export function hasClass(node, name) {
  return (node.attributes?.class ?? '').split(/\s+/).includes(name);
}
