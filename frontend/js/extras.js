import { api, eliminarLiga } from './api.js';
import { esc, tabla, formulario, opciones, zona, avisar } from './ui.js';

const recargar = () => dispatchEvent(new Event('hashchange'));
const barra = (titulo, boton = '') => `<div class="barra"><h2>${titulo}</h2>${boton ? `<button class="principal" data-accion="nuevo">${boton}</button>` : ''}</div>`;
const quitar = id => `<button data-accion="eliminar" data-id="${id}">Eliminar</button>`;
const vacio = texto => `<p class="tarjeta">${texto}</p>`;
const guardarEquipo = (e, cambios) => api.actualizar('equipos', e.id, { ...e, entrenador: null, jugadores: [], ...cambios });
const borrar = async (recurso, id) => {
  if (!confirm('¿Eliminar este registro?')) return;
  await api.eliminar(recurso, id);
  recargar();
};

export async function identidad() {
  const equipos = await api.listar('equipos');
  const colores = ['#d9601a', '#14233c', '#b42318', '#1d4ed8', '#15803d', '#6d28d9', '#eab308', '#000000'];
  return {
    html: barra('Logo y color') + `<datalist id="paleta">${colores.map(c => `<option value="${c}">`).join('')}</datalist>
      <div class="rejilla">${equipos.map(e => `<form class="tarjeta" data-equipo="${e.id}" style="border-top:8px solid ${esc(e.color || colores[0])}">
        <h3>${esc(e.nombre)}</h3>${zona('logo', 'Logo', e.logo)}
        <p><label>Color <input type="color" name="color" list="paleta" value="${esc(e.color || colores[0])}"></label></p>
        <button type="button" class="principal" data-accion="guardar" data-id="${e.id}">Guardar</button></form>`).join('')}</div>` +
      (equipos.length ? '' : vacio('Crea un equipo primero.')),
    acciones: {
      guardar: async id => {
        const datos = Object.fromEntries(new FormData(document.querySelector(`[data-equipo="${id}"]`)));
        delete datos[''];
        await guardarEquipo(equipos.find(e => e.id === id), { logo: datos.logo || null, color: datos.color });
        avisar('Cambios guardados.');
        recargar();
      }
    }
  };
}

export async function mapa() {
  const equipos = await api.listar('equipos');
  if (!equipos.length) return { html: barra('Mapa') + vacio('Crea un equipo primero.') };
  let punto, marcador, leaflet, mundo, geo;
  const $ = id => document.querySelector(`#${id}`);
  const llenar = (select, lista, texto) => {
    select.innerHTML = `<option value="">${texto}</option>` + lista.map(([v, t]) => `<option value="${esc(v)}">${esc(t)}</option>`).join('');
  };
  const ir = (lat, lng, zoom) => {
    if (!lat || !lng) return;
    punto = [+lat, +lng];
    marcador?.remove();
    marcador = leaflet.marker(punto, { icon: leaflet.divIcon({ className: '', html: '<div style="width:18px;height:18px;border-radius:50%;background:#b42318;border:3px solid #fff"></div>' }) }).addTo(mundo);
    mundo.setView(punto, zoom);
  };
  return {
    html: barra('Mudar un equipo') + `<div class="barra">
      <select id="equipo" aria-label="Equipo">${opciones(equipos).map(([v, t]) => `<option value="${v}">${esc(t)}</option>`).join('')}</select>
      <select id="pais" aria-label="País"></select><select id="provincia" aria-label="Provincia"></select>
      <select id="ciudad" aria-label="Ciudad"></select>
      <button class="principal" data-accion="mudar">Mudar equipo</button></div><div id="mapa">Cargando mapa...</div>`,
    montar: async () => {
      const [l, g] = await Promise.all([
        import('https://cdn.jsdelivr.net/npm/leaflet@1.9.4/+esm'),
        import('https://cdn.jsdelivr.net/npm/country-state-city@3.2.1/+esm')]);
      leaflet = l.default ?? l;
      geo = g;
      if (!$('mapa')) return;
      $('mapa').textContent = '';
      mundo = leaflet.map('mapa').setView([20, -40], 2);
      leaflet.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { attribution: '© OpenStreetMap' }).addTo(mundo);
      mundo.on('click', ev => ir(ev.latlng.lat, ev.latlng.lng, mundo.getZoom()));
      equipos.filter(e => e.latitud != null).forEach(e =>
        leaflet.circleMarker([e.latitud, e.longitud], { color: e.color || '#d9601a', fillOpacity: 0.8 })
          .bindTooltip(esc(e.nombre)).addTo(mundo));
      const nombres = new Intl.DisplayNames('es', { type: 'region' });
      llenar($('pais'), geo.Country.getAllCountries().map(p => [p.isoCode, `${p.flag} ${nombres.of(p.isoCode)}`]), 'País');
      llenar($('provincia'), [], 'Provincia');
      llenar($('ciudad'), [], 'Ciudad');
      $('pais').onchange = () => {
        const p = geo.Country.getCountryByCode($('pais').value);
        llenar($('provincia'), geo.State.getStatesOfCountry(p?.isoCode).map(s => [s.isoCode, s.name]), 'Provincia');
        llenar($('ciudad'), [], 'Ciudad');
        ir(p?.latitude, p?.longitude, 5);
      };
      $('provincia').onchange = () => {
        const s = geo.State.getStateByCodeAndCountry($('provincia').value, $('pais').value);
        llenar($('ciudad'), geo.City.getCitiesOfState($('pais').value, $('provincia').value).map(c => [c.name, c.name]), 'Ciudad');
        ir(s?.latitude, s?.longitude, 8);
      };
      $('ciudad').onchange = () => {
        const c = geo.City.getCitiesOfState($('pais').value, $('provincia').value).find(x => x.name === $('ciudad').value);
        ir(c?.latitude, c?.longitude, 12);
      };
    },
    acciones: {
      mudar: async () => {
        const pais = $('pais').value, provincia = $('provincia').selectedOptions[0], ciudad = $('ciudad').value;
        if (!pais || !ciudad || !punto) return avisar('Selecciona país, provincia y ciudad.', true);
        await guardarEquipo(equipos.find(e => e.id === +$('equipo').value), {
          pais: new Intl.DisplayNames('es', { type: 'region' }).of(pais),
          provincia: provincia.textContent, ciudad, latitud: punto[0], longitud: punto[1]
        });
        avisar('Equipo mudado.');
        recargar();
      }
    }
  };
}

