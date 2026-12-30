// Leaving the tab opens picture-in-picture only when the user turned it on (page-bridge.js).
const { test } = require('node:test');
const assert = require('node:assert');
const fs = require('fs');
const path = require('path');
const vm = require('vm');

test('the browser opens picture-in-picture by itself only when that is turned on', () => {
  const handlers = {};
  let opened = 0;
  const document = new EventTarget();
  document.querySelector = () => ({ querySelector: () => ({ requestPictureInPicture: () => { opened++; return Promise.resolve(); } }) });
  const mediaSession = { setActionHandler: (action, fn) => { handlers[action] = fn; } };
  vm.runInNewContext(fs.readFileSync(path.join(__dirname, '../../extension/content/page-bridge.js'), 'utf8'),
    { document, navigator: { mediaSession }, location: { pathname: '/watch' }, CustomEvent, window: {} });
  const leave = (reason) => { opened = 0; handlers.enterpictureinpicture({ enterPictureInPictureReason: reason }); return opened; };
  const turn = (on) => document.dispatchEvent(new CustomEvent('ysd-page-request', { detail: JSON.stringify({ op: 'autoPip', args: [on] }) }));

  assert.equal(leave('contentoccluded'), 0);
  assert.equal(leave('useraction'), 1); // the browser's own media controls
  mediaSession.setActionHandler('enterpictureinpicture', null); // the page can't hand it back to the browser
  assert.equal(leave('contentoccluded'), 0);
  turn(true);
  assert.equal(leave('contentoccluded'), 1);
  turn(false);
  assert.equal(leave('contentoccluded'), 0);
});
