var $table = $('#table-unifikasi');
var _dataSelection = [];
var Role = $('#Role').val();

//if (($('#Role').val() !== "Administrator,POSTTAX")) {
//    $('#idcabang').hide();
//    $('#RevNo').hide();
//}

$(document).ready(function () {
    $('.select2').select2();
    GetVendor();
    GetCabang();
    GetNoBUPOT();
    GetInvoiceNo();
    GetRevNo();
    GetTahunPajak();
    GetMasaPajak();
    InitCheckboxEvents();
    initTableUnifikasi();
})
function GetVendor() {
    $("#VendorName").select2({
        placeholder: 'Vendor Name',
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: 'GetVendorNameUnifikasi',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.id;
                    obj.text = obj.text;
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });   
}
function GetCabang() {
    $("#OrganizationName").select2({
        placeholder: 'Cabang',
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: 'GetCabang',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.id;
                    obj.text = obj.text
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}
function GetNoBUPOT() {
    $("#NoBuktiPotong").select2({
        placeholder: 'No Bukti Potong',
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: 'GetBUPOTNo',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.id;
                    obj.text = obj.text
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}
function GetInvoiceNo() {
    $("#InvoiceNo").select2({
        placeholder: 'Invoice No',
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: 'GetInvoiceNo',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.id;
                    obj.text = obj.text
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}
function GetRevNo() {
    $("#RevNo").select2({
        placeholder: 'Rev No',
        ajax: {
            url: 'GetRevNo',
            async: false,
            dataType: 'json',

            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.id;
                    obj.text = obj.text
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}
function GetTahunPajak() {
    $("#TahunPajak").select2({
        placeholder: 'Tahun Pajak',
        ajax: {
            url: 'GetTahunPajak',
            async: false,
            dataType: 'json',

            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.id;
                    obj.text = obj.text
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}
function GetMasaPajak() {
    $("#MasaPajak").select2({
        placeholder: 'Masa Pajak',
        ajax: {
            url: 'GetMasaPajak',
            async: false,
            dataType: 'json',

            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.id;
                    obj.text = obj.text
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}
function download() {
    window.open("/Content/Unifikasi/Manual/UserManual_EUnifikasi.PDF", "_blank");
}
function InitDateRange() {
    $('.masaPajak').daterangepicker({
        opens: 'right',
        locale: {
            format: 'MMM.YYYY'
        },

    }, function (start, end) {
        console.log('start', start._d);
        var start_date = moment(start._d).format("MM.YYYY");
        var end_date = moment(end._d).format("MM.YYYY");

        $('.masaPajak').val(start_date + '-' + end_date);
    });
    //$('.masaPajak').val(moment(now).format("DD.MM.YYYY") + '-' + moment(now).format("DD.MM.YYYY"));
    $('.masaPajak').val('');
}

function initTableUnifikasi() {
    $table.bootstrapTable('destroy');
    $table.bootstrapTable({
        url: "GetUnifikasi",
        pagination: true,
        serverSort: true,
        sidePagination: "server",
        pageSize: 5,
        pageList: [50, 100, 250, 500, 1000, 2000],
        sortOrder: 'desc',
        responseHandler: "responseHandler",
        onLoadSuccess: function (resp) {
            UpdateDataPageNumber(resp.rows);
        },
        queryParams: function (p) {
            jQuery.ajaxSettings.traditional = true;
            var dariMasa = null;
            var keMasa = null;
            if ($('#masaPajak').val()) {
                dariMasa = moment($("#masaPajak").data("daterangepicker").startDate._d).format("YYYYMM") ?? "";
                keMasa = moment($("#masaPajak").data("daterangepicker").endDate._d).format("YYYYMM") ?? "";
            }
            return {
                Limit: p.limit,
                Offset: p.offset,
                Sort: p.sort,
                Order: p.order,

                Cabang: $("#OrganizationName").val(),
                Vendor: $("#VendorName").val(),
                NoBuktiPotong: $("#NoBuktiPotong").val(),
                Nomordokumen1: $("#InvoiceNo").val(),
                TahunPajak: $("#TahunPajak").val(),
                MasaPajak: $("#MasaPajak").val(),
                RevNo: $("#RevNo").val(),
                DariMasa: dariMasa,
                KeMasa: keMasa,
            };
        },
        columns: [
            {
                field: 'state',
                checkbox: true,
                align: 'center',
                valign: 'middle',
            },
            {
                title: 'Action',
                field: 'ID',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
                formatter: function (data, row, index) {
                    if (row.Path)
                        return `<button class="btn btn-light btn-xs" onClick ="DownloadFileUpload('${row.FileNameOri}', '${row.Path}')" title="Download" type="button"><i class="fa fa-download" title="Download"></i></button>`;

                    return ''
                }
            },
            {
                title: 'Cabang',
                field: 'Cabang',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Nama Vendor',
                field: 'NamaVendor',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Tahun Pajak',
                field: 'TahunPajak',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Masa Pajak',
                field: 'MasaPajak',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'No Bupot',
                field: 'NoBUPOT',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Rev Bupot',
                field: 'Pembetulan',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Status Bupot',
                field: 'StatusBUPOT',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },            
            {
                title: 'Tanggal Pemotongan',
                field: 'TanggalPemotongan',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Message',
                field: 'Message',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Penghasilan Bruto',
                field: 'PenghasilanBruto',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
                formatter: currencyFormatter,
            },
            {
                title: 'Invoice No',
                field: 'Nomordokumen1',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
            {
                title: 'Tannggal Invoice ',
                field: 'Tgldokumen1',
                class: 'text-nowrap text-center',
                halign: 'center',
                align: 'left',
                width: '450',
                sortable: true,
            },
        ]
    });
}

function search() {
    initTableUnifikasi();
}

function clearSearchFilter() {
    //$("#NoBuktiPotong").val('');
    //$("#InvoiceNo").val('');
    //$("#TahunPajak").val('');
    //$("#MasaPajak").val('');
    //initTableUnifikasi();
    location.reload();
}

function DownloadFileUpload(fileName, path) {
    var url = `/Post/DownloadFileUnifikasi?fileName=${fileName}&path=${path}`;
    window.open(url, '_blank');
}

function DownloadMultiFile() {
    var ids = GetIdSelections();
    if (ids.length == 0) {
        swalWarning("No bupot selected");
        return;
    }
    $.ajax({
        url: "/Post/ThrowDownloadUnifikasiId",
        contentType: 'application/json;charset=utf-8',
        type: 'json',
        method: 'POST',
        data: '{id: ' + JSON.stringify(ids) + '}',
        success: function (guid) {
            window.open('/POST/DownloadMultiFileUnifikasi?guid=' + guid, '_blank');
        },
        cache: false
    });
}


function InitCheckboxEvents() {
    $table.on('check.bs.table uncheck.bs.table check-all.bs.table uncheck-all.bs.table', function () {
        ClearDataCurrentPage();
        GetSelectionCurrentPage();
    });
}

function GetSelectionCurrentPage() {
    $.map($table.bootstrapTable('getSelections'), function (row) {
        _dataSelection.push({
            "ID": row.ID,
            "Page": $table.bootstrapTable('getOptions').pageNumber
        });
    });
}

function ClearDataCurrentPage() {
    var dataPage = _dataSelection.filter((_dataSelection) => {
        return _dataSelection.Page == $table.bootstrapTable('getOptions').pageNumber
    });
    $.each(dataPage, function (i, value) {
        var index = _dataSelection.findIndex(obj => obj.ID == value.ID);
        _dataSelection.splice(index, 1);
    });
}

function responseHandler(res) {
    var _selections = _dataSelection.map((_dataSelection) => {
        return _dataSelection.ID
    });

    $.each(res.rows, function (i, row) {
        row.state = $.inArray(row.ID, _selections) !== -1;
    });
    return res;
}

function UpdateDataPageNumber(_data) {
    var _dataCbu = _data.map((_data) => {
        return _data.ID
    });


    $.each(_dataSelection, function (index, row) {

        if ($.inArray(row.ID, _dataCbu) >= 0) {
            _dataSelection[index].Page = $table.bootstrapTable('getOptions').pageNumber;
        }

    });
}

function GetIdSelections() {
    return _dataSelection.map((_dataSelection) => {
        return _dataSelection.ID
    });
}

function formatMoney(amount, decimalCount = 2, decimal = ".", thousands = ",") {
    try {
        decimalCount = Math.abs(decimalCount);
        decimalCount = isNaN(decimalCount) ? 2 : decimalCount;

        const negativeSign = amount < 0 ? "-" : "";

        let i = parseInt(amount = Math.abs(Number(amount) || 0).toFixed(decimalCount)).toString();
        let j = (i.length > 3) ? i.length % 3 : 0;

        return negativeSign + (j ? i.substr(0, j) + thousands : '') + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + thousands) + (decimalCount ? decimal + Math.abs(amount - i).toFixed(decimalCount).slice(2) : "");
    } catch (e) {
        console.log(e)
    }
}

function swalWarning(message) {
    swal({
        title: "Warning",
        text: message,
        type: "warning",
        showCancelButton: false,
        focusConfirm: false,
        confirmButtonColor: "#00c0ef",
        confirmButtonText: "OK",
        //cancelButtonText: "No",
        showCloseButton: false,

    }, function (isConfirm) {
        if (isConfirm) {
            return;
        }
    })
}

function swalError(message) {
    swal({
        title: "Failed",
        text: message,
        type: "error",
        showCancelButton: true,
        focusConfirm: false,
        confirmButtonColor: "#00c0ef",
        confirmButtonText: "OK",     
        showCloseButton: false

    }, function (isConfirm) {
        if (isConfirm) {
            return;
        }
    })
}