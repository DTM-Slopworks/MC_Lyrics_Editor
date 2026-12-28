// The lyrics box, its tools and the spelling check.
import { $, make, showMenu, say, attempt } from './ui.js';
import { call } from './host.js';

// [name of the tool in TextTools.cs, label]
const CASES = [['sentenceCase', 'Sentence case'], ['titleCase', 'Title Case'], ['upperCase', 'ALL CAPITALIZED'], ['lowerCase', 'all lowercase']];
const SPACING = [['removeSpacingKeepStanzas', 'Remove extra spacing, keep stanzas'], ['removeAllSpacing', 'Remove all extra spacing']];
const ENDS = [['header', 'Insert header'], ['footer', 'Insert footer'], ['headerFooter', 'Insert header and footer']];
const WHOLE_TEXT = new Set(['autoCorrect', 'header', 'footer', 'headerFooter', 'instrumental']);
const WHOLE_LINES = new Set(['indent', 'outdent', 'removeAllSpacing', 'removeSpacingKeepStanzas', 'stripBrackets']);

export class LyricsBox {
  /** @param events { changed(), remember(values), settings(), wholeList(action), alwaysCapitalize(word) } */
  constructor(events) {
    this.events = events;
    this.last = {};
    this.unusualLineBreaks = false;
    this.fixLineBreaks = false;
    this.open('', false);

    const edit = (label, title, action) => make('button', { textContent: label, title, onclick: attempt(action) });
    this.undoButton = edit('Undo', 'Ctrl+Z', () => this.command('undo'));
    this.redoButton = edit('Redo', 'Ctrl+Y', () => this.command('redo'));
    this.cutButton = edit('Cut', 'Ctrl+X', async () => { await this.copy(); this.replaceSelection(''); });
    this.copyButton = edit('Copy', 'Ctrl+C', () => this.copy());
    this.wordButton = edit('Always capitalize…', 'Always write the selected words this way in Sentence case', () => this.events.alwaysCapitalize(this.selected.trim()));
    $('editTools').append(this.undoButton, this.redoButton, this.cutButton, this.copyButton,
      edit('Paste', 'Ctrl+V', async () => this.replaceSelection(await call('readClipboard') ?? '')),
      edit('Select all', 'Ctrl+A', () => { this.area.focus(); this.area.select(); }),
      edit('Clear', 'Clear the selected text, or all of it', () => { if (!this.selected) this.area.select(); this.replaceSelection(''); }),
      this.wordButton);

    const tool = (name, label, title) => make('button', { textContent: label, title, onclick: attempt(() => this.apply(name)) });
    this.bracketsButton = tool('stripBrackets', 'Brackets', 'Remove text in brackets. Options sets which kinds.');
    $('lyricTools').append(
      tool('autoCorrect', 'Auto correct', 'Run the tools chosen in Options'),
      this.choice('case', 'Capitals', CASES),
      this.choice('spacing', 'Spacing', SPACING),
      this.choice('instrumental', 'Instrumental', () => {
        const text = this.events.settings().instrumental;
        return [['instrumental', `Set this track to "${text}"`], ['all', `Set the whole list to "${text}"…`, () => this.events.wholeList('instrumental')]];
      }),
      this.choice('ends', 'Header / footer', ENDS),
      tool('fixQuotes', 'Quotes', 'Turn curly quotes into straight ones'),
      tool('fixLineBreaks', 'Line breaks', 'Make every line break the kind Windows uses'),
      this.bracketsButton,
      tool('removeTimestamps', 'Timestamps', 'Remove the times from synced lyrics'),
      tool('indent', 'Indent +', 'Indent the selected lines, or all of them'),
      tool('outdent', 'Indent −', 'Remove one indent from the selected lines, or all of them'),
      make('button', { textContent: 'Spelling', title: 'Check the spelling', onclick: attempt(() => this.checkSpelling()) }));
    document.addEventListener('selectionchange', () => this.updateButtons());
    this.updateButtons();
  }

