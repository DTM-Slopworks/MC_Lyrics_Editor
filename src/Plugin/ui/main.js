// Brings the parts together: which track is open, whether it has changes, and saving it.
import { $, make, showMenu, ask, say, showProblem, attempt, whileWorking } from './ui.js';
import { call, on } from './host.js';
import { icon } from './icons.js';
import { TrackList, dragging } from './list.js';
import { applySkin } from './skin.js';
import { LyricsBox } from './editor.js';
import { Finder } from './finder.js';
import { showOptions, editSite, askForWord } from './options.js';

let settings, statusField, playlists = [];
let track = null;      // the open track, as Media Center has it
let dirty = false;
let loads = 0;
let findTimer;
let theme;
let undoable = null;  // the last change to the whole list, until the list is loaded again: { name, count, hideMessage }

const remember = values => { Object.assign(settings.interface, values); call('remember', { values }).catch(showProblem); };

const list = new TrackList({ select: id => select(id), remember });
let box, finder;

// Theme

function applyTheme(colors) {
  theme = colors;
  for (const [name, value] of Object.entries(theme))
    if (name !== 'dark') document.documentElement.style.setProperty('--' + name, value);
  document.documentElement.style.colorScheme = theme.dark ? 'dark' : 'light';
}
on('theme', ({ theme, skin }) => { applyTheme(theme); applySkin(skin, theme).catch(showProblem); });

// The open track

const inputs = () => [...$('fields').querySelectorAll('input')];

function currentEdit() {
  const edit = { id: track.id, lyrics: box.text, fixLineBreaks: box.fixLineBreaks, fields: {} };
  for (const input of inputs()) {
    if (input.dataset.custom) edit.fields[input.dataset.custom] = input.value;
    else edit[input.dataset.field] = input.value;
  }
  return edit;
}

function changed() {
  if (!track) return;
  const edit = currentEdit();
  dirty = edit.fixLineBreaks || edit.lyrics !== track.lyrics.replace(/\r\n?/g, '\n') ||
    ['artist', 'name', 'album'].some(field => edit[field] !== track[field]) ||
    Object.keys(edit.fields).some(field => edit.fields[field] !== track.fields[field]);
  // The plugin holds on to unsaved changes, so it can save them when Media Center closes this view
  call('unsaved', { edit: dirty ? edit : null });
  $('save').disabled = !dirty;
}

function showFields() {
  const rows = [['Name', 'name', settings.nameReadOnly], ['Artist', 'artist', settings.artistReadOnly], ['Album', 'album', settings.albumReadOnly]]
    .map(([label, field, readOnly]) => ({ label, readOnly, data: { field }, value: track?.[field] ?? '', copy: true }))
    .concat(settings.customFields.map(({ field, readOnly }) => ({ label: field, readOnly, data: { custom: field }, value: track?.fields[field] ?? '' })));
  $('fields').replaceChildren(...rows.flatMap((row, i) => {
    const input = make('input', { id: 'field' + i, value: row.value, readOnly: row.readOnly, disabled: !track, spellcheck: false, oninput: changed });
    input.addEventListener('keydown', event => { if (event.key === 'Enter') attempt(save)(); });
    input.addEventListener('mouseenter', () => { input.title = input.value; });
    Object.assign(input.dataset, row.data);
    const copy = row.copy ? make('button', { className: 'tool', 'aria-label': 'Copy ' + row.label.toLowerCase(), title: 'Copy the ' + row.label.toLowerCase(), disabled: !track, onclick: () => copyText(input.value) }, icon('copy', 16)) : null;
    return [make('label', { className: 'label', textContent: row.label, for: 'field' + i }), make('div', { className: 'field' }, input, copy)];
  }));
}

const copyText = attempt(async text => { if (text) { await call('writeClipboard', { text }); say('Copied.'); } });

