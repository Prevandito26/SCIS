var $table = $('#tableGrid');

$(function () {
    $table.bootstrapTable({
        cache: false,
        pagination: true,
        search: true,
        striped: true,
        clickToSelect: true,
        reorderableColumns: true,
        toolbar: '.toolbar',
        toolbarAlign: 'left',
        sidePagination: 'server',
        showColumns: true,
        showRefresh: true,
        smartDisplay: false,
        pageSize: '5',
        uniqueId: 'ID',
        columns: [{
            field: 'action',
            title: 'Action',
            width: '180px',
            align: 'center',
            formatter: operateFormatter({ Edit: Boolean($('#AllowUpdate').val()), Delete: Boolean($('#AllowDelete').val()) }),
            events: operateEvents
        },
        { field: 'ID', visible: false },
        { field: 'Name', title: 'Name', halign: 'center', align: 'left', sortable: true },
        { field: 'Category', title: 'Category', halign: 'center', align: 'left', sortable: true },
        { field: 'Type', title: 'Type', halign: 'center', align: 'left', sortable: true },
        { field: 'UOM', title: 'UOM', halign: 'center', align: 'left', sortable: true }]
    });

    window.pis.table({
        objTable: $table,
        urlSearch: '/SPK/MtCategoryManagementPage',
        urlPaging: '/SPK/MtCategoryManagementPageXt',
        autoLoad: true
    });

    $.ajaxSetup({ cache: false });
    $("a[data-modal]").on("click", function () {
        $('#myModalContent').load(this.href, function () {
            $('#myModalPlace').modal({ keyboard: true }, 'show');
            bindForm(this);
        });
        return false;
    });
});

function operateFormatter(options) {
    var btn = [];
    btn.push('<div class="btn-group">');
    if (options.Edit == true) btn.push('<button type="button" class="btn btn-info edit" title="Edit"><i class="fa-solid fa-pen-to-square"></i></button>');
    if (options.Delete == true) btn.push('<button type="button" class="btn btn-danger remove" title="Delete"><i class="fa-solid fa-trash"></i></button>');
    btn.push('</div>');
    return btn.join('');
}
operateFormatter.DEFAULTS = { Edit: false, Delete: false };

window.operateEvents = {
    'click .edit': function (e, value, row) {
        $(".editRecord").attr('href', '/SPK/MtCategoryManagementEdit/' + row.ID).trigger('click');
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
    }
};

function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: '/SPK/MtCategoryManagementDeleteById',
        beforeSend: function () { $('.fixed-table-toolbar').hide(); $('.fixed-table-loading').show(); },
        complete: function () { $('.fixed-table-toolbar').show(); $('.fixed-table-loading').hide(); },
        data: { id: id },
        dataType: "json",
        success: function (d) {
            if (d.Msg != undefined) { sAlert('Success', d.Msg, 'success'); }
            $("[name=refresh]").trigger('click');
        },
        error: function (jqXHR) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        }
    });
}

function bindForm(dialog) {
    $('form', dialog).submit(function () {
        $('#progress').show();
        $.ajax({
            url: this.action,
            type: this.method,
            data: $(this).serialize(),
            success: function (result) {
                if (result.Status == 0) {
                    if (result.Msg != undefined) sAlert('Success', result.Msg, 'success');
                    $('#myModalPlace').modal('hide');
                    $('#progress').hide();
                    $("[name=refresh]").trigger('click');
                } else {
                    if (result.Msg != undefined) sAlert('Failed', result.Msg, 'error');
                    $('#progress').hide();
                }
            }
        });
        return false;
    });
}

$('#btnDownloadExcel').on('click', function () {
    try {
        const opts = $table.bootstrapTable('getOptions') || {};
        const searchText = (opts.searchText || '').trim();

        $.getJSON('/SPK/MtCategoryExportData', { searchName: searchText })
            .done(function (rows) {
                if (!rows || !rows.length) {
                    sAlert('Info', 'Tidak ada data untuk diexport.', 'info');
                    return;
                }
                const header = ['Name', 'Category', 'Type', 'UOM'];
                const data = [header].concat(rows.map(r => [
                    r.Name, r.Category, r.Type, r.UOM
                ]));
                const ws = XLSX.utils.aoa_to_sheet(data);
                const wb = XLSX.utils.book_new();
                XLSX.utils.book_append_sheet(wb, ws, 'MtCategory');
                XLSX.writeFile(wb, 'MtCategory.xlsx');
            })
            .fail(function (jq) {
                sAlert('Error', jq.status + ' ' + jq.statusText, 'error');
            });
    } catch (ex) {
        sAlert('Error', ex.message, 'error');
    }
});

