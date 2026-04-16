$tableDocuments = $('#tableCargoDocuments');

function load_data_tabledoc() {
    var columnDocument = [
        {
            field: '',
            title: 'Action',
            halign: 'center',
            align: 'center',
            class: 'text-nowrap',
            sortable: true,
            events: operateEvents,
            formatter: function (data, row, index) {
                return operateFormatter(data, row, index);
            },
            
        },
        {
            field: 'Id',
            title: 'No',
            halign: 'center',
            align: 'center',
            class: 'text-nowrap',
            sortable: true,
            visible: false
        },
        {
            field: 'Cargoid',
            title: 'Cargo No',
            halign: 'center',
            align: 'center',
            class: 'text-nowrap',
            sortable: true,
            visible: false
        },
        {
            field: 'DocumentDate',
            title: 'Date',
            halign: 'center',
            align: 'left',
            class: 'text-nowrap',
            sortable: true,
            formatter: function (data, row, index) {
                return moment(data).format("DD MMM YYYY");
            }
        },
        {
            field: 'DocumentName',
            title: 'Document Name',
            halign: 'center',
            align: 'left',
            class: 'text-nowrap',
            sortable: true
        },
        {
            field: 'Filename',
            title: 'Attachment',
            align: 'center',
            valign: 'center',
            halign: "center",
            class: 'text-nowrap',
            sortable: true,
            events: operateEventRight,
            formatter: function (data, row) {
                if (row.Filename !== "") {
                    var openDiv = "<div class='btn-group'>";
                    var btnDownload = "<button class='btn-action btn-amber download with-tooltip' tooltip-data='Download' type='button'><i class='fa-solid fa-download'></i></button>";
                    var btnPreview = "<button class='btn-action btn-blue showDocument with-tooltip' tooltip-data='Preview' type='button' data-toggle='modal' data-target='#myModalUploadPreview'><i class='fa fa-file-pdf-o'></i></button>";
                    var closeDiv = "</div>";
                    return [openDiv, btnDownload, btnPreview, closeDiv].join(' ');
                } else {
                    return "-";
                }
            },
            class: 'text-nowrap'
        }];

    window.operateEventRight = {
        'click .download': function (e, value, row) {
            
            location.href = "/EMCS/DownloadCargoDocument/" + row.Id;
        },
        'click .showDocument': function (e, value, row) {
            document.getElementById('framePreview').src = myApp.fullPath + "Upload/EMCS/Cargo/" + row.Id + '/' + row.Filename;
        }
    };

    operateFormatter.DEFAULTS = {
        Add: false,
        Edit: false,
        Delete: false,
        Info: false,
        View: false,
        History: false
    }

    function operateFormatter(data, row, index) {
        var btn = [];
        btn.push('<div class="btn-group">');
        btn.push('<button type="button" class="btn-action btn-amber edit with-tooltip" tooltip-data="Edit" data-toggle="modal" data-target="#myModalDocument" > <i class="fa-solid fa-pen-to-square"></i></button >\
            <button type="button" class="btn-action btn-blue upload with-tooltip" tooltip-data="Upload" data-toggle="modal" data-target="#myModalUploadPlace"><i class="fa-solid fa-upload"></i></button>');
        btn.push('<button type="button" class="btn-action btn-red remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
        btn.push('</div>');
        return btn.join('');
    }
    


    // window.operateEvents = {
    //    'click .download': function (e, value, row, index) {
    //        location.href = "/EMCS/ReportDO/" + row.id;
    //    }
    // };

    //function SetEditedRow(Id, DocumentName) {
    //    
    //    $('#Id').val(Id);
    //    $("input[name=Id]").val(Id);
    //    //$('#inp-doc-date').val(DocumentDate);
    //    $('#DocumentName').val(DocumentName);
    //}
    $tableDocuments.bootstrapTable({
        columns: columnDocument,
        ajax: get_cargodocumentlist,
        cache: false,
        striped: false,
        clickToSelect: true,
        reorderableColumns: true,
        toolbar: '.toolbarDocument',
        toolbarAlign: 'left',
        onClickRow: selectRow,
        showColumns: true,
        showRefresh: true,
        smartDisplay: false,
        pagination: true,
        sidePagination: 'client',
        pageSize: '5',
        loadingFontSize: "16px",
        icons: {
            paginationSwitchDown: "fa-solid fa-circle-arrow-down",
            paginationSwitchUp: "fa-solid fa-circle-arrow-up",
            refresh: "fa-solid fa-arrows-rotate",
            toggleOff: "fa-solid fa-toggle-off",
            toggleOn: "fa-solid fa-toggle-on",
            columns: "fa-solid fa-table-columns",
            fullscreen: "fa-solid fa-maximize",
            detailOpen: "fa-solid fa-plus",
            detailClose: "fa-solid fa-minus",
        },        
        paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
        paginationNextText: "<i class=\"fa fa-play\"></i>",
        formatNoMatches: function () {
            return '<span class="noMatches">No data found</span>';
        },
    });
    
}


function ajaxInsertUpdateDocument() {
    
    var json = new Array();
    json.push({
        Id: $('#Id').val(),
        IdCargo: $('#CargoID').val(),
        DocumentDate: $('#inp-doc-date').val(),
        DocumentName: $('#DocumentName').val()
    });
    $.ajax({
        url: '/EMCS/CargoDocumentInsert',
        type: 'POST',
        data: {
            data: json
        },
        cache: false,
        async: false,
        success: function (data, response) {
            swalfire.success({ 
                title: "SUCCESS !", body: 'Data Has Been Saved' 
            }).then(() => {
                refreshTableCargoDocument();
            });
        },
        error: function (e) {
            swalfire.error({ title: "ERROR !", body: 'Something went wrong! Fail Update Data' });
        }
    })

}
function CargoDocumentConvert(data) {
    var array = new Array();
    $.each(data, function (index, element) {
        var arraydata = {
            Id: element.Id,
            Cargoid: element.IdCargo,
            DocumentDate: moment(element.DocumentDate).format("DD MMM YYYY"),
            DocumentName: element.DocumentName,
            Filename: element.Filename
        }
        array.push(arraydata);
    })
    return array;
}

$("#documentAddButton").on('click', function () {
    
    $('#Id').val(0);
    $('#DocumentName').val(null);
})

$("#listgetforview").on('click', function () {
    
    get_cargodocumentviewlist();
})

function refreshTableCargoDocument() {
    $tableDocuments.bootstrapTable('refresh');
}

function get_cargodocumentlist(params) {
    $.ajax({
        url: '/EMCS/GetCargoDocumentList',
        type: 'POST',
        data: {
            Cargoid: $('#CargoID').val(),
        },
        cache: false,
        async: false,
        success: function (data, response) {
            var _convert = CargoDocumentConvert(data);
            params.success(_convert);
        },
        error: function (e) {
            swalfire.error({ title: "ERROR !", body: 'Something went wrong! Fail Get Data' });
        }
    })
}

$("#btnAddItem").on('click', function () {
    $('#DocumentName').val() = null;
})
$("#btnAddDocument").on("click", function () {
    
    var id = $("#CargoID").val();

    if ($("#CargoID").val() == null || $("#CargoID").val() == 0) {
        swalfire.error({ title: "ERROR !", body: 'Cargo Id Not Found, Please save as Draft before Add Document' });
        return false;
    }
    else {
        ajaxInsertUpdateDocument();
    }


})

//******************************************Get For Only View Document*********************************************//
window.operateEventRightForView = {
    'click .download': function (e, value, row) {
        location.href = "/EMCS/DownloadCargoDocument/" + row.Id;
    },
    'click .showDocument': function (e, value, row) {
        document.getElementById('framePreview').src = myApp.fullPath + "Upload/EMCS/Cargo/" + row.Id + '/' + row.Filename;
    }
};
$tableDocuments1 = $('#tableCargoDocuments1');
var columnDocument1 = [
    {
        field: '',
        title: 'Action',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (data, row, index) {
            return "-";
        },

    },
    {
        field: 'Id',
        title: 'No',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true,
        visible: false
    },
    {
        field: 'Cargoid',
        title: 'Cargo No',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true,
        visible: false
    },
    {
        field: 'DocumentDate',
        title: 'Date',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (data, row, index) {
            return moment(data).format("DD MMM YYYY");
        }
    },
    {
        field: 'DocumentName',
        title: 'Document Name',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Filename',
        title: 'Attachment',
        align: 'center',
        valign: 'center',
        halign: "center",
        class: 'text-nowrap',
        sortable: true,
        events: operateEventRightForView,
        formatter: function (data, row) {
            if (row.Filename !== "") {
                var openDiv = "<div class='btn-group'>";
                var btnDownload = "<button class='btn-action btn-amber download with-tooltip' tooltip-data='Download' type='button'><i class='fa-solid fa-download'></i></button>";
                var btnPreview = "<button class='btn-action btn-blue showDocument with-tooltip' tooltip-data='Preview' type='button' data-toggle='modal' data-target='#myModalUploadPreview'><i class='fa fa-file-pdf-o'></i></button>";
                var closeDiv = "</div>";
                return [openDiv, btnDownload, btnPreview, closeDiv].join(' ');                
            } else {
                return "-";
            }
        },
        class: 'text-nowrap'
    }];
$tableDocuments1.bootstrapTable({
    columns: columnDocument1,
    cache: false,
    search: false,
    striped: false,
    clickToSelect: true,
    reorderableColumns: true,
    toolbar: '.toolbarDocument',
    toolbarAlign: 'left',
    onClickRow: selectRow,
    showColumns: true,
    showRefresh: false,
    smartDisplay: false,
    pagination: true,
    sidePagination: 'client',
    pageSize: '5',
    loadingFontSize: "16px",
    icons: {
        paginationSwitchDown: "fa-solid fa-circle-arrow-down",
        paginationSwitchUp: "fa-solid fa-circle-arrow-up",
        refresh: "fa-solid fa-arrows-rotate",
        toggleOff: "fa-solid fa-toggle-off",
        toggleOn: "fa-solid fa-toggle-on",
        columns: "fa-solid fa-table-columns",
        fullscreen: "fa-solid fa-maximize",
        detailOpen: "fa-solid fa-plus",
        detailClose: "fa-solid fa-minus",
    },
    paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
    paginationNextText: "<i class=\"fa fa-play\"></i>",
    formatNoMatches: function () {
        return '<span class="noMatches">No data found</span>';
    },
});
function get_cargodocumentviewlist() {
    //$tableDocuments1 = $('#tableCargoDocuments1');
    $.ajax({
        url: '/EMCS/GetCargoDocumentList',
        type: 'POST',
        data: {
            Cargoid: $('#CargoID').val(),
        },
        cache: false,
        async: false,
        success: function (data, response) {
            var convert = CargoDocumentConvert(data);
            convert.Id = 0;
            if (convert.length > 0) {
                $tableDocuments1.bootstrapTable('removeAll');
                $tableDocuments1.bootstrapTable('load', convert);
                $tableDocuments1.bootstrapTable('remove', convert.Id);
                //$tableDocuments.bootstrapTable('refresh');
            } else {
                $tableDocuments1.bootstrapTable('removeAll');
            }
            convert.Id = 0;
        },

        error: function (e) {
            swalfire.error({ title: "ERROR !", body: 'Something went wrong! Fail Get Data' });
        }

    })

}
