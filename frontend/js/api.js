import { API_URL } from './config.js';

async function pedir(ruta, method = 'GET', datos) {
  let res;
  try {
    res = await fetch(API_URL + ruta, {
      method,
      headers: datos ? { 'Content-Type': 'application/json' } : {},
      body: datos ? JSON.stringify(datos) : undefined
    });
  } catch {
    throw new Error('No se pudo conectar con la API. Verifica que el backend esté corriendo.');
  }
  const texto = await res.text();
  let json = null;
  try { json = texto ? JSON.parse(texto) : null; } catch { /* respuesta no JSON */ }
  if (!res.ok) {
    const validacion = json?.errors && Object.values(json.errors).flat().join(' ');
    throw new Error(json?.error || validacion || `Error del servidor (${res.status}).`);
  }
  return json;
}

export const api = {
  listar: recurso => pedir(`/${recurso}`),
  crear: (recurso, datos) => pedir(`/${recurso}`, 'POST', datos),
  actualizar: (recurso, id, datos) => pedir(`/${recurso}/${id}`, 'PUT', datos),
  eliminar: (recurso, id) => pedir(`/${recurso}/${id}`, 'DELETE'),
  resultado: (id, datos) => pedir(`/partidos/${id}/resultado`, 'POST', datos)
};

export const eliminarLiga = () => pedir('/liga', 'DELETE');
