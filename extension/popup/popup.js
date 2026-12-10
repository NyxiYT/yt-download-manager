// Toolbar button popup: the two commands the userscript manager's menu used to offer (show the
// download toolbar, open the download history) for the current YouTube tab, the Download Manager's
// state, and a way into the settings.
// Lucide line icons (ISC license), as in the content script.
const ICONS = {
  toolbar: 'M5 3h14a2 2 0 0 1 2 2v14a2 2 0 0 1 -2 2h-14a2 2 0 0 1 -2 -2v-14a2 2 0 0 1 2 -2ZM3 15h18',
  history: 'M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8M3 3v5h5M12 7v5l4 2',
};

function icon(name) {
  const NS = 'http://www.w3.org/2000/svg';
  const svg = document.createElementNS(NS, 'svg');
  svg.setAttribute('viewBox', '0 0 24 24');
  svg.setAttribute('width', '20');
  svg.setAttribute('height', '20');
  svg.setAttribute('style', 'fill:none;stroke:currentColor;stroke-width:1.75;stroke-linecap:round;stroke-linejoin:round');
  svg.setAttribute('aria-hidden', 'true');
  const p = document.createElementNS(NS, 'path');
  p.setAttribute('d', ICONS[name]);
  svg.append(p);
  return svg;
}

function el(tag, props = {}, ...kids) {
  const e = document.createElement(tag);
  Object.assign(e, props);
  e.append(...kids.filter((k) => k != null));
  return e;
}

(async () => {
  const { settings = {} } = await chrome.storage.local.get('settings');
  const lang = YSD_PICK_LANG(settings.lang || 'auto');
  const T = (key, vars) => YSD_TR(lang, key, vars);
  document.documentElement.lang = lang;
  document.getElementById('version').textContent = chrome.runtime.getManifest().version;
  const settingsBtn = document.getElementById('settings');
  settingsBtn.textContent = T('settings');
  settingsBtn.addEventListener('click', () => chrome.runtime.openOptionsPage());

  const main = document.getElementById('main');
  const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
  const onYouTube = /^https:\/\/www\.youtube\.com\//.test(tab?.url || '');

  // Sends a command to the toolbar in this tab. A tab opened before the extension was installed (or
  // updated) has no toolbar yet: reload it, and the command applies after the reload.
  async function command(type) {
    try {
      await chrome.tabs.sendMessage(tab.id, { type });
    } catch {
      if (type === 'showToolbar') {
        const next = { ...settings, barHidden: false };
        await chrome.storage.local.set({ settings: next });
      }
      await chrome.tabs.reload(tab.id);
    }
    window.close();
  }

  if (onYouTube) {
    main.append(
      el('button', { className: 'item', type: 'button', onclick: () => command('showToolbar') }, icon('toolbar'), el('span', {}, T('menuShowToolbar'))),
      el('button', { className: 'item', type: 'button', onclick: () => command('openHistory') }, icon('history'), el('span', {}, T('menuOpenHistory'))),
    );
  } else {
    main.append(
      el('p', { className: 'note' }, T('popNoYoutube')),
      el('button', { className: 'primary', type: 'button', onclick: () => { chrome.tabs.create({ url: 'https://www.youtube.com/' }); window.close(); } }, T('popOpenYoutube')),
    );
  }

  // Download Manager app: only mentioned once it has been connected.
  const dm = await chrome.runtime.sendMessage({ type: 'dmStatus' }).catch(() => null);
  if (dm?.token) {
    document.getElementById('dm').hidden = false;
    document.getElementById('dm-label').textContent = T('dmTitle');
    const st = document.getElementById('dm-state');
    st.textContent = dm.running && dm.paired ? T('dmConnectedHint') : T('dmNotRunning');
    st.classList.toggle('ok', dm.running && dm.paired);
  }
})();
