/* Notes page: fetch() based CRUD + search + category filter. */
(function () {
  var S = window.StudySpace;
  var $ = function (id) { return document.getElementById(id); };
  var grid = $('noteGrid');
  if (!grid) return;

  var modalEl = $('noteModal');
  var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
  var notes = [];

  function hash(str) {
    var h = 0;
    for (var i = 0; i < (str || '').length; i++) h = (h * 31 + str.charCodeAt(i)) % 5;
    return h;
  }

  function hasFilters() { return $('nSearch').value.trim() || $('nCategory').value; }

  async function load() {
    var q = new URLSearchParams({ search: $('nSearch').value.trim(), category: $('nCategory').value }).toString();
    try {
      var data = await S.api(S.url('Notes/List?' + q));
      notes = data.notes;
      renderCategories(data.categories);
      render();
    } catch (e) {
      S.toast(e.message, 'danger');
    }
  }

  function renderCategories(cats) {
    var sel = $('nCategory'), current = sel.value;
    sel.innerHTML = '<option value="">All categories</option>' +
      cats.map(function (c) { return '<option value="' + S.esc(c) + '">' + S.esc(c) + '</option>'; }).join('');
    sel.value = cats.indexOf(current) >= 0 ? current : '';
    $('categoryList').innerHTML = cats.map(function (c) { return '<option value="' + S.esc(c) + '">'; }).join('');
  }

  function card(n) {
    var preview = (n.content || '').trim();
    if (preview.length > 180) preview = preview.substring(0, 180) + '…';
    return '' +
      '<div class="col-12 col-md-6 col-xl-4">' +
        '<div class="note-card note-c' + hash(n.category) + '" data-id="' + n.id + '">' +
          '<h3>' + S.esc(n.title) + '</h3>' +
          '<p>' + (preview ? S.esc(preview) : '<em>No content</em>') + '</p>' +
          '<div class="note-foot">' +
            '<span>' + (n.category ? '<span class="pill pill-subject"><i class="bi bi-tag"></i> ' + S.esc(n.category) + '</span> ' : '') +
              S.fmtDate(n.updatedAt) + '</span>' +
            '<button class="btn-icon danger" data-action="delete" title="Delete"><i class="bi bi-trash3"></i></button>' +
          '</div>' +
        '</div>' +
      '</div>';
  }

  function render() {
    if (!notes.length) {
      grid.innerHTML = '<div class="col-12"><div class="card-soft empty-state"><i class="bi bi-journal-text"></i>' +
        (hasFilters() ? '<div class="fw-semibold">No notes match your search</div>'
                      : '<div class="fw-semibold">No notes yet</div><div>Click “New note” to write your first one.</div>') +
        '</div></div>';
      return;
    }
    grid.innerHTML = notes.map(card).join('');
  }

  function openModal(note) {
    $('noteError').classList.add('d-none');
    $('noteModalTitle').textContent = note ? 'Edit note' : 'New note';
    $('noteId').value = note ? note.id : 0;
    $('noteTitle').value = note ? note.title : '';
    $('noteCategory').value = note && note.category ? note.category : '';
    $('noteContent').value = note && note.content ? note.content : '';
    modal.show();
  }

  function showError(msg) {
    var el = $('noteError');
    el.textContent = msg;
    el.classList.remove('d-none');
  }

  $('noteForm').addEventListener('submit', async function (e) {
    e.preventDefault();
    var title = $('noteTitle').value.trim();
    if (!title) { showError('Please enter a title.'); return; }

    var btn = $('noteSave');
    btn.disabled = true;
    try {
      await S.api(S.url('Notes/Save'), {
        method: 'POST',
        body: {
          id: parseInt($('noteId').value, 10) || 0,
          title: title,
          category: $('noteCategory').value,
          content: $('noteContent').value
        }
      });
      modal.hide();
      S.toast('Note saved.');
      await load();
    } catch (err) {
      showError(err.message);
    } finally {
      btn.disabled = false;
    }
  });

  grid.addEventListener('click', async function (e) {
    var cardEl = e.target.closest('.note-card');
    if (!cardEl) return;
    var id = parseInt(cardEl.dataset.id, 10);
    var note = notes.find(function (n) { return n.id === id; });
    if (!note) return;

    if (e.target.closest('[data-action="delete"]')) {
      if (!confirm('Delete “' + note.title + '”? This cannot be undone.')) return;
      try {
        await S.api(S.url('Notes/Delete?id=' + id), { method: 'POST' });
        S.toast('Note deleted.');
        await load();
      } catch (err) {
        S.toast(err.message, 'danger');
      }
      return;
    }
    openModal(note);
  });

  $('nSearch').addEventListener('input', S.debounce(load, 300));
  $('nCategory').addEventListener('change', load);
  $('btnNewNote').addEventListener('click', function () { openModal(null); });
  modalEl.addEventListener('shown.bs.modal', function () { $('noteTitle').focus(); });

  load().then(function () {
    if (new URLSearchParams(window.location.search).get('new') === '1') openModal(null);
  });
})();
