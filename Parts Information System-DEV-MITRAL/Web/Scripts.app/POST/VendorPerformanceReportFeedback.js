$tableFeedbackVendorPerformance = $('#table-feedbackVendorPerformance');
var baseUrl = location.origin;
var searchParams = new Object();
var Role = $('#Role').val();
var VisibleColumnAction = Role.includes('POSTVENDOR') ? true : false;

function showLoading() {
    $("#loadingModal").modal({ backdrop: 'static', keyboard: false });
    $("#loadingModal").modal("show");
}

function closeLoading() {
    $("#loadingModal").modal("hide");
}

$(document).ready(function () {

    //region init fill param
    //$('.select2').select2();
    InitDateRangedeliveryDate();
    InitSelect2VendorName();
    InitSelect2PeriodYear();
    InitSelect2PeriodMonth();
    InitSelect2LetterType();
    InitTabelFeedbackVendorPerformance();
    InitSelect2MasterPurchasingDoc();
    GetCountingFeedbackVendorPerformance();

});


function SubmitFeedback() {

    var emptyFields = [];

    $(".requiredField").each(function () {
        if ($(this).val() == "") {
            emptyFields.push($(this).attr('id'));
            $(this).addClass('error');
        } else {
            $(this).removeClass('error');
        }
    });



    if (emptyFields.length != 0) {
        $('.needs-validation').addClass('was-validated');
        return swal({
            title: "Warning!",
            text: "Please fill all the following fields",
            type: "warning",
            confirmButtonText: "Close"
        });
        //return alert('Please fill out the following fields: ' + emptyFields.join(', '));
    }

    var data = {
        "Id": $("#FeedbackId").val(),
        "ProblemRootCaused": $("#ProblemRootCaused").val(),
        "CorrectingAction": $("#CorrectingAction").val(),
        "ImprovementActionPlan": $("#ImprovementActionPlan").val(),
        "FeedbackByName": $("#FeedbackByName").val(),
        "ImprovementTimeplan": $("#ImprovementTimeplan").val(),
        "Position": $("#Position").val(),
    }

    $.ajax({
        cache: false,
        async: false,
        url: '/post/SaveFeedback',
        method: 'POST',
        data: data,
        success: function (res) {
            if (res.status == "SUCCESS") {
                swal({
                    title: "Data Successfully Sent!",
                    text: "Message!",
                    type: "success"
                }, function () {
                    window.location = baseUrl + "/Post/ReportFeedbackVendorPerformance";
                });
            }
        },
        error: function (err) {
            swalWarning('Item failed save!');
        }
    });
}