  /** A button that repeats the last choice made from the menu beside it. Its menu opens if there was none. */
  choice(key, label, options) {
    const items = () => typeof options === 'function' ? options() : options;
    const run = attempt(([name, , action]) => {
      this.last[key] = name;
      this.events.remember({ tools: this.last });
      return action ? action() : this.apply(name);
    });
    const open = () => showMenu(menu, items().map(item => ({ label: item[1], action: () => run(item) })));
    const menu = make('button', { className: 'menu', 'aria-label': label + ' choices', 'aria-haspopup': 'menu', onclick: open });
    const lastItem = () => items().find(item => item[0] === this.last[key]);
    const main = make('button', { textContent: label, onclick: () => { const item = lastItem(); if (item) run(item); else open(); } });
    main.addEventListener('mouseenter', () => { main.title = lastItem()?.[1] ?? 'Choose what to do'; });
    return make('span', { className: 'split' }, main, menu);
  }

  /** Shows a track's lyrics. A new box each time keeps Undo from reaching into the track before. */
  open(text, enabled, unusualLineBreaks = false) {
    this.area = make('textarea', {
      id: 'lyrics', value: text.replace(/\r\n?/g, '\n'), disabled: !enabled, spellcheck: true, 'aria-label': 'Lyrics',
      placeholder: enabled ? 'No lyrics yet. Type or paste them, or use Find lyrics.' : '',
      oninput: () => { this.updateButtons(); this.events.changed(); }
    });
    $('textHolder').replaceChildren(this.area);
    this.unusualLineBreaks = unusualLineBreaks;
    this.fixLineBreaks = false;
    this.closeSpelling();
    for (const button of document.querySelectorAll('.tools button')) button.disabled = !enabled;
    if (this.undoButton) this.updateButtons();
  }

  get text() { return this.area.value; }
  get selected() { return this.area.value.slice(this.area.selectionStart, this.area.selectionEnd); }

  updateButtons() {
    const enabled = !this.area.disabled, selected = enabled && this.area.selectionStart !== this.area.selectionEnd;
    this.undoButton.disabled = !enabled || !document.queryCommandEnabled('undo');
    this.redoButton.disabled = !enabled || !document.queryCommandEnabled('redo');
    this.cutButton.disabled = this.copyButton.disabled = this.wordButton.disabled = !selected;
    const { stripSquare, stripCurly, stripRound } = this.events.settings();
    this.bracketsButton.disabled = !enabled || !(stripSquare || stripCurly || stripRound);
  }

  command(name) {
    this.area.focus();
    document.execCommand(name);
  }

  copy() { return call('writeClipboard', { text: this.selected.replace(/\n/g, '\r\n') }); }

  /** Goes through the browser's own editing, so that Undo covers it. */
  replaceSelection(text) {
    this.area.focus();
    text = text.replace(/\r\n?/g, '\n');
    if (text === this.selected) return;
    if (text) document.execCommand('insertText', false, text);
    else document.execCommand('delete');
  }

  replaceRange(start, end, text) {
    this.area.focus();
    this.area.setSelectionRange(start, end);
    this.replaceSelection(text);
  }

  replaceAll(text) {
    const scroll = this.area.scrollTop;
    this.replaceRange(0, this.text.length, text);
    this.area.setSelectionRange(0, 0);
    this.area.scrollTop = scroll;
  }

  async apply(tool) {
    if (tool === 'fixLineBreaks') {
      // This box shows every kind of line break alike, so the change happens on saving
      if (!this.unusualLineBreaks) return say('The line breaks are already fine.');
      this.fixLineBreaks = true;
      this.events.changed();
      return say('The line breaks will be fixed when you save.');
    }

    const area = this.area;
    let { selectionStart: start, selectionEnd: end } = area;
    const whole = start === end || WHOLE_TEXT.has(tool);
    if (whole) [start, end] = [0, this.text.length];
    else if (WHOLE_LINES.has(tool)) {
      start = this.text.lastIndexOf('\n', start - 1) + 1;
      if (this.text[end - 1] === '\n') end--;
      const next = this.text.indexOf('\n', end);
      end = next < 0 ? this.text.length : next;
    }

    const before = this.text;
    const result = (await call('tool', { tool, text: before.slice(start, end) })).replace(/\r\n?/g, '\n');
    if (area !== this.area || before !== this.text) return;
    if (whole) this.replaceAll(result);
    else {
      this.replaceRange(start, end, result);
      this.area.setSelectionRange(start, start + result.length);
    }
    if (tool === 'autoCorrect') {
      const settings = this.events.settings();
      if (settings.fixLineBreaks && this.unusualLineBreaks) { this.fixLineBreaks = true; this.events.changed(); }
      if (settings.checkSpelling) await this.checkSpelling();
      else if (result === before) say('Nothing needed correcting.');
    }
  }

