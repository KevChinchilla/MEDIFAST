// Selector de horarios disponibles por semana
(() => {
  'use strict';
  const { crear } = window.MF;

  // opciones: contenedor, endpoint, parametros() y alSeleccionar(valor, texto)
  function SelectorHorarios({ contenedor, endpoint, parametros, alSeleccionar }) {
    const estado = crear('div', 'mf-horarios-estado form-text mb-2');
    estado.setAttribute('role', 'status');
    estado.setAttribute('aria-live', 'polite');
    const navegacion = crear('div', 'd-flex justify-content-between align-items-center gap-2 mb-3 flex-wrap');
    const anterior = crear('button', 'btn btn-outline-primary btn-sm', '‹ Semana anterior'); anterior.type = 'button';
    const rango = crear('strong', 'mf-horarios-rango text-center flex-grow-1');
    const siguiente = crear('button', 'btn btn-outline-primary btn-sm', 'Semana siguiente ›'); siguiente.type = 'button';
    navegacion.append(anterior, rango, siguiente);
    const lista = crear('div', 'mf-horarios-dias');
    contenedor.replaceChildren(estado, navegacion, lista);
    navegacion.hidden = true;

    let paginaAnterior = null, paginaSiguiente = null, seleccionado = null, solicitud = 0;

    anterior.addEventListener('click', () => paginaAnterior && cargar(paginaAnterior));
    siguiente.addEventListener('click', () => paginaSiguiente && cargar(paginaSiguiente));

    async function cargar(desde) {
      const p = parametros();
      lista.replaceChildren();
      if (!p) { estado.textContent = 'Complete los pasos anteriores para ver los horarios.'; navegacion.hidden = true; return; }
      const actual = ++solicitud;
      window.MF.cargando(estado, 'Consultando horarios disponibles…');
      lista.setAttribute('aria-busy', 'true');
      const query = new URLSearchParams({ ...p, ...(desde ? { desde } : {}) });
      const r = await window.MF.getJson(`${endpoint}?${query}`);
      if (actual !== solicitud) return; // Se ignora una respuesta vieja si el usuario cambió la selección.
      lista.removeAttribute('aria-busy');
      if (!r.ok || !r.datos) { estado.textContent = r.mensaje || 'No fue posible consultar los horarios.'; navegacion.hidden = true; return; }

      const d = r.datos;
      paginaAnterior = d.anterior; paginaSiguiente = d.siguiente;
      anterior.disabled = !d.anterior; siguiente.disabled = !d.siguiente;
      rango.textContent = d.rango;
      navegacion.hidden = false;

      if (!d.dias?.length) {
        estado.textContent = d.siguiente
          ? 'No hay espacios libres esta semana. Pruebe con la semana siguiente.'
          : 'No hay espacios libres en el periodo permitido (90 días).';
        return;
      }
      estado.textContent = `Hay ${d.total} horarios disponibles en esta semana. Elija uno.`;
      for (const dia of d.dias) {
        const bloque = crear('section', 'mf-horarios-dia mb-3');
        bloque.setAttribute('aria-label', dia.titulo);
        bloque.append(crear('h3', 'h6 mb-2', dia.titulo));
        const botones = crear('div', 'd-flex flex-wrap gap-2');
        for (const h of dia.horarios) {
          const b = crear('button', 'btn btn-outline-success mf-horario', h.texto);
          b.type = 'button';
          b.dataset.valor = h.valor;
          b.setAttribute('aria-pressed', String(h.valor === seleccionado));
          b.setAttribute('aria-label', `${dia.titulo}, de ${h.texto} a ${h.fin}`);
          if (h.valor === seleccionado) b.classList.add('active');
          b.addEventListener('click', () => {
            seleccionado = h.valor;
            contenedor.querySelectorAll('.mf-horario').forEach(x => { x.classList.remove('active'); x.setAttribute('aria-pressed', 'false'); });
            b.classList.add('active'); b.setAttribute('aria-pressed', 'true');
            estado.textContent = `Seleccionó ${dia.titulo} a las ${h.texto}.`;
            alSeleccionar(h.valor, `${dia.titulo} a las ${h.texto}`);
          });
          botones.append(b);
        }
        bloque.append(botones);
        lista.append(bloque);
      }
    }

    function limpiar() {
      seleccionado = null;
      lista.replaceChildren();
      navegacion.hidden = true;
      estado.textContent = '';
    }

    return { cargar, limpiar };
  }

  window.MF.SelectorHorarios = SelectorHorarios;
})();
