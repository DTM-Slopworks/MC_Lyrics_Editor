// The Options window and the window for adding a lyrics site.
import { $, make, ask, openDialog, say, attempt } from './ui.js';
import { call } from './host.js';

const group = (title, ...children) => make('fieldset', {}, make('legend', { textContent: title }), ...children);
const hint = text => make('p', { className: 'hint', textContent: text });

/** Edits a copy of the settings, and gives the saved settings, or null if it was cancelled. */
export async function showOptions({ settings, statusField, page, remember, purge }) {
  const draft = structuredClone(settings);
  const [fields, languages] = await Promise.all([call('fields'), call('spellingLanguages')]);
  let hasStatusField = statusField;

  // Controls write straight into the draft
  const disableWith = (box, controls) => {
    const update = () => controls.forEach(control => control.querySelectorAll('input, select, button').forEach(input => { input.disabled = !box.checked; }));
    box.addEventListener('change', update);
    update();
  };
  const check = (key, label, className = 'option', holder = draft) => make('label', { className },
    make('input', { type: 'checkbox', checked: holder[key], onchange: event => { holder[key] = event.target.checked; } }), label);
  const pick = (key, options) => options.map(([value, label]) => make('label', { className: 'option sub' },
    make('input', { type: 'radio', name: key, checked: draft[key] === value, onchange: () => { draft[key] = value; } }), label));
  const row = (label, control) => make('label', { className: 'option inline' }, make('span', { textContent: label }), control);
  const withChoices = (key, label, choices) => {
    const box = check(key, label), radios = pick(...choices);
    disableWith(box.querySelector('input'), radios);
    return [box, ...radios];
  };
  const area = (key, label, rows) => make('textarea', { rows, value: draft[key], spellcheck: false, 'aria-label': label, oninput: event => { draft[key] = event.target.value.replace(/\n/g, '\r\n'); } });

  const pages = {
    'Auto correct': () => [
      hint('What Auto correct does, in this order. It works on one track or on the whole list.'),
      group('Characters', check('fixLineBreaks', 'Fix line breaks'), check('fixQuotes', 'Turn curly quotes into straight ones')),
      group('Spacing', ...withChoices('cleanSpacing', 'Clean up spacing', ['spacingMethod', [['removeSpacingKeepStanzas', 'Remove extra spacing, keep stanzas'], ['removeAllSpacing', 'Remove all extra spacing']]])),
      group('Capitals', ...withChoices('fixCapitalization', 'Fix capitals', ['capitalizationMethod', [['sentenceCase', 'Sentence case'], ['titleCase', 'Title Case'], ['upperCase', 'ALL CAPITALIZED'], ['lowerCase', 'all lowercase']]])),
      group('Indent', ...withChoices('changeIndentation', 'Change the indent', ['indentationMethod', [['indent', 'Increase it'], ['outdent', 'Decrease it']]])),
      group('Other', check('addHeader', 'Add the header'), check('addFooter', 'Add the footer'), check('stripBrackets', 'Remove text in brackets'), check('checkSpelling', 'Check the spelling (one track at a time only)'))],

    'Tools': () => {
      const words = make('textarea', { rows: 6, value: draft.alwaysCapitalize.join('\n'), spellcheck: false, 'aria-label': 'Words to always capitalize', oninput: () => { draft.alwaysCapitalize = words.value.split('\n'); } });
      const file = make('input', { type: 'file', accept: '.txt,text/plain', hidden: true, onchange: attempt(async () => {
        const added = (await file.files[0].text()).split(/\r?\n/).filter(word => word.trim());
        draft.alwaysCapitalize = [...new Set([...draft.alwaysCapitalize, ...added])].filter(word => word.trim()).sort();
        words.value = draft.alwaysCapitalize.join('\n');
        file.value = '';
      }) });
      return [
        group('Words to always write this way', hint('One on each line. Sentence case uses them. It already knows common names, so add only the ones it gets wrong.'), words, file, make('button', { type: 'button', textContent: 'Import from a text file…', onclick: () => file.click() })),
        group('Header', area('header', 'Header', 2)),
        group('Footer', area('footer', 'Footer', 2)),
        group('Brackets to remove', check('stripSquare', '[ square ]'), check('stripCurly', '{ curly }'), check('stripRound', '( round )'), hint('Auto correct removes these. The Brackets button has a menu of its own. The times in synced lyrics are kept.')),
        group('Other',
          row('Instrumental text', make('input', { value: draft.instrumental, oninput: event => { draft.instrumental = event.target.value; } })),
          row('Indent size', make('input', { type: 'number', min: 1, max: 20, value: draft.indentSize, oninput: event => { draft.indentSize = Math.round(event.target.valueAsNumber) || 1; } })),
          row('Spelling language', make('select', { onchange: event => { draft.spellingLanguage = event.target.value; } },
            make('option', { value: '', textContent: 'Same as Windows' }),
            ...languages.map(language => make('option', { value: language, textContent: languageName(language), selected: language === draft.spellingLanguage })))),
          hint('To add a language, install it in Windows Settings.'))];
    },

    'Finding lyrics': () => {
      const sites = make('div', { className: 'sites' });
      const drawSites = () => {
        sites.replaceChildren(...draft.sites.map(site => make('div', {},
          make('span', { textContent: site.name, title: site.url }),
          make('button', { type: 'button', textContent: 'Edit', onclick: async () => { const edited = await editSite(site, draft.sites); if (edited) { Object.assign(site, edited); drawSites(); } } }),
          make('button', { type: 'button', textContent: 'Delete', onclick: () => { draft.sites = draft.sites.filter(other => other !== site); drawSites(); } }))));
        if (!draft.sites.length) sites.append(make('div', { className: 'muted', textContent: 'No sites yet' }));
      };
      drawSites();
      return [
        group('LRCLIB', hint('A free lyrics database. When you look a track up, its artist, name, album and length are sent to lrclib.net.'),
          check('findAutomatically', 'Look up tracks without lyrics as soon as I open them'),
          check('preferSynced', 'Prefer lyrics with a time on each line, when there are any')),
        group('Lyrics sites', sites,
          make('button', { type: 'button', textContent: 'Add a site…', onclick: async () => { const site = await editSite(null, draft.sites); if (site) { draft.sites.push(site); drawSites(); } } }),
          check('useBuiltInBrowser', 'Open sites here, beside the lyrics')) ];
    },

    'Colors and status': () => {
      const color = (key, label) => row(label, make('input', { type: 'color', value: draft[key], oninput: event => { draft[key] = event.target.value; } }));
      const use = check('useColors', 'Color the circles in the track list');
      const colors = [color('hasLyricsColor', 'Has lyrics'), color('noLyricsColor', 'No lyrics'), color('updatedLyricsColor', 'Edited in Lyrics Editor'),
        hint('The last color needs “Record when I update lyrics”, below.'), check('showLegend', 'Show what the colors mean')];
      disableWith(use.querySelector('input'), colors);
      const create = make('button', { type: 'button', textContent: hasStatusField ? 'The field exists' : 'Create the field', disabled: hasStatusField, onclick: attempt(async () => {
        hasStatusField = await call('createStatusField');
        create.disabled = hasStatusField;
        if (hasStatusField) create.textContent = 'The field exists';
      }) });
      return [
        group('Look', ...[[true, 'Use skin assets'], [false, 'Use skin colors']].map(([value, label]) => make('label', { className: 'option' },
          make('input', { type: 'radio', name: 'skinPictures', checked: draft.skinPictures === value, onchange: () => { draft.skinPictures = value; } }), label)),
          hint('Missing assets fall back to skin colors.')),
        group('Track list', use, ...colors),
        group('Update status', check('saveStatus', 'Record when I update lyrics'),
          hint('The date is kept in a Media Center field called LTEStatus, which has to exist first.'),
          make('div', { className: 'line' }, create, make('button', { type: 'button', textContent: 'Remove all dates from this list…', onclick: attempt(purge) })))];
    },

    'Fields and files': () => {
      while (draft.customFields.length < 6) draft.customFields.push({ field: '', readOnly: false });
      return [
        group('Your own fields', hint('Up to six more Media Center fields to show beside the lyrics.'), ...draft.customFields.map((custom, i) => make('div', { className: 'option inline' },
          make('select', { 'aria-label': 'Field ' + (i + 1), style: 'flex: 0 1 240px', onchange: event => { custom.field = event.target.value; } },
            make('option', { value: '', textContent: '(none)' }),
            ...[...new Set([...fields, custom.field])].filter(Boolean).map(field => make('option', { value: field, textContent: field, selected: field === custom.field }))),
          check('readOnly', 'Read only', '', custom)))),
        group('Read only', check('artistReadOnly', 'Artist'), check('nameReadOnly', 'Name'), check('albumReadOnly', 'Album')),
        group('Leave out of the track list', check('hideImages', 'Images'), check('hideVideo', 'Videos'), check('hideUpdated', 'Tracks I have already updated (needs the update status)')),
        group('Other', check('askBeforeSaving', 'Ask before saving when I change track'), check('rememberPlaylist', 'Open the last playlist when Media Center starts'), check('showTooltips', 'Show file details when pointing at a track'))];
    }
  };

  return new Promise(resolve => {
    let saved = null;
    const body = make('div', { id: 'optionsPage', role: 'tabpanel', tabIndex: -1 });
    const nav = make('nav', { role: 'tablist', 'aria-label': 'Options', 'aria-orientation': 'vertical' });
    const show = name => {
      for (const tab of nav.children) tab.setAttribute('aria-selected', tab.textContent === name);
      body.replaceChildren(...pages[name]());
      body.scrollTop = 0;
      remember({ optionsPage: name });
    };
    nav.append(...Object.keys(pages).map(name => make('button', { type: 'button', role: 'tab', textContent: name, onclick: () => show(name) })));

    const dialog = make('dialog', { id: 'optionsDialog', 'aria-label': 'Options', onclose: () => { dialog.remove(); resolve(saved); } },
      make('form', { onsubmit: attempt(async event => { event.preventDefault(); saved = await call('saveSettings', { settings: draft }); dialog.close(); }) },
        make('div', { id: 'optionsBody' }, nav, body),
        make('div', { className: 'buttons' }, make('button', { className: 'primary', textContent: 'OK' }), make('button', { type: 'button', textContent: 'Cancel', onclick: () => dialog.close() }))));
    document.body.append(dialog);
    show(pages[page] ? page : 'Auto correct');
    openDialog(dialog);
  });
}

