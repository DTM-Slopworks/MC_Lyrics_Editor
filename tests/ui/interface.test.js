// Drives the interface in a browser, with DevHost answering for the plugin.
// Usage: node --test "tests/ui/*.test.js"   (needs Playwright, and "dotnet build tests/DevHost" first)
const { test, before, after, beforeEach, afterEach } = require('node:test');
const assert = require('node:assert/strict');
const { spawn } = require('node:child_process');
const path = require('node:path');
const { chromium } = require('playwright');

const PORT = 5099;
let host, browser, page, errors;

before(async () => {
  host = spawn('dotnet', ['run', '--no-build', '--project', path.join(__dirname, '../DevHost'), String(PORT)]);
  await new Promise((resolve, reject) => { host.stdout.once('data', resolve); host.once('exit', reject); });
  browser = await chromium.launch();
});
after(async () => { await browser?.close(); host?.kill(); });

async function open(query = '') {
  await page.goto(`http://localhost:${PORT}/?${query}`);
  await page.locator('.row.current').waitFor();
}
beforeEach(async () => {
  page = await browser.newPage({ viewport: { width: 1400, height: 800 } });
  page.setDefaultTimeout(5000);
  errors = [];
  page.on('pageerror', error => errors.push(error.message));
  page.on('console', message => { if (message.type() === 'error') errors.push(message.text()); });
  await open();
});
afterEach(async () => { await page.close(); assert.deepEqual(errors, []); });

const lyrics = () => page.locator('#lyrics').inputValue();
const field = label => page.getByLabel(label, { exact: true });
const button = (name, scope = page) => scope.getByRole('button', { name, exact: true });
const menu = name => page.getByRole('menuitem', { name });
const current = () => page.locator('.row.current').innerText();
const message = text => page.locator('#message', { hasText: text }).waitFor();
/** Opens the first track with lyrics, or without. */
async function openTrack(has = true) {
  await page.locator(has ? '.row:has(.dot.has)' : '.row:has(.dot:not(.has))').first().click();
  await page.waitForFunction(has => (document.querySelector('#lyrics').value !== '') === has, has);
}

test('edits are saved when moving on, and kept', async () => {
  await openTrack();
  const first = await current();
  await page.locator('#lyrics').fill('Be excellent');
  await field('Artist').fill('Bill & Ted');
  await button('Next').click();
  await page.waitForFunction(() => !document.querySelector('#lyrics').value.startsWith('Be excellent'));
  assert.notEqual(await current(), first);
  await button('Previous').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value === 'Be excellent');
  assert.equal(await field('Artist').inputValue(), 'Bill & Ted');
  assert.match(await current(), /Bill & Ted/);
});

test('moving without saving drops the edits', async () => {
  await openTrack();
  const before = await lyrics();
  await page.locator('#lyrics').fill('Bogus');
  await page.locator('#nextMenu').click();
  await menu('Next without saving').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value !== 'Bogus');
  await button('Previous').click();
  await page.waitForFunction(text => document.querySelector('#lyrics').value === text, before);
});

test('tools change the text, and undo takes them back', async () => {
  await openTrack();
  const before = await lyrics();
  await button('Quotes').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value.includes("We're"));
  await button('Brackets').click();
  await page.waitForFunction(() => !document.querySelector('#lyrics').value.includes('['));
  await button('Undo').click();
  await button('Undo').click();
  assert.equal(await lyrics(), before);
  await button('Redo').click();
  assert.match(await lyrics(), /We're/);
  await page.locator('#lyrics').press('Control+z');
  assert.equal(await lyrics(), before);
});

test('undo does not reach into the track before', async () => {
  await openTrack();
  await page.locator('#lyrics').fill('Changed');
  await button('Next').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value !== 'Changed');
  assert.ok(await button('Undo').isDisabled());
});

test('a menu choice is remembered by its button', async () => {
  await openTrack();
  await page.locator('#lyrics').fill('hello there\nyou');
  await button('Capitals').click();
  await menu('ALL CAPITALIZED').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value === 'HELLO THERE\nYOU');
  await page.locator('#lyrics').fill('again you');
  await page.locator('#lyrics').evaluate(e => e.setSelectionRange(0, 5));
  await button('Capitals').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value === 'AGAIN you');
});

