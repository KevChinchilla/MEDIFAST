// Confirmación al cancelar una cita
(() => {
  'use strict';
  document.addEventListener('submit', async e => {
    const form = e.target.closest('.mf-form-cancelar');
    if (!form || form.dataset.confirmado === '1') return;
    e.preventDefault();
    const r = await window.MF.confirmar({
      titulo: 'Cancelar cita',
      texto: '¿Desea cancelar esta cita? El espacio quedará libre para otra persona y le enviaremos un aviso por correo.',
      boton: 'Sí, cancelar cita',
      peligro: true,
      conObservacion: true,
      etiquetaObservacion: 'Motivo de la cancelación (opcional)'
    });
    if (!r.ok) return;
    form.querySelector('input[name="observacion"]').value = r.observacion;
    form.dataset.confirmado = '1';
    form.requestSubmit();
  }, true);
})();
