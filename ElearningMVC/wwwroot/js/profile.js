(function () {
    'use strict';

    var MAX_BYTES = 5 * 1024 * 1024;
    var ALLOWED = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'];

    function lockOnSubmit(form, button, busyText) {
        if (!form || !button) return;
        var label = button.querySelector('span') || button;
        var original = label.textContent;
        form.addEventListener('submit', function (e) {
            // Let client-side validation run first; only lock the button when the form really goes out.
            setTimeout(function () {
                if (e.defaultPrevented) return;
                button.disabled = true;
                label.textContent = busyText;
            }, 0);
        });
        window.addEventListener('pageshow', function () {
            button.disabled = false;
            label.textContent = original;
        });
    }

    // ---- profile picture preview ----
    var fileInput = document.getElementById('ImageFile');
    var preview = document.getElementById('profilePreview');
    var placeholder = document.getElementById('profilePlaceholder');
    var removeBox = document.getElementById('RemoveImage');
    var imageError = document.getElementById('imageError');
    var originalSrc = preview ? preview.getAttribute('src') : null;
    var objectUrl = null;

    function renderAvatar() {
        if (!preview || !placeholder) return;
        var src = null;
        if (!(removeBox && removeBox.checked)) {
            src = objectUrl || originalSrc;
        }
        if (src) {
            preview.src = src;
            preview.classList.remove('d-none');
            placeholder.classList.add('d-none');
        } else {
            preview.classList.add('d-none');
            placeholder.classList.remove('d-none');
        }
    }

    function showImageError(message) {
        if (!imageError) return;
        imageError.textContent = message;
        imageError.classList.toggle('d-none', !message);
    }

    if (fileInput) {
        fileInput.addEventListener('change', function () {
            var file = fileInput.files && fileInput.files[0];
            if (objectUrl) {
                URL.revokeObjectURL(objectUrl);
                objectUrl = null;
            }
            showImageError('');
            if (!file) {
                renderAvatar();
                return;
            }
            if (ALLOWED.indexOf(file.type) === -1) {
                fileInput.value = '';
                showImageError('Yalnız JPG, PNG, GIF və ya WEBP şəkli seçin.');
                renderAvatar();
                return;
            }
            if (file.size > MAX_BYTES) {
                fileInput.value = '';
                showImageError('Şəkil 5 MB-dan böyük ola bilməz.');
                renderAvatar();
                return;
            }
            // A new picture replaces the old one, so "delete current" no longer applies.
            if (removeBox) removeBox.checked = false;
            objectUrl = URL.createObjectURL(file);
            renderAvatar();
        });
    }

    if (removeBox) {
        removeBox.addEventListener('change', function () {
            if (removeBox.checked && fileInput) {
                fileInput.value = '';
                if (objectUrl) {
                    URL.revokeObjectURL(objectUrl);
                    objectUrl = null;
                }
                showImageError('');
            }
            renderAvatar();
        });
    }

    // ---- job title only for people who work ----
    var jobBlock = document.getElementById('jobTitleBlock');
    document.querySelectorAll('input[name="Occupation"]').forEach(function (radio) {
        radio.addEventListener('change', function () {
            if (jobBlock && radio.checked) {
                jobBlock.classList.toggle('d-none', radio.value !== '2');
            }
        });
    });

    lockOnSubmit(document.getElementById('profileForm'), document.getElementById('profileSave'), 'Saxlanılır…');

    // ---- request panel ----
    var reqToggle = document.getElementById('reqToggle');
    var reqPanel = document.getElementById('reqPanel');
    if (reqToggle && reqPanel) {
        var customBlock = document.getElementById('customSubjectBlock');
        var customInput = document.getElementById('CustomSubject');

        reqToggle.addEventListener('click', function () {
            var open = reqPanel.classList.contains('d-none');
            reqPanel.classList.toggle('d-none', !open);
            reqToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
            reqToggle.textContent = open ? 'Bağla' : 'Müraciət et';
        });

        reqPanel.querySelectorAll('input[name="Topic"]').forEach(function (radio) {
            radio.addEventListener('change', function () {
                if (!radio.checked) return;
                var own = radio.value === '__other';
                customBlock.classList.toggle('d-none', !own);
                if (customInput) {
                    customInput.required = own;
                    if (own) customInput.focus();
                }
            });
        });
        if (customInput && customBlock && !customBlock.classList.contains('d-none')) customInput.required = true;

        // After a failed send the panel is rendered open: bring it into view.
        if (!reqPanel.classList.contains('d-none')) reqPanel.scrollIntoView({ block: 'center' });

        lockOnSubmit(reqPanel, document.getElementById('reqSave'), 'Göndərilir…');
    }

    // ---- password panel ----
    var toggle = document.getElementById('pwToggle');
    var panel = document.getElementById('pwPanel');
    if (!toggle || !panel) return;

    var current = document.getElementById('CurrentPassword');
    var next = document.getElementById('NewPassword');
    var confirm = document.getElementById('ConfirmPassword');
    var showBox = document.getElementById('pwShow');
    var meter = document.getElementById('pwMeter');
    var meterLabel = document.getElementById('pwStrength');
    var confirmError = document.getElementById('pwConfirmError');
    var inputs = panel.querySelectorAll('.pf-pw-input');

    toggle.addEventListener('click', function () {
        var open = panel.classList.contains('d-none');
        panel.classList.toggle('d-none', !open);
        toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
        toggle.textContent = open ? 'Bağla' : 'Şifrəni dəyiş';
        if (open && current) current.focus();
    });

    if (showBox) {
        showBox.addEventListener('change', function () {
            inputs.forEach(function (input) {
                input.type = showBox.checked ? 'text' : 'password';
            });
        });
    }

    var labels = ['', 'Zəif', 'Orta', 'Yaxşı', 'Güclü'];
    var colors = ['#CBD0E0', '#B42318', '#B54708', '#067647', '#067647'];

    function strength(value) {
        if (!value) return 0;
        var score = 0;
        if (value.length >= 8) score++;
        if (/[a-z]/.test(value) && /[A-Z]/.test(value)) score++;
        if (/\d/.test(value)) score++;
        if (/[^A-Za-z0-9]/.test(value)) score++;
        return Math.max(score, 1);
    }

    function mismatch() {
        return confirm.value.length > 0 && confirm.value !== next.value;
    }

    function refresh() {
        var score = strength(next.value);
        meter.style.width = (score * 25) + '%';
        meter.style.backgroundColor = colors[score];
        meterLabel.textContent = labels[score];
        confirmError.textContent = mismatch() ? 'Şifrələr eyni deyil.' : '';
    }

    next.addEventListener('input', refresh);
    confirm.addEventListener('input', refresh);

    panel.addEventListener('submit', function (e) {
        if (mismatch()) {
            e.preventDefault();
            refresh();
            confirm.focus();
        }
    });

    lockOnSubmit(panel, document.getElementById('pwSave'), 'Yenilənir…');
})();