// Panel de administración: catálogos, usuarios y citas
(() => {
  'use strict';
  const { $, $$, toast, confirmar, post, ocupado } = window.MF;

  // Formulario de catálogos (modal)
  const modalEl = $('#modalCatalogo');
  const formCatalogo = $('#formCatalogo');
  const modal = modalEl && window.bootstrap ? new bootstrap.Modal(modalEl) : null;

  function limpiarErrores(form) {
    $$('.is-invalid', form).forEach(c => { c.classList.remove('is-invalid'); c.removeAttribute('aria-invalid'); });
    $$('[data-error-para]', form).forEach(s => { s.textContent = ''; });
    const general = $('[data-error-general]', form);
    if (general) { general.hidden = true; general.textContent = ''; }
  }

  function mostrarErrores(form, mensaje, errores) {
    const general = $('[data-error-general]', form);
    if (general) { general.textContent = mensaje; general.hidden = false; }
    let primero = null;
    Object.entries(errores || {}).forEach(([campo, texto]) => {
      const control = form.elements[campo] instanceof RadioNodeList ? form.elements[campo][0] : form.elements[campo];
      const span = $(`[data-error-para="${campo}"]`, form);
      if (span) span.textContent = texto;
      if (control) { control.classList.add('is-invalid'); control.setAttribute('aria-invalid', 'true'); primero ??= control; }
    });
    (primero ?? general)?.focus?.();
  }

  function llenarFormulario(form, registro) {
    form.reset();
    limpiarErrores(form);
    Object.entries(registro || {}).forEach(([clave, valor]) => {
      const nombre = clave.charAt(0).toUpperCase() + clave.slice(1);
      const control = form.elements[nombre];
      if (!control || control instanceof RadioNodeList) return;
      if (control.type === 'checkbox') control.checked = Boolean(valor);
      else if (control.type === 'time' && typeof valor === 'string') control.value = valor.slice(0, 5);
      else control.value = valor ?? '';
    });
    // Paquetes: marcar los servicios incluidos
    const ids = (registro?.serviciosIds || '').split(',').filter(Boolean);
    $$('input[name="ServiciosSeleccionados"]', form).forEach(c => { c.checked = ids.includes(c.value); });
  }

  $$('[data-nuevo]').forEach(b => b.addEventListener('click', () => {
    llenarFormulario(formCatalogo, null);
    $('[data-campo-id]', formCatalogo).value = '0';
    $('#modalCatalogoTitulo').textContent = b.dataset.nuevo;
    modal?.show();
  }));

  document.addEventListener('click', e => {
    const b = e.target.closest('[data-editar]');
    if (!b || !formCatalogo) return;
    llenarFormulario(formCatalogo, JSON.parse(b.dataset.registro));
    $('#modalCatalogoTitulo').textContent = b.dataset.editar;
    modal?.show();
  });

  modalEl?.addEventListener('shown.bs.modal', () => $('input:not([type=hidden]), select, textarea', formCatalogo)?.focus());

  formCatalogo?.addEventListener('submit', async e => {
    e.preventDefault();
    limpiarErrores(formCatalogo);
    if (!formCatalogo.checkValidity()) {
      const errores = {};
      $$('input, select, textarea', formCatalogo).filter(c => !c.checkValidity()).forEach(c => { errores[c.name] = c.validationMessage; });
      mostrarErrores(formCatalogo, 'Revise los campos marcados.', errores);
      return;
    }
    const boton = $('[type="submit"]', formCatalogo);
    ocupado(boton, true, 'Guardando…');
    const r = await post(formCatalogo.action, new FormData(formCatalogo));
    ocupado(boton, false);
    if (!r.ok) { mostrarErrores(formCatalogo, r.mensaje, r.errores); return; }
    modal?.hide();
    toast(r.mensaje || 'La información se guardó correctamente.');
    setTimeout(() => window.location.reload(), 900);
  });

  // Activar / desactivar
  document.addEventListener('click', async e => {
    const b = e.target.closest('[data-cambiar-estado]');
    if (!b) return;
    const activo = b.dataset.activo === 'true';
    const nombre = b.dataset.nombre;
    if (activo) {
      const r = await confirmar({
        titulo: 'Desactivar registro',
        texto: `¿Desea desactivar «${nombre}»? Dejará de mostrarse a los pacientes. Podrá activarlo de nuevo después.`,
        boton: 'Sí, desactivar', peligro: true
      });
      if (!r.ok) return;
    }
    ocupado(b, true, activo ? 'Desactivando…' : 'Activando…');
    const r = await post('/AdminCatalogos/CambiarEstado', { catalogo: b.dataset.catalogo, id: b.dataset.id, activo: String(!activo) });
    ocupado(b, false);
    if (!r.ok) { toast(r.mensaje, 'danger'); return; }
    actualizarEstadoFila(b.closest('tr'), !activo);
    toast(r.mensaje);
  });

  function actualizarEstadoFila(fila, activo) {
    if (!fila) return;
    fila.dataset.estado = activo ? 'activo' : 'inactivo';
    fila.classList.toggle('mf-fila-inactiva', !activo);
    const badge = $('[data-badge-estado]', fila);
    if (badge) { badge.textContent = activo ? 'Activo' : 'Inactivo'; badge.className = `badge ${activo ? 'text-bg-success' : 'text-bg-secondary'}`; }
    const boton = $('[data-cambiar-estado]', fila);
    if (boton) {
      boton.dataset.activo = String(activo);
      boton.textContent = activo ? 'Desactivar' : 'Activar';
      boton.className = `btn btn-sm ${activo ? 'btn-outline-danger' : 'btn-outline-success'}`;
      boton.dataset.textoOriginal = boton.innerHTML;
    }
    fila.closest('table')?.mfRepintar?.();
  }

  // Usuarios
  document.addEventListener('change', async e => {
    const interruptor = e.target.closest('[data-usuario-estado], [data-usuario-rol]');
    if (!interruptor) return;
    const fila = interruptor.closest('tr');
    const nombre = fila?.dataset.nombre ?? 'este usuario';
    const marcado = interruptor.checked;
    const esEstado = interruptor.hasAttribute('data-usuario-estado');
    const rol = interruptor.dataset.rolNombre;

    const texto = esEstado
      ? (marcado ? `¿Desea activar la cuenta de ${nombre}?` : `¿Desea desactivar la cuenta de ${nombre}? No podrá iniciar sesión hasta que se active de nuevo.`)
      : (marcado ? `¿Desea asignar el rol ${rol} a ${nombre}?` : `¿Desea retirar el rol ${rol} a ${nombre}?`);
    const confirmacion = await confirmar({ titulo: esEstado ? 'Cambiar estado de la cuenta' : 'Cambiar roles', texto, boton: 'Sí, confirmar', peligro: !marcado });
    if (!confirmacion.ok) { interruptor.checked = !marcado; return; }

    interruptor.disabled = true;
    const r = esEstado
      ? await post('/Admin/CambiarEstadoUsuario', { id: interruptor.dataset.id, activo: String(marcado) })
      : await post('/Admin/CambiarRol', { id: interruptor.dataset.id, rolId: interruptor.dataset.usuarioRol, asignar: String(marcado) });
    interruptor.disabled = false;
    if (!r.ok) { interruptor.checked = !marcado; toast(r.mensaje, 'danger'); return; }
    const celda = interruptor.closest('td');
    if (celda) celda.dataset.csv = esEstado ? (marcado ? 'Activa' : 'Inactiva') : (marcado ? 'Sí' : 'No');

    if (esEstado && fila) {
      fila.dataset.estado = marcado ? 'activo' : 'inactivo';
      const etiqueta = $('[data-etiqueta-estado]', fila);
      if (etiqueta) etiqueta.textContent = marcado ? 'Activa' : 'Inactiva';
    }
    if (!esEstado && fila) {
      const roles = $$('[data-usuario-rol]', fila).filter(c => c.checked).map(c => c.dataset.rolNombre);
      fila.dataset.rol = roles.join('|');
    }
    toast(r.mensaje);
  });

  // Citas
  document.addEventListener('click', async e => {
    const asistencia = e.target.closest('[data-asistencia]');
    if (asistencia) {
      const atendida = asistencia.dataset.asistencia === '4';
      const r = await confirmar({
        titulo: 'Registrar asistencia',
        texto: `¿Confirma que la cita #${asistencia.dataset.id} quedó como «${atendida ? 'Atendida' : 'No asistió'}»? Esta acción no se puede deshacer.`,
        boton: 'Sí, registrar', conObservacion: true
      });
      if (!r.ok) return;
      ocupado(asistencia, true, 'Guardando…');
      const resp = await post('/Admin/RegistrarAsistencia', { id: asistencia.dataset.id, estadoCitaId: asistencia.dataset.asistencia, observacion: r.observacion });
      ocupado(asistencia, false);
      if (!resp.ok) { toast(resp.mensaje, 'danger'); return; }
      toast(resp.mensaje);
      setTimeout(() => window.location.reload(), 900);
      return;
    }

    const cancelar = e.target.closest('[data-cancelar-cita]');
    if (cancelar) {
      const r = await confirmar({
        titulo: 'Cancelar cita',
        texto: `¿Desea cancelar la cita #${cancelar.dataset.id} de ${cancelar.dataset.paciente}? Se liberará el espacio y se enviará un aviso por correo al paciente.`,
        boton: 'Sí, cancelar cita', peligro: true, conObservacion: true, etiquetaObservacion: 'Motivo de la cancelación (opcional)'
      });
      if (!r.ok) return;
      ocupado(cancelar, true, 'Cancelando…');
      const resp = await post('/Admin/CancelarCita', { id: cancelar.dataset.id, observacion: r.observacion });
      ocupado(cancelar, false);
      if (!resp.ok) { toast(resp.mensaje, 'danger'); return; }
      toast(resp.mensaje, resp.correoEnviado === false ? 'warning' : 'success');
      setTimeout(() => window.location.reload(), 1200);
      return;
    }

    const reprogramar = e.target.closest('[data-reprogramar-cita]');
    if (reprogramar) abrirReprogramacion(reprogramar.dataset);
  });

  const modalReprogramarEl = $('#modalReprogramar');
  const modalReprogramar = modalReprogramarEl && window.bootstrap ? new bootstrap.Modal(modalReprogramarEl) : null;
  let datosReprogramacion = null, horarioElegido = '';

  const selectorAdmin = modalReprogramarEl ? window.MF.SelectorHorarios({
    contenedor: $('#selectorHorariosAdmin'),
    endpoint: modalReprogramarEl.dataset.urlDisponibilidad,
    parametros: () => datosReprogramacion && {
      medicoId: datosReprogramacion.medico, clinicaId: datosReprogramacion.clinica, servicioId: datosReprogramacion.servicio
    },
    alSeleccionar: (valor, texto) => {
      horarioElegido = valor;
      $('#confirmarReprogramacion').disabled = false;
      $('#horarioElegidoAdmin').textContent = `Nuevo horario: ${texto}`;
    }
  }) : null;

  function abrirReprogramacion(datos) {
    datosReprogramacion = datos;
    horarioElegido = '';
    $('#reprogramarResumen').textContent = `Cita #${datos.id} · ${datos.paciente} · ${datos.descripcion}`;
    $('#horarioElegidoAdmin').textContent = '';
    $('#confirmarReprogramacion').disabled = true;
    selectorAdmin?.cargar();
    modalReprogramar?.show();
  }

  $('#confirmarReprogramacion')?.addEventListener('click', async e => {
    if (!horarioElegido || !datosReprogramacion) return;
    const boton = e.currentTarget;
    ocupado(boton, true, 'Guardando…');
    const r = await post('/Admin/ReprogramarCita', { id: datosReprogramacion.id, nuevaFechaHoraInicio: horarioElegido });
    ocupado(boton, false);
    if (!r.ok) { toast(r.mensaje, 'danger'); selectorAdmin?.cargar(); return; }
    modalReprogramar?.hide();
    toast(r.mensaje, r.correoEnviado === false ? 'warning' : 'success');
    setTimeout(() => window.location.reload(), 1200);
  });
})();

