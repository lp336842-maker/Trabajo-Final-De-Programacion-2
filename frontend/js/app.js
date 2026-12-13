import * as base from './views.js';
import * as extras from './extras.js';
import { avisar, esc } from './ui.js';

const vistas = { ...base, ...extras };
const main = document.querySelector('#vista');
let turno = 0;

async function mostrar() {
  const nombre = Object.hasOwn(vistas, location.hash.slice(1)) ? location.hash.slice(1) : 'posiciones';
  const actual = ++turno;
  document.querySelectorAll('nav a').forEach(a =>
    a.hash === `#${nombre}` ? a.setAttribute('aria-current', 'page') : a.removeAttribute('aria-current'));
  try {
    const { html, acciones = {}, montar } = await vistas[nombre]();
    if (actual !== turno) return;
    main.innerHTML = html;
    await montar?.();
    main.onclick = async ev => {
      const b = ev.target.closest('[data-accion]');
      if (!b) return;
      try { await acciones[b.dataset.accion](Number(b.dataset.id)); }
      catch (e) { avisar(e.message, true); }
    };
    main.oninput = ev => {
      if (ev.target.type !== 'search') return;
      const q = ev.target.value.toLowerCase();
      main.querySelectorAll('tbody tr').forEach(f => (f.hidden = !f.textContent.toLowerCase().includes(q)));
    };
  } catch (e) {
    if (actual === turno) main.innerHTML = `<p class="tarjeta">${esc(e.message)}</p>`;
  }
}

addEventListener('hashchange', mostrar);
mostrar();
