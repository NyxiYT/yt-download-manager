// Links and search-engine text shared by every page. The words on each page live in that page, as in the Figma design.

export const REPO = 'https://github.com/NyxiYT/yt-download-manager';
export const RELEASES = `${REPO}/releases/latest`;
export const DOWNLOAD_X64 = `${RELEASES}/download/YTDownloadManager-Setup-x64.exe`;
export const DOWNLOAD_X86 = `${RELEASES}/download/YTDownloadManager-Setup-x86.exe`;
export const EXTENSION_ZIP = `${RELEASES}/download/YTStandaloneDownloader-Extension.zip`;
export const GUIDE = `${REPO}#install`;
export const CHANGELOG = `${REPO}/blob/main/CHANGELOG.md`;
export const PRIVACY = `${REPO}/blob/main/PRIVACY.md`;
export const LICENSE = `${REPO}/blob/main/LICENSE`;
export const THIRD_PARTY = `${REPO}#license`;
export const ISSUES = `${REPO}/issues/new/choose`;
export const SITE_URL = 'https://nyxiyt.github.io/yt-download-manager/';

// Search engines and link previews: the previous site's tags, unchanged.
export const seo = {
  title: 'Tapedeck – Free YouTube Downloader for Windows (8K, MP3, Shorts)',
  description:
    'Free, open-source YouTube downloader for Windows. Download videos in up to 8K quality, convert YouTube to MP3, and save Shorts, thumbnails and subtitles with one click from a toolbar under every video.',
  keywords:
    'YouTube downloader, YouTube video downloader, YouTube to MP3, YouTube Shorts downloader, 8K YouTube downloader, 4K YouTube downloader, free YouTube downloader for Windows, yt-dlp GUI, Chrome extension YouTube download',
  ogTitle: 'Tapedeck – Free YouTube Downloader for Windows',
  ogDescription:
    'Download videos in up to 8K quality, YouTube to MP3, Shorts, thumbnails and subtitles from a toolbar under every video. Free and open source.',
  twitterDescription:
    'Download videos in up to 8K quality, YouTube to MP3, Shorts, thumbnails and subtitles. Free and open source.',
  ldDescription:
    'Free, open-source YouTube downloader for Windows. Download videos in up to 8K quality, convert YouTube to MP3, and save Shorts, thumbnails and subtitles from a toolbar under every video.',
};
export const DISCUSSIONS = `${REPO}/discussions`;
export const CONTRIBUTING = `${REPO}/blob/main/CONTRIBUTING.md`;
export const SUPPORT = `${REPO}#support-the-project`;
export const USERSCRIPT = `${RELEASES}/download/yt-standalone-downloader.user.js`;
export const SUMS = `${RELEASES}/download/SHA256SUMS.txt`;
