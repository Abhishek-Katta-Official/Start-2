export function installCursor() {
  const arrow =
    '<svg width="30" height="30" viewBox="0 0 24 24"><path d="M4 2 L4 19 L8.5 14.8 L11.6 21.5 L14.4 20.3 L11.3 13.7 L17.5 13.4 Z" fill="#111827" stroke="#ffffff" stroke-width="1.4" stroke-linejoin="round"/></svg>';

  const showRipple = (x: number, y: number) => {
    const ripple = document.createElement('div');
    ripple.setAttribute('style', `position:fixed;left:${x - 18}px;top:${y - 18}px;width:36px;height:36px;border-radius:50%;border:3px solid #f59e0b;z-index:2147483646;pointer-events:none;transition:transform .45s ease-out,opacity .45s ease-out;`);
    document.body.appendChild(ripple);
    requestAnimationFrame(() => Object.assign(ripple.style, { transform: 'scale(1.8)', opacity: '0' }));
    setTimeout(() => ripple.remove(), 500);
  };

  const draw = () => {
    if (document.getElementById('demo-cursor')) return;
    const cursor = document.createElement('div');
    cursor.id = 'demo-cursor';
    cursor.innerHTML = arrow;
    cursor.setAttribute('style', 'position:fixed;left:0;top:0;z-index:2147483647;pointer-events:none;will-change:transform;filter:drop-shadow(0 2px 3px rgba(0,0,0,.35));');
    const place = (x: number, y: number) => {
      cursor.style.transform = `translate(${x - 4}px, ${y - 2}px)`;
      sessionStorage.setItem('demo-cursor', `${x},${y}`);
    };
    const [savedX, savedY] = (sessionStorage.getItem('demo-cursor') ?? '720,450').split(',').map(Number);
    place(savedX, savedY);
    document.body.appendChild(cursor);
    document.addEventListener('mousemove', (event) => place(event.clientX, event.clientY), true);
    document.addEventListener('mousedown', (event) => showRipple(event.clientX, event.clientY), true);
  };

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', draw);
  else draw();
}
