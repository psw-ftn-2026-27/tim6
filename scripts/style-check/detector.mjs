// Finds deviations in the text of one file. It knows nothing about git: which findings are new is
// decided in classification.mjs.

import { posix } from 'node:path';
import { SHARED_GUIDE } from './catalogue.mjs';
import { readScss, splitOutsideParentheses } from './scss.mjs';
import { descendants, hasClass, readTemplate, visibleText } from './template.mjs';

export function detect(file, text, catalogue) {
  const { findings, comments } = file.endsWith('.scss')
    ? detectInScss(file, text, catalogue)
    : detectInTemplate(file, text, catalogue);

  return findings.map((finding) => ({
    file,
    ...finding,
    exception: findException(finding.line, comments),
  }));
}

function detectInScss(file, text, catalogue) {
  const { blocks, comments } = readScss(text);
  const findings = blocks.flatMap((block) => [
    ...findRepeatedClass(file, block, catalogue.classes),
    ...findDirectValues(file, block.declarations, catalogue.tokens),
  ]);
  return { findings, comments };
}

function detectInTemplate(file, text, catalogue) {
  const { root, comments } = readTemplate(text);
  const findings = [
    ...unlessDefinedHere(file, 'app-pagination', catalogue, () => findPagination(root)),
    ...unlessDefinedHere(file, 'app-confirmation', catalogue, () => findConfirmations(root)),
    ...unlessDefinedHere(file, 'app-empty-state', catalogue, () => findEmptyStates(root)),
    ...findInlineStyles(file, root, catalogue.tokens),
  ];
  return { findings, comments };
}

// `style-exception: <reason>` counts on the line of the finding or on the line above it.
function findException(line, comments) {
  for (const comment of comments) {
    const marker = comment.text.match(/style-exception(?::([\s\S]*))?/);
    if (marker && comment.line <= line && comment.endLine >= line - 1) {
      const reason = (marker[1] ?? '').replace(/\s+/g, ' ').trim();
      return { line: comment.line, endLine: comment.endLine, reason };
    }
  }
  return null;
}

// ---- Global class ----

const SHORTHANDS = ['background', 'border', 'font', 'margin', 'overflow', 'padding'];
// These begin like a shorthand, but the shorthand does not set them.
const NOT_LONGHANDS = /^border-(radius|collapse|spacing)$/;

function findRepeatedClass(file, block, classes) {
  // Inside @media and similar the page adds what the global class does not have.
  if (block.insideAtRule) return [];

  const properties = block.declarations.map((declaration) => declaration.property);
  const repeated = new Set();
  const selectors = new Set();
  for (const globalClass of classes) {
    if (globalClass.file === file) continue;
    if (!block.selectors.some((selector) => stylesSameElement(selector, globalClass.selector)))
      continue;

    const common = properties.filter((property) =>
      globalClass.properties.some((other) => setSameProperty(property, other)),
    );
    if (common.length > 0) selectors.add(globalClass.selector);
    common.forEach((property) => repeated.add(property));
  }
  if (repeated.size === 0) return [];

  // `.icon-button:hover` and `.field input` are used through the classes `.icon-button` and `.field`.
  const names = [...new Set([...selectors].map((selector) => selector.match(/\.[\w-]+/g).at(-1)))];
  return [
    {
      line: block.line,
      kind: 'class',
      noticed: `lokalno pravilo za ${code([...selectors])} postavlja ${code([...repeated])}, a to već postavlja globalna klasa`,
      use: `globalnu klasu ${code(names)}, a u lokalnom pravilu ostavi samo svoju razliku`,
      guide: SHARED_GUIDE,
    },
  ];
}

// `.tour-card .actions` styles the same element as `.actions`, but `.card h2`, `.card:hover` and
// `.card.selected` do not match `.card`: they style another element or another state.
function stylesSameElement(local, global) {
  const localParts = elementParts(local);
  const globalParts = elementParts(global);
  return (
    localParts.length >= globalParts.length &&
    localParts.slice(-globalParts.length).join(' ') === globalParts.join(' ')
  );
}

