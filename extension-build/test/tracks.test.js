// The toolbar's audio-track helpers (from the generated content.js): the player's track id read as YouTube's tags,
// and the stream of that track chosen for a download.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');

const src = fs.readFileSync(path.join(__dirname, '../../extension/content/content.js'), 'utf8');
const part = (from, to) => {
  const a = src.indexOf(from);
  const b = src.indexOf(to, a);
  assert.ok(a >= 0 && b > a, `${from} is in content.js`);
  return src.slice(a, b);
};
class UserError extends Error { constructor(key) { super(key); this.key = key; } }
const { trackTags, normTrack, withTrack } = new Function('UserError', [
  part('  const normTrack = ', '  // The tags of a player track id'),
  part('  function trackTags(', '  // The stream of audio track'),
  part('  function withTrack(', '\n  }\n') + '\n  }\n',
  part('  const xtags = ', '  const fmtId = '),
  'return { trackTags, normTrack, withTrack };',
].join('\n'))(UserError);

// A player track id as YouTube's player reports it: itag;base64(protobuf [{1: key, 2: value}, ...]).
const trackId = (itag, pairs) => {
  const bytes = [];
  const field = (n, b) => bytes.push((n << 3) | 2, b.length, ...b);
  for (const [k, v] of pairs) {
    const inner = [];
    const add = (n, s) => inner.push((n << 3) | 2, Buffer.byteLength(s), ...Buffer.from(s));
    add(1, k);
    add(2, v);
    field(1, inner);
  }
  return `${itag};${Buffer.from(bytes).toString('base64').replace(/=+$/, '')}`;
};

test('a player track id reads as its tags', () => {
  // As seen on a German page of a dubbed video.
  assert.strictEqual(trackTags('251;Cg8KBWFjb250EgZkdWJiZWQKCgoEbGFuZxICZGU'), 'acont=dubbed:lang=de');
  assert.strictEqual(trackTags(trackId(140, [['lang', 'en'], ['acont', 'original']])), 'acont=original:lang=en');
  assert.strictEqual(trackTags('251'), '');
  assert.strictEqual(trackTags(''), '');
  assert.strictEqual(trackTags('251;!!!'), '');
});

test('tags have one spelling', () => {
  assert.strictEqual(normTrack('lang=de:acont=dubbed:drc=1'), 'acont=dubbed:lang=de');
  assert.strictEqual(normTrack('drc=1'), '');
});

const fmt = (itag, mime, xtags, bitrate, isDrc = false) => ({
  itag, mimeType: `${mime}; codecs="x"`, bitrate, isDrc,
  url: `https://x.googlevideo.com/videoplayback?itag=${itag}${xtags ? `&xtags=${encodeURIComponent(xtags)}` : ''}`,
});

test('the stream of the track playing, in the same container', () => {
  const info = { formats: [
    fmt(140, 'audio/mp4', 'acont=original:lang=en', 130000), fmt(140, 'audio/mp4', 'acont=dubbed:lang=de', 130000),
    fmt(140, 'audio/mp4', 'acont=dubbed:lang=de:drc=1', 131000, true), fmt(251, 'audio/webm', 'acont=dubbed:lang=de', 150000),
    fmt(251, 'audio/webm', 'acont=dubbed-auto:lang=fr', 150000),
  ] };
  const orig = info.formats[0];
  const de = withTrack(info, orig, 'acont=dubbed:lang=de');
  assert.strictEqual(de, info.formats[1]); // the plain copy, not the volume-levelled one
  assert.throws(() => withTrack(info, orig, 'acont=dubbed-auto:lang=fr'), (e) => e.key === 'errTrackGone'); // only in WebM
  assert.throws(() => withTrack(info, orig, 'acont=dubbed:lang=ja'), (e) => e.key === 'errTrackGone');
  const one = { formats: [fmt(140, 'audio/mp4', '', 130000)] };
  assert.strictEqual(withTrack(one, one.formats[0], 'acont=original:lang=en'), one.formats[0]); // one track: as it is
});
