/* Real-time notifications: SignalR connection + bell dropdown. */
(function () {
  var S = window.StudySpace;
  var list = document.getElementById('bellList');
  if (!window.signalR || !list) return;

  var badge = document.getElementById('bellBadge');
  var empty = document.getElementById('bellEmpty');
  var clearBtn = document.getElementById('bellClear');
  var count = list.children.length;

  function refresh() {
    badge.textContent = count;
    badge.classList.toggle('d-none', count === 0);
    empty.classList.toggle('d-none', count !== 0);
  }

  function iconFor(type) {
    return type === 'success' ? 'bi-check-circle-fill' : type === 'warning' ? 'bi-exclamation-triangle-fill' : 'bi-info-circle-fill';
  }

  function add(n) {
    var time = new Date(n.createdAt).toLocaleTimeString([], { hour: 'numeric', minute: '2-digit' });
    list.insertAdjacentHTML('afterbegin',
      '<li class="notif-item notif-' + S.esc(n.type) + '"><i class="bi ' + iconFor(n.type) + ' notif-icon"></i><div>' +
      '<div class="fw-semibold small">' + S.esc(n.title) + '</div>' +
      '<div class="small text-muted">' + S.esc(n.message) + '</div>' +
      '<div class="notif-time">' + S.esc(time) + '</div></div></li>');
    while (list.children.length > 10) list.removeChild(list.lastChild);
    count = list.children.length;
    refresh();
    S.toast(n.title + ': ' + n.message, n.type === 'warning' ? 'warning' : n.type === 'success' ? 'success' : 'info');
  }

  var connection = new signalR.HubConnectionBuilder()
    .withUrl(S.url('hubs/notifications'))
    .withAutomaticReconnect()
    .build();

  connection.on('ReceiveNotification', add);
  connection.start().catch(function (err) { console.warn('Live notifications are unavailable:', err); });

  clearBtn.addEventListener('click', async function () {
    try {
      await S.api(S.url('Notifications/Clear'), { method: 'POST' });
      list.innerHTML = '';
      count = 0;
      refresh();
    } catch (e) {
      S.toast(e.message, 'danger');
    }
  });

  refresh();
})();
