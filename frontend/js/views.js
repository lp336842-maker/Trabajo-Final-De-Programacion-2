import { api } from './api.js';
import { esc, tabla, formulario, opciones, avisar } from './ui.js';

const foto = src => src ? `<img class="mini" alt="" src="${esc(src)}"> ` : '';
const dia = f => f?.slice(0, 10);
const btn = (accion, id, texto) => `<button data-accion="${accion}" data-id="${id}">${texto}</button>`;
const barra = (titulo, extra) => `<div class="barra"><h2>${titulo}</h2><div>${extra}</div></div>`;
const nuevo = texto => `<button class="principal" data-accion="nuevo">${texto}</button>`;

async function borrar(recurso, id, pregunta) {
  if (!confirm(pregunta)) return;
  await api.eliminar(recurso, id);
  avisar('Eliminado.');
  dispatchEvent(new Event('hashchange'));
}

export async function posiciones() {
  const t = await api.listar('posiciones');
  return {
    html: barra('Tabla de posiciones', '') + tabla(
      ['#', 'Equipo', 'JJ', 'G', 'P', 'PF', 'PC', 'Dif', 'Pts'],
      t.map((p, i) => [i + 1, esc(p.equipo?.nombre), p.jugados, p.ganados, p.perdidos,
        p.puntosAFavor, p.puntosEnContra, p.puntosAFavor - p.puntosEnContra, `<b>${p.puntos}</b>`]),
      'Aún no hay equipos registrados.')
  };
}

export async function calendario() {
  const [partidos, equipos] = await Promise.all([api.listar('partidos'), api.listar('equipos')]);
  const tarjeta = p => `<article class="tarjeta">
    <div class="duelo"><span>${esc(p.equipoLocal?.nombre)}</span>
    <span class="marcador">${p.resultado ? `${p.resultado.puntosLocal} - ${p.resultado.puntosVisitante}` : 'VS'}</span>
    <span>${esc(p.equipoVisitante?.nombre)}</span></div>
    <p>${new Date(p.fecha).toLocaleString('es-DO', { dateStyle: 'medium', timeStyle: 'short' })}, ${esc(p.sede)}</p>
    ${p.resultado ? '' : btn('resultado', p.id, 'Registrar resultado')}</article>`;
  return {
    html: barra('Calendario', nuevo('Programar partido')) +
      (partidos.map(tarjeta).join('') || '<p class="tarjeta">No hay partidos programados.</p>'),
    acciones: {
      nuevo: () => {
        if (equipos.length < 2) return avisar('Registra al menos dos equipos primero.', true);
        formulario('Programar partido', [
          { name: 'equipoLocalId', label: 'Equipo local', options: opciones(equipos) },
          { name: 'equipoVisitanteId', label: 'Equipo visitante', options: opciones(equipos), value: equipos[1].id },
          { name: 'fecha', label: 'Fecha y hora', type: 'datetime-local' },
          { name: 'sede', label: 'Sede' }
        ], d => api.crear('partidos', { ...d, equipoLocalId: +d.equipoLocalId, equipoVisitanteId: +d.equipoVisitanteId }));
      },
      resultado: id => formulario('Resultado final', [
        { name: 'puntosLocal', label: 'Puntos del local', type: 'number', min: 0 },
        { name: 'puntosVisitante', label: 'Puntos del visitante', type: 'number', min: 0 }
      ], d => api.resultado(id, { puntosLocal: +d.puntosLocal, puntosVisitante: +d.puntosVisitante }))
    }
  };
}

