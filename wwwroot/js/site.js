/* StudySpace shared helpers: fetch wrapper (adds the anti-forgery token), toasts, escaping. */
window.StudySpace = (function () {
  function url(path) { return (window.APP_BASE || '/') + path; }

  function token() {
    var el = document.querySelector('input[name="__RequestVerificationToken"]');
    return el ? el.value : '';
  }

  async function api(path, options) {
    var opts = Object.assign({ method: 'GET', headers: {}, credentials: 'same-origin' }, options || {});
    opts.headers = Object.assign({ 'X-Requested-With': 'XMLHttpRequest' }, opts.headers || {});
    if (opts.method !== 'GET') opts.headers['RequestVerificationToken'] = token();
    if (opts.body && typeof opts.body !== 'string') {
      opts.headers['Content-Type'] = 'application/json';
      opts.body = JSON.stringify(opts.body);
    }

    var res = await fetch(path, opts);
    if (res.status === 401) {
      window.location.href = url('Account/Login');
      throw new Error('Your session has expired. Please log in again.');
    }

    var data = null;
    try { data = await res.json(); } catch (e) { /* no JSON body */ }

    if (!res.ok) {
      var msg = data && data.errors ? data.errors.join(' ') : 'Something went wrong. Please try again.';
      throw new Error(msg);
    }
    return data;
  }

  function toast(message, type) {
    type = type || 'success';
    var host = document.getElementById('toastHost');
    if (!host) return;
    var el = document.createElement('div');
    el.className = 'toast align-items-center text-bg-' + type + ' border-0';
    el.setAttribute('role', 'alert');
    el.innerHTML = '<div class="d-flex"><div class="toast-body">' + esc(message) +
      '</div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button></div>';
    host.appendChild(el);
    var t = new bootstrap.Toast(el, { delay: 3500 });
    el.addEventListener('hidden.bs.toast', function () { el.remove(); });
    t.show();
  }

  function esc(value) {
    return String(value == null ? '' : value).replace(/[&<>"']/g, function (c) {
      return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
    });
  }

  function debounce(fn, ms) {
    var timer;
    return function () {
      var args = arguments, self = this;
      clearTimeout(timer);
      timer = setTimeout(function () { fn.apply(self, args); }, ms || 300);
    };
  }

  function fmtDate(iso) {
    if (!iso) return '';
    return new Date(iso).toLocaleDateString(undefined, { day: 'numeric', month: 'short', year: 'numeric' });
  }

  function fmtMinutes(m) {
    if (m < 60) return m + 'm';
    var h = Math.floor(m / 60), r = m % 60;
    return r === 0 ? h + 'h' : h + 'h ' + r + 'm';
  }

  return { url: url, api: api, toast: toast, esc: esc, debounce: debounce, fmtDate: fmtDate, fmtMinutes: fmtMinutes };
})();
