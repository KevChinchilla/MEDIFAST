// Panel del médico: asistencia, bloqueos y semana
(() => {
  'use strict';
  const { $, $$, toast, confirmar, post, ocupado } = window.MF;

  const recargar = (ms = 900) => setTimeout(() => window.location.reload(), ms);
  const dosDigitos = n => String(n).padStart(2, '0');
  const fechaIso = d => `${d.getFullYear()}-${dosDigitos(d.getMonth() + 1)}-${dosDigitos(d.getDate())}`;
  const fechaHoraIso = d => `${fechaIso(d)}T${dosDigitos(d.getHours())}:${dosDigitos(d.getMinutes())}`;
  const formato = d => d.toLocaleString('es-CR', { weekday: 'short', day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' });

  // Asistencia y quitar bloqueo
  document.addEventListener('click', async e => {
    const asistencia = e.target.closest('[data-asistencia-medico]');
    if (asistencia) {
      const atendida = asistencia.dataset.asistenciaMedico === '4';
      const r = await confirmar({
        titulo: 'Registrar asistencia',
        texto: `¿Confirma que ${asistencia.dataset.paciente} quedó como «${atendida ? 'Atendida' : 'No asistió'}»? Esta acción no se puede deshacer.`,
        boton: 'Sí, registrar', conObservacion: true, etiquetaObservacion: 'Nota para el historial (opcional)'
      });
      if (!r.ok) return;
      ocupado(asistencia, true, 'Guardando…');
      const resp = await post('/Medico/RegistrarAsistencia', { id: asistencia.dataset.id, estadoCitaId: asistencia.dataset.asistenciaMedico, observacion: r.observacion });
      ocupado(asistencia, false);
      if (!resp.ok) { toast(resp.mensaje, 'danger'); return; }
      toast(resp.mensaje);
      recargar();
      return;
    }

    const quitar = e.target.closest('[data-quitar-bloqueo]');
    if (quitar) {
      const r = await confirmar({
        titulo: 'Quitar bloqueo',
        texto: `¿Desea quitar el bloqueo de ${quitar.dataset.rango}? Esos espacios vuelven a quedar disponibles para los pacientes.`,
        boton: 'Sí, quitar', peligro: true
      });
      if (!r.ok) return;
      ocupado(quitar, true, 'Quitando…');
      const resp = await post('/Medico/QuitarBloqueo', { id: quitar.dataset.id });
      ocupado(quitar, false);
      if (!resp.ok) { toast(resp.mensaje, 'danger'); return; }
      toast(resp.mensaje);
      recargar();
      return;
    }

    if (e.target.closest('[data-nuevo-bloqueo]')) abrirBloqueo();
    const tramo = e.target.closest('[data-bloquear-tramo]');
    if (tramo) abrirBloqueo(tramo.dataset);
  });

  // Formulario de bloqueo
  const modalEl = $('#modalBloqueo');
  if (!modalEl) return;
  const modal = window.bootstrap ? new bootstrap.Modal(modalEl) : null;
  const form = $('#formBloqueo');
  const campos = {
    fecha: $('#bloqueoFecha'), desde: $('#bloqueoDesde'), hasta: $('#bloqueoHasta'),
    diaCompleto: $('#bloqueoDiaCompleto'), varios: $('#bloqueoVariosDias'), fechaFin: $('#bloqueoFechaFin'),
    inicio: $('#bloqueoInicio'), fin: $('#bloqueoFin')
  };
  const errorGeneral = $('[data-error-general]', form);
  const resumen = $('#bloqueoResumen');

  function limpiarErrores() {
    errorGeneral.hidden = true;
    errorGeneral.textContent = '';
    $$('[data-error-para]', form).forEach(el => { el.textContent = ''; });
  }

  // Calcula inicio y fin a partir de los campos visibles
  function calcular() {
    if (!campos.fecha.value) return null;
    const ultimo = campos.varios.checked && campos.fechaFin.value ? campos.fechaFin.value : campos.fecha.value;
    let inicio, fin;
    if (campos.diaCompleto.checked || campos.varios.checked) {
      inicio = new Date(`${campos.fecha.value}T00:00`);
      fin = new Date(`${ultimo}T00:00`);
      fin.setDate(fin.getDate() + 1);
      if (!campos.diaCompleto.checked && campos.desde.value && campos.hasta.value) {
        inicio = new Date(`${campos.fecha.value}T${campos.desde.value}`);
        fin = new Date(`${ultimo}T${campos.hasta.value}`);
      }
    } else {
      if (!campos.desde.value || !campos.hasta.value) return null;
      inicio = new Date(`${campos.fecha.value}T${campos.desde.value}`);
      fin = new Date(`${campos.fecha.value}T${campos.hasta.value}`);
    }
    // Si el día completo empieza hoy, el bloqueo arranca desde ahora
    const ahora = new Date();
    if (inicio < ahora && fin > ahora && campos.diaCompleto.checked) {
      inicio = new Date(ahora.getTime() + 5 * 60000);
      inicio.setMinutes(Math.ceil(inicio.getMinutes() / 5) * 5, 0, 0);
    }
    return { inicio, fin };
  }

  function actualizar() {
    campos.desde.disabled = campos.hasta.disabled = campos.diaCompleto.checked;
    $('[data-solo-varios-dias]', form).hidden = !campos.varios.checked;
    if (campos.varios.checked && !campos.fechaFin.value) campos.fechaFin.value = campos.fecha.value;
    campos.fechaFin.min = campos.fecha.value || campos.fechaFin.min;
    const r = calcular();
    resumen.textContent = r && r.fin > r.inicio ? `Se bloqueará del ${formato(r.inicio)} al ${formato(r.fin)}.` : '';
  }

  function abrirBloqueo(datos = {}) {
    form.reset();
    limpiarErrores();
    campos.fecha.value = datos.fecha || fechaIso(new Date());
    if (datos.desde) campos.desde.value = datos.desde;
    if (datos.hasta) campos.hasta.value = datos.hasta === '00:00' ? '23:55' : datos.hasta;
    actualizar();
    modal?.show();
  }

  [campos.fecha, campos.desde, campos.hasta, campos.diaCompleto, campos.varios, campos.fechaFin]
    .forEach(c => c.addEventListener('change', actualizar));
  modalEl.addEventListener('shown.bs.modal', () => campos.fecha.focus());

  form.addEventListener('submit', async e => {
    e.preventDefault();
    limpiarErrores();
    const r = calcular();
    if (!r || !(r.fin > r.inicio)) {
      errorGeneral.textContent = 'Revise el día y las horas: la hora final debe ser posterior a la inicial.';
      errorGeneral.hidden = false;
      errorGeneral.focus();
      return;
    }
    if (r.inicio < new Date()) {
      errorGeneral.textContent = 'Solo puede bloquear horarios futuros.';
      errorGeneral.hidden = false;
      errorGeneral.focus();
      return;
    }
    campos.inicio.value = fechaHoraIso(r.inicio);
    campos.fin.value = fechaHoraIso(r.fin);
    const boton = $('button[type=submit]', form);
    ocupado(boton, true, 'Bloqueando…');
    const resp = await post(form.action, new FormData(form));
    ocupado(boton, false);
    if (!resp.ok) {
      if (resp.errores) Object.entries(resp.errores).forEach(([campo, msg]) => {
        const destino = $(`[data-error-para="${campo}"]`, form);
        if (destino) destino.textContent = msg;
      });
      errorGeneral.textContent = resp.mensaje;
      errorGeneral.hidden = false;
      errorGeneral.focus();
      return;
    }
    modal?.hide();
    toast(resp.mensaje);
    recargar(1100);
  });
})();
