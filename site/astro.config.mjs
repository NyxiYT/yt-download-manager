// The website of Tapedeck, published on GitHub Pages at /yt-download-manager/. Built from the Figma design
// "YT Download Manager" (DESIGN.md is its rule book).
import { cp } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';
import { defineConfig } from 'astro/config';

const images = new URL('../docs/images/', import.meta.url);

export default defineConfig({
  site: 'https://nyxiyt.github.io',
  base: '/yt-download-manager/',
  trailingSlash: 'ignore',
  integrations: [
    {
      // Link previews, the structured data and search engines point at images/..., so those files stay there.
      name: 'stable-image-urls',
      hooks: {
        'astro:build:done': async ({ dir }) => {
          await cp(images, new URL('images/', dir), { recursive: true });
        },
      },
    },
  ],
  vite: { server: { fs: { allow: [fileURLToPath(new URL('..', import.meta.url))] } } },
  image: { responsiveStyles: false },
  build: { inlineStylesheets: 'always' },
  prefetch: false,
  devToolbar: { enabled: false },
});
