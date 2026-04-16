var $table = $('#tableVendor');

$(function () {
    
    var columns = [{
        field: 'Id',
        title: 'Action',
        align: 'center',
        formatter: function (data, row, index) {
            
            var btn = [];
            btn.push('<div class="flex gap-x-1.5 items-center">');
            if (row.IsManualEntry === false) {
                btn.push('<button type="button" class="btn-action btn-blue info with-tooltip" tooltip-data="View"><i class="fa fa-eye"></i></button>');
            }
            else {
                btn.push('<button type="button" class="btn-action btn-amber btn-xs edit with-tooltip" tooltip-data="Edit"><i class="fa fa-edit"></i></button>');
                btn.push('<button type="button" class="btn-action btn-red btn-xs remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
            }
            btn.push('</div>');
            return btn.join('');
        },
        events: operateEvents
    },
    {
        field: 'Name',
        title: 'Name',
        halign: 'center',
        align: 'left',
        sortable: true
    },
    {
        field: 'Address',
        title: 'Address',
        halign: 'center',
        align: 'left',
        sortable: true
    },
    {
        field: 'Telephone',
        title: 'Telephone',
        halign: 'center',
        align: 'left',
        sortable: true
    },
    {
        field: 'CreateBy',
        title: 'CreateBy',
        halign: 'center',
        align: 'left',
        sortable: true
    },
    {
        field: 'CreateDate',
        title: 'CreateDate',
        halign: 'center',
        align: 'center',
        sortable: true,
        formatter: function (data, row, index) {
            return moment(data).format("DD MMM YYYY");
        }
    },
    {
        field: 'IsManualEntry',
        title: 'IsManualEntry',
        halign: 'center',
        align: 'left',
        formatter: function (data, row, index) {
            if(row.IsManualEntry === true)
            return "Manual Entry";
            else
            return "SAP Entry";
        },
        sortable: true
    },
]


    $table.bootstrapTable({
        columns: columns,
        cache: false,
        pagination: true,
        search: false,
        striped: true,
        clickToSelect: false,
        reorderableColumns: true,
        toolbar: '.toolbar',
        toolbarAlign: 'left',
        sidePagination: 'server',
        showColumns: false,
        showRefresh: true,
        smartDisplay: false,
        pageSize: '5',
        paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
        paginationNextText: "<i class=\"fa fa-play\"></i>",
        //fixedColumns: true,
        //fixedNumber: '5',
        formatNoMatches: function () {
            return '<span class="noMatches">No Data Found</span>';
        },

    });

    window.pis.table({
        objTable: $table,
        urlSearch: '/emcs/VendorPage',
        urlPaging: '/emcs/VendorPageXt',
        autoLoad: true
    });
    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));

});


function operateFormatter(options) {
    
    var btn = [];
    btn.push("<div class='flex gap-x-2 items-center'>");
    if (options.Add === true)
        btn.push('<button type="button" class="btn btn-success new with-tooltip" tooltip-data="Add"><i class="fa fa-plus"></i></button>')
    if (options.Edit === true)
        btn.push('<button type="button" class="btn btn-info btn-xs edit with-tooltip" tooltip-data="Edit"><i class="fa fa-edit"></i></button>');
    if (options.Preview === true)
        btn.push('<button type="button" class="btn btn-default info with-tooltip" tooltip-data="View"><i class="fa fa-eye"></i></button>');
    //if (options.Upload === true)
    //    btn.push('<button type="button" class="btn btn-primary upload" title="Upload"><i class="fa fa-upload"></i></button>');
    if (options.Delete === true)
        btn.push('<button type="button" class="btn btn-danger btn-xs remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
    btn.push('</div>');
    return btn.join('');
}

operateFormatter.DEFAULTS = {
    Add: false,
    Edit: false,
    Delete: false,
    Info: false,
    View: false,
    History: false,
    Preview: false,
    Upload: false
}

window.operateEvents = {
    'click .edit': function (e, value, row, index) {
        $(".editRecord").attr('href', '/EMCS/VendorEdit/' + row.Id).trigger('click');
    },
    'click .info': function (e, value, row, index) {
        $(".preview").attr('href', '/EMCS/VendorView/' + row.Id).trigger('click');
    },
    'click .remove': function (e, value, row, index) {
        swalfire.question({
          title: "DELETE CONFIRMATION",
          body: "Are you sure want to delete this data?",
        }).then(result => {
          if (result.value) {
            return deleteThis(row.Id);
          }
        });
    }
};

function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: myApp.root + 'EMCS/VendorDelete',
        beforeSend: function () { $('.fixed-table-toolbar').hide(); $('.fixed-table-loading').show(); },
        complete: function () { $('.fixed-table-toolbar').show(); $('.fixed-table-loading').hide(); },
        data: { ID: id },
        dataType: "json",
        success: function (d) {
            if (d.Msg !== undefined) {
                swalfire.success2({ title: "DELETED !", body: d.Msg });
            }

            $("[name=refresh]").trigger('click');
        },
        error: function (jqXHR, textStatus, errorThrown) {
            swalfire.error({ title: "ERROR !", body: jqXHR.status + " " + jqXHR.statusText });
        }
    });

};

$(function () {
    
    $.ajaxSetup({ cache: false });
    $("a[data-modal]").on("click", function (e) {
        $('#myModalContent').load(this.href, function () {
            $('#myModalPlace').modal({
                keyboard: true
            }, 'show');

            bindForm(this);
        });
        return false;
    });


});

function bindForm(dialog) {
    $('form', dialog).submit(function () {
        $('#progress').show();
        
        $.ajax({
            url: this.action,
            type: this.method,
            data: $(this).serialize(),
            success: function (result) {
                if (result.Status === 0) {
                    if (result.Msg !== undefined) swalfire.success({ title: "SUCCESS !", body: result.Msg });
                    $('#myModalPlace').modal('hide');
                    $('#progress').hide();
                    $("[name=refresh]").trigger('click');
                }
                else {
                    if (result.Msg !== undefined) swalfire.error({ title: "FAILED !", body: result.Msg });
                    $('#progress').hide();
                }
            }
        });
        return false;
    });
};