export async function estadios() {
  const lista = await api.listar('estadios');
  return {
    html: barra('Estadios', 'Nuevo estadio') + (lista.length ? `<div class="rejilla">${lista.map(e => `<article class="tarjeta">
      ${e.foto ? `<img class="foto" alt="" src="${esc(e.foto)}">` : ''}<h3>${esc(e.nombre)}</h3>
      <p>Ubicación: ${esc(e.ubicacion)}<br>Capacidad: ${e.capacidad.toLocaleString('es-DO')}<br>Fundación: ${e.fechaFundacion.slice(0, 10)}
      <br>Estadio anterior: ${esc(e.estadioAnterior || 'Ninguno')}</p><p>${esc(e.historia)}</p>${quitar(e.id)}</article>`).join('')}</div>`
      : vacio('Aún no hay estadios.')),
    acciones: {
      eliminar: id => borrar('estadios', id),
      nuevo: () => formulario('Nuevo estadio', [
        { name: 'nombre', label: 'Nombre' },
        { name: 'ubicacion', label: 'Ubicación' },
        { name: 'capacidad', label: 'Capacidad', type: 'number', min: 1 },
        { name: 'fechaFundacion', label: 'Fecha de fundación', type: 'date' },
        { name: 'historia', label: 'Historia' },
        { name: 'estadioAnterior', label: 'Estadio anterior (opcional)', opcional: true },
        { name: 'foto', label: 'Foto', type: 'imagen' }
      ], d => api.crear('estadios', { ...d, capacidad: +d.capacidad }))
    }
  };
}

export async function temporadas() {
  const [lista, equipos] = await Promise.all([api.listar('temporadas'), api.listar('equipos')]);
  const actual = new Date().getFullYear();
  const anios = [...new Set(lista.map(t => t.anio))].sort((a, b) => b - a);
  return {
    html: barra('Temporadas y récords (máximo 90 juegos)', 'Agregar récord') + (anios.map(a =>
      `<h3>${a} (${a < actual ? 'pasada' : a > actual ? 'futura' : 'actual'})</h3>` +
      tabla(['Equipo', 'Récord', 'Juegos', 'Campeón', ''],
        lista.filter(t => t.anio === a).sort((x, y) => y.ganados - x.ganados).map(t =>
          [esc(t.equipo?.nombre), `${t.ganados}-${t.perdidos}`, `${t.ganados + t.perdidos}/90`, t.campeon ? 'Sí' : 'No', quitar(t.id)]), '')
    ).join('') || vacio('Aún no hay récords.')),
    acciones: {
      eliminar: id => borrar('temporadas', id),
      nuevo: () => equipos.length ? formulario('Récord de temporada', [
        { name: 'anio', label: 'Año de la temporada', type: 'number', min: 1900, max: 2100, value: actual },
        { name: 'equipoId', label: 'Equipo', options: opciones(equipos) },
        { name: 'ganados', label: 'Ganados', type: 'number', min: 0, max: 90 },
        { name: 'perdidos', label: 'Perdidos', type: 'number', min: 0, max: 90 },
        { name: 'campeon', label: 'Campeón', options: [['', 'No'], ['1', 'Sí']], opcional: true }
      ], d => api.crear('temporadas', { anio: +d.anio, equipoId: +d.equipoId, ganados: +d.ganados, perdidos: +d.perdidos, campeon: d.campeon === '1' }))
        : avisar('Crea un equipo primero.', true)
    }
  };
}

export async function historial() {
  const [lista, equipos] = await Promise.all([api.listar('temporadas'), api.listar('equipos')]);
  const filas = equipos.map(e => [e.nombre, lista.filter(t => t.equipoId === e.id && t.campeon).length]).sort((a, b) => b[1] - a[1]);
  const max = filas[0]?.[1], min = filas.at(-1)?.[1];
  return {
    html: barra('Tabla histórica de campeonatos') + tabla(['#', 'Equipo', 'Campeonatos', 'Marca'],
      filas.map(([n, c], i) => [i + 1, esc(n), c, max === min ? '' : c === max ? 'Más campeonatos' : c === min ? 'Menos campeonatos' : '']),
      'Aún no hay equipos.')
  };
}

export async function configuracion() {
  return {
    html: barra('Configuración') + `<section class="tarjeta peligro"><h3>Zona de peligro</h3>
      <p>Elimina equipos, jugadores, partidos, estadios e historial. No se puede deshacer.</p>
      <button data-accion="borrarLiga">Eliminar la liga</button></section>`,
    acciones: {
      borrarLiga: async () => {
        if (!confirm('¿Estás seguro de que quieres borrar la liga?')) return;
        await eliminarLiga();
        avisar('La liga fue eliminada.');
      }
    }
  };
}
