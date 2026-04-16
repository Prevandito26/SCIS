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
        { field: 'Vendor_ID', title: 'Vendor ID', halign: 'center', align: 'left', sortable: true },
        { field: 'Vendor_Name', title: 'Vendor Name', halign: 'center', align: 'left', sortable: true },
        { field: 'Email', title: 'Email', halign: 'center', align: 'left', sortable: true },
        { field: 'Level_Risk', title: 'Level Risk', halign: 'center', align: 'left', sortable: true },
        { field: 'Business_Field_Name', title: 'Business Field Name', halign: 'center', align: 'left', sortable: true },
        { field: 'Loa', title: 'Loa', halign: 'center', align: 'left', sortable: true }]
    });

    window.pis.table({
        objTable: $table,
        urlSearch: '/SPK/MtVendorManagementPage',
        urlPaging: '/SPK/MtVendorManagementPageXt',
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
        $(".editRecord").attr('href', '/SPK/MtVendorManagementEdit/' + row.ID).trigger('click');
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
        url: '/SPK/MtVendorManagementDeleteById',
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
