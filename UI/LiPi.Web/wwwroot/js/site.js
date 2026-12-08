// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Theme toggle (dark/light mode)
(function () {
    var btn = document.getElementById('themeToggle');
    var icon = document.getElementById('themeIcon');
    if (!btn || !icon) return;

    function updateIcon(theme) {
        if (theme === 'dark') {
            icon.className = 'bi bi-sun-fill';
        } else {
            icon.className = 'bi bi-moon-stars-fill';
        }
    }

    var currentTheme = document.documentElement.getAttribute('data-bs-theme') || 'light';
    updateIcon(currentTheme);

    btn.addEventListener('click', function () {
        var theme = document.documentElement.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-bs-theme', theme);
        localStorage.setItem('theme', theme);
        updateIcon(theme);
    });
})();

// Close mobile nav on link click (better mobile UX)
(function () {
    var navCollapse = document.getElementById('navbarContent');
    if (!navCollapse) return;

    var navLinks = navCollapse.querySelectorAll('.nav-link:not(.dropdown-toggle), .dropdown-item');
    navLinks.forEach(function (link) {
        link.addEventListener('click', function () {
            var bsCollapse = bootstrap.Collapse.getInstance(navCollapse);
            if (bsCollapse && navCollapse.classList.contains('show')) {
                bsCollapse.hide();
            }
        });
    });
})();

// Scroll-to-top button
(function () {
    var scrollBtn = document.getElementById('scrollToTop');
    if (!scrollBtn) return;

    window.addEventListener('scroll', function () {
        if (window.scrollY > 300) {
            scrollBtn.classList.add('visible');
        } else {
            scrollBtn.classList.remove('visible');
        }
    });

    scrollBtn.addEventListener('click', function () {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
})();
