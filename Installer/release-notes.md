The original Lyrics Editor, with fixes to run on current versions of Windows and Media Center. [The latest release](https://github.com/DTM-Slopworks/MC_Lyrics_Editor/releases/latest) is a complete rewrite and is the one to use, unless you want the original.

- Has a new setup, and saves its settings without needing administrator rights.
- The window has its original layout and icon toolbars again, follows Media Center's skin colors and grows with Windows' display scaling.
- Lyrics show their line breaks whatever kind the file uses.
- The window for adding a lyrics site shows its text boxes at every display scaling.
- Google is there as a lyrics site from the start, and opens in your normal browser.
- Lyrics sites you add are kept, and `https://` addresses work.
- Fixes Strip Brackets, Sentence case and Fix Line Feeds.

It needs .NET Framework 4.8, which Windows 11 and Windows 10 since version 1903 include. If you have version 3, uninstall that first. Windows may warn about an unknown publisher, because the setup isn't signed. If the plugin doesn't appear in Media Center, go to **Options > Services > Interface Plug-ins > Manage Interface Plug-ins** and turn on **Show in MC?** for it.

<details><summary>Credits and licenses of the parts made by others</summary>

```
Lyrics Editor 2.15.1 comes with these parts made by others:

- NetSpell, the spelling checker (NetSpell.SpellChecker.dll)
- The English dictionary (Dictionary\en-US.dic)
- Snippets from Cambia Research (in MC_Lyrics_Editor.dll)
- The star rating control (StarRating.dll), whose author isn't known
- ModifyRegistry, by Francesco Natali (in MC_Lyrics_Editor.dll)

The source code of all of it is at
https://github.com/DTM-Slopworks/MC_Lyrics_Editor/tree/v2.15.1

================================================================================
NetSpell (https://github.com/loresoft/NetSpell)
================================================================================

Copyright (c) 2003, Paul Welter

MIT License

Copyright (c) 2022 LoreSoft

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

================================================================================
The English dictionary, as it says itself
================================================================================

This dictionary is based on a subset of the original 
English wordlist created by Kevin Atkinson for Pspell 
and  Aspell and thus is covered by his original 
LGPL license.  The affix file is a heavily modified
version of the original english.aff file which was
released as part of Geoff Kuenning's Ispell and as 
such is covered by his BSD license.

LGPL: https://www.gnu.org/licenses/old-licenses/lgpl-2.1.html

================================================================================
Cambia Research snippets
================================================================================

// -----------------------------------------------------------
// What:    Snippets Class
// Author:  Steve Lautenschlager, Ph.D.
// Web:     http://www.CambiaResearch.com 
// Email:   steve@cambiaresearch.com
// Date:    09 jul 2005
// Version: 1.0
//
// Copyright (c) 2005 Cambia Research.  All Rights Reserved.
//
// This software may be used freely for any purpose provided this 
// exact notice (everything between and including the dashed 
// lines) accompanies the code or any part of it and that the 
// following conditions are accepted.
//
// This software is provided by the copyright holders and contributors
// "AS IS" and any express or implied warranties, including, but not
// limited to, the implied warranties of merchantability and fitness
// for a particular purpose are disclaimed. In no event shall
// the copyright owner or contributors be liable for any direct,
// indirect, incidental, special, examplary, or consequential damages
// (including, but not limited to, procurement of substitute goods or
// services; loss of use, data, or profits; or business interruption)
// however caused and on any theory of liability, whether in contract,
// strict liability, or tort (including negligence or otherwise)
// arising in any way out of the use of this software, even if advised
// of the possibility of such damage.
// -----------------------------------------------------------
```

</details>
