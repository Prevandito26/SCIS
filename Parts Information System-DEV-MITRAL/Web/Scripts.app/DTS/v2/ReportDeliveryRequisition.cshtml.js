$table = $('#tableDeliveryRequisition');
$searchInput = $("#txtSearchData").val();
function statusFormatter(str, index, row) {
    color = '';
    icon = '';
    text = formatUpperCase(str);
    switch (str) {
        case 'Delayed':
            color = 'danger';
            //icon = 'fa fa-times';
            break;
        case 'Risk Of Delayed':
            color = 'warning';
            //icon = 'fa fa-edit';
            break;
        case 'On Schedule':
            color = 'primary';
            //icon = 'fa fa-paper-plane';
            break;
        default:
            color = 'default';
            //icon = 'fa fa-file';
            break;
    }
    return "<div class='label label-" + color + "' style='width:100px;'>" + "<i class='" + icon + "'></i> " + text + "</div>";
}
$(document).ready(function () {
    $("#searchSerialNumber").select2({
        placeholder: "Select a Serial Number",
        minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetSNOption",
            type: "POST",
            data: function (params) {
                return {                   
                    key: params.term
                };
            },
            dataType: 'json',
            processResults: function (data) {
                // Tranforms the top-level key of the response object from 'items' to 'results'
                console.log(data);
                var list = [];
                for (var i = 0; i < data.length; i++) {
                    list.push(data[i]);
                }

                return {
                    results: $.map(data, function (list) {
                        return {
                            text: list.SerialNumber,
                            id: list.SerialNumber
                        };
                    })
                };
            }
        }
    })


});
function activityFormatter(str, index, row) {
    color = '';
    text = formatUpperCase(str);
    switch (str) {
        case 'DR Creation':
            color = 'default';
            icon = 'fa fa-file-medical';
            break;
        case 'Preparation':
            color = 'default';
            icon = 'fa fa-hourglass-half';
            break;
        case 'Pick Up':
            color = 'default';
            icon = 'fa fa-truck-pickup';
            break;
        case 'Instransit':
            color = 'default';
            icon = 'fa fafa-shipping-fast';
            break;
        case 'POD':
            color = 'default';
            icon = 'fa fa-handshake';
            break;
        case 'Rejected':
            color = 'danger';
            icon = 'fa fa-ban';
            break;
        default:
            color = 'default';
            icon = 'fa fa-file';
            break;
    }
    return "<div class='label label-" + color + "' style='width:100px;'>" + "<i class='" + icon + "'></i> " + text + "</div>";
}
function ActionFormatter(value, row, index) {
    var htm = [];
    htm.push('<button class="view btn btn-info btn-xs"><i class="fa fa-eye"></i></button> ');
    if (row.Status === 'draft' || row.Status === 'revise') {
        if (allowUpdate === "True") htm.push('<button class="edit btn btn-primary btn-xs"><i class="fa fa-edit"></i></button> ');
        if (row.Status !== "complete") {
            if (allowDelete === "True") htm.push('<button class="remove btn btn-danger btn-xs"><i class="fa fa-trash"></i></button> ');
        }
    }
    return htm.join('');
}
function showModal() {
    $("#myModalRequest").modal("show");
}

function hideModal() {
    $("#myModalRequest").modal("hide");
}

function loadTable() {
    window.pis.table({
        objTable: $table,
        urlSearch: '/DTS/ReportDeliveryRequisitionPage',
        urlPaging: '/DTS/ReportDeliveryRequisitionPageXt',
        searchParams: {
            SerialNumber: $('#searchSerialNumber').val(),
            Activity: $('#filter-activity').val(),
            Status: '',
            requestor: true,
            StartDate: $('#StartDate').val(),
            EndDate: $('#EndDate').val(),
        },
        autoLoad: true
    });
}

