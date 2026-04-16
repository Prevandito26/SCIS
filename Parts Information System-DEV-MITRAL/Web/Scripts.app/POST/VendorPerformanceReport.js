$tableVendorPerformance = $('#table-vendorPerformance');
$tableFeedbackFromVendor = $('#table-FeedbackFromVendor');
var baseUrl = location.origin;
var _deliveryDateStart = "", _deliveryDateEnd = "", _category = "";
var performanceData = new Object();


function showLoading() {
    $("#loadingModal").modal({ backdrop: 'static', keyboard: false });
    $("#loadingModal").modal("show");
}

function closeLoading() {
    $("#loadingModal").modal("hide");
}

$(document).ready(function () {

    //region init fill param
    $('.select2').select2();
    InitDateRangePODate();
    InitDateRangedeliveryDate();
    InitSelect2MasterArea();
    InitSelect2MasterBussinessArea();
    InitSelect2Branch();
    InitSelect2VendorName();
    InitSelect2MasterVendor();
    InitSelect2MasterPurchasingDoc();
    InitSelect2MasterPerformanceVendorBy();
    InitSelect2MasterPerformanceVendorBy1();
    InitSelect2MasterPurchasingDocCategory();
    InitTabelVendorPerformance();

});

function InitSelect2MasterPurchasingDoc() {

    $('#select2PoDocType').select2({
        placeholder: "PO Type",
        multiple: true,
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterPurchasingDoc',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitTabelVendorPerformance() {
    $tableVendorPerformance.bootstrapTable({
        url: '/Post/GetListVendorPerformance',
        toolbar: '.toolbar',
        queryParams: function (params) {
            // Add your custom parameters here
            var param = SearchParameters(params);
            return param;
        },
        height: 600,
        cache: false,
        columns: [
            [
                {
                    field: 'No',
                    title: 'No',
                    rowspan: 2,
                    valign: 'middle',
                    align: 'center',
                    formatter: runningFormatterNoPaging
                },
                {
                    field: 'VendorName',
                    title: 'Vendor Name',
                    rowspan: 2,
                    class: 'text-nowrap',
                    halign: 'center',
                    valign: 'middle',
                    align: 'left',
                    sortable: true
                },
                {
                    field: 'TotalOrder',
                    title: 'Total PO',
                    rowspan: 2,
                    valign: 'middle',
                    align: 'center',
                    sortable: true
                },
                {
                    field: 'TotalPerformance',
                    title: 'Total Item PO',
                    rowspan: 2,
                    valign: 'middle',
                    align: 'center',
                    sortable: true
                },
                { title: 'Total Performance', valign: 'middle', align: 'center', colspan: 3 },
                { title: 'Total Days', valign: 'middle', align: 'center', colspan: 2 },
                { title: 'Average Days', valign: 'middle', align: 'center', colspan: 2 },
                { title: 'Performance', valign: 'middle', align: 'center', colspan: 2 },
                { title: 'Performance', valign: 'middle', align: 'center', colspan: 2 },
                { title: 'Amount', field: 'Amount', sortable: true, rowspan: 2, formatter: currencyFormatter, valign: 'middle', align: 'center' },
                {
                    title: 'Sent To <br> Vendor',
                    rowspan: 2,
                    valign: 'middle',
                    align: 'center',
                    formatter: function (data, row, index) {
                        var htm = "<button title='Sent' alt='Sent to Vendor' data-toggle='tooltip' data-placement='top' class='btn btn-xs btn-default SentToVendor'><i class='fa fa-upload'</i></button>";
                        return htm;
                    },
                    events: operateEventHeader
                },
                {
                    title: 'Feedback <br> From Vendor',
                    rowspan: 2,
                    valign: 'middle',
                    align: 'center',
                    formatter: function (data, row, index) {
                        var htm = "<button title='Sent' alt='Sent to Vendor' data-toggle='tooltip' data-placement='top' class='btn btn-xs btn-default FeedbackList'><i class='fa fa-inbox'</i></button>";
                        return htm;
                    },
                    events: operateEventHeader
                },
                {
                    checkbox: 'true',
                    valign: 'middle',
                    align: 'center',
                    rowspan: 2
                },
            ],
            [
                {
                    field: 'TotalGood',
                    title: 'Good',
                    sortable: true,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    field: 'TotalMeet',
                    title: 'Meet',
                    sortable: true,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    field: 'TotalPoor',
                    title: 'Poor',
                    sortable: true,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    field: 'TotalAccelerate',
                    title: 'Good',
                    sortable: true,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    field: 'TotalDelay',
                    title: 'Poor',
                    sortable: true,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    title: 'Good',
                    sortable: true,
                    formatter: GetAverageAccelerateOfDay,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    title: 'Poor',
                    sortable: true,
                    formatter: GetAverageDelayOfDay,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    title: '%of Performance',
                    formatter: GetPercentGoodPerformance,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    field: 'Good',
                    title: 'Good',
                    valign: 'middle',
                    align: 'center'
                },
                {
                    title: '%of Performance',
                    formatter: GetPercentPoorPerformance,
                    valign: 'middle',
                    align: 'center'
                },
                {
                    field: 'Poor',
                    title: 'Poor',
                    valign: 'middle',
                    align: 'center'
                }
            ]
        ]
    });
}

function InitTableFeedbackFromVendorGet(VendorId) {
    $tableFeedbackFromVendor.bootstrapTable('destroy');
    $tableFeedbackFromVendor.bootstrapTable({
        detailView: false,
        pagination: true,
        pageSize: 10,
        pageList: [5, 10, 25, 50, 100, 200],
        url: '/post/GetFeedbackFromVendorByVendorId',
        queryParams: function (params) {
            var query = {
                VendorId: VendorId,
            }
            return query;
        },
        responseHandler: function (res) {
            return res.result;
        },

        columns: [
            {
                field: 'No',
                title: 'No',
                valign: 'middle',
                align: 'center',
                formatter: runningFormatterNoPaging
            },
            {
                width: '400',
                widthUnit: 'px',
                title: 'Letter Number',
                field: 'LetterNumber',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
            },
            {
                width: '400',
                widthUnit: 'px',
                title: 'Letter Type',
                field: 'LetterType',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
            },
            {
                width: '300',
                widthUnit: 'px',
                title: 'Period',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                formatter: GetPeriodPerformance

            },
            {
                title: 'PIC',
                field: 'Pic',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Submited Date',
                field: 'SubmitDate',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Total Item PO',
                field: 'TotalItemPo',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Total Item Good',
                field: 'TotalGood',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Total Item Meet',
                field: 'TotalMeet',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Total Item Poor',
                field: 'TotalPoor',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Percentage Good',
                field: 'PercentageGood',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Percentage Poor',
                field: 'PercentagePoor',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'File',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110',
                formatter: function (data, row, index) {
                    var htm = "";
                    return "<button title='Sent' alt='Sent to Vendor' data-toggle='tooltip' data-placement='top' class='btn btn-xs btn-default ViewReportDoc'><i class='fa fa-eye'</i></button>";
                },
                events: operateEventHeader
            },
            {
                title: 'Problem Root Caused',
                field: 'ProblemRootCaused',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Correcting Action',
                field: 'CorrectingAction',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Improvement Action Plan',
                field: 'ImprovementActionPlan',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Improvement Timeplan',
                field: 'ImprovementTimeplan',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Feedback By',
                field: 'FeedbackByName',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Position',
                field: 'Position',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Feedback Date',
                field: 'FeedbackDate',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
        ]

    });
}


window.operateEventHeader = {
    'click .SentToVendor': function (e, value, row, index) {
        var goodPerformance = ((row.TotalMeet + row.TotalGood) / row.TotalPerformance) * 100;
        var performance = goodPerformance < 80 ? ' (POOR)' : ' (GOOD)';
        $("#PrevPeriod").text(formateDateMonthYear2(_deliveryDateStart));
        $("#PrevVendorName").text(row.VendorName);
        $("#PrevPerformance").text(goodPerformance.toFixed(2).toString() + '%' + performance);
        $("#PrevTotalItem").text(row.TotalPerformance);
        $("#PrevTotalGood").text(row.TotalGood);
        $("#PrevTotalMeet").text(row.TotalMeet);
        $("#PrevTotalPoor").text(row.TotalPoor);
        performanceData = row;
        performanceData.PeriodFrom = _deliveryDateStart
        performanceData.PeriodTo = _deliveryDateEnd
        $("#modalSentToVendor").modal("show");
    },

    'click .FeedbackList': function (e, value, row, index) {
        var data = $("#table-inprogress").bootstrapTable("getData");
        InitTableFeedbackFromVendorGet(row.VendorId)
        $tableFeedbackFromVendor.bootstrapTable('refresh');
        $("#modalFeedbackFromVendor").modal("show");
    },

    'click .ViewReportDoc': function (e, value, row, index) {
        //url = baseUrl + `/Post/ViewReportDoc?id=${row.Id}`
        url = baseUrl + `/Post/ExportWordToPDF?id=${row.Id}`

        return window.open(url, '_blank');
    }
}

$("#btn-sentPerformance").click(function () {
    var currentDate = new Date();
    var isEnableDay = currentDate.getDate();
    var data = performanceData;

    if (data.PeriodFrom == "" || data.PeriodTo == "") {
        swal({
            title: "Warning!",
            text: "Please Search Data by Delivery Date!",
            type: "warning",
            confirmButtonText: "Close"
        });
        return false;
    }

    if (isEnableDay > 10) {
        swal({
            title: "Warning!",
            text: "Vendor performance submitted is only available at the beginning of each month from the 1st to the 10th!",
            type: "warning",
            confirmButtonText: "Close"
        });
        return false;
    }


    $.ajax({
        type: "POST",
        url: '/Post/SentPerformance',
        dataType: "json",
        data: {
            data: data,
            periodFrom: _deliveryDateStart,
            periodTo: _deliveryDateEnd,
            category: _category,
        },
        cache: false,


    }).done(function (result) {
        if (result.status == "SUCCESS") {
            swal({
                title: "SUCCESS",
                text: "Sent Performance Evaluation!",
                type: "success"
            }, function () {
                $('#modalSentToVendor').modal('toggle'); 
            });
        } else {
            swal({
                title: "FAILED ",
                text: "Sent Performance Evaluation! <br>" + result.message,
                type: "error"
            });
        }
    });

});

$("#btn-sentSelectedPerformance").click(function () {
    var selectedData = $('#table-vendorPerformance').bootstrapTable('getSelections');
    var currentDate = new Date();
    var isEnableDay = currentDate.getDate();
    var listData = [];
    if (_deliveryDateStart == "" || _deliveryDateEnd == "") {
        swal({
            title: "Warning!",
            text: "Please Search Data by Delivery Date!",
            type: "warning",
            confirmButtonText: "Close"
        });
        return false;
    }

    //if (isEnableDay > 10) {
    //    swal({
    //        title: "Warning!",
    //        text: "Vendor performance submitted is only available at the beginning of each month from the 1st to the 10th!",
    //        type: "warning",
    //        confirmButtonText: "Close"
    //    });
    //    return false;
    //}

    if (selectedData.length == 0) {
        swal({
            title: "Warning!",
            text: "Please Select Vendor at least one!",
            type: "warning",
            confirmButtonText: "Close"
        });
        return false;
    }



    selectedData.forEach(function (row) {
        listData.push({
            VendorName: row.VendorName,
            VendorId: row.VendorId,
            TotalOrder: row.TotalOrder,
            TotalPoor: row.TotalPoor,
            TotalMeet: row.TotalMeet,
            TotalGood: row.TotalGood,
            TotalPerformance: row.TotalPerformance,
        });
    });

    //listData = JSON.stringify({ 'listData': listData });

    $.ajax({
        type: "POST",
        url: '/Post/SentSelectedVendor',
        dataType: "json",
        data: {
            listData: listData,
            periodFrom: _deliveryDateStart,
            periodTo: _deliveryDateEnd,
            category: _category
        },
        cache: false,


    }).done(function (result) {
        if (result.status == "SUCCESS") {
            swal({
                title: "SUCCESS ",
                text: "Sent Performance Evaluation!",
                type: "success"
            });
        } else {
            swal({
                title: "FAILED ",
                text: "Sent Performance Evaluation! <br>" + result.message,
                type: "error"
            });
        }
    });

});

$("#btn-ViewDocReport").click(function () {
    var data = performanceData;
    var vendorName = data.VendorName;
    var totalPerformance = data.TotalPerformance;
    var totalGood = data.TotalGood;
    var totalMeet = data.TotalMeet;
    var totalPoor = data.TotalPoor;
    var periodFrom = _deliveryDateStart;
    var periodTo = _deliveryDateEnd;
    if (data.PeriodFrom == "" || data.PeriodTo == "") {
        swal({
            title: "Warning!",
            text: "Please Search Data by Delivery Date!",
            type: "warning",
            confirmButtonText: "Close"
        });
        return false;
    }
    var url = '/Post/ViewTempReportDoc/?vendorName=' + encodeURIComponent(vendorName)
        + '&totalPerformance=' + encodeURIComponent(totalPerformance)
        + '&totalGood=' + encodeURIComponent(totalGood)
        + '&totalMeet=' + encodeURIComponent(totalMeet)
        + '&totalPoor=' + encodeURIComponent(totalPoor)
        + '&periodFrom=' + encodeURIComponent(periodFrom)
        + '&periodTo=' + encodeURIComponent(periodTo);
    window.open(baseUrl + url);
    //window.location.href = baseUrl + url ;
});

$("#btn-exportToPDF").click(function () {
    var data = performanceData;
    if (data.PeriodFrom == "" || data.PeriodTo == "") {
        swal({
            title: "Warning!",
            text: "Please Search Data by Delivery Date!",
            type: "warning",
            confirmButtonText: "Close"
        });
        return false;
    }

    $.ajax({
        cache: false,
        type: "POST",
        url: '/Post/TempExportWordToPDF',
        async: false, 
        dataType: "json",
        data: {
            data: data,
            periodFrom: _deliveryDateStart,
            periodTo: _deliveryDateEnd,
            category: _category
        },
        cache: false,
        progress: function (e) {
            console.log(e);
            if (e.lengthComputable) {
                //var pct = (e.loaded / e.total) * 100;
                //pisProgressBar(pct, true);
            }
            else
                console.warn('Content Length not reported!');
        }
    }).done(function (result) {
        if (result != "Failed") {
            if (result.fileName != "") {
                //window.location.href = baseUrl + '/Post/DownloadPdf/?file=' + result.fileName;
                window.open(baseUrl + '/Post/DownloadPdf/?file=' + result.fileName, '_blank');
            } else {
                swal({
                    title: "Failed!",
                    text: "Document PDF is not exist!",
                    type: "warning",
                    confirmButtonText: "Close"
                });
            }
        } else {
            swal({
                title: "Failed!",
                text: result.Msg,
                type: "warning",
                confirmButtonText: "Close"
            });
            return false;
        }
    });
});

function RefreshSearchVendorPerformance() {
    $tableVendorPerformance.bootstrapTable("refresh");
}

function SentSelectedVendor() {

    var selectedData = $('#table-vendorPerformance').bootstrapTable('getSelections');
    var listData = [];

    selectedData.forEach(function (row) {
        listData.push({
            VendorName: row.VendorName,
            VendorId: row.id,
            TotalOrder: row.VendorId,
            TotalPoor: row.TotalPoor,
            TotalMeet: row.TotalMeet,
            TotalGood: row.TotalGood,
            TotalPerformance: row.TotalPerformance,
        });
    });

    listData = JSON.stringify({ 'listData': listData });

    if (_deliveryDateStart == "" || _deliveryDateEnd == "") {
        swal({
            title: "Warning!",
            text: "Please Search Data by Delivery Date!",
            type: "warning",
            confirmButtonText: "Close"
        });
        return false;
    }

    $.ajax({
        type: "POST",
        url: '/Post/SentSelectedPerformance',
        dataType: "application/json",
        data: {
            /*listData: listData,*/
            periodFrom: _deliveryDateStart,
            periodTo: _deliveryDateEnd,
        },
        cache: false,


    }).done(function (result) {
        if (result == "SUCCESS") {
            swalWarning('Failed Sent Performance Evaluation!');
        } else {
            swal({
                title: "Data Successfully Sent!",
                text: "Message!",
                type: "success"
            }, function () {
                $('#modalSentToVendor').modal('toggle');
            });
        }
    });
}

function GetPercentGoodPerformance(data, row, index, type) {
    var percentGood = ((row.TotalMeet + row.TotalGood) / row.TotalPerformance) * 100

    return '<span class="text-nowrap custom-header-cell" style="text-align: center; ">' + percentGood.toFixed(2) + '%</span>'
}

function GetPercentPoorPerformance(data, row, index, type) {
    var data = data;
    var percentPoor = (row.TotalPoor / row.TotalPerformance) * 100


    return '<span class="text-nowrap custom-header-cell" style="text-align: center;">' + percentPoor.toFixed(2) + '%</span>'
}

function GetAverageDelayOfDay(data, row, index, type) {
    var averageDay = 0;
    if (row.TotalDelay != 0) {
        averageDay = (row.TotalDelay / row.TotalPoor);
    }

    //return '<span class="text-nowrap custom-header-cell" style="text-align: center; width: 350px; ">' + averageDay.toFixed(2) + '</span>'
    return averageDay.toFixed(2)
}

function GetAverageAccelerateOfDay(data, row, index, type) {
    var averageDay = 0;
    if (row.TotalAccelerate != 0) {
        averageDay = (row.TotalAccelerate / row.TotalGood);
    }

    //return '<span class="text-nowrap custom-header-cell" style="text-align: center; width: 350px; ">' + averageDay.toFixed(2) + '</span>'
    return averageDay.toFixed(2)
}

function GetPeriodPerformance(data, row, index, type) {
    return formateDateMonthYear(row.PeriodFrom);
}

function formateDateMonthYear(PeriodDate) {
    const dateParts = PeriodDate.split('-');

    if (dateParts.length !== 3) {
        return 'Invalid date format';
    }

    const year = parseInt(dateParts[0], 10);
    const month = parseInt(dateParts[1], 10);

    if (month < 1 || month > 12) {
        return 'Invalid date';
    }

    const monthName = new Date(year, month - 1, 1).toLocaleDateString('en-US', { month: 'long' });
    const formattedDate = `${monthName} ${year}`;

    return formattedDate;
}

function formateDateMonthYear2(PeriodDate) {
     const dateParts = PeriodDate.split('/');

    if (dateParts.length !== 3) {
        return 'Invalid date format';
    }

    const year = parseInt(dateParts[2], 10);
    const month = parseInt(dateParts[1], 10);

    const monthName = new Date(year, month - 1, 1).toLocaleDateString('en-US', { month: 'long' });
    const formattedDate = `${monthName} ${year}`;

    return formattedDate;

}

function DownloadVendorPerformance() {
    showLoading();
    const params = {
        limit: 0,
        offset: 0
    };
    $.ajax({
        cache: false,
        //async: false,
        url: 'DownloadReportExcelVendorPerformance',
        method: 'GET',
        data: SearchParameters(params),
        success: function (res) {
            setTimeout(function () {
                closeLoading();
            }, 3000);
            url = "/POST/DownloadResultReportExcelSLA?guid=" + res
            window.open(url, '_blank');
        },
        error: function (err) {
            setTimeout(function () {
                closeLoading();
            }, 3000);
            swalSuccess(' failed Download!');
        }
    })
}



function SearchParameters(params) {
    var isHaveParam = "";
    var poDate = $(".poDate").val();
    var deliveryDate = $(".deliveryDate").val();
    var poDateStart = "", poDateEnd = "", deliveryDateStart = "", deliveryDateEnd = "";

    if (poDate != "") {
        poDateStart = dateFormatter($(".poDate").data("daterangepicker").startDate._d);
        poDateEnd = dateFormatter($(".poDate").data("daterangepicker").endDate._d);
    }

    if (deliveryDate != "") {
        deliveryDateStart = dateFormatter($(".deliveryDate").data("daterangepicker").startDate._d);
        deliveryDateEnd = dateFormatter($(".deliveryDate").data("daterangepicker").endDate._d);
        _deliveryDateStart = deliveryDateStart;
        _deliveryDateEnd = deliveryDateEnd;
        _category = $("#select2PoDocTypeCategory option:selected").text(); 
    } else {
        _deliveryDateStart = "";
        _deliveryDateEnd = "";
        _category = "";
    }
    var listBranch = $("#select2Branch").select2('data').map(function (result) {
        return result['id'];
    });

    var listBussinessArea = $("#select2BussinessArea").select2('data').map(function (result) {
        return result['id'];
    });

    var listVendor = $("#select2VendorName").select2('data').map(function (result) {
        return result['id'];
    });

    var list2OrderPerformanceVendorBy = $("#select2OrderPerformanceVendorBy").select2('data').map(function (result) {
        return result['id'];
    });
    var listDocTypeCategory = $("#select2PoDocTypeCategory").select2('data').map(function (result) {
        return result['text'];
    });
    var listDocType = $("#select2PoDocType").select2('data').map(function (result) {
        return result['id'];
    });
    var listBussinessArea = listBussinessArea.join() ?? "";

    var param = {
        "isHaveParam": "",
        "startPODate": poDateStart ?? "",
        "endPODate": poDateEnd ?? "",
        "startDeliveryDate": deliveryDateStart ?? "",
        "endDeliveryDate": deliveryDateEnd ?? "",
        "area": listBussinessArea == "" ? $("#select2Area").val() : "",
        "bussinessArea": listBussinessArea ?? "",
        "branch": listBranch.join() ?? "",
        "vendorId": $("#select2VendorName").val() ?? "",
        "orderingPerformanceBy": list2OrderPerformanceVendorBy.join() ?? "",
        "order": $("#orderBy").val() ?? "",
        "poDocTypeCategory": listDocTypeCategory.join() ?? "",
        "poDocType": listDocType.join() ?? "",
        "limit": params.limit,
        "offset": params.offset,
    };


    for (var key in param) {
        var isEmpty = param[key] == "" ? "" : param[key] == null ? "" : param[key];
        if (key == "order" || key == "order1" || key == "limit" || key == "offset") {

        }
        else if (isEmpty != "") {
            isHaveParam = "1";
            break;
        }
    }

    param.isHaveParam = isHaveParam == "" ? "0" : isHaveParam;

    return param;
};


function ScrollToTop() {
    $tableVendorPerformance.bootstrapTable('scrollTo', 0)
}
function ScrollToDown() {
    $tableVendorPerformance.bootstrapTable('scrollTo', 'bottom')
}
function ScrollTo() {
    var index = +$('.row-index').val()
    $tableVendorPerformance.bootstrapTable('scrollTo', { unit: 'rows', value: index })
}

//START SECTION FILL PARAMETERS

function InitDateRangePODate() {
    $('.poDate').daterangepicker({
        opens: 'right',
        showDropdowns: true,
        singleDatePicker: false,
        minYear: 2018,
        //maxYear: parseInt(moment().format('YYYY'), 10),
        locale: {
            format: 'DD.MMM.YYYY'
        },

    }, function (start, end) {
        return;
    });

    $(".resetPoDate").on("click", function () {
        $(".poDate").val("");
    });
}

function InitSelect2Branch() {
    $('#select2Branch').select2({
        placeholder: "Branch",
        id: "id",
        ajax: {
            url: '/Post/GetSelectBranch',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2MasterVendor() {
    $('#select2MasterVendor').select2({
        placeholder: "Vendor Name",
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterVendor',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2MasterArea() {
    $('#select2Area').select2({
        placeholder: "Area Name",
        id: "id",
        allowClear: true,
        ajax: {
            url: '/Post/GetSelectMasterArea',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',

            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2Area").change(function () {
        var areafilter = $("#select2Area").val()
        if (areafilter == '0') {
            areafilter = '';
        }
        $("#select2BussinessArea").empty();
        $.getJSON("/POST/GetSelectMasterBussinessArea?Search=" + encodeURIComponent(areafilter), function (json) {

            $("#select2BussinessArea").select2({
                placeholder: "Select Business Area",
                allowClear: true,
                data: json.result,
                width: "100%"
            });
        });
    });
}

function InitSelect2MasterBussinessArea() {
    var Area = $("#select2Area").val();
    $('#select2BussinessArea').select2({
        placeholder: "Bussiness Area Name",
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterBussinessArea',
            data: function (params) {
                var query = {
                    search: Area,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2BussinessArea").change(function () {
        var areafilter = $("#select2BussinessArea").select2('data').map(function (result) {
            return result['id'];
        });
        var listAreafilter = areafilter.join() ?? "";
        if (areafilter == '0') {
            areafilter = '';
        }
        $("#select2Branch").empty();
        $.getJSON("/POST/GetSelectBranch?Search=" + encodeURIComponent(listAreafilter), function (json) {

            $("#select2Branch").select2({
                placeholder: "Select Plant",
                allowClear: true,
                data: json.result,
                width: "100%"
            });
        });
    });
}

function InitSelect2MasterWbsElemnt() {
    $('#select2WbsElement').select2({
        placeholder: "WBS Number",
        allowClear: true,
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterWbsElement',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2MasterInvoiceStatus() {
    $('#select2InvoiceStatus').select2({
        placeholder: "Invoice Status",
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterInvoiceStatus',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2InvoiceNo() {
    $('#select2Invoice').select2({
        placeholder: "Invoice Number",
        id: "id",
        ajax: {
            url: '/Post/GetSelectInvoice',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2PO() {
    $('#select2PO').select2({
        placeholder: "PO",
        id: "id",
        ajax: {
            url: '/Post/GetSelectPO',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2PRNumber() {
    $('#select2PrNumber').select2({
        placeholder: "PR Number",
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterPrNumber',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2MasterPerformanceVendor() {
    var PerformanceVendor = [
        "GOOD"
        , "MEET TARGET"
        , "POOR"
    ];

    $("#select2PerformanceVendor").select2({
        placeholder: "Performance Vendor",
        allowClear: true,
        data: PerformanceVendor
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2MasterPerformanceVendorBy() {


    var PerformanceVendorBy = [
        {
            "id": "VendorName",
            "text": "Vendor Name"
        },
        {
            "id": "TotalOrder",
            "text": "Total Order"
        },
        {
            "id": "TotalPerformance",
            "text": "Total Performance"
        },
        {
            "id": "TotalPoor",
            "text": "Total Poor"
        },
        {
            "id": "TotalMeet",
            "text": "Total Meet"
        },
        {
            "id": "TotalGood",
            "text": "Total Good"
        },
        {
            "id": "TotalDelay",
            "text": "Total Days of Delay"
        }
    ];

    $("#select2OrderPerformanceVendorBy").select2({
        placeholder: "Ordering Performance Vendor By",
        allowClear: true,
        data: PerformanceVendorBy
    }).on("select2:select", function (obj) {
        return;
    });
    function InitSelect2MasterPerformanceVendorBy() {

        var PerformanceVendorBy = [
            {
                "id": "TotalOrder",
                "text": "Total Order"
            },
            {
                "id": "TotalPerformance",
                "text": "Total Performance"
            },
            {
                "id": "TotalPoor",
                "text": "Total Poor"
            },
            {
                "id": "TotalMeet",
                "text": "Total Meet"
            },
            {
                "id": "TotalGood",
                "text": "Total Good"
            },
            {
                "id": "TotalDelay",
                "text": "Total Days of Delay"
            }
        ];

        $("#select2OrderPerformanceVendorBy").select2({
            placeholder: "Ordering Performance Vendor By",
            allowClear: true,
            data: PerformanceVendorBy
        }).on("select2:select", function (obj) {
            return;
        });
    }
}
function InitSelect2MasterPerformanceVendorBy1() {

    var PerformanceVendorBy = [
        {
            "id": "VendorName",
            "text": "Vendor Name"
        },
        {
            "id": "TotalOrder",
            "text": "Total Order"
        },
        {
            "id": "TotalPerformance",
            "text": "Total Performance"
        },
        {
            "id": "TotalPoor",
            "text": "Total Poor"
        },
        {
            "id": "TotalMeet",
            "text": "Total Meet"
        },
        {
            "id": "TotalGood",
            "text": "Total Good"
        },
        {
            "id": "TotalDelay",
            "text": "Total Days of Delay"
        }
    ];

    $("#select2OrderPerformanceVendorBy1").select2({
        placeholder: "Ordering Performance Vendor By",
        allowClear: true,
        data: PerformanceVendorBy
    }).on("select2:select", function (obj) {
        return;
    });
}
function InitSelect2MAsterCalculateBy() {
    var data = [
        {
            "id": "PoNumber",
            "text": "PO Number"
        },
        {
            "id": "PoItem",
            "text": "PO Line Item"
        }
    ];

    $("#select2CalculateBy").select2({
        //placeholder: "Calculate Data By",
        allowClear: true,
        data: data
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2VendorName() {
    $('#select2VendorName').select2({
        placeholder: "Vendor Name",
        id: "id",
        allowClear: true,
        ajax: {
            url: '/Post/GetSelectSupplier',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitDateRangedeliveryDate() {
    $('.deliveryDate').daterangepicker({
        opens: 'right',
        showDropdowns: true,
        singleDatePicker: false,
        minYear: 2018,
        //maxYear: parseInt(moment().format('YYYY'), 10),
        locale: {
            format: 'DD.MMM.YYYY'
        },

    }, function (start, end) {
        return;
    });

    $(".resetDeliveryDate").on("click", function () {
        $(".deliveryDate").val("");
    });
}

function InitSelect2MasterPurchasingDocCategory() {
    $('#select2PoDocTypeCategory').select2({
        placeholder: "Document Category",
        allowClear: true,
        id: "text",
        ajax: {
            url: '/Post/GetSelectMasterPurchasingDocCategory',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            allowClear: true,
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });
}

