# Design: YT Download Manager website

The locked design system for the website in `site/`. Every page shares it. Change it on purpose: this file is the rule.
Approved brief: "Keep a copy". A blue cassette, calm, exact, a little warm. Written 2026-12-10.

## System

- **Genre:** modern-minimal. **Theme material:** Hallmark *Dose*, adapted. Its translucent tinted plastic becomes the cassette shell, its pharmacy label becomes the cassette's paper J-card, and its one green becomes the icon's blue.
- **Axes:** light / grotesk-sans / chromatic-blue, with a designed dark ("night") ground. Posture: committed but quiet.
- **Signature:** the cassette's two reels. They turn only while something is being saved: in the Download button when it's pressed, and nowhere else.
- **Pictures:** real screenshots from `docs/images/` (toolbar, quality picker, app window, installer, Shorts menu, history, settings). The film in them is Blender's (*Big Buck Bunny*, CC BY 3.0, credited in the footer). No creators' thumbnails, no YouTube logo, no red, no play triangles.

## Colour

Six named colours. Every other value comes from them through `color-mix()` or opacity.

| Name | Light | Night | Role |
|---|---|---|---|
| **Leader** | `#FAFAF8` | `#0F131B` | The page ground. Named for the clear leader at the start of a tape. Near-white, not cream. |
| **Ink** | `#121826` | `#E9EDF5` | Text, icons, the statement band. Blue-black, never pure black. |
| **Record blue** | `#2F6BF0` | `#2F6BF0` | The one accent: the primary button fill, focus, selection, the reel and ring in the Download moment. Text links use `#2558D6` in light and `#7FA6FF` at night. |
| **Shell** | `#DCE7FF` at 62% | `#DCE7FF` at 14% | Translucent cassette plastic: hero tray, download cards, the tape shelf. A surface, never a signal. |
| **Card stock** | `#F2ECDF` | `#F2ECDF` | The paper J-card label. It is the only warm surface and stays paper at night, the way a label looks under a lamp. |
| **Ferric** | `#3A2B24` | `#5A4538` | Magnetic-tape brown. Only the tape ribbon inside the cassette drawing uses it. |

- **Supporting values:**
  - Muted text: `#556070` light, `#9AA3B5` night.
  - Hairline: Ink at 10%.
  - Raised surface at night: `#161B25`.
  - Success uses the app's own "Connected" green, only inside screenshots. There is no red anywhere; a failed state is grey.
- **Contrast (WCAG AA, checked):**

  | Pair | Ratio |
  |---|---|
  | Ink on Leader | 16.97 |
  | Muted on Leader | 6.10 |
  | White on Record blue | 4.69 |
  | Link `#2558D6` on Leader | 5.83 |
  | Ink on Card stock | 15.06 |
  | Muted on Card stock | 5.42 |
  | Night ink | 15.85 |
  | Night muted | 7.33 (6.80 on the raised surface) |
  | Night link | 7.79 |
  | Record blue against night ground, as a UI boundary | 3.97 |

## Type

- **Schibsted Grotesk** (variable, self-hosted from Fontsource) for everything people read. It's a news grotesk with sharp, slightly condensed shapes: exact without being cold. One family for headings and text; hierarchy comes from size and colour, not weight.
- **JetBrains Mono** only where the app itself shows a figure or a name:
  - resolutions (`4320p`, `2160p60`)
  - file names (`YTDownloadManager-Setup-x64.exe`)
  - versions and dates in the changelog
  - commands in code blocks
  - the J-card labels

  Never for nav, buttons, section labels or table heads.
- **Weights:** 400 for text, 500 for headings, labels and buttons. No 600–900. No italics for emphasis, no all caps, no tracked labels, no single accented word in a heading.
- **Scale** (classic typographic scale, px):

  | Role | Desktop | Phone | Line height | Tracking |
  |---|---|---|---|---|
  | Display (home hero only) | 72 | 44 | 1.02 | -0.02em |
  | H1 (other pages) | 48 | 36 | 1.06 | -0.015em |
  | H2 | 36 | 28 | 1.1 | -0.01em |
  | H3 | 24 | 21 | 1.25 | 0 |
  | Lead | 21 | 18 | 1.5 | 0 |
  | Body | 18 | 17 | 1.6 | 0 |
  | Small, captions, table text | 16 | 15 | 1.5 | 0 |
  | Mono figures and labels | 15 | 14 | 1.5 | 0 |

- **Measure:** 68 characters at most for body text. Headings use `text-wrap: balance` and paragraphs use `text-wrap: pretty`.
- **Copy:**
  - Sentence case; headings end without a full stop.
  - Plain active verbs.
  - Every fact comes from README.md, CHANGELOG.md or PRIVACY.md.
  - Hero: a headline of 7 words or fewer, one sentence, two actions.

## Space, grid, radius

- **Spacing** (4px base): 4, 8, 12, 16, 24, 32, 48, 64, 96, 128.
  - Section gap: 128 desktop, 96 at 960 and below, 64 on phones.
  - Inside a group the gap is always smaller than between groups.
