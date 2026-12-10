// DelltonPlus website behaviour: theme switch, mobile menu, scroll effects and the contact form.
// Pages are swapped by Blazor enhanced navigation, so page-level setup runs again after every navigation.
(function () {
    'use strict';

    var root = document.documentElement;
    var observer = null;

    function storedTheme() {
        try { return localStorage.getItem('dp-theme') === 'light' ? 'light' : 'dark'; } catch (e) { return 'dark'; }
    }

    function applyTheme(theme) {
        root.setAttribute('data-theme', theme);
        root.classList.add('js');
    }

    function closeMenu() {
        var hdr = document.querySelector('[data-hdr]');
        if (!hdr) return;
        hdr.classList.remove('open');
        var btn = hdr.querySelector('[data-nav-toggle]');
        if (btn) btn.setAttribute('aria-expanded', 'false');
    }

    function onScroll() {
        var hdr = document.querySelector('[data-hdr]');
        if (hdr) hdr.classList.toggle('scrolled', window.scrollY > 8);
    }

    // Fades sections in as they enter the screen.
    function setupReveal() {
        if (observer) observer.disconnect();
        var items = document.querySelectorAll('.reveal:not(.in)');
        if (!('IntersectionObserver' in window)) {
            items.forEach(function (el) { el.classList.add('in'); });
            return;
        }
        observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add('in');
                    observer.unobserve(entry.target);
                }
            });
        }, { rootMargin: '0px 0px -40px 0px' });
        items.forEach(function (el) { observer.observe(el); });
    }

    function setupPage() {
        applyTheme(storedTheme());
        closeMenu();
        onScroll();
        setupReveal();
    }

    document.addEventListener('click', function (e) {
        var themeBtn = e.target.closest('[data-theme-toggle]');
        if (themeBtn) {
            var next = root.getAttribute('data-theme') === 'light' ? 'dark' : 'light';
            try { localStorage.setItem('dp-theme', next); } catch (err) { }
            applyTheme(next);
            return;
        }

        var navBtn = e.target.closest('[data-nav-toggle]');
        if (navBtn) {
            var hdr = navBtn.closest('[data-hdr]');
            var open = hdr.classList.toggle('open');
            navBtn.setAttribute('aria-expanded', open ? 'true' : 'false');
            return;
        }

        // A click on any menu link closes the mobile menu, including a link to the page already open.
        if (e.target.closest('#site-nav a')) closeMenu();
    });

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') closeMenu();
    });

    // The website has no server-side form handling. The contact form opens the visitor's own email app with the message filled in.
    document.addEventListener('submit', function (e) {
        var form = e.target.closest('[data-mail-form]');
        if (!form) return;
        e.preventDefault();
        if (!form.reportValidity()) return;

        var data = new FormData(form);
        var value = function (name) { return (data.get(name) || '').toString().trim(); };
        var interest = form.querySelector('[name="interest"]');
        var interestText = interest && interest.value ? interest.options[interest.selectedIndex].text : 'General enquiry';

        var lines = [
            'Name: ' + value('name'),
            'Email: ' + value('email'),
            'Phone: ' + (value('phone') || '-'),
            'Company: ' + (value('company') || '-'),
            'Interested in: ' + interestText,
            '',
            value('message')
        ];

        var link = 'mailto:' + form.getAttribute('data-mail-form')
            + '?subject=' + encodeURIComponent('Website enquiry: ' + interestText)
            + '&body=' + encodeURIComponent(lines.join('\n'));

        window.location.href = link;
        var note = form.querySelector('[data-form-note]');
        if (note) note.hidden = false;
    });

    window.addEventListener('scroll', onScroll, { passive: true });

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', setupPage);
    else setupPage();

    if (window.Blazor && Blazor.addEventListener) Blazor.addEventListener('enhancedload', setupPage);
})();
