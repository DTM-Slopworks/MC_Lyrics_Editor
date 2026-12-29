// The panel beside the lyrics: results from the lyrics service, or a lyrics site in the built-in browser.
import { $, make, say, attempt, whenCovered } from './ui.js';
import { call, on } from './host.js';

const minutes = seconds => `${Math.floor(seconds / 60)}:${String(Math.round(seconds % 60)).padStart(2, '0')}`;

export class Finder {
  /** @param events { track(), useLyrics(text), settings(), addSite(address), currentSite() } */
  constructor(events) {
    this.events = events;
    this.search = 0;
    this.mode = null;
    this.covered = false;
    whenCovered(covered => { this.covered = covered; this.placeSite(); });
    addEventListener('resize', () => this.placeSite());
    on('browser', state => this.showState(state));
  }

  close() {
    this.search++;
    if (this.mode === 'site') attempt(call)('browse', { command: 'close' });
    this.watcher?.disconnect();
    this.mode = null;
    $('dock').hidden = true;
  }

  /** The panel belongs to one track, so it goes when another is opened. */
  trackChanged() {
    if (this.mode) this.close();
  }

  open(mode, ...children) {
    if (this.mode && this.mode !== mode) this.close();
    this.mode = mode;
    $('dock').replaceChildren(...children);
    $('dock').hidden = false;
  }

  closeButton() { return make('button', { textContent: 'Close', onclick: () => this.close() }); }

  // The lyrics service

  async find() {
    const track = this.events.track();
    const results = make('div', { id: 'results' });
    const again = make('button', { textContent: 'Search' });
    const artist = make('input', { value: track.artist, placeholder: 'Artist', 'aria-label': 'Artist', spellcheck: false });
    const name = make('input', { value: track.name, placeholder: 'Name', 'aria-label': 'Name', spellcheck: false });
    const run = attempt(async () => {
      const search = ++this.search;
      results.replaceChildren(make('p', { className: 'empty', textContent: 'Searching LRCLIB…' }));
      try {
        const found = await call('find', { artist: artist.value, name: name.value, duration: track.duration });
        if (search === this.search) this.showResults(results, found, track);
      } catch (error) {
        if (search === this.search) results.replaceChildren(make('p', { className: 'empty', textContent: error.message }));
      }
    });
    again.addEventListener('click', run);
    for (const input of [artist, name]) input.addEventListener('keydown', event => { if (event.key === 'Enter') run(); });
    this.open('results', make('div', { className: 'dockBar' }, make('h2', { textContent: 'LRCLIB' }), make('span', { className: 'grow' }), this.closeButton(),
      make('div', { className: 'line', style: 'flex-basis: 100%' }, artist, name, again)), results);
    results.style.position = 'relative';
    await run();
  }

  showResults(holder, found, track) {
    if (!found.length) {
      holder.replaceChildren(make('p', { className: 'empty', textContent: 'LRCLIB has no lyrics for this. Try changing the artist or name above, or search a lyrics site.' }));
      return;
    }
    const preferSynced = this.events.settings().preferSynced;
    holder.replaceChildren(...found.map((result, i) => {
      const difference = Math.round(result.duration - track.duration);
      const about = [result.album, minutes(result.duration),
        track.duration && Math.abs(difference) <= 2 ? 'same length' : track.duration ? `${Math.abs(difference)} s ${difference > 0 ? 'longer' : 'shorter'}` : '',
        result.instrumental ? 'instrumental' : '', result.synced ? 'has times' : ''].filter(Boolean).join(' · ');
      const use = (label, text, primary) => make('button', { textContent: label, className: primary ? 'primary' : '', onclick: () => this.use(text) });
      const more = make('div', { hidden: i > 0 },
        make('pre', { textContent: result.instrumental ? 'Marked as instrumental' : result.plain }),
        make('div', { className: 'buttons' }, ...result.instrumental
          ? [use('Mark as instrumental', this.events.settings().instrumental, true)]
          : [use('Use these lyrics', result.plain, !preferSynced || !result.synced), result.synced ? use('Use with times', result.synced, preferSynced) : null].filter(Boolean)));
      const head = make('button', { 'aria-expanded': i === 0, onclick: () => { more.hidden = !more.hidden; head.setAttribute('aria-expanded', !more.hidden); } },
        `${result.artist} – ${result.name}`, make('span', { className: 'about', textContent: about }));
      return make('div', { className: 'result' }, head, more);
    }));
  }

  use(text) {
    this.events.useLyrics(text);
    this.close();
    say('The lyrics are in. Save to keep them, or Undo to go back.');
  }

  // Lyrics sites

  async openSite(site) {
    const { artist, name, album } = this.events.track();
    const { address, builtIn } = await call('openSite', { site, artist, name, album });
    if (!builtIn) return;
    if (this.mode === 'site') { this.address.value = address; return; }

    const browse = command => () => attempt(call)('browse', { command });
    this.back = make('button', { textContent: '‹', title: 'Back', disabled: true, onclick: browse('back') });
    this.forward = make('button', { textContent: '›', title: 'Forward', disabled: true, onclick: browse('forward') });
    this.address = make('input', { value: address, 'aria-label': 'Address', spellcheck: false });
    const go = attempt(() => call('browse', { command: 'open', address: this.address.value }));
    this.address.addEventListener('keydown', event => { if (event.key === 'Enter') go(); });
    this.address.addEventListener('focus', () => this.address.select());
    const sites = make('select', { 'aria-label': 'Search another site', onchange: attempt(async () => { await this.openSite(sites.value); }) },
      ...this.events.settings().sites.map(({ name }) => make('option', { textContent: name, selected: name === site })));
    this.place = make('div', { id: 'sitePlace' });

    this.open('site', make('div', { className: 'dockBar' }, this.back, this.forward, this.address,
      make('button', { textContent: 'Go', onclick: go }), this.closeButton(),
      make('div', { className: 'line', style: 'flex-basis: 100%; margin: 0' },
        make('button', { className: 'primary', textContent: 'Use selected text', title: 'Select the lyrics on the page first', onclick: attempt(() => this.useSelection()) }),
        sites,
        make('button', { textContent: 'Add this site…', onclick: () => this.events.addSite(this.address.value) }),
        make('button', { textContent: 'Open in browser', onclick: attempt(() => call('openOutside', { address: this.address.value })) }))),
      this.place);
    this.watcher = new ResizeObserver(() => this.placeSite());
    this.watcher.observe(this.place);
    this.placeSite();
  }

  async useSelection() {
    const text = ((await call('browserSelection')) ?? '').trim();
    if (text) this.use(text);
    else say('Select the lyrics on the page first.');
  }

  showState({ address, canGoBack, canGoForward }) {
    if (this.mode !== 'site') return;
    if (document.activeElement !== this.address) this.address.value = address;
    this.back.disabled = !canGoBack;
    this.forward.disabled = !canGoForward;
  }

  /** Tells the plugin where the page goes, in physical pixels. */
  placeSite() {
    if (this.mode !== 'site') return;
    const { left, top, width, height } = this.place.getBoundingClientRect();
    const [x, y, w, h] = [left, top, width, height].map(value => Math.round(value * devicePixelRatio));
    call('browse', { command: 'bounds', x, y, width: w, height: h, visible: !this.covered });
  }
}
