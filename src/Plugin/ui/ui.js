// Small building blocks: elements, menus, messages and questions.
import { on, call } from './host.js';
import { icon } from './icons.js';

export const $ = id => document.getElementById(id);

/** Makes an element. Properties starting with "on" are listeners, and text is never read as HTML. */
export function make(tag, properties = {}, ...children) {
  const element = document.createElement(tag);
  for (const [name, value] of Object.entries(properties)) {
    if (name.startsWith('on')) element.addEventListener(name.slice(2), value);
    else if (name.startsWith('aria-') || name === 'role' || name === 'for') element.setAttribute(name, value);
    else if (value !== undefined) element[name] = value;
  }
  element.append(...children.filter(child => child != null));
  return element;
}

// The built-in browser is drawn over this page, so it has to step aside for anything that could be under it
let covers = 0;
let onCover = () => {};
export function whenCovered(listener) { onCover = listener; }
function cover(change) {
  covers += change;
  onCover(covers > 0);
}

let openMenu = null;
export function closeMenu() { openMenu?.(); }

/** Items are { label, action, disabled, icon, picked }. */
export function showMenu(anchor, items) {
  const wasOpen = openMenu?.anchor === anchor;
  closeMenu();
  if (wasOpen) return;

  const list = make('div', { className: 'menuList', role: 'menu' }, ...items.map(item =>
    make('button', { role: 'menuitem', className: item.picked ? 'picked' : '', disabled: !!item.disabled, onclick: () => { closeMenu(); item.action(); } },
      item.icon ? icon(item.icon) : null, item.label)));
  document.body.append(list);
  cover(1);

  const place = anchor.getBoundingClientRect(), size = list.getBoundingClientRect();
  list.style.left = Math.max(4, Math.min(place.left, innerWidth - size.width - 4)) + 'px';
  list.style.top = (place.bottom + size.height + 6 > innerHeight ? Math.max(4, place.top - size.height - 3) : place.bottom + 3) + 'px';

  const outside = event => { if (!list.contains(event.target) && !anchor.contains(event.target)) closeMenu(); };
  const keys = event => {
    const buttons = [...list.querySelectorAll('button:enabled')];
    const at = buttons.indexOf(document.activeElement);
    if (event.key === 'ArrowDown') buttons[(at + 1) % buttons.length]?.focus();
    else if (event.key === 'ArrowUp') buttons.at(at <= 0 ? -1 : at - 1)?.focus();
    else if (event.key === 'Escape') { closeMenu(); anchor.focus(); }
    else return;
    event.preventDefault();
  };
  document.addEventListener('pointerdown', outside, true);
  document.addEventListener('keydown', keys, true);
  addEventListener('blur', closeMenu);
  openMenu = () => {
    openMenu = null;
    document.removeEventListener('pointerdown', outside, true);
    document.removeEventListener('keydown', keys, true);
    removeEventListener('blur', closeMenu);
    list.remove();
    cover(-1);
  };
  openMenu.anchor = anchor;
  list.querySelector('button:enabled')?.focus({ focusVisible: false });
}

export function openDialog(dialog) {
  closeMenu();
  cover(1);
  dialog.addEventListener('close', () => cover(-1), { once: true });
  dialog.showModal();
}

/** Asks a question. Gives the number of the chosen button, or -1 if it was closed. The first is the default. */
export function ask(text, ...buttons) {
  return new Promise(resolve => {
    let answer = -1;
    const dialog = make('dialog', { onclose: () => { dialog.remove(); resolve(answer); } },
      make('p', { textContent: text }),
      make('div', { className: 'buttons' }, ...buttons.map((label, i) =>
        make('button', { textContent: label, className: i === 0 ? 'primary' : '', onclick: () => { answer = i; dialog.close(); } }))));
    document.body.append(dialog);
    openDialog(dialog);
  });
}

let messageTimer;
/** Shows a passing message, with an optional button { label, action }. @returns a function that takes this message away */
export function say(text, { problem = false, button } = {}) {
  clearTimeout(messageTimer);
  const box = $('message');
  box.className = problem ? 'problem' : '';
  const words = make('span', { textContent: text });
  box.replaceChildren(words);
  if (button) box.append(make('button', { textContent: button.label, onclick: () => { box.hidden = true; button.action(); } }));
  if (problem || button) box.append(make('button', { textContent: 'Close', onclick: () => { box.hidden = true; } }));
  box.hidden = false;
  if (!problem) messageTimer = setTimeout(() => { box.hidden = true; }, button ? 60000 : 3500);
  return () => { if (words.isConnected) box.hidden = true; };
}

export const showProblem = error => say(error.message, { problem: true });

/** Runs an action and shows what went wrong, if anything. */
export function attempt(action) {
  return async (...parameters) => {
    try {
      return await action(...parameters);
    } catch (error) {
      showProblem(error);
    }
  };
}

const working = $('working');
let progressTimer;
let busy = false;

on('progress', ({ label, done, total }) => {
  if (!busy || !total) return;
  $('workingLabel').textContent = label + '…';
  $('workingBar').max = total;
  $('workingBar').value = done;
  $('workingCount').textContent = `${done.toLocaleString()} of ${total.toLocaleString()}`;
});
$('stop').addEventListener('click', () => { $('stop').disabled = true; call('cancel'); });
working.addEventListener('cancel', event => event.preventDefault());

/** Blocks the page while long work runs. Short work never shows the window. */
export async function whileWorking(label, canStop, work) {
  busy = true;
  $('workingLabel').textContent = label + '…';
  $('workingBar').removeAttribute('value');
  $('workingCount').textContent = '';
  $('stop').hidden = !canStop;
  $('stop').disabled = false;
  document.body.inert = true;
  progressTimer = setTimeout(() => { document.body.inert = false; openDialog(working); }, 250);
  try {
    return await work();
  } finally {
    clearTimeout(progressTimer);
    document.body.inert = false;
    busy = false;
    if (working.open) working.close();
  }
}
