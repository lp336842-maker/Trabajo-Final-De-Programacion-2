export const esc = v => String(v ?? '').replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);

export function avisar(mensaje, error = false) {
  const a = document.querySelector('#aviso');
  a.textContent = mensaje;
  a.className = error ? 'error' : '';
  a.hidden = false;
  clearTimeout(a.t);
  a.t = setTimeout(() => (a.hidden = true), 5000);
}

export const tabla = (columnas, filas, vacio) => filas.length
  ? `<div class="tabla"><table><thead><tr>${columnas.map(c => `<th>${c}</th>`).join('')}</tr></thead>
     <tbody>${filas.map(f => `<tr>${f.map(c => `<td>${c}</td>`).join('')}</tr>`).join('')}</tbody></table></div>`
  : `<p class="tarjeta">${vacio}</p>`;

export const opciones = equipos => equipos.map(e => [e.id, e.nombre]);

export const zona = (name, label, value) => `<label class="zona">${label}: arrastra una imagen o haz clic
  <input type="file" accept="image/*" data-destino="${name}"><input type="hidden" name="${name}" value="${esc(value)}">
  <img alt="" ${value ? `src="${esc(value)}"` : ''}></label>`;

document.addEventListener('change', async ev => {
  const { destino } = ev.target.dataset;
  const archivo = ev.target.files?.[0];
  if (!destino || !archivo) return;
  try {
    const img = await createImageBitmap(archivo);
    const escala = Math.min(1, 500 / Math.max(img.width, img.height));
    const lienzo = document.createElement('canvas');
    lienzo.width = img.width * escala;
    lienzo.height = img.height * escala;
    lienzo.getContext('2d').drawImage(img, 0, 0, lienzo.width, lienzo.height);
    const caja = ev.target.closest('.zona');
    caja.querySelector('img').src = caja.querySelector(`[name="${destino}"]`).value = lienzo.toDataURL('image/webp', 0.85);
  } catch {
    avisar('El archivo no es una imagen válida.', true);
  }
});

export function formulario(titulo, campos, guardar) {
  const modal = document.querySelector('#modal');
  const control = ({ label, options, value, opcional, ...attr }) => {
    value ??= '';
    if (attr.type === 'imagen') return zona(attr.name, label, value);
    const req = opcional ? '' : 'required';
    const a = Object.entries(attr).map(([k, v]) => `${k}="${esc(v)}"`).join(' ');
    return `<label>${label}${options
      ? `<select ${a} ${req}>${options.map(([v, t]) =>
          `<option value="${esc(v)}" ${v == value ? 'selected' : ''}>${esc(t)}</option>`).join('')}</select>`
      : `<input ${a} value="${esc(value)}" ${req}>`}</label>`;
  };
  modal.innerHTML = `<form><h2>${esc(titulo)}</h2>${campos.map(control).join('')}
    <p role="alert"></p>
    <button class="principal">Guardar</button> <button type="button" value="x">Cancelar</button></form>`;
  modal.querySelector('[value=x]').onclick = () => modal.close();
  modal.querySelector('form').onsubmit = async ev => {
    ev.preventDefault();
    const boton = ev.target.querySelector('.principal');
    boton.disabled = true;
    try {
      await guardar(Object.fromEntries(new FormData(ev.target)));
      modal.close();
      avisar('Cambios guardados.');
      dispatchEvent(new Event('hashchange'));
    } catch (e) {
      modal.querySelector('[role=alert]').textContent = e.message;
      boton.disabled = false;
    }
  };
  modal.showModal();
}
