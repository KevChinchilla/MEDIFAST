// Funciones generales que usan todas las páginas
window.MF = (() => {
  'use strict';

  const root = document.documentElement;

  // Tema guardado
  try {
    const preferido = localStorage.getItem('medifast-theme');
    if (preferido === 'dark' || preferido === 'light') root.setAttribute('data-bs-theme', preferido);
  } catch (_) { /* navegador sin almacenamiento local */ }

  // Utilidades
  const $ = (selector, contexto = document) => contexto.querySelector(selector);
  const $$ = (selector, contexto = document) => Array.from(contexto.querySelectorAll(selector));
  const normalizar = texto => (texto || '').toString().toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '').trim();
  const crear = (etiqueta, clase, texto) => {
    const el = document.createElement(etiqueta);
    if (clase) el.className = clase;
    if (texto !== undefined && texto !== null) el.textContent = texto;
    return el;
  };

  // Mensajes emergentes
  function toast(mensaje, tipo = 'success') {
    let contenedor = $('#mfToasts');
    if (!contenedor) {
      contenedor = crear('div', 'toast-container position-fixed top-0 end-0 p-3');
      contenedor.id = 'mfToasts';
      document.body.append(contenedor);
    }
    const iconos = { success: '✓', danger: '⚠', warning: '!', info: 'ℹ' };
    const el = crear('div', `toast align-items-center text-bg-${tipo} border-0 mf-toast`);
    el.setAttribute('role', tipo === 'danger' ? 'alert' : 'status');
    el.setAttribute('aria-live', tipo === 'danger' ? 'assertive' : 'polite');
    el.setAttribute('aria-atomic', 'true');
    const fila = crear('div', 'd-flex');
    const cuerpo = crear('div', 'toast-body', `${iconos[tipo] || ''} ${mensaje}`);
    const cerrar = crear('button', `btn-close ${tipo === 'warning' || tipo === 'info' ? '' : 'btn-close-white'} me-2 m-auto`);
    cerrar.type = 'button';
    cerrar.setAttribute('data-bs-dismiss', 'toast');
    cerrar.setAttribute('aria-label', 'Cerrar');
    fila.append(cuerpo, cerrar);
    el.append(fila);
    contenedor.append(el);
    if (window.bootstrap?.Toast) {
      const instancia = new bootstrap.Toast(el, { delay: tipo === 'danger' ? 9000 : 6000 });
      el.addEventListener('hidden.bs.toast', () => el.remove());
      instancia.show();
    }
  }

  // Ventana de confirmación
  function confirmar({ titulo = 'Confirmar acción', texto = '¿Desea continuar?', boton = 'Sí, continuar', peligro = false, conObservacion = false, etiquetaObservacion = 'Observación (opcional)' } = {}) {
    return new Promise(resolve => {
      if (!window.bootstrap?.Modal) { resolve(window.confirm(texto) ? { ok: true, observacion: '' } : { ok: false }); return; }

      const modal = crear('div', 'modal fade');
      modal.tabIndex = -1;
      modal.setAttribute('aria-modal', 'true');
      modal.setAttribute('role', 'dialog');
      const idTitulo = `mfConfirmar${Date.now()}`;
      modal.setAttribute('aria-labelledby', idTitulo);
      const dialogo = crear('div', 'modal-dialog modal-dialog-centered');
      const contenido = crear('div', 'modal-content');
      const encabezado = crear('div', 'modal-header');
      const h = crear('h2', 'modal-title h5', titulo); h.id = idTitulo;
      const x = crear('button', 'btn-close'); x.type = 'button'; x.setAttribute('data-bs-dismiss', 'modal'); x.setAttribute('aria-label', 'Cerrar');
      encabezado.append(h, x);
      const cuerpo = crear('div', 'modal-body');
      cuerpo.append(crear('p', 'mb-0', texto));
      let area = null;
      if (conObservacion) {
        const idArea = `${idTitulo}Obs`;
        const etiqueta = crear('label', 'form-label mt-3', etiquetaObservacion); etiqueta.htmlFor = idArea;
        area = crear('textarea', 'form-control'); area.id = idArea; area.maxLength = 250; area.rows = 3; area.dataset.contador = '';
        cuerpo.append(etiqueta, area);
      }
      const pie = crear('div', 'modal-footer');
      const no = crear('button', 'btn btn-outline-secondary', 'No, volver'); no.type = 'button'; no.setAttribute('data-bs-dismiss', 'modal');
      const si = crear('button', `btn ${peligro ? 'btn-danger' : 'btn-primary'}`, boton); si.type = 'button';
      pie.append(no, si);
      contenido.append(encabezado, cuerpo, pie);
      dialogo.append(contenido);
      modal.append(dialogo);
      document.body.append(modal);

      let respuesta = { ok: false };
      si.addEventListener('click', () => { respuesta = { ok: true, observacion: area?.value.trim() ?? '' }; instancia.hide(); });
      modal.addEventListener('shown.bs.modal', () => (area ?? si).focus());
      modal.addEventListener('hidden.bs.modal', () => { modal.remove(); resolve(respuesta); });
      const instancia = new bootstrap.Modal(modal);
      if (area) activarContador(area);
      instancia.show();
    });
  }

  // Llamadas AJAX (con el token antiforgery)
  function tokenAntifalsificacion() {
    return $('#mfAntiforgery input[name="__RequestVerificationToken"]')?.value
      ?? $('input[name="__RequestVerificationToken"]')?.value ?? '';
  }

  async function post(url, datos) {
    const cuerpo = datos instanceof FormData ? datos : new URLSearchParams(datos);
    try {
      const respuesta = await fetch(url, {
        method: 'POST',
        body: cuerpo,
        credentials: 'same-origin',
        headers: { 'RequestVerificationToken': tokenAntifalsificacion(), 'X-Requested-With': 'XMLHttpRequest' }
      });
      if (respuesta.status === 401 || respuesta.redirected && /\/Cuenta\/Login/i.test(respuesta.url)) {
        window.location.href = '/Cuenta/Login';
        return { ok: false, mensaje: 'Su sesión expiró. Inicie sesión de nuevo para continuar.' };
      }
      const tipo = respuesta.headers.get('content-type') || '';
      if (!tipo.includes('application/json')) return { ok: false, mensaje: 'No fue posible completar la operación. Intente de nuevo.' };
      return await respuesta.json();
    } catch {
      return { ok: false, mensaje: 'No es posible conectar con el servicio en este momento. Intente más tarde.' };
    }
  }

  async function getJson(url) {
    try {
      const respuesta = await fetch(url, { credentials: 'same-origin', headers: { 'X-Requested-With': 'XMLHttpRequest' } });
      if (respuesta.status === 401) { window.location.href = '/Cuenta/Login'; return { ok: false, datos: null, mensaje: 'Su sesión expiró.' }; }
      const datos = await respuesta.json().catch(() => null);
      return { ok: respuesta.ok, datos, mensaje: datos?.mensaje ?? (respuesta.ok ? '' : 'No fue posible consultar la información.') };
    } catch {
      return { ok: false, datos: null, mensaje: 'No es posible conectar con el servicio en este momento. Intente más tarde.' };
    }
  }

  // Botón cargando
  function ocupado(boton, activo, texto = 'Procesando…') {
    if (!boton) return;
    if (activo) {
      boton.dataset.textoOriginal ??= boton.innerHTML;
      boton.disabled = true;
      boton.replaceChildren(crear('span', 'spinner-border spinner-border-sm me-2'), document.createTextNode(texto));
      boton.firstChild.setAttribute('aria-hidden', 'true');
    } else {
      boton.disabled = false;
      if (boton.dataset.textoOriginal) boton.innerHTML = boton.dataset.textoOriginal;
    }
  }

  // Contador de caracteres
  function activarContador(campo) {
    if (campo.dataset.contadorListo) return;
    campo.dataset.contadorListo = '1';
    const maximo = Number(campo.maxLength) || 250;
    const ayuda = crear('div', 'form-text text-end mf-contador');
    ayuda.setAttribute('aria-live', 'polite');
    campo.after(ayuda);
    const actualizar = () => {
      const restante = maximo - campo.value.length;
      ayuda.textContent = `${restante} caracteres disponibles`;
      ayuda.classList.toggle('text-danger', restante <= 20);
    };
    campo.addEventListener('input', actualizar);
    actualizar();
  }

  // Teléfono con formato ####-####
  function activarMascaraTelefono(campo) {
    campo.setAttribute('inputmode', 'numeric');
    campo.maxLength = 9;
    campo.addEventListener('input', () => {
      const digitos = campo.value.replace(/\D/g, '').slice(0, 8);
      campo.value = digitos.length > 4 ? `${digitos.slice(0, 4)}-${digitos.slice(4)}` : digitos;
    });
  }

  // Mostrar / ocultar contraseña
  function activarMostrarContrasena(campo) {
    if (campo.parentElement?.classList.contains('input-group')) return;
    const grupo = crear('div', 'input-group');
    campo.parentNode.insertBefore(grupo, campo);
    grupo.append(campo);
    const boton = crear('button', 'btn btn-outline-secondary mf-password-toggle', 'Mostrar');
    boton.type = 'button';
    boton.setAttribute('aria-label', 'Mostrar contraseña');
    boton.setAttribute('aria-pressed', 'false');
    boton.addEventListener('click', () => {
      const visible = campo.type === 'text';
      campo.type = visible ? 'password' : 'text';
      boton.textContent = visible ? 'Mostrar' : 'Ocultar';
      boton.setAttribute('aria-pressed', String(!visible));
      boton.setAttribute('aria-label', visible ? 'Mostrar contraseña' : 'Ocultar contraseña');
    });
    grupo.append(boton);
    // El mensaje de error queda debajo
    const mensaje = grupo.parentNode.querySelector(`[data-valmsg-for="${campo.name}"]`);
    if (mensaje) grupo.after(mensaje);
  }

  // Medidor de contraseña
  function activarFortaleza(campo) {
    const reglas = [
      { prueba: v => v.length >= 8, texto: 'Al menos 8 caracteres' },
      { prueba: v => /[A-Z]/.test(v), texto: 'Una letra mayúscula' },
      { prueba: v => /[a-z]/.test(v), texto: 'Una letra minúscula' },
      { prueba: v => /\d/.test(v), texto: 'Un número' }
    ];
    const caja = crear('div', 'mf-fortaleza mt-2');
    const barra = crear('div', 'progress'); barra.setAttribute('role', 'progressbar'); barra.setAttribute('aria-label', 'Fortaleza de la contraseña');
    const relleno = crear('div', 'progress-bar'); barra.append(relleno);
    const lista = crear('ul', 'list-unstyled small mb-0 mt-2');
    const items = reglas.map(r => { const li = crear('li', 'text-muted', `○ ${r.texto}`); lista.append(li); return li; });
    caja.append(barra, lista);
    (campo.closest('.input-group') ?? campo).after(caja);
    const actualizar = () => {
      const valor = campo.value;
      let cumplidas = 0;
      reglas.forEach((r, i) => {
        const ok = r.prueba(valor);
        if (ok) cumplidas++;
        items[i].textContent = `${ok ? '✓' : '○'} ${r.texto}`;
        items[i].className = ok ? 'text-success' : 'text-muted';
      });
      const porcentaje = (cumplidas / reglas.length) * 100;
      relleno.style.width = `${porcentaje}%`;
      relleno.className = `progress-bar ${cumplidas <= 1 ? 'bg-danger' : cumplidas < 4 ? 'bg-warning' : 'bg-success'}`;
      barra.setAttribute('aria-valuenow', String(porcentaje));
    };
    campo.addEventListener('input', actualizar);
    actualizar();
  }

  // Filtros de las páginas públicas
  function activarFiltroLista(contenedor) {
    const objetivo = $(contenedor.dataset.filtroLista);
    if (!objetivo) return;
    const items = $$('.mf-item', objetivo);
    const sinResultados = $(contenedor.dataset.sinResultados || '#sinResultados');
    const contador = $('[data-filtro-contador]', contenedor);
    const controles = $$('[data-filtro]', contenedor);
    const aplicar = () => {
      let visibles = 0;
      items.forEach(item => {
        const coincide = controles.every(control => {
          const valor = normalizar(control.value);
          if (!valor) return true;
          const campo = control.dataset.filtro;
          if (campo === 'texto') return normalizar(item.dataset.texto).includes(valor);
          return normalizar(item.dataset[campo]).split('|').includes(valor);
        });
        item.hidden = !coincide;
        if (coincide) visibles++;
      });
      if (sinResultados) sinResultados.hidden = visibles > 0;
      if (contador) contador.textContent = `${visibles} de ${items.length} resultados`;
    };
    controles.forEach(c => c.addEventListener(c.tagName === 'SELECT' ? 'change' : 'input', aplicar));
    $('[data-filtro-limpiar]', contenedor)?.addEventListener('click', () => { controles.forEach(c => { c.value = ''; }); aplicar(); });
    aplicar();
  }

  // Tablas: búsqueda, filtros, orden y paginación
  function activarTabla(tabla) {
    const porPagina = Number(tabla.dataset.porPagina) || 10;
    const cuerpo = tabla.tBodies[0];
    if (!cuerpo) return;
    const filas = () => Array.from(cuerpo.rows).filter(f => !f.classList.contains('mf-sin-datos'));
    const buscador = $(`[data-tabla-buscar="#${tabla.id}"]`);
    const filtros = $$(`[data-tabla-filtro="#${tabla.id}"]`);
    const info = $(`[data-tabla-info="#${tabla.id}"]`);
    const paginacion = crear('nav', 'mf-paginacion d-flex justify-content-center mt-3');
    paginacion.setAttribute('aria-label', 'Paginación de la tabla');
    (tabla.closest('.table-responsive') ?? tabla).after(paginacion);
    let pagina = 1;

    const coincidentes = () => {
      const texto = normalizar(buscador?.value);
      return filas().filter(fila => {
        if (texto && !normalizar(fila.dataset.texto ?? fila.textContent).includes(texto)) return false;
        return filtros.every(f => !f.value || normalizar(fila.dataset[f.dataset.columna]).split('|').includes(normalizar(f.value)));
      });
    };

    const pintar = () => {
      const lista = coincidentes();
      const totalPaginas = Math.max(1, Math.ceil(lista.length / porPagina));
      pagina = Math.min(pagina, totalPaginas);
      filas().forEach(f => { f.hidden = true; });
      lista.slice((pagina - 1) * porPagina, pagina * porPagina).forEach(f => { f.hidden = false; });
      let vacio = $('.mf-sin-datos', cuerpo);
      if (!lista.length) {
        if (!vacio) {
          vacio = crear('tr', 'mf-sin-datos');
          const celda = crear('td', 'text-center text-muted py-4', 'No encontramos resultados con esos filtros. Pruebe quitando alguno.');
          celda.colSpan = tabla.tHead?.rows[0]?.cells.length || 1;
          vacio.append(celda);
          cuerpo.append(vacio);
        }
        vacio.hidden = false;
      } else if (vacio) vacio.hidden = true;
      if (info) info.textContent = `${lista.length} de ${filas().length} registros`;

      paginacion.replaceChildren();
      if (totalPaginas <= 1) return;
      const ul = crear('ul', 'pagination mb-0 flex-wrap');
      const boton = (texto, destino, deshabilitado, activo, etiqueta) => {
        const li = crear('li', `page-item${deshabilitado ? ' disabled' : ''}${activo ? ' active' : ''}`);
        const b = crear('button', 'page-link', texto); b.type = 'button';
        if (etiqueta) b.setAttribute('aria-label', etiqueta);
        if (activo) b.setAttribute('aria-current', 'page');
        b.disabled = deshabilitado;
        b.addEventListener('click', () => { pagina = destino; pintar(); tabla.scrollIntoView({ behavior: 'smooth', block: 'start' }); });
        li.append(b); ul.append(li);
      };
      boton('‹', pagina - 1, pagina === 1, false, 'Página anterior');
      for (let i = 1; i <= totalPaginas; i++) boton(String(i), i, false, i === pagina, `Página ${i}`);
      boton('›', pagina + 1, pagina === totalPaginas, false, 'Página siguiente');
      paginacion.append(ul);
    };

    buscador?.addEventListener('input', () => { pagina = 1; pintar(); });
    filtros.forEach(f => f.addEventListener('change', () => { pagina = 1; pintar(); }));

    // Ordenar al hacer clic en el encabezado
    $$('th[data-ordenar]', tabla).forEach(th => {
      th.classList.add('mf-ordenable');
      th.tabIndex = 0;
      th.setAttribute('aria-sort', 'none');
      const ordenar = () => {
        const asc = th.getAttribute('aria-sort') !== 'ascending';
        $$('th[data-ordenar]', tabla).forEach(o => o.setAttribute('aria-sort', 'none'));
        th.setAttribute('aria-sort', asc ? 'ascending' : 'descending');
        const clave = th.dataset.ordenar, tipo = th.dataset.tipo || 'texto';
        const valor = f => {
          const v = f.dataset[clave] ?? '';
          return tipo === 'numero' || tipo === 'fecha' ? Number(v) || 0 : normalizar(v);
        };
        filas().sort((a, b) => (valor(a) > valor(b) ? 1 : valor(a) < valor(b) ? -1 : 0) * (asc ? 1 : -1))
          .forEach(f => cuerpo.append(f));
        pintar();
      };
      th.addEventListener('click', ordenar);
      th.addEventListener('keydown', e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); ordenar(); } });
    });

    tabla.mfRepintar = pintar;
    tabla.mfCoincidentes = coincidentes;
    pintar();
  }

  // Exportar tabla a CSV
  function exportarCsv(boton) {
    const tabla = $(boton.dataset.exportarCsv);
    if (!tabla) return;
    const encabezados = Array.from(tabla.tHead.rows[0].cells);
    const incluir = encabezados.map(th => th.dataset.csv !== 'no');
    const celda = texto => `"${(texto || '').replace(/\s+/g, ' ').trim().replace(/"/g, '""')}"`;
    const filas = (tabla.mfCoincidentes ? tabla.mfCoincidentes() : Array.from(tabla.tBodies[0].rows))
      .filter(f => !f.classList.contains('mf-sin-datos'));
    const lineas = [encabezados.filter((_, i) => incluir[i]).map(th => celda(th.textContent)).join(';')];
    filas.forEach(f => lineas.push(Array.from(f.cells).filter((_, i) => incluir[i]).map(c => celda(c.dataset.csv ?? c.innerText ?? c.textContent)).join(';')));
    // El BOM es para que Excel lea bien las tildes
    const blob = new Blob(['\ufeff' + lineas.join('\r\n')], { type: 'text/csv;charset=utf-8' });
    const enlace = crear('a');
    enlace.href = URL.createObjectURL(blob);
    enlace.download = `${boton.dataset.archivo || 'medifast'}-${new Date().toISOString().slice(0, 10)}.csv`;
    document.body.append(enlace);
    enlace.click();
    enlace.remove();
    setTimeout(() => URL.revokeObjectURL(enlace.href), 1000);
    toast(`Se exportaron ${filas.length} registros.`, 'info');
  }

  // Aviso antes de que venza la sesión
  function activarAvisoSesion() {
    const expira = Date.parse(document.body.dataset.sesionExpira || '');
    if (!expira) return;
    const restante = expira - Date.now();
    const aviso = restante - 5 * 60 * 1000;
    if (aviso > 0) setTimeout(() => toast('Su sesión vencerá en 5 minutos. Guarde sus cambios; luego deberá iniciar sesión de nuevo.', 'warning'), aviso);
    if (restante > 0) setTimeout(() => { window.location.href = '/Cuenta/Login'; }, restante + 1000);
  }

  // Al cargar la página
  document.addEventListener('DOMContentLoaded', () => {
    // Menú en celular
    const sidebar = $('#mfSidebar'), backdrop = $('#mfBackdrop'), toggle = $('#mfMenuToggle');
    const cerrarMenu = () => { sidebar?.classList.remove('is-open'); backdrop?.classList.remove('is-open'); toggle?.setAttribute('aria-expanded', 'false'); };
    toggle?.addEventListener('click', () => {
      const abierto = sidebar?.classList.toggle('is-open') ?? false;
      backdrop?.classList.toggle('is-open', abierto);
      toggle.setAttribute('aria-expanded', String(abierto));
    });
    backdrop?.addEventListener('click', cerrarMenu);
    sidebar?.querySelectorAll('a').forEach(a => a.addEventListener('click', cerrarMenu));
    document.addEventListener('keydown', e => { if (e.key === 'Escape') cerrarMenu(); });

    // Modo oscuro
    const botonTema = $('#mfThemeToggle');
    const etiquetaTema = () => {
      const oscuro = root.getAttribute('data-bs-theme') === 'dark';
      if (!botonTema) return;
      botonTema.textContent = oscuro ? '☀' : '☾';
      botonTema.setAttribute('aria-label', oscuro ? 'Activar modo claro' : 'Activar modo oscuro');
      botonTema.setAttribute('title', oscuro ? 'Modo claro' : 'Modo oscuro');
      botonTema.setAttribute('aria-pressed', String(oscuro));
    };
    etiquetaTema();
    botonTema?.addEventListener('click', () => {
      const siguiente = root.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
      root.setAttribute('data-bs-theme', siguiente);
      try { localStorage.setItem('medifast-theme', siguiente); } catch (_) { /* sin almacenamiento */ }
      etiquetaTema();
    });

    // Formularios con data-confirm piden confirmación
    $$('form[data-confirm]').forEach(form => form.addEventListener('submit', async e => {
      if (form.dataset.confirmado === '1') return;
      e.preventDefault();
      if (window.jQuery && jQuery(form).valid && !jQuery(form).valid()) return;
      const r = await confirmar({ titulo: form.dataset.confirmTitulo || 'Confirmar acción', texto: form.dataset.confirm, boton: form.dataset.confirmBoton || 'Sí, continuar', peligro: form.hasAttribute('data-confirm-peligro') });
      if (r.ok) { form.dataset.confirmado = '1'; form.requestSubmit(); }
    }));

    // Evita que se envíe dos veces
    $$('form[method="post"]:not([data-ajax])').forEach(form => form.addEventListener('submit', e => {
      if (e.defaultPrevented) return;
      if (window.jQuery && jQuery(form).valid && !jQuery(form).valid()) return;
      if (form.hasAttribute('data-confirm') && form.dataset.confirmado !== '1') return;
      const boton = e.submitter ?? form.querySelector('[type="submit"]');
      if (form.dataset.enviando === '1') { e.preventDefault(); return; }
      form.dataset.enviando = '1';
      setTimeout(() => ocupado(boton, true, boton?.dataset.textoCargando || 'Procesando…'), 0);
    }));
    // Al volver con Atrás se reactivan los botones
    window.addEventListener('pageshow', () => $$('form[data-enviando="1"]').forEach(f => { f.dataset.enviando = ''; f.dataset.confirmado = ''; $$('[type="submit"]', f).forEach(b => ocupado(b, false)); }));

    $$('textarea[maxlength]').forEach(activarContador);
    $$('input[data-mascara="telefono"]').forEach(activarMascaraTelefono);
    $$('input[type="password"]:not([data-sin-mostrar])').forEach(activarMostrarContrasena);
    $$('input[data-fortaleza]').forEach(activarFortaleza);
    $$('[data-filtro-lista]').forEach(activarFiltroLista);
    $$('table[data-tabla-interactiva]').forEach(activarTabla);
    $$('[data-exportar-csv]').forEach(b => b.addEventListener('click', () => exportarCsv(b)));
    activarAvisoSesion();

    // Pone el foco en el primer campo con error
    $('.input-validation-error')?.focus();
  });

  // Mensaje de carga con una línea de latido animada
  function cargando(elemento, texto) {
    const ns = 'http://www.w3.org/2000/svg';
    const svg = document.createElementNS(ns, 'svg');
    svg.setAttribute('viewBox', '0 0 300 48');
    svg.setAttribute('class', 'mf-trazo mf-bucle mf-cargando-ecg');
    svg.setAttribute('aria-hidden', 'true');
    const path = document.createElementNS(ns, 'path');
    path.setAttribute('pathLength', '1');
    path.setAttribute('d', 'M0 26 H96 L106 26 L114 8 L124 44 L134 4 L144 26 H300');
    svg.append(path);
    elemento.replaceChildren(svg, document.createTextNode(texto));
  }

  return { $, $$, crear, normalizar, toast, confirmar, post, getJson, ocupado, activarContador, cargando };
})();
