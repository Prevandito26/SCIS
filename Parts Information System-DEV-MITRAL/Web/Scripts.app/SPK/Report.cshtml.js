/* Report.cshtml.js — kompatibel Chart.js v2/v3/v4, KPI = data chart, no animation, tinggi stabil */
(function () {
    if (window.__SPK_REPORT_INIT__) return;
    window.__SPK_REPORT_INIT__ = true;

    var colors = {
        completed: '#16a34a',
        rejected: '#dc2626',
        progress: '#f59e0b',
        outstanding: '#64748b'
    };
    var labels = ['Total Completed', 'Total Rejected', 'Total On Progress', 'Outstanding'];
    var series = [0, 0, 0, 0];   // single source of truth
    var chart = null;
    var chartType = 'doughnut';

    function vMajor() {
        try { return parseInt((Chart.version || '2').split('.')[0], 10) || 2; }
        catch (e) { return 2; }
    }
    function isV3Plus() { return vMajor() >= 3; }

    function applyGlobalDefaults() {
        if (!window.Chart) return;
        if (isV3Plus()) {
            Chart.defaults.animation = false;
            Chart.defaults.responsive = true;
            if (typeof Chart.defaults.devicePixelRatio !== 'undefined') {
                Chart.defaults.devicePixelRatio = 1;
            }
        } else if (Chart.defaults && Chart.defaults.global) {
            Chart.defaults.global.animation = { duration: 0 };
            Chart.defaults.global.responsive = true;
        }
    }

    function setKpisFromSeries() {
        $('#kpi-completed').text(series[0]);
        $('#kpi-rejected').text(series[1]);
        $('#kpi-progress').text(series[2]);
        $('#kpi-outstanding').text(series[3]);
    }

    function makeBarConfig() {
        if (isV3Plus()) {
            return {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: [{
                        label: 'Count',
                        data: series,
                        backgroundColor: [
                            colors.completed, colors.rejected, colors.progress, colors.outstanding
                        ],
                        borderWidth: 0
                    }]
                },
                options: {
                    animation: false,
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: { legend: { display: false } },
                    scales: { y: { beginAtZero: true, ticks: { precision: 0 } } }
                }
            };
        } else {
            // Chart.js v2
            return {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: [{
                        label: 'Count',
                        data: series,
                        backgroundColor: [
                            colors.completed, colors.rejected, colors.progress, colors.outstanding
                        ],
                        borderWidth: 0
                    }]
                },
                options: {
                    animation: { duration: 0 },
                    responsive: true,
                    maintainAspectRatio: false,
                    legend: { display: false },
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true,
                                callback: function (v) { return Math.round(v); }
                            }
                        }]
                    }
                }
            };
        }
    }

    function makePieLikeConfig(type) {
        if (isV3Plus()) {
            return {
                type: type, // 'doughnut' | 'pie'
                data: {
                    labels: labels,
                    datasets: [{
                        data: series,
                        backgroundColor: [
                            colors.completed, colors.rejected, colors.progress, colors.outstanding
                        ],
                        borderWidth: 0
                    }]
                },
                options: {
                    animation: false,
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: { legend: { position: 'bottom' } },
                    cutout: (type === 'doughnut' ? '60%' : undefined)
                }
            };
        } else {
            // Chart.js v2
            return {
                type: type,
                data: {
                    labels: labels,
                    datasets: [{
                        data: series,
                        backgroundColor: [
                            colors.completed, colors.rejected, colors.progress, colors.outstanding
                        ],
                        borderWidth: 0
                    }]
                },
                options: {
                    animation: { duration: 0 },
                    responsive: true,
                    maintainAspectRatio: false,
                    legend: { position: 'bottom' },
                    cutoutPercentage: (type === 'doughnut' ? 60 : undefined)
                }
            };
        }
    }

    function createChart(type) {
        var canvas = document.getElementById('statusChart');
        if (!canvas || !window.Chart) return;
        var ctx = canvas.getContext('2d');
        applyGlobalDefaults();
        var cfg = (type === 'bar') ? makeBarConfig() : makePieLikeConfig(type);
        chart = new Chart(ctx, cfg);
    }

    function updateChartData() {
        if (!chart) return;
        chart.data.datasets[0].data = series.slice();
        if (isV3Plus()) chart.update('none'); else chart.update(0);
    }

    function rebuildIfTypeChanged(newType) {
        if (newType === chartType && chart) { updateChartData(); return; }
        chartType = newType;
        if (chart) { chart.destroy(); chart = null; }
        createChart(chartType);
    }

    function fetchData() {
        $.getJSON('/SPK/ReportData')
            .done(function (d) {
                series = [
                    (+d.Completed || 0),
                    (+d.Rejected || 0),
                    (+d.OnProgress || 0),
                    (+d.Outstanding || 0)
                ];
                setKpisFromSeries();
                rebuildIfTypeChanged($('#chartType').val());
            })
            .fail(function () {
                // Fallback dummy jika endpoint error
                series = [45, 12, 28, 7];
                setKpisFromSeries();
                rebuildIfTypeChanged($('#chartType').val());
            });
    }

    // Muat Chart.js bila belum ada: coba lokal dulu, kalau gagal ke CDN
    function ensureChart(cb) {
        if (window.Chart) return cb();
        function load(src, onload, onerror) {
            var s = document.createElement('script');
            s.src = src; s.defer = true;
            s.onload = onload; s.onerror = onerror || function () { };
            document.head.appendChild(s);
        }
        load('/Scripts/Chart.bundle.min.js', function () {
            if (window.Chart) cb(); else load('https://cdn.jsdelivr.net/npm/chart.js@4', cb);
        }, function () {
            load('https://cdn.jsdelivr.net/npm/chart.js@4', cb);
        });
    }

    $(function () {
        $('#chartType').on('change', function () { rebuildIfTypeChanged(this.value); });
        ensureChart(fetchData);
        window.addEventListener('beforeunload', function () { if (chart) chart.destroy(); });
    });
})();
