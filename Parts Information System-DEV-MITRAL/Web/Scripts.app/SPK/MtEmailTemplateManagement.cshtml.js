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
        { field: 'Type', title: 'Type', halign: 'center', align: 'left', sortable: true },
        { field: 'Name', title: 'Name', halign: 'center', align: 'left', sortable: true },
        { field: 'Subject', title: 'Subject', halign: 'center', align: 'left', sortable: true },
        { field: 'Body', title: 'Body', halign: 'center', align: 'left', sortable: true }]
    });

    window.pis.table({
        objTable: $table,
        urlSearch: '/SPK/MtEmailTemplateManagementPage',
        urlPaging: '/SPK/MtEmailTemplateManagementPageXt',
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
    if (options.Edit == true)   btn.push('<button type="button" class="btn btn-info edit" title="Edit"><i class="fa fa-edit"></i></button>');
    if (options.Delete == true) btn.push('<button type="button" class="btn btn-danger remove" title="Delete"><i class="fa fa-trash-o"></i></button>');
    btn.push('</div>');
    return btn.join('');
}
operateFormatter.DEFAULTS = { Edit: false, Delete: false };

window.operateEvents = {
    'click .edit': function (e, value, row) {
        $(".editRecord").attr('href', '/SPK/MtEmailTemplateManagementEdit/' + row.ID).trigger('click');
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
    // Normalisasi base URL
    var root = (window.myApp && typeof myApp.root === 'string') ? myApp.root : '';
    if (!/^https?:\/\//i.test(root) && root.charAt(0) !== '/') root = '';
    // hapus trailing slash
    root = root.replace(/\/+$/, '');
    var url = root + '/SPK/MtEmailTemplateManagementDeleteById';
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