function showRating(stars) {
  $('rating').replaceChildren(...[1, 2, 3, 4, 5].map(star => make('button', {
    textContent: star <= stars ? '★' : '☆', className: star <= stars ? 'on' : '', role: 'radio', 'aria-checked': star === stars, 'aria-label': `${star} of 5`, disabled: !track,
    title: star === stars ? 'Remove the rating' : '',
    onclick: attempt(async () => {
      const id = track.id, value = star === stars ? 0 : star;
      await call('rate', { track: id, stars: value });
      if (track?.id === id) { track.rating = value; showRating(value); }
    })
  })));
}

function showUpdatedOn(date) {
  $('updatedOn').hidden = date === undefined || !track;
  $('updatedOn').textContent = 'Lyrics updated: ' + (date || 'never');
}

function showTrack(opened) {
  track = opened;
  dirty = false;
  clearTimeout(findTimer);
  finder.trackChanged();
  box.open(track?.lyrics ?? '', !!track, track?.unusualLineBreaks);
  showFields();
  showRating(track?.rating ?? 0);
  showUpdatedOn(track?.updatedOn);
  updateButtons();
  if (track && !track.lyrics && track.name && settings.findAutomatically)
    findTimer = setTimeout(attempt(() => finder.find()), 700);
}

function updateButtons() {
  const position = list.position, last = list.view.length - 1;
  $('save').disabled = !dirty;
  for (const id of ['reload', 'preview', 'find', 'copyBoth']) $(id).disabled = !track;
  for (const id of ['previous', 'previousMenu']) $(id).disabled = !track || position === 0 || last < 0;
  // From a track that the filter has hidden, Next goes to the first one shown
  for (const id of ['next', 'nextMenu']) $(id).disabled = !track || position === last;
  $('searchSite').disabled = $('site').disabled = !track || !settings.sites.length;
  $('listActions').disabled = !list.view.length;
  const count = list.all.size, shown = list.view.length;
  $('count').textContent = (shown === count ? '' : `${shown.toLocaleString()} of `) + `${count.toLocaleString()} ${count === 1 ? 'track' : 'tracks'}`;
}

/** @returns whether the track was saved completely */
async function save() {
  if (!track || !dirty) return true;
  const edit = currentEdit();
  const result = await call('save', { edit });
  afterSave(edit, result);
  return !result.problem;
}

function afterSave(edit, result) {
  list.updateRows([result.row]);
  if (track?.id === edit.id) {
    // Anything typed while it was being saved still counts as a change
    track = { ...track, lyrics: edit.lyrics, artist: edit.artist, name: edit.name, album: edit.album, fields: { ...edit.fields }, updatedOn: result.updatedOn };
    if (edit.fixLineBreaks) box.fixLineBreaks = box.unusualLineBreaks = false;
    if (result.problem) {
      // Media Center has the last word on what is saved
      call('open', { track: edit.id }).then(saved => { if (track?.id === saved.id) { track = saved; changed(); } }).catch(showProblem);
    }
    showUpdatedOn(result.updatedOn);
    changed();
  }
  if (result.problem) say(result.problem, { problem: true });
}

// The plugin saved by itself, because this view was hidden
on('saved', ({ edit, result }) => afterSave(edit, result));
on('discarded', ({ id }) => { if (track?.id === id) attempt(async () => showTrack(await call('open', { track: id })))(); });

/** Deals with unsaved changes before something else is opened. @returns whether to go on */
async function leaveTrack(discard = false) {
  if (!track || !dirty) return true;
  let answer = 0;
  if (!discard && settings.askBeforeSaving) answer = await ask(`Save the changes to "${track.name}"?`, 'Save', "Don't save", 'Cancel');
  if (answer === 0 && !discard) return save();
  if (answer !== 1 && !discard) return false;
  await call('unsaved', { edit: null });
  dirty = false;
  return true;
}

// Clicks can come faster than tracks open, so they wait for each other
let opening = Promise.resolve();
function select(id, { discard = false } = {}) {
  opening = opening.then(attempt(async () => {
    if (id === track?.id && !discard) return;
    if (id === undefined || !await leaveTrack(discard)) return;
    list.setCurrent(id);
    showTrack(await call('open', { track: id }));
  }));
  return opening;
}

