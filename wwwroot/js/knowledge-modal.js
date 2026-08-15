// Knowledge base page & modal interactivity

document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('knowledgeModal');
    const modalBackdrop = document.getElementById('knowledgeModalBackdrop');
    const openBtn = document.getElementById('openKnowledgeModalBtn');
    const closeBtn = document.getElementById('closeKnowledgeModalBtn');
    const cancelBtn = document.getElementById('modalCancelBtn');

    const titleInput = document.getElementById('modalTitleInput');
    const titleCharCount = document.getElementById('titleCharCount');
    const contentInput = document.getElementById('modalContentInput');
    const contentCharCount = document.getElementById('contentCharCount');
    const fileInput = document.getElementById('modalFileInput');
    const fileNameSpan = document.getElementById('uploadFileName');
    const searchInput = document.getElementById('knowledgeSearchInput');

    function openModal() {
        if (modal) {
            modal.classList.remove('hidden');
            if (typeof lucide !== 'undefined' && lucide.createIcons) {
                lucide.createIcons();
            }
        }
    }

    function closeModal() {
        if (modal) {
            modal.classList.add('hidden');
        }
    }

    window.closeKnowledgeModal = closeModal;

    if (openBtn) openBtn.addEventListener('click', openModal);
    if (closeBtn) closeBtn.addEventListener('click', closeModal);
    if (cancelBtn) cancelBtn.addEventListener('click', closeModal);
    if (modalBackdrop) modalBackdrop.addEventListener('click', closeModal);

    // Title counter
    if (titleInput && titleCharCount) {
        titleInput.addEventListener('input', function () {
            titleCharCount.textContent = `${titleInput.value.length}/120`;
        });
    }

    // Content counter
    if (contentInput && contentCharCount) {
        contentInput.addEventListener('input', function () {
            contentCharCount.textContent = `${contentInput.value.length}/5000`;
        });
    }

    // File input name preview
    if (fileInput && fileNameSpan) {
        fileInput.addEventListener('change', function () {
            if (fileInput.files && fileInput.files[0]) {
                fileNameSpan.textContent = fileInput.files[0].name;
            }
        });
    }

    // Search filter on table
    if (searchInput) {
        searchInput.addEventListener('input', function () {
            const query = searchInput.value.toLowerCase().trim();
            const rows = document.querySelectorAll('.knowledge-row');
            rows.forEach(function (row) {
                const title = row.querySelector('.item-title')?.textContent.toLowerCase() || '';
                if (title.includes(query)) {
                    row.style.display = '';
                } else {
                    row.style.display = 'none';
                }
            });
        });
    }
});
