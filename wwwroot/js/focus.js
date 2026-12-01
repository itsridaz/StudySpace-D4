/* Pomodoro timer. Uses the clock (Date.now) so it stays accurate even if the tab is throttled. */
(function () {
  var S = window.StudySpace;
  var $ = function (id) { return document.getElementById(id); };
  var card = $('timerCard');
  if (!card) return;

  var MODES = {
    focus: { label: 'Focus', minutes: 25 },
    short: { label: 'Short break', minutes: 5 },
    long: { label: 'Long break', minutes: 15 }
  };
  var CIRC = 2 * Math.PI * 90;
  var goal = parseInt(card.dataset.goal, 10) || 120;
  var baseTitle = document.title;

  var mode = 'focus', total = MODES.focus.minutes * 60, remaining = total;
  var running = false, endAt = 0, timer = null;

  var display = $('timerDisplay'), ring = $('timerRing'), label = $('timerLabel');
  var btnStart = $('btnStart'), btnReset = $('btnReset'), taskSel = $('focusTask'), wrap = $('timerWrap');
  ring.style.strokeDasharray = CIRC;

  function fmt(s) {
    var m = Math.floor(s / 60), r = s % 60;
    return String(m).padStart(2, '0') + ':' + String(r).padStart(2, '0');
  }

  function paint() {
    display.textContent = fmt(remaining);
    ring.style.strokeDashoffset = CIRC * (1 - remaining / total);
    document.title = running ? fmt(remaining) + ' · ' + MODES[mode].label + ' - StudySpace' : baseTitle;
  }

  function updateButtons() {
    if (running) {
      btnStart.innerHTML = '<i class="bi bi-pause-fill me-1"></i>Pause';
    } else if (remaining < total) {
      btnStart.innerHTML = '<i class="bi bi-play-fill me-1"></i>Resume';
    } else {
      btnStart.innerHTML = '<i class="bi bi-play-fill me-1"></i>Start';
    }
    label.textContent = MODES[mode].label + (running ? ' – in progress' : '');
    wrap.classList.toggle('break', mode !== 'focus');
    taskSel.disabled = running;
    document.querySelectorAll('.mode-tab').forEach(function (b) { b.classList.toggle('active', b.dataset.mode === mode); });
  }

  function tick() {
    remaining = Math.max(0, Math.ceil((endAt - Date.now()) / 1000));
    paint();
    if (remaining <= 0) finish();
  }

  function start() {
    if (remaining <= 0) remaining = total;
    running = true;
    endAt = Date.now() + remaining * 1000;
    timer = setInterval(tick, 250);
    updateButtons(); paint();
  }

  function pause() {
    running = false;
    clearInterval(timer);
    remaining = Math.max(0, Math.ceil((endAt - Date.now()) / 1000));
    updateButtons(); paint();
  }

  function reset() {
    running = false;
    clearInterval(timer);
    remaining = total;
    updateButtons(); paint();
  }

  function setMode(m, force) {
    if (!force && (running || remaining < total) && !confirm('Switch mode? The current timer will be reset.')) return;
    running = false;
    clearInterval(timer);
    mode = m;
    total = MODES[m].minutes * 60;
    remaining = total;
    updateButtons(); paint();
  }

  function beep() {
    try {
      var Ctx = window.AudioContext || window.webkitAudioContext;
      var ctx = new Ctx(), osc = ctx.createOscillator(), gain = ctx.createGain();
      osc.connect(gain); gain.connect(ctx.destination);
      osc.frequency.value = 880;
      gain.gain.setValueAtTime(0.15, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.0001, ctx.currentTime + 0.8);
      osc.start(); osc.stop(ctx.currentTime + 0.8);
    } catch (e) { /* audio not available */ }
  }

  async function finish() {
    running = false;
    clearInterval(timer);
    remaining = 0;
    paint();
    beep();

    var next = 'focus';
    if (mode === 'focus') {
      try {
        var data = await S.api(S.url('Focus/Complete'), {
          method: 'POST',
          body: { durationMinutes: MODES.focus.minutes, taskId: taskSel.value ? parseInt(taskSel.value, 10) : null }
        });
        updateStats(data.stats);
        renderRecent(data.recent);
        next = data.stats.todaySessions % 4 === 0 ? 'long' : 'short';
      } catch (err) {
        S.toast('Session finished, but it could not be saved: ' + err.message, 'danger');
        next = 'short';
      }
    } else {
      S.toast('Break over – ready for the next focus session?', 'info');
    }
    setMode(next, true);
  }

  function updateStats(s) {
    $('statTodaySessions').textContent = s.todaySessions;
    $('statTodayMinutes').textContent = S.fmtMinutes(s.todayMinutes);
    $('statWeekMinutes').textContent = S.fmtMinutes(s.weekMinutes);
    $('statTotalSessions').textContent = s.totalSessions;
    var pct = Math.min(100, Math.round(100 * s.todayMinutes / goal));
    $('goalBar').style.width = pct + '%';
    $('goalText').textContent = s.todayMinutes + ' / ' + goal + ' min (' + pct + '%)';
  }

  function renderRecent(list) {
    var ul = $('recentSessions');
    if (!list.length) return;
    ul.innerHTML = list.map(function (s) {
      var when = new Date(s.completedAt).toLocaleString(undefined, { month: 'short', day: 'numeric', hour: 'numeric', minute: '2-digit' });
      return '<li><div><div class="mini-title">' + S.esc(s.taskTitle || 'General focus') + '</div>' +
             '<div class="mini-sub">' + S.esc(when) + '</div></div>' +
             '<span class="pill">' + s.durationMinutes + ' min</span></li>';
    }).join('');
  }

  btnStart.addEventListener('click', function () { running ? pause() : start(); });
  btnReset.addEventListener('click', reset);
  document.querySelectorAll('.mode-tab').forEach(function (b) {
    b.addEventListener('click', function () { if (b.dataset.mode !== mode) setMode(b.dataset.mode, false); });
  });
  window.addEventListener('beforeunload', function (e) { if (running) { e.preventDefault(); e.returnValue = ''; } });

  updateButtons(); paint();
})();