const step = (by, options) => select(list.view[list.position + by], options);

// Playlists

function showPlaylists() {
  $('playlist').replaceChildren(make('option', { value: -1, textContent: 'Playing Now' }),
    ...playlists.map((name, i) => ({ name, i })).sort((a, b) => a.name.localeCompare(b.name)).map(({ name, i }) => make('option', { value: i, textContent: name })));
}

/** Loads the chosen playlist. @param keep whether to open the same track again */
async function load({ keep = false } = {}) {
  const number = ++loads, before = keep ? track?.id : undefined;
  // The plugin forgets how to undo it too
  undoable?.hideMessage();
  undoable = null;
  const rows = await whileWorking('Loading tracks', false, () => call('load', { playlist: +$('playlist').value }));
  if (!rows || number !== loads) return;
  list.setRows(rows);
  showTrack(null);
  const id = list.view.includes(before) ? before : list.view[0];
  if (id !== undefined) await select(id);
}

let shownPlaylist = '-1';
$('playlist').addEventListener('change', attempt(async () => {
  if (!await leaveTrack()) { $('playlist').value = shownPlaylist; return; }
  shownPlaylist = $('playlist').value;
  remember({ playlist: shownPlaylist === '-1' ? 'Playing Now' : playlists[+shownPlaylist] });
  await load();
}));

const nameOfShown = () => shownPlaylist === '-1' ? 'Playing Now' : playlists[+shownPlaylist];
function choosePlaylist(name) {
  const at = playlists.indexOf(name);
  shownPlaylist = String(at);
  $('playlist').value = shownPlaylist;
}

$('refresh').addEventListener('click', attempt(async () => {
  if (!await leaveTrack()) return;
  const name = nameOfShown();
  playlists = await call('playlists');
  showPlaylists();
  choosePlaylist(name);
  await load({ keep: true });
}));

for (const [id, event] of [['filter', 'input'], ['show', 'change']])
  $(id).addEventListener(event, () => { list.refresh(); updateButtons(); });

// The whole list

const ACTIONS = {
  autoCorrect: ['Correct the lyrics of', 'Correct', 'Auto correct all'],
  instrumental: ['Replace the lyrics of', 'Replace', 'Set all'],
  clear: ['Clear the lyrics of', 'Clear', 'Clear all lyrics'],
  purgeStatus: ['Remove the update date from', 'Remove'],
  findMissing: ['Look up lyrics for', 'Look up', 'Find missing lyrics']
};

const trackCount = count => count === 1 ? '1 track' : `${count.toLocaleString()} tracks`;

async function wholeList(action) {
  if (!await leaveTrack()) return;
  let tracks = [...list.view];
  if (action === 'findMissing') tracks = tracks.filter(id => !list.all.get(id).hasLyrics);
  if (!tracks.length) return say(action === 'findMissing' ? 'Every track here already has lyrics.' : 'There are no tracks here.');

  const [question, button, name] = ACTIONS[action];
  const extra = {
    instrumental: ` with "${settings.instrumental}"`,
    findMissing: ' that has none?\n\nEach one\'s artist, name, album and length are sent to lrclib.net. Lyrics are saved only when the recording matches'
  }[action] ?? '';
  const many = trackCount(tracks.length);
  const text = action === 'findMissing' ? `${question} ${many}${tracks.length === 1 ? extra : extra.replace('has', 'have')}.` : `${question} ${many}${extra}?`;
  if (await ask(text, button, 'Cancel') !== 0) return;

  const result = await whileWorking(button, true, () => action === 'findMissing' ? call('findMissing', { tracks }) : call('batch', { action, tracks }));
  // An action that changed nothing leaves the one before it to be undone
  if (action === 'purgeStatus') undoable = null;
  else if (result.changed) undoable = { name, count: result.changed, hideMessage: () => {} };
  await afterBatch(result, action !== 'purgeStatus' && result.changed > 0);
}

