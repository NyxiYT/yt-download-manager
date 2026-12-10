// Page tests (tests/), run against the built site: npm run build, then npm test.
import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: 'tests',
  timeout: 60_000,
  fullyParallel: true,
  reporter: [['list']],
  use: { baseURL: 'http://localhost:4331/yt-download-manager/', channel: process.env.PW_CHANNEL || undefined, launchOptions: { args: ['--mute-audio'] } },
  webServer: { command: 'npx astro preview --port 4331', url: 'http://localhost:4331/yt-download-manager/', reuseExistingServer: true, timeout: 60_000 },
});
