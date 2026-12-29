// Draws the interface with the pictures of Media Center's skin. Everything here goes into one style
// sheet, so taking that away leaves the look from app.css, which only uses the skin's colors.

const sheet = new CSSStyleSheet();
document.adoptedStyleSheets = [...document.adoptedStyleSheets, sheet];
let latest = 0;

// Colors, as [red, green, blue]

const parse = hex => [1, 3, 5].map(at => parseInt(hex.slice(at, at + 2), 16));
const css = color => `rgb(${color.map(Math.round).join(' ')})`;
const mix = (a, b, amount) => a.map((value, i) => value + (b[i] - value) * amount);
function brightness(color) {
  const [r, g, b] = color.map(value => { value /= 255; return value <= 0.03928 ? value / 12.92 : ((value + 0.055) / 1.055) ** 2.4; });
  return 0.2126 * r + 0.7152 * g + 0.0722 * b;
}
function contrast(a, b) {
  const [light, dark] = [brightness(a), brightness(b)].sort((x, y) => y - x);
  return (light + 0.05) / (dark + 0.05);
}
/** Moves a color toward black or white until it can be read. */
function legible(color, back, enough) {
  const end = contrast([255, 255, 255], back) > contrast([0, 0, 0], back) ? [255, 255, 255] : [0, 0, 0];
  for (let step = 0; step < 10; step++) {
    const candidate = mix(color, end, step / 10);
    if (contrast(candidate, back) >= enough) return candidate;
  }
  return end;
}

// Pictures

async function load(part) {
  const image = new Image();
  image.src = part.image;
  await image.decode();
  const width = Math.floor(image.naturalWidth / part.images), height = image.naturalHeight;
  if (!width || !height) throw new Error('empty picture');
  const [top, right, bottom, left] = part.edges;
  // Edges that overlap would leave nothing to stretch
  const fits = left + right < width && top + bottom < height;
  return { ...part, image, width, height, edges: fits ? part.edges : [0, 0, 0, 0] };
}

function canvas(width, height) {
  const element = document.createElement('canvas');
  element.width = Math.max(1, Math.round(width));
  element.height = Math.max(1, Math.round(height));
  const context = element.getContext('2d');
  context.imageSmoothingQuality = 'high';
  return context;
}

/** Cuts one state out of a strip. Skins with fewer states use the first for the rest. */
function cut(part, state) {
  const context = canvas(part.width, part.height);
  context.drawImage(part.image, (state < part.images ? state : 0) * part.width, 0, part.width, part.height, 0, 0, part.width, part.height);
  return context;
}
const address = context => `url(${context.canvas.toDataURL()})`;

/** The average color in the middle of a picture, over what is behind it. */
function middle(part, state, behind) {
  const [top, right, bottom, left] = part.edges;
  const context = canvas(1, 1);
  context.fillStyle = css(behind);
  context.fillRect(0, 0, 1, 1);
  const whole = cut(part, state).getImageData(left, top, part.width - left - right, part.height - top - bottom).data;
  const sum = [0, 0, 0];
  for (let i = 0; i < whole.length; i += 4)
    for (let c = 0; c < 3; c++) sum[c] += whole[i + c] * whole[i + 3] / 255 + behind[c] * (1 - whole[i + 3] / 255);
  return sum.map(value => value / (whole.length / 4));
}

/** Stretches a picture over an element, keeping its edges. */
function stretch(part, state) {
  const sizes = part.edges.map(edge => `${edge / part.scale}px`).join(' ');
  const repeat = [part.tileAcross, part.tileDown].map(tile => (tile ? 'repeat' : 'stretch')).join(' ');
  return `border-style: solid; border-color: transparent; background: none; border-image: ${address(cut(part, state))} ${part.edges.join(' ')} fill / ${sizes} / 0 ${repeat};`;
}

/** Puts a picture and a smaller one on top of it, such as a scroll bar's arrow, in one picture twice the size. */
function stack(width, height, ...layers) {
  const context = canvas(width * 2, height * 2);
  for (const [part, state, natural] of layers) {
    if (!part) continue;
    const w = natural ? part.width / part.scale * 2 : width * 2, h = natural ? part.height / part.scale * 2 : height * 2;
    context.drawImage(cut(part, state).canvas, (width * 2 - w) / 2, (height * 2 - h) / 2, w, h);
  }
  return context;
}