var columnList = [
    [
        {
            field: 'RowNo',
            title: 'NO.',
            halign: 'center',
            align: 'center',
            rowspan: 2,
            class: 'text-nowrap',
            //filterControl: "input",
            sortable: true
        },
        {
            field: 'KeyCustom',
            title: 'DR NO.',
            halign: 'center',
            align: 'center',
            rowspan: 2,
            class: 'text-nowrap',
            //filterControl: "input",
            sortable: true
        },
        {
            field: 'Activity_DR',
            title: 'ACTIVITY',
            halign: 'center',
            align: 'left',
            formatter: activityFormatter,
            rowspan: 2,
            class: 'text-nowrap',
            sortable: true
        },        
        {
            field: 'AreaOrigin',
            title: 'AREA',
            halign: 'center',
            align: 'left',
            class: 'text-nowrap',
            rowspan: 2,
            //filterControl: "input",
            formatter: formatUpperCase,
            sortable: true
        },
        {
            field: 'Unit',
            title: 'CATEGORY',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            //filterControl: "select",
            sortable: true
        },      
        {
            field: 'DINo',
            title: 'DI NUMBER',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            //filterControl: "select",
            sortable: true
        },
        {
            field: 'DIDateSAP',
            title: 'DI DATE',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            //filterControl: "select",
            sortable: true
        },        
        {
            field: '',
            title: 'REQUESTER',
            halign: 'center',
            colspan: 3,
            align: 'left',
            class: 'text-nowrap'
        },
        {
            field: 'UpdateDate',
            title: 'DI CONFIRM TO WHS & FWD',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            formatter: formatDateBT,
            //filterControl: "select",
            sortable: true
        },
        {
            field: 'ExpectedTimeLoading',
            title: 'PICK UP PLAN DATE',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            formatter: formatDateBT,
            //filterControl: "select",
            sortable: true
        },
        {
            field: 'Model',
            title: 'MODEL',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'Batch',
            title: 'BATCH',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'SerialNumber',
            title: 'SERIAL NO',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },       
        {
            field: 'CustName',
            title: 'CUSTOMER',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'Origin',
            title: 'ORIGIN',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'CustAddress',
            title: 'DESTINATION',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'Vendor',
            title: 'FORWARDER',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'Moda',
            title: 'MODA',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'UnloadingBy',
            title: 'UNLOADING BY',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true
        },
        {
            field: 'PickUpStatusId',
            title: 'STATUS PICK UP',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            sortable: true,
            formatter: function (row, data, index) {
                return `<select id="${data.RowNo}_${data.ID}_PickUpStatusId"  class="Select2PickUpStatus form-control gosearch">`
            }
        },
        //{
        //    field: 'ExpectedTimeLoading',
        //    title: 'ETD',
        //    halign: 'center',
        //    align: 'left',
        //    class: 'text-nowrap',
        //    rowspan: 2,
        //    sortable: true,
        //    filterControl: "datepicker",
        //    filterDatepickerOptions: {format: 'yyyy-mm-dd'},
        //    formatter: formatDateBT,
        //},
    ],
    [
        {
            field: 'ReqName',
            title: 'NAME',
            halign: 'center',
            class: 'text-nowrap',
            align: 'left',
            //filterControl: "input",
            formatter: formatUpperCase,
            sortable: true
        },
        
        {
            field: 'CreateD',
            title: 'DATE',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            formatter: formatDateBT,
            //filterControl: "input",
            sortable: true
        },
        {
            field: 'CreateT',
            title: 'TIME',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            //filterControl: "input",
            sortable: true
        },
    ]
];
$(function () {
    $table.bootstrapTable({
        cache: false,
        pagination: true,
        search: false,
        striped: true,
        clickToSelect: true,
        sidePagination: 'server',
        showColumns: false,
        showRefresh: true,
        smartDisplay: false,
        pageSize: '10',
        //filterControl: true,
        formatNoMatches: function () {
            return '<span class="noMatches">-</span>';
        },
        onExpandRow: function (index, row, $detail) {
            $detail.html('<span class="text-center" style="font-size:16px;"><i class="fa fa-spinner fa-pulse fa-fw"></i></span> Loading, please wait...');
            $.ajax({
                url: "/DTS/PartialListDetail",
                dataType: "html",
                method: 'GET',
                data: { InboundID: row.AjuNo },
                success: function (resultHtml) {
                    $detail.html(resultHtml);
                },
                error: function (e) {
                    $detail.html("Data not found");
                }
            });
        },
        columns: columnList
    });
  
    loadTable();
    $("#btnExportDR").click(function () {
        var options = $table.bootstrapTable('getOptions');
        enableLink(false);
        $.ajax({
            url: "/DTS/DownloadReportDR",
            type: 'GET',
            data: {
                Activity: $('#filter-activity').val(),
                Status: '',
                filterColumns: options.valuesFilterControl,
                StartDate: $('#StartDate').val(),
                EndDate: $('#EndDate').val(),
            },
            success: function (guid) {
                enableLink(true);
                window.open('/DTS/DownloadToExcelReportDR?guid=' + guid, '_blank');
            },
            cache: false
        });
    });

    $('#BtnFilter').click(function (e) {
        console.log(e);
        loadTable();
    });
});