// `button.icon-button:hover:not(:disabled)` becomes `.icon-button:hover`.
function elementParts(selector) {
  return splitOutsideParentheses(selector, /[\s>+~]/).map((element) => {
    const simple = element
      .replace(/:not\((?:[^()]|\([^()]*\))*\)/g, '')
      .replaceAll('"', "'")
      .replace(/^[a-z][\w-]*(?=\.)/, '');
    return (simple.match(/::?[\w-]+(?:\([^)]*\))?|\[[^\]]*\]|[.#]?[\w-]+|\*/g) ?? [])
      .sort()
      .join('');
  });
}

function setSameProperty(first, second) {
  return first === second || isPartOf(first, second) || isPartOf(second, first);
}

function isPartOf(longhand, shorthand) {
  if (shorthand === 'gap') return longhand === 'row-gap' || longhand === 'column-gap';
  return (
    SHORTHANDS.includes(shorthand) &&
    longhand.startsWith(`${shorthand}-`) &&
    !NOT_LONGHANDS.test(longhand)
  );
}

// ---- Token ----

const SPACING = /^(margin|padding)(-|$)|^((row|column)-)?gap$/;
const COLOR_PROPERTY = /color|background|border|outline|shadow|fill|stroke|decoration|column-rule/;
const NAMED_COLOR =
  /(?<![\w$-])(?:dark|light)?(?:black|white|gr[ae]y|silver|red|crimson|maroon|pink|orange|gold|yellow|beige|brown|green|lime|olive|teal|cyan|aqua|blue|navy|indigo|purple|violet|magenta)(?![\w-])/gi;
const COLOR_CODE =
  /#[\da-f]{3,8}\b|\b(?:rgb|hsl|hwb|lab|lch|oklab|oklch)a?\((?!\s*from\b)[^()]*\)/gi;
const LENGTH = /(?<![\w.])\d*\.?\d+[a-z]+/gi;
const FONT_SIZE_WORD = /^(?:(?:xx?-)?small|medium|(?:x{1,3}-)?large|smaller|larger)$/;

function findDirectValues(file, declarations, tokens) {
  const usable = tokens.filter((token) => token.file !== file);
  if (usable.length === 0) return [];

  return declarations.flatMap(({ property, value, line }) => {
    const suggestions = [
      ...directColors(property, value).map((color) => suggestToken(color, '--color-', usable)),
      ...directLengths(property, value).map((length) =>
        suggestToken(length, property === 'font-size' ? '--font-size-' : '--space-', usable),
      ),
    ];
    if (suggestions.length === 0) return [];
    return [
      {
        line,
        kind: 'token',
        noticed: `vrednost je upisana direktno: \`${property}: ${value.replace(/\s+/g, ' ')}\``,
        use: [...new Set(suggestions)].join('; '),
        guide: SHARED_GUIDE,
      },
    ];
  });
}

function directColors(property, value) {
  const direct = value
    .replace(/"[^"]*"|'[^']*'|url\([^)]*\)/g, '')
    .replace(/var\((?:[^()]|\([^()]*\))*\)/g, 'var');
  return [
    ...(direct.match(COLOR_CODE) ?? []),
    ...(COLOR_PROPERTY.test(property) ? (direct.match(NAMED_COLOR) ?? []) : []),
  ];
}

function directLengths(property, value) {
  if (!SPACING.test(property) && property !== 'font-size') return [];
  return splitOutsideParentheses(value, /\s/).filter((part) => {
    if (part.includes('var(') || part.includes('$')) return false;
    const lengths = part.match(LENGTH) ?? [];
    return (
      lengths.some((length) => parseFloat(length) !== 0) ||
      (property === 'font-size' && FONT_SIZE_WORD.test(part))
    );
  });
}

function suggestToken(value, prefix, tokens) {
  const isNegative = value.startsWith('-');
  const wanted = comparable(isNegative ? value.slice(1) : value);
  const names = tokens
    .filter((token) => token.name.startsWith(prefix) && comparable(token.value) === wanted)
    .map((token) => (isNegative ? `calc(-1 * var(${token.name}))` : `var(${token.name})`));
  return names.length > 0
    ? `${names.map((name) => `\`${name}\``).join(' ili ')} umesto \`${value}\``
    : `token \`${prefix}*\` umesto \`${value}\` (nema tokena iste vrednosti, izaberi najbliži)`;
}

