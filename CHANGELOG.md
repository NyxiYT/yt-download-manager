# Changelog

All notable changes to Tapedeck (called YT Download Manager until 1.14.0) are listed here. Versions follow
[semantic versioning](https://semver.org): `MAJOR.MINOR.PATCH`.

## [1.16.0] - 2026-12-30

### Added

- A switch in the toolbar's ⋮ menu, "Picture-in-picture when you leave the tab". It is off until you turn it on,
  and a change applies to every open YouTube tab.

### Fixed

- Newer Chrome versions open picture-in-picture by themselves when you leave a tab with a playing video. On
  YouTube it now opens only when you click its button, unless you turn the new switch on.

## [1.15.1] - 2026-12-11

### Changed

- The app's switches slide and fade when you turn them on or off, and its dropdowns fade their colours, turn
  their arrow and fade the list in. With Windows' animation effects off, they change at once as before.
- The website's theme switch (Light, Dark, System) slides its highlight to the choice.

### Fixed

- A second click on one of the app's dropdowns opened its list again instead of closing it.
- Uninstalling could leave the desktop shortcut behind when Windows still held it open for a moment.

## [1.15.0] - 2026-12-11

### Added

- The camera in the toolbar opens a panel with a preview of the frame before you save it. The preview follows
  the video while it plays and after a seek; Save keeps the file name and the place it is saved to.
- On a copy-protected video the screenshot panel says that its frames can't be saved.

### Fixed

- Toolbar panels almost touched the button under them. They now keep an 8 px gap.

## [1.14.0] - 2026-12-10

### Changed

- New name: the app and the browser extension are now called Tapedeck. Your settings, downloads and the
  connection between the extension and the app stay as they are, and the Start menu and desktop shortcuts are
  replaced with ones under the new name. The installer files keep their names.
- The extension and the app have a new look, in light and dark: calmer colours, line icons, and a status chip
  that only colours its dot.
- Each setting has one place. The extension's settings are in the toolbar's ⋮ menu on YouTube; the options
  page and the moon button are gone (the theme is under ⋮ > Appearance). The app's tray menu has Open and Exit;
  the download folder and Start with Windows are in its window.
- The app's window is about 110 px shorter: the download folder and the browser share one card.
- The website's Download buttons, in the menu bar, the page and the footer, show the app's cassette, filled.
- The website's setup section starts with three download cards: Windows 64-bit (recommended), Windows 32-bit,
  and the extension on its own, each naming its file.

### Fixed

- YouTube's newer bot check ("Sign in to confirm you're human") showed yt-dlp's raw message. It now gets the
  same clear message as "confirm you're not a bot", and the same sign-in retry.

## [1.13.5] - 2026-12-07

### Added

- Videos with several audio tracks (dubbed, original, audio description) download with the track the player is
  playing, video and audio alike. When that track can't be had in the chosen format, the download stops with a
  clear message instead of taking another language.
- The subtitle picker starts on the track on screen, translated when the player translates it, and tells
  automatic captions from the uploader's own.

### Fixed

- Downloading subtitles could switch the player's captions on for a moment (the CC button and caption window
  flickered). The extension now asks without the player first, reuses a token the player already has, and only
  then lets it load the captions unseen, with the CC button, the captions and the caption settings as they were.
  A track fetched once in a page isn't fetched again.
- Shorts: one scroll, swipe or arrow key could move two Shorts, and in YouTube's new carousel layout the
  Download button beside a Short and the player's shape didn't follow the Short on screen. Every step now
  moves one Short, in both layouts.
- "Add to browser" opens the extensions page of your default browser, or of an installed supported browser
  when the default isn't one, in a new tab of the window that's already open instead of a new window.
- The website could freeze in smaller windows.

### Changed

- Releases build, smoke-test both installers and publish in a few minutes; the full compatibility runs (every
  Windows version, Linux distribution and browser) moved to pull requests, a weekly run and manual runs.

## [1.13.4] - 2026-11-29

### Fixed

- Age-restricted videos listed only up to 1080p (or 360p) for signed-in users, even when the video has 4K. YouTube
  turned away the TV app the app asked as ("The page needs to be reloaded"); it now asks as the TV app yt-dlp uses
  for signed-in users, and gets every quality up to 4K.

## [1.13.3] - 2026-11-29

### Fixed

- Subtitles failed with "connection interrupted" (with the app) or came out empty (without it), on every video
  and Short since late November 2026: YouTube now gives subtitles only to its own player, whose requests carry a
  proof token, and answers others with "429 Too Many Requests" or an empty file. The extension now asks the way
  the player does, with its token (letting the player load the captions for a moment when it has none yet), and
  hands the file to the app to save, as it does with screenshots. An app from before this version can't take the
  file; the browser saves it then.

