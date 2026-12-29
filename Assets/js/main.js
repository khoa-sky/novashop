// NOVA.VN Storefront Client Interactions (Vanilla JS, Progressive Enhancement)
(function () {
    "use strict";

    var FALLBACK_SVG =
        "data:image/svg+xml;charset=UTF-8," +
        encodeURIComponent(
            "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 600 800'>" +
            "<rect width='600' height='800' fill='#f5f5f5'/>" +
            "<rect x='24' y='24' width='552' height='752' fill='none' stroke='#e5e5e5' stroke-width='2'/>" +
            "<text x='300' y='392' text-anchor='middle' font-family='Georgia,serif' font-size='30' letter-spacing='6' fill='#737373'>NOVA.VN</text>" +
            "<text x='300' y='430' text-anchor='middle' font-family='sans-serif' font-size='13' letter-spacing='2' fill='#a3a3a3'>HÌNH ẢNH ĐANG CẬP NHẬT</text>" +
            "</svg>"
        );

    function initImageFallbacks() {
        var images = document.querySelectorAll("img[data-nova-img]");
        for (var i = 0; i < images.length; i++) {
            (function (img) {
                var applyFallback = function () {
                    if (img.getAttribute("data-nova-fallback-applied") === "1") {
                        return;
                    }
                    img.setAttribute("data-nova-fallback-applied", "1");
                    img.src = FALLBACK_SVG;
                };

                img.addEventListener("error", applyFallback);

                if (!img.getAttribute("src") || (img.complete && img.naturalWidth === 0)) {
                    applyFallback();
                }
            })(images[i]);
        }
    }

    function initSearchEnterTrigger() {
        var searchInput = document.querySelector("[data-nova-search-input]");
        if (!searchInput) {
            return;
        }
        var targetBtnId = searchInput.getAttribute("data-nova-submit-btn");
        searchInput.addEventListener("keydown", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                var btn = targetBtnId ? document.getElementById(targetBtnId) : null;
                if (btn) {
                    btn.click();
                }
            }
        });
    }

    function initGallerySwitcher() {
        var mainImg = document.getElementById("mainImage");
        var thumbBtns = document.querySelectorAll("[data-nova-thumb-btn]");
        if (!mainImg || thumbBtns.length === 0) {
            return;
        }

        function setActiveThumb(activeBtn) {
            for (var i = 0; i < thumbBtns.length; i++) {
                var isCurrent = thumbBtns[i] === activeBtn;
                thumbBtns[i].classList.toggle("is-active", isCurrent);
                thumbBtns[i].setAttribute("aria-pressed", isCurrent ? "true" : "false");
            }
        }

        setActiveThumb(thumbBtns[0]);

        for (var i = 0; i < thumbBtns.length; i++) {
            (function (btn) {
                btn.addEventListener("click", function () {
                    var src = btn.getAttribute("data-img-src");
                    if (src) {
                        mainImg.removeAttribute("data-nova-fallback-applied");
                        mainImg.src = src;
                        setActiveThumb(btn);
                    }
                });
            })(thumbBtns[i]);
        }
    }

    function initVariantSelector() {
        var root = document.getElementById("novaVariantRoot");
        var dataEl = document.getElementById("novaVariantsData");
        if (!root || !dataEl) {
            return;
        }

        var variants;
        try {
            variants = JSON.parse(dataEl.textContent || "[]");
        } catch (err) {
            return;
        }

        if (!Array.isArray(variants) || variants.length === 0) {
            return;
        }

        var hfId = root.getAttribute("data-hf-id");
        var qtyId = root.getAttribute("data-qty-id");
        var addBtnId = root.getAttribute("data-add-btn-id");
        var stockLabelId = root.getAttribute("data-stock-id");

        var hfVariant = hfId ? document.getElementById(hfId) : null;
        var qtyInput = qtyId ? document.getElementById(qtyId) : null;
        var addBtn = addBtnId ? document.getElementById(addBtnId) : null;
        var stockLabel = stockLabelId ? document.getElementById(stockLabelId) : null;
        var colorListEl = document.getElementById("novaColorList");
        var sizeListEl = document.getElementById("novaSizeList");
        var colorNameEl = document.getElementById("novaSelectedColorName");
        var sizeNameEl = document.getElementById("novaSelectedSizeName");
        var skuEl = document.getElementById("novaSelectedSku");
        var qtyMinusBtn = document.getElementById("novaQtyMinus");
        var qtyPlusBtn = document.getElementById("novaQtyPlus");

        if (!colorListEl || !sizeListEl) {
            return;
        }

        // Nhóm danh sách màu duy nhất theo thứ tự server đã sắp xếp
        var colors = [];
        for (var i = 0; i < variants.length; i++) {
            if (colors.indexOf(variants[i].color) === -1) {
                colors.push(variants[i].color);
            }
        }

        function findVariantById(id) {
            for (var k = 0; k < variants.length; k++) {
                if (variants[k].id === id) {
                    return variants[k];
                }
            }
            return null;
        }

        function getVariantsByColor(color) {
            var list = [];
            for (var k = 0; k < variants.length; k++) {
                if (variants[k].color === color) {
                    list.push(variants[k]);
                }
            }
            return list;
        }

        function colorHasStock(color) {
            var list = getVariantsByColor(color);
            for (var k = 0; k < list.length; k++) {
                if (list[k].stock > 0) {
                    return true;
                }
            }
            return false;
        }

        var initialId = hfVariant ? parseInt(hfVariant.value, 10) : 0;
        var selectedVariant = findVariantById(initialId);
        if (!selectedVariant) {
            for (var m = 0; m < variants.length; m++) {
                if (variants[m].stock > 0) {
                    selectedVariant = variants[m];
                    break;
                }
            }
        }
        if (!selectedVariant) {
            selectedVariant = variants[0];
        }

        var selectedColor = selectedVariant.color;

        function clampQty(maxStock) {
            if (!qtyInput) {
                return;
            }
            var current = parseInt(qtyInput.value, 10);
            if (isNaN(current) || current < 1) {
                current = 1;
            }
            if (maxStock > 0) {
                qtyInput.max = String(maxStock);
                qtyInput.disabled = false;
                if (current > maxStock) {
                    current = maxStock;
                }
                qtyInput.value = String(current);
            } else {
                qtyInput.max = "1";
                qtyInput.value = "1";
                qtyInput.disabled = true;
            }

            if (qtyMinusBtn) {
                qtyMinusBtn.disabled = maxStock <= 0 || current <= 1;
            }
            if (qtyPlusBtn) {
                qtyPlusBtn.disabled = maxStock <= 0 || current >= maxStock;
            }
        }

        function syncSelectionUI() {
            if (hfVariant && selectedVariant) {
                hfVariant.value = String(selectedVariant.id);
            }

            if (colorNameEl) {
                colorNameEl.textContent = selectedVariant ? selectedVariant.color : "";
            }
            if (sizeNameEl) {
                sizeNameEl.textContent = selectedVariant ? selectedVariant.size : "";
            }
            if (skuEl) {
                skuEl.textContent = selectedVariant && selectedVariant.sku ? selectedVariant.sku : "—";
            }

            var stock = selectedVariant ? selectedVariant.stock : 0;
            if (stockLabel) {
                if (stock <= 0) {
                    stockLabel.textContent = "Lựa chọn này hiện đã hết hàng.";
                    stockLabel.className = "block mt-2.5 text-xs font-medium text-red-600";
                } else if (stock < 5) {
                    stockLabel.textContent = "Sắp hết hàng — chỉ còn " + stock + " sản phẩm.";
                    stockLabel.className = "block mt-2.5 text-xs font-medium text-amber-700";
                } else {
                    stockLabel.textContent = "Còn " + stock + " sản phẩm sẵn sàng giao.";
                    stockLabel.className = "block mt-2.5 text-xs font-medium text-emerald-700";
                }
            }

            if (addBtn) {
                addBtn.disabled = stock <= 0;
                addBtn.value = stock <= 0 ? "Hết hàng" : "Thêm vào giỏ hàng";
            }

            clampQty(stock);
        }

        function renderSizes() {
            sizeListEl.innerHTML = "";
            var list = getVariantsByColor(selectedColor);

            for (var idx = 0; idx < list.length; idx++) {
                (function (v) {
                    var btn = document.createElement("button");
                    btn.type = "button";
                    btn.className = "nova-pill" +
                        (selectedVariant && selectedVariant.id === v.id ? " is-active" : "") +
                        (v.stock <= 0 ? " is-out" : "");
                    btn.textContent = v.size;
                    btn.disabled = v.stock <= 0;
                    btn.setAttribute("aria-pressed", selectedVariant && selectedVariant.id === v.id ? "true" : "false");
                    btn.setAttribute(
                        "aria-label",
                        "Size " + v.size + (v.stock > 0 ? ", còn " + v.stock + " sản phẩm" : ", hết hàng")
                    );

                    btn.addEventListener("click", function () {
                        if (v.stock <= 0) {
                            return;
                        }
                        selectedVariant = v;
                        renderSizes();
                        syncSelectionUI();
                    });

                    sizeListEl.appendChild(btn);
                })(list[idx]);
            }
        }

        function renderColors() {
            colorListEl.innerHTML = "";

            for (var idx = 0; idx < colors.length; idx++) {
                (function (color) {
                    var hasAnyStock = colorHasStock(color);
                    var btn = document.createElement("button");
                    btn.type = "button";
                    btn.className = "nova-pill" +
                        (selectedColor === color ? " is-active" : "") +
                        (!hasAnyStock ? " is-out" : "");
                    btn.textContent = color;
                    btn.setAttribute("aria-pressed", selectedColor === color ? "true" : "false");
                    btn.setAttribute("aria-label", "Màu " + color + (hasAnyStock ? "" : ", tạm hết hàng"));

                    btn.addEventListener("click", function () {
                        selectedColor = color;
                        var candidates = getVariantsByColor(color);
                        var preferredSize = selectedVariant ? selectedVariant.size : "";
                        var nextVariant = null;

                        // Ưu tiên giữ nguyên size nếu màu mới còn hàng ở size đó
                        for (var j = 0; j < candidates.length; j++) {
                            if (candidates[j].size === preferredSize && candidates[j].stock > 0) {
                                nextVariant = candidates[j];
                                break;
                            }
                        }
                        // Nếu không có, chọn biến thể đầu tiên còn hàng của màu mới
                        if (!nextVariant) {
                            for (var j2 = 0; j2 < candidates.length; j2++) {
                                if (candidates[j2].stock > 0) {
                                    nextVariant = candidates[j2];
                                    break;
                                }
                            }
                        }
                        selectedVariant = nextVariant || candidates[0] || selectedVariant;
                        renderColors();
                        renderSizes();
                        syncSelectionUI();
                    });

                    colorListEl.appendChild(btn);
                })(colors[idx]);
            }
        }

        if (qtyMinusBtn && qtyInput) {
            qtyMinusBtn.addEventListener("click", function () {
                var stock = selectedVariant ? selectedVariant.stock : 0;
                var current = parseInt(qtyInput.value, 10) || 1;
                if (current > 1) {
                    qtyInput.value = String(current - 1);
                }
                clampQty(stock);
            });
        }

        if (qtyPlusBtn && qtyInput) {
            qtyPlusBtn.addEventListener("click", function () {
                var stock = selectedVariant ? selectedVariant.stock : 0;
                var current = parseInt(qtyInput.value, 10) || 1;
                if (stock > 0 && current < stock) {
                    qtyInput.value = String(current + 1);
                }
                clampQty(stock);
            });
        }

        if (qtyInput) {
            qtyInput.addEventListener("change", function () {
                clampQty(selectedVariant ? selectedVariant.stock : 0);
            });
            qtyInput.addEventListener("input", function () {
                var stock = selectedVariant ? selectedVariant.stock : 0;
                var val = parseInt(qtyInput.value, 10);
                if (!isNaN(val) && stock > 0 && val > stock) {
                    qtyInput.value = String(stock);
                }
                if (qtyMinusBtn) {
                    qtyMinusBtn.disabled = stock <= 0 || (isNaN(val) ? true : val <= 1);
                }
                if (qtyPlusBtn) {
                    qtyPlusBtn.disabled = stock <= 0 || (isNaN(val) ? false : val >= stock);
                }
            });
        }

        renderColors();
        renderSizes();
        syncSelectionUI();
    }

    function initSizeGuideModal() {
        var openBtn = document.getElementById("novaSizeGuideOpen");
        var modal = document.getElementById("novaSizeGuideModal");
        var closeBtn = document.getElementById("novaSizeGuideClose");
        if (!openBtn || !modal) {
            return;
        }

        function openModal() {
            modal.hidden = false;
            modal.classList.remove("hidden");
            modal.classList.add("is-open");
            document.body.style.overflow = "hidden";
            if (closeBtn) {
                closeBtn.focus();
            }
        }

        function closeModal() {
            modal.hidden = true;
            modal.classList.add("hidden");
            modal.classList.remove("is-open");
            document.body.style.overflow = "";
            openBtn.focus();
        }

        openBtn.addEventListener("click", openModal);

        var closers = modal.querySelectorAll("[data-size-guide-close]");
        for (var i = 0; i < closers.length; i++) {
            closers[i].addEventListener("click", closeModal);
        }

        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape" && !modal.hidden) {
                closeModal();
            }
        });
    }

    function initBackToTop() {
        if (!document.body) {
            return;
        }

        var btn = document.createElement("button");
        btn.type = "button";
        btn.className = "nova-back-to-top nova-focus";
        btn.setAttribute("aria-label", "Lên đầu trang");
        btn.setAttribute("title", "Lên đầu trang");
        btn.innerHTML =
            "<svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' aria-hidden='true'>" +
            "<path d='M18 15l-6-6-6 6'/></svg>";

        document.body.appendChild(btn);

        function onScroll() {
            var y = window.pageYOffset || document.documentElement.scrollTop || 0;
            btn.classList.toggle("is-visible", y > 400);
        }

        window.addEventListener("scroll", onScroll, { passive: true });
        onScroll();

        btn.addEventListener("click", function () {
            var reduceMotion = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
            window.scrollTo({ top: 0, behavior: reduceMotion ? "auto" : "smooth" });
        });
    }

    function initNovaAiChatbot() {
        var root = document.getElementById("novaAiChatRoot");
        if (!root) {
            return;
        }

        var apiUrl = root.getAttribute("data-api-url") || "/Default.aspx?nova_chat_api=1";
        var streamApiUrl = apiUrl + (apiUrl.indexOf("?") >= 0 ? "&stream=1" : "?stream=1");
        var brandShort = (root.getAttribute("data-brand-short") || "NOVA").trim();
        var brandName = (root.getAttribute("data-brand-name") || "NOVA.VN").trim();
        var brandSubtitle = (root.getAttribute("data-brand-subtitle") || "Stylist thời trang nam AI").trim();
        var logoUrl = (root.getAttribute("data-logo-url") || "").trim();
        try {
            window.sessionStorage.removeItem("nova_ai_chat_history_v1");
        } catch (e) {
            // Some browsers disable storage.
        }

        function escapeHtml(text) {
            return String(text || "")
                .replace(/&/g, "&amp;")
                .replace(/</g, "&lt;")
                .replace(/>/g, "&gt;")
                .replace(/"/g, "&quot;")
                .replace(/'/g, "&#39;");
        }

        function formatMessageHtml(text) {
            var safe = escapeHtml(text);
            return safe.replace(/\*\*([^*]+)\*\*/g, "<strong class='font-semibold text-neutral-900'>$1</strong>");
        }

        function getCurrentProductName() {
            if (!/ProductDetail\.aspx/i.test(window.location.pathname || "")) {
                return "";
            }
            var heading = document.querySelector("#main-content h1");
            return heading ? (heading.textContent || "").trim() : "";
        }

        function updateHeaderCartBadge(count) {
            if (typeof count !== "number" || isNaN(count)) return;
            var badge = document.getElementById("novaHeaderCartCount");
            if (badge) {
                badge.textContent = String(count);
            }
        }

        // Giữ nguyên logo chữ N và ngôi sao vàng champagne hiện tại
        function buildAvatarInnerHtml(isLauncher) {
            if (logoUrl) {
                var imgCls = isLauncher ? "nova-chat-launcher-logo" : "";
                return "<img src='" + escapeHtml(logoUrl) + "' alt='" + escapeHtml(brandName) + "' class='" + imgCls + "' />";
            }
            var initial = escapeHtml(brandShort.slice(0, 1).toUpperCase() || "N");
            return "<span class='nova-chat-mark' aria-hidden='true'>" +
                "<span>" + initial + "</span>" +
                "<svg viewBox='0 0 16 16' focusable='false'><path fill='currentColor' d='M8 0C9.2 5.9 10.1 6.8 16 8C10.1 9.2 9.2 10.1 8 16C6.8 10.1 5.9 9.2 0 8C5.9 6.8 6.8 5.9 8 0Z'/></svg>" +
                "</span>";
        }

        function defaultWelcomeItem() {
            var currentProd = getCurrentProductName();
            var text = currentProd
                ? ("Chào bạn, bạn đang xem \"" + currentProd + "\". Bạn cần tư vấn chọn size theo số đo, so sánh với mẫu khác hay gợi ý cách phối cho mẫu này?")
                : ("Chào bạn, mình là stylist thời trang nam của " + brandName + ". Bạn đang tìm trang phục cho dịp nào, phong cách gì hay cần chốt size theo chiều cao và cân nặng?");

            var starterSuggestions = currentProd
                ? [
                    "Phối đồ với mẫu này",
                    "Mẫu này hợp vóc dáng nào?",
                    "Kiểm tra size & màu còn hàng",
                    "Tìm mẫu tương tự giá mềm hơn"
                ]
                : [
                    "Phối đồ đi làm phong cách Old Money",
                    "Tư vấn size 1m72 65kg mặc hơi rộng",
                    "Combo hẹn hò dưới 1 triệu",
                    "Gợi ý phong cách Hollywood"
                ];

            return {
                role: "bot",
                text: text,
                products: [],
                combo: null,
                comparison: [],
                suggestions: starterSuggestions,
                actionLink: null,
                isWelcome: true
            };
        }

        var history = [defaultWelcomeItem()];
        var revision = 0;
        var isSending = false;
        var activeAbort = null;
        var stoppedByUser = false;
        var lastUserPrompt = "";
        var userPinnedToBottom = true;
        var hasHistoryLoaded = false;

        // Nút mở Chatbot ở góc phải dưới
        var launcher = document.createElement("button");
        launcher.type = "button";
        launcher.className = "nova-chat-launcher";
        launcher.setAttribute("aria-label", "Mở trợ lý tư vấn " + brandName);
        launcher.setAttribute("aria-expanded", "false");
        launcher.setAttribute("aria-controls", "novaAiChatWindow");
        launcher.setAttribute("title", brandName + " — " + brandSubtitle);
        launcher.innerHTML = buildAvatarInnerHtml(true);

        // Khung cửa sổ Chat đen trắng tối giản, viền mảnh
        var chatWin = document.createElement("section");
        chatWin.id = "novaAiChatWindow";
        chatWin.className = "nova-chat-window";
        chatWin.setAttribute("role", "dialog");
        chatWin.setAttribute("aria-label", brandName);
        chatWin.setAttribute("aria-hidden", "true");
        chatWin.innerHTML =
            "<div class='nova-chat-header'>" +
                "<div class='flex items-center gap-2.5 min-w-0'>" +
                    "<div class='nova-chat-avatar'>" + buildAvatarInnerHtml(false) + "</div>" +
                    "<div class='min-w-0'>" +
                        "<p class='font-serif text-[13px] font-semibold uppercase tracking-[0.18em] text-white truncate'>" + escapeHtml(brandName) + "</p>" +
                        "<p class='text-[11px] text-neutral-300 flex items-center gap-1.5 truncate'>" +
                            "<span id='novaChatOnlineDot' class='inline-block w-1.5 h-1.5 rounded-full bg-emerald-400 shrink-0' aria-hidden='true'></span>" +
                            "<span class='truncate'>" + escapeHtml(brandSubtitle) + "</span>" +
                        "</p>" +
                    "</div>" +
                "</div>" +
                "<div class='flex items-center gap-1.5 shrink-0'>" +
                    "<button type='button' id='novaChatClearBtn' class='nova-chat-icon-btn' aria-label='Làm mới hội thoại' title='Làm mới hội thoại'>" +
                        "<svg xmlns='http://www.w3.org/2000/svg' width='14' height='14' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='1.8' stroke-linecap='round' stroke-linejoin='round' aria-hidden='true'><path d='M3 12a9 9 0 1 0 3-6.7L3 8'/><path d='M3 3v5h5'/></svg>" +
                    "</button>" +
                    "<button type='button' id='novaChatCloseBtn' class='nova-chat-icon-btn' aria-label='Đóng trợ lý tư vấn' title='Đóng (Esc)'>" +
                        "<svg xmlns='http://www.w3.org/2000/svg' width='14' height='14' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' aria-hidden='true'><path d='M18 6 6 18'/><path d='m6 6 12 12'/></svg>" +
                    "</button>" +
                "</div>" +
            "</div>" +
            "<div id='novaChatStatusBanner' class='nova-chat-status-banner' role='status' aria-live='polite'></div>" +
            "<div class='nova-chat-body-wrap'>" +
                "<div id='novaChatMessages' class='nova-chat-messages' aria-live='polite'></div>" +
                "<button type='button' id='novaChatScrollPill' class='nova-chat-scroll-pill' aria-label='Cuộn xuống tin nhắn mới nhất'>Tin nhắn mới &darr;</button>" +
            "</div>" +
            "<div class='nova-chat-input-bar'>" +
                "<input type='text' id='novaChatInput' class='nova-chat-input' maxlength='300' autocomplete='off' placeholder='Hỏi về phối đồ, phong cách, chọn size (VD: 1m72 65kg)…' aria-label='Nhập câu hỏi tư vấn thời trang' />" +
                "<button type='button' id='novaChatStopBtn' class='nova-chat-stop-btn' hidden='hidden' aria-label='Dừng trả lời'>" +
                    "<svg xmlns='http://www.w3.org/2000/svg' width='10' height='10' viewBox='0 0 12 12' fill='currentColor' aria-hidden='true'><rect width='10' height='10' x='1' y='1'/></svg>" +
                    "<span>Dừng</span>" +
                "</button>" +
                "<button type='button' id='novaChatSendBtn' class='nova-chat-send-btn'>Gửi</button>" +
            "</div>";

        root.appendChild(launcher);
        root.appendChild(chatWin);

        var messagesEl = document.getElementById("novaChatMessages");
        var inputEl = document.getElementById("novaChatInput");
        var sendBtn = document.getElementById("novaChatSendBtn");
        var stopBtn = document.getElementById("novaChatStopBtn");
        var closeBtn = document.getElementById("novaChatCloseBtn");
        var clearBtn = document.getElementById("novaChatClearBtn");
        var statusBannerEl = document.getElementById("novaChatStatusBanner");
        var scrollPillEl = document.getElementById("novaChatScrollPill");
        var onlineDotEl = document.getElementById("novaChatOnlineDot");

        function setStatusBanner(message, isError) {
            if (!statusBannerEl) return;
            if (!message) {
                statusBannerEl.className = "nova-chat-status-banner";
                statusBannerEl.textContent = "";
                return;
            }
            statusBannerEl.className = "nova-chat-status-banner is-visible" + (isError ? " is-error" : "");
            statusBannerEl.textContent = message;
        }

        function updateNetworkUi() {
            var offline = typeof navigator !== "undefined" && navigator.onLine === false;
            if (onlineDotEl) {
                onlineDotEl.className = "inline-block w-1.5 h-1.5 rounded-full shrink-0 " + (offline ? "bg-red-500" : "bg-emerald-400");
            }
            if (offline) {
                setStatusBanner("Mất kết nối mạng — kiểm tra lại Wi-Fi hoặc 4G để tiếp tục.", true);
            } else if (statusBannerEl && statusBannerEl.classList.contains("is-error")) {
                setStatusBanner("", false);
            }
        }

        function isNearBottom() {
            if (!messagesEl) return true;
            return (messagesEl.scrollHeight - messagesEl.scrollTop - messagesEl.clientHeight) <= 56;
        }

        function showScrollPill(visible) {
            if (!scrollPillEl) return;
            scrollPillEl.classList.toggle("is-visible", !!visible);
        }

        function scrollToBottom(force) {
            if (!messagesEl) return;
            if (force || userPinnedToBottom) {
                messagesEl.scrollTop = messagesEl.scrollHeight;
                userPinnedToBottom = true;
                showScrollPill(false);
            } else {
                showScrollPill(true);
            }
        }

        if (messagesEl) {
            messagesEl.addEventListener("scroll", function () {
                userPinnedToBottom = isNearBottom();
                if (userPinnedToBottom) {
                    showScrollPill(false);
                }
            }, { passive: true });
        }

        if (scrollPillEl) {
            scrollPillEl.addEventListener("click", function () {
                scrollToBottom(true);
            });
        }

        function setSendingUi(sending) {
            isSending = sending;
            if (sendBtn) {
                sendBtn.hidden = sending;
                sendBtn.disabled = sending;
            }
            if (stopBtn) {
                stopBtn.hidden = !sending;
            }
        }

        function attachCardImageFallbacks(container) {
            var imgs = container.querySelectorAll("img[data-chat-img]");
            for (var i = 0; i < imgs.length; i++) {
                (function (img) {
                    img.addEventListener("error", function () {
                        if (img.getAttribute("data-fb") === "1") return;
                        img.setAttribute("data-fb", "1");
                        img.src = FALLBACK_SVG;
                    });
                })(imgs[i]);
            }
        }

        // Dựng bộ chọn Màu, Size, Số lượng & Bước Xác nhận trước khi thêm vào giỏ
        function mountVariantPicker(panelEl, product) {
            var variants = Array.isArray(product.variants) ? product.variants : [];
            if (variants.length === 0) {
                panelEl.innerHTML = "<p class='text-[11px] text-neutral-500'>Sản phẩm tạm hết biến thể trong kho.</p>";
                return;
            }

            var colors = [];
            for (var i = 0; i < variants.length; i++) {
                if (colors.indexOf(variants[i].color) === -1) {
                    colors.push(variants[i].color);
                }
            }

            function variantsForColor(color) {
                var out = [];
                for (var k = 0; k < variants.length; k++) {
                    if (variants[k].color === color) out.push(variants[k]);
                }
                return out;
            }

            function colorInStock(color) {
                var list = variantsForColor(color);
                for (var k = 0; k < list.length; k++) {
                    if (list[k].stock > 0) return true;
                }
                return false;
            }

            var selected = null;
            for (var m = 0; m < variants.length; m++) {
                if (variants[m].stock > 0) {
                    selected = variants[m];
                    break;
                }
            }
            if (!selected) selected = variants[0];

            var state = {
                color: selected.color,
                variant: selected,
                qty: 1,
                confirming: false,
                adding: false,
                feedback: null
            };

            function renderPanel() {
                var colorList = variantsForColor(state.color);
                var stock = state.variant ? state.variant.stock : 0;
                if (stock > 0 && state.qty > stock) state.qty = stock;
                if (state.qty < 1) state.qty = 1;

                var html = "";

                // 1. Chọn màu sắc
                html += "<div><p class='nova-chat-variant-label'>Màu sắc: <span class='text-neutral-900'>" + escapeHtml(state.color) + "</span></p>";
                html += "<div class='nova-chat-variant-pills'>";
                for (var ci = 0; ci < colors.length; ci++) {
                    var c = colors[ci];
                    var hasC = colorInStock(c);
                    html += "<button type='button' class='nova-chat-vpill" + (c === state.color ? " is-active" : "") + "'" +
                        (hasC ? "" : " disabled='disabled'") +
                        " data-v-color='" + escapeHtml(c) + "'>" + escapeHtml(c) + "</button>";
                }
                html += "</div></div>";

                // 2. Chọn kích cỡ
                html += "<div><p class='nova-chat-variant-label'>Kích cỡ: <span class='text-neutral-900'>" + escapeHtml(state.variant ? state.variant.size : "—") + "</span></p>";
                html += "<div class='nova-chat-variant-pills'>";
                for (var si = 0; si < colorList.length; si++) {
                    var v = colorList[si];
                    var active = state.variant && state.variant.variantId === v.variantId;
                    html += "<button type='button' class='nova-chat-vpill" + (active ? " is-active" : "") + "'" +
                        (v.stock > 0 ? "" : " disabled='disabled'") +
                        " data-v-id='" + escapeHtml(v.variantId) + "'>" + escapeHtml(v.size) + "</button>";
                }
                html += "</div></div>";

                // 3. Số lượng & tồn kho
                var stockText = stock <= 0
                    ? "<span class='text-red-600'>Hết hàng</span>"
                    : (stock < 5
                        ? "<span class='text-amber-700'>Còn " + stock + " sản phẩm</span>"
                        : "<span class='text-neutral-500'>Còn " + stock + " sản phẩm</span>");

                html +=
                    "<div class='nova-chat-qty-row'>" +
                        "<span class='text-[11px]'>" + stockText + "</span>" +
                        "<div class='nova-chat-qty-box'>" +
                            "<button type='button' data-v-minus='1' aria-label='Giảm số lượng'" + (stock <= 0 || state.qty <= 1 ? " disabled='disabled'" : "") + ">&minus;</button>" +
                            "<span>" + state.qty + "</span>" +
                            "<button type='button' data-v-plus='1' aria-label='Tăng số lượng'" + (stock <= 0 || state.qty >= stock ? " disabled='disabled'" : "") + ">+</button>" +
                        "</div>" +
                    "</div>";

                // 4. Bước xác nhận trước khi thêm vào giỏ hoặc nút Thêm vào giỏ
                if (state.confirming && state.variant && stock > 0) {
                    html +=
                        "<div class='nova-chat-confirm-box'>" +
                            "<p>Xác nhận thêm vào giỏ: <strong class='font-semibold text-neutral-900'>" + escapeHtml(product.name) + "</strong><br/>" +
                            "Màu: <strong>" + escapeHtml(state.variant.color) + "</strong> &middot; Size: <strong>" + escapeHtml(state.variant.size) + "</strong> &middot; SL: <strong>" + state.qty + "</strong> &middot; " + escapeHtml(product.priceText) + "</p>" +
                            "<div class='flex gap-1.5'>" +
                                "<button type='button' class='nova-chat-btn-outline' data-v-cancel='1'" + (state.adding ? " disabled='disabled'" : "") + ">Chọn lại</button>" +
                                "<button type='button' class='nova-chat-btn-solid' data-v-confirm='1'" + (state.adding ? " disabled='disabled'" : "") + ">" + (state.adding ? "Đang thêm..." : "Xác nhận thêm") + "</button>" +
                            "</div>" +
                        "</div>";
                } else {
                    html +=
                        "<button type='button' class='nova-chat-btn-solid' data-v-request-add='1'" + (stock <= 0 ? " disabled='disabled'" : "") + ">" +
                            (stock <= 0 ? "Tạm hết hàng" : "Thêm vào giỏ") +
                        "</button>";
                }

                if (state.feedback) {
                    html +=
                        "<div class='nova-chat-cart-feedback'>" +
                            "<span class='" + (state.feedback.ok ? "text-neutral-900" : "text-red-600") + "'>" + escapeHtml(state.feedback.message) + "</span>" +
                            (state.feedback.ok && state.feedback.cartUrl
                                ? "<a href='" + escapeHtml(state.feedback.cartUrl) + "' class='font-semibold underline underline-offset-2 shrink-0 text-neutral-900'>Xem giỏ &rarr;</a>"
                                : "") +
                        "</div>";
                }

                panelEl.innerHTML = html;

                // Gắn sự kiện tương tác trong bộ chọn biến thể
                var colorBtns = panelEl.querySelectorAll("[data-v-color]");
                for (var cIdx = 0; cIdx < colorBtns.length; cIdx++) {
                    (function (btn) {
                        btn.addEventListener("click", function () {
                            var newColor = btn.getAttribute("data-v-color");
                            state.color = newColor;
                            state.confirming = false;
                            state.feedback = null;
                            var list = variantsForColor(newColor);
                            var preferredSize = state.variant ? state.variant.size : "";
                            var next = null;
                            for (var j = 0; j < list.length; j++) {
                                if (list[j].size === preferredSize && list[j].stock > 0) { next = list[j]; break; }
                            }
                            if (!next) {
                                for (var j2 = 0; j2 < list.length; j2++) {
                                    if (list[j2].stock > 0) { next = list[j2]; break; }
                                }
                            }
                            state.variant = next || list[0];
                            renderPanel();
                        });
                    })(colorBtns[cIdx]);
                }

                var sizeBtns = panelEl.querySelectorAll("[data-v-id]");
                for (var sIdx = 0; sIdx < sizeBtns.length; sIdx++) {
                    (function (btn) {
                        btn.addEventListener("click", function () {
                            var id = parseInt(btn.getAttribute("data-v-id"), 10);
                            for (var j = 0; j < variants.length; j++) {
                                if (variants[j].variantId === id) {
                                    state.variant = variants[j];
                                    state.confirming = false;
                                    state.feedback = null;
                                    renderPanel();
                                    break;
                                }
                            }
                        });
                    })(sizeBtns[sIdx]);
                }

                var minusBtn = panelEl.querySelector("[data-v-minus]");
                if (minusBtn) {
                    minusBtn.addEventListener("click", function () {
                        if (state.qty > 1) {
                            state.qty--;
                            state.confirming = false;
                            renderPanel();
                        }
                    });
                }

                var plusBtn = panelEl.querySelector("[data-v-plus]");
                if (plusBtn) {
                    plusBtn.addEventListener("click", function () {
                        if (state.variant && state.qty < state.variant.stock) {
                            state.qty++;
                            state.confirming = false;
                            renderPanel();
                        }
                    });
                }

                var reqAddBtn = panelEl.querySelector("[data-v-request-add]");
                if (reqAddBtn) {
                    reqAddBtn.addEventListener("click", function () {
                        if (!state.variant || state.variant.stock <= 0) return;
                        state.confirming = true;
                        state.feedback = null;
                        renderPanel();
                    });
                }

                var cancelBtn = panelEl.querySelector("[data-v-cancel]");
                if (cancelBtn) {
                    cancelBtn.addEventListener("click", function () {
                        state.confirming = false;
                        renderPanel();
                    });
                }

                var confirmBtn = panelEl.querySelector("[data-v-confirm]");
                if (confirmBtn) {
                    confirmBtn.addEventListener("click", function () {
                        if (!state.variant || state.adding) return;
                        if (typeof navigator !== "undefined" && navigator.onLine === false) {
                            state.feedback = { ok: false, message: "Mất kết nối mạng, chưa thêm được vào giỏ." };
                            state.confirming = false;
                            renderPanel();
                            return;
                        }
                        state.adding = true;
                        renderPanel();
                        fetch(apiUrl, {
                            method: "POST",
                            credentials: "same-origin",
                            headers: { "Content-Type": "application/json; charset=utf-8" },
                            body: JSON.stringify({
                                action: "add_to_cart",
                                variantId: state.variant.variantId,
                                quantity: state.qty
                            })
                        })
                            .then(function (res) {
                                if (!res.ok) throw new Error("HTTP " + res.status);
                                return res.json();
                            })
                            .then(function (resData) {
                                state.adding = false;
                                state.confirming = false;
                                state.feedback = {
                                    ok: !!(resData && resData.ok),
                                    message: (resData && resData.message) ? resData.message : "Đã cập nhật giỏ hàng.",
                                    cartUrl: resData && resData.cartUrl ? resData.cartUrl : ""
                                };
                                if (resData && typeof resData.cartCount === "number") {
                                    updateHeaderCartBadge(resData.cartCount);
                                }
                                renderPanel();
                            })
                            .catch(function () {
                                state.adding = false;
                                state.confirming = false;
                                state.feedback = { ok: false, message: "Không thể kết nối để thêm vào giỏ. Vui lòng thử lại." };
                                renderPanel();
                            });
                    });
                }
            }

            renderPanel();
        }

        // Bộ chọn nhanh Màu & Size cho từng món trong Combo + Xác nhận 1 lần trước khi gọi add_combo_to_cart
        function mountComboCartPicker(panelEl, products, combo) {
            var selectable = [];
            for (var i = 0; i < products.length; i++) {
                var p = products[i];
                var inStock = (Array.isArray(p.variants) ? p.variants : []).filter(function (v) { return v.stock > 0; });
                if (inStock.length === 0) continue;

                var colors = [];
                for (var cIdx = 0; cIdx < inStock.length; cIdx++) {
                    if (colors.indexOf(inStock[cIdx].color) === -1) {
                        colors.push(inStock[cIdx].color);
                    }
                }
                selectable.push({
                    product: p,
                    variants: inStock,
                    colors: colors,
                    color: inStock[0].color,
                    variant: inStock[0]
                });
            }

            if (selectable.length === 0) {
                panelEl.innerHTML = "<p class='text-[11px] text-neutral-500'>Các mẫu trong combo hiện tạm hết hàng.</p>";
                return;
            }

            var state = {
                confirming: false,
                adding: false,
                feedback: null
            };

            function sizesForEntry(entry, color) {
                return entry.variants.filter(function (v) { return v.color === color && v.stock > 0; });
            }

            function renderComboPicker() {
                var html = "<div class='nova-chat-combo-picker-list'>";

                for (var idx = 0; idx < selectable.length; idx++) {
                    var entry = selectable[idx];
                    var sizeList = sizesForEntry(entry, entry.color);

                    html += "<div class='nova-chat-combo-item-row'>";
                    html += "<div class='flex items-baseline justify-between gap-2'>";
                    html += "<p class='text-[11px] font-semibold text-neutral-900 leading-snug'>" +
                        (entry.product.role ? "<span class='uppercase tracking-wider text-[10px] text-neutral-500 mr-1'>" + escapeHtml(entry.product.role) + " ·</span>" : "") +
                        escapeHtml(entry.product.name) + "</p>";
                    html += "<span class='text-[11px] font-semibold text-neutral-900 tabular-nums shrink-0'>" + escapeHtml(entry.product.priceText) + "</span>";
                    html += "</div>";

                    html += "<div class='mt-1.5'><span class='nova-chat-variant-label'>Màu:</span><div class='nova-chat-variant-pills'>";
                    for (var ci = 0; ci < entry.colors.length; ci++) {
                        var col = entry.colors[ci];
                        html += "<button type='button' class='nova-chat-vpill" + (col === entry.color ? " is-active" : "") + "' data-combo-idx='" + idx + "' data-combo-color='" + escapeHtml(col) + "'>" + escapeHtml(col) + "</button>";
                    }
                    html += "</div></div>";

                    html += "<div class='mt-1.5'><span class='nova-chat-variant-label'>Size:</span><div class='nova-chat-variant-pills'>";
                    for (var si = 0; si < sizeList.length; si++) {
                        var v = sizeList[si];
                        var active = entry.variant && entry.variant.variantId === v.variantId;
                        html += "<button type='button' class='nova-chat-vpill" + (active ? " is-active" : "") + "' data-combo-idx='" + idx + "' data-combo-vid='" + escapeHtml(v.variantId) + "'>" + escapeHtml(v.size) + "</button>";
                    }
                    html += "</div></div>";
                    html += "</div>";
                }
                html += "</div>";

                if (state.confirming) {
                    html += "<div class='nova-chat-confirm-box mt-2.5'>";
                    html += "<p class='font-semibold text-neutral-900'>Xác nhận thêm trọn combo (" + selectable.length + " món) · " + escapeHtml(combo.totalText) + "</p>";
                    html += "<ul class='space-y-1 text-[11px] text-neutral-700'>";
                    for (var k = 0; k < selectable.length; k++) {
                        var item = selectable[k];
                        html += "<li>&bull; <strong>" + escapeHtml(item.product.name) + "</strong> — " +
                            escapeHtml(item.variant.color) + " / " + escapeHtml(item.variant.size) + " (" + escapeHtml(item.product.priceText) + ")</li>";
                    }
                    html += "</ul>";
                    html += "<div class='flex gap-1.5 pt-1'>" +
                        "<button type='button' class='nova-chat-btn-outline' data-combo-cancel='1'" + (state.adding ? " disabled='disabled'" : "") + ">Chọn lại</button>" +
                        "<button type='button' class='nova-chat-btn-solid' data-combo-confirm='1'" + (state.adding ? " disabled='disabled'" : "") + ">" + (state.adding ? "Đang thêm..." : "Xác nhận thêm cả combo") + "</button>" +
                        "</div></div>";
                } else {
                    html += "<button type='button' class='nova-chat-btn-solid w-full mt-2.5' data-combo-request='1'>Thêm cả combo (" + selectable.length + " món) · " + escapeHtml(combo.totalText) + "</button>";
                }

                if (state.feedback) {
                    html += "<div class='nova-chat-cart-feedback mt-2'>" +
                        "<span class='" + (state.feedback.ok ? "text-neutral-900" : "text-red-600") + "'>" + escapeHtml(state.feedback.message) + "</span>" +
                        (state.feedback.cartUrl && (state.feedback.ok || state.feedback.partial)
                            ? "<a href='" + escapeHtml(state.feedback.cartUrl) + "' class='font-semibold underline underline-offset-2 shrink-0 text-neutral-900'>Xem giỏ &rarr;</a>"
                            : "") +
                        "</div>";
                }

                panelEl.innerHTML = html;

                var colorBtns = panelEl.querySelectorAll("[data-combo-color]");
                for (var cb = 0; cb < colorBtns.length; cb++) {
                    (function (btn) {
                        btn.addEventListener("click", function () {
                            var idx = parseInt(btn.getAttribute("data-combo-idx"), 10);
                            var newColor = btn.getAttribute("data-combo-color");
                            var target = selectable[idx];
                            if (!target) return;
                            var prefSize = target.variant ? target.variant.size : "";
                            target.color = newColor;
                            var list = sizesForEntry(target, newColor);
                            var matched = null;
                            for (var j = 0; j < list.length; j++) {
                                if (list[j].size === prefSize) { matched = list[j]; break; }
                            }
                            target.variant = matched || list[0] || target.variant;
                            state.confirming = false;
                            state.feedback = null;
                            renderComboPicker();
                        });
                    })(colorBtns[cb]);
                }

                var sizeBtns = panelEl.querySelectorAll("[data-combo-vid]");
                for (var sb = 0; sb < sizeBtns.length; sb++) {
                    (function (btn) {
                        btn.addEventListener("click", function () {
                            var idx = parseInt(btn.getAttribute("data-combo-idx"), 10);
                            var vid = parseInt(btn.getAttribute("data-combo-vid"), 10);
                            var target = selectable[idx];
                            if (!target) return;
                            for (var j = 0; j < target.variants.length; j++) {
                                if (target.variants[j].variantId === vid) {
                                    target.variant = target.variants[j];
                                    state.confirming = false;
                                    state.feedback = null;
                                    renderComboPicker();
                                    break;
                                }
                            }
                        });
                    })(sizeBtns[sb]);
                }

                var reqBtn = panelEl.querySelector("[data-combo-request]");
                if (reqBtn) {
                    reqBtn.addEventListener("click", function () {
                        state.confirming = true;
                        state.feedback = null;
                        renderComboPicker();
                    });
                }

                var cancelBtn = panelEl.querySelector("[data-combo-cancel]");
                if (cancelBtn) {
                    cancelBtn.addEventListener("click", function () {
                        state.confirming = false;
                        renderComboPicker();
                    });
                }

                var confirmBtn = panelEl.querySelector("[data-combo-confirm]");
                if (confirmBtn) {
                    confirmBtn.addEventListener("click", function () {
                        if (state.adding) return;
                        if (typeof navigator !== "undefined" && navigator.onLine === false) {
                            state.feedback = { ok: false, message: "Mất kết nối mạng, chưa thêm được combo vào giỏ." };
                            state.confirming = false;
                            renderComboPicker();
                            return;
                        }

                        var payloadItems = selectable.map(function (entry) {
                            return { variantId: entry.variant.variantId, quantity: 1 };
                        });

                        state.adding = true;
                        renderComboPicker();

                        fetch(apiUrl, {
                            method: "POST",
                            credentials: "same-origin",
                            headers: { "Content-Type": "application/json; charset=utf-8" },
                            body: JSON.stringify({
                                action: "add_combo_to_cart",
                                items: payloadItems
                            })
                        })
                            .then(function (res) {
                                if (!res.ok) throw new Error("HTTP " + res.status);
                                return res.json();
                            })
                            .then(function (resData) {
                                state.adding = false;
                                state.confirming = false;
                                state.feedback = {
                                    ok: !!(resData && resData.ok),
                                    partial: !!(resData && resData.partial),
                                    message: (resData && resData.message) ? resData.message : "Đã cập nhật giỏ hàng.",
                                    cartUrl: resData && resData.cartUrl ? resData.cartUrl : ""
                                };
                                if (resData && typeof resData.cartCount === "number") {
                                    updateHeaderCartBadge(resData.cartCount);
                                }
                                renderComboPicker();
                            })
                            .catch(function () {
                                state.adding = false;
                                state.confirming = false;
                                state.feedback = { ok: false, message: "Không thể kết nối để thêm combo vào giỏ. Vui lòng thử lại." };
                                renderComboPicker();
                            });
                    });
                }
            }

            renderComboPicker();
        }

        // Thẻ bảng so sánh trực quan 2-3 mẫu tối giản đen trắng viền mảnh
        function buildComparisonTableEl(comparison) {
            if (!Array.isArray(comparison) || comparison.length < 2) return null;

            var card = document.createElement("div");
            card.className = "nova-chat-compare-card";

            var rowsHtml = "";
            for (var i = 0; i < comparison.length; i++) {
                var c = comparison[i];
                rowsHtml +=
                    "<tr>" +
                        "<td class='nova-chat-compare-name'>" +
                            (c.productUrl
                                ? "<a href='" + escapeHtml(c.productUrl) + "' class='hover:underline underline-offset-2 text-neutral-900 font-semibold'>" + escapeHtml(c.name) + "</a>"
                                : "<span class='font-semibold text-neutral-900'>" + escapeHtml(c.name) + "</span>") +
                        "</td>" +
                        "<td class='tabular-nums font-semibold text-neutral-900 whitespace-nowrap'>" + escapeHtml(c.priceText || "") + "</td>" +
                        "<td>" + escapeHtml(c.pros || "—") + "</td>" +
                        "<td>" + escapeHtml(c.cons || "—") + "</td>" +
                        "<td>" + escapeHtml(c.bestFor || "—") + "</td>" +
                    "</tr>";
            }

            card.innerHTML =
                "<div class='nova-chat-compare-head'>" +
                    "<span class='nova-chat-compare-title'>Bảng so sánh nhanh</span>" +
                    "<span class='nova-chat-compare-badge'>" + escapeHtml(comparison.length) + " mẫu</span>" +
                "</div>" +
                "<div class='nova-chat-compare-scroll'>" +
                    "<table class='nova-chat-compare-table'>" +
                        "<thead><tr>" +
                            "<th scope='col'>Sản phẩm</th>" +
                            "<th scope='col'>Giá</th>" +
                            "<th scope='col'>Ưu điểm</th>" +
                            "<th scope='col'>Cân nhắc</th>" +
                            "<th scope='col'>Hợp dịp</th>" +
                        "</tr></thead>" +
                        "<tbody>" + rowsHtml + "</tbody>" +
                    "</table>" +
                "</div>";

            return card;
        }

        function buildProductSectionEl(products, combo) {
            if (!products || products.length === 0) return null;

            var sectionEl = document.createElement("div");
            var listHost = sectionEl;

            if (combo && combo.totalText) {
                sectionEl.className = "nova-chat-combo";
                var head = document.createElement("div");
                head.className = "nova-chat-combo-head";
                head.innerHTML =
                    "<span class='nova-chat-combo-title'>" + escapeHtml(combo.title || "Combo phối đồ NOVA.VN") + "</span>" +
                    "<span class='nova-chat-combo-count'>" + escapeHtml(combo.itemCount || products.length) + " món</span>";
                sectionEl.appendChild(head);
            }

            var listEl = document.createElement("div");
            listEl.className = "nova-chat-products" + (products.length === 1 ? " is-single" : "");
            listEl.setAttribute("aria-label", "Danh sách sản phẩm gợi ý");

            for (var i = 0; i < products.length; i++) {
                (function (p) {
                    var hasSale = p.discountPercent && p.discountPercent > 0;
                    var priceColor = hasSale ? "text-red-600" : "text-neutral-900";
                    var hasInStockVariants = Array.isArray(p.variants) && p.variants.some(function (v) { return v.stock > 0; });

                    var card = document.createElement("article");
                    card.className = "nova-chat-product-card";
                    card.innerHTML =
                        "<div class='nova-chat-product-top'>" +
                            "<a href='" + escapeHtml(p.productUrl) + "' class='shrink-0'>" +
                                "<img src='" + escapeHtml(p.imageUrl || FALLBACK_SVG) + "' alt='" + escapeHtml(p.name) + "' data-chat-img='1' loading='lazy' class='nova-chat-product-thumb' />" +
                            "</a>" +
                            "<div class='min-w-0 flex-1'>" +
                                (p.role ? "<span class='nova-chat-role-badge'>" + escapeHtml(p.role) + "</span>" : "") +
                                "<p class='text-xs font-medium text-neutral-900 line-clamp-2 leading-snug'>" + escapeHtml(p.name) + "</p>" +
                                "<div class='mt-1 flex flex-wrap items-center gap-1.5 tabular-nums'>" +
                                    "<span class='text-xs font-semibold " + priceColor + "'>" + escapeHtml(p.priceText) + "</span>" +
                                    (hasSale && p.originalPriceText ? "<span class='text-[11px] text-neutral-400 line-through'>" + escapeHtml(p.originalPriceText) + "</span>" : "") +
                                    (hasSale ? "<span class='bg-red-600 text-white text-[10px] font-semibold px-1 py-0.5 leading-none'>-" + escapeHtml(p.discountPercent) + "%</span>" : "") +
                                "</div>" +
                                "<p class='mt-1 text-[11px] text-neutral-500 truncate'>Size: " + escapeHtml(p.availableSizes || "Chưa xác nhận") + "</p>" +
                            "</div>" +
                        "</div>" +
                        "<div class='nova-chat-product-actions'>" +
                            "<a href='" + escapeHtml(p.productUrl) + "' class='nova-chat-btn-outline'>Xem chi tiết</a>" +
                            "<button type='button' class='nova-chat-btn-solid' data-toggle-picker='1'" + (hasInStockVariants ? "" : " disabled='disabled'") + ">" +
                                (hasInStockVariants ? "Chọn màu &amp; size" : "Hết hàng") +
                            "</button>" +
                        "</div>" +
                        "<div class='nova-chat-variant-panel' hidden='hidden'></div>";

                    var toggleBtn = card.querySelector("[data-toggle-picker]");
                    var pickerEl = card.querySelector(".nova-chat-variant-panel");
                    var mounted = false;

                    if (toggleBtn && pickerEl && hasInStockVariants) {
                        toggleBtn.addEventListener("click", function () {
                            var willOpen = pickerEl.hidden;
                            pickerEl.hidden = !willOpen;
                            toggleBtn.textContent = willOpen ? "Đóng chọn size" : "Chọn màu & size";
                            if (willOpen && !mounted) {
                                mounted = true;
                                mountVariantPicker(pickerEl, p);
                            }
                        });
                    }

                    listEl.appendChild(card);
                })(products[i]);
            }

            listHost.appendChild(listEl);

            if (products.length > 1) {
                var hint = document.createElement("div");
                hint.className = "nova-chat-carousel-hint" + (combo ? " px-2.5 pb-2" : "");
                hint.innerHTML = "<span>" + products.length + " sản phẩm</span><span>Vuốt ngang &rarr;</span>";
                listHost.appendChild(hint);
            }

            if (combo && combo.totalText) {
                var anyComboInStock = products.some(function (p) {
                    return Array.isArray(p.variants) && p.variants.some(function (v) { return v.stock > 0; });
                });
                var foot = document.createElement("div");
                foot.className = "nova-chat-combo-foot";
                foot.innerHTML =
                    "<span class='nova-chat-combo-total-label'>Tổng combo (" + escapeHtml(combo.itemCount || products.length) + " món)</span>" +
                    "<span class='nova-chat-combo-total-price'>" + escapeHtml(combo.totalText) + "</span>" +
                    (combo.budgetNote ? "<span class='nova-chat-combo-budget'>" + escapeHtml(combo.budgetNote) + "</span>" : "") +
                    (anyComboInStock
                        ? "<button type='button' class='nova-chat-combo-cta-btn' data-toggle-combo-picker='1'>Chọn size &amp; thêm cả combo</button>"
                        : "");
                sectionEl.appendChild(foot);

                if (anyComboInStock) {
                    var comboPanel = document.createElement("div");
                    comboPanel.className = "nova-chat-combo-picker";
                    comboPanel.hidden = true;
                    sectionEl.appendChild(comboPanel);

                    var comboToggleBtn = foot.querySelector("[data-toggle-combo-picker]");
                    var comboMounted = false;
                    if (comboToggleBtn) {
                        comboToggleBtn.addEventListener("click", function () {
                            var willOpen = comboPanel.hidden;
                            comboPanel.hidden = !willOpen;
                            comboToggleBtn.textContent = willOpen ? "Đóng chọn size combo" : "Chọn size & thêm cả combo";
                            if (willOpen && !comboMounted) {
                                comboMounted = true;
                                mountComboCartPicker(comboPanel, products, combo);
                            }
                        });
                    }
                }
            }

            attachCardImageFallbacks(sectionEl);
            return sectionEl;
        }

        function renderHistory(forceScroll) {
            messagesEl.innerHTML = "";
            for (var i = 0; i < history.length; i++) {
                var item = history[i];
                var isLast = (i === history.length - 1);
                var isLastBot = (item.role === "bot" && isLast);
                var wrap = document.createElement("div");

                if (item.role === "user") {
                    wrap.className = "nova-chat-bubble-user";
                    wrap.textContent = item.text || "";
                } else {
                    wrap.className = "nova-chat-bubble-bot" + (item.isError ? " is-error" : "");

                    var textEl = document.createElement("div");
                    if (item.isThinking) {
                        textEl.innerHTML =
                            "<div class='nova-chat-thinking' aria-label='Trợ lý đang suy nghĩ'>" +
                                "<span class='nova-chat-thinking-label'><span class='nova-chat-thinking-dot' aria-hidden='true'></span><span>" + escapeHtml(item.statusText || "Stylist đang phân tích yêu cầu...") + "</span></span>" +
                                "<div class='nova-chat-thinking-bars'><span class='nova-chat-thinking-bar'></span><span class='nova-chat-thinking-bar is-short'></span></div>" +
                            "</div>";
                    } else {
                        textEl.innerHTML = formatMessageHtml(item.text || "") +
                            (item.isStreaming ? "<span class='nova-chat-cursor' aria-hidden='true'></span>" : "");
                    }
                    wrap.appendChild(textEl);

                    if (!item.isThinking && item.comparison && item.comparison.length >= 2) {
                        var cmpCard = buildComparisonTableEl(item.comparison);
                        if (cmpCard) wrap.appendChild(cmpCard);
                    }

                    if (!item.isThinking && item.products && item.products.length > 0) {
                        var prodSec = buildProductSectionEl(item.products, item.combo);
                        if (prodSec) wrap.appendChild(prodSec);
                    }

                    if (!item.isThinking && item.actionLink && item.actionLink.url && item.actionLink.label) {
                        var actDiv = document.createElement("div");
                        actDiv.className = "mt-2.5";
                        actDiv.innerHTML =
                            "<a href='" + escapeHtml(item.actionLink.url) + "' class='inline-flex items-center gap-1 text-[11px] font-semibold uppercase tracking-wider text-neutral-900 underline underline-offset-4 hover:text-neutral-600'>" +
                                escapeHtml(item.actionLink.label) + " <span aria-hidden='true'>&rarr;</span>" +
                            "</a>";
                        wrap.appendChild(actDiv);
                    }

                    // Nút thử lại & trạng thái dừng / lỗi trên tin nhắn cuối
                    if (!item.isThinking && !item.isStreaming && isLastBot && !item.isWelcome && (item.isError || item.isStopped || lastUserPrompt)) {
                        var footer = document.createElement("div");
                        footer.className = "nova-chat-msg-footer";

                        var noteText = item.isStopped
                            ? "Đã dừng trả lời."
                            : (item.isError ? (item.errorHint || "Không thể hoàn tất yêu cầu.") : "Gợi ý từ NOVA.VN AI");
                        var noteSpan = document.createElement("span");
                        noteSpan.textContent = noteText;
                        footer.appendChild(noteSpan);

                        if (lastUserPrompt) {
                            var retryBtn = document.createElement("button");
                            retryBtn.type = "button";
                            retryBtn.className = "nova-chat-inline-action";
                            retryBtn.textContent = "Thử lại";
                            retryBtn.addEventListener("click", function () {
                                retryLastMessage();
                            });
                            footer.appendChild(retryBtn);
                        }

                        wrap.appendChild(footer);
                    }

                    if (!item.isThinking && !item.isStreaming && isLastBot && item.suggestions && item.suggestions.length > 0) {
                        var chipsWrap = document.createElement("div");
                        chipsWrap.className = "nova-chat-chips";
                        for (var s = 0; s < item.suggestions.length; s++) {
                            (function (suggestionText) {
                                var chip = document.createElement("button");
                                chip.type = "button";
                                chip.className = "nova-chat-chip";
                                chip.textContent = suggestionText;
                                chip.addEventListener("click", function () {
                                    sendMessage(suggestionText);
                                });
                                chipsWrap.appendChild(chip);
                            })(item.suggestions[s]);
                        }
                        wrap.appendChild(chipsWrap);
                    }
                }

                messagesEl.appendChild(wrap);
            }

            scrollToBottom(!!forceScroll);
        }

        function updateLiveStreamBubble(botItem) {
            var lastEl = messagesEl ? messagesEl.lastElementChild : null;
            if (!lastEl || !lastEl.classList.contains("nova-chat-bubble-bot")) {
                renderHistory(false);
                return;
            }
            var textEl = lastEl.firstElementChild;
            if (!textEl) return;

            if (botItem.isThinking && !botItem.text) {
                textEl.innerHTML =
                    "<div class='nova-chat-thinking' aria-label='Trợ lý đang suy nghĩ'>" +
                        "<span class='nova-chat-thinking-label'><span class='nova-chat-thinking-dot' aria-hidden='true'></span><span>" + escapeHtml(botItem.statusText || "Stylist đang phân tích yêu cầu...") + "</span></span>" +
                        "<div class='nova-chat-thinking-bars'><span class='nova-chat-thinking-bar'></span><span class='nova-chat-thinking-bar is-short'></span></div>" +
                    "</div>";
            } else {
                textEl.innerHTML = formatMessageHtml(botItem.text || "") + "<span class='nova-chat-cursor' aria-hidden='true'></span>";
            }
            scrollToBottom(false);
        }

        function stopActiveStream() {
            if (!isSending) return;
            stoppedByUser = true;
            if (activeAbort) {
                try { activeAbort.abort(); } catch (e) { /* ignore */ }
                activeAbort = null;
            }
        }

        function syncHistory(action) {
            stopActiveStream();
            var requestRevision = ++revision;
            history = [defaultWelcomeItem()];
            if (action === "reset") {
                inputEl.value = "";
                lastUserPrompt = "";
                setStatusBanner("", false);
            }
            renderHistory(true);
            return fetch(apiUrl, {
                method: "POST",
                credentials: "same-origin",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                body: JSON.stringify({ action: action })
            }).then(function (res) {
                if (!res.ok) throw new Error("Chat sync failed");
                return res.json();
            }).then(function (data) {
                if (requestRevision !== revision) return;
                hasHistoryLoaded = true;
                if (data && typeof data.cartCount === "number") {
                    updateHeaderCartBadge(data.cartCount);
                }
                (data.turns || []).forEach(function (turn) {
                    lastUserPrompt = turn.message || lastUserPrompt;
                    history.push({ role: "user", text: turn.message });
                    history.push(Object.assign({ role: "bot", text: turn.response.reply }, turn.response));
                });
                renderHistory(true);
            }).catch(function () {
                if (requestRevision !== revision) return;
                if (action === "reset") {
                    history.push({
                        role: "bot",
                        text: "Chưa làm mới được hội thoại do lỗi kết nối. Bạn thử lại nhé.",
                        isError: true,
                        errorHint: "Lỗi đồng bộ phiên chat",
                        products: [],
                        suggestions: []
                    });
                    renderHistory(true);
                }
            });
        }

        function retryLastMessage() {
            if (isSending || !lastUserPrompt) return;
            // Xóa bong bóng lỗi/dừng cuối cùng trước khi gửi lại để lịch sử gọn gàng
            if (history.length >= 2 && history[history.length - 1].role === "bot" &&
                (history[history.length - 1].isError || history[history.length - 1].isStopped)) {
                history.pop();
                if (history.length >= 1 && history[history.length - 1].role === "user" && history[history.length - 1].text === lastUserPrompt) {
                    history.pop();
                }
            }
            sendMessage(lastUserPrompt);
        }

        function finalizeBotItem(botItem, data) {
            botItem.isThinking = false;
            botItem.isStreaming = false;
            botItem.isError = !!(data && (data.errorCode === "rate_limit" || data.errorCode === "server_error"));
            botItem.errorHint = data && data.errorCode === "rate_limit"
                ? "Tạm giới hạn tần suất gửi"
                : (data && data.errorCode === "server_error" ? "Lỗi máy chủ tạm thời" : "");
            botItem.text = (data && data.reply) ? data.reply : (botItem.text || "Mình đã nhận câu hỏi nhưng chưa có gợi ý phù hợp. Bạn thử mô tả cụ thể hơn nhé.");
            botItem.products = (data && Array.isArray(data.products)) ? data.products : [];
            botItem.combo = (data && data.combo) ? data.combo : null;
            botItem.comparison = (data && Array.isArray(data.comparison)) ? data.comparison : [];
            botItem.suggestions = (data && Array.isArray(data.suggestions)) ? data.suggestions : [];
            botItem.actionLink = (data && data.actionLink) ? data.actionLink : null;

            if (data && data.apiQuotaLimited) {
                setStatusBanner("AI nâng cao tạm chạm hạn mức — tiếp tục tư vấn bằng dữ liệu kho NOVA.VN.", false);
            } else if (data && data.aiServiceFallback) {
                setStatusBanner("Dịch vụ AI nâng cao tạm ngắt kết nối — tiếp tục tư vấn bằng dữ liệu kho NOVA.VN.", false);
            } else if (typeof navigator === "undefined" || navigator.onLine !== false) {
                setStatusBanner("", false);
            }
        }

        function consumeSseStream(response, botItem, requestRevision) {
            var reader = response.body.getReader();
            var decoder = new TextDecoder("utf-8");
            var buffer = "";
            var receivedDone = false;

            function processBlock(block) {
                var lines = block.split(/\r?\n/);
                var eventName = "message";
                var dataLines = [];
                for (var i = 0; i < lines.length; i++) {
                    var line = lines[i];
                    if (line.indexOf("event:") === 0) {
                        eventName = line.slice(6).trim();
                    } else if (line.indexOf("data:") === 0) {
                        dataLines.push(line.slice(5).trim());
                    }
                }
                if (dataLines.length === 0) return;

                var payload = null;
                try {
                    payload = JSON.parse(dataLines.join("\n"));
                } catch (err) {
                    return;
                }

                if (requestRevision !== revision) return;

                if (eventName === "status" && payload && payload.text) {
                    botItem.statusText = payload.text;
                    updateLiveStreamBubble(botItem);
                } else if (eventName === "delta" && payload && typeof payload.text === "string") {
                    botItem.isThinking = false;
                    botItem.isStreaming = true;
                    botItem.text = (botItem.text || "") + payload.text;
                    updateLiveStreamBubble(botItem);
                } else if (eventName === "done") {
                    receivedDone = true;
                    finalizeBotItem(botItem, payload);
                    renderHistory(false);
                } else if (eventName === "error") {
                    receivedDone = true;
                    finalizeBotItem(botItem, payload || { reply: "Máy chủ tư vấn gặp sự cố tạm thời.", errorCode: "server_error" });
                    renderHistory(false);
                }
            }

            function pump() {
                return reader.read().then(function (result) {
                    if (requestRevision !== revision) return;
                    if (result.value) {
                        buffer += decoder.decode(result.value, { stream: !result.done });
                        var parts = buffer.split(/\r?\n\r?\n/);
                        buffer = parts.pop() || "";
                        for (var p = 0; p < parts.length; p++) {
                            if (parts[p].trim()) processBlock(parts[p]);
                        }
                    }
                    if (result.done) {
                        if (buffer.trim()) processBlock(buffer);
                        if (!receivedDone && requestRevision === revision) {
                            botItem.isThinking = false;
                            botItem.isStreaming = false;
                            renderHistory(false);
                        }
                        return;
                    }
                    return pump();
                });
            }

            return pump();
        }

        function sendMessage(rawText) {
            var text = (rawText || "").trim();
            if (!text || isSending) {
                return;
            }

            lastUserPrompt = text;
            var requestRevision = ++revision;
            stoppedByUser = false;
            inputEl.value = "";

            // Kiểm tra mất mạng trước khi gửi
            if (typeof navigator !== "undefined" && navigator.onLine === false) {
                updateNetworkUi();
                history.push({ role: "user", text: text });
                history.push({
                    role: "bot",
                    text: "Hiện thiết bị đang mất kết nối mạng. Bạn vui lòng kiểm tra lại Wi-Fi hoặc 4G rồi bấm Thử lại nhé.",
                    isError: true,
                    errorHint: "Không có kết nối mạng",
                    products: [],
                    suggestions: []
                });
                if (history.length > 41) history.splice(1, 2);
                renderHistory(true);
                return;
            }

            setSendingUi(true);
            history.push({ role: "user", text: text });
            var botItem = {
                role: "bot",
                text: "",
                isThinking: true,
                isStreaming: false,
                statusText: "Đang phân tích nhu cầu & kiểm tra kho...",
                products: [],
                combo: null,
                comparison: [],
                suggestions: [],
                actionLink: null
            };
            history.push(botItem);
            if (history.length > 41) history.splice(1, 2);
            renderHistory(true);

            var supportsAbort = typeof AbortController !== "undefined";
            activeAbort = supportsAbort ? new AbortController() : null;
            var canStream = typeof ReadableStream !== "undefined" && typeof TextDecoder !== "undefined";
            var targetUrl = canStream ? streamApiUrl : apiUrl;

            fetch(targetUrl, {
                method: "POST",
                credentials: "same-origin",
                signal: activeAbort ? activeAbort.signal : undefined,
                headers: {
                    "Content-Type": "application/json; charset=utf-8",
                    "Accept": canStream ? "text/event-stream, application/json" : "application/json"
                },
                body: JSON.stringify({
                    message: text,
                    currentProduct: getCurrentProductName()
                })
            })
                .then(function (res) {
                    if (requestRevision !== revision) return;
                    var ct = (res.headers.get("content-type") || "").toLowerCase();

                    if (res.status === 429) {
                        return res.json().catch(function () { return null; }).then(function (data) {
                            finalizeBotItem(botItem, {
                                reply: (data && data.reply) ? data.reply : "Bạn gửi yêu cầu hơi nhanh hoặc API đang chạm hạn mức tạm thời. Vui lòng đợi khoảng 1 phút rồi thử lại.",
                                errorCode: "rate_limit",
                                products: [],
                                suggestions: []
                            });
                            setStatusBanner("Tạm giới hạn tần suất / hạn mức API — vui lòng đợi ít giây.", true);
                            renderHistory(false);
                        });
                    }

                    if (!res.ok) {
                        throw new Error("HTTP_" + res.status);
                    }

                    if (canStream && res.body && ct.indexOf("text/event-stream") !== -1) {
                        return consumeSseStream(res, botItem, requestRevision);
                    }

                    return res.json().then(function (data) {
                        if (requestRevision !== revision) return;
                        finalizeBotItem(botItem, data);
                        renderHistory(false);
                    });
                })
                .catch(function (err) {
                    if (requestRevision !== revision) return;
                    botItem.isThinking = false;
                    botItem.isStreaming = false;

                    if (stoppedByUser || (err && err.name === "AbortError")) {
                        botItem.isStopped = true;
                        if (!botItem.text) {
                            botItem.text = "Đã dừng phản hồi theo yêu cầu của bạn.";
                        }
                        renderHistory(false);
                        return;
                    }

                    var isOffline = (typeof navigator !== "undefined" && navigator.onLine === false) ||
                        (err && err.name === "TypeError");
                    botItem.isError = true;
                    botItem.errorHint = isOffline ? "Mất kết nối mạng" : "Kết nối máy chủ gián đoạn";
                    botItem.text = isOffline
                        ? "Không thể kết nối tới NOVA.VN. Bạn vui lòng kiểm tra lại kết nối mạng rồi bấm Thử lại."
                        : "Hệ thống tư vấn đang tạm bận hoặc vượt thời gian phản hồi. Bạn có thể bấm Thử lại ngay bên dưới.";
                    botItem.products = [];
                    botItem.suggestions = [];
                    if (isOffline) updateNetworkUi();
                    renderHistory(false);
                })
                .then(function () {
                    if (requestRevision !== revision) return;
                    activeAbort = null;
                    setSendingUi(false);
                    if (chatWin.classList.contains("is-open")) {
                        inputEl.focus();
                    }
                });
        }

        function openChat() {
            chatWin.classList.add("is-open");
            chatWin.setAttribute("aria-hidden", "false");
            launcher.setAttribute("aria-expanded", "true");
            launcher.setAttribute("aria-label", "Đóng trợ lý tư vấn " + brandName);
            updateNetworkUi();
            if (!isSending && !hasHistoryLoaded) {
                syncHistory("history");
            }
            setTimeout(function () {
                if (inputEl) inputEl.focus();
            }, 80);
        }

        function closeChat() {
            chatWin.classList.remove("is-open");
            chatWin.setAttribute("aria-hidden", "true");
            launcher.setAttribute("aria-expanded", "false");
            launcher.setAttribute("aria-label", "Mở trợ lý tư vấn " + brandName);
        }

        launcher.addEventListener("click", function () {
            if (chatWin.classList.contains("is-open")) {
                closeChat();
            } else {
                openChat();
            }
        });

        if (closeBtn) {
            closeBtn.addEventListener("click", function () {
                closeChat();
                launcher.focus();
            });
        }

        if (clearBtn) {
            clearBtn.addEventListener("click", function () {
                clearBtn.disabled = true;
                syncHistory("reset").then(function () {
                    clearBtn.disabled = false;
                    if (chatWin.classList.contains("is-open")) inputEl.focus();
                });
            });
        }

        if (stopBtn) {
            stopBtn.addEventListener("click", function () {
                stopActiveStream();
            });
        }

        if (sendBtn) {
            sendBtn.addEventListener("click", function () {
                sendMessage(inputEl.value);
            });
        }

        if (inputEl) {
            inputEl.addEventListener("keydown", function (e) {
                if (e.key === "Enter") {
                    e.preventDefault();
                    sendMessage(inputEl.value);
                }
            });
        }

        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape" && chatWin.classList.contains("is-open")) {
                closeChat();
                launcher.focus();
            }
        });

        window.addEventListener("online", updateNetworkUi);
        window.addEventListener("offline", updateNetworkUi);
        window.addEventListener("pageshow", function (event) {
            if (event.persisted) window.location.reload();
        });
        window.addEventListener("focus", function () {
            if (!isSending && chatWin.classList.contains("is-open") && !hasHistoryLoaded) {
                syncHistory("history");
            }
        });

        updateNetworkUi();
        renderHistory(true);
    }

    function initHeroRandomCarousel() {
        var carousel = document.getElementById("novaHeroCarousel");
        if (!carousel) {
            return;
        }

        var track = carousel.querySelector("[data-hero-track]");
        var prevBtn = carousel.querySelector("[data-hero-prev]");
        var nextBtn = carousel.querySelector("[data-hero-next]");
        var dotsWrap = carousel.querySelector("[data-hero-dots]");
        if (!track) {
            return;
        }

        var slideNodes = Array.prototype.slice.call(track.querySelectorAll(".nova-hero-slide"));
        if (slideNodes.length <= 1) {
            if (prevBtn) prevBtn.style.display = "none";
            if (nextBtn) nextBtn.style.display = "none";
            if (dotsWrap) dotsWrap.style.display = "none";
            if (slideNodes.length === 1) {
                slideNodes[0].classList.add("is-active");
            }
            return;
        }

        // Xáo trộn thứ tự slide ngẫu nhiên phía client (Fisher-Yates)
        for (var s = slideNodes.length - 1; s > 0; s--) {
            var r = Math.floor(Math.random() * (s + 1));
            var tmp = slideNodes[s];
            slideNodes[s] = slideNodes[r];
            slideNodes[r] = tmp;
        }
        for (var k = 0; k < slideNodes.length; k++) {
            track.appendChild(slideNodes[k]);
        }

        var total = slideNodes.length;
        var currentIndex = 0;
        var randomBag = [];
        var timer = null;
        var isPaused = false;
        var reduceMotion = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;

        // Tạo thanh chấm chỉ báo
        var dots = [];
        if (dotsWrap) {
            dotsWrap.innerHTML = "";
            for (var d = 0; d < total; d++) {
                (function (idx) {
                    var dot = document.createElement("button");
                    dot.type = "button";
                    dot.className = "nova-hero-dot";
                    dot.setAttribute("aria-label", "Xem sản phẩm " + (idx + 1));
                    dot.addEventListener("click", function () {
                        goToSlide(idx);
                        restartAutoplay();
                    });
                    dotsWrap.appendChild(dot);
                    dots.push(dot);
                })(d);
            }
        }

        function refillRandomBag(excludeIndex) {
            randomBag = [];
            for (var i = 0; i < total; i++) {
                if (i !== excludeIndex) {
                    randomBag.push(i);
                }
            }
            for (var j = randomBag.length - 1; j > 0; j--) {
                var swapIdx = Math.floor(Math.random() * (j + 1));
                var t = randomBag[j];
                randomBag[j] = randomBag[swapIdx];
                randomBag[swapIdx] = t;
            }
        }

        function goToSlide(index) {
            currentIndex = ((index % total) + total) % total;
            track.style.transform = "translate3d(-" + (currentIndex * 100) + "%, 0, 0)";
            for (var i = 0; i < total; i++) {
                slideNodes[i].classList.toggle("is-active", i === currentIndex);
                if (dots[i]) {
                    dots[i].classList.toggle("is-active", i === currentIndex);
                    dots[i].setAttribute("aria-current", i === currentIndex ? "true" : "false");
                }
            }
        }

        function goToRandomSlide() {
            if (randomBag.length === 0) {
                refillRandomBag(currentIndex);
            }
            var nextIdx = randomBag.pop();
            if (nextIdx === currentIndex) {
                nextIdx = (currentIndex + 1) % total;
            }
            goToSlide(nextIdx);
        }

        function stopAutoplay() {
            if (timer) {
                clearInterval(timer);
                timer = null;
            }
        }

        function startAutoplay() {
            if (reduceMotion || isPaused) {
                return;
            }
            stopAutoplay();
            timer = setInterval(goToRandomSlide, 3800);
        }

        function restartAutoplay() {
            stopAutoplay();
            startAutoplay();
        }

        if (prevBtn) {
            prevBtn.addEventListener("click", function () {
                goToSlide(currentIndex - 1);
                restartAutoplay();
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener("click", function () {
                goToSlide(currentIndex + 1);
                restartAutoplay();
            });
        }

        carousel.addEventListener("mouseenter", function () {
            isPaused = true;
            stopAutoplay();
        });

        carousel.addEventListener("mouseleave", function () {
            isPaused = false;
            startAutoplay();
        });

        carousel.addEventListener("focusin", function () {
            isPaused = true;
            stopAutoplay();
        });

        carousel.addEventListener("focusout", function (e) {
            if (!e.relatedTarget || !carousel.contains(e.relatedTarget)) {
                isPaused = false;
                startAutoplay();
            }
        });

        // Hỗ trợ vuốt trái/phải mượt trên cảm ứng
        var touchStartX = 0;
        carousel.addEventListener("touchstart", function (e) {
            if (e.touches && e.touches.length === 1) {
                touchStartX = e.touches[0].clientX;
                isPaused = true;
                stopAutoplay();
            }
        }, { passive: true });

        carousel.addEventListener("touchend", function (e) {
            if (e.changedTouches && e.changedTouches.length === 1) {
                var dx = e.changedTouches[0].clientX - touchStartX;
                if (Math.abs(dx) > 40) {
                    goToSlide(dx < 0 ? currentIndex + 1 : currentIndex - 1);
                }
            }
            isPaused = false;
            startAutoplay();
        }, { passive: true });

        refillRandomBag(0);
        goToSlide(0);
        startAutoplay();
    }

    document.addEventListener("DOMContentLoaded", function () {
        initImageFallbacks();
        initSearchEnterTrigger();
        initGallerySwitcher();
        initVariantSelector();
        initSizeGuideModal();
        initBackToTop();
        initHeroRandomCarousel();
        initNovaAiChatbot();
    });
})();