  // Spelling: one mistake at a time, in a bar under the lyrics

  async checkSpelling() {
    const area = this.area, text = this.text;
    const mistakes = await call('spelling', { text });
    if (area !== this.area || text !== this.text) return;
    this.mistakes = mistakes;
    this.ignored = new Set();
    this.replacing = new Map();
    this.shift = 0;
    if (mistakes.length) this.nextMistake();
    else say('No spelling mistakes found.');
  }

  closeSpelling() {
    this.mistakes = [];
    $('spelling').hidden = true;
  }

  nextMistake() {
    const mistake = this.mistakes.shift();
    if (!mistake) {
      this.closeSpelling();
      this.area.focus();
      return say('The spelling check is done.');
    }
    const start = mistake.start + this.shift, end = start + mistake.length;
    const word = this.text.slice(start, end);
    if (this.ignored.has(word)) return this.nextMistake();
    if (this.replacing.has(word)) return this.correct(start, end, this.replacing.get(word));

    this.area.focus();
    this.area.setSelectionRange(start, end);
    const lineStart = this.text.lastIndexOf('\n', start - 1) + 1;
    const lineEnd = (this.text.indexOf('\n', end) + 1 || this.text.length + 1) - 1;
    this.showLine(lineStart);

    // Typing in the lyrics would move the mistakes that are left, so that ends the check
    const checked = this.text;
    const current = action => () => {
      if (this.text === checked) return action();
      this.closeSpelling();
      say('The lyrics changed, so the spelling check stopped.');
    };
    const input = make('input', { value: mistake.suggestions[0] ?? word, spellcheck: false, 'aria-label': 'Replace with' });
    const replace = value => this.correct(start, end, value);
    input.addEventListener('keydown', event => { if (event.key === 'Enter') current(() => replace(input.value))(); });
    const button = (label, action) => make('button', { textContent: label, onclick: current(attempt(action)) });
    $('spelling').replaceChildren(
      make('div', { className: 'context' }, this.text.slice(lineStart, start), make('mark', { textContent: word }), this.text.slice(end, lineEnd)),
      make('div', { className: 'line' }, input,
        button('Replace', () => replace(input.value)),
        button('Replace all', () => { this.replacing.set(word, input.value); replace(input.value); }),
        button('Ignore', () => this.nextMistake()),
        button('Ignore all', () => { this.ignored.add(word); this.nextMistake(); }),
        button('Add to dictionary', async () => { await call('learnWord', { word }); this.ignored.add(word); this.nextMistake(); }),
        button('Delete word', () => replace('')),
        make('span', { className: 'grow' }),
        make('button', { textContent: 'Close', onclick: () => this.closeSpelling() })),
      make('div', { className: 'line' }, ...mistake.suggestions.slice(0, 8).map(suggestion => button(suggestion, () => replace(suggestion)))));
    $('spelling').hidden = false;
    input.focus({ focusVisible: false });
  }

  correct(start, end, value) {
    this.shift += value.length - (end - start);
    this.replaceRange(start, end, value);
    this.nextMistake();
  }

  /** Scrolls to a place in the text. Long lines wrap, so this can be a little off. */
  showLine(position) {
    const lines = this.text.slice(0, position).split('\n').length - 1;
    const height = parseFloat(getComputedStyle(this.area).lineHeight);
    this.area.scrollTop = Math.max(0, lines * height - this.area.clientHeight / 2);
  }
}
