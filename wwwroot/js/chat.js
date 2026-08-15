// Chat interactivity logic

document.addEventListener('DOMContentLoaded', function () {
    const chatForm = document.getElementById('chatForm');
    const chatInput = document.getElementById('chatInput');
    const chatContainer = document.getElementById('chatMessagesContainer');
    const messagesEnd = document.getElementById('messagesEnd');

    function scrollToBottom() {
        if (messagesEnd) {
            messagesEnd.scrollIntoView({ behavior: 'smooth' });
        }
    }

    // Scroll to bottom on load
    scrollToBottom();

    if (chatForm && chatInput && chatContainer) {
        chatForm.addEventListener('submit', function (e) {
            e.preventDefault();
            const text = chatInput.value.trim();
            if (!text) return;

            const timeStr = new Date().toLocaleTimeString('ar-EG', {
                hour: '2-digit',
                minute: '2-digit'
            });

            // 1. Append user message
            const userMsgHtml = `
                <div class="flex justify-start items-start gap-3 my-4">
                    <div class="w-9 h-9 rounded-full bg-teal-100 border border-teal-200 flex items-center justify-center flex-shrink-0">
                        <i data-lucide="user" class="w-5 h-5 text-[#00a896]"></i>
                    </div>
                    <div class="max-w-xl bg-[#00a896] text-white rounded-2xl rounded-tr-none px-5 py-3.5 shadow-sm space-y-1.5">
                        <p class="text-base font-medium">${escapeHtml(text)}</p>
                        <div class="flex items-center justify-end gap-1 text-[11px] text-teal-100">
                            <span>${timeStr}</span>
                            <i data-lucide="check-check" class="w-4 h-4"></i>
                        </div>
                    </div>
                </div>
            `;

            // Insert before messagesEnd
            messagesEnd.insertAdjacentHTML('beforebegin', userMsgHtml);
            chatInput.value = '';
            if (typeof lucide !== 'undefined' && lucide.createIcons) {
                lucide.createIcons();
            }
            scrollToBottom();

            // 2. Simulate AI response matching React EmployeeAssistant.jsx behavior
            setTimeout(function () {
                const aiTimeStr = new Date().toLocaleTimeString('ar-EG', {
                    hour: '2-digit',
                    minute: '2-digit'
                });
                const aiMsgHtml = `
                    <div class="flex justify-end items-start gap-3 my-4">
                        <div class="max-w-xl bg-gray-100 text-gray-800 rounded-2xl rounded-tl-none px-5 py-3.5 space-y-2">
                            <p class="text-base leading-relaxed font-medium">شكراً لاستفسارك. يتم التحقق من المعلومات الإضافية بناءً على خيارات المتجر والدولة المحددة.</p>
                            <div class="text-right text-[11px] text-gray-400">
                                ${aiTimeStr}
                            </div>
                        </div>
                        <img src="/images/robot_clean.png" alt="AI" class="w-12 h-12 relative bottom-2 border border-slate-300 p-1 rounded-full object-cover flex-shrink-0" />
                    </div>
                `;
                messagesEnd.insertAdjacentHTML('beforebegin', aiMsgHtml);
                if (typeof lucide !== 'undefined' && lucide.createIcons) {
                    lucide.createIcons();
                }
                scrollToBottom();
            }, 600);
        });
    }

    function escapeHtml(string) {
        return String(string)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#039;');
    }
});