async function undoAll() {
  if (!await leaveTrack()) return;
  undoable = null;
  await afterBatch(await whileWorking('Putting lyrics back', false, () => call('undoBatch')), false);
}

/** The menu can be used long after the change, when it's easy to forget what it was, so it asks. */
async function askToUndoAll() {
  const text = `Undo "${undoable.name}" for ${trackCount(undoable.count)}?\n\nTracks whose lyrics were changed again since then are left as they are.`;
  if (await ask(text, 'Undo all', 'Cancel') === 0) await undoAll();
}

async function afterBatch(result, canUndo) {
  list.updateRows(result.rows);
  if (track) showTrack(await call('open', { track: track.id }));
  const parts = [`${result.changed.toLocaleString()} changed`, `${result.unchanged.toLocaleString()} left as they were`];
  if (result.failed) parts.push(`${result.failed.toLocaleString()} failed`);
  const text = (result.cancelled ? 'Stopped. ' : '') + parts.join(', ') + '.' + (result.problem ? ' ' + result.problem : '');
  const hideMessage = say(text, {
    problem: result.failed > 0,
    button: canUndo ? { label: 'Undo all', action: attempt(undoAll) } : undefined
  });
  if (canUndo && undoable) undoable.hideMessage = hideMessage;
}

$('listActions').addEventListener('click', () => showMenu($('listActions'), [
  { label: 'Auto correct all…', action: attempt(() => wholeList('autoCorrect')) },
  { label: 'Find missing lyrics…', action: attempt(() => wholeList('findMissing')) },
  { label: `Set all to "${settings.instrumental}"…`, action: attempt(() => wholeList('instrumental')) },
  { label: 'Clear all lyrics…', action: attempt(() => wholeList('clear')) },
  { label: undoable ? `Undo all (${trackCount(undoable.count)})…` : 'Undo all…', disabled: !undoable, action: attempt(askToUndoAll) }
]));

// Buttons

$('previous').prepend(icon('previous', 16));
$('next').append(icon('next', 16));
$('options').append(icon('options'));

$('save').addEventListener('click', attempt(save));
$('reload').addEventListener('click', attempt(async () => {
  const saved = await call('open', { track: track.id });
  if (saved.id !== track?.id) return;
  box.replaceAll(saved.lyrics);
  box.fixLineBreaks = false;
  changed();
}));
$('next').addEventListener('click', () => step(1));
$('previous').addEventListener('click', () => step(-1));
$('nextMenu').addEventListener('click', () => showMenu($('nextMenu'), [
  { label: 'Next without saving', action: () => step(1, { discard: true }) },
  { label: 'Next without lyrics', disabled: nextWithout() === undefined, action: () => select(nextWithout()) }]));
$('previousMenu').addEventListener('click', () => showMenu($('previousMenu'), [{ label: 'Previous without saving', action: () => step(-1, { discard: true }) }]));
const nextWithout = () => list.view.slice(list.position + 1).find(id => !list.all.get(id).hasLyrics);

$('preview').addEventListener('click', attempt(async () => { $('return').disabled = !await call('preview', { track: track.id }); }));
$('return').addEventListener('click', attempt(async () => { $('return').disabled = true; $('return').disabled = !await call('return'); }));

$('copyBoth').addEventListener('click', () => { const { artist, name } = currentEdit(); copyText([artist, name].filter(Boolean).join(' - ')); });
$('find').addEventListener('click', attempt(() => finder.find()));
$('site').addEventListener('change', () => remember({ site: $('site').value }));
$('searchSite').addEventListener('click', attempt(() => finder.openSite($('site').value)));
$('addSite').addEventListener('click', attempt(() => addSite()));

async function addSite(address) {
  const site = await editSite(null, settings.sites, address);
  if (!site) return;
  settings = await call('saveSettings', { settings: { ...settings, sites: [...settings.sites, site] } });
  remember({ site: site.name });
  showSites();
  updateButtons();
}

