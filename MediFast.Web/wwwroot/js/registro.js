// Validación de la identificación según el tipo
(() => {
  'use strict';
  const { $ } = window.MF;
  const tipo = $('#TipoIdentificacion'), numero = $('#Identificacion');
  if (!tipo || !numero) return;
  const ayuda = $('#ayudaIdentificacion');
  const formatos = {
    Nacional: { patron: /^\d{9}$/, texto: '9 dígitos, sin guiones. Ejemplo: 101110111', modo: 'numeric', max: 9 },
    DIMEX: { patron: /^\d{11,12}$/, texto: '11 o 12 dígitos, sin guiones.', modo: 'numeric', max: 12 },
    Pasaporte: { patron: /^[A-Za-z0-9]{6,20}$/, texto: 'De 6 a 20 letras o números.', modo: 'text', max: 20 }
  };
  const error = () => document.querySelector('[data-valmsg-for="Identificacion"]');
  const validar = mostrar => {
    const f = formatos[tipo.value] ?? formatos.Nacional;
    const limpio = numero.value.replace(/[\s-]/g, '');
    if (limpio !== numero.value) numero.value = limpio;
    const ok = !limpio || f.patron.test(limpio);
    if (mostrar && error()) error().textContent = ok ? '' : 'La identificación no tiene el formato correcto para el tipo seleccionado.';
    numero.classList.toggle('is-invalid', mostrar && !ok);
    numero.classList.toggle('is-valid', !!limpio && ok);
    return ok;
  };
  const aplicarTipo = () => {
    const f = formatos[tipo.value] ?? formatos.Nacional;
    numero.setAttribute('inputmode', f.modo);
    numero.maxLength = f.max;
    if (ayuda) ayuda.textContent = f.texto;
    if (numero.value) validar(true);
  };
  tipo.addEventListener('change', aplicarTipo);
  numero.addEventListener('input', () => validar(false));
  numero.addEventListener('blur', () => validar(true));
  numero.form?.addEventListener('submit', e => { if (!validar(true)) { e.preventDefault(); e.stopImmediatePropagation(); numero.focus(); } }, true);
  aplicarTipo();

  // Fecha de nacimiento: no futura y máximo 120 años
  const nacimiento = $('#FechaNacimiento');
  if (nacimiento) {
    const hoy = new Date();
    const iso = d => d.toISOString().slice(0, 10);
    nacimiento.max = iso(hoy);
    nacimiento.min = iso(new Date(hoy.getFullYear() - 120, hoy.getMonth(), hoy.getDate()));
  }
})();