// Writes equal values the same way: #FFF and white as #ffffff, 16px and 1.0rem as 1rem.
function comparable(value) {
  const text = value.toLowerCase().replace(/[\s,/]+/g, ' ');
  if (text === 'white') return '#ffffff';
  if (text === 'black') return '#000000';
  if (/^#[\da-f]{3}$/.test(text)) return text.replace(/[\da-f]/g, '$&$&');
  if (/^[\d.]+px$/.test(text)) return `${parseFloat(text) / 16}rem`;
  if (/^[\d.]+rem$/.test(text)) return `${parseFloat(text)}rem`;
  return text;
}

function findInlineStyles(file, root, tokens) {
  return descendants(root)
    .filter((node) => node.attributes?.style)
    .flatMap((node) => {
      const { blocks } = readScss(`${node.attributes.style};`);
      const declarations = blocks[0].declarations.map((declaration) => ({
        ...declaration,
        line: node.line,
      }));
      return findDirectValues(file, declarations, tokens);
    });
}

// ---- Shared component ----

function unlessDefinedHere(file, selector, catalogue, find) {
  const component = catalogue.components.find((candidate) => candidate.selector === selector);
  if (!component) throw new Error(`Deljena komponenta \`<${selector}>\` nije nađena u katalogu.`);
  if (posix.dirname(file) === component.folder) return [];

  return find().map(({ line, noticed }) => ({
    line,
    kind: 'component',
    noticed,
    use: `\`<${selector}>\``,
    guide: component.guide,
  }));
}

function findPagination(root) {
  const findings = [];
  let previous = null;
  for (const button of buttonsIn(root)) {
    // Arrows around the word do not matter; "Previous story" is something else.
    const label = visibleText(button)
      .replace(/[^\p{L}\s]/gu, '')
      .trim();
    if (label === 'Previous') previous = button;
    if (label === 'Next' && previous) {
      findings.push({
        line: previous.line,
        noticed: 'sopstvena paginacija (dugmad „Previous” i „Next”)',
      });
      previous = null;
    }
  }
  return findings;
}

// Takes the smallest part of the page that is a confirmation, so one confirmation is one finding.
// It starts where its @if starts, when nothing else can be clicked in there.
function findConfirmations(node) {
  const inside = node.children.flatMap(findConfirmations);
  if (inside.length > 0 || !isConfirmation(node)) return inside;

  let block = node;
  while (block.parent && block.type !== 'block') block = block.parent;
  const whole = block.type === 'block' && buttonsIn(block).length === 2 ? block : node;

  // <app-confirmation> cannot hold a field, so buttons that go with one belong to a form.
  let form = whole;
  while (form.parent && form.name !== 'form') form = form.parent;
  if (hasField(whole) || (form.name === 'form' && hasField(form))) return [];
  return [{ line: whole.line, noticed: 'sopstvena potvrda (dugmad za potvrdu i odustajanje)' }];
}

function hasField(node) {
  return descendants(node).some((child) => ['input', 'select', 'textarea'].includes(child.name));
}

// Exactly two buttons: one confirms and the other gives up.
function isConfirmation(node) {
  const buttons = buttonsIn(node);
  if (buttons.length !== 2) return false;

  const isCancel = (button) => /^(cancel|no|keep)\b/i.test(buttonLabel(button));
  const confirm = buttons.find((button) => !isCancel(button));
  if (!confirm || !buttons.some(isCancel)) return false;

  // "Yes, leave" and "Confirm" already answer a question, even when it is not written.
  const label = buttonLabel(confirm);
  if (/^(yes|confirm)\b/i.test(label)) return true;

  const question = (visibleText(node).match(/[^.!?]*\?/g) ?? []).join(' ').toLowerCase();
  const isDangerous =
    hasClass(confirm, 'button--danger') || '[class.button--danger]' in confirm.attributes;
  const action = label.split(' ')[0].toLowerCase();
  return (
    question.includes('are you sure') ||
    (question !== '' && (isDangerous || question.includes(action)))
  );
}

function findEmptyStates(root) {
  return descendants(root)
    .filter((node) => node.name !== 'li' && hasClass(node, 'empty'))
    .filter((node) => !descendants(node).some((child) => child.name === 'app-empty-state'))
    .map((node) => ({ line: node.line, noticed: 'sopstveno prazno stanje (klasa `empty`)' }));
}

function buttonsIn(node) {
  return descendants(node).filter(
    (child) => child.name === 'button' || (child.name === 'a' && hasClass(child, 'button')),
  );
}

// A button with only an icon is named by its aria-label.
function buttonLabel(button) {
  return visibleText(button) || (button.attributes['aria-label'] ?? '');
}

function code(names) {
  return names.map((name) => `\`${name}\``).join(', ');
}
