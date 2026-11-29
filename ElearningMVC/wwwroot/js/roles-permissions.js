/* Rollar və icazələr cədvəli: "baxmaq" hər sətirdə qalan icazələrin şərtidir, "Hamısı" açarı sətri bir dəfəyə dəyişir. */
(function () {
    'use strict';

    var form = document.getElementById('permForm');
    var table = document.getElementById('permTable');
    if (!form || !table) return;

    var counter = document.getElementById('permGranted');
    var sections = {};

    Array.prototype.forEach.call(table.querySelectorAll('input[data-section]'), function (input) {
        var id = input.getAttribute('data-section');
        var s = sections[id] || (sections[id] = { view: null, boxes: [], all: null });
        if (input.getAttribute('data-kind') === 'view') s.view = input;
        s.boxes.push(input);
    });
    Array.prototype.forEach.call(table.querySelectorAll('input[data-all]'), function (input) {
        var s = sections[input.getAttribute('data-all')];
        if (s) s.all = input;
    });

    function syncAll(s) {
        if (s.all) s.all.checked = s.boxes.every(function (b) { return b.checked; });
    }

    function syncCount() {
        if (counter) counter.textContent = table.querySelectorAll('input[data-section]:checked').length;
    }

    Object.keys(sections).forEach(function (id) {
        var s = sections[id];

        s.boxes.forEach(function (box) {
            box.addEventListener('change', function () {
                if (box === s.view) {
                    // Without "view" nothing else in the row can stay on.
                    if (!box.checked) s.boxes.forEach(function (b) { b.checked = false; });
                } else if (box.checked && s.view) {
                    s.view.checked = true;
                }
                syncAll(s);
                syncCount();
            });
        });

        if (s.all) {
            s.all.addEventListener('change', function () {
                s.boxes.forEach(function (b) { b.checked = s.all.checked; });
                syncCount();
            });
        }

        syncAll(s);
    });
    syncCount();

    // Warn before leaving the page (for example by picking another role) with unsaved changes.
    var dirty = false;
    form.addEventListener('change', function (e) {
        if (e.target && e.target.matches('input[data-section], input[data-all]')) dirty = true;
    });
    form.addEventListener('submit', function () { dirty = false; });
    window.addEventListener('beforeunload', function (e) {
        if (!dirty) return;
        e.preventDefault();
        e.returnValue = '';
    });
})();