// Reprogramar cita con los horarios disponibles
(() => {
  'use strict';
  const { $ } = window.MF;
  const form = $('#formReprogramar');
  if (!form) return;
  const campo = $('#nuevaFecha');
  const elegido = $('#horarioElegido');
  const selector = window.MF.SelectorHorarios({
    contenedor: $('#selectorHorarios'),
    endpoint: form.dataset.urlDisponibilidad,
    parametros: () => ({ medicoId: form.dataset.medico, clinicaId: form.dataset.clinica, servicioId: form.dataset.servicio }),
    alSeleccionar: (valor, texto) => {
      campo.value = valor;
      elegido.textContent = `Nuevo horario: ${texto}`;
      elegido.hidden = false;
      const error = form.querySelector('[data-valmsg-for="NuevaFechaHoraInicio"]');
      if (error) error.textContent = '';
    }
  });
  selector.cargar();
  form.addEventListener('submit', e => {
    if (!campo.value) {
      e.preventDefault();
      const error = form.querySelector('[data-valmsg-for="NuevaFechaHoraInicio"]');
      if (error) error.textContent = 'Elija un horario disponible del calendario.';
    }
  }, true);
})();
