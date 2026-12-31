// The track list. Only the rows in view exist, so it stays quick with a whole library in it.
import { $, make } from './ui.js';
import { call } from './host.js';

const ROW = 26;
const NAMES = { artist: 'Artist', name: 'Name' };
const collator = new Intl.Collator(undefined, { sensitivity: 'base', numeric: true });

export class TrackList {
  /** @param events { select(id), remember(values) } */
  constructor(events) {
    this.events = events;
    this.all = new Map();
    this.view = [];
    this.current = null;
    this.look = { columns: ['artist', 'name'], sort: 'artist', ascending: true, first: null };
    this.colors = null;
    this.tooltips = true;

    this.scroller = $('rows');
    this.inner = $('rowsInner');
    this.scroller.addEventListener('scroll', () => this.draw());
    this.scroller.addEventListener('keydown', event => this.key(event));
    this.inner.addEventListener('click', event => {
      const row = event.target.closest('.row');
      if (row) this.events.select(+row.dataset.id);
    });
    this.inner.addEventListener('mouseover', event => this.describe(event.target.closest('.row')));
    new ResizeObserver(() => this.draw()).observe(this.scroller);
    this.drawColumns();
  }

  setLook(look) {
    Object.assign(this.look, look);
    this.drawColumns();
  }

  setRows(rows) {
    this.all = new Map(rows.map(row => [row.id, row]));
    this.current = null;
    this.scroller.scrollTop = 0;
    this.refresh();
  }

  updateRows(rows) {
    for (const row of rows) this.all.set(row.id, row);
    this.draw();
  }

  /** Filters and sorts again. Saving doesn't, so a track doesn't jump away as soon as it has lyrics. */
  refresh() {
    const words = $('filter').value.toLowerCase().split(/\s+/).filter(Boolean);
    const show = $('show').value;
    const { sort, ascending } = this.look, other = sort === 'artist' ? 'name' : 'artist';
    const order = ascending ? 1 : -1;
    this.view = [...this.all.values()]
      .filter(row => show === 'all' || row.hasLyrics === (show === 'with'))
      .filter(row => {
        const text = `${row.artist} ${row.name} ${row.album}`.toLowerCase();
        return words.every(word => text.includes(word));
      })
      .sort((a, b) => order * (collator.compare(a[sort], b[sort]) || collator.compare(a[other], b[other]) || a.id - b.id))
      .map(row => row.id);
    this.draw();
  }

  get position() { return this.view.indexOf(this.current); }

  setCurrent(id) {
    this.current = id;
    const top = this.position * ROW;
    if (top >= 0) {
      if (top < this.scroller.scrollTop) this.scroller.scrollTop = top;
      else if (top + ROW > this.scroller.scrollTop + this.scroller.clientHeight) this.scroller.scrollTop = top + ROW - this.scroller.clientHeight;
    }
    this.draw();
  }

  draw() {
    this.inner.style.height = this.view.length * ROW + 'px';
    $('columns').style.setProperty('--scrollbar', this.scroller.offsetWidth - this.scroller.clientWidth + 'px');
    const first = Math.max(0, Math.floor(this.scroller.scrollTop / ROW) - 4);
    const last = Math.min(this.view.length, first + Math.ceil(this.scroller.clientHeight / ROW) + 9);
    const rows = [];
    for (let i = first; i < last; i++) rows.push(this.makeRow(this.all.get(this.view[i]), i));
    if (!this.view.length)
      rows.push(make('div', { className: 'empty', textContent: this.all.size ? 'No tracks match the filter.' : 'There are no tracks here. Choose another playlist above.' }));
    this.inner.replaceChildren(...rows);
    if (this.position >= first && this.position < last) this.scroller.setAttribute('aria-activedescendant', 'row' + this.current);
    else this.scroller.removeAttribute('aria-activedescendant');
  }

  makeRow(row, position) {
    const current = row.id === this.current;
    const dot = make('span', { className: row.hasLyrics ? 'dot has' : 'dot', role: 'img', 'aria-label': (row.hasLyrics ? 'Has lyrics' : 'No lyrics') + (row.updated ? ', edited in Lyrics Editor' : '') });
    // Not on the current row, whose background can be too close to the color
    if (this.colors && !current) {
      dot.classList.add('colored');
      dot.style.color = row.updated ? this.colors.updated : row.hasLyrics ? this.colors.has : this.colors.none;
    }
    const element = make('div', { id: 'row' + row.id, className: current ? 'row current' : 'row', role: 'option', 'aria-selected': current, 'aria-posinset': position + 1, 'aria-setsize': this.view.length },
      dot,
      ...this.look.columns.map(column => make('span', { textContent: row[column] })));
    element.dataset.id = row.id;
    element.style.top = position * ROW + 'px';
    return element;
  }

  async describe(row) {
    clearTimeout(this.describing);
    if (!row || row.title || !this.tooltips) return;
    // Not for every row that the mouse passes, because Media Center may look at the file
    await new Promise(resolve => { this.describing = setTimeout(resolve, 200); });
    row.title = await call('describe', { track: +row.dataset.id }).catch(() => '');
  }

  key(event) {
    const page = Math.floor(this.scroller.clientHeight / ROW) - 1;
    const step = { ArrowDown: 1, ArrowUp: -1, PageDown: page, PageUp: -page, Home: -Infinity, End: Infinity }[event.key];
    if (!step || !this.view.length) return;
    event.preventDefault();
    const target = Math.max(0, Math.min(this.view.length - 1, this.position + step));
    if (target !== this.position) this.events.select(this.view[target]);
  }

  drawColumns() {
    const { columns, sort, ascending, first } = this.look;
    if (first) $('listPane').style.setProperty('--first', first + '%');
    $('columns').replaceChildren(make('span'), ...columns.map((column, i) => {
      const button = make('button', {
        textContent: NAMES[column] + (sort === column ? (ascending ? ' ▴' : ' ▾') : ''),
        title: 'Sort. Drag to swap the columns.', draggable: true,
        onclick: () => {
          this.change({ sort: column, ascending: sort === column ? !ascending : true });
          this.refresh();
        },
        ondragstart: event => event.dataTransfer.setData('text/plain', column),
        ondragover: event => { event.preventDefault(); button.classList.add('drop'); },
        ondragleave: () => button.classList.remove('drop'),
        ondrop: event => {
          event.preventDefault();
          button.classList.remove('drop');
          if (event.dataTransfer.getData('text/plain') !== column) {
            this.change({ columns: [...columns].reverse() });
            this.draw();
          }
        }
      });
      if (i === 0) {
        const grip = make('span', { className: 'grip', draggable: true, onclick: event => event.stopPropagation(), ondragstart: event => { event.preventDefault(); event.stopPropagation(); } });
        dragging(grip, x => {
          const pane = $('listPane').getBoundingClientRect();
          this.look.first = Math.round(Math.max(15, Math.min(80, (x - pane.left - 26) / pane.width * 100)));
          $('listPane').style.setProperty('--first', this.look.first + '%');
        }, () => this.events.remember({ list: this.look }));
        button.append(grip);
      }
      return button;
    }));
  }

  change(look) {
    this.setLook(look);
    this.events.remember({ list: this.look });
  }
}

/** Calls move with the pointer's place while an element is dragged. */
export function dragging(element, move, done) {
  element.addEventListener('pointerdown', event => {
    event.preventDefault();
    element.setPointerCapture(event.pointerId);
    const moved = event => move(event.clientX);
    element.addEventListener('pointermove', moved);
    element.addEventListener('lostpointercapture', () => { element.removeEventListener('pointermove', moved); done(); }, { once: true });
  });
}
