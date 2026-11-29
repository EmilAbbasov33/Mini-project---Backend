/* Üstünlüklər: kartı seçib redaktə etmək, sürüşdürərək sıralamaq, əlavə etmək və silmək.
   Dəyişikliklər səhifədə saxlanılır və "Dəyişiklikləri saxla" ilə bir dəfəyə göndərilir. */
(function () {
    'use strict';

    var form = document.getElementById('featureBoard');
    var dataEl = document.getElementById('featureBoardData');
    if (!form || !dataEl) return;

    var data = JSON.parse(dataEl.textContent);
    var icons = data.icons || [];
    var MAX_BLOCKS = data.max || 12;
    var SITE_COLUMNS = 4;
    var ORDINALS = { 1: 'ci', 2: 'ci', 3: 'cü', 4: 'cü', 5: 'ci', 6: 'cı', 7: 'ci', 8: 'ci', 9: 'cu', 10: 'cu', 11: 'ci', 12: 'ci' };

    function $(id) { return document.getElementById(id); }
    var boardSection = $('featBoard');
    var grid = $('featGrid');
    var countEl = $('featCount');
    var warnEl = $('featWarn');
    var editor = $('featEditor');
    var emptyEl = $('featEmpty');
    var heading = $('featHeading');
    var leftBtn = $('featLeft');
    var rightBtn = $('featRight');
    var activeIn = $('featActive');
    var activeText = $('featActiveText');
    var titleIn = $('featTitle');
    var textIn = $('featText');
    var titleCount = $('featTitleCount');
    var textCount = $('featTextCount');
    var titleErr = $('featTitleErr');
    var textErr = $('featTextErr');
    var iconErr = $('featIconErr');
    var iconName = $('featIconName');
    var iconSearch = $('featIconSearch');
    var iconGrid = $('featIcons');
    var iconEmpty = $('featIconEmpty');
    var deleteBtn = $('featDelete');
    var gate = $('featDeleteGate');

    var nextKey = 0;
    var blocks = (data.cards || []).map(function (c) {
        var b = { key: ++nextKey, id: c.id, iconId: c.iconId, title: c.title, text: c.text, active: c.active };
        b.saved = signature(b);
        return b;
    });
    var removed = [];
    var selectedKey = blocks.length ? blocks[0].key : 0;
    var attempted = false;
    var dirty = false;
    var dragKey = 0;
    var tiles = {};

    function signature(b) { return [b.iconId, b.title, b.text, b.active].join('\u0001'); }
    function isUnsaved(b) { return b.id === 0 || signature(b) !== b.saved; }
    function indexOfKey(key) {
        for (var i = 0; i < blocks.length; i++) if (blocks[i].key === key) return i;
        return -1;
    }
    function selectedBlock() { var i = indexOfKey(selectedKey); return i >= 0 ? blocks[i] : null; }
    function iconOf(b) {
        for (var i = 0; i < icons.length; i++) if (icons[i].id === b.iconId) return icons[i];
        return null;
    }
    function ordinal(n) { return n + '-' + (ORDINALS[n] || 'ci'); }
    function el(tag, className, text) {
        var n = document.createElement(tag);
        if (className) n.className = className;
        if (text != null) n.textContent = text;
        return n;
    }
    function errorsOf(b) {
        var e = {};
        if (!b.iconId) e.icon = 'İkon seçin.';
        if (!b.title.trim()) e.title = 'Başlıq mütləqdir.';
        if (!b.text.trim()) e.text = 'Mətn mütləqdir.';
        return e;
    }
    function hasErrors(e) { return !!(e.icon || e.title || e.text); }

    // Tells the shared save bar (admin.js) that something changed and arms the leave-page warning.
    function touch() {
        dirty = true;
        form.dispatchEvent(new Event('change', { bubbles: true }));
    }

    // ---- tiles

    function buildTile(b) {
        var li = el('li', 'feature-slot');
        li.draggable = true;
        li.dataset.key = b.key;

        var btn = el('button', 'feature-tile');
        btn.type = 'button';
        var dot = el('span', 'feature-tile-dot');
        dot.title = 'Saxlanmayıb';
        var chip = el('span', 'feature-tile-chip', 'Gizli');
        var iconWrap = el('span', 'feature-tile-iconwrap');
        var img = el('img', 'feature-tile-icon');
        img.alt = '';
        iconWrap.appendChild(img);
        var title = el('span', 'feature-tile-title');
        var text = el('span', 'feature-tile-text');
        btn.appendChild(dot);
        btn.appendChild(chip);
        btn.appendChild(iconWrap);
        btn.appendChild(title);
        btn.appendChild(text);
        li.appendChild(btn);

        btn.addEventListener('click', function () { select(b.key); });

        li.addEventListener('dragstart', function (e) {
            dragKey = b.key;
            li.classList.add('is-dragging');
            e.dataTransfer.effectAllowed = 'move';
            e.dataTransfer.setData('text/plain', String(b.key));
        });
        li.addEventListener('dragend', function () {
            dragKey = 0;
            li.classList.remove('is-dragging');
            Array.prototype.forEach.call(grid.querySelectorAll('.is-drop'), function (n) { n.classList.remove('is-drop'); });
        });
        li.addEventListener('dragover', function (e) {
            if (!dragKey || dragKey === b.key) return;
            e.preventDefault();
            e.dataTransfer.dropEffect = 'move';
            li.classList.add('is-drop');
        });
        li.addEventListener('dragleave', function () { li.classList.remove('is-drop'); });
        li.addEventListener('drop', function (e) {
            e.preventDefault();
            var from = indexOfKey(dragKey);
            var to = indexOfKey(b.key);
            dragKey = 0;
            if (from >= 0 && to >= 0 && from !== to) move(from, to);
        });

        tiles[b.key] = { li: li, btn: btn, dot: dot, chip: chip, img: img, title: title, text: text };
        return li;
    }

    function refreshTile(b) {
        var t = tiles[b.key];
        if (!t) return;
        var icon = iconOf(b);
        if (icon) {
            t.img.src = icon.url;
            t.img.hidden = false;
        } else {
            t.img.removeAttribute('src');
            t.img.hidden = true;
        }
        var label = b.title.trim() || 'Başlıqsız';
        var on = b.key === selectedKey;
        t.title.textContent = label;
        t.text.textContent = b.text;
        t.btn.classList.toggle('is-selected', on);
        t.btn.classList.toggle('is-invalid', attempted && hasErrors(errorsOf(b)));
        t.btn.setAttribute('aria-pressed', on ? 'true' : 'false');
        t.btn.setAttribute('aria-label', ordinal(indexOfKey(b.key) + 1) + ' blok: ' + label + (b.active ? '' : ' (gizli)'));
        t.li.classList.toggle('is-hidden', !b.active);
        t.chip.hidden = b.active;
        t.dot.hidden = !isUnsaved(b);
    }

    function renderGrid() {
        var focused = document.activeElement && grid.contains(document.activeElement)
            ? document.activeElement.closest('li') : null;
        var focusKey = focused ? Number(focused.dataset.key) : 0;

        grid.textContent = '';
        tiles = {};
        blocks.forEach(function (b) {
            grid.appendChild(buildTile(b));
            refreshTile(b);
        });
        if (blocks.length < MAX_BLOCKS) grid.appendChild(buildAddTile());

        if (focusKey && tiles[focusKey]) tiles[focusKey].btn.focus();
        boardSection.hidden = !blocks.length;
        emptyEl.hidden = blocks.length > 0;
        updateSummary();
    }

    function buildAddTile() {
        var li = el('li', 'feature-slot');
        var btn = el('button', 'feature-add-tile');
        btn.type = 'button';
        btn.appendChild(el('span', 'feature-add-plus', '+'));
        btn.appendChild(document.createTextNode('Yeni blok'));
        btn.addEventListener('click', add);
        li.appendChild(btn);
        return li;
    }

    function updateSummary() {
        var active = blocks.filter(function (b) { return b.active; }).length;
        countEl.textContent = 'Saytdakı görünüş · ' + active + ' aktiv kart';
        warnEl.hidden = active <= SITE_COLUMNS;
    }

    // ---- editor

    function fillEditor() {
        var b = selectedBlock();
        editor.hidden = !b;
        if (!b) return;

        var idx = indexOfKey(b.key);
        heading.textContent = ordinal(idx + 1) + ' blok';
        titleIn.value = b.title;
        textIn.value = b.text;
        activeIn.checked = b.active;
        leftBtn.disabled = idx === 0;
        rightBtn.disabled = idx === blocks.length - 1;
        updateActiveText(b);
        updateCounters();
        renderIcons();
        showErrors();
    }

    function updateActiveText(b) { activeText.textContent = b.active ? 'Saytda göstərilir' : 'Gizlədilib'; }
    function updateCounters() {
        titleCount.textContent = titleIn.value.length + ' / ' + titleIn.maxLength;
        textCount.textContent = textIn.value.length + ' / ' + textIn.maxLength;
    }

    function showErrors() {
        var b = selectedBlock();
        var e = b && attempted ? errorsOf(b) : {};
        titleErr.textContent = e.title || '';
        textErr.textContent = e.text || '';
        iconErr.textContent = e.icon || '';
        titleIn.classList.toggle('input-validation-error', !!e.title);
        textIn.classList.toggle('input-validation-error', !!e.text);
    }

    function renderIcons() {
        var b = selectedBlock();
        if (!b) return;
        var refocus = document.activeElement && iconGrid.contains(document.activeElement);
        var q = iconSearch.value.trim().toLowerCase();
        var shown = icons.filter(function (i) { return !q || i.name.toLowerCase().indexOf(q) >= 0; });

        iconGrid.textContent = '';
        var selectedBtn = null;
        shown.forEach(function (icon) {
            var on = b.iconId === icon.id;
            var btn = el('button', 'feature-icon-btn' + (on ? ' is-selected' : ''));
            btn.type = 'button';
            btn.setAttribute('role', 'radio');
            btn.setAttribute('aria-checked', on ? 'true' : 'false');
            btn.title = icon.name;
            btn.setAttribute('aria-label', icon.name);
            var img = el('img');
            img.src = icon.url;
            img.alt = '';
            btn.appendChild(img);
            btn.addEventListener('click', function () {
                b.iconId = icon.id;
                refreshTile(b);
                renderIcons();
                showErrors();
                touch();
            });
            if (on) selectedBtn = btn;
            iconGrid.appendChild(btn);
        });

        var upload = el('a', 'btn-admin btn-line btn-admin-sm', '+ Yeni ikon yüklə');
        upload.href = data.iconsUrl;
        iconGrid.appendChild(upload);

        var current = iconOf(b);
        iconName.textContent = current ? '· ' + current.name : '';
        if (!icons.length) {
            iconEmpty.textContent = 'Kitabxanada hələ ikon yoxdur. “Yeni ikon yüklə” ilə şəkil əlavə edin.';
            iconEmpty.hidden = false;
        } else if (!shown.length) {
            iconEmpty.textContent = 'Bu adda ikon tapılmadı. “Yeni ikon yüklə” ilə özünüzünkünü əlavə edin.';
            iconEmpty.hidden = false;
        } else {
            iconEmpty.hidden = true;
        }
        if (refocus && selectedBtn) selectedBtn.focus();
    }

    // ---- actions

    function select(key) {
        selectedKey = key;
        renderGrid();
        fillEditor();
    }

    function move(from, to) {
        if (from < 0 || to < 0 || to >= blocks.length || from === to) return;
        var item = blocks.splice(from, 1)[0];
        blocks.splice(to, 0, item);
        renderGrid();
        fillEditor();
        touch();
    }

    function moveSelected(delta) {
        var idx = indexOfKey(selectedKey);
        move(idx, idx + delta);
    }

    function add() {
        if (blocks.length >= MAX_BLOCKS) return;
        var b = { key: ++nextKey, id: 0, iconId: null, title: 'Yeni blok', text: '', active: true, saved: '' };
        blocks.push(b);
        selectedKey = b.key;
        renderGrid();
        fillEditor();
        touch();
        titleIn.focus();
        titleIn.select();
    }

    function removeSelected() {
        var idx = indexOfKey(selectedKey);
        if (idx < 0) return;
        var gone = blocks.splice(idx, 1)[0];
        if (gone.id > 0) removed.push(gone.id);
        var next = blocks[Math.min(idx, blocks.length - 1)];
        selectedKey = next ? next.key : 0;
        renderGrid();
        fillEditor();
        touch();
    }

    leftBtn.addEventListener('click', function () { moveSelected(-1); });
    rightBtn.addEventListener('click', function () { moveSelected(1); });
    $('featAddFirst').addEventListener('click', add);

    titleIn.addEventListener('input', function () {
        var b = selectedBlock();
        if (!b) return;
        b.title = titleIn.value;
        refreshTile(b);
        updateCounters();
        showErrors();
        touch();
    });
    textIn.addEventListener('input', function () {
        var b = selectedBlock();
        if (!b) return;
        b.text = textIn.value;
        refreshTile(b);
        updateCounters();
        showErrors();
        touch();
    });
    activeIn.addEventListener('change', function () {
        var b = selectedBlock();
        if (!b) return;
        b.active = activeIn.checked;
        refreshTile(b);
        updateActiveText(b);
        updateSummary();
        touch();
    });
    iconSearch.addEventListener('input', renderIcons);
    iconSearch.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') e.preventDefault();
    });

    // Deleting asks for confirmation through the shared confirm modal (admin.js), which listens for
    // submit on any form[data-confirm]. The first submit opens the modal; once the admin accepts, the
    // modal re-submits with data-confirmed="true" and this listener (which runs first) removes the block.
    deleteBtn.addEventListener('click', function () {
        var b = selectedBlock();
        if (!b) return;
        gate.setAttribute('data-confirm-title', '“' + (b.title.trim() || 'Başlıqsız') + '” silinsin?');
        gate.requestSubmit();
    });
    gate.addEventListener('submit', function (e) {
        if (gate.dataset.confirmed !== 'true') return;
        e.preventDefault();
        removeSelected();
    });

    // ---- save

    function addField(name, value) {
        var input = document.createElement('input');
        input.type = 'hidden';
        input.name = name;
        input.value = value;
        input.setAttribute('data-gen', '');
        form.appendChild(input);
    }

    form.addEventListener('submit', function (e) {
        attempted = true;
        var firstBad = null;
        blocks.forEach(function (b) {
            if (!firstBad && hasErrors(errorsOf(b))) firstBad = b;
        });

        if (firstBad) {
            e.preventDefault();
            // admin.js starts the save-button spinner on every submit; stop it again.
            setTimeout(function () {
                var btn = form.querySelector('[data-savebar-submit]');
                if (btn) btn.classList.remove('is-submitting');
            }, 0);
            selectedKey = firstBad.key;
            renderGrid();
            fillEditor();
            var e1 = errorsOf(firstBad);
            if (e1.title) titleIn.focus();
            else if (e1.text) textIn.focus();
            editor.scrollIntoView({ block: 'nearest' });
            return;
        }

        Array.prototype.forEach.call(form.querySelectorAll('input[data-gen]'), function (n) { n.remove(); });
        blocks.forEach(function (b, i) {
            addField('Cards[' + i + '].Id', b.id);
            addField('Cards[' + i + '].FeatureIconId', b.iconId);
            addField('Cards[' + i + '].Title', b.title.trim());
            addField('Cards[' + i + '].Text', b.text.trim());
            addField('Cards[' + i + '].IsActive', b.active ? 'true' : 'false');
        });
        removed.forEach(function (id) { addField('DeletedIds', id); });
        dirty = false;
    });

    window.addEventListener('beforeunload', function (e) {
        if (!dirty) return;
        e.preventDefault();
        e.returnValue = '';
    });

    renderGrid();
    fillEditor();
})();