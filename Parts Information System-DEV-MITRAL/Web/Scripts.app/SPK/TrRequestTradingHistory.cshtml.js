// === Grid SPK: full JS (server-side search dengan Bootstrap Table) ===

var $table = $('#tableGrid');

/* ===== Helpers: format & sort tanggal ===== */
function parseNetDate(v) {
    if (!v) return null;
    if (typeof v === 'string') {
        var m = /\/Date\((\d+)([+-]\d{4})?\)\//.exec(v);
        if (m) return new Date(parseInt(m[1], 10));
        var d = new Date(v);
        if (!isNaN(d)) return d;
    }
    if (typeof v === 'number') {
        var d2 = new Date(v);
        if (!isNaN(d2)) return d2;
    }
    return null;
}

function dateFormatter(value) {
    var d = parseNetDate(value);
    if (!d) return '';
    return d.toLocaleDateString('en-GB', {
        day: '2-digit',
        month: 'short',
        year: 'numeric'
    });
}

function dateSorter(a, b) {
    var da = parseNetDate(a), db = parseNetDate(b);
    var va = da ? da.getTime() : 0;
    var vb = db ? db.getTime() : 0;
    return va - vb;
}

/* ===== Normalisasi & Mapping Status ===== */
function normalizeStatus(raw) {
    if (!raw && raw !== 0) return '';
    var s = String(raw).trim().toLowerCase();
    s = s.replace(/\s+/g, ' ').replace(/[_\-]+/g, ' ');
    s = s.replace(/[^a-z0-9 ]+/g, ''); // buang simbol
    s = s.replace(/\s+/g, ' ').trim();
    return s;
}

/* Map label status untuk tampilan */
function mapStatusLabel(raw) {
    var s = normalizeStatus(raw);

    // Submitted → Waiting Review SCCP Allor
    if (s === 'submitted' || s === 'submit') {
        return 'Waiting Review SCCP Allor';
    }
    // Approval 1 → SCCP Sourcing
    if (
        s === 'approval 1' || s === 'approval1' ||
        s === 'approval 1st' || s === 'approval1st'
    ) {
        return 'Waiting Review SCCP Sourcing';
    }
    // Revised → Waiting Revise
    if (
        s === 'revised' || s === 'revise' ||
        s === 'need revise' || s === 'need revision'
    ) {
        return 'Waiting Revise';
    }

    if (s === 'approval 2') {
        return 'Waiting Approval SCCP Sourcing Lead';
    }

    if (s === 'completed') return 'SPK Completed';

    if (s === 'complete without spk') return 'Completed';
    // default: tampilkan as-is
    return raw || '';
}

function statusFormatter(value) {
    return mapStatusLabel(value);
}

/* ===== Modal binder ===== */
function bindForm(container) {
    var $wrap = $(container || '#myModalContent');
    var $modal = $('#myModalPlace');

    // Intercept submit di form dalam modal
    var $form = $wrap.find('form').first();
    if ($form.length) {
        // Hindari double-binding
        $form.off('submit._bind').on('submit._bind', function (e) {
            e.preventDefault();

            var form = this;
            var isMultipart = ($(form).attr('enctype') || '').toLowerCase() === 'multipart/form-data';
            var ajaxOpts = {
                url: form.action || window.location.href,
                type: (form.method || 'POST').toUpperCase(),
                beforeSend: function () { /* optional: show spinner */ },
                complete: function () { /* optional: hide spinner  */ }
            };

            if (isMultipart) {
                ajaxOpts.data = new FormData(form);
                ajaxOpts.processData = false;
                ajaxOpts.contentType = false;
            } else {
                ajaxOpts.data = $(form).serialize();
                ajaxOpts.contentType = 'application/x-www-form-urlencoded; charset=UTF-8';
                ajaxOpts.processData = true;
            }

            $.ajax(ajaxOpts)
                .done(function (res) {
                    // Jika server kirim JSON sukses
                    if (res && typeof res === 'object') {
                        if (res.Msg) {
                            try { sAlert('Success', res.Msg, 'success'); } catch (_) { }
                        }
                        if (res.Status === 0 || res.ok === true || res.Msg) {
                            $modal.modal('hide');
                            $("[name=refresh]").trigger('click');
                            return;
                        }
                    }
                    // Kalau HTML partial dikembalikan, render ulang isi modal & rebind
                    $('#myModalContent').html(res);
                    bindForm($('#myModalContent'));
                })
                .fail(function (x) {
                    try {
                        sAlert('Error', x.status + ' ' + x.statusText, 'error');
                    } catch (_) {
                        alert('Error: ' + x.status + ' ' + x.statusText);
                    }
                });
        });
    }

    // Link lain di dalam modal yang juga buka partial
    $wrap.find('a[data-modal]').off('click._bind').on('click._bind', function (e) {
        e.preventDefault();
        var href = this.href;
        $('#myModalContent').load(href, function () {
            $modal.modal({ keyboard: true }, 'show');
            bindForm($('#myModalContent'));
        });
    });
}

/* ===== Util: pastikan launcher modal ada & klik ===== */
function launchEditModal(url) {
    var $a = $('.editRecord[data-modal]');
    if (!$a.length) {
        $a = $('<a/>', {
            href: '#',
            'data-modal': '',
            class: 'editRecord',
            style: 'display:none'
        }).appendTo('body');
    }
    $a.attr('href', url).trigger('click');
}