## [1.13.2] - 2026-11-28

Everything in 1.13.0 (1.13.0 and 1.13.1 were not published), and:

### Fixed

- Installing or updating could fail on Windows on ARM ("the installer failed"): setup removed its spare copy of
  yt-dlp while Windows still held it. It now tries again, and a copy left behind no longer stops the install.

## [1.13.0] - 2026-11-28

### Added

- An **Embed cover art** switch in the audio picker, for MP3 and M4A (the formats with a place for a picture).
  On, the file gets the video's thumbnail as YouTube has it: its largest size, in its own shape (a Short's is
  upright), not cropped or encoded again. Off, the file has no picture. The choice is remembered. M4A files can
  have cover art now; MP3 files had it always. The app no longer saves the picture as a file of its own on the
  way.
- The app installs new versions by itself, from this version on: once it finds one, it waits until nothing is
  downloading, then updates quietly and keeps running in the tray. Settings and the download queue stay.
  `"autoUpdate": false` in `settings.json` turns this off; then the notification asks first, as before.

### Changed

- The quality labels in the video picker (8K, 4K, 2K, HD) are drawn in the theme's red, which is easier to read:
  the bright red they had was too faint against the menu (3.5:1 in dark mode, below what WCAG asks for small text).
- The icon is blue, in the colours of the website: the same cassette, in flat colours, everywhere it shows (the
  app, its window and tray icon, the installer, the Start menu, the extension and the userscript), and in the
  README's pictures.

### Fixed

- One scroll on Shorts could skip a Short. A step whose scrolling was cut short (by the browser's own scrolling
  when a touchpad swipe started a little sideways, for one) left the next scroll counting from a Short that never
  showed, so it moved two; and a slow roll of the mouse wheel or the last ticks of a free-spinning wheel counted
  as new scrolls. Now each scroll moves one Short: a wheel notch, a quick flick, a slow roll, a touchpad swipe
  with all its momentum, a free-spinning wheel until it stops. Swiping again while the momentum still runs moves
  on, and scrolling back turns around at once. Scrolls, arrow keys and clicks in quick succession each move one
  Short, in turn; an arrow key held down goes from Short to Short as each arrives. With the userscript and the
  extension both on, only one of them moves.

## [1.12.0] - 2026-10-13

### Fixed

- Another program on the PC could pose as the app while the app wasn't running (by taking its local port) and
  receive the browser's YouTube sign-in. The app now proves itself with a key its installer shares only with
  the extension next to it, and the browser checks that before it connects, before it sends its access token,
  and every time before it hands over the sign-in. An app from before this version still gets downloads, but
  never the sign-in. The sign-in itself is now only the cookies YouTube needs for it, plus `PREF`.
- When the app fetches yt-dlp, FFmpeg or Deno itself (installed without the setup program) and can't read the
  published checksum, it no longer uses the download unchecked. The window says the tools couldn't be
  installed and offers **Try again**.
- The app no longer looks for FFmpeg in `C:fmpeg` or Chocolatey's shared folder, where any account on the PC
  can put a program. It still finds FFmpeg on `PATH`, in Program Files, from winget or Scoop, and in a folder
  you set yourself (`ffmpegDir` in `settings.json`).
- Two downloads with the same title that finished at the same moment could pick the same file name, and one
  of them failed (or removed the other's half-saved file). Each now gets its own name (`Title.mp4`,
  `Title (2).mp4`) and saves under a temporary name of its own first.
- A file that was being saved when the app or the PC stopped no longer stays in the download folder as
  `….partial`: the app removes it when it starts again, or when you press **Retry**.
- A download from an HLS stream (the finished video+sound streams some signed-in videos get) that YouTube
  changed while it was paused or refused could continue with segments of the new version after those of
  the old one. It now starts that stream over, once.
- An HLS stream with a very long segment list (a stream of many hours) was cut short after the first 4 MB of
  the list, without a word. The app now reads lists up to 32 MB whole and hands longer ones to yt-dlp.
- Screenshots of 4K and 8K videos that the app saves for you could be too big (more than about 22 MB) and
  failed. They now go to the app as they are, up to 64 MB.
- With finished downloads on a slow, sleeping or disconnected drive (a network folder, a USB disk), every
  look at the download list waited for that drive, and running downloads waited with it. The app now
  checks whether finished files are still there at most every 10 seconds, without holding anything up.