function showSites() {
  $('site').replaceChildren(...settings.sites.map(({ name }) => make('option', { textContent: name, selected: name === settings.interface.site })));
  if (!settings.sites.length) $('site').append(make('option', { textContent: 'No sites yet' }));
}

$('options').addEventListener('click', attempt(async () => {
  const before = settings;
  const saved = await showOptions({ settings, statusField, page: settings.interface.optionsPage, remember, purge: () => wholeList('purgeStatus') });
  statusField = (await call('fields')).includes('LTEStatus');
  if (!saved) return;
  settings = { ...saved, interface: before.interface };
  const reload = ['hideImages', 'hideVideo', 'hideUpdated', 'saveStatus'].some(key => settings[key] !== before[key]);
  await save();
  applySettings();
  if (settings.skinPictures !== before.skinPictures) await applySkin(await call('skin'), theme).catch(showProblem);
  if (reload) await load({ keep: true });
  else if (track) {
    // Custom fields may have changed, so read the track again, keeping what is being typed
    const text = box.text, typed = dirty;
    showTrack(await call('open', { track: track.id }));
    if (typed) box.replaceAll(text);
  }
}));

function applySettings() {
  list.tooltips = settings.showTooltips;
  list.colors = settings.useColors ? { has: settings.hasLyricsColor, none: settings.noLyricsColor, updated: settings.updatedLyricsColor } : null;
  list.draw();
  const legend = [['Has lyrics', settings.hasLyricsColor, 'dot has colored'], ['No lyrics', settings.noLyricsColor, 'dot colored']];
  if (settings.saveStatus && statusField && !settings.hideUpdated) legend.push(['Edited in Lyrics Editor', settings.updatedLyricsColor, 'dot has colored']);
  $('legend').hidden = !(settings.useColors && settings.showLegend);
  $('legend').replaceChildren(...legend.map(([label, color, className]) => {
    const dot = make('span', { className });
    dot.style.color = color;
    return make('span', {}, dot, label);
  }));
  showSites();
  box.updateButtons();
}

dragging($('listSplitter'), x => {
  const width = Math.round(Math.max(180, Math.min(innerWidth * .5, x - $('listPane').getBoundingClientRect().left)));
  $('listPane').style.width = width + 'px';
}, () => remember({ listWidth: $('listPane').offsetWidth }));

document.addEventListener('keydown', event => {
  if (event.ctrlKey && !event.altKey && event.key.toLowerCase() === 's') {
    event.preventDefault();
    attempt(save)();
  }
});

async function alwaysCapitalize(selected) {
  const word = await askForWord(selected);
  if (!word) return;
  settings = await call('saveSettings', { settings: { ...settings, alwaysCapitalize: [...settings.alwaysCapitalize.filter(other => other.toLowerCase() !== word.toLowerCase()), word] } });
  say(`"${word}" was added.`);
}
on('alwaysCapitalize', attempt(alwaysCapitalize));
on('problem', text => say(text, { problem: true }));

// Start

attempt(async () => {
  const start = await call('start');
  ({ settings, statusField, playlists } = start);
  settings.interface ??= {};
  applyTheme(start.theme);
  await applySkin(start.skin, start.theme).catch(showProblem);

  box = new LyricsBox({ changed, remember, settings: () => settings, wholeList, alwaysCapitalize });
  box.last = settings.interface.tools ?? {};
  finder = new Finder({ track: () => ({ ...currentEdit(), duration: track.duration }), useLyrics: text => box.replaceAll(text), settings: () => settings, addSite: attempt(addSite) });

  if (settings.interface.list) list.setLook(settings.interface.list);
  if (settings.interface.listWidth) $('listPane').style.width = settings.interface.listWidth + 'px';
  $('return').disabled = !start.previewing;
  $('options').title = `Options (Lyrics Editor ${start.version})`;
  applySettings();
  showPlaylists();
  choosePlaylist(settings.rememberPlaylist ? settings.interface.playlist : 'Playing Now');
  showTrack(null);
  await load();
})();
