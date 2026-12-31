// The toolbar's icons, drawn in the color of the text around them, so they follow the skin.
//
// Many are from Lucide (https://lucide.dev), under this license:
//
// ISC License
//
// Copyright (c) 2026 Lucide Icons and Contributors
//
// Permission to use, copy, modify, and/or distribute this software for any
// purpose with or without fee is hereby granted, provided that the above
// copyright notice and this permission notice appear in all copies.
//
// THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES
// WITH REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF
// MERCHANTABILITY AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR
// ANY SPECIAL, DIRECT, INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES
// WHATSOEVER RESULTING FROM LOSS OF USE, DATA OR PROFITS, WHETHER IN AN
// ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF
// OR IN CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.
//
// ---
//
// The following Lucide icons are derived from the Feather project:
//
// airplay, alert-circle, alert-octagon, alert-triangle, aperture, arrow-down-circle, arrow-down-left, arrow-
// down-right, arrow-down, arrow-left-circle, arrow-left, arrow-right-circle, arrow-right, arrow-up-circle,
// arrow-up-left, arrow-up-right, arrow-up, at-sign, calendar, cast, check, chevron-down, chevron-left,
// chevron-right, chevron-up, chevrons-down, chevrons-left, chevrons-right, chevrons-up, circle, clipboard,
// clock, code, columns, command, compass, corner-down-left, corner-down-right, corner-left-down, corner-left-
// up, corner-right-down, corner-right-up, corner-up-left, corner-up-right, crosshair, database, divide-
// circle, divide-square, dollar-sign, download, external-link, feather, frown, hash, headphones, help-circle,
// info, italic, key, layout, life-buoy, link-2, link, loader, lock, log-in, log-out, maximize, meh, minimize,
// minimize-2, minus-circle, minus-square, minus, monitor, moon, more-horizontal, more-vertical, move, music,
// navigation-2, navigation, octagon, pause-circle, percent, plus-circle, plus-square, plus, power, radio,
// rss, search, server, share, shopping-bag, sidebar, smartphone, smile, square, table-2, tablet, target,
// terminal, trash-2, trash, triangle, tv, type, upload, x-circle, x-octagon, x-square, x, zoom-in, zoom-out
//
// The MIT License (MIT) (for the icons listed above)
//
// Copyright (c) 2013-present Cole Bemis
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