- The app downloads streams itself again. Since 1.11.0 it handed every one to yt-dlp, which still finished the
  download but without the app's own parallel pieces and its slowing down while a video plays. With the app's
  downloader, three downloads at once peak at about 240 MB (1.10.0: 340 to 440 MB), not at 150 MB as the notes
  for 1.11.0 said.
- A file whose path would be longer than Windows allows (260 characters, a long title in a deep folder) failed
  at the very end with "Something went wrong". The title is now cut short to fit; in a folder so deep that
  nothing fits, the file is saved anyway.
- A connection that drops while a video is being looked up now waits and tries again, as one that drops
  during the download does. It used to fail the download.
- In Windows' list of installed apps, the install date was written in the calendar of the user's region
  (Hijri, Thai, Persian) instead of the Gregorian calendar Windows expects.
- The preview player says when the browser can't play a file (Opera on Linux has no H.264, for one) instead of
  showing a black picture.
- A video titled like a Windows device name that wasn't recognized as one yet (`COM¹`, `CONIN$`, `CON .txt`)
  is saved with a `_` in front, as `CON` already was. It used to fail to save.
- On Linux and other systems without the Windows app, its entry in the extension's menu says that the app is
  for Windows, instead of asking to install it.

### New

- A switch in the app's window, **Use my YouTube sign-in when YouTube suspects a bot** (off unless you turn it
  on): when YouTube answers a download with "Sign in to confirm you're not a bot", the app tries it again with
  your browser's YouTube sign-in, the way it does for age-restricted videos. YouTube then sees that download
  as made with your account.
- The app's window sets how many downloads run at once (1 to 4, 2 as before) and an optional speed limit for
  all of them together (1 to 50 MB/s, or no limit). The limit holds whether or not a video plays in the
  browser; a playing video can still slow downloads further. Both are kept in `settings.json`
  (`maxDownloads`, `speedLimitMBps`).

- **Advanced** at the bottom of the app's window: turn the check for new versions off or on, and use your own
  copy of yt-dlp instead of the built-in one. Both used to need an edit of `settings.json`.

### Changed

- The installers carry exact, checked builds of yt-dlp, FFmpeg, Deno and Node.js (listed in
  `manager/components.lock.json`) instead of whatever was newest on the day of the build, and the app fetches
  the same builds when a tool is missing. FFmpeg for 64-bit Windows now comes from a release branch (9.0) of
  BtbN's builds; 32-bit Windows keeps yt-dlp's build, since nobody makes a release build for it. yt-dlp still
  updates itself.
- Updates of the app are signed: each release's `SHA256SUMS.txt` comes with `SHA256SUMS.txt.sig`, and the app
  installs a new version only when that signature matches the key built into it. A changed release page or
  download server can't hand it another installer.
- Screen readers: the app's switches are check boxes that say whether they are on (in Windows' language, not
  an English "on"/"off"), its progress bars are progress bars with a percentage, and its colored buttons are
  buttons.
- The prompt that asks whether a browser may connect names the program that really asked (for example
  `Google Chrome (C:\...\chrome.exe)`), not only the name the request gives itself. It no longer takes the
  keyboard from the window you're typing in, Enter and Esc both answer "Don't allow", and **Allow** can be
  clicked only after a second. Requests from sandboxed frames and local files (`Origin: null`) are refused.
- Before a release is published, it is installed and run on Windows 11 (also on ARM) and Windows Server 2022
  and 2025, and the extension in Chrome, Edge, Chromium, Brave, Opera and Vivaldi on Ubuntu, Debian, Fedora,
  Arch and Linux Mint. A release that fails any of it isn't published.
- New versions show up within minutes. Besides every 12 hours, the app looks for one when it starts, when its
  window or tray menu opens, when the browser uses it (at most every 10 minutes), and when Windows wakes up or
  goes back online. A check reads only where GitHub's "latest release" link leads; the release itself is read
  only when that version is new.

## [1.11.0] - 2026-10-10

### Changed

- The app needs much less memory while it downloads and gives it back afterwards. Three downloads at once
  now peak at about 150 MB instead of 340 to 440 MB, and the app goes back to about 25 MB instead of
  staying at 120 to 260 MB.
- Big Picture: the player glides into the corner and back smoothly, also while YouTube's page is busy.
  Scrolling no longer measures the page on every frame.
- Download progress bars move without re-laying out the page.
- The toolbar under the video is transparent, so YouTube's ambient mode glow shows through it.
- A minute after it was last used, the app hands its memory back to Windows: about 1.5 MB instead of 9 MB
  while it waits in the tray, and instead of 15 to 27 MB after downloads.
- The extension no longer starts its background script for pages on other sites. It listens to tabs only
  while an update waits for the YouTube tabs to close.
