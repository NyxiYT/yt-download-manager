// The newest release from CHANGELOG.md (the site's workflow watches it, so a release rebuilds the site).
import { readFile } from 'node:fs/promises';
import { resolve } from 'node:path';

export const changelogText = () => readFile(resolve(process.cwd(), '../CHANGELOG.md'), 'utf8');

export async function latestRelease(): Promise<{ version: string; date: string }> {
  const m = /^## \[(\d+\.\d+\.\d+)\] - (\d{4}-\d{2}-\d{2})/m.exec(await changelogText());
  return { version: m?.[1] ?? '', date: m ? longDate(m[2]) : '' };
}

// 2026-12-10 -> "10 December 2026"
export const longDate = (iso: string) =>
  new Date(iso + 'T12:00:00Z').toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' });
