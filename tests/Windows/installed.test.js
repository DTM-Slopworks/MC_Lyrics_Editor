// Tests the installed plugin inside a native stand-in for Media Center, through Edge's debugging port,
// which build.yml opens with a policy, because Edge ignores the usual environment variable when run as administrator.
// Usage: node tests/Windows/installed.test.js <NativeHost.exe> <folder for pictures>
// It overwrites the current user's Lyrics Editor settings, so use a test PC.
const { spawn, execFileSync } = require('node:child_process');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { chromium } = require('playwright-core');

const [built, pictures] = process.argv.slice(2);
const bits = built.includes('x86') ? '32' : '64';
// The plugin finds Media Center's version in its path
const program = path.join(path.dirname(built), 'Media Center 35');
const exe = path.join(program, 'NativeHost.exe');
fs.mkdirSync(program, { recursive: true });
fs.copyFileSync(built, exe);
const folder = fs.mkdtempSync(path.join(os.tmpdir(), 'mc-'));
const settings = path.join(process.env.APPDATA, 'Lyrics Editor');
const pause = time => new Promise(resolve => setTimeout(resolve, time));
const command = word => fs.writeFileSync(path.join(folder, 'command.txt'), word);

async function until(what, check) {
  let last;
  for (const end = Date.now() + 20000; Date.now() < end; await pause(100)) {
    try { if (last = await check()) return last; } catch (error) { last = error; }
  }
  throw new Error(`Timed out: ${what} (${last})`);
}
const state = () => JSON.parse(fs.readFileSync(path.join(folder, 'state.json'), 'utf8'));
const skin = (back, text) => fs.writeFileSync(path.join(folder, 'skin.txt'), `ListBackColor=${back}\nListTextColor=${text}\nListSelectedBackColor=2f58b4\nListSelectedTextColor=ffffff\n`);

function desktopPicture(name) {
  fs.mkdirSync(pictures, { recursive: true });
  execFileSync('powershell', ['-NoProfile', '-Command', `Add-Type -AssemblyName System.Windows.Forms, System.Drawing;
    $s = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $b = New-Object Drawing.Bitmap $s.Width, $s.Height;
    [Drawing.Graphics]::FromImage($b).CopyFromScreen(0, 0, 0, 0, $b.Size); $b.Save('${path.resolve(pictures, `${name}-${bits}bit.png`)}')`]);
}

let started;
async function start(environment = {}) {
  started = Date.now();
  const host = spawn(exe, { env: { ...process.env, FAKE_MC_FOLDER: folder, ...environment } });
  host.stdout.on('data', data => process.stdout.write(`      host: ${data}`));
  host.stderr.on('data', data => process.stdout.write(`      host: ${data}`));
  const closed = new Promise(resolve => host.once('exit', resolve));
  return { host, closed, ...await connect() };
}

async function connect() {
  const browser = await until('the browser starts', () => chromium.connectOverCDP('http://127.0.0.1:9333'));
  const page = await until('the interface opens', () => browser.contexts().flatMap(context => context.pages()).find(p => p.url().includes('lyrics-editor.example')));
  page.setDefaultTimeout(15000);
  openPages = () => browser.contexts().flatMap(context => context.pages());
  await page.locator('.row.current').waitFor();
  return { browser, page };
}

let openPages = () => [];

