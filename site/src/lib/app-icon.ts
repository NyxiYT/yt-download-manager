// The app's icon (docs/images/icon.png, a cassette), redrawn as a vector on its own 128 grid in the same flat
// blues as the PNG, so it stays sharp at any size and the page carries no raster picture of the product.
export function appIcon(size = 128) {
  return `<svg viewBox="0 0 128 128" width="${size}" height="${size}" aria-hidden="true" focusable="false">` +
    `<rect x="4" y="17" width="120" height="94" rx="14" fill="#3D7BFF" stroke="#1A4FC4" stroke-width="2.5"/>` +
    `<rect x="15" y="29" width="98" height="57" rx="6" fill="#F5F7FB"/>` +
    `<rect x="23" y="35.5" width="82" height="3.5" rx="1.75" fill="#3D7BFF"/>` +
    `<rect x="28" y="46" width="72.5" height="30.5" rx="6" fill="#151821"/>` +
    `<circle cx="45.5" cy="62" r="11.5" fill="#535C70"/><circle cx="82" cy="62" r="11.5" fill="#535C70"/>` +
    `<circle cx="45.5" cy="62" r="8" fill="#FFFFFF"/><circle cx="82" cy="62" r="8" fill="#FFFFFF"/>` +
    `<path d="M45.5 59.2l.8 1.6 1.7.2-1.3 1.2.4 1.8-1.6-.9-1.6.9.4-1.8-1.3-1.2 1.7-.2zM82 59.2l.8 1.6 1.7.2-1.3 1.2.4 1.8-1.6-.9-1.6.9.4-1.8-1.3-1.2 1.7-.2z" fill="#151821"/>` +
    `<path d="M35 111l6-16.5h47l6 16.5z" fill="#2160E8"/>` +
    `<circle cx="54" cy="102" r="3.3" fill="#151821"/><circle cx="74" cy="102" r="3.3" fill="#151821"/>` +
    `</svg>`;
}
