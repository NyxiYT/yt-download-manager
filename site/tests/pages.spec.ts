// Every page loads without errors, its internal links resolve, the nav marks the current page, and the footer's
// theme switch changes the theme and keeps it on the next page.
import { expect, test } from '@playwright/test';

const pages = ['', 'features/', 'download/', 'changelog/', 'help/', 'privacy/'];

for (const path of pages) {
  test(`page /${path} loads and its links resolve`, async ({ page, request }) => {
    const errors: string[] = [];
    page.on('pageerror', (e) => errors.push(e.message));
    page.on('console', (m) => { if (m.type() === 'error') errors.push(m.text()); });
    const res = await page.goto(path);
    expect(res?.status()).toBe(200);
    await expect(page.locator('h1')).toHaveCount(1);
    if (path && path !== 'privacy/') await expect(page.locator('.nav-links a[aria-current="page"]')).toHaveAttribute('href', new RegExp(path + '$'));
    const hrefs = await page.locator('a[href^="/yt-download-manager/"]').evaluateAll((as) => [...new Set(as.map((a) => (a as HTMLAnchorElement).pathname))]);
    for (const h of hrefs) expect((await request.get(h)).status(), h).toBe(200);
    expect(errors).toEqual([]);
  });
}

test('the 404 page has a heading', async ({ page }) => {
  await page.goto('404.html');
  await expect(page.locator('h1')).toHaveCount(1);
});

test('the theme switch changes and keeps the theme', async ({ page }) => {
  await page.goto('');
  await page.getByRole('button', { name: 'Dark' }).click();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'night');
  await page.goto('features/');
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'night');
  await page.getByRole('button', { name: 'Light' }).click();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light');
});

test('the phone menu opens', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 800 });
  await page.goto('');
  await page.getByRole('button', { name: 'Menu' }).click();
  await expect(page.locator('#sheet a').first()).toBeVisible();
});

test('a second click on a demo dropdown closes its list', async ({ page }) => {
  await page.goto('');
  await page.locator('[data-open="audio"]').click();
  const box = page.locator('#td-pop-audio [data-select]').first();
  const list = page.locator(`[data-list="${await box.getAttribute('data-select')}"]`);
  await box.click();
  await expect(list).toBeVisible();
  await box.click();
  await expect(list).toBeHidden();
  await expect(box).toHaveAttribute('aria-expanded', 'false');
  await box.click();
  await expect(list).toBeVisible();
});

test('links to other sites open in a new tab, installers download in place', async ({ page }) => {
  await page.goto('download/');
  const ext = page.locator('a[href^="https://github.com/NyxiYT/yt-download-manager/issues"]').first();
  await expect(ext).toHaveAttribute('target', '_blank');
  await expect(ext).toHaveAttribute('rel', 'noopener');
  await expect(page.locator('a[href$=".exe"]').first()).not.toHaveAttribute('target', '_blank');
  await expect(page.locator('a[href^="/yt-download-manager/"]').first()).not.toHaveAttribute('target', '_blank');
});