// Tools go by their names in TextTools.cs
const SHAPES = {
  undo: '<path d="M9 14 4 9l5-5"/><path d="M4 9h10.5a5.5 5.5 0 0 1 5.5 5.5 5.5 5.5 0 0 1-5.5 5.5H11"/>',
  redo: '<path d="m15 14 5-5-5-5"/><path d="M20 9H9.5A5.5 5.5 0 0 0 4 14.5 5.5 5.5 0 0 0 9.5 20H13"/>',
  cut: '<circle cx="6" cy="6" r="3"/><path d="M8.12 8.12 12 12"/><path d="M20 4 8.12 15.88"/><circle cx="6" cy="18" r="3"/><path d="M14.8 14.8 20 20"/>',
  copy: '<rect width="14" height="14" x="8" y="8" rx="2" ry="2"/><path d="M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2"/>',
  paste: '<path d="M12 14h8"/><path d="M16 4h2a2 2 0 0 1 2 2v2.37"/><path d="m17 17 3-3-3-3"/><path d="M8 4H6a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-.37"/><rect x="8" y="2" width="8" height="4" rx="1"/>',
  selectAll: '<path d="M14 21h1"/><path d="M14 3h1"/><path d="M19 3a2 2 0 0 1 2 2"/><path d="M21 14v1"/><path d="M21 19a2 2 0 0 1-2 2"/><path d="M21 9v1"/><path d="M3 14v1"/><path d="M3 9v1"/><path d="M5 21a2 2 0 0 1-2-2"/><path d="M5 3a2 2 0 0 0-2 2"/><path d="M7 12h10"/><path d="M7 16h6"/><path d="M7 8h8"/><path d="M9 21h1"/><path d="M9 3h1"/>',
  clear: '<path d="M21 21H8a2 2 0 0 1-1.42-.587l-3.994-3.999a2 2 0 0 1 0-2.828l10-10a2 2 0 0 1 2.829 0l5.999 6a2 2 0 0 1 0 2.828L12.834 21"/><path d="m5.082 11.09 8.828 8.828"/>',
  alwaysCapitalize: '<text x="11" y="18" text-anchor="middle" font-size="16" font-weight="600" fill="currentColor" stroke="none">Ab</text><path d="M27 3v7M23.5 6.5h7"/>',
  autoCorrect: '<path d="m21.64 3.64-1.28-1.28a1.21 1.21 0 0 0-1.72 0L2.36 18.64a1.21 1.21 0 0 0 0 1.72l1.28 1.28a1.2 1.2 0 0 0 1.72 0L21.64 5.36a1.2 1.2 0 0 0 0-1.72"/><path d="m14 7 3 3"/><path d="M5 6v4"/><path d="M19 14v4"/><path d="M10 2v2"/><path d="M7 8H3"/><path d="M21 16h-4"/><path d="M11 3H9"/>',
  sentenceCase: '<text x="16" y="18" text-anchor="middle" font-size="16" font-weight="600" fill="currentColor" stroke="none">Abc</text>',
  titleCase: '<text x="16" y="18" text-anchor="middle" font-size="16" font-weight="600" fill="currentColor" stroke="none">AbC</text>',
  upperCase: '<text x="16" y="18" text-anchor="middle" font-size="14.5" font-weight="600" fill="currentColor" stroke="none">ABC</text>',
  lowerCase: '<text x="16" y="18" text-anchor="middle" font-size="16" font-weight="600" fill="currentColor" stroke="none">abc</text>',
  removeSpacingKeepStanzas: '<path d="M4 3h16M4 7h16M4 17h16M4 21h16"/><path d="M4 12h.01M8 12h.01M12 12h.01M16 12h.01M20 12h.01"/>',
  removeAllSpacing: '<path d="M10 6h11M10 10h11M10 14h11M10 18h11"/><path d="M4.5 2.5v6M2 6l2.5 2.5L7 6M4.5 21.5v-6M2 18l2.5-2.5L7 18"/>',
  instrumental: '<path d="m19 6-5.2-3.9a.5.5 0 0 0-.8.4V18"/><circle cx="9" cy="18" r="4"/>',
  instrumentalAll: '<path d="M21 16V3a1 1 0 0 0-1.28-.96l-10 2.917a1 1 0 0 0-.72.96V19"/><circle cx="18" cy="16" r="3"/><circle cx="6" cy="19" r="3"/>',
  header: '<rect x="2.5" y="3" width="19" height="5" rx="1" fill="currentColor" stroke="none"/><path d="M5 13h14M5 17h14M5 21h9"/>',
  footer: '<rect x="2.5" y="16" width="19" height="5" rx="1" fill="currentColor" stroke="none"/><path d="M5 3h14M5 7h14M5 11h9"/>',
  headerFooter: '<rect x="2.5" y="2" width="19" height="5" rx="1" fill="currentColor" stroke="none"/><rect x="2.5" y="17" width="19" height="5" rx="1" fill="currentColor" stroke="none"/><path d="M5 10.2h14M5 13.8h14"/>',
  stripSquare: '<path d="M16 3h3a1 1 0 0 1 1 1v16a1 1 0 0 1-1 1h-3"/><path d="M8 21H5a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1h3"/>',
  stripCurly: '<path d="M8 3H7a2 2 0 0 0-2 2v5a2 2 0 0 1-2 2 2 2 0 0 1 2 2v5c0 1.1.9 2 2 2h1"/><path d="M16 21h1a2 2 0 0 0 2-2v-5c0-1.1.9-2 2-2a2 2 0 0 1-2-2V5a2 2 0 0 0-2-2h-1"/>',
  stripRound: '<path d="M8 21s-4-3-4-9 4-9 4-9"/><path d="M16 3s4 3 4 9-4 9-4 9"/>',
  stripAll: '<text x="16" y="18" text-anchor="middle" font-size="18" font-weight="600" fill="currentColor" stroke="none">[{(</text>',
  fixQuotes: '<path d="M9 6v6M15 6v6" stroke-width="3"/>',
  fixLineBreaks: '<path d="M20 4v7a4 4 0 0 1-4 4H4"/><path d="m9 10-5 5 5 5"/>',
  removeTimestamps: '<path d="M12 6v6l3.034 1.517"/><path d="M13 21.95A10 10 0 1 1 21.95 13"/><path d="m17 17 5 5"/><path d="m22 17-5 5"/>',
  outdent: '<path d="M21 5H11"/><path d="M21 12H11"/><path d="M21 19H11"/><path d="m7 8-4 4 4 4"/>',
  indent: '<path d="M21 5H11"/><path d="M21 12H11"/><path d="M21 19H11"/><path d="m3 8 4 4-4 4"/>',
  spelling: '<path d="m20 15-5.5 5.5L12 18"/><path d="m4 16 6-12 5.115 10.23"/><path d="M6 12h8"/>',
  previous: '<path d="m12 19-7-7 7-7"/><path d="M19 12H5"/>',
  options: '<path d="M12.22 2h-.44a2 2 0 0 0-2 2v.18a2 2 0 0 1-1 1.73l-.43.25a2 2 0 0 1-2 0l-.15-.08a2 2 0 0 0-2.73.73l-.22.38a2 2 0 0 0 .73 2.73l.15.1a2 2 0 0 1 1 1.72v.51a2 2 0 0 1-1 1.74l-.15.09a2 2 0 0 0-.73 2.73l.22.38a2 2 0 0 0 2.73.73l.15-.08a2 2 0 0 1 2 0l.43.25a2 2 0 0 1 1 1.73V20a2 2 0 0 0 2 2h.44a2 2 0 0 0 2-2v-.18a2 2 0 0 1 1-1.73l.43-.25a2 2 0 0 1 2 0l.15.08a2 2 0 0 0 2.73-.73l.22-.39a2 2 0 0 0-.73-2.73l-.15-.08a2 2 0 0 1-1-1.74v-.5a2 2 0 0 1 1-1.74l.15-.09a2 2 0 0 0 .73-2.73l-.22-.38a2 2 0 0 0-2.73-.73l-.15.08a2 2 0 0 1-2 0l-.43-.25a2 2 0 0 1-1-1.73V4a2 2 0 0 0-2-2z"/><circle cx="12" cy="12" r="3"/>',
  next: '<path d="M5 12h14"/><path d="m12 5 7 7-7 7"/>'
};
// These are letters, which need more room
const WIDE = new Set(['alwaysCapitalize', 'sentenceCase', 'titleCase', 'upperCase', 'lowerCase', 'stripAll']);

export function icon(name, size = 18) {
  const width = WIDE.has(name) ? 32 : 24;
  const holder = document.createElement('template');
  holder.innerHTML = `<svg class="icon" aria-hidden="true" width="${size * width / 24}" height="${size}" viewBox="0 0 ${width} 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">${SHAPES[name]}</svg>`;
  return holder.content.firstChild;
}