function GetCountingFeedbackVendorPerformance() {
    $.ajax({
        cache: false,
        async: false,
        url: '/post/GetCountingFeedbackVendorPerformance',
        method: 'GET',
        dataType: 'json',
        data: searchParams,
        success: function (res) {
            $("#deliveredLetter").text(res.result.LetterDelivered);
            $("#letterGood").text(res.result.LetterGood);
            $("#letterPoor").text(res.result.LetterPoor);
            $("#feedback").text(res.result.Feedback);
            $("#outstandingFeedback").text(res.result.OutstandingFeedback);
        },
        error: function (err) {
            swalWarning('Item failed save!');
        }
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

function InitSelect2MasterPurchasingDoc() {

    $('#select2PoDocType').select2({
        placeholder: "PO Type",
        allowClear: true,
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

function InitTabelFeedbackVendorPerformance() {
    $tableFeedbackVendorPerformance.bootstrapTable({
        url: '/Post/GetListFeedbackVendorPerformance',
        detailView: false,
        //toolbar: '.toolbar',
        queryParams: function (params) {
            // Add your custom parameters here
            var param = SearchParameters(params);
            searchParams = param;
            return param;
        },
        toggle: 'table',
        height: 500,
        cache: false,
        pagination: true,
        //smartDisplay: false,
        //trimOnSearch: false,
        columns: [
            {
                field: 'No',
                title: 'No',
                valign: 'middle',
                align: 'center',
                formatter: runningFormatterNoPaging
            },
            {
                title: 'Action',
                field: 'Id',
                class: 'text-center',
                valign: 'middle',
                align: 'center',
                dataAlign: 'center',
                width: '40',
                formatter: function (data, row, index) {
                    if (Role.includes('POSTVENDOR')) {
                        var button1 = "";
                        url = `/Post/FeedbackPerformance?id=${row.Id}`;
                        if (row.LetterType == "POOR") {
                            if (row.FeedbackDate == null) {
                                button1 = `<a href="${url}" class="btn btn-default btn-xs " style="background:#fcba12;color:white!important;" title="submit feedback"><i class="fa fa-edit"></i></a>`;
                            } else {
                                button1 = `<a href="" class="btn btn-default btn-xs disabled" style="background:#fcba12;color:white!important;" title="submit feedback"><i class="fa fa-edit"></i></a>`;
                            }
                        } else {
                            button1 = `<a href="" class="btn btn-default btn-xs disabled" style="background:#fcba12;color:white!important;" title="submit feedback"><i class="fa fa-edit"></i></a>`;
                        }
                        
                        var buttons = [button1].join(" ");
                        return buttons;
                    }
                },
                visible: VisibleColumnAction
            },
            {
                title: 'Vendor Name',
                field: 'VendorName',
                valign: 'middle',
                align: 'left',
                class: 'text-nowrap',
                halign: 'center',
                width: '550px',
                sortable: true
            },
            {
                //widthUnit: '%',
                title: 'Letter Number' ,
                field: 'LetterNumber',
                class: 'text-nowrap',
                halign: 'center',
                valign: 'middle',
                align: 'center',
            },
            {
                //widthUnit: '%',
                title: 'Letter Type',
                field: 'LetterType',
                class: 'text-nowrap',
                halign: 'center',
                valign: 'middle',
                align: 'center',
            },
            {
                title: 'Period',
                valign: 'middle',
                align: 'center',
                class: 'text-nowrap',
                halign: 'center',
                formatter: GetPeriodPerformance

            },
            {
                title: 'PIC',
                field: 'Pic',
                valign: 'middle',
                align: 'center',
                class: 'text-nowrap',
                halign: 'center',
                width: '110',
                sortable: true
            },
            {
                title: 'Total Item PO',
                field: 'TotalItemPo',
                valign: 'middle',
                align: 'center',
                width: '110',
                sortable: true
            },
            {
                title: 'Total Item Good',
                titleTooltip:'Pengiriman lebih awal dari tanggal delivery date PO.',
                field: 'TotalGood',
                valign: 'middle',
                align: 'center',
                width: '110',
                sortable: true
            },
            {
                title: 'Total Item Meet Target',
                titleTooltip: 'Target pengiriman sesuai dari tanggal delivery date PO.',
                field: 'TotalMeet',
                valign: 'middle',
                align: 'center',
                width: '110',
                sortable: true
            },
            {
                title: 'Total Item Poor',
                titleTooltip: 'Pengiriman Lewat dari tanggal delivery date PO.',
                field: 'TotalPoor',
                valign: 'middle',
                align: 'center',
                width: '110',
                sortable: true
            },
            {
                title: 'Percentage Good',
                field: 'PercentageGood',
                valign: 'middle',
                align: 'center',
                width: '110'
            },
            {
                title: 'Percentage Poor',
                field: 'PercentagePoor',
                valign: 'middle',
                align: 'center',
                width: '110'
            },
            {
                title: 'File',
                valign: 'middle',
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
                valign: 'middle',
                align: 'center',
                width: '110'
            },
            {
                title: 'Correcting Action',
                field: 'CorrectingAction',
                valign: 'middle',
                align: 'center',
                width: '110'
            },
            {
                title: 'Improvement Action Plan',
                field: 'ImprovementActionPlan',
                valign: 'middle',
                align: 'center',
                width: '110'
            },
            {
                title: 'Improvement Timeplan',
                field: 'ImprovementTimeplan',
                valign: 'middle',
                align: 'center',
                width: '110'
            },
            {
                title: 'Feedback By',
                field: 'FeedbackByName',
                valign: 'middle',
                align: 'center',
                width: '110'
            },
            {
                title: 'Position',
                field: 'Position',
                valign: 'middle',
                class: 'text-nowrap',
                halign: 'center',
                align: 'center',
                width: '110'
            },
            {
                title: 'Feedback Date',
                field: 'FeedbackDate',
                valign: 'middle',
                align: 'center',
                width: '110'
            },
        ]

    });
}

window.operateEventHeader = {
    'click .ViewReportDoc': function (e, value, row, index) {
        //url = baseUrl + `/Post/ViewReportDoc?id=${row.Id}`
        url = baseUrl + `/Post/ExportWordToPDF?id=${row.Id}`

        return window.open(url, '_blank');
    }
}
function RefreshSearchFeedbackPerformance() {
    $tableFeedbackVendorPerformance.bootstrapTable("refresh");
    GetCountingFeedbackVendorPerformance();
}

function GetPercentGoodPerformance(data, row, index, type) {
    var percentGood = ((row.TotalMeet + row.TotalGood) / row.TotalPerformance) * 100

    return '<span class="text-nowrap custom-header-cell" style="text-align: center; width: 350px; ">' + percentGood.toFixed(2) + '%</span>'
}


function GetPercentPoorPerformance(data, row, index, type) {
    var data = data;
    var percentPoor = (row.TotalPoor / row.TotalPerformance) * 100


    return '<span class="text-nowrap custom-header-cell" style="text-align: center; width: 350px; ">' + percentPoor.toFixed(2) + '%</span>'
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

function DownloadVendorPerformance() {
    showLoading();
    const params = {
        limit: 0,
        offset: 0
    };
    $.ajax({
        cache: false,
        //async: false,
        url: 'DownloadFeedbackExcelVendorPerformance', //controller/post/quicksearch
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
   
    var param = {
        "periodYear": $("#select2PeriodYear").val() ?? "",
        "periodMonth": $("#select2PeriodMonth").val() ?? "",
        "vendorId": $("#select2VendorName").val() ?? "",
        "poDocType": $("#select2PoDocType").val() ?? "",
        "letterType": $("#select2LetterType").val() ?? "",
        "order": $("#orderBy").val() ?? "",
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

$('#btn-exportToPDF').click(function () {
    //pisProgressBar(25, true);
    //resetFormatValue();
    //var data = $('#frmCalculator').serialize();
    //SetNumericValue();

    $.ajax({
        type: "POST",
        url: '/post/ExportWordToPDF',
        dataType: "json",
        data: data,
        cache: false,
        progress: function (e) {
            console.log(e);
            if (e.lengthComputable) {
                var pct = (e.loaded / e.total) * 100;
                pisProgressBar(pct, true);
            }
            else
                console.warn('Content Length not reported!');
        }
    }).done(function (result) {
        pisProgressBar(false);
        if (result != "Failed") {
            if (result.fileName != "")
                window.location.href = myApp.root + 'FreightCost/Download/?file=' + result.fileName;
            else
                sAlert('Failed', "No File PDF", 'error');
        }
        else
            sAlert('Failed', result.Msg, 'error');

        return false;
    });
});

//START SECTION FILL PARAMETERS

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

function InitSelect2PeriodYear() {
    var PeriodYears = [];
    

    const currentYear = new Date().getFullYear();
    const gapYear = currentYear - 2018;
    for (var year = currentYear - gapYear; year <= currentYear; year++) {
        var years = {
            "id": year,
            "text": year
        }

        PeriodYears.push(years);
    }

    $("#select2PeriodYear").select2({
        placeholder: "Year",
        allowClear: true,
        data: PeriodYears
    }).on("select2:select", function (obj) {
        return;
    });

}

function InitSelect2PeriodMonth() {
    var PeriodMonths = [];


    for (var month = 0; month < 12; month++) {
        const monthName = new Date(2000, month, 1).toLocaleDateString('en-US', { month: 'long' });
        var months = {
            "id": month + 1,
            "text": monthName
        }

        PeriodMonths.push(months);
    }

    $("#select2PeriodMonth").select2({
        placeholder: "Month",
        allowClear: true,
        data: PeriodMonths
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

function InitSelect2LetterType() {
    var data = [
        {
            "id": "",
            "text": ""
        },
        {
            "id": "good",
            "text": "GOOD"
        },
        {
            "id": "poor",
            "text": "POOR"
        }
    ];

    $("#select2LetterType").select2({
        data: data,
        placeholder: "Performance Type",
        allowClear: true,
    }).on("select2:select", function (obj) {
        return;
    });
}