(async () => {
  // Settings left by version 2
  fs.rmSync(settings, { recursive: true, force: true });
  fs.mkdirSync(settings, { recursive: true });
  fs.writeFileSync(path.join(settings, 'search.txt'), 'Example\r\nhttps://example.com/?q=[Artist]\r\nFalse\r\n');
  execFileSync('reg', ['add', 'HKCU\\Software\\J. River\\Media Jukebox\\Plugins\\Interface\\Lyrics Editor\\Options', '/v', 'INDENTSIZE', '/d', '3', '/f']);

  // Two skins with the same colors, which only the setting tells apart
  const skins = path.join(program, 'Skins', 'Standard View');
  fs.cpSync(path.join(__dirname, '../Shared/Skins'), skins, { recursive: true });
  const skinSetting = name => execFileSync('reg', ['add', 'HKCU\\Software\\J. River\\Media Center 35\\Properties', '/v', 'Standard View Skin', '/d', name, '/f']);
  skinSetting('Phone Booth');
  skin('22222d', '737c8d');
  let { host, browser, page, closed } = await start({ FAKE_MC_PLAYING: '1' });
  const lyrics = page.locator('#lyrics');
  const row = name => page.locator('.row', { has: page.getByText(name, { exact: true }) });
  const openTrack = async name => {
    // Rows far from the visible ones aren't there until the list is scrolled
    for (let top = 0; !await row(name).count() && top < 1200; top += 200) {
      await page.locator('#rows').evaluate((rows, top) => { rows.scrollTop = top; }, top);
      await pause(100);
    }
    await row(name).click();
    await page.waitForFunction(name => document.querySelector('[data-field=name]').value === name, name);
  };
  const ok = name => console.log('ok    ' + name);

  assert.equal(await page.locator('#count').innerText(), '40 tracks');
  assert.equal(state().skinning, 0);
  ok('loads in a native host and lists the tracks');

  await openTrack('Track 1');
  await lyrics.fill('Party on');
  await page.getByRole('button', { name: 'Indent +' }).click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value === '   Party on');
  ok("version 2's settings are used");
  await page.locator('#next').click();
  await until('lyrics are saved', () => state().tracks['Track 1'].Lyrics === '   Party on');
  ok('saves on moving to the next track');

  await openTrack('Track 2');
  await page.getByRole('button', { name: 'Spelling' }).click();
  await page.locator('#spelling button', { hasText: /^excellent$/ }).click();
  await page.locator('#save').click();
  await until('the correction is saved', () => state().tracks['Track 2'].Lyrics.startsWith('Be excellent to each other\r\n'));
  ok("Windows' spelling checker finds and corrects a mistake");

  await openTrack('Track 3');
  await page.locator('#copyBoth').click();
  await page.locator('#message', { hasText: 'Copied' }).waitFor();
  await lyrics.fill('');
  await page.getByRole('button', { name: 'Paste' }).click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value.startsWith('Rufus - Track 3'));
  ok('copies and pastes through the clipboard');

  // Zoe and Poughkeepsie are only known to Windows, and NASA is only right in the built-in list
  await lyrics.fill('WE MET ZOE\'S BAND IN POUGHKEEPSIE\nROLLIN WITH NASA IN MAY');
  await page.getByRole('button', { name: 'Capitals', exact: true }).click();
  await page.getByRole('menuitem', { name: 'Sentence case' }).click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value !== 'WE MET ZOE\'S BAND IN POUGHKEEPSIE\nROLLIN WITH NASA IN MAY');
  assert.equal(await lyrics.inputValue(), 'We met Zoe\'s band in Poughkeepsie\nRollin with NASA in may');
  ok("sentence case looks names up in Windows' spelling checker");

  await page.locator('#preview').click();
  await until('the track plays', () => state().playing.length === 41 && state().position === 40 && state().playing[40] === 'Track 3');
  await openTrack('Track 7');
  await page.locator('#preview').click();
  await until('another track plays', () => state().playing.length === 41 && state().position === 40 && state().playing[40] === 'Track 7');
  await page.locator('#return').click();
  // The stand-in starts 42 seconds into the track and plays on, however long the browser takes to start
  const latest = () => 43 + (Date.now() - started) / 1000;
  await until('the interrupted track goes on where it was', () => state().playing.length === 40 && state().position === 3 && state().state === 2 && state().time >= 42 && state().time <= latest());
  ok('previews tracks, and returns to the place in the track that was playing');

  await openTrack('Track 5');
  await lyrics.fill('Typed, then hidden');
  await pause(300);
  command('hide');
  await until('lyrics are saved on hiding', () => state().tracks['Track 5'].Lyrics === 'Typed, then hidden');
  command('show');
  await page.waitForFunction(() => document.querySelector('#save').disabled);
  ok('saves when Media Center hides it');

  await page.locator('#site').selectOption('Example');
  await page.locator('#searchSite').click();
  const site = await until('the site opens', () => browser.contexts().flatMap(context => context.pages()).find(p => p.url().startsWith('https://example.com/')));
  await site.waitForSelector('p');
  // Edge answers "Access is denied" when a site reaches for the plugin
  assert.equal(await site.evaluate(() => { try { return !!window.chrome?.webview?.hostObjects?.sync?.anything; } catch { return false; } }), false);
  await pause(1500);
  desktopPicture('lyrics-site');
  await site.evaluate(() => getSelection().selectAllChildren(document.querySelector('p')));
  await page.getByRole('button', { name: 'Use selected text' }).click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value.startsWith('This domain is for use'));
  ok('uses text selected on a lyrics site');

  await page.locator('[data-field=artist]').fill('Queen');
  await page.locator('[data-field=name]').fill('Bohemian Rhapsody');
  await page.locator('#find').click();
  await page.locator('.result').first().waitFor({ timeout: 40000 });
  console.log('      LRCLIB gave ' + await page.locator('.result').count() + ' results');
  await page.locator('.result').getByRole('button', { name: 'Use these lyrics' }).first().click();
  await page.waitForFunction(() => document.querySelector('#lyrics').value.length > 200);
  ok('finds lyrics on LRCLIB');
  await page.locator('#reload').click();
  await page.locator('[data-field=artist]').fill('Rufus');
  await page.locator('[data-field=name]').fill('Track 5');

  desktopPicture('dark');
  const button = () => page.evaluate(() => getComputedStyle(document.querySelector('#options')).borderImageSource);
  const first = await button();
  assert.match(first, /^url/);
  skinSetting('Phone Booth Twin');
  await until('the pictures follow the setting', async () => (await button()).startsWith('url') && await button() !== first);
  ok("draws with the skin's pictures, and tells apart skins with the same colors");
  const background = () => page.evaluate(() => getComputedStyle(document.querySelector('#lyrics')).backgroundColor);
  assert.equal(await background(), 'rgb(34, 34, 45)');
  skin('ffffff', '000000');
  await until('the colors follow the skin', async () => await background() === 'rgb(255, 255, 255)');
  await until('a skin without pictures leaves the colors', async () => await button() === 'none');
  await pause(500);
  desktopPicture('light');
  ok('follows a skin switched while it is open');

  await openTrack('Track 6');
  await lyrics.fill('Typed, then closed');
  await pause(300);
  command('close');
  assert.equal(await Promise.race([closed, pause(20000).then(() => 'still running')]), 0);
  assert.equal(state().tracks['Track 6'].Lyrics, 'Typed, then closed');
  await browser.close().catch(() => {});
  ok('saves and closes cleanly with Media Center');

  // The stand-in starts afresh, but the settings stay
  await pause(1500);
  ({ host, browser, page, closed } = await start());
  assert.equal(await page.locator('#site').inputValue(), 'Example');
  ok('remembers its settings after a restart');
  await page.locator('#preview').click();
  await until('the track plays', () => state().position === 40);
  await page.locator('#return').click();
  await until('the paused track is back where it was', () => state().playing.length === 40 && state().position === 3 && state().state === 1 && state().time >= 42 && state().time < 60);
  ok('returns to a paused track');

  // Other programs that hook into Edge can make it crash
  await openTrack('Track 8');
  await page.locator('#lyrics').fill('Typed, then crashed');
  await pause(300);
  execFileSync('powershell', ['-NoProfile', '-Command', `$found = @(Get-CimInstance Win32_Process -Filter "Name='msedgewebview2.exe'" |
    Where-Object { $_.CommandLine -like '*--webview-exe-name=*NativeHost.exe*' -and $_.CommandLine -notlike '*--type=*' })
    if ($found.Count -ne 1) { throw "$($found.Count) browsers" }
    Stop-Process -Id $found[0].ProcessId -Force`]);
  await browser.close().catch(() => {});
  ({ browser, page } = await connect());
  await until('lyrics are saved after a crash', () => state().tracks['Track 8'].Lyrics === 'Typed, then crashed');
  await openTrack('Track 9');
  await pause(500);
  desktopPicture('after-crash');
  ok('opens again when the browser crashes');

  await page.locator('#playlist').selectOption('Big');
  await page.locator('#count', { hasText: '3,000 tracks' }).waitFor();
  ok('loads a long playlist');
  const log = fs.readFileSync(path.join(process.env.LOCALAPPDATA, 'Lyrics Editor', 'log.txt'), 'utf8').trim();
  console.log(log.split('\n').slice(-25).map(line => '      log: ' + line).join('\n'));
  assert.match(log, /load took \d+ ms, \d+ ms of it in \d+ calls to Media Center/);
  command('close');
  await Promise.race([closed, pause(20000)]);
  console.log('All passed');
  process.exit(0);
})().catch(async error => {
  console.error('FAIL  ' + error.stack);
  for (const page of openPages()) {
    const about = page.evaluate(() => JSON.stringify({ visible: document.visibilityState, ready: document.readyState, width: innerWidth, height: innerHeight,
      message: document.querySelector('#message')?.innerText, html: document.body?.innerHTML.slice(0, 600) }));
    console.error('Page: ' + page.url(), await Promise.race([about.catch(String), pause(5000).then(() => 'does not answer')]));
  }
  try { const { playing, position, state: playback, time } = state(); console.error('Media Center:', { files: playing.length, position, state: playback, time }); } catch { }
  try { desktopPicture('failure'); } catch { }
  try {
    console.error(execFileSync('powershell', ['-NoProfile', '-Command',
      "Get-CimInstance Win32_Process -Filter \"Name='NativeHost.exe' or Name='msedgewebview2.exe'\" | ForEach-Object { $_.CommandLine.Substring(0, [Math]::Min(300, $_.CommandLine.Length)) }"], { encoding: 'utf8' }));
  } catch { }
  try { console.error(fs.readFileSync(path.join(process.env.LOCALAPPDATA, 'Lyrics Editor', 'log.txt'), 'utf8')); } catch { console.error('There is no log.'); }
  process.exit(1);
});