test('a button shows the icon of its last choice', async () => {
  await openTrack();
  const shown = () => button('Brackets').locator('svg').innerHTML();
  const square = await shown();
  await page.locator('#lyrics').fill('[a] {b} (c) d');
  await button('Brackets choices').click();
  assert.equal(await page.locator('.menuList .picked').innerText(), 'Remove [square] brackets');
  await menu('Remove (round) brackets').click();
  await page.waitForFunction(() => !document.querySelector('#lyrics').value.includes('(c)'));
  assert.match(await lyrics(), /\[a\] \{b\}/);
  assert.notEqual(await shown(), square);
  assert.equal(await button('Brackets').getAttribute('title'), 'Brackets: Remove (round) brackets');
  const round = await shown();
  await page.locator('#lyrics').fill('[a] (c) d');
  await button('Brackets').click();
  await page.waitForFunction(() => !document.querySelector('#lyrics').value.includes('(c)'));
  assert.match(await lyrics(), /\[a\]/);
  assert.notEqual(round, square);
});

test('indent works on whole lines', async () => {
  await openTrack();
  await page.locator('#lyrics').fill('one\ntwo\nthree');
  await page.locator('#lyrics').evaluate(e => e.setSelectionRange(5, 6));
  await button('Indent +').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value === 'one\n     two\nthree');
});

test('auto correct ends with the spelling check', async () => {
  await openTrack();
  await page.locator('#lyrics').fill('BE EXCELLNT  TO EACH OTHER\nexcellnt');
  await button('Auto correct').click();
  const spelling = page.locator('#spelling');
  await button('Replace', spelling).click();
  await button('Ignore', spelling).click();
  await message('done');
  assert.equal(await lyrics(), 'Be excellent to each other\nExcellnt');
});

test('found lyrics can be used and undone', async () => {
  await openTrack(false);
  await button('Find lyrics').click();
  await page.locator('.result').nth(2).waitFor();
  await button('Use with times').first().click();
  assert.match(await lyrics(), /^\[00:01\.00\] First line/);
  await button('Timestamps').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value.startsWith('First line'));
  await button('Save').click();
  await page.locator('.row.current .dot.has').waitFor();
});

test('the whole list can be changed and put back', async () => {
  await page.locator('#listActions').click();
  await menu('Clear all lyrics').click();
  assert.match(await page.locator('dialog[open]').innerText(), /60 tracks/);
  await button('Clear', page.locator('dialog[open]')).click();
  await message('40 changed, 20 left as they were.');
  assert.equal(await page.locator('.row .dot.has').count(), 0);
  await button('Undo all').click();
  await message('40 changed');
  assert.ok(await page.locator('.row .dot.has').count() > 0);
});

test('a change to the whole list can still be undone after its message is gone', async () => {
  const undoItem = async () => { await page.locator('#listActions').click(); return menu('Undo all'); };
  assert.ok(await (await undoItem()).isDisabled());
  await page.keyboard.press('Escape');
  const had = await page.locator('.row .dot.has').count();

  const clear = async () => {
    await page.locator('#listActions').click();
    await menu('Clear all lyrics').click();
    await button('Clear', page.locator('dialog[open]')).click();
  };
  await clear();
  await message('40 changed');
  await button('Close').click();
  // Clearing again changes nothing, so the first time can still be undone
  await clear();
  await message('0 changed, 60 left as they were.');
  await (await undoItem()).click();
  assert.match(await page.locator('dialog[open]').innerText(), /Undo "Clear all lyrics" for 40 tracks\?/);
  await button('Undo all', page.locator('dialog[open]')).click();
  await message('40 changed');
  assert.equal(await page.locator('.row .dot.has').count(), had);
  assert.ok(await (await undoItem()).isDisabled());
  await page.keyboard.press('Escape');

  // Loading the list again is what ends it, for the message too
  await clear();
  await button('Undo all').waitFor();
  await button('Refresh').click();
  await page.locator('#message').waitFor({ state: 'hidden' });
  assert.ok(await (await undoItem()).isDisabled());
});

