// Asistente para agendar cita (5 pasos)
(() => {
  'use strict';
  const { $, $$, crear } = window.MF;
  const form = $('#formAgendar');
  if (!form) return;

  const pasos = $$('.mf-paso', form);
  const indicadores = $$('.mf-pasos-indicador li');
  const servicio = $('#servicioCita'), clinica = $('#clinicaCita'), medico = $('#medicoCita');
  const fecha = $('#fechaCita'), motivo = $('#motivoCita');
  const urlMedicos = form.dataset.urlMedicos;
  let actual = 0;

  form.classList.add('mf-asistente-activo');

  const selector = window.MF.SelectorHorarios({
    contenedor: $('#selectorHorarios'),
    endpoint: form.dataset.urlDisponibilidad,
    parametros: () => servicio.value && clinica.value && medico.value
      ? { servicioId: servicio.value, clinicaId: clinica.value, medicoId: medico.value } : null,
    alSeleccionar: valor => { fecha.value = valor; limpiarError(fecha); }
  });

  function mostrarPaso(indice) {
    actual = Math.max(0, Math.min(indice, pasos.length - 1));
    pasos.forEach((p, i) => { p.hidden = i !== actual; });
    indicadores.forEach((li, i) => {
      li.classList.toggle('activo', i === actual);
      li.classList.toggle('completo', i < actual);
      if (i === actual) li.setAttribute('aria-current', 'step'); else li.removeAttribute('aria-current');
    });
    if (actual === 3) selector.cargar();
    if (actual === 4) pintarResumen();
    const titulo = $('h2', pasos[actual]);
    if (titulo) { titulo.tabIndex = -1; titulo.focus(); }
  }

  function mostrarError(campo, mensaje) {
    const span = form.querySelector(`[data-valmsg-for="${campo.name}"]`);
    if (span) { span.textContent = mensaje; span.classList.add('field-validation-error'); }
    campo.classList.add('input-validation-error');
    campo.setAttribute('aria-invalid', 'true');
    campo.focus?.();
  }
  function limpiarError(campo) {
    const span = form.querySelector(`[data-valmsg-for="${campo.name}"]`);
    if (span) span.textContent = '';
    campo.classList.remove('input-validation-error');
    campo.removeAttribute('aria-invalid');
  }

  function validarPaso(indice) {
    const reglas = [
      [servicio, 'Seleccione un servicio de la lista.'],
      [clinica, 'Seleccione una clínica de la lista.'],
      [medico, 'Seleccione un médico de la lista.'],
      [fecha, 'Elija un horario disponible del calendario.']
    ];
    if (indice > 3) return true;
    const [campo, mensaje] = reglas[indice];
    if (!campo.value) { mostrarError(campo, mensaje); return false; }
    limpiarError(campo);
    return true;
  }

  async function cargarMedicos() {
    const especialidad = servicio.selectedOptions[0]?.dataset.especialidad || '';
    const estadoMedicos = $('#estadoMedicos');
    medico.replaceChildren(new Option('Seleccione un médico', ''));
    fecha.value = '';
    selector.limpiar();
    if (!clinica.value) return;
    window.MF.cargando(estadoMedicos, 'Buscando médicos que atienden en esa clínica…');
    const query = new URLSearchParams({ clinicaId: clinica.value, ...(especialidad ? { especialidadId: especialidad } : {}) });
    const r = await window.MF.getJson(`${urlMedicos}?${query}`);
    if (!r.ok || !Array.isArray(r.datos)) { estadoMedicos.textContent = r.mensaje || 'No fue posible cargar los médicos.'; return; }
    for (const m of r.datos) medico.append(new Option(`${m.nombreCompleto} · ${m.especialidad}`, m.medicoId));
    estadoMedicos.textContent = r.datos.length
      ? `${r.datos.length} médico(s) disponibles para ese servicio en esa clínica.`
      : 'Ningún médico atiende ese servicio en la clínica elegida. Vuelva y elija otra clínica.';
    if (r.datos.length === 1) medico.value = String(r.datos[0].medicoId);
  }

  function pintarResumen() {
    const resumen = $('#resumenCita');
    const textoFecha = fecha.value
      ? new Intl.DateTimeFormat('es-CR', { dateStyle: 'full', timeStyle: 'short' }).format(new Date(fecha.value))
      : 'Sin seleccionar';
    const filas = [
      ['Servicio', servicio.selectedOptions[0]?.text],
      ['Clínica', clinica.selectedOptions[0]?.text],
      ['Médico', medico.selectedOptions[0]?.text],
      ['Fecha y hora', textoFecha],
      ['Motivo', motivo.value.trim() || 'No indicado']
    ];
    resumen.replaceChildren(...filas.flatMap(([etiqueta, valor]) => [crear('dt', 'col-sm-4', etiqueta), crear('dd', 'col-sm-8', valor || '-')]));
  }

  // Si cambia una opción se limpian las siguientes
  servicio.addEventListener('change', () => { limpiarError(servicio); cargarMedicos(); });
  clinica.addEventListener('change', () => { limpiarError(clinica); cargarMedicos(); });
  medico.addEventListener('change', () => { limpiarError(medico); fecha.value = ''; selector.limpiar(); });

  form.addEventListener('click', e => {
    const boton = e.target.closest('[data-paso]');
    if (!boton) return;
    const destino = boton.dataset.paso === 'siguiente' ? actual + 1 : actual - 1;
    if (destino > actual && !validarPaso(actual)) return;
    mostrarPaso(destino);
  });

  form.addEventListener('submit', e => {
    for (let i = 0; i < 4; i++) {
      if (!validarPaso(i)) { e.preventDefault(); e.stopImmediatePropagation(); mostrarPaso(i); validarPaso(i); return; }
    }
  }, true);

  // Si el servidor devolvió errores se abre el paso con el error
  const primerError = [servicio, clinica, medico, fecha].findIndex(c => c.classList.contains('input-validation-error'));
  const fechaPrevia = fecha.value;
  if (clinica.value) cargarMedicos().then(() => {
    const previo = form.dataset.medicoPrevio;
    if (previo) medico.value = previo;
    fecha.value = fechaPrevia;
    mostrarPaso(primerError >= 0 ? primerError : (form.querySelector('.validation-summary-errors') ? 3 : 0));
  });
  else mostrarPaso(primerError >= 0 ? primerError : 0);
})();
