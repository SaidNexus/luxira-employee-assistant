// Global site interactivity

document.addEventListener('DOMContentLoaded', function () {
    // Initialize Lucide Icons
    if (typeof lucide !== 'undefined' && lucide.createIcons) {
        lucide.createIcons();
    }

    // Sidebar Drawer handlers
    const sidebarDrawer = document.getElementById('sidebarDrawer');
    const sidebarBackdrop = document.getElementById('sidebarBackdrop');
    const sidebarToggleBtn = document.getElementById('sidebarToggleBtn');
    const sidebarCloseBtn = document.getElementById('sidebarCloseBtn');

    function openSidebar() {
        if (sidebarDrawer && sidebarBackdrop) {
            sidebarBackdrop.classList.remove('opacity-0', 'pointer-events-none');
            sidebarBackdrop.classList.add('opacity-100', 'pointer-events-auto');
            sidebarDrawer.classList.remove('translate-x-full');
            sidebarDrawer.classList.add('translate-x-0');
        }
    }

    function closeSidebar() {
        if (sidebarDrawer && sidebarBackdrop) {
            sidebarBackdrop.classList.remove('opacity-100', 'pointer-events-auto');
            sidebarBackdrop.classList.add('opacity-0', 'pointer-events-none');
            sidebarDrawer.classList.remove('translate-x-0');
            sidebarDrawer.classList.add('translate-x-full');
        }
    }

    if (sidebarToggleBtn) {
        sidebarToggleBtn.addEventListener('click', openSidebar);
    }
    if (sidebarCloseBtn) {
        sidebarCloseBtn.addEventListener('click', closeSidebar);
    }
    if (sidebarBackdrop) {
        sidebarBackdrop.addEventListener('click', closeSidebar);
    }

    // ESC key closes sidebar or modals
    window.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            closeSidebar();
            if (typeof window.closeKnowledgeModal === 'function') {
                window.closeKnowledgeModal();
            }
        }
    });
});
