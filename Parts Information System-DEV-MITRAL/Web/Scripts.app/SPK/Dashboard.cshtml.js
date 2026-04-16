(function () {
    if (window.__SPK_DASH_INIT__) return;
    window.__SPK_DASH_INIT__ = true;

    /* ===================== state ===================== */
    var _task = [], _hist = [], _summary = null;
    var charts = { bar: null, donutAppr: null, donutApp: null };

    /* ===================== constants ===================== */
    // urutan bucket tampilan
    var BUCKETS = ['Waiting Approval', 'On Progress', 'Completed', 'Revised', 'Rejected', 'Draft'];
    // warna kategori
    var COLORS = {
        'Waiting Approval': '#f59e0b',
        'On Progress': '#6366f1',
        'Completed': '#22c55e',
        'Revised': '#a855f7',
        'Rejected': '#ef4444',
        'Draft': '#94a3b8'
    };

    /* ===================== utils ===================== */
    function escapeHtml(s) {
        return String(s || '').replace(/[&<>"']/g, function (m) {
            return ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]);
        });
    }

    // Map raw DB status -> display bucket (harus sama dengan controller MapDisplay)
    function normalizeDisplayStatus(raw) {
        if (!raw) return '-';
        var s = String(raw).trim();

        if (/^Draft$/i.test(s)) return 'Draft';
        if (/^Revised$/i.test(s)) return 'Revised';
        if (/^Rejected$/i.test(s)) return 'Rejected';

        if (/^Approval\s*3/i.test(s)) return 'Completed';
        if (/^Approval(\s+\d+)?$/i.test(s)) return 'On Progress'; // Approval, Approval 1/2
        if (/^Verified$/i.test(s)) return 'On Progress';

        if (/^Submitted$/i.test(s)) return 'Waiting Approval';
        if (/^Waiting Approval$/i.test(s)) return 'Waiting Approval';

        return s;
    }

    // Kelas pill berdasarkan raw/display status
    function pillClassFromStatus(status) {
        var s = String(status || '').toLowerCase().trim();
        if (s.indexOf('Completed') === 0 || s === 'completed') return 'completed';
        if (s.indexOf('approval') === 0 || s === 'on progress' || s === 'verified') return 'progress';
        if (s === 'submitted' || s === 'waiting approval' || s.indexOf('waiting') === 0) return 'waiting';
        if (s === 'revised') return 'revise';
        if (s === 'rejected' || s.indexOf('reject') === 0) return 'reject';
        if (s === 'draft') return 'draft';
        return 'neutral';
    }

    /* ===================== list renderer ===================== */
    function itemHtml(x) {
        // Prefer teks mapping dari server; fallback normalizer dari StatusRaw
        var text = x.Status || normalizeDisplayStatus(x.StatusRaw || x.Status);
        var css = (x.StatusCss && String(x.StatusCss)) || pillClassFromStatus(x.StatusRaw || x.Status);

        return [
            '<div class="item">',
            '<div class="item-left">',
            '<div class="item-title">', escapeHtml(x.SPK_Number || '-'), '</div>',
            '<div class="item-sub">', escapeHtml(x.Project_Name || ''), '</div>',
            '</div>',
            // HANYA Type_Product (Request_Type dihapus)
            '<div class="item-mid">', escapeHtml(x.Type_Product || '-'), '</div>',
            '<div class="item-right"><span class="pill ', css, '">', escapeHtml(text || ''), '</span></div>',
            '</div>'
        ].join('');
    }

    function render(listId, countId, arr) {
        var el = document.getElementById(listId), cnt = document.getElementById(countId);
        if (!el || !cnt) return;
        if (!arr || !arr.length) { el.innerHTML = '<div class="item"><em>No data</em></div>'; cnt.innerText = '0'; return; }
        el.innerHTML = arr.map(itemHtml).join('');
        cnt.innerText = arr.length;
    }

    function setLoading(id) { var el = document.getElementById(id); if (el) el.innerHTML = '<div class="item"><em>Loading…</em></div>'; }
    function setError(id, msg) { var el = document.getElementById(id); if (el) el.innerHTML = '<div class="item"><em>' + escapeHtml(msg || 'Error') + '</em></div>'; }

    function destroyCharts() {
        Object.keys(charts).forEach(function (k) { if (charts[k]) { charts[k].destroy(); charts[k] = null; } });
    }

    /* ===================== aggregations ===================== */
    // stack count per Type_Product dengan 6 bucket status
    function stackByTypeProduct(rows) {
        var map = {}; // key: Type_Product -> {bucket -> count, total}
        rows.forEach(function (r) {
            var type = r.Type_Product || '(Unknown)';
            var st = normalizeDisplayStatus(r.StatusRaw || r.Status);
            if (BUCKETS.indexOf(st) === -1) return;
            var o = map[type] || (map[type] = { total: 0 });
            o[st] = (o[st] || 0) + 1;
            o.total++;
        });
        // ambil top 6 type berdasarkan total
        var entries = Object.keys(map).map(function (k) { return { key: k, val: map[k] }; })
            .sort(function (a, b) { return b.val.total - a.val.total; }).slice(0, 6);

        var labels = entries.map(function (e) { return e.key; });
        var stacks = {};
        BUCKETS.forEach(function (b) { stacks[b] = entries.map(function (e) { return e.val[b] || 0; }); });
        return { labels: labels, stacks: stacks };
    }

    // pie untuk application (top N Type_Product)
    function topTypeProductPie(rows, topN) {
        var count = {};
        rows.forEach(function (r) {
            var k = r.Type_Product || '(Unknown)';
            count[k] = (count[k] || 0) + 1;
        });
        var sorted = Object.keys(count).map(function (k) { return { k: k, v: count[k] }; })
            .sort(function (a, b) { return b.v - a.v; });
        var n = topN || 5;
        var top = sorted.slice(0, n);
        var others = sorted.slice(n).reduce(function (acc, x) { return acc + x.v; }, 0);
        if (others > 0) top.push({ k: 'Other', v: others });
        return top;
    }

    /* ===================== charts ===================== */
    function drawBar(allRows) {
        var agg = stackByTypeProduct(allRows);
        var ctx = document.getElementById('barChart').getContext('2d');

        // susun datasets mengikuti urutan BUCKETS
        var datasets = BUCKETS.map(function (b) {
            return {
                label: b,
                data: agg.stacks[b],
                backgroundColor: COLORS[b],
                stack: 's'
            };
        });

        charts.bar = new Chart(ctx, {
            type: 'bar',
            data: { labels: agg.labels, datasets: datasets },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    x: { stacked: true, ticks: { maxRotation: 0, minRotation: 0 } },
                    y: { stacked: true, beginAtZero: true }
                },
                plugins: { legend: { position: 'bottom' }, tooltip: { mode: 'index', intersect: false } }
            }
        });
    }

    // donut Approval dari SUMMARY (bucket baru)
    function drawApprovalDonutFromSummary(sum) {
        var ctx = document.getElementById('donutApproval').getContext('2d');
        var labels = BUCKETS;
        var data = [
            sum.WaitingApproval || 0,
            sum.OnProgress || 0,
            sum.Completed || 0,
            sum.Revised || 0,
            sum.Reject || 0,
            sum.Draft || 0
        ];
        charts.donutAppr = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: labels,
                datasets: [{ data: data, backgroundColor: labels.map(function (l) { return COLORS[l]; }) }]
            },
            options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { display: false } } }
        });
        document.getElementById('kpiTotal').innerText =
            (sum.Total != null) ? sum.Total : data.reduce(function (a, b) { return a + b; }, 0);
    }

    // fallback donut Approval jika summary gagal: hitung dari rows
    function drawApprovalDonutFromRows(rows) {
        var counts = { 'Waiting Approval': 0, 'On Progress': 0, 'Completed': 0, 'Revised': 0, 'Rejected': 0, 'Draft': 0 };
        rows.forEach(function (r) {
            var st = normalizeDisplayStatus(r.StatusRaw || r.Status);
            if (counts.hasOwnProperty(st)) counts[st]++;
        });
        drawApprovalDonutFromSummary({
            WaitingApproval: counts['Waiting Approval'],
            OnProgress: counts['On Progress'],
            Completed: counts['Completed'],
            Revised: counts['Revised'],
            Reject: counts['Rejected'],
            Draft: counts['Draft'],
            Total: Object.keys(counts).reduce(function (a, k) { return a + counts[k]; }, 0)
        });
    }

    function drawApplicationDonut(rows) {
        var ctx = document.getElementById('donutApplication').getContext('2d');
        var top = topTypeProductPie(rows, 5);
        var labels = top.map(function (x) { return x.k; });
        var data = top.map(function (x) { return x.v; });
        var palette = ['#22c55e', '#f59e0b', '#6366f1', '#ef4444', '#0ea5e9', '#64748b'];

        charts.donutApp = new Chart(ctx, {
            type: 'doughnut',
            data: { labels: labels, datasets: [{ data: data, backgroundColor: palette.slice(0, labels.length) }] },
            options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { display: false } } }
        });

        // legend text & total
        var total = data.reduce(function (a, b) { return a + b; }, 0);
        document.getElementById('appTotal').innerText = total;
        var leg = document.getElementById('appLegend');
        leg.innerHTML = labels.map(function (lbl, idx) {
            var color = palette[idx];
            return '<span><i class="legend-dot" style="background:' + color + '"></i>' + escapeHtml(lbl) + '</span>';
        }).join('');
    }

    function renderAllCharts() {
        destroyCharts();
        var all = (_task || []).concat(_hist || []);
        drawBar(all);
        if (_summary) drawApprovalDonutFromSummary(_summary); else drawApprovalDonutFromRows(all);
        drawApplicationDonut(all);
    }

    /* ===================== loaders ===================== */
    function loadTask() {
        setLoading('taskList');
        return $.getJSON('/SPK/DashboardMyTask', { order: $('#sortOrder').val() })
            .done(function (arr) { _task = arr || []; render('taskList', 'taskCount', _task); })
            .fail(function (x) {
                setError('taskList', 'Gagal memuat My Task (' + x.status + ')');
                _task = []; render('taskList', 'taskCount', _task);
            });
    }

    function loadHistory() {
        setLoading('historyList');
        return $.getJSON('/SPK/DashboardMyHistory', { order: $('#sortOrder').val() })
            .done(function (arr) { _hist = arr || []; render('historyList', 'historyCount', _hist); })
            .fail(function (x) {
                setError('historyList', 'Gagal memuat My History (' + x.status + ')');
                _hist = []; render('historyList', 'historyCount', _hist);
            });
    }

    function loadSummary() {
        return $.getJSON('/SPK/DashboardSummary')
            .done(function (s) {
                // summary versi baru (sudah pakai bucket baru)
                _summary = s || null;

                // Isi KPI jika elemennya ada (opsional)
                if (s) {
                    if ($('#kpiDraft').length) $('#kpiDraft').text(s.Draft || 0);
                    if ($('#kpiWaiting').length) $('#kpiWaiting').text(s.WaitingApproval || 0);
                    if ($('#kpiProgress').length) $('#kpiProgress').text(s.OnProgress || 0);
                    if ($('#kpiCompleted').length) $('#kpiCompleted').text(s.Completed || 0);
                    if ($('#kpiRevised').length) $('#kpiRevised').text(s.Revised || 0);
                    if ($('#kpiReject').length) $('#kpiReject').text(s.Reject || 0);
                    if ($('#kpiTotal').length) $('#kpiTotal').text(s.Total || 0);
                }
            })
            .fail(function () { _summary = null; });
    }

    /* ===================== boot ===================== */
    $(function () {
        function reloadAll() {
            $.when(loadTask(), loadHistory(), loadSummary()).always(renderAllCharts);
        }
        $('#sortOrder').on('change', reloadAll);
        reloadAll();
    });
})();
