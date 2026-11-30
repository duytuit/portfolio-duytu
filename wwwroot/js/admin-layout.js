(() => {
    const shell = document.querySelector("[data-admin-shell]");
    if (!shell) return;

    const mobile = window.matchMedia("(max-width: 760px)");
    const sidebar = document.querySelector("#admin-sidebar");
    const toggle = document.querySelector("[data-sidebar-toggle]");
    const theme = document.querySelector("[data-theme-toggle]");
    const fonts = [...document.querySelectorAll("[data-font-step]")];
    const read = key => {
        try { return localStorage.getItem("dextech-admin-" + key); } catch { return null; }
    };
    const save = (key, value) => {
        try { localStorage.setItem("dextech-admin-" + key, value); } catch { /* Storage may be unavailable. */ }
    };

    let compact = read("compact") === "true";
    let opened = false;
    let dark = read("theme") === "dark";
    let size = Math.min(19, Math.max(13, Number(read("font")) || 15));

    function renderSidebar() {
        shell.classList.toggle("sp-compact", !mobile.matches && compact);
        shell.classList.toggle("sp-drawer-open", mobile.matches && opened);
        toggle?.setAttribute("aria-expanded", String(mobile.matches ? opened : !compact));
        if (sidebar) sidebar.inert = mobile.matches && !opened;
    }

    function closeSidebar() {
        if (!opened) return;
        opened = false;
        toggle?.focus();
        renderSidebar();
    }

    function renderAppearance() {
        document.documentElement.classList.toggle("sp-dark", dark);
        document.documentElement.setAttribute("data-bs-theme", dark ? "dark" : "light");
        document.documentElement.style.setProperty("--sp-font-size", size + "px");
        if (theme) {
            theme.setAttribute("aria-pressed", String(dark));
            theme.textContent = dark ? "☀" : "☾";
        }
        for (const button of fonts) {
            const proposed = size + Number(button.dataset.fontStep);
            button.disabled = proposed < 13 || proposed > 19;
        }
    }

    toggle?.addEventListener("click", () => {
        if (mobile.matches) {
            if (opened) return closeSidebar();
            opened = true;
        } else {
            compact = !compact;
            save("compact", String(compact));
        }
        renderSidebar();
        if (opened) sidebar?.querySelector("nav a")?.focus();
    });
    document.querySelector("[data-sidebar-close]")?.addEventListener("click", closeSidebar);
    document.addEventListener("keydown", event => {
        if (event.key === "Escape") closeSidebar();
    });
    mobile.addEventListener("change", () => {
        opened = false;
        renderSidebar();
    });
    theme?.addEventListener("click", () => {
        dark = !dark;
        save("theme", dark ? "dark" : "light");
        renderAppearance();
    });
    for (const button of fonts) {
        button.addEventListener("click", () => {
            size = Math.min(19, Math.max(13, size + Number(button.dataset.fontStep)));
            save("font", String(size));
            renderAppearance();
        });
    }
    renderSidebar();
    renderAppearance();
})();
