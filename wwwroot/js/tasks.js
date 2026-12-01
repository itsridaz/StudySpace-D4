/* Tasks page: all create/read/update/delete operations use fetch() – no page reloads. */
(function () {
  var S = window.StudySpace;
  var $ = function (id) { return document.getElementById(id); };
  var listEl = $('taskList');
  if (!listEl) return;

  var modalEl = $('taskModal');
  var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
  var tasks = [];

  function filterQuery() {
    return new URLSearchParams({
      search: $('fSearch').value.trim(),
      status: $('fStatus').value,
      priority: $('fPriority').value,
      subject: $('fSubject').value,
      sort: $('fSort').value
    }).toString();
  }

  function hasFilters() {
    return $('fSearch').value.trim() || $('fStatus').value || $('fPriority').value || $('fSubject').value;
  }

  function isOverdue(t) {
    if (t.isCompleted || !t.dueDate) return false;
    var today = new Date(); today.setHours(0, 0, 0, 0);
    return new Date(t.dueDate) < today;
  }

  async function load() {
    listEl.classList.add('loading');
    try {
      var data = await S.api(S.url('Tasks/List?' + filterQuery()));
      tasks = data.tasks;
      renderStats(data.stats);
      renderSubjects(data.subjects);
      render();
    } catch (e) {
      S.toast(e.message, 'danger');
    } finally {
      listEl.classList.remove('loading');
    }
  }

  function renderStats(s) {
    $('sTotal').textContent = s.total;
    $('sPending').textContent = s.pending;
    $('sDone').textContent = s.completed;
    $('sOverdue').textContent = s.overdue;
  }

  function renderSubjects(subjects) {
    var sel = $('fSubject'), current = sel.value;
    sel.innerHTML = '<option value="">All subjects</option>' +
      subjects.map(function (s) { return '<option value="' + S.esc(s) + '">' + S.esc(s) + '</option>'; }).join('');
    sel.value = subjects.indexOf(current) >= 0 ? current : '';
    $('subjectList').innerHTML = subjects.map(function (s) { return '<option value="' + S.esc(s) + '">'; }).join('');
  }

  function row(t) {
    var overdue = isOverdue(t);
    return '' +
      '<div class="task-row ' + (t.isCompleted ? 'done' : '') + '" data-id="' + t.id + '">' +
        '<button class="check-btn" data-action="toggle" title="' + (t.isCompleted ? 'Mark as pending' : 'Mark as completed') + '">' +
          '<i class="bi ' + (t.isCompleted ? 'bi-check-circle-fill' : 'bi-circle') + '"></i></button>' +
        '<div class="task-body">' +
          '<div class="task-title">' + S.esc(t.title) + '</div>' +
          (t.description ? '<div class="task-desc">' + S.esc(t.description) + '</div>' : '') +
          '<div class="task-meta">' +
            '<span class="pill pill-' + S.esc(t.priority.toLowerCase()) + '"><i class="bi bi-flag-fill"></i> ' + S.esc(t.priority) + '</span>' +
            (t.subject ? '<span class="pill pill-subject"><i class="bi bi-bookmark"></i> ' + S.esc(t.subject) + '</span>' : '') +
            (t.dueDate ? '<span class="pill ' + (overdue ? 'pill-overdue' : 'pill-date') + '"><i class="bi bi-calendar-event"></i> ' +
                (overdue ? 'Overdue · ' : '') + S.fmtDate(t.dueDate) + '</span>' : '') +
          '</div>' +
        '</div>' +
        '<div class="task-actions">' +
          '<button class="btn-icon" data-action="edit" title="Edit"><i class="bi bi-pencil"></i></button>' +
          '<button class="btn-icon danger" data-action="delete" title="Delete"><i class="bi bi-trash3"></i></button>' +
        '</div>' +
      '</div>';
  }

  function render() {
    if (!tasks.length) {
      listEl.innerHTML = '<div class="empty-state"><i class="bi bi-clipboard-check"></i>' +
        (hasFilters() ? '<div class="fw-semibold">No tasks match your filters</div><div>Try changing or clearing them.</div>'
                      : '<div class="fw-semibold">No tasks yet</div><div>Click “New task” to add your first one.</div>') +
        '</div>';
      return;
    }
    listEl.innerHTML = tasks.map(row).join('');
  }

  function openModal(task) {
    $('taskError').classList.add('d-none');
    $('taskModalTitle').textContent = task ? 'Edit task' : 'New task';
    $('taskId').value = task ? task.id : 0;
    $('taskTitle').value = task ? task.title : '';
    $('taskDescription').value = task && task.description ? task.description : '';
    $('taskSubject').value = task && task.subject ? task.subject : '';
    $('taskPriority').value = task ? task.priority : 'Medium';
    $('taskDue').value = task && task.dueDate ? task.dueDate.substring(0, 10) : '';
    modal.show();
  }

  function showError(msg) {
    var el = $('taskError');
    el.textContent = msg;
    el.classList.remove('d-none');
  }

  $('taskForm').addEventListener('submit', async function (e) {
    e.preventDefault();
    var title = $('taskTitle').value.trim();
    if (!title) { showError('Please enter a title.'); return; }

    var btn = $('taskSave');
    btn.disabled = true;
    try {
      var due = $('taskDue').value;
      await S.api(S.url('Tasks/Save'), {
        method: 'POST',
        body: {
          id: parseInt($('taskId').value, 10) || 0,
          title: title,
          description: $('taskDescription').value,
          subject: $('taskSubject').value,
          priority: $('taskPriority').value,
          dueDate: due ? due + 'T00:00:00' : null
        }
      });
      modal.hide();
      S.toast('Task saved.');
      await load();
    } catch (err) {
      showError(err.message);
    } finally {
      btn.disabled = false;
    }
  });

  listEl.addEventListener('click', async function (e) {
    var btn = e.target.closest('[data-action]');
    if (!btn) return;
    var rowEl = btn.closest('.task-row');
    var id = parseInt(rowEl.dataset.id, 10);
    var task = tasks.find(function (t) { return t.id === id; });
    if (!task) return;

    try {
      if (btn.dataset.action === 'edit') {
        openModal(task);
      } else if (btn.dataset.action === 'toggle') {
        await S.api(S.url('Tasks/Toggle?id=' + id + '&completed=' + (!task.isCompleted)), { method: 'POST' });
        if (task.isCompleted) S.toast('Task marked as pending.'); // the 'completed' message arrives through SignalR
        await load();
      } else if (btn.dataset.action === 'delete') {
        if (!confirm('Delete “' + task.title + '”? This cannot be undone.')) return;
        await S.api(S.url('Tasks/Delete?id=' + id), { method: 'POST' });
        S.toast('Task deleted.');
        await load();
      }
    } catch (err) {
      S.toast(err.message, 'danger');
    }
  });

  var reload = S.debounce(load, 300);
  $('fSearch').addEventListener('input', reload);
  ['fStatus', 'fPriority', 'fSubject', 'fSort'].forEach(function (id) { $(id).addEventListener('change', load); });
  $('btnNewTask').addEventListener('click', function () { openModal(null); });
  $('btnClearFilters').addEventListener('click', function () {
    $('fSearch').value = ''; $('fStatus').value = ''; $('fPriority').value = ''; $('fSubject').value = '';
    load();
  });
  modalEl.addEventListener('shown.bs.modal', function () { $('taskTitle').focus(); });

  load().then(function () {
    if (new URLSearchParams(window.location.search).get('new') === '1') openModal(null);
  });
})();
