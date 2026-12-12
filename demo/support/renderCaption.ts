import type { DemoCaption } from './DemoCaption';

export function renderCaption({ portal, title, narration, position }: DemoCaption) {
  const box = document.getElementById('demo-caption') ?? document.body.appendChild(Object.assign(document.createElement('div'), { id: 'demo-caption' }));
  box.setAttribute(
    'style',
    'position:fixed;right:24px;bottom:24px;z-index:2147483647;max-width:440px;padding:16px 20px;border-radius:14px;background:rgba(17,24,39,0.92);color:#fff;font:14px/1.45 system-ui,sans-serif;box-shadow:0 12px 32px rgba(0,0,0,0.35);pointer-events:none;',
  );
  box.innerHTML = `<div style="font-size:11px;letter-spacing:.08em;text-transform:uppercase;opacity:.7">${portal} · ${position}</div><div style="font-size:18px;font-weight:700;margin:4px 0 6px">${title}</div><div style="opacity:.9">${narration}</div>`;
}