/** A drop-down's background with its arrow already in it, because a drop-down can't hold another element. */
function dropDown(back, arrow, state, color) {
  const height = 28, width = 60, edge = 20, size = 2;
  const context = canvas(width * size, height * size);
  if (back) {
    const picture = cut(back, state).canvas;
    let [top, right, bottom, left] = back.edges;
    const by = Math.min(size / back.scale, height * size / 2 / Math.max(1, top, bottom), edge * size / Math.max(1, left, right));
    const from = [[0, left, back.width - right, back.width], [0, top, back.height - bottom, back.height]];
    const to = [[0, left * by, width * size - right * by, width * size], [0, top * by, height * size - bottom * by, height * size]].map(places => places.map(Math.round));
    for (let y = 0; y < 3; y++)
      for (let x = 0; x < 3; x++) {
        const w = from[0][x + 1] - from[0][x], h = from[1][y + 1] - from[1][y];
        if (w > 0 && h > 0) context.drawImage(picture, from[0][x], from[1][y], w, h, to[0][x], to[1][y], to[0][x + 1] - to[0][x], to[1][y + 1] - to[1][y]);
      }
  } else {
    context.fillStyle = color;
    context.fillRect(0, 0, width * size, height * size);
  }
  if (arrow) context.drawImage(cut(arrow, state).canvas, (width - edge) * size, size, (edge - 1) * size, (height - 2) * size);
  return `appearance: none; border-style: solid; border-color: transparent; background: none; padding-right: ${edge + 4}px; border-image: ${address(context)} 0 ${edge * size} 0 ${edge * size} fill / 0 ${edge}px 0 ${edge}px / 0 stretch;`;
}

// Buttons that are part of something else, and have no picture until the mouse is on them
const FLAT = '#tools button:not(.primary)';
const PLAIN = '.menuList button, #columns button, #rating button, .result > button, nav button';
const BUTTON = `button:not(${FLAT}, ${PLAIN})`;
const INPUT = 'input:not([type=checkbox], [type=radio], [type=color], [type=file])';
const LISTS = '#listPane, #dock, #lyrics, #spelling, .menuList, #message, .sites, fieldset textarea';

/** @param skin the pictures from SkinFiles.cs, or null for only the colors in theme */
export async function applySkin(skin, theme) {
  const turn = ++latest;
  const text = skin ? await makeStyles(skin, theme) : '';
  // Another skin may have been chosen while the pictures loaded
  if (turn === latest) sheet.replaceSync(text);
}

