// wwwroot/js/theme.js
(function () {
    var root = document.documentElement;
    var btn = document.getElementById('themeToggle');
    if (!btn) return;

    function apply(theme) {
        var dark = theme === 'dark';
        root.setAttribute('data-theme', theme);
        root.setAttribute('data-bs-theme', theme);
        btn.querySelector('i').className = dark ? 'ti ti-sun' : 'ti ti-moon';
        btn.setAttribute('aria-pressed', String(dark));
    }

    apply(root.getAttribute('data-theme') || 'light');

    btn.addEventListener('click', function () {
        var next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
        apply(next);
        try { localStorage.setItem('shikhsa-theme', next); } catch (e) { }
    });
})();