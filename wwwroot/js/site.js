(function () {
    'use strict';

    var navbarCollapse = document.getElementById('mainNavbar');

    if (navbarCollapse) {
        navbarCollapse.querySelectorAll('.nav-link').forEach(function (link) {
            link.addEventListener('click', function () {
                if (navbarCollapse.classList.contains('show')) {
                    var toggler = document.querySelector('.navbar-toggler');
                    if (toggler) {
                        toggler.click();
                    }
                }
            });
        });
    }

    var skillBars = document.querySelectorAll('.skill-progress .progress-bar');

    if (skillBars.length && 'IntersectionObserver' in window) {
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    var bar = entry.target;
                    var width = bar.style.width;
                    bar.style.width = '0';
                    requestAnimationFrame(function () {
                        bar.style.width = width;
                    });
                    observer.unobserve(bar);
                }
            });
        }, { threshold: 0.3 });

        skillBars.forEach(function (bar) {
            observer.observe(bar);
        });
    }

    var header = document.querySelector('.site-header');

    if (header) {
        window.addEventListener('scroll', function () {
            header.classList.toggle('scrolled', window.scrollY > 10);
        }, { passive: true });
    }
})();