- **Grid:** container 1200 wide, centred, capped. Gutters: 48 desktop, 32 at 960, 20 on phones. 12 columns, 24 gap. At 1920 only the outer margin grows.
- **Breakpoints:** 640, 960, 1280, built mobile first and tested from 360 up.
- **Radius** follows nesting (an inner radius is the outer radius minus the padding, never below 4):

  | Element | Radius |
  |---|---|
  | Keys and tags | 6 |
  | Controls and inputs | 10 |
  | Surfaces, screenshots and code blocks | 14 |
  | The cassette shell and large plastic trays | 20 |

  Pills appear only on the "Recommended" tag.
- **Depth:**
  - Surfaces at night separate by lightness steps and hairlines.
  - In light mode, only plastic objects and screenshots lift, on a soft shadow tinted from their own colour.
  - No grey drop shadow under cards, no glows, no gradient washes.
  - The one gradient is the glint along the top edge of plastic.

## Components

Built once, used everywhere. Each control has the same eight states: default, hover, focus-visible, active, disabled, loading, selected and visited, where they apply.

- **Nav:**
  - The cassette icon and the wordmark "YT Download Manager" on the left.
  - Features, Download, Changelog and Help in the middle.
  - One "Download" button on the right.
  - Height 64; sticky with a solid Leader ground and a hairline below it once scrolled. No glass, no blur.
  - Phones: icon, Download, and a menu button that opens a plain sheet. The current page's link is marked with a 2px Record-blue underline.
- **Buttons:**
  - *Primary*: moulded Record-blue plastic, 52px tall (44px in the nav), radius 10, 1px darker rim and a 3px foot. It sinks 3px when pressed.
  - *Secondary*: clear plastic with the same shape and an Ink-at-14% rim.
  - Text links underline on hover. Only one primary per screen.
- **Download card:** a Shell plastic tray (radius 20).
  - Inside: a Card-stock J-card label (radius 10) carrying the file name in mono, then what it's for ("Most Windows PCs") and the file's direct link.
  - The 64-bit card carries the "Recommended" tag.
  - Used on Download and in the home's closing section.
- **Tape (shelf item):** a small translucent cassette in Shell, with a J-card label naming one kind of file and its real options. For example, "Audio" with "MP3, M4A, Opus or WAV, with cover art". There are five on the home shelf: video, audio, thumbnail, subtitles, screenshot.
- **Feature row** (no feature cards):
  - The title is H3 in Ink.
  - One line follows in Muted, on a hairline-separated row.
  - Rows group under an H2, with one real screenshot beside the group.
- **Code block:**
  - Ink surface at night and in light alike, radius 14.
  - JetBrains Mono 15, a language name in Muted, and a "Copy" button.
  - The button says "Copied" for 2 s.
  - Used for Scoop, checksums and Linux paths.
- **Step:** numbered 1 to 8 (a real sequence), the instruction in Body, its screenshot below. Install steps only.
- **Release entry:**
  - The version and date sit in mono in a left column that sticks while scrolling.
  - Added, Fixed and Changed groups sit on the right.
  - The newest entry carries its download link.
- **FAQ item:** a native `<details>` with the question as H3. The answer opens without animation. The page has deep links to each item.
- **Statement band:** a full-width Ink band with one sentence in Display size and one line in Shell tint. Used once, on Home.
- **Footer:**
  - Wordmark and one line ("Free YouTube downloader for Windows. MIT license.").
  - Link columns: Product, Help, Project, Legal.
  - The legal line ("Only download videos you're allowed to. Not affiliated with YouTube or Google.") and the film credit.

## Motion

Only two things move by themselves or in answer to a press. Everything else is still.

1. **Download press (the signature):**
   - The button sinks 3px (120 ms).
   - The two reels in its cassette icon turn one and a half times (900 ms, `cubic-bezier(.2,.8,.2,1)`).
   - A 2px Record-blue line fills once along the button's foot.
   - The label reads "Saving YTDownloadManager-Setup-x64.exe" for 2 s, then returns.
   - The download starts at once; nothing waits for the animation.
2. **Hero reveal, once on load:** the real quality picker (from `download-video.jpg`) opens over the real toolbar screenshot (`toolbar.jpg`, the same frame). It's a 600 ms clip reveal from the camera button upward, starting 400 ms after first paint.

- **Hover:** a colour or surface step only (120 ms). No scale, no lift, no scroll reveals, no parallax, no smooth-scroll library, no custom cursor, no looping animation.
- **Animated properties:** only `transform`, `opacity` and `clip-path`. Never `transition: all`.
- **Reduced motion, or no JavaScript:** the picker is shown open, the reels stay still, and the label still changes.

## Pages (wireframes, desktop and phone)

The phone layout is the same content in one column, in reading order; a screenshot always comes after its text.

