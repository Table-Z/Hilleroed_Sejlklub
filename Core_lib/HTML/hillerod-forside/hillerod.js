(function () {
  // Manglende billeder: fjern dem, så farveforløbet bagved vises
  document.querySelectorAll('img').forEach(function (img) {
    var hide = function () { img.style.display = 'none'; };
    img.addEventListener('error', hide);
    if (img.complete && img.naturalWidth === 0) hide();
  });

  // Tæller og afsløring af plader
  var plates = document.querySelectorAll('[data-plate]');
  var counter = document.getElementById('plateCounter');
  var total = document.getElementById('plateTotal');
  if (total) total.textContent = String(plates.length).padStart(2, '0');
  if ('IntersectionObserver' in window) {
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (e) {
        if (e.isIntersecting) {
          e.target.classList.add('is-visible');
          if (counter) counter.textContent = e.target.getAttribute('data-plate');
        }
      });
    }, { threshold: 0.5 });
    plates.forEach(function (p) { io.observe(p); });
  } else {
    plates.forEach(function (p) { p.classList.add('is-visible'); });
  }

  // Nyt fra klubben: vælg et indlæg
  var entries = document.querySelectorAll('.lookbook__journal-entry');
  var contents = document.querySelectorAll('.lookbook__journal-content');
  entries.forEach(function (li) {
    li.addEventListener('click', function () {
      var i = li.getAttribute('data-journal');
      entries.forEach(function (x) { x.classList.toggle('is-active', x === li); });
      contents.forEach(function (c) {
        c.classList.toggle('is-active', c.getAttribute('data-journal-content') === i);
      });
    });
  });

  // Mobilmenu: markér den aktuelle sektion
  var links = document.querySelectorAll('.mobile-nav a');
  links.forEach(function (a) {
    a.addEventListener('click', function () {
      links.forEach(function (x) { x.classList.toggle('active', x === a); });
    });
  });
})();