test('the message with Undo all stays for a minute', async () => {
  await page.clock.install();
  await open();
  await page.locator('#listActions').click();
  await menu('Clear all lyrics').click();
  await button('Clear', page.locator('dialog[open]')).click();
  await button('Undo all').waitFor();
  await page.clock.runFor(50000);
  assert.ok(await button('Undo all').isVisible());
  await page.clock.runFor(15000);
  assert.ok(await page.locator('#message').isHidden());
});

test('finding missing lyrics fills in the gaps', async () => {
  await page.locator('#show').selectOption('without');
  assert.match(await page.locator('#count').innerText(), /20 of 60/);
  await page.locator('#listActions').click();
  await menu('Find missing').click();
  await button('Look up', page.locator('dialog[open]')).click();
  await message(/1[0-9] changed/);
});

test('a lyrics site opens beside the lyrics', async () => {
  await openTrack();
  await button('Search site').click();
  await page.waitForFunction(() => document.querySelector('#dock input')?.value.startsWith('https://genius.com/search?q='));
  await button('Use selected text').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value === 'Lyrics from a web page\nthat were selected');
  assert.ok(await page.locator('#dock').isHidden());
});

test('colors go on the circles, not on the text', async () => {
  await page.locator('#options').click();
  await page.getByRole('tab', { name: 'Colors and status' }).click();
  await page.getByLabel('Color the circles').check();
  await page.getByLabel('Record when I update').check();
  await button('Create the field').click();
  await button('The field exists').waitFor();
  await button('OK').click();
  await page.locator('#listPane #legend').waitFor();
  assert.equal(await page.locator('#legend').innerText().then(text => text.replace(/\s+/g, ' ')), 'Has lyrics No lyrics Edited in Lyrics Editor');

  // The list is loaded again after the options change, so a row can be replaced while it is being looked at
  const colored = async (locator, color) => {
    let found;
    for (let tries = 0; tries < 50 && found !== color; tries++, await page.waitForTimeout(50)) found = await locator.evaluate(element => getComputedStyle(element).color);
    assert.equal(found, color);
  };
  const plain = await page.locator('#rows').evaluate(element => getComputedStyle(element).color);
  const has = page.locator('.row:not(.current):has(.dot.has)').first(), none = page.locator('.row:not(.current):has(.dot:not(.has))').first();
  await colored(has.locator('.dot'), 'rgb(76, 175, 80)');
  await colored(none.locator('.dot'), 'rgb(229, 115, 115)');
  for (const row of [has, none]) await colored(row, plain);

  await openTrack(false);
  const id = await page.locator('.row.current').getAttribute('id');
  await page.locator('#lyrics').fill('New words');
  await button('Save').click();
  await page.locator('.row.current .dot.has').waitFor();
  await page.locator('.row:not(.current)').first().click();
  const edited = page.locator(`#${id}:not(.current)`);
  await edited.waitFor();
  await colored(edited.locator('.dot'), 'rgb(100, 181, 246)');
  await colored(edited, plain);
  assert.ok(await edited.getByLabel('Has lyrics, edited in Lyrics Editor').isVisible());
});

test('options are saved and used', async () => {
  await openTrack();
  await page.locator('#options').click();
  await page.getByRole('tab', { name: 'Fields and files' }).click();
  await page.getByLabel('Field 1').selectOption('Composer');
  await page.getByLabel('Ask before saving').check();
  await page.getByRole('tab', { name: 'Colors and status' }).click();
  await page.getByLabel('Color the circles').check();
  await page.getByLabel('Record when I update').check();
  await button('Create the field').click();
  await button('The field exists').waitFor();
  await page.getByRole('tab', { name: 'Finding lyrics' }).click();
  await button('Add a site…', page.locator('#optionsDialog')).click();
  await page.locator('dialog[open] input').nth(-3).fill('Mine');
  await page.locator('dialog[open] input').nth(-2).fill('mine.com/');
  await page.getByRole('button', { name: 'Artist', exact: true }).last().click();
  await button('OK').last().click();
  await button('OK').click();
  await field('Composer').fill('Rufus');
  assert.ok(await page.getByText('Lyrics updated: never').isVisible());
  assert.ok((await page.locator('#site').innerText()).includes('Mine'));

  await page.locator('#lyrics').fill('New words');
  await button('Next').click();
  await button('Cancel', page.locator('dialog[open]')).click();
  assert.equal(await lyrics(), 'New words');
  await button('Next').click();
  await button('Save', page.locator('dialog[open]')).click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value !== 'New words');
  await button('Previous').click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value === 'New words');
  assert.equal(await field('Composer').inputValue(), 'Rufus');
  assert.doesNotMatch(await page.locator('#updatedOn').innerText(), /never/);
});