function formatExcelDate(v) {
    if (!v) return '';
    return typeof v === 'string' ? v : (new Date(v)).toISOString();
}

$('#btnUploadExcel').on('click', function () {
    $('#excelFileInput').val('');
    $('#uploadPreview tbody').empty();
    $('#uploadExcelModal').modal('show');
});

$('#btnDownloadTemplate').on('click', function () {
    const wb = XLSX.utils.book_new();
    const header = ['Name', 'Category', 'Type', 'UOM'];
    const wsData = [header, ['', '', '', '']];
    const ws = XLSX.utils.aoa_to_sheet(wsData);
    XLSX.utils.book_append_sheet(wb, ws, 'Data');
    const readme = [
        ['Petunjuk'],
        ['- Isi kolom sesuai header.'],
        ['- Kolom wajib: Name, Category.']
    ];
    const ws2 = XLSX.utils.aoa_to_sheet(readme);
    XLSX.utils.book_append_sheet(wb, ws2, 'README');
    XLSX.writeFile(wb, 'Template_MtCategory.xlsx');
});

$('#excelFileInput').on('change', function (e) {
    const file = e.target.files && e.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = function (evt) {
        try {
            const data = new Uint8Array(evt.target.result);
            const wb = XLSX.read(data, { type: 'array' });
            const ws = wb.Sheets[wb.SheetNames[0]];
            if (!ws) { sAlert('Error', 'Sheet pertama tidak ditemukan.', 'error'); return; }

            const rows = XLSX.utils.sheet_to_json(ws, { defval: '', raw: false });
            const cleaned = rows.map(r => ({
                Name: (r.Name || r.name || '').toString().trim(),
                Category: (r.Category || r.category || '').toString().trim(),
                Type: (r.Type || r.type || '').toString().trim(),
                UOM: (r.UOM || r.uom || '').toString().trim()
            })).filter(r => r.Name || r.Category || r.Type || r.UOM);

            renderUploadPreview(cleaned);
            $('#uploadExcelModal').data('rows', cleaned);
        } catch (ex) {
            sAlert('Error', ex.message, 'error');
        }
    };
    reader.readAsArrayBuffer(file);
});

function renderUploadPreview(rows) {
    const $tb = $('#uploadPreview tbody');
    $tb.empty();
    if (!rows || !rows.length) {
        $tb.append('<tr><td colspan="5" class="text-center text-muted">Tidak ada baris terbaca.</td></tr>');
        return;
    }
    rows.forEach((r, i) => {
        const valid = r.Name && r.Category;
        const tr = $('<tr/>');
        if (!valid) tr.addClass('table-warning');
        tr.append(`<td>${i + 1}</td>`)
            .append(`<td>${htmlEncode(r.Name)}</td>`)
            .append(`<td>${htmlEncode(r.Category)}</td>`)
            .append(`<td>${htmlEncode(r.Type)}</td>`)
            .append(`<td>${htmlEncode(r.UOM)}</td>`);
        $tb.append(tr);
    });
}

function htmlEncode(s) {
    return $('<div/>').text(s || '').html();
}

$('#btnImportExcel').on('click', function () {
    const rows = $('#uploadExcelModal').data('rows') || [];
    if (!rows.length) {
        sAlert('Info', 'Tidak ada data untuk di-import.', 'info');
        return;
    }
    const payload = rows.filter(r => r.Name && r.Category);

    if (!payload.length) {
        sAlert('Info', 'Semua baris tidak lengkap. Periksa kolom Name & Category.', 'info');
        return;
    }

    $.ajax({
        url: '/SPK/MtCategoryImport',
        type: 'POST',
        data: JSON.stringify({ rows: payload }),
        contentType: 'application/json; charset=utf-8',
        beforeSend: function () {
            $('.fixed-table-toolbar').hide();
            $('.fixed-table-loading').show();
        },
        complete: function () {
            $('.fixed-table-toolbar').show();
            $('.fixed-table-loading').hide();
        },
        success: function (res) {
            if (res && res.Status === 0) {
                sAlert('Success', res.Msg || 'Import berhasil.', 'success');
                $('#uploadExcelModal').modal('hide');
                $("[name=refresh]").trigger('click');
            } else {
                sAlert('Failed', (res && res.Msg) || 'Import gagal.', 'error');
            }
        },
        error: function (jq) {
            sAlert('Error', jq.status + ' ' + jq.statusText, 'error');
        }
    });
});