async function makeStyles(skin, theme) {
  const parts = {};
  await Promise.all(Object.entries(skin.parts).map(async ([name, part]) => {
    try { parts[name] = await load(part); } catch { /* A picture that can't be read is like one that isn't there */ }
  }));
  const colors = Object.fromEntries(Object.entries(skin.colors).map(([name, color]) => [name, parse(color)]));
  const rules = [];
  // The pictures have to win from every state in app.css
  const add = (selector, body) => rules.push(`${selector} { ${body.replace(/;/g, (_, at) => (inAddress(body, at) ? ';' : ' !important;'))} }`);

  // The page behind everything. Lists keep the colors that they have without pictures.
  const surface = parse(theme.surface), listText = parse(theme.text);
  const flat = colors.page ?? parse(theme.back);
  const page = parts.dialog ? middle(parts.dialog, 0, flat) : flat;
  const pageText = legible(colors.pageText ?? listText, page, 4.5);
  const names = { back: page, text: pageText, muted: mix(pageText, page, 0.25), border: mix(page, pageText, 0.25), button: mix(page, pageText, 0.11) };
  rules.push(`:root { ${Object.entries(names).map(([name, color]) => `--${name}: ${css(color)} !important;`).join(' ')} }`);
  const listNames = ['back', 'text', 'muted', 'border', 'button'].map(name => `--${name}: ${theme[name]};`).join(' ');
  rules.push(`${LISTS} { ${listNames} color: var(--text); }`);
  if (parts.dialog) {
    const behind = stretch(parts.dialog, 0).replace('background: none;', `background: ${css(page)};`);
    add('body', behind + ' border-width: 0;');
    add('dialog', behind + ` border-width: 1px; outline: 1px solid ${css(names.border)};`);
  }

  // Buttons, in the order that skins keep their states: normal, pointed at, pressed and disabled
  if (parts.button) {
    const states = [['', 'button'], [':hover:enabled', 'buttonOver'], [':active:enabled', 'buttonPressed'], [':disabled', 'buttonDisabled']];
    states.forEach(([when, color], state) => {
      const ink = colors[color] ?? (state === 3 ? colors.disabled : null) ?? colors.button ?? colors.pageText ?? pageText;
      const look = `${stretch(parts.button, state)} color: ${css(legible(ink, middle(parts.button, state, page), state === 3 ? 1.6 : 3.5))}; border-radius: 0;`;
      add(BUTTON + when, look + (state === 3 && parts.button.images > 3 ? ' opacity: 1;' : ''));
      if (state === 1 || state === 2) add(FLAT + when, look);
    });
    add('button.primary', 'font-weight: 600;');
  }

  // Text boxes. The lyrics keep the list's colors, because some skins have boxes too bright for a whole page of text.
  const editBack = parts.edit ? middle(parts.edit, 0, page) : colors.editBack;
  if (editBack) {
    const ink = css(legible(colors.edit ?? pageText, editBack, 4.5));
    add(INPUT, `${parts.edit ? stretch(parts.edit, 0) : `background: ${css(editBack)};`} color: ${ink}; border-radius: 0;`);
    add(INPUT + '::placeholder', `color: ${ink}; opacity: .7;`);
    if (parts.edit?.images > 3) add(INPUT + ':disabled', stretch(parts.edit, 3));
  }
  const comboPicture = parts.combo ?? parts.edit, comboBack = comboPicture ? middle(comboPicture, 0, page) : colors.comboBack ?? colors.editBack;
  if (parts.arrow && comboBack) {
    add('select', `${dropDown(comboPicture, parts.arrow, 0, css(comboBack))} color: ${css(legible(colors.combo ?? colors.edit ?? pageText, comboBack, 4.5))}; border-radius: 0;`);
    add('select option', `background: ${theme.surface}; color: ${theme.text};`);
  }

  // These strips alternate between off and on
  for (const [name, type] of [['check', 'checkbox'], ['radio', 'radio']]) {
    const part = parts[name];
    if (!part || part.images < 2) continue;
    const box = `input[type=${type}]`;
    add(box, `appearance: none; border: 0; border-radius: 0; padding: 0; width: ${part.width / part.scale}px; height: ${part.height / part.scale}px; vertical-align: -3px;`);
    ['', ':hover:enabled', ':active:enabled', ':disabled'].forEach((when, state) => ['', ':checked'].forEach((checked, on) => {
      const image = state * 2 + on < part.images ? state * 2 + on : on;
      add(box + checked + when, `background: ${address(cut(part, image))} center / 100% 100% no-repeat;`);
    }));
  }

  // The list
  if (parts.header) {
    add('#columns', stretch(parts.header, 0) + ' border-width: 0;');
    add('#columns button', `color: ${css(legible(colors.header ?? listText, middle(parts.header, 0, surface), 3.5))};`);
  }
  if (parts.selection) {
    const chosen = middle(parts.selection, 0, surface);
    const look = `${stretch(parts.selection, 0)} color: ${css(legible(colors.selection ?? listText, chosen, 3.5))};`;
    // One that can't be told from the other rows is of no use
    if (contrast(chosen, surface) >= 1.05) {
      add('.row.current', look + ' border-width: 0;');
      add('#optionsBody nav button[aria-selected=true]', look + ' border-radius: 0;');
    }
  }

  // Scroll bars
  const across = part => (part ? part.width / part.scale : 0), down = part => (part ? part.height / part.scale : 0);
  if (parts.scrollVerticalHandle) {
    const thickness = Math.round(Math.max(10, Math.min(18, Math.max(across(parts.scrollUp), across(parts.scrollVertical), across(parts.scrollVerticalHandle)))));
    add('::-webkit-scrollbar', `width: ${thickness}px; height: ${thickness}px; background: transparent;`);
    for (const [way, first, second] of [['vertical', 'scrollUp', 'scrollDown'], ['horizontal', 'scrollLeft', 'scrollRight']]) {
      const name = way === 'vertical' ? 'scrollVertical' : 'scrollHorizontal';
      if (parts[name]) add('::-webkit-scrollbar-track:' + way, stretch(parts[name], 0));
      if (parts[name + 'Handle']) {
        add('::-webkit-scrollbar-thumb:' + way, stretch(parts[name + 'Handle'], 0) + ' min-height: 24px; min-width: 24px;');
        add(`::-webkit-scrollbar-thumb:${way}:hover`, stretch(parts[name + 'Handle'], 1));
        add(`::-webkit-scrollbar-thumb:${way}:active`, stretch(parts[name + 'Handle'], 2));
      }
      for (const [arrow, which] of [[first, 'decrement'], [second, 'increment']]) {
        const part = parts[arrow], glyph = parts[arrow + 'Glyph'];
        if (!part && !glyph) continue;
        const length = Math.round(Math.min(24, (way === 'vertical' ? down : across)(part ?? glyph)));
        const [w, h] = way === 'vertical' ? [thickness, length] : [length, thickness];
        add(`::-webkit-scrollbar-button:single-button:${way}:${which}`, `display: block; width: ${w}px; height: ${h}px; background: ${address(stack(w, h, [part, 0], [glyph, 0, true]))} 0 0 / 100% 100% no-repeat;`);
      }
    }
    if (parts.scrollCorner) add('::-webkit-scrollbar-corner', stretch(parts.scrollCorner, 0));
  }

  if (parts.progressBack && parts.progressFront) {
    add('progress', 'appearance: none; height: 16px;');
    add('progress::-webkit-progress-bar', stretch(parts.progressBack, 0));
    add('progress::-webkit-progress-value', stretch(parts.progressFront, 0));
  }
  return rules.join('\n');
}

/** Whether a place in a style is inside url(...), where data addresses have semicolons too. */
function inAddress(body, at) {
  const start = body.lastIndexOf('url(', at);
  return start >= 0 && body.indexOf(')', start) > at;
}
