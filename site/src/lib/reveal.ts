// Page motion: inertia scrolling (Lenis) and reveals on scroll. Blocks are found by selector, so pages need no
// markup. When a block and something inside it both match, only the inner ones animate, which staggers rows and
// cards. Pictures and cards "pop" (scale with a small overshoot); text fades up.
import Lenis from 'lenis';

const SELECTORS = [
  '.hero-text > *', '.hero-shot',
  '.section > .wrap > *', '.section > :not(.wrap)', '.stack > *', '.rows > .row', '.shelf > *',
  '.page-head > *', '.dl-grid > *', '.also', '.steps > li', '.subhead > *',
  '.side', '.group > *', '.group > div > *', '.release', '.faq > details', '.fixes tr', '.repair > *', '.shots > *',
  '.policy > *', '.pledge', '.dl-card',
].join(',');
const POP = '.tray, .td-wrap, .dl-card, .shelf > *, .pledge, .shots > *';

export function initMotion() {
  (window as unknown as { __reveal: boolean }).__reveal = true;
  if (matchMedia('(prefers-reduced-motion: reduce)').matches) return;
  // A page prerendered on hover is set up only once it is shown: before that it has no frames to scroll with.
  if ((document as Document & { prerendering?: boolean }).prerendering) {
    document.addEventListener('prerenderingchange', setUp, { once: true });
  } else setUp();
}

function setUp() {

  const lenis = new Lenis({
    autoRaf: true,
    lerp: 0.1,
    wheelMultiplier: 0.9,
    anchors: { offset: -88 },
    // Only panels that really scroll on their own keep native scrolling: a wheel over anything else, like the
    // requirements table or a code block, must glide too, or the page jumps and then snaps back.
    prevent: (node) => !!node.closest('[data-lenis-prevent], .td-pop'),
  });
  // Grabbing the scrollbar (or clicking anywhere) mid-glide ends the glide, so the two never pull against each other.
  addEventListener('pointerdown', () => { if (lenis.isScrolling === 'smooth') lenis.scrollTo(scrollY, { immediate: true, force: true }); }, { passive: true });
  // Same-page hash links from scripts (Features side list, Help deep links) still land smoothly.
  addEventListener('hashchange', () => { const t = document.getElementById(decodeURIComponent(location.hash.slice(1))); if (t) lenis.scrollTo(t, { offset: -88 }); });

  if (!document.documentElement.classList.contains('reveal-on')) return;
  // After load the browser has restored the scroll position (reload, back, #links): only what is still below the
  // window waits for a reveal. What is on screen or above it never hides, so a page appears as it is, without a jump.
  const start = () => {
    const all = [...document.querySelectorAll<HTMLElement>(`main :is(${SELECTORS})`)];
    const items = all.filter((el) => !all.some((o) => o !== el && el.contains(o)) && el.getBoundingClientRect().top > innerHeight);
    const io = new IntersectionObserver((entries) => {
      entries.filter((e) => e.isIntersecting).forEach((e, i) => {
        const el = e.target as HTMLElement;
        el.style.setProperty('--reveal-delay', `${Math.min(i, 7) * 85}ms`);
        el.classList.add('in');
        io.unobserve(el);
      });
    }, { rootMargin: '0px 0px -8% 0px' });
    items.forEach((el) => { el.dataset.reveal = el.matches(POP) ? 'pop' : 'up'; io.observe(el); });
  };
  if (document.readyState === 'complete') requestAnimationFrame(start);
  else addEventListener('load', () => requestAnimationFrame(start), { once: true });
}