$('#tableDeliveryRequisition').on('post-body.bs.table', function (field, value, row, $element) {
    $.getJSON(myApp.root + 'DTS/getMasterPickUpStatus', function (json) {
        $(".Select2PickUpStatus").select2({
            placeholder: "Select Pickup Status",

            data: json.result,
            width: "100%",
        }).on("select2:select", function (obj) {
            var idSelect2 = obj.target.id;
            HeaderId = idSelect2.replace("_PickUpStatusId", "");
            var dataSelectedDoc = $('#' + idSelect2).select2('data');
            var dataSelected = dataSelectedDoc.map(function (item) {
                return item['id'];
            });
            dataSelected = dataSelected.toString();

            $.post(myApp.root + "DTS/UpdatePickUpStatus?HeaderId=" + HeaderId + "&dataselected=" + dataSelected + "")
                .then(function (data) {
                    loadTable();
                    //$('#tableDeliveryRequisition').bootstrapTable('refresh');
                    return;
                })
        })

        if (value.length != 0) {
            value.forEach(function (element) {
                if (value.length != 0) {
                    value.forEach(function (element) {
                        if (element.PickUpStatusId != null) {
                            $('#' + element.ID + '_PickUpStatusId').val(element.PickUpStatusId).trigger('change');
                        }
                    });
                }
            });
        }
        //if (value.length != 0) {
        //    value.forEach(function (element) {
        //        $.getJSON(myApp.root + "DTS/GetSelectVendorByHeaderId?HeaderId=" + element.HeaderID + "&RefItemId=" + element.RefItemId, function (data) {
        //            var dataMapItem = data.result.map(function (item) {
        //                return item['id'];
        //            });
        //            $('#' + element.RefItemId + '_PickUpStatusId').val(dataMapItem).trigger('change');

        //        });
        //    });
        //}
    });

}).on('click-row.bs.table', function (e, row, $element) {

});

$('#tableDeliveryRequisition').on('post-body.bs.table', function (field, value, row, $element) {
    $.getJSON(myApp.root + 'DTS/getMasterPickUpStatus', function (json) {
        $(".Select2PickUpStatus").select2({
            placeholder: "Select Pickup Status",

            data: json.result,
            width: "100%",
        }).on("select2:select", function (obj) {
            var idSelect2 = obj.target.id;
            HeaderId = idSelect2.replace("_PickUpStatusId", "");
            var dataSelectedDoc = $('#' + idSelect2).select2('data');
            var dataSelected = dataSelectedDoc.map(function (item) {
                return item['id'];
            });
            dataSelected = dataSelected.toString();

            $.post(myApp.root + "DTS/UpdatePickUpStatus?HeaderId=" + HeaderId + "&dataselected=" + dataSelected + "")
                .then(function (data) {
                    loadTable();
                    //$('#tableDeliveryRequisition').bootstrapTable('refresh');
                    return;
                })
        })

        if (value.length != 0) {
            value.forEach(function (element) {
                if (value.length != 0) {
                    value.forEach(function (element) {
                        if (element.PickUpStatusId != null) {
                            $('#' + element.RowNo + '_' + element.ID + '_PickUpStatusId').val(element.PickUpStatusId).trigger('change');
                        }
                    });
                }
            });
        }
        //if (value.length != 0) {
        //    value.forEach(function (element) {
        //        $.getJSON(myApp.root + "DTS/GetSelectVendorByHeaderId?HeaderId=" + element.HeaderID + "&RefItemId=" + element.RefItemId, function (data) {
        //            var dataMapItem = data.result.map(function (item) {
        //                return item['id'];
        //            });
        //            $('#' + element.RefItemId + '_PickUpStatusId').val(dataMapItem).trigger('change');

        //        });
        //    });
        //}
    });

}).on('click-row.bs.table', function (e, row, $element) {

});