// Cuenta del médico (Catálogos > Médicos)
(() => {
  'use strict';
  const { $, toast, confirmar, post, ocupado } = window.MF;
  const modalEl = $('#modalCuentaMedico');
  if (!modalEl) return;
  const modal = window.bootstrap ? new bootstrap.Modal(modalEl) : null;
  const form = $('#formCuentaMedico');
  const error = $('[data-error-cuenta]', form);

  document.addEventListener('click', async e => {
    const abrir = e.target.closest('[data-cuenta-medico]');
    if (abrir) {
      form.reset();
      error.hidden = true;
      $('#cuentaMedicoId').value = abrir.dataset.id;
      $('#cuentaCorreo').value = abrir.dataset.correo || '';
      $('#cuentaMedicoNombre').textContent = abrir.dataset.tieneCuenta === '1'
        ? `${abrir.dataset.nombre} ya tiene cuenta. Si escribe otro correo, la cuenta anterior pierde el rol Médico.`
        : `Cree o vincule la cuenta con la que ${abrir.dataset.nombre} va a iniciar sesión.`;
      modal?.show();
      return;
    }
    const quitar = e.target.closest('[data-quitar-cuenta-medico]');
    if (quitar) {
      const r = await confirmar({
        titulo: 'Quitar cuenta',
        texto: `¿Quitar la cuenta de ${quitar.dataset.nombre}? Ya no podrá entrar como médico. Si la cuenta no tiene otro rol, quedará desactivada.`,
        boton: 'Sí, quitar', peligro: true
      });
      if (!r.ok) return;
      ocupado(quitar, true, 'Quitando…');
      const resp = await post('/AdminCatalogos/DesvincularCuentaMedico', { id: quitar.dataset.id });
      ocupado(quitar, false);
      if (!resp.ok) { toast(resp.mensaje, 'danger'); return; }
      toast(resp.mensaje);
      setTimeout(() => window.location.reload(), 900);
    }
  });

  form.addEventListener('submit', async e => {
    e.preventDefault();
    error.hidden = true;
    if (!form.checkValidity()) { form.reportValidity(); return; }
    const boton = $('button[type=submit]', form);
    ocupado(boton, true, 'Guardando…');
    const resp = await post(form.action, new FormData(form));
    ocupado(boton, false);
    if (!resp.ok) { error.textContent = resp.mensaje; error.hidden = false; error.focus(); return; }
    modal?.hide();
    toast(resp.mensaje);
    setTimeout(() => window.location.reload(), 1100);
  });
})();
