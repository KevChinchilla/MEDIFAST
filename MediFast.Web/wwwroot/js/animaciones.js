// Animaciones de entrada, al hacer scroll y efectos de las tarjetas
(() => {
  'use strict';
  // Si el usuario pidió menos movimiento en su sistema, no se anima nada
  if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

  const raiz = document.documentElement;
  raiz.classList.add('mf-anim');

  // Pequeño latido junto al título de cada página
  const etiqueta = document.querySelector('.mf-page-container > div:first-of-type > .eyebrow, .mf-page-container > .mb-4:first-of-type .eyebrow');
  if (etiqueta && !etiqueta.closest('.hero-medifast')) {
    const ns = 'http://www.w3.org/2000/svg';
    const svg = document.createElementNS(ns, 'svg');
    svg.setAttribute('viewBox', '0 0 300 48');
    svg.setAttribute('class', 'mf-trazo mf-bucle mf-ecg-mini');
    svg.setAttribute('aria-hidden', 'true');
    const path = document.createElementNS(ns, 'path');
    path.setAttribute('pathLength', '1');
    path.setAttribute('d', 'M0 26 H96 L106 26 L114 8 L124 44 L134 4 L144 26 H300');
    svg.append(path);
    etiqueta.prepend(svg);
  }

  // Qué se anima al aparecer: bloques de la página y tarjetas de las listas
  const bloques = document.querySelectorAll(
    '.mf-page-container > *:not(.alert):not(.hero-medifast):not(script), .auth-card, .mf-auth-side-inner');
  const tarjetas = document.querySelectorAll(
    '.row > [class*="col"] > .card, .row > [class*="col"] > .metric-card, .row > [class*="col"] > .mf-proxima-cita, .row > .mf-item');

  const marcar = (el, retraso) => {
    el.classList.add('mf-revelar');
    el.style.setProperty('--mf-retraso', `${retraso}ms`);
  };
  bloques.forEach(el => marcar(el, 0));
  // Las tarjetas de una misma fila entran una detrás de otra
  tarjetas.forEach(el => {
    const hermanos = Array.from(el.closest('.row')?.children ?? []);
    const indice = Math.max(0, hermanos.indexOf(el.closest('.row > *')));
    marcar(el, Math.min(indice, 8) * 70);
  });

  const todos = document.querySelectorAll('.mf-revelar');
  const mostrar = el => {
    el.classList.add('mf-visible');
    // Al terminar se quitan las clases para que el hover de las tarjetas no tenga retraso
    const limpiar = ev => {
      if (ev.target !== el || ev.propertyName !== 'opacity') return;
      el.classList.remove('mf-revelar', 'mf-visible');
      el.style.removeProperty('--mf-retraso');
      el.removeEventListener('transitionend', limpiar);
    };
    el.addEventListener('transitionend', limpiar);
  };
  if (!('IntersectionObserver' in window)) { todos.forEach(mostrar); return; }

  const observador = new IntersectionObserver(entradas => {
    entradas.forEach(e => {
      if (!e.isIntersecting) return;
      mostrar(e.target);
      observador.unobserve(e.target);
    });
  }, { threshold: 0.08, rootMargin: '0px 0px -30px 0px' });
  todos.forEach(el => observador.observe(el));
  // Por si algo queda fuera del observador (por ejemplo, al imprimir)
  window.addEventListener('beforeprint', () => todos.forEach(mostrar));

  // Brillo que sigue al mouse en las tarjetas
  document.querySelectorAll('.card, .metric-card, .hero-card').forEach(t => {
    t.classList.add('mf-brillo');
    t.addEventListener('pointermove', ev => {
      const r = t.getBoundingClientRect();
      t.style.setProperty('--mx', `${ev.clientX - r.left}px`);
      t.style.setProperty('--my', `${ev.clientY - r.top}px`);
    });
  });

  // Los números del panel suben desde 0
  const contar = el => {
    const final = parseInt(el.textContent, 10);
    if (!Number.isFinite(final) || final <= 0) return;
    const inicio = performance.now(), duracion = 900;
    const paso = ahora => {
      const p = Math.min(1, (ahora - inicio) / duracion);
      el.textContent = String(Math.round(final * (1 - Math.pow(1 - p, 3))));
      if (p < 1) requestAnimationFrame(paso);
    };
    el.textContent = '0';
    requestAnimationFrame(paso);
  };
  document.querySelectorAll('.metric-card strong').forEach(contar);
})();
