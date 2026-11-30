/* ==========================================================================
   eLEARNING Admin Panel — Shared UI Interactions
   ========================================================================== */
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        initSidebarMobile();
        initSidebarSearch();
        initToasts();
        initConfirmModal();
        initRowMenus();
        initFormModals();
        initSaveBars();
        initImageDropzones();
        initCharCounters();
        initCourseLivePreview();
        initInstructorLivePreview();
        initInstructorDropdowns();
        initSettingsAsideLive();
        initVitrin();
    });

    /* ---------- 1. Mobile Off-Canvas Sidebar ---------- */
    function initSidebarMobile() {
        var sidebar = document.getElementById('adminSidebar');
        var backdrop = document.getElementById('adminSidebarBackdrop');
        var toggleBtn = document.getElementById('adminSidebarToggle');
        if (!sidebar || !toggleBtn) return;

        function setOpen(open) {
            sidebar.classList.toggle('is-open', open);
            if (backdrop) backdrop.classList.toggle('is-open', open);
            toggleBtn.setAttribute('aria-expanded', open ? 'true' : 'false');
        }

        toggleBtn.addEventListener('click', function () {
            setOpen(!sidebar.classList.contains('is-open'));
        });

        if (backdrop) {
            backdrop.addEventListener('click', function () { setOpen(false); });
        }

        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && sidebar.classList.contains('is-open')) {
                setOpen(false);
            }
        });
    }

    /* ---------- 2. Sidebar Quick Search (Ctrl+K) ---------- */
    function initSidebarSearch() {
        var input = document.getElementById('adminSidebarSearch');
        var nav = document.getElementById('adminSidebarNav');
        if (!input || !nav) return;

        var links = Array.prototype.slice.call(nav.querySelectorAll('.admin-nav-link'));
        var groups = Array.prototype.slice.call(nav.querySelectorAll('.admin-nav-group'));

        function filterLinks() {
            var q = input.value.trim().toLowerCase();
            links.forEach(function (link) {
                var text = (link.textContent || '').toLowerCase();
                link.style.display = !q || text.indexOf(q) !== -1 ? '' : 'none';
            });
            groups.forEach(function (group) {
                group.style.display = q ? 'none' : '';
            });
        }

        input.addEventListener('input', filterLinks);
        input.addEventListener('keydown', function (e) {
            if (e.key === 'Enter') {
                var firstVisible = links.find(function (l) { return l.style.display !== 'none'; });
                if (firstVisible) {
                    window.location.href = firstVisible.getAttribute('href');
                }
            } else if (e.key === 'Escape') {
                input.value = '';
                filterLinks();
                input.blur();
            }
        });

        document.addEventListener('keydown', function (e) {
            if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
                e.preventDefault();
                input.focus();
                input.select();
            }
        });
    }

    /* ---------- 3. Toasts (Auto-dismiss ~3s) ---------- */
    function initToasts() {
        var toasts = document.querySelectorAll('.admin-toast[data-autohide]');
        toasts.forEach(function (toast) {
            var delay = parseInt(toast.getAttribute('data-autohide') || '3400', 10);
            setTimeout(function () {
                toast.classList.add('is-hiding');
                setTimeout(function () { toast.remove(); }, 250);
            }, delay);
        });
    }

    /* ---------- 4. Global Confirm Modal (<form data-confirm="...">) ---------- */
    function initConfirmModal() {
        var modalEl = document.getElementById('adminConfirmModal');
        if (!modalEl || typeof bootstrap === 'undefined') return;

        var modal = new bootstrap.Modal(modalEl);
        var titleEl = document.getElementById('adminConfirmTitle');
        var bodyEl = document.getElementById('adminConfirmBody');
        var acceptBtn = document.getElementById('adminConfirmAccept');
        var factsEl = document.getElementById('adminConfirmFacts');
        var pointsEl = document.getElementById('adminConfirmPoints');
        var pendingForm = null;

        // Optional JSON lists on the form: data-confirm-facts = [[label, value], ...], data-confirm-points = [text, ...].
        function fillList(el, json, build) {
            if (!el) return;
            var items = json ? JSON.parse(json) : [];
            el.replaceChildren.apply(el, items.map(build));
            el.hidden = items.length === 0;
        }

        document.addEventListener('submit', function (e) {
            var form = e.target;
            if (!form || !form.matches || !form.matches('form[data-confirm]')) return;
            if (form.dataset.confirmed === 'true') {
                form.dataset.confirmed = '';
                return;
            }

            e.preventDefault();
            pendingForm = form;

            titleEl.textContent = form.getAttribute('data-confirm-title') || 'Silməni təsdiqləyin';
            bodyEl.textContent = form.getAttribute('data-confirm') || 'Bu əməliyyatı geri qaytarmaq olmur.';
            acceptBtn.textContent = form.getAttribute('data-confirm-btn') || 'Sil';
            // A positive action (data-confirm-tone="ink") gets the dark button instead of the red one.
            acceptBtn.className = 'btn-admin ' + (form.getAttribute('data-confirm-tone') === 'ink' ? 'btn-ink' : 'btn-danger-solid');
            fillList(factsEl, form.getAttribute('data-confirm-facts'), function (pair) {
                var item = document.createElement('div');
                var term = document.createElement('dt');
                var value = document.createElement('dd');
                term.textContent = pair[0];
                value.textContent = pair[1];
                item.append(term, value);
                return item;
            });
            fillList(pointsEl, form.getAttribute('data-confirm-points'), function (text) {
                var li = document.createElement('li');
                li.textContent = text;
                return li;
            });
            modal.show();
        });

        acceptBtn.addEventListener('click', function () {
            if (!pendingForm) return;
            var formToSubmit = pendingForm;
            pendingForm = null;
            modal.hide();
            formToSubmit.dataset.confirmed = 'true';
            if (typeof formToSubmit.requestSubmit === 'function') {
                formToSubmit.requestSubmit();
            } else {
                formToSubmit.submit();
            }
        });
    }

    /* ---------- Row Menus (<button data-row-menu data-bs-toggle="dropdown">) ----------
       Tables scroll sideways, which would cut the menu off; a fixed position keeps it whole. */
    function initRowMenus() {
        if (typeof bootstrap === 'undefined') return;
        document.querySelectorAll('[data-row-menu]').forEach(function (btn) {
            new bootstrap.Dropdown(btn, { popperConfig: { strategy: 'fixed' } });
        });
    }

    /* ---------- Form Modals (<button data-modal-url="...">) ----------
       The button loads a form partial from the server into #adminFormModal.
       The form is posted with fetch: JSON { success } -> reload the page (the toast
       comes from TempData); 400 -> the server returned the form with its errors. */
    function initFormModals() {
        var modalEl = document.getElementById('adminFormModal');
        if (!modalEl || typeof bootstrap === 'undefined') return;

        var content = modalEl.querySelector('[data-modal-content]');
        var modal = new bootstrap.Modal(modalEl);
        var ajaxHeaders = { 'X-Requested-With': 'XMLHttpRequest' };

        function showForm(html) {
            content.innerHTML = html;
            var form = content.querySelector('form[data-modal-form]');
            if (form && window.jQuery && jQuery.validator && jQuery.validator.unobtrusive) {
                jQuery.validator.unobtrusive.parse(form);
            }
            initImageDropzones(content);
        }

        function showError() {
            content.innerHTML =
                '<div class="admin-modal-head">' +
                '<h2 class="admin-section-title mb-0" id="adminFormModalTitle">Xəta baş verdi</h2>' +
                '<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Bağla"></button>' +
                '</div><p class="mb-0">Forma yüklənmədi. Səhifəni yeniləyib yenidən cəhd edin.</p>';
        }

        document.addEventListener('click', function (e) {
            var trigger = e.target.closest('[data-modal-url]');
            if (!trigger) return;
            e.preventDefault();

            fetch(trigger.getAttribute('data-modal-url'), { headers: ajaxHeaders })
                .then(function (res) {
                    if (!res.ok) throw new Error(res.status);
                    return res.text();
                })
                .then(showForm)
                .catch(showError)
                .then(function () { modal.show(); });
        });

        modalEl.addEventListener('shown.bs.modal', function () {
            var first = content.querySelector('input:not([type=hidden]), textarea, select');
            if (first) first.focus();
        });

        content.addEventListener('submit', function (e) {
            var form = e.target.closest('form[data-modal-form]');
            if (!form) return;
            e.preventDefault();

            if (window.jQuery && jQuery.fn.valid && !jQuery(form).valid()) return;

            var submitBtn = form.querySelector('[type=submit]');
            if (submitBtn) submitBtn.disabled = true;

            fetch(form.action, { method: 'POST', body: new FormData(form), headers: ajaxHeaders })
                .then(function (res) {
                    var type = res.headers.get('content-type') || '';
                    if (res.ok && type.indexOf('application/json') !== -1) {
                        window.location.reload();
                        return;
                    }
                    if (res.status === 400) {
                        return res.text().then(showForm);
                    }
                    throw new Error(res.status);
                })
                .catch(function () {
                    showError();
                });
        });
    }

    /* ---------- 5. Sticky Save Bar Dirty Tracking ---------- */
    function initSaveBars() {
        var forms = document.querySelectorAll('form[data-savebar]');
        forms.forEach(function (form) {
            var bar = document.querySelector('.admin-savebar');
            if (!bar) return;

            var statusEl = bar.querySelector('[data-savebar-status]');
            var statusText = bar.querySelector('[data-savebar-text]');
            var submitBtn = bar.querySelector('[data-savebar-submit]');
            var isDirty = false;

            function markDirty() {
                if (isDirty) return;
                isDirty = true;
                if (statusEl) statusEl.classList.add('is-dirty');
                if (statusText) statusText.textContent = 'Yadda saxlanmamış dəyişikliklər var';
            }

            form.addEventListener('input', markDirty);
            form.addEventListener('change', markDirty);

            form.addEventListener('submit', function (e) {
                // Validation handlers run after this one and may cancel the submit; check once they are done.
                setTimeout(function () {
                    if (!e.defaultPrevented && submitBtn) submitBtn.classList.add('is-submitting');
                }, 0);
            });
        });
    }

    /* ---------- 6. Image Dropzone File Preview ---------- */
    function initImageDropzones(root) {
        var zones = (root || document).querySelectorAll('[data-dropzone]');
        zones.forEach(function (zone) {
            var input = zone.querySelector('input[type="file"]');
            if (zone.dataset.dropzoneReady) return;
            zone.dataset.dropzoneReady = 'true';
            var previewTargetSelector = zone.getAttribute('data-preview-target');
            var nameEl = zone.querySelector('[data-dropzone-name]');
            if (!input) return;

            input.addEventListener('change', function () {
                var file = input.files && input.files[0];
                if (!file) return;

                if (nameEl) {
                    nameEl.textContent = file.name;
                }

                if (!previewTargetSelector || !window.FileReader) return;
                var reader = new FileReader();
                reader.onload = function (ev) {
                    document.querySelectorAll(previewTargetSelector).forEach(function (target) {
                        if (target.tagName === 'IMG') {
                            target.src = ev.target.result;
                            target.classList.remove('d-none');
                        } else {
                            target.style.backgroundImage = 'url("' + ev.target.result + '")';
                            target.classList.add('has-image');
                        }
                    });
                };
                reader.readAsDataURL(file);
            });
        });
    }

    /* ---------- 7. Character Counters ---------- */
    function initCharCounters() {
        var inputs = document.querySelectorAll('[data-char-counter]');
        inputs.forEach(function (el) {
            var targetId = el.getAttribute('data-char-counter');
            var max = el.getAttribute('maxlength') || el.getAttribute('data-val-length-max') || '200';
            var counterEl = document.getElementById(targetId);
            if (!counterEl) return;

            function update() {
                counterEl.textContent = (el.value || '').length + ' / ' + max;
            }
            el.addEventListener('input', update);
            update();
        });
    }

    /* ---------- 8. Course Form Live Preview ---------- */
    function initCourseLivePreview() {
        var card = document.getElementById('coursePreviewCard');
        if (!card) return;

        var titleIn = document.getElementById('CourseTitleInput');
        var priceIn = document.getElementById('CoursePriceInput');
        var hoursIn = document.getElementById('CourseHoursInput');
        var instrIn = document.getElementById('CourseInstructorPicks');
        var pubIn = document.getElementById('CoursePublishedSwitch');
        var popIn = document.getElementById('CoursePopularSwitch');

        var titleOut = document.getElementById('coursePreviewTitle');
        var priceOut = document.getElementById('coursePreviewPrice');
        var hoursOut = document.getElementById('coursePreviewHours');
        var instrOut = document.getElementById('coursePreviewInstructor');
        var popOut = document.getElementById('coursePreviewPopular');
        var hiddenNote = document.getElementById('coursePreviewHiddenNote');
        var decimalSep = (priceOut && priceOut.getAttribute('data-decimal-sep')) || ',';

        function sync() {
            if (titleIn && titleOut) titleOut.textContent = titleIn.value.trim() || 'Kursun adı';
            if (priceIn && priceOut) {
                var p = parseFloat((priceIn.value || '').replace(',', '.'));
                priceOut.textContent = (isNaN(p) ? '0.00' : p.toFixed(2)).replace('.', decimalSep);
            }
            if (hoursIn && hoursOut) hoursOut.textContent = hoursIn.value || '0';
            if (instrIn && instrOut) {
                var names = Array.prototype.map.call(instrIn.querySelectorAll('input:checked'), function (c) { return c.getAttribute('data-name'); });
                instrOut.textContent = names.length ? names[0] + (names.length > 1 ? ' +' + (names.length - 1) : '') : 'Təlimçi';
            }
            if (popIn && popOut) popOut.classList.toggle('d-none', !popIn.checked);
            if (pubIn) {
                card.classList.toggle('is-hidden', !pubIn.checked);
                if (hiddenNote) hiddenNote.classList.toggle('d-none', pubIn.checked);
            }
        }

        [titleIn, priceIn, hoursIn, instrIn, pubIn, popIn].forEach(function (el) {
            if (!el) return;
            el.addEventListener('input', sync);
            el.addEventListener('change', sync);
        });
        sync();
    }

    /* ---------- 8b. Multi-select dropdown (course instructors) ---------- */
    function initInstructorDropdowns() {
        var dropdowns = Array.prototype.slice.call(document.querySelectorAll('[data-instructor-dropdown]'));
        if (!dropdowns.length) return;

        function close(dd) {
            var panel = dd.querySelector('.instructor-dropdown-panel');
            var btn = dd.querySelector('.instructor-dropdown-btn');
            panel.hidden = true;
            btn.setAttribute('aria-expanded', 'false');
        }

        dropdowns.forEach(function (dd) {
            var btn = dd.querySelector('.instructor-dropdown-btn');
            var panel = dd.querySelector('.instructor-dropdown-panel');
            var label = dd.querySelector('[data-dropdown-label]');

            function updateLabel() {
                var names = Array.prototype.map.call(panel.querySelectorAll('input:checked'), function (c) {
                    return c.getAttribute('data-name');
                });
                label.textContent = names.length === 0 ? '-- Təlimçi seçin --'
                    : names.length <= 2 ? names.join(', ')
                    : names.length + ' təlimçi seçildi';
                dd.classList.toggle('has-value', names.length > 0);
            }

            btn.addEventListener('click', function () {
                var open = panel.hidden;
                dropdowns.forEach(close);
                panel.hidden = !open;
                btn.setAttribute('aria-expanded', open ? 'true' : 'false');
            });
            panel.addEventListener('change', updateLabel);
            updateLabel();
        });

        document.addEventListener('click', function (e) {
            dropdowns.forEach(function (dd) { if (!dd.contains(e.target)) close(dd); });
        });
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') dropdowns.forEach(close);
        });
    }

    /* ---------- 10. Settings Aside Live Counter ---------- */
    function initSettingsAsideLive() {
        var summaryEl = document.getElementById('settingsAsideSummary');
        var filledEl = document.getElementById('settingsAsideFilled');
        var emptyEl = document.getElementById('settingsAsideEmpty');
        if (!summaryEl || !filledEl || !emptyEl) return;

        var names = ['Phone', 'Email', 'Address', 'TwitterUrl', 'FacebookUrl', 'YoutubeUrl', 'LinkedinUrl'];
        var inputMap = {};
        var inputs = [];
        names.forEach(function (n) {
            var el = document.querySelector('input[name="' + n + '"]');
            if (el) {
                inputMap[n] = el;
                inputs.push(el);
            }
        });
        if (!inputs.length) return;

        var settingsScene = document.querySelector('.vitrin-scene.vitrin-settings');

        function sync() {
            var filled = 0;
            inputs.forEach(function (el) {
                if ((el.value || '').trim().length > 0) filled++;
            });
            var empty = inputs.length - filled;
            filledEl.textContent = String(filled);
            emptyEl.textContent = String(empty);
            summaryEl.textContent = empty > 0
                ? empty + ' əlaqə sahəsi boşdur.'
                : 'Bütün əlaqə məlumatları doludur.';

            if (settingsScene) {
                ['Phone', 'Email', 'Address'].forEach(function (field) {
                    var pill = settingsScene.querySelector('[data-setting-pill="' + field + '"]');
                    var inp = inputMap[field];
                    if (pill && inp) {
                        pill.classList.toggle('is-empty', (inp.value || '').trim().length === 0);
                    }
                });
                ['TwitterUrl', 'FacebookUrl', 'YoutubeUrl', 'LinkedinUrl'].forEach(function (field) {
                    var circle = settingsScene.querySelector('[data-setting-circle="' + field + '"]');
                    var inp = inputMap[field];
                    if (circle && inp) {
                        circle.classList.toggle('is-filled', (inp.value || '').trim().length > 0);
                    }
                });
            }
        }

        inputs.forEach(function (el) {
            el.addEventListener('input', sync);
            el.addEventListener('change', sync);
        });
    }

    /* ---------- 11. Instructor Form Live Preview ---------- */
    function initInstructorLivePreview() {
        var card = document.getElementById('instructorPreviewCard');
        if (!card) return;

        var nameIn = document.getElementById('InstructorNameInput');
        var desigIn = document.getElementById('InstructorDesignationInput');
        var imgIn = document.getElementById('InstructorImageInput');
        var fbIn = document.getElementById('InstructorFbInput');
        var twIn = document.getElementById('InstructorTwInput');
        var igIn = document.getElementById('InstructorIgInput');
        var homeIn = document.getElementById('InstructorHomeSwitch');

        var nameOut = document.getElementById('instructorPreviewName');
        var desigOut = document.getElementById('instructorPreviewDesignation');
        var abbrOut = document.getElementById('instructorPreviewAbbr');
        var imgOut = document.getElementById('instructorPreviewImg');
        var socialWrap = document.getElementById('instructorPreviewSocialWrap');
        var fbOut = document.getElementById('instructorPreviewFb');
        var twOut = document.getElementById('instructorPreviewTw');
        var igOut = document.getElementById('instructorPreviewIg');
        var hiddenNote = document.getElementById('instructorPreviewHiddenNote');

        var objectUrl = null;

        function computeAbbr(raw) {
            var clean = (raw || '').trim();
            if (!clean) return 'TL';
            var parts = clean.split(/\s+/).filter(Boolean);
            if (parts.length >= 2) return (parts[0][0] + parts[1][0]).toUpperCase();
            return clean.slice(0, 2).toUpperCase();
        }

        function sync() {
            var nameVal = nameIn ? nameIn.value.trim() : '';
            if (nameOut) nameOut.textContent = nameVal || 'Ad və soyad';
            if (abbrOut) abbrOut.textContent = computeAbbr(nameVal);
            if (desigOut && desigIn) desigOut.textContent = desigIn.value.trim() || 'Vəzifə / İxtisas';

            var hasFb = fbIn && fbIn.value.trim().length > 0;
            var hasTw = twIn && twIn.value.trim().length > 0;
            var hasIg = igIn && igIn.value.trim().length > 0;
            if (fbOut) fbOut.classList.toggle('d-none', !hasFb);
            if (twOut) twOut.classList.toggle('d-none', !hasTw);
            if (igOut) igOut.classList.toggle('d-none', !hasIg);
            if (socialWrap) socialWrap.classList.toggle('d-none', !(hasFb || hasTw || hasIg));

            if (homeIn) {
                card.classList.toggle('is-hidden', !homeIn.checked);
                if (hiddenNote) hiddenNote.classList.toggle('d-none', homeIn.checked);
            }
        }

        if (imgIn && imgOut) {
            imgIn.addEventListener('change', function () {
                var file = imgIn.files && imgIn.files[0];
                if (!file) return;
                if (objectUrl) URL.revokeObjectURL(objectUrl);
                objectUrl = URL.createObjectURL(file);
                imgOut.src = objectUrl;
                imgOut.classList.remove('d-none');
            });
        }

        [nameIn, desigIn, fbIn, twIn, igIn, homeIn].forEach(function (el) {
            if (!el) return;
            el.addEventListener('input', sync);
            el.addEventListener('change', sync);
        });
        sync();
    }

    /* ---------- 12. Animated Vitrin Scaling & Motion Policy ---------- */
    var vitrinRegistry = [];
    var vitrinReducedMq = window.matchMedia ? window.matchMedia('(prefers-reduced-motion: reduce)') : { matches: false };
    var vitrinRestState = true;

    window.adminVitrin = {
        register: function (startFn, stopFn) {
            vitrinRegistry.push({ start: startFn, stop: stopFn, running: false });
        },
        isResting: function () {
            return vitrinRestState;
        },
        isReducedMotion: function () {
            return !!vitrinReducedMq.matches;
        }
    };

    function initVitrin() {
        var stage = document.querySelector('[data-vitrin-stage]');
        var scene = stage ? stage.querySelector('.vitrin-scene') : null;
        var card = stage ? stage.closest('.aside-card') : null;
        if (!stage || !scene || !card) return;

        var canvasBg = getComputedStyle(scene).getPropertyValue('--bg-canvas').trim();
        if (canvasBg) {
            stage.style.setProperty('--vitrin-canvas', canvasBg);
        }

        function applyScale() {
            var sw = parseFloat(scene.getAttribute('data-scene-w')) || 0;
            var sh = parseFloat(scene.getAttribute('data-scene-h')) || 0;
            var w = stage.clientWidth;
            var h = stage.clientHeight;
            if (w <= 0 || h <= 0 || sw <= 0 || sh <= 0) return;
            var scale = Math.min(w / sw, h / sh) * 0.9;
            scene.style.setProperty('--vitrin-scale', scale.toFixed(4));
        }

        applyScale();
        if (typeof ResizeObserver === 'function') {
            new ResizeObserver(applyScale).observe(stage);
        }

        var restTimer = 0;
        var isHovered = false;
        var isFocused = false;

        function startModules() {
            vitrinRegistry.forEach(function (entry) {
                if (entry.running) return;
                entry.running = true;
                if (typeof entry.start === 'function') entry.start(scene);
            });
        }

        function stopModules() {
            vitrinRegistry.forEach(function (entry) {
                if (!entry.running) return;
                entry.running = false;
                if (typeof entry.stop === 'function') entry.stop(scene);
            });
        }

        function rest() {
            clearTimeout(restTimer);
            restTimer = 0;
            vitrinRestState = true;
            stage.classList.add('is-resting');
            stopModules();
        }

        function resume() {
            if (vitrinReducedMq.matches || document.hidden) {
                rest();
                return;
            }
            clearTimeout(restTimer);
            restTimer = 0;
            vitrinRestState = false;
            stage.classList.remove('is-resting');
            startModules();
        }

        if (vitrinReducedMq.matches || document.hidden) {
            rest();
        } else {
            resume();
            restTimer = window.setTimeout(function () {
                if (!isHovered && !isFocused) rest();
            }, 6000);
        }

        card.addEventListener('pointerenter', function () {
            isHovered = true;
            resume();
        });

        card.addEventListener('pointerleave', function () {
            isHovered = false;
            if (!isFocused) rest();
        });

        card.addEventListener('focusin', function () {
            isFocused = true;
            resume();
        });

        card.addEventListener('focusout', function (e) {
            if (e.relatedTarget && card.contains(e.relatedTarget)) return;
            isFocused = false;
            if (!isHovered) rest();
        });

        document.addEventListener('visibilitychange', function () {
            if (document.hidden) {
                isHovered = false;
                isFocused = false;
                rest();
            }
        });

        if (typeof vitrinReducedMq.addEventListener === 'function') {
            vitrinReducedMq.addEventListener('change', function () {
                if (vitrinReducedMq.matches) {
                    rest();
                } else if (!isHovered && !isFocused) {
                    rest();
                } else {
                    resume();
                }
            });
        }
    }

    /* Categories open drawer spring/breathing rAF registered under Motion Policy */
    (function registerCategoriesVitrin() {
        var rafId = 0;
        var idleTime = 0;
        var lastTs = 0;

        window.adminVitrin.register(
            function start(scene) {
                if (!scene || !scene.classList.contains('vitrin-categories')) return;
                var frontGroup = scene.querySelector('.drawer-front-group');
                var leftWall = scene.querySelector('.drawer-left-wall');
                var rightWall = scene.querySelector('.drawer-right-wall');
                var groundShadow = scene.querySelector('.ground-shadow');
                if (!frontGroup || !leftWall || !rightWall) return;

                lastTs = performance.now();
                function frame(now) {
                    var dt = Math.min((now - lastTs) / 1000, 0.05);
                    lastTs = now;
                    idleTime += dt;

                    var breath = Math.sin(idleTime * 1.45) * 0.055;
                    var effectiveT = Math.max(0, 1 + breath);
                    var dx = 20 * effectiveT;
                    var dy = 22 + 52 * effectiveT;

                    frontGroup.setAttribute('transform', 'translate(' + dx.toFixed(2) + ', ' + dy.toFixed(2) + ')');
                    leftWall.setAttribute('points', '0,24 0,106 ' + dx.toFixed(2) + ',' + (dy + 84).toFixed(2) + ' ' + dx.toFixed(2) + ',' + (dy + 8).toFixed(2));
                    rightWall.setAttribute('points', '128,24 128,106 ' + (128 + dx).toFixed(2) + ',' + (dy + 84).toFixed(2) + ' ' + (128 + dx).toFixed(2) + ',' + (dy + 8).toFixed(2));
                    if (groundShadow) {
                        var sx = 0.96 + 0.04 * effectiveT;
                        var sy = 0.94 + 0.06 * effectiveT;
                        groundShadow.style.transform = 'scale(' + sx.toFixed(3) + ', ' + sy.toFixed(3) + ')';
                    }
                    rafId = window.requestAnimationFrame(frame);
                }
                rafId = window.requestAnimationFrame(frame);
            },
            function stop() {
                if (rafId) {
                    window.cancelAnimationFrame(rafId);
                    rafId = 0;
                }
            }
        );
    })();

    /* Slider auto-rotation registered under Motion Policy */
    (function registerSliderVitrin() {
        var timerId = 0;

        window.adminVitrin.register(
            function start(scene) {
                if (!scene || !scene.classList.contains('vitrin-slider')) return;
                var track = scene.querySelector('.slider-track');
                var slides = scene.querySelectorAll('.slide');
                var dots = scene.querySelectorAll('.dot-btn');
                if (!track || slides.length <= 1) return;

                var count = slides.length;
                var current = parseInt(track.getAttribute('data-slide-index') || '0', 10);
                if (isNaN(current) || current < 0 || current >= count) current = 0;

                timerId = window.setInterval(function () {
                    current = (current + 1) % count;
                    track.setAttribute('data-slide-index', String(current));
                    track.style.transform = 'translateX(-' + (current * 168) + 'px)';
                    dots.forEach(function (dot, i) {
                        dot.classList.toggle('active', i === current);
                    });
                }, 3800);
            },
            function stop() {
                if (timerId) {
                    window.clearInterval(timerId);
                    timerId = 0;
                }
            }
        );
    })();
})();