test("the skin's pictures can be turned off and on", async () => {
  const pictured = selector => page.locator(selector).first().evaluate(element => getComputedStyle(element).borderImageSource !== 'none');
  const choose = async label => {
    await page.locator('#options').click();
    await page.getByRole('tab', { name: 'Colors and status' }).click();
    await page.getByLabel(label).check();
    await button('OK').click();
    await page.locator('#optionsDialog').waitFor({ state: 'hidden' });
  };
  // No skin has the default colors here
  assert.equal(await pictured('#save'), false);
  const plain = await page.locator('#options').evaluate(element => element.offsetHeight);

  await open('skin=Phone+Booth');
  for (const selector of ['#save', '#options', 'input[data-field=name]', '#columns', '.row.current']) assert.ok(await pictured(selector), selector);
  assert.equal(await pictured('#tools button'), false);
  assert.equal(await page.locator('#options').evaluate(element => element.offsetHeight), plain);
  assert.equal(await page.locator('#lyrics').evaluate(element => getComputedStyle(element).backgroundColor), 'rgb(34, 34, 45)');
  await choose('Use skin colors');
  await page.waitForFunction(() => getComputedStyle(document.querySelector('#save')).borderImageSource === 'none');
  assert.equal(await pictured('.row.current'), false);
  await choose('Use skin assets');
  await page.waitForFunction(() => getComputedStyle(document.querySelector('#save')).borderImageSource !== 'none');
});

test('Options stays in the corner, clear of everything else', async () => {
  const box = async id => page.locator(id).boundingBox();
  for (const width of [1400, 1000]) {
    await page.setViewportSize({ width, height: 700 });
    await openTrack();
    await button('Find lyrics').click();
    await page.locator('.result').first().waitFor();
    const gear = await box('#options'), side = await box(width > 1150 ? '#details' : '#dock');
    assert.ok(gear.x + gear.width <= width && gear.y + gear.height <= 700);
    assert.ok(side.y + side.height <= gear.y);
    await button('Options').click();
    await page.locator('#optionsDialog').waitFor();
    await page.keyboard.press('Escape');
    await page.reload();
    await page.locator('.row.current').waitFor();
  }
});

test('says so when Media Center refuses a change', async () => {
  await open('tracks=1&locked=1');
  await page.locator('#lyrics').fill('New');
  await button('Save').click();
  await message("didn't save the lyrics");
  assert.ok(await button('Save').isEnabled());
});

test('sorts, filters and moves by keyboard', async () => {
  await page.getByRole('button', { name: 'Name', exact: true }).click();
  assert.match(await page.locator('.row').first().innerText(), /Song 1\b/);
  await page.locator('#filter').fill('stallyns song 52');
  assert.equal(await page.locator('.row').count(), 1);
  await page.locator('#filter').fill('');
  await page.locator('.row').nth(1).click();
  await page.locator('#rows').press('End');
  await page.waitForFunction(() => document.querySelector('.row.current')?.innerText.includes('Song 60'));
});

test('a very large library stays quick', async () => {
  await open('tracks=50000');
  const start = Date.now();
  await page.locator('#filter').fill('song 49999');
  await page.locator('.row', { hasText: 'Song 49999' }).waitFor();
  assert.ok(Date.now() - start < 2000);
});
