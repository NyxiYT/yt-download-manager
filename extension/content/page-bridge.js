// Runs in YouTube's own JavaScript world (the manifest's "world": "MAIN") and answers the content
// script's few questions that only YouTube's scripts can: its config (visitor data), the player's
// caption list and caption token (and loading a track unseen), the audio and caption tracks it plays, the
// Appearance switch, opening a Short, the picture-in-picture window's previous and next buttons on
// Shorts, and whether leaving the tab opens picture-in-picture. Requests and answers are JSON strings in DOM events, which both worlds see
// synchronously. Only the operations below exist; nothing else is reachable.
(() => {
  // YouTube removes the picture-in-picture window's previous and next buttons for every Short. On Shorts
  // pages they stay and tell the content script, which picks the Short ('ysd-media': 'prev' or 'next').
  const media = navigator.mediaSession;
  const setAction = media?.setActionHandler?.bind(media);
  const onShorts = () => location.pathname.startsWith('/shorts/');
  const ours = {
    nexttrack: () => document.dispatchEvent(new CustomEvent('ysd-media', { detail: 'next' })),
    previoustrack: () => document.dispatchEvent(new CustomEvent('ysd-media', { detail: 'prev' })),
  };
  if (setAction) media.setActionHandler = (action, handler) => {
    if (action !== 'enterpictureinpicture') setAction(action, !handler && ours[action] && onShorts() ? ours[action] : handler);
  };
  // Chrome 142 and later open picture-in-picture by themselves when a tab playing a video is left. With a
  // handler of the page's they leave it to that: only if the user turned it on ('autoPip'); the browser's own
  // media controls still can.
  let autoPip = false;
  try {
    setAction?.('enterpictureinpicture', (d) => {
      if (autoPip || ['useraction', 'other'].includes(d.enterPictureInPictureReason)) player()?.querySelector('video')?.requestPictureInPicture().catch(() => {});
    });
  } catch { /* not supported here */ }

  // YouTube hands subtitles only to its own player now: its caption requests carry a proof token (pot) for the
  // video. The last one with a token is kept per video, from the page's request list, so a download can borrow it.
  const pots = new Map();
  try {
    new PerformanceObserver((list) => {
      for (const e of list.getEntries()) {
        if (!e.name.includes('/api/timedtext') || !/[?&]pot=/.test(e.name)) continue;
        const v = /[?&]v=([\w-]{11})/.exec(e.name)?.[1];
        if (v) pots.set(v, e.name);
      }
    }).observe({ type: 'resource', buffered: true });
  } catch { /* no observer: downloads try without a token */ }
  const player = () => document.querySelector(location.pathname.startsWith('/shorts/') ? '#shorts-player' : '#movie_player');

  const ops = {
    captionPot: (vid) => pots.get(String(vid)) || null,
    // The last way to the token: the player loads the track for a moment, unseen (its caption window and the CC
    // button kept as it was), which makes it ask with its token. Its captions and the viewer's caption settings
    // (YouTube keeps them in localStorage) go back to how they were.
    primeCaptions: (lang) => {
      const p = player();
      if (!p?.loadModule || !p.setOption || !/^[\w-]{1,32}$/.test(String(lang))) return false;
      const was = p.getOption?.('captions', 'track');
      const saved = Object.keys(localStorage).filter((k) => k.startsWith('yt-player-caption')).map((k) => [k, localStorage.getItem(k)]);
      const hide = document.createElement('style');
      hide.textContent = '.ytp-caption-window-container{visibility:hidden!important}.ytp-subtitles-button:not(.ysd-cc-stand-in){display:none!important}';
      // The CC button would show the track switched on: a copy of it as it is now stands in meanwhile.
      const cc = p.querySelector('.ytp-subtitles-button');
      const stand = cc?.cloneNode(true);
      if (stand) { stand.classList.add('ysd-cc-stand-in'); stand.removeAttribute('id'); stand.addEventListener('click', () => cc.click()); cc.after(stand); }
      document.head.append(hide);
      p.loadModule('captions');
      p.setOption('captions', 'track', { languageCode: String(lang) });
      setTimeout(() => {
        try {
          if (was?.languageCode) p.setOption('captions', 'track', was);
          else p.unloadModule?.('captions');
        } catch { /* the player has moved on */ }
        setTimeout(() => {
          for (const k of Object.keys(localStorage)) if (k.startsWith('yt-player-caption')) localStorage.removeItem(k);
          for (const [k, v] of saved) localStorage.setItem(k, v);
          hide.remove();
          stand?.remove();
        }, 300);
      }, 1200);
      return true;
    },
    // What the player plays and shows: the audio track's id ("251;" + its tags, base64-coded) and the caption
    // track on screen (null with captions off).
    tracks: () => {
      const p = player();
      const c = p?.getOption?.('captions', 'track');
      return {
        audio: String(p?.getAudioTrack?.()?.id || ''),
        caption: c?.languageCode ? { lang: String(c.languageCode), vss: String(c.vss_id || ''), tlang: String(c.translationLanguage?.languageCode || ''), tname: String(c.translationLanguage?.languageName || '') } : null,
      };
    },
    ytcfg: (key) => window.ytcfg?.get?.(String(key)),
    captions: () => document.querySelector(location.pathname.startsWith('/shorts/') ? '#shorts-player' : '#movie_player')
      ?.getPlayerResponse?.()?.captions?.playerCaptionsTracklistRenderer?.captionTracks || [],
    autoPip: (on) => { autoPip = !!on; return true; },
    shortsMediaKeys: () => {
      if (!setAction || !onShorts()) return false;
      for (const [action, fn] of Object.entries(ours)) {
        try { setAction(action, fn); } catch { /* not supported here */ }
      }
      return true;
    },
    // YouTube's own navigation to a Short (also in a tab in the background, where its arrows don't work).
    openShort: (vid) => {
      if (!/^[\w-]{11}$/.test(String(vid))) return false;
      document.querySelector('ytd-app')?.dispatchEvent(new CustomEvent('yt-navigate', { bubbles: true, composed: true, detail: { endpoint: {
        commandMetadata: { webCommandMetadata: { url: `/shorts/${vid}`, webPageType: 'WEB_PAGE_TYPE_SHORTS', rootVe: 37414 } },
        reelWatchEndpoint: { videoId: vid },
      } } }));
      return true;
    },
    // Same signal YouTube's Appearance menu sends; YouTube then reloads the page itself.
    ytAction: (detail) => {
      if (!/^yt-signal-action-toggle-dark-theme-(on|off|device)$/.test(detail?.actionName || '')) return false;
      document.querySelector('ytd-app')?.dispatchEvent(new CustomEvent('yt-action', { bubbles: true, composed: true, detail }));
      return true;
    },
  };

  document.addEventListener('ysd-page-request', (e) => {
    let out = null;
    try {
      const { op, args } = JSON.parse(e.detail);
      if (Object.prototype.hasOwnProperty.call(ops, op)) out = ops[op](...(Array.isArray(args) ? args : []));
    } catch {
      out = null;
    }
    document.dispatchEvent(new CustomEvent('ysd-page-response', { detail: JSON.stringify(out === undefined ? null : out) }));
  });
})();