function languageName(code) {
  try {
    return new Intl.DisplayNames(undefined, { type: 'language' }).of(code);
  } catch {
    return code;
  }
}

/** Adds a site, or edits one. Gives { name, url, removeSpaces }, or null. */
export function editSite(site, sites, address = '') {
  return new Promise(resolve => {
    let result = null;
    const name = make('input', { className: 'wide', value: site?.name ?? '', required: true, spellcheck: false });
    const url = make('input', { className: 'wide', value: site?.url ?? address, required: true, spellcheck: false });
    const spaces = make('input', { type: 'checkbox', checked: site?.removeSpaces ?? false });
    const insert = field => make('button', { type: 'button', textContent: field, onclick: () => { url.focus(); url.setRangeText(`[${field}]`, url.selectionStart, url.selectionEnd, 'end'); } });
    const dialog = make('dialog', { 'aria-label': 'Lyrics site', onclose: () => { dialog.remove(); resolve(result); } },
      make('form', { onsubmit: event => {
        event.preventDefault();
        const taken = sites.some(other => other !== site && other.name.toLowerCase() === name.value.trim().toLowerCase());
        name.setCustomValidity(taken ? 'Another site already has this name.' : '');
        if (!name.reportValidity()) return;
        const typed = url.value.trim();
        result = { name: name.value.trim(), url: /^https?:\/\//i.test(typed) ? typed : 'https://' + typed, removeSpaces: spaces.checked };
        dialog.close();
      } },
        make('h2', { textContent: site ? 'Edit lyrics site' : 'Add a lyrics site' }),
        make('p', { className: 'hint', textContent: 'Search for a song on the site, then copy the address of the results here. Select the part of the address that is the artist and press Artist, then do the same for the name.' }),
        make('label', { className: 'label' }, 'Name', name),
        make('label', { className: 'label' }, 'Address', url),
        make('div', { className: 'line' }, insert('Artist'), insert('Name'), insert('Album')),
        make('label', { className: 'option' }, spaces, 'Remove spaces from the artist, name and album'),
        make('div', { className: 'buttons' }, make('button', { className: 'primary', textContent: 'OK' }), make('button', { type: 'button', textContent: 'Cancel', onclick: () => dialog.close() }))));
    name.addEventListener('input', () => name.setCustomValidity(''));
    document.body.append(dialog);
    openDialog(dialog);
  });
}

/** Lets the user adjust a word before it is always written that way. Gives the word, or null. */
export async function askForWord(word) {
  const input = make('input', { className: 'wide', value: word, spellcheck: false, 'aria-label': 'Word' });
  return new Promise(resolve => {
    let result = null;
    const dialog = make('dialog', { 'aria-label': 'Always capitalize', onclose: () => { dialog.remove(); resolve(result); } },
      make('form', { onsubmit: event => { event.preventDefault(); result = input.value.trim() || null; dialog.close(); } },
        make('p', { textContent: 'Sentence case will always write this exactly as it is here:' }), input,
        make('div', { className: 'buttons' }, make('button', { className: 'primary', textContent: 'Add' }), make('button', { type: 'button', textContent: 'Cancel', onclick: () => dialog.close() }))));
    document.body.append(dialog);
    openDialog(dialog);
  });
}
