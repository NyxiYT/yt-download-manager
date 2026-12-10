// Fade-up on scroll. Blocks are found by selector, so pages need no markup for it. When a block and something
// inside it both match, only the inner ones animate, which gives rows and cards their stagger.
const SELECTORS = [
  '.hero-text > *', '.hero-shot',
  '.section > .wrap > *', '.section > :not(.wrap)', '.stack > *', '.rows > .row', '.shelf > *',
  '.page-head > *', '.dl-grid > *', '.also', '.steps > li', '.subhead > *',
  '.side', '.group > *', '.group > div > *', '.release', '.faq > details', '.fixes tr', '.repair > *', '.shots > *',
  '.policy > *', '.pledge', '.dl-card',
].join(',');

export function initReveal() {
  (window as unknown as { __reveal: boolean }).__reveal = true;
  if (!document.documentElement.classList.contains('reveal-on')) return;
  const all = [...document.querySelectorAll<HTMLElement>(`main :is(${SELECTORS})`)];
  const items = all.filter((el) => !all.some((o) => o !== el && el.contains(o)));
  const io = new IntersectionObserver((entries) => {
    entries.filter((e) => e.isIntersecting).forEach((e, i) => {
      const el = e.target as HTMLElement;
      el.style.setProperty('--reveal-delay', `${Math.min(i, 6) * 70}ms`);
      el.classList.add('in');
      io.unobserve(el);
    });
  }, { rootMargin: '0px 0px -6% 0px' });
  items.forEach((el) => { el.dataset.reveal = ''; io.observe(el); });
}
