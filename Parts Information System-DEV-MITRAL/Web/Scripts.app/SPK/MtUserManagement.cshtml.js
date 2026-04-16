var $table = $('#tableGrid');

function allowFlag(id) {
    return String($('#' + id).val()).toLowerCase() === 'true';
}

function initSelect2Email($ctx) {
    var $el = $ctx.find('#Email');
    if (!$el.length || !$.fn.select2) return;
    $el.select2({
        placeholder: 'Select email',
        width: '100%',
        ajax: {
            url: '/SPK/MtUserEmailSearch',
            dataType: 'json',
            delay: 250,
            data: function (params) {
                return { q: params.term || '', top: 20 };
            },
            processResults: function (data) {
                var arr = Array.isArray(data) ? data : (data.results || []);
                var results = arr.map(function (x) {
                    var id = x.Email || x.id || '';
                    var text = (x.Employee_Name || x.text || '') + ' - ' + id;
                    return { id: id, text: text };
                });
                return { results: results };
            },
            cache: true
        },
        minimumInputLength: 2
    }).on('select2:select', function (e) {
        var email = e.params.data.id;
        $.getJSON('/SPK/MtUserEmployeeByEmail', { email: email }, function (r) {
            if (!r || !r.ok) return;
            var d = r.data || {};
            $ctx.find('input[name="Employee_Name"]').val(d.Employee_Name || '');
            $ctx.find('input[name="Position_Name"]').val(d.Position_Name || '');
            $ctx.find('input[name="Department_Name"]').val(d.Department_Name || '');
            $ctx.find('input[name="Division_Name"]').val(d.Division_Name || '');
            $ctx.find('input[name="Location_Name"]').val(d.Location_Name || '');
        });
    });
}

$(function () {
    $table.bootstrapTable({
        method: 'get',
        url: '/SPK/MtUserManagementPageXt',
        contentType: 'application/x-www-form-urlencoded',
        dataType: 'json',
        sidePagination: 'server',
        queryParamsType: 'limit',
        queryParams: function (p) {
            return { limit: p.limit, offset: p.offset, search: p.search, sort: p.sort, order: p.order };
        },
        totalField: 'total',
        dataField: 'rows',
        cache: false,
        pagination: true,
        search: true,
        striped: true,
        clickToSelect: true,
        reorderableColumns: true,
        toolbar: '.toolbar',
        toolbarAlign: 'left',
        showColumns: true,
        showRefresh: true,
        smartDisplay: false,
        pageSize: 5,
        uniqueId: 'Employee_Id',
        columns: [
            {
                field: 'action',
                title: 'Action',
                width: '180px',
                align: 'center',
                formatter: operateFormatter({ Edit: Boolean($('#AllowUpdate').val()), Delete: Boolean($('#AllowDelete').val()) }),
                events: operateEvents
            },
            { field: 'Employee_Id', visible: false },
            { field: 'Employee_Name', title: 'Employee Name', halign: 'center', align: 'left', sortable: true },
            { field: 'Position_Name', title: 'Position', halign: 'center', align: 'left', sortable: true },
            { field: 'Department_Name', title: 'Department', halign: 'center', align: 'left', sortable: true },
            { field: 'Division_Name', title: 'Division', halign: 'center', align: 'left', sortable: true },
            { field: 'Location_Name', title: 'Location', halign: 'center', align: 'left', sortable: true },
            { field: 'Email', title: 'Email', halign: 'center', align: 'left', sortable: true },
            { field: 'Employee_Role', title: 'Role', halign: 'center', align: 'left', sortable: true },
            { field: 'SPK_Type_of_Product', title: 'Type of Product', halign: 'center', align: 'left', sortable: true },
            { field: 'SPK_Division', title: 'Work Order Request Division', halign: 'center', align: 'left', sortable: true }
        ]
    });

    $.ajaxSetup({ cache: false });
    $("a[data-modal]").on("click", function () {
        $('#myModalContent').load(this.href, function () {
            $('#myModalPlace').modal({ keyboard: true }, 'show');
            bindForm(this);
            initSelect2Email($('#myModalPlace'));
        });
        return false;
    });
});

function operateFormatter(options) {
    var btn = [];
    btn.push('<div class="btn-group">');
    if (options.Edit) btn.push('<button type="button" class="btn btn-info edit" title="Edit"><i class="fa fa-edit"></i></button>');
    if (options.Delete) btn.push('<button type="button" class="btn btn-danger remove" title="Delete"><i class="fa fa-trash-o"></i></button>');
    btn.push('</div>');
    return btn.join('');
}
operateFormatter.DEFAULTS = { Edit: false, Delete: false };

window.operateEvents = {
    'click .edit': function (e, value, row) {
        $(".editRecord").attr('href', '/SPK/MtUserManagementEdit/' + row.Employee_Id).trigger('click');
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
                return deleteThis(row.Employee_Id);
            }
        });
    }
};

function deleteThis(id) {
    var root = (window.myApp && typeof myApp.root === 'string') ? myApp.root : '';
    if (!/^https?:\/\//i.test(root) && root.charAt(0) !== '/') root = '';
    root = root.replace(/\/+$/, '');
    var url = root + '/SPK/MtUserManagementDeleteById';
    var token = $('input[name="__RequestVerificationToken"]').val();
    var headers = {};
    if (token) headers['__RequestVerificationToken'] = token;

    $.ajax({
        type: "POST",
        url: url,
        headers: headers,
        beforeSend: function () { $('.fixed-table-toolbar').hide(); $('.fixed-table-loading').show(); },
        complete: function () { $('.fixed-table-toolbar').show(); $('.fixed-table-loading').hide(); },
        data: { id: id },
        dataType: "json",
        success: function (d) {
            if (d && (d.Msg || d.message)) {
                sAlert('Success', d.Msg || d.message, 'success');
            }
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
