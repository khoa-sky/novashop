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

    document.addEventListener("DOMContentLoaded", function () {
        initImageFallbacks();
        initSearchEnterTrigger();
        initGallerySwitcher();
        initVariantSelector();
        initSizeGuideModal();
        initBackToTop();
    });
})();