**Home**: the shelf of tapes is the page's one rich moment, alongside the hero screenshot. About 400 visible words.
```
[icon YT Download Manager]   Features  Download  Changelog  Help   [Download]
+---------------------------------------------+------------------------------+
| Save YouTube videos to your PC              |  real toolbar screenshot     |
| A download button under every video,        |  quality picker opens once   |
| in up to 8K.                                |  (Big Buck Bunny frame)      |
| [Download for Windows] [Get the extension]  |                              |
| Free and open source. Version 1.13.5,       |                              |
| 7 December 2026.                            |                              |
+---------------------------------------------+------------------------------+
  What you can save              (H2, left)
  [tape: Video] [tape: Audio] [tape: Thumbnail] [tape: Subtitles] [tape: Screenshot]
+-------------------------+--------------------------------------------------+
| Two parts that work     |  app window screenshot ("Connected")             |
| together (H2)           |  extension -> app -> your folder, 3 short lines  |
+-------------------------+--------------------------------------------------+
  Try it                         the real toolbar, clickable, no tour, no cursor
+-------------------------+--------------------------------------------------+
|  Shorts menu screenshot |  Keeps going / Your video comes first /          |
|                         |  Updates itself / Members and age-restricted     |
+-------------------------+--------------------------------------------------+
#################### No ads, no account, no tracking ####################  (Ink band)
  Get it for Windows   [download card: 64-bit, Recommended]   Linux? Extension only
[footer]
```
Phone: hero text, buttons, then the screenshot. The shelf becomes a 2-column grid of tapes, with the fifth tape spanning the full width.

**Features**: every README feature, grouped.
```
Features (H1)   one lead line
+-----------+--------------------------------------------------------------+
| Downloading|  H2 Downloading        [screenshot: quality picker]          |
| The app    |  row: Up to 8K ... / row: YouTube to MP3 ... / 9 rows         |
| Watching   |  H2 The app            [screenshot: settings]                 |
| (sticky    |  10 rows                                                      |
|  anchors)  |  H2 Watching           [screenshot: Shorts / history]         |
+-----------+--------------------------------------------------------------+
```
Phone: the anchor list becomes a row of three links under the H1.

**Download and install**:
```
Download (H1)   Version 1.13.5, 7 December 2026. What's new ->changelog
[card 64-bit, Recommended] [card 32-bit] [card Extension only]
Userscript and SHA256SUMS.txt as two text links below
"Is my Windows 64-bit?" (details)
Install on Windows (H2)   steps 1-8, each with its screenshot, two columns of text|image
Install with Scoop (H2)   code block
Linux (H2)                steps 1-5, Snap and Flatpak notes, code block
If Windows warns you (H2) SmartScreen: More info, then Run anyway; checksum code blocks
System requirements (H2)  table; tested platforms table; browsers table
```
Phone: the cards stack, the 64-bit card first. Tables scroll inside their own frame, never the page.

**Changelog**: built from `CHANGELOG.md` at build time.
```
Changelog (H1)   Every release since 1.6.0. Older files on GitHub releases.
+--------------+-----------------------------------------------------------+
| 1.13.5       | Added: ...                                                |
| 7 Dec 2026   | Fixed: ...                                                |
| [Download]   | Changed: ...                                              |
+--------------+-----------------------------------------------------------+
| 1.13.4 ...   |                                                           |
```
Phone: the version and date sit above each entry, without the sticky column.

**Help**: FAQ, troubleshooting, repair and uninstall.
```
Help (H1)   Can't find it? Report a bug / Start a discussion (text links)
FAQ: 8 <details> items (deep-linkable)
Troubleshooting (H2): problem | fix table (8 rows)
Repair or uninstall (H2): text + installer screenshots
```
**Privacy**: `PRIVACY.md` as a single readable column, with the last-updated date. **404**: one line and links home and to Download.

## Template check (frontend-design self-critique)

These defaults came up in the first plan and were changed:

- **Cream paper with a dark serif and a clay accent:** the first ground was warm paper (`#F6F3EC`). It moved to near-white Leader, and the warmth now lives only in the J-card labels, where it means "paper you wrote on".
- **Near-black with one bright accent at night:** the night ground is blue-black, and Record blue stays a button fill, used rarely, not a neon signal. The labels stay warm paper.
- **The SaaS card kit:** no grid of identical feature cards. Features are hairline rows next to real screenshots. Radius follows nesting, and there are no grey shadows.
- **Template chrome:** no eyebrows, all caps, middle-dot meta or `→` appended to links. Mono appears only where the app shows a real figure, never as a generic small-label face.
- **Numbered markers:** used only for the install steps, which are a real sequence.
- **Fade-up on every section:** removed. There are two moments, and both are tied to the product.
- **Mirror test:** another downloader's site would not get a shelf of labelled cassettes or reels that turn when you click Download. Both come from this app's own icon.

## Implementation notes (for Phase 5)

- **Stack:** Astro static with no React. Small vanilla scripts handle the hero reveal, the Download moment, copy buttons, the theme toggle and the Try-it toolbar.
- **Content source:** CHANGELOG.md, README.md and PRIVACY.md are read at build time, and the version comes from the newest changelog entry.
- **Tokens:** they live in `site/src/styles/tokens.css` under the names above (`--color-leader`, `--color-ink`, `--color-record`, `--color-shell`, `--color-card`, `--color-ferric`).
- **Theme:** follows the system's light or dark setting, plus a toggle in the footer.
