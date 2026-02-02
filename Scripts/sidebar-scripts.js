// Scripts/sidebar-scripts.js
document.addEventListener("DOMContentLoaded", function () {
    const sidebar = document.getElementById("mainSidebar");
    const sidebarNav = document.getElementById("sidebarNav");
    const collapseBtn = document.getElementById("collapseBtn");
    const collapseIcon = document.getElementById("collapseIcon");
    const geografiaBtn = document.getElementById("geografiaBtn");
    const geografiaContent = document.getElementById("geografiaContent");
    const geografiaArrow = document.getElementById("geografiaArrow");

    // --- NUEVAS CONSTANTES PARA USUARIOS ---
    const usuariosBtn = document.getElementById("usuariosBtn");
    const usuariosContent = document.getElementById("usuariosContent");
    const usuariosArrow = document.getElementById("usuariosArrow");

    const sidebarTexts = document.querySelectorAll(".sidebar-text");

    // --- 1. LÓGICA DE COLAPSO DEL SIDEBAR ---
    const isCollapsed = localStorage.getItem("sidebarCollapsed") === "true";

    function applyCollapse(collapsed) {
        if (collapsed) {
            sidebar.classList.replace("w-72", "w-20");
            // Cambiamos a flecha hacia la derecha (>) al estar colapsado
            if (collapseIcon) collapseIcon.innerText = "chevron_right";

            sidebarTexts.forEach(el => {
                el.style.opacity = "0";
                setTimeout(() => el.classList.add("hidden"), 200);
            });

            // Reseteamos el submenú de ubicaciones al colapsar
            geografiaContent.classList.add("hidden");
            geografiaContent.classList.remove("flex");
            if (geografiaArrow) geografiaArrow.style.transform = "rotate(0deg)";

            // --- RESETEO DE USUARIOS AL COLAPSAR ---
            if (usuariosContent) {
                usuariosContent.classList.add("hidden");
                usuariosContent.classList.remove("flex");
            }
            if (usuariosArrow) usuariosArrow.style.transform = "rotate(0deg)";

        } else {
            sidebar.classList.replace("w-20", "w-72");
            // Cambiamos a flecha hacia la izquierda (<) al estar expandido
            if (collapseIcon) collapseIcon.innerText = "chevron_left";

            sidebarTexts.forEach(el => {
                el.classList.remove("hidden");
                setTimeout(() => el.style.opacity = "1", 50);
            });

            // Restauramos el estado del submenú de Geografía
            const isGeoOpen = localStorage.getItem("geografiaOpen") === "true";
            if (isGeoOpen) {
                geografiaContent.classList.remove("hidden");
                geografiaContent.classList.add("flex");
                geografiaArrow.style.transform = "rotate(180deg)";
            }

            // --- RESTAURACIÓN DE ESTADO DE USUARIOS ---
            const isUserOpen = localStorage.getItem("usuariosOpen") === "true";
            if (isUserOpen && usuariosContent) {
                usuariosContent.classList.remove("hidden");
                usuariosContent.classList.add("flex");
                usuariosArrow.style.transform = "rotate(180deg)";
            }
        }
    }

    // Aplicar estado inicial
    applyCollapse(isCollapsed);

    // Evento del botón de colapso
    collapseBtn.addEventListener("click", () => {
        const newState = !sidebar.classList.contains("w-20");
        applyCollapse(newState);
        localStorage.setItem("sidebarCollapsed", newState);
    });

    // --- 2. LÓGICA TOGGLE UBICACIÓN ---
    if (geografiaBtn) {
        geografiaBtn.addEventListener("click", (e) => {
            if (sidebar.classList.contains("w-20")) {
                return;
            }

            const isOpen = !geografiaContent.classList.contains("hidden");
            if (isOpen) {
                geografiaContent.classList.add("hidden");
                geografiaContent.classList.remove("flex");
                geografiaArrow.style.transform = "rotate(0deg)";
                localStorage.setItem("geografiaOpen", "false");
            } else {
                geografiaContent.classList.remove("hidden");
                geografiaContent.classList.add("flex");
                geografiaArrow.style.transform = "rotate(180deg)";
                localStorage.setItem("geografiaOpen", "true");
            }
        });
    }

    // --- NUEVO: 3. LÓGICA TOGGLE USUARIOS ---
    if (usuariosBtn) {
        usuariosBtn.addEventListener("click", (e) => {
            if (sidebar.classList.contains("w-20")) {
                return;
            }

            const isOpen = !usuariosContent.classList.contains("hidden");
            if (isOpen) {
                usuariosContent.classList.add("hidden");
                usuariosContent.classList.remove("flex");
                usuariosArrow.style.transform = "rotate(0deg)";
                localStorage.setItem("usuariosOpen", "false");
            } else {
                usuariosContent.classList.remove("hidden");
                usuariosContent.classList.add("flex");
                usuariosArrow.style.transform = "rotate(180deg)";
                localStorage.setItem("usuariosOpen", "true");
            }
        });
    }

    // --- 4. PERSISTENCIA DE SCROLL ---
    const scrollPos = localStorage.getItem("sidebarScrollPos");
    if (sidebarNav && scrollPos) {
        setTimeout(() => {
            sidebarNav.scrollTop = scrollPos;
        }, 100);
    }

    sidebarNav?.addEventListener("scroll", () => {
        localStorage.setItem("sidebarScrollPos", sidebarNav.scrollTop);
    });

    // --- NUEVO: 5. RESALTADO DINÁMICO DE SUBMENÚ (ACTUALIZACIÓN) ---
    function highlightActiveSubmenu() {
        const hash = window.location.hash;
        const currentPath = window.location.pathname;

        // Si estamos en el controlador de Gestión de Usuarios
        if (currentPath.includes("GestionUsuarios")) {
            const links = document.querySelectorAll("#usuariosContent a");
            links.forEach(link => {
                // Comprobamos si el href del link coincide con el hash actual (#admins o #clientes)
                if (link.getAttribute("href").includes(hash) && hash !== "") {
                    link.classList.add("text-white", "font-bold", "bg-white/10");
                    link.classList.remove("text-[#C7B7A3]");
                } else {
                    link.classList.remove("text-white", "font-bold", "bg-white/10");
                    link.classList.add("text-[#C7B7A3]");
                }
            });
        }
    }

    // Ejecutar al cargar y cada vez que el hash cambie (clics en pestañas o sidebar)
    highlightActiveSubmenu();
    window.addEventListener("hashchange", highlightActiveSubmenu);
});