/* ===== Action buttons (Edit/Delete) ===== */
function operateFormatter(options) {
    return function (value, row) {
        var btn = [];
        btn.push('<div class="btn-group">');

        var s = normalizeStatus(row && row.Status);

        // === Edit/Delete: hanya untuk Draft/Revise (tetap seperti semula)
        if (s === 'draft' || s === 'revised' || s === 'revise') {
            if (options.Edit === true)
                btn.push('<button type="button" class="btn btn-info edit" title="Edit"><i class="fa fa-edit"></i></button>');
            if (options.Delete === true)
                btn.push('<button type="button" class="btn btn-danger remove" title="Delete"><i class="fa fa-trash-o"></i></button>');
        }

        // === View: saat Completed atau Rejected ===
        // (tambahkan variasi umum untuk jaga-jaga)
        //if (
        //    s === 'completed' ||

        //    s === 'rejected' ||
        //    s === 'reject' ||
        //    s === 'rejection'
        //) {

        //}
        btn.push('<button type="button" class="btn btn-default view" title="View"><i class="fa fa-search-plus"></i></button>');

        btn.push('</div>');
        return btn.join('');
    };
}

operateFormatter.DEFAULTS = { Edit: false, Delete: false };

window.operateEvents = {
    'click .edit': function (e, value, row) {
        launchEditModal('/SPK/TrRequestTradingHistoryEdit/' + row.ID);
    },
    'click .remove': function (e, value, row) {
        swal({
            title: "Are you sure want to delete this data?",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#F56954",
            confirmButtonText: "Yes",
            cancelButtonText: "No",
            closeOnConfirm: false,
            closeOnCancel: true
        }, function (isConfirm) {
            if (isConfirm) {
                sweetAlert.close();
                return deleteThis(row.ID);
            }
        });
    },
    // Pakai href edit juga untuk View (tambahkan flag mode=view)
    'click .view': function (e, value, row) {
        launchEditModal('/SPK/TrRequestTradingHistoryEdit/' + row.ID + '?mode=view');
    }
};


/* ===== Delete helper ===== */
function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: '/SPK/TrRequestTradingHistoryDeleteById',
        beforeSend: function () {
            $('.fixed-table-toolbar').hide();
            $('.fixed-table-loading').show();
        },
        complete: function () {
            $('.fixed-table-toolbar').show();
            $('.fixed-table-loading').hide();
        },
        data: { id: id },
        dataType: "json",
        success: function (d) {
            if (d.Msg != undefined) {
                sAlert('Success', d.Msg, 'success');
            }
            $("[name=refresh]").trigger('click');
        },
        error: function (jqXHR) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        }
    });
}

/* ===== Bootstrap Table init ===== */
$(function () {
    $.ajaxSetup({ cache: false });

    // Modal links (DELEGATED) — supaya anchor dinamis tetap ke-bind
    $(document).off('click._rootModal', 'a[data-modal]').on('click._rootModal', 'a[data-modal]', function (e) {
        e.preventDefault();
        var href = this.href;
        $('#myModalContent').load(href, function () {
            $('#myModalPlace').modal({ keyboard: true }, 'show');
            bindForm($('#myModalContent'));
        });
    });

    // --- INISIALISASI GRID ---
    $table.bootstrapTable({
        url: '/SPK/TrRequestTradingHistoryPageXt',
        method: 'get',

        sidePagination: 'server',
        pagination: true,
        search: true,
        pageSize: 5,
        smartDisplay: false,

        // ⬇⬇⬇ Tambahkan ini agar FE punya default sort:
        sortName: 'ID',
        sortOrder: 'desc',

        cache: false,
        striped: true,
        clickToSelect: true,
        reorderableColumns: true,
        toolbar: '.toolbar',
        toolbarAlign: 'left',
        showColumns: true,
        showRefresh: true,

        queryParams: function (params) {
            return {
                limit: params.limit,
                offset: params.offset,
                search: params.search || '',
                keyword: params.search || '',
                // ⬇⬇⬇ Paksa fallback ke ID/DESC kalau belum ada:
                sort: params.sort || 'ID',
                order: params.order || 'desc'
            };
        },

        uniqueId: 'ID',
        columns: [
            {
                field: 'action',
                title: 'Action',
                width: '140px',
                align: 'center',
                formatter: operateFormatter({
                    Edit: Boolean($('#AllowUpdate').val()),
                    Delete: Boolean($('#AllowDelete').val())
                }),
                events: operateEvents
            },
            // (opsional) buat ID sortable meski disembunyikan — tidak wajib untuk server-side,
            // tapi aman ditambah:
            { field: 'ID', visible: false, sortable: true },

            { field: 'SPK_Number', title: 'Work Order Request Number', halign: 'center', align: 'left', sortable: true },
            { field: 'Project_Name', title: 'Project Name', halign: 'center', align: 'left', sortable: true },
            { field: 'Customer_Name', title: 'Customer Name', halign: 'center', align: 'left', sortable: true },
            { field: 'Type_Product', title: 'Type Product', halign: 'center', align: 'left', sortable: true },
            { field: 'Start_Date', title: 'Start Date', halign: 'center', align: 'left', sortable: true, formatter: dateFormatter, sorter: dateSorter },
            { field: 'End_Date', title: 'End Date', halign: 'center', align: 'left', sortable: true, formatter: dateFormatter, sorter: dateSorter },
            {
                field: 'Status',
                title: 'Status',
                halign: 'center',
                align: 'left',
                sortable: true,
                searchable: true,
                searchFormatter: true,
                formatter: statusFormatter
            },
            { field: 'SN_Merge', title: 'SN', halign: 'center', align: 'left', sortable: true }
        ]
    });

    // Tombol refresh (kalau pakai tombol custom di toolbar)
    $(document).on('click', '[name="refresh"]', function () {
        $table.bootstrapTable('refresh', { silent: true });
    });
});