- The README and the website say plainly that the Windows builds are not code-signed, and how to check a
  download against `SHA256SUMS.txt`.

## [1.10.0] - 2026-10-04

### New

- The app speaks the same ten languages as the extension: English, German, Spanish, French, Italian,
  Portuguese, Polish, Russian, Japanese and Chinese. Its window has a language choice; **Automatic** follows
  Windows.
- A new look for the app window: each part on its own rounded card, the browser connection as a colored
  badge, a Windows 11 style switch and a dropdown in the window's own colors. The tray menu follows light or
  dark mode as well, with rounded corners on Windows 11.
- Extension options: the language dropdown uses the page's colors, with its own arrow and more room on the
  right. The connection to the app shows as a badge, with the app's version next to it.

## [1.9.0] - 2026-10-03

### New

- The app updates itself. It asks GitHub for a new release at most every 12 hours; when nothing changed, GitHub
  answers without any content. A new version shows up as a notification, at the top of the tray menu and in the
  app window. One click downloads it, checks it against the release's checksums, installs it and restarts the
  app. Settings and the download queue stay.
- The browser extension updates itself with the app: when the app brings a newer copy, the extension reloads
  itself once no YouTube tab is open. No more reload button in `chrome://extensions`.
- Install with Scoop: `scoop bucket add nyxiyt https://github.com/NyxiYT/yt-download-manager`, then
  `scoop install nyxiyt/yt-download-manager`. Every release updates the Scoop manifest and prepares the winget
  manifests.
- `YTDownloadManager-Setup-x64.exe --quiet --start` starts the app after a quiet install (`--open` opens its window).

### Fixed

- When the app was restarted while a program it had started was still running, it could come back on another
  port, and the browser lost the connection to it. Programs the app starts no longer hold on to its port.

## [1.8.0] - 2026-10-02

### New

- Download videos in up to 8K quality. With the app running, the quality list shows every resolution YouTube
  offers for the video, up to 4320p (8K), including videos that only have VP9 or AV1 at high resolutions.
- HDR videos stay HDR, and at the same resolution 60 fps is picked over 30 fps.
- The highest quality is selected for you. A quality you picked before is kept where a video has it; otherwise
  the next lower one is used.
- The quality label shows 8K for 4320p.

### Fixed

- Many videos only offered up to 1080p although YouTube has 1440p, 4K or 8K for them. The list came only from
  what YouTube gives the browser directly, which often leaves out the high-resolution streams.

## [1.7.1] - 2026-10-02

### Fixed

- Uninstalling removes everything the app put on the PC: besides its program, settings, logs, tools and
  registry entries, now also the entries Windows adds for its autostart and its `ytdm:` links, its tray icon
  setting, and files that were still in use at that moment (they go a few seconds later).
- Temporary and cache files of yt-dlp and Deno now stay in the app's own folder instead of Windows' temp
  folder and `%LOCALAPPDATA%\deno`, so uninstalling removes them too.
- Opening the installer and closing it without installing no longer leaves an empty folder behind.

## [1.7.0] - 2026-10-02

### New

- The app and its installer follow Windows' light or dark mode, title bar included.
- Opening the installer again on a PC that has the app offers **Update** (a newer version) or **Repair**
  (the same version), and **Uninstall**, which asks once more before removing anything.
- `YTDownloadManager-Setup-x64.exe --uninstall --quiet` removes the app without a window, for scripts.

## [1.6.0] - 2026-10-02

The first public release.

### New

- Installer for 32-bit Windows (`YTDownloadManager-Setup-x86.exe`). It brings 32-bit versions of yt-dlp,
  FFmpeg and Node.js.
- Picture-in-picture for Shorts keeps the video's shape when you drag the window's outer border, too.
  This needs the app to be running.
- The browser extension and the userscript are also available as separate downloads, for browsers
  without the app.
- The userscript updates itself from the latest release.

### Improved

- The installer checks every bundled tool against its official checksum and fetches it again when an
  older copy no longer matches.

### Fixed

- Resizing the Shorts picture-in-picture window from Chrome's own border no longer changes only one side.

[1.13.5]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.13.5
[1.13.4]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.13.4
[1.13.3]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.13.3
[1.13.2]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.13.2
[1.13.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.13.0
[1.12.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.12.0
[1.11.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.11.0
[1.10.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.10.0
[1.9.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.9.0
[1.8.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.8.0
[1.7.1]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.7.1
[1.7.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.7.0
[1.6.0]: https://github.com/NyxiYT/yt-download-manager/releases/tag/v1.6.0
