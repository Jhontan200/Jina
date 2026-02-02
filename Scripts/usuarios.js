/**
 * Lógica para la Gestión de Usuarios
 * Maneja: Pestañas (Hash), Búsqueda Global, Resaltado y Paginación.
 */

// 1. DETECCIÓN INMEDIATA (Fuera del DOMContentLoaded para ganar velocidad)
const urlParams = new URLSearchParams(window.location.search);
const rolParam = urlParams.get('rol');

if (rolParam) {
    if (rolParam.toLowerCase() === 'admin') {
        window.location.hash = '#admins';
    } else if (rolParam.toLowerCase() === 'cliente') {
        window.location.hash = '#clientes';
    }
    // Limpiamos la URL para que no quede el ?rol=...
    window.history.replaceState(null, '', window.location.pathname + window.location.hash);
}

document.addEventListener('DOMContentLoaded', function () {
    let currentPage = 1;
    const pageSize = 10;
    let filteredRows = [];

    const searchInput = document.getElementById('globalSearch');
    const btnClear = document.getElementById('btnClearSearch');
    const btnPrev = document.getElementById('btnPrev');
    const btnNext = document.getElementById('btnNext');

    // --- Inicialización ---
    // Agregamos un pequeño retraso para asegurar que el DOM está listo para las clases de Tailwind
    setTimeout(handleHashChange, 10);

    // --- Event Listeners ---
    window.addEventListener('hashchange', handleHashChange);
    searchInput.addEventListener('keyup', filterData);
    btnClear.addEventListener('click', clearSearch);

    btnPrev.addEventListener('click', () => {
        if (currentPage > 1) {
            currentPage--;
            updateTableDisplay();
        }
    });

    btnNext.addEventListener('click', () => {
        if (currentPage * pageSize < filteredRows.length) {
            currentPage++;
            updateTableDisplay();
        }
    });

    // --- Funciones Core ---

    function handleHashChange() {
        const hash = window.location.hash || '#admins';
        const isAdmins = hash === '#admins';
        const tabToShow = isAdmins ? 'tab-admins' : 'tab-clientes';
        const tabToHide = isAdmins ? 'tab-clientes' : 'tab-admins';

        const elShow = document.getElementById(tabToShow);
        const elHide = document.getElementById(tabToHide);

        if (elShow && elHide) {
            elShow.classList.remove('hidden');
            elShow.classList.add('block');
            elHide.classList.remove('block');
            elHide.classList.add('hidden');
        }

        // Actualizar Estilos de Botones
        const btnAdmins = document.getElementById('btn-tab-admins');
        const btnClientes = document.getElementById('btn-tab-clientes');

        if (btnAdmins && btnClientes) {
            [btnAdmins, btnClientes].forEach(b => {
                b.classList.remove('bg-primary', 'text-white', 'shadow-md');
                b.classList.add('text-primary', 'hover:bg-background-light');
            });

            const activeBtn = isAdmins ? btnAdmins : btnClientes;
            activeBtn.classList.add('bg-primary', 'text-white', 'shadow-md');
            activeBtn.classList.remove('text-primary', 'hover:bg-background-light');
        }

        // Actualización dinámica del botón "Nuevo"
        const btnNuevo = document.getElementById('btnNuevoUsuario');
        const textNuevo = document.getElementById('textBtnNuevo');

        if (btnNuevo && textNuevo) {
            if (isAdmins) {
                textNuevo.innerText = "Nuevo Administrador";
                btnNuevo.href = "/GestionUsuarios/Create?rol=Admin";
            } else {
                textNuevo.innerText = "Nuevo Cliente";
                btnNuevo.href = "/GestionUsuarios/Create?rol=Cliente";
            }
        }

        filterData();
    }

    function filterData() {
        const searchTerm = (searchInput.value || "").toLowerCase();
        if (btnClear) btnClear.classList.toggle('hidden', searchTerm === "");

        const activePane = document.querySelector('.tab-pane:not(.hidden)');
        if (!activePane) return;

        const allRows = activePane.querySelectorAll('.table-row');
        filteredRows = [];

        allRows.forEach(row => {
            const searchable = row.getAttribute('data-searchable') || "";
            const text = searchable.toLowerCase();
            const nameCell = row.querySelector('.name-cell');
            const ciCell = row.querySelector('.ci-cell');

            if (nameCell) nameCell.innerHTML = nameCell.innerText;
            if (ciCell) ciCell.innerHTML = ciCell.innerText;

            if (text.includes(searchTerm)) {
                row.classList.remove('hidden');
                filteredRows.push(row);
                if (searchTerm !== "") {
                    if (nameCell) highlight(nameCell, searchTerm);
                    if (ciCell) highlight(ciCell, searchTerm);
                }
            } else {
                row.classList.add('hidden');
                row.style.display = 'none';
            }
        });

        currentPage = 1;
        updateTableDisplay();
    }

    function highlight(element, term) {
        const text = element.innerText;
        const re = new RegExp(`(${term})`, "gi");
        element.innerHTML = text.replace(re, `<span class="bg-primary/20 text-primary font-black px-0.5 rounded">$1</span>`);
    }

    function updateTableDisplay() {
        const start = (currentPage - 1) * pageSize;
        const end = start + pageSize;

        filteredRows.forEach((row, index) => {
            row.style.display = (index >= start && index < end) ? 'table-row' : 'none';
        });

        updatePaginationControls();
    }

    function updatePaginationControls() {
        const totalPages = Math.ceil(filteredRows.length / pageSize);
        const pageButtons = document.getElementById('pageButtons');
        const pageInfo = document.getElementById('pageInfo');

        if (!pageButtons || !pageInfo) return;

        pageButtons.innerHTML = '';
        pageInfo.innerText = `Mostrando ${filteredRows.length > 0 ? (currentPage - 1) * pageSize + 1 : 0} - ${Math.min(currentPage * pageSize, filteredRows.length)} de ${filteredRows.length} registros`;

        if (btnPrev) btnPrev.disabled = currentPage === 1;
        if (btnNext) btnNext.disabled = (currentPage === totalPages || totalPages === 0);

        for (let i = 1; i <= totalPages; i++) {
            if (totalPages > 5 && Math.abs(i - currentPage) > 2) continue;
            const btn = document.createElement('button');
            btn.innerText = i;
            btn.className = `size-9 flex items-center justify-center rounded-lg text-sm font-bold transition-all ${i === currentPage ? 'bg-primary text-white' : 'hover:bg-gray-100 text-gray-500'}`;
            btn.onclick = () => { currentPage = i; updateTableDisplay(); };
            pageButtons.appendChild(btn);
        }
    }

    function clearSearch() {
        searchInput.value = "";
        filterData();
        searchInput.focus();
    }

    window.switchTab = function (tabId) {
        window.location.hash = (tabId === 'tab-admins') ? '#admins' : '#clientes';
    }
});