var $table = $('#tableSubcon');

$(function () {
   var  columns= [{
        field: 'Id',
        title: 'Action',
        //width: '180px',
        align: 'center',
        formatter: operateFormatter({ Edit: true, Delete: true}),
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
        field: 'Value',
        title: 'Value',
        halign: 'center',
        align: 'left',
        sortable: true
    },
    {
        field: 'CreatedBy',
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
    }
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
        urlSearch: '/emcs/SubconPage',
        urlPaging: '/emcs/SubconPageXt',
        autoLoad: true
    });
    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));

});


function operateFormatter(options) {
    var btn = [];
    btn.push('<div class="flex gap-x-2 items-center">');
    //btn.push('<div class="flex gap-x-1.5 items-center">');
    if (options.Add === true)
        btn.push('<button type="button" class="btn-action btn-primary new with-tooltip" tooltip-data="Add"><i class="fa fa-plus"></i></button>')
    if (options.Edit === true)
        btn.push('<button type="button" class="btn-action btn-amber btn-xs edit with-tooltip" tooltip-data="Edit"><i class="fa fa-edit"></i></button>');
    //if (options.Preview === true)
    //    btn.push('<button type="button" class="btn btn-default info" title="Info"><i class="fa fa-eye"></i></button>');
    //if (options.Upload === true)
    //    btn.push('<button type="button" class="btn btn-primary upload" title="Upload"><i class="fa fa-upload"></i></button>');
    if (options.Delete === true)
        btn.push('<button type="button" class="btn-action btn-red btn-xs remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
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
        $(".editRecord").attr('href', '/EMCS/SubconEdit/' + row.Id).trigger('click');
    },
    'click .preview': function (e, value, row, index) {
        $(".previewImages").attr('href', '/EMCS/PreviewImage/' + row.Id).trigger('click');
    },
    'click .upload': function (e, value, row, index) {
        $(".uploadRecord").attr('href', '/EMCS/BannerUpload/' + row.Id).trigger('click');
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
        url: myApp.root + 'EMCS/SubconDelete',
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
            swalfire.error({ title: "FAILED !", body: jqXHR.status + " " + jqXHR.statusText });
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
$('#Add').on('click', function () {
    var Id = $('#Id').val();
    if (Id == undefined || Id == null || Id == "") {
        Id = 0;
    }
    var subconmodel = {};
    subconmodel.Id = Id;
    subconmodel.Name = $('#Name').val();
    $.ajax({
        url: '/EMCS/SubconCreate',
        data: {
            subconmodel
        },
        success: function (data) {
            swalfire.success({ 
                title: "SUCCESS !", body: 'Data Has Been Saved' 
            }).then((result) => {
                location.href = "/emcs/Subcon"
            })

        }
    })

})
$('#Update').on('click', function () {
    var Id = $('#Id').val();
    if (Id == undefined || Id == null || Id == "") {
        Id = 0;
    }
    var subconmodel = {};
    subconmodel.Id = Id;
    subconmodel.Name = $('#Name').val();
    $.ajax({
        url: '/EMCS/SubconEdit',
        type: 'POST',
        data: {
            subconmodel
        },
        success: function (data) {
            swalfire.success({ 
                title: "SUCCESS !", body: 'Data Has Been Updated' 
            }).then((result) => {
                location.href = "/emcs/Subcon"
            })

        }
    })

})