export async function equipos() {
  const lista = await api.listar('equipos');
  const buscar = id => lista.find(e => e.id === id);
  const editar = (e = {}) => formulario(e.id ? 'Editar equipo' : 'Nuevo equipo', [
    { name: 'nombre', label: 'Nombre', value: e.nombre },
    { name: 'ciudad', label: 'Ciudad', value: e.ciudad },
    { name: 'fechaFundacion', label: 'Fecha de fundación', type: 'date', value: dia(e.fechaFundacion) }
  ], d => e.id ? api.actualizar('equipos', e.id, { ...e, entrenador: null, jugadores: [], ...d }) : api.crear('equipos', d));
  return {
    html: barra('Equipos', nuevo('Nuevo equipo')) + tabla(
      ['Equipo', 'Ciudad', 'Jugadores', 'Entrenador', 'Acciones'],
      lista.map(e => [foto(e.logo) + esc(e.nombre), esc(e.ciudad), e.jugadores.length,
        e.entrenador
          ? `${esc(e.entrenador.nombre)} ${esc(e.entrenador.apellido)} ${btn('quitar', e.entrenador.id, 'Quitar')}`
          : btn('entrenador', e.id, 'Asignar'),
        btn('editar', e.id, 'Editar') + ' ' + btn('eliminar', e.id, 'Eliminar')]),
      'Aún no hay equipos. Crea el primero.'),
    acciones: {
      nuevo: () => editar(),
      editar: id => editar(buscar(id)),
      eliminar: async id => {
        const partidos = await api.listar('partidos');
        if (partidos.some(p => p.equipoLocalId === id || p.equipoVisitanteId === id))
          return avisar('No se puede eliminar: el equipo tiene partidos en el calendario.', true);
        await borrar('equipos', id, 'Se eliminarán también sus jugadores y entrenador. ¿Continuar?');
      },
      quitar: id => borrar('entrenadores', id, '¿Quitar este entrenador?'),
      entrenador: equipoId => formulario('Asignar entrenador', [
        { name: 'nombre', label: 'Nombre' },
        { name: 'apellido', label: 'Apellido' },
        { name: 'fechaNacimiento', label: 'Fecha de nacimiento', type: 'date' },
        { name: 'aniosExperiencia', label: 'Años de experiencia', type: 'number', min: 0 }
      ], d => api.crear('entrenadores', { ...d, equipoId, aniosExperiencia: +d.aniosExperiencia }))
    }
  };
}

export async function jugadores() {
  const [lista, teams] = await Promise.all([api.listar('jugadores'), api.listar('equipos')]);
  const nombres = new Map(opciones(teams));
  const editar = (j = {}) => {
    if (!teams.length) return avisar('Crea un equipo primero.', true);
    formulario(j.id ? 'Editar jugador' : 'Nuevo jugador', [
      { name: 'nombre', label: 'Nombre', value: j.nombre },
      { name: 'apellido', label: 'Apellido', value: j.apellido },
      { name: 'fechaNacimiento', label: 'Fecha de nacimiento', type: 'date', value: dia(j.fechaNacimiento) },
      { name: 'equipoId', label: 'Equipo', options: opciones(teams), value: j.equipoId },
      { name: 'dorsal', label: 'Dorsal', type: 'number', min: 0, max: 99, value: j.dorsal },
      { name: 'posicion', label: 'Posición', value: j.posicion,
        options: ['Base', 'Escolta', 'Alero', 'Ala-pívot', 'Pívot'].map(p => [p, p]) },
      { name: 'altura', label: 'Altura (m)', type: 'number', step: '0.01', min: 1, max: 2.5, value: j.altura },
      { name: 'foto', label: 'Foto', type: 'imagen', value: j.foto }
    ], d => {
      const datos = { ...d, equipoId: +d.equipoId, dorsal: +d.dorsal, altura: +d.altura };
      return j.id ? api.actualizar('jugadores', j.id, datos) : api.crear('jugadores', datos);
    });
  };
  return {
    html: barra('Jugadores', `<input type="search" placeholder="Buscar por nombre" aria-label="Buscar jugador"> ${nuevo('Nuevo jugador')}`) +
      tabla(['Dorsal', 'Jugador', 'Equipo', 'Posición', 'Altura', 'Acciones'],
        lista.map(j => [j.dorsal, foto(j.foto) + esc(`${j.nombre} ${j.apellido}`), esc(nombres.get(j.equipoId)),
          esc(j.posicion), `${j.altura} m`, btn('editar', j.id, 'Editar') + ' ' + btn('eliminar', j.id, 'Eliminar')]),
        'Aún no hay jugadores registrados.'),
    acciones: {
      nuevo: () => editar(),
      editar: id => editar(lista.find(j => j.id === id)),
      eliminar: id => borrar('jugadores', id, '¿Eliminar este jugador?')
    }
  };
}
