$tableOtif = $('#table-otifDelivery');
$tableDeliveryStatus = $('#table-deliveryStatus');
var baseUrl = location.origin;

// START LOADING SECTION

function showLoading() {
    $("#loadingModal").modal({ backdrop: 'static', keyboard: false });
    $("#loadingModal").modal("show");
}

function closeLoading() {
    $("#loadingModal").modal("hide");
}

function showLoadingOtivDelivery() {
    $(".OverlayLoadingOtivDelivery").css("display", "block");
}

function closeLoadingOtivDelivery() {
    $(".OverlayLoadingOtivDelivery").css("display", "none");
}

function showLoadingPoProgressStatus() {
    $(".OverlayLoadingPoProgressStatus").css("display", "block");
}

function closeLoadingPoProgressStatus() {
    $(".OverlayLoadingPoProgressStatus").css("display", "none");
}

function showLoadingDeliveryStatus() {
    $(".OverlayLoadingDeliveryStatus").css("display", "block");
}

function closeLoadingDeliveryStatus() {
    $(".OverlayLoadingDeliveryStatus").css("display", "none");
}

// END LOADING SECTION

$(document).ready(function () {

    //RefreshSearchDeliveryProgress();

    //region init fill param
    $('.select2').select2();
    InitSelect2StatusPO();
    InitSelect2Supplier();
    InitSelect2UserPIC();
    InitDateRangePODate();  
    InitDateRangedeliveryDate();
    InitDateRangePrDateRelease()
   
    InitSelect2InvoiceNo();
    InitSelect2MasterVendor();
    InitSelect2MasterPurchasingDoc();
    InitSelect2MasterPurchasingDocCategory();
    InitSelect2Branch();
    InitSelect2MasterArea();
    InitSelect2MasterBussinessArea();
    InitSelect2Branch();
    InitSelect2MasterWbsElemnt();
    InitSelect2MasterTrackingNo();
    InitSelect2MasterPerformanceVendor();
    InitSelect2MasterInvoiceNoByVendor();
    
    InitSelect2MAsterCalculateBy();
    InitSelect2MasterInvoiceStatus();
    InitFloatingActionButton();
    
    RefreshSearchDeliveryProgress();
    
  
    
});


function SearchParameters() {
    var isHaveParam = "";
    var poDate = $(".poDate").val();
    var deliveryDate = $(".deliveryDate").val();
    var PrDateRelease = $(".prDateRelease").val();
    var poDateStart = "", poDateEnd = "", deliveryDateStart = "", deliveryDateEnd = "", PrDateReleaseStart = "", PrDateReleaseEnd = "";

    if (poDate != "") {
        poDateStart = dateFormatter($(".poDate").data("daterangepicker").startDate._d);
        poDateEnd = dateFormatter($(".poDate").data("daterangepicker").endDate._d);
    }

    if (deliveryDate != "") {
        deliveryDateStart = dateFormatter($(".deliveryDate").data("daterangepicker").startDate._d);
        deliveryDateEnd = dateFormatter($(".deliveryDate").data("daterangepicker").endDate._d);
    }

    if (PrDateRelease != "") {
        PrDateReleaseStart = dateFormatter($(".prDateRelease").data("daterangepicker").startDate._d);
        PrDateReleaseEnd = dateFormatter($(".prDateRelease").data("daterangepicker").endDate._d);
    }


    var listDocType = $("#select2PoDocType").select2('data').map(function (result) {
        return result['id'];
    });

    var listDocTypeCategory = $("#select2PoDocTypeCategory").select2('data').map(function (result) {
        return result['text'];
    });

    var listBranch = $("#select2Branch").select2('data').map(function (result) {
        return result['id'];
    });

    var listBussinessArea = $("#select2BussinessArea").select2('data').map(function (result) {
        return result['id'];
    });

    var listSupplier = $("#select2Supplier").select2('data').map(function (result) {
        return result['id'];
    });

    var list2PerformanceVendor = $("#select2PerformanceVendor").select2('data').map(function (result) {
        return result['id'];
    });

    var listWbsElement = $("#select2WbsElement").select2('data').map(function (result) {
        return result['id'];
    });

    var listTrackingNo = $("#select2TrackingNo").select2('data').map(function (result) {
        return result['id'];
    });

    var listUserPIC = $("#select2UserPIC").select2('data').map(function (result) {
        return result['id'];
    });

    var listBussinessArea = listBussinessArea.join() ?? "";

    var param = {
        "isHaveParam": "",
        "poNumber": $("#select2PO").val() ?? "",
        "prNumber": $("#select2PrNumber").val() ?? "",
        "startPODate": poDateStart ?? "",
        "endPODate": poDateEnd ?? "",
        "startDeliveryDate": deliveryDateStart ?? "",
        "endDeliveryDate": deliveryDateEnd ?? "",
        "poDocType": listDocType.join() ?? "",
        "statusPO": $("#select2StatusPO option:selected").val() ?? "",
        "calculateDataBy": $("#select2CalculateBy").val() ?? "",
        "poDocTypeCategory": listDocTypeCategory.join() ?? "",
        "area": listBussinessArea == "" ? $("#select2Area").val() : "",
        "bussinessArea": listBussinessArea ?? "",
        "branch": listBranch.join() ?? "",
        "supplier": listSupplier.join() ?? "",
        "invoiceStatus": $("#select2Invoice option:selected").val() ?? "",
        "performanceVendor": list2PerformanceVendor.join() ?? "",
        "wbsElement": $("#select2WbsElement option:selected").val() ?? "",
        "startPrDateRelease": PrDateReleaseStart ?? "",
        "endPrDateRelease": PrDateReleaseEnd ?? "",
        "invoiceNoByVendor": $("#select2InvoiceNoByVendor option:selected").val() ?? "",
        "trackingNo": listTrackingNo.join() ?? "",
        "userPIC": listUserPIC.join() ?? "",

    };


    for (var key in param) {
        var isEmpty = param[key] == "" ? "" : param[key] == null ? "" : param[key];
        if (key == "calculateDataBy") {

        }
        else if (isEmpty != "") {
            isHaveParam = "1";
            break;
        }
    }

    param.isHaveParam = isHaveParam == "" ? "0" : isHaveParam;

    return param;
};





//START SECTION PO - Payment Status

function showLoadingPaymentStatus() {
    $(".iconPaymentStatus").hide();
    $(".loadingPaymentStatus").css("display", "block");
    $(".countStatus").hide();
}

function closeLoadingPaymentStatus() {
    $(".iconPaymentStatus").show();
    $(".loadingPaymentStatus").css("display", "none");
    $(".countStatus").show();
}

function RefreshSearchDeliveryProgress() {
    var paramSearch = SearchParameters();

    InitPoPaymentStatus(paramSearch);
    InitPoProgressStatusChart();
    InitDeliveryStatusChart();
    InitOtifDeliveryChart();
};

function InitPoPaymentStatus(paramSearch) {
    showLoadingPaymentStatus();

    var param = paramSearch;
    $.ajax({
        url: "/POST/GetPoPaymentStatus",
        type: "GET",
        contentType: "application/json; charset=utf-8",
        data: param,
        dataType: "json",
        success: function (result) {
            $("#StatusConfirmation").text(result.getCountStatusPO[0].StatusConfirmation);
            $("#StatusProcessing").text(result.getCountStatusPO[0].StatusProcessing);
            $("#StatusDelivering").text(result.getCountStatusPO[0].StatusDelivering);
            $("#StatusBAST").text(result.getCountStatusPO[0].StatusBAST);
            $("#StatusGRSA").text(result.getCountStatusPO[0].StatusGRSA);
            $("#StatusInvoiceSubmit").text(result.getCountStatusPO[0].StatusInvoiceSubmit);
            $("#StatusInvoiceHardcopy").text(result.getCountStatusPO[0].StatusInvoiceHardcopy);
            $("#StatusInvoicePosted").text(result.getCountStatusPO[0].StatusInvoicePosted);
            $("#StatusInvoicePaid").text(result.getCountStatusPO[0].StatusInvoicePaid);
            closeLoadingPaymentStatus();
        },
        error: function (result) {
            alert(result)
        }
    });
};

//END SECTION PO - Payment Status





//START SECTION PO PROGRESS STATUS

function InitPoProgressStatusChart() {
    showLoadingPoProgressStatus();

    var paramSearch = SearchParameters();
    $.ajax({
        url: '/POST/GetDataPoProgressStatus',
        method: 'GET',
        contentType: "application/json; charset=utf-8",
        dataType: 'json',
        data: paramSearch,
        success: function (response) {
            closeLoadingPoProgressStatus();
            InitPoProgressStatusChartBar(response);
            InitPoProgressStatusChartDonut(response);
            InitPoProgressStatusChartSpeedo(response);
        },
        error: function (xhr, status, error) {
            var errMessage = error;
        }
    });
}

function InitPoProgressStatusChartBar(response) {

    var dataPO = $.map(response.DataPoProgressByPo[0], function (value, key) {
        if (key !== 'Sla_GR') {
            return value;
        }
    });
    var dataItem = $.map(response.DataPoProgressByItem[0], function (value, key) {
        if (key !== 'Sla_GR') {
            return value;
        }
    });
    var dataTotalAmount = $.map(response.DataTotalAmountPoProgress[0], function (value, key) {
        if (key !== 'Sla_GR') {
            return value;
        }
    });

    var poProgressStatusChartBar = Highcharts.chart('poProgressStatusChartBar', {
        chart: {
            zoomType: 'xy'
        },
        title: {
            text: 'TRANSACTIONS PROGRESS PERFORMANCE',
            align: 'left'
        },
        plotOptions: {
            series: {
                borderWidth: 0,
                dataLabels: {
                    enabled: true,
                    style: {
                        fontSize: "0.8em",
                        fontWeight: "normal"
                    }
                    //format: '{point.y:.1f}%'
                }
            },
            column: {
                //stacking: 'normal',
                dataLabels: {
                    enabled: true,
                    style: {
                        fontSize: '0.8em' // Set the desired font size for the data labels
                    }
                },

            }
        },
        subtitle: {
            //text: 'Source: <a>YR</a>',
            //align: 'left'
        },
        xAxis: [{
            categories: ['INCOMING', 'IN PROGRESS', 'COMPLETED', 'REJECTED', 'ALL'],
            crosshair: true
        }],
        yAxis: [{ // Primary yAxis
            opposite: true,
            labels: {
                format: '{value}',
                style: {
                    color: '#3a3f45' 
                }
            },
            title: {
                text: 'Amount Transaction (USD)',
                style: {
                    color: '#3a3f45',
                    fontSize: '12px'
                }

            }
        }, { // Secondary yAxis
            title: {
                text: 'Quantity',
                style: {
                    color: '#343a40',
                    fontSize: '12px'
                }
            },
            labels: {
                format: '{value}',
                style: {
                    color: '#343a40' 
                }
            },
            opposite: false
        }],
        tooltip: {
            shared: true
        },
        legend: {
            align: 'center',
            x: 0,
            verticalAlign: 'top',
            y: 0,
            floating: true,
            backgroundColor:
                Highcharts.defaultOptions.legend.backgroundColor || // theme
                'rgba(255,255,255,0.25)'
        },
        series: [{
            name: 'PO',
            type: 'column',
            color: '#8c9399',
            yAxis: 1,
            data: dataPO,
            tooltip: {
                //valueSuffix: ' mm'
            }

        }, {
            name: 'LINE ITEM',
            type: 'column',
            color: '#fec006',
            yAxis: 1,
            data: dataItem,
            tooltip: {
                //valueSuffix: ' mm'
            }

        }, {
            name: 'AMOUNT(USD)',
            type: 'spline',
            color: '#3a3f45',
            data: dataTotalAmount,
            tooltip: {
                //valueSuffix: '°C'
            }
        }]
    });

}

function InitPoProgressStatusChartDonut(response) {

    var paramSearch = SearchParameters();
    var calculateDataBy = paramSearch.calculateDataBy;

    var poProgressStatusDonutChart = Highcharts.chart('poProgressChartDonut', {
        credits: false,
        exporting: { enabled: true },
        chart: {
            plotBackgroundColor: null,
            plotBorderWidth: null,
            plotShadow: false,
            type: 'pie'
        },
        title: {
            verticalAlign: 'top',
            floating: false,
            text: 'TRANSACTIONS PROGRESS %',
            margin: 50,
        },
        tooltip: {
            enabled: true,
            pointFormat: '{series.name}: </br> <b> {point.percentage:.1f}%</b>'
        },
        plotOptions: {
            pie: {
                innerSize: '100%',
                allowPointSelect: true,
                cursor: 'pointer',
                showInLegend: true,
                colors: ['#ffc107', '#838689', '#55bf3b', '#b31312'],
                dataLabels: {
                    enabled: true,
                    format: '{point.name}: {y} ( <b>{point.percentage:.1f}%</b> )'
                }
            }
        },
        legend: {
            itemStyle: {
                fontSize: '12px',
                fontWeight: 'bold',
            },
            align: 'center',
            verticalAlign: 'bottom',
            layout: 'horizontal',
            enabled: true
        },
        series: [{
            name: 'Total',
            colorByPoint: true,
            data: [{
                name: 'INCOMING',
                y: (calculateDataBy != "PoNumber") ? response.DataPoProgressByItem[0].Incoming : response.DataPoProgressByPo[0].Incoming
            },
            {
                name: 'IN PROGRESS',
                y: (calculateDataBy != "PoNumber") ? response.DataPoProgressByItem[0].InProgress : response.DataPoProgressByPo[0].InProgress 
            },
            {
                name: 'COMPLETED',
                y: (calculateDataBy != "PoNumber") ? response.DataPoProgressByItem[0].Completed : response.DataPoProgressByPo[0].Completed 
            },
            {
                name: 'REJECTED',
                y: (calculateDataBy != "PoNumber") ? response.DataPoProgressByItem[0].Rejected : response.DataPoProgressByPo[0].Rejected
            }
            ],
            size: '100%',
            innerSize: '60%',
            showInLegend: true,
            dataLabels: {
                style: {
                    fontSize: 10
                }
            }
        }]
    });
}

function InitPoProgressStatusChartSpeedo(response) {

    var totalSlaGR = response.DataPoProgressByItem[0].Sla_GR;
    var totalItem = response.DataPoProgressByItem[0].Total;
    var grAverage = totalSlaGR / totalItem;

    Highcharts.chart('avgLeadTimeChartSpeedo', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        title: {
            text: 'Avg. Lead Time - GR/SA CREATION (WD)'
        },

        pane: {
            startAngle: -90,
            endAngle: 89.9,
            background: null,
            center: ['50%', '75%'],
            size: '110%'
        },

        // the value axis
        yAxis: {
            min: 0,
            max: grAverage + 5,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 40,
            tickWidth: 2,
            minorTickInterval: null,
            labels: {
                distance: 20,
                style: {
                    fontSize: '14px'
                }
            },
            lineWidth: 0,
            plotBands: [{
                from: 0,
                to: 2,
                color: '#55BF3B', // green
                thickness: 40
            },
            {
                from: 2,
                to: grAverage + 5,
                color: '#b31312', // red
                thickness: 40
            }]
        },

        series: [{
            name: 'Average',
            data: [Math.round(grAverage)],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: 'Target : 2 WD', //{y}
                borderWidth: 0,
                color: (
                    Highcharts.defaultOptions.title &&
                    Highcharts.defaultOptions.title.style &&
                    Highcharts.defaultOptions.title.style.color
                ) || '#333333',
                style: {
                    fontSize: '14px'
                }
            },
            dial: {
                radius: '80%',
                backgroundColor: 'gray',
                baseWidth: 12,
                baseLength: '0%',
                rearLength: '0%'
            },
            pivot: {
                backgroundColor: 'gray',
                radius: 5
            }

        }]

    });
}

//END SECTION PO PROGRESS STATUS





//START SECTION DELIVERY STATUS

function InitDeliveryStatusChart() {
    showLoadingDeliveryStatus();
    var paramSearch = SearchParameters();
    $.ajax({
        url: '/POST/GetDataDeliveryStatus',
        method: 'GET',
        contentType: "application/json; charset=utf-8",
        dataType: 'json',
        data: paramSearch,
        success: function (response) {
            closeLoadingDeliveryStatus();
            InitDeliveryStatusChartBar(response);
            InitDeliveryStatusChartDonut(response);
            InitDeliveryStatusChartSpeedo(response);
        },
        error: function (xhr, status, error) {
            var errMessage = error;
        }
    });
}

function InitDeliveryStatusChartBar(response) {
    var data = response.DataOtifDelivery;

    var deliveryStatusDataTable = response.DataDeliveryStatusForTable;
    var month = deliveryStatusDataTable.map(item => item.PoYearMonth);
    var onProcessCount = deliveryStatusDataTable.map(item => item.OnProcessCount);
    var partialCount = deliveryStatusDataTable.map(item => item.PartialCount);
    var completedCount = deliveryStatusDataTable.map(item => item.CompletedCount);
    var totalCount = deliveryStatusDataTable.map(item => item.totalCount);

    onProcessCount.push(onProcessCount.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    partialCount.push(partialCount.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    completedCount.push(completedCount.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    totalCount.push(totalCount.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    month.push("Total");

    var completedPercentage = [];

    for (var i = 0; i < completedCount.length; i++) {
        var percentage = (completedCount[i] / totalCount[i]) * 100;
        completedPercentage.push(Math.round(percentage));
    };

    var deliveryStatusChartBar = Highcharts.chart('deliveryStatusChartBar', {
        chart: {
            type: 'column',
            zoomType: 'xy'
        },
        title: {
            text: 'DELIVERY STATUS',
            align: 'left'
        },
        xAxis: {
            categories: month,
            crosshair: true,
            labels: {
                style: {
                    color: 'rgb(51, 51, 51)',
                    fontSize: '1rem'
                }
            }
        },
        yAxis: [
            {
                min: 10,
                opposite: true,
                title: {
                    text: 'Completed %',
                    style: {
                        fontSize: '12px'
                    }
                },
                //stackLabels: {
                //    enabled: true
                //},
                labels: {
                    format: '{value}',
                    style: {
                        color: '#3a3f45'
                    }
                },
            },
            {
                labels: {
                    format: '{value}',
                    style: {
                        color: '#3a3f45'
                    }
                },
                title: {
                    text: 'Quantity',
                    style: {
                        color: '#3a3f45',
                        fontSize: '12px'
                    }
                }
            }],
        legend: {
            align: 'center',
            x: 0,
            verticalAlign: 'top',
            y: 0,
            floating: true,
            backgroundColor:
                Highcharts.defaultOptions.legend.backgroundColor || 'white',
            borderColor: '#CCC',
            borderWidth: 1,
            shadow: false
        },
        tooltip: {
            headerFormat: '<b>{point.x}</b><br/>',
            //pointFormat: '{series.name}: {point.y}<br/>Total: {point.stackTotal}'
        },
        plotOptions: {
            spline: {
                dataLabels: {
                    style: {
                        fontSize: "0.8em",
                        fontWeight: "normal"
                    },
                    enabled: true, // Enable data labels
                    formatter: function () {
                        return this.y + '%'; // Display the value of each data point
                    }
                }
            },
            bar: {
                dataLabels: {
                    enabled: true,
                    style: {
                        fontSize: '20px' 
                    }
                }
            },
            series: [{
                borderWidth: 0,
                dataLabels: {
                    enabled: true,
                    style: {
                        fontSize: "0.8em",
                        fontWeight: "normal"
                    }
                }
            }],
            column: {
                stacking: 'normal',
                dataLabels: {
                    enabled: true,
                    style: {
                        fontSize: "0.8em",
                        fontWeight: "normal"
                    }
                }
            }
        },
        series: [{
            name: 'ON PROCESS',
            data: onProcessCount,
            yAxis: 1,
            color: "#000"
        },
        {
            name: 'PARTIAL',
            data: partialCount,
            yAxis: 1,
            color: "#c0d0b8"
        },
        {
            name: 'COMPLETED',
            data: completedCount,
            yAxis: 1,
            color: "#fec006"
        },
        {
            name: 'Completed ',
            type: 'spline',
            color: '#3a3f45',
            data: completedPercentage,
            tooltip: {
                valueSuffix: '%'
            }
        }]
    });

    $tableDeliveryStatus.bootstrapTable('destroy');

    var columns = [];
    columns.push({
        "title": "Name"
    });
    for (var i in month) {
        columns.push({
            "title": month[i]
        });
    }

    var dataSet = [
        ["ON PROCESS", ...onProcessCount],
        ["PARTIAL", ...partialCount],
        ["COMPLETED", ...completedCount],
        ["TOTAL", ...totalCount]
    ];

    

    var tabelDeliveryStatus = $tableDeliveryStatus.bootstrapTable({
        scrollX: true,
        columns: columns,
        data: dataSet,
        cache: false,
        crossDomain: true,
        pagination: false,
        search: false,
        showColumns: false,
        showRefresh: false,
        smartDisplay: false,
        onLoadSuccess: function () {
        }
    });

};

function InitDeliveryStatusChartDonut(response) {

    var data = response.DataDeliveryStatusForTable;
    var totalOnProcess = 0;
    var totalPartial = 0;
    var totalCompleted = 0;

    var onProcessArr = $.map(data, function (item) {
        return item.OnProcessCount;
    });

    var partialArr = $.map(data, function (item) {
        return item.PartialCount;
    });

    var completedArr = $.map(data, function (item) {
        return item.CompletedCount;
    });


    $.each(onProcessArr, function (index, value) {
        totalOnProcess += value;
    });

    $.each(partialArr, function (index, value) {
        totalPartial += value;
    });

    $.each(completedArr, function (index, value) {
        totalCompleted += value;
    });


    var overallDeliveryDonutChart = Highcharts.chart('deliveryStatusChartDonut', {
        credits: false,
        exporting: { enabled: true },
        chart: {
            plotBackgroundColor: null,
            plotBorderWidth: null,
            plotShadow: false,
            type: 'pie'
        },
        title: {
            verticalAlign: 'top',
            floating: false,
            text: 'DELIVERY STATUS %',
            margin: 50,
        },
        tooltip: {
            enabled: true,
            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
        },
        plotOptions: {
            pie: {
                innerSize: '100%',
                allowPointSelect: true,
                cursor: 'pointer',
                showInLegend: true,
                colors: ['#9DB2BF', '#ffc107', '#55bf3b'],
                dataLabels: {
                    enabled: true,
                    format: '{point.name}: {y} - ( <b>{point.percentage:.1f}%</b> )'
                }
            }
        },
        legend: {
            itemStyle: {
                fontSize: '12px',
                fontWeight: 'bold',
            },
            align: 'center',
            verticalAlign: 'bottom',
            layout: 'horizontal',
            enabled: true
        },
        series: [{
            name: 'Total',
            colorByPoint: true,
            data: [{
                name: 'ON PROCESS',
                y: totalOnProcess
            }, {
                name: 'PARTIAL',
                y: totalPartial
            }, {
                name: 'COMPLETED',
                y: totalCompleted
            }],
            size: '100%',
            innerSize: '60%',
            showInLegend: true,
            dataLabels: {
                style: {
                    fontSize: 10
                }
            }
        }]
    });

}

function InitDeliveryStatusChartSpeedo(response) {

    var totalSlaPurchasing = response.DataDeliveryStatusForTable[0].Sla_Purchasing;
    var totalItem = response.DataDeliveryStatusForTable[0].totalCount;
    var purchasingAverage = totalSlaPurchasing / totalItem;

    Highcharts.chart('deliveryStatusChartSpeedo', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        title: {
            text: 'Avg. Lead Time - PR - PO Issuance (WD)'
        },

        pane: {
            startAngle: -90,
            endAngle: 89.9,
            background: null,
            center: ['50%', '75%'],
            size: '110%'
        },

        // the value axis
        yAxis: {
            min: 0,
            max: purchasingAverage + 5,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 40,
            tickWidth: 1,
            minorTickInterval: null,
            labels: {
                distance: 20,
                style: {
                    fontSize: '14px'
                }
            },
            lineWidth: 0,
            plotBands: [{
                from: 0,
                to: 7,
                color: '#55BF3B', // green
                thickness: 40
            },
            {
                from: 7,
                to: purchasingAverage + 5,
                color: '#b31312', // red
                thickness: 40
            }]
        },

        series: [{
            name: 'Average',
            data: [Math.round(purchasingAverage)],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: 'Target : 7 WD (Rapid Tender)', //{y}
                borderWidth: 0,
                color: (
                    Highcharts.defaultOptions.title &&
                    Highcharts.defaultOptions.title.style &&
                    Highcharts.defaultOptions.title.style.color
                ) || '#333333',
                style: {
                    fontSize: '14px'
                }
            },
            dial: {
                radius: '80%',
                backgroundColor: 'gray',
                baseWidth: 12,
                baseLength: '0%',
                rearLength: '0%'
            },
            pivot: {
                backgroundColor: 'gray',
                radius: 5
            }

        }]

    });
}


//END SECTION DELIVERY STATUS





//START SECTION OTIF DELIVERY

function InitOtifDeliveryChart() {
    showLoadingOtivDelivery();

    var paramSearch = SearchParameters();
    $.ajax({
        url: '/POST/GetDataOtifDellivery',
        method: 'GET',
        contentType: "application/json; charset=utf-8",
        dataType: 'json',
        data: paramSearch,
        success: function (response) {
            closeLoadingOtivDelivery();
            InitOtifChartBar(response);
            InitOtifChartDonut(response);
        },
        error: function (xhr, status, error) {
            var errMessage = error;
        }
    });
}

function InitOtifChartBar(response) {
    var otifDataTable = response.DataOtifDeliveryForTable;
    var month = otifDataTable.map(item => item.PoYearMonth);
    var poor = otifDataTable.map(item => item.PoorCount);
    var meet = otifDataTable.map(item => item.MeetCount);
    var good = otifDataTable.map(item => item.GoodCount);
    var total = otifDataTable.map(item => item.totalCount);
    poor.push(poor.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    meet.push(meet.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    good.push(good.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    total.push(total.reduce((accumulator, currentValue) => accumulator + currentValue, 0));
    month.push("Total");

    var completedPercentage = [];

    for (var i = 0; i < good.length; i++) {
        var percentage = ((good[i] + meet[i]) / total[i]) * 100;
        completedPercentage.push(Math.round(percentage));
    };

    var otifChartBar = Highcharts.chart('otifChartBar', {
        chart: {
            type: 'column'
        },
        title: {
            text: 'OTIF DELIVERY',
            align: 'left'
        },
        xAxis: {
            /*categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', "Aug", "Sep", "Oct", "Nov", "Dec"]*/
            categories: month,
            labels: {
                style: {
                    color: 'rgb(51, 51, 51)',
                    fontSize: '1rem'
                }
            }
        },
        yAxis: [{
            min: 10,
            opposite: true,
            title: {
                text: 'Completed %',
                style: {
                    fontSize: '12px'
                }
            },
            //stackLabels: {
            //    enabled: true
            //},
            labels: {
                format: '{value}',
                style: {
                    color: '#3a3f45'
                }
            },
        },
        {
            title: {
                text: 'Quantity',
                style: {
                    fontSize: '12px'
                }
            },
            stackLabels: {
                enabled: true
            },
            labels: {
                style: {
                    color: 'rgb(51, 51, 51)',
                    fontSize: '12px'
                }
            }

        }],
        legend: {
            align: 'center',
            x: 0,
            verticalAlign: 'top',
            y: 0,
            floating: true,
            backgroundColor:
                Highcharts.defaultOptions.legend.backgroundColor || 'white',
            borderColor: '#CCC',
            borderWidth: 1,
            shadow: false
        },
        tooltip: {
            headerFormat: '<b>{point.x}</b><br/>',
            pointFormat: '{series.name}: {point.y}<br/>Total: {point.stackTotal}'
        },
        plotOptions: {
            spline: {
                dataLabels: {
                    style: {
                        fontSize: "0.8em",
                        fontWeight: "normal"
                    },
                    enabled: true, // Enable data labels
                    formatter: function () {
                        return this.y + '%'; // Display the value of each data point
                    }
                }
            },
            series: [{
                dataLabels: {
                    style: {
                        fontSize: "0.8em",
                        fontWeight: "normal"
                    }
                }
            }],
            column: {
                stacking: 'normal',
                dataLabels: {
                    enabled: true,
                    style: {
                        fontSize: '0.8em' // Set the desired font size for the data labels
                    }
                },
                
            }
        },
        series: [{
            name: 'POOR',
            //data: [10, 2, 6, 3, 3, 5, 1, 5, 1, 13, 10, 3],
            data: poor,
            color: "#000",
            yAxis: 1,
            style: {
                color: 'rgb(51, 51, 51)',
                fontSize: '0.8em'
            },
            labels: {
                style: {
                    color: 'rgb(51, 51, 51)',
                    fontSize: '0.8em'
                }
            }
        },
        {
            name: 'MEET',
            //data: [14, 8, 8, 12, 15, 16, 1, 5, 1, 13, 10, 3],
            data: meet,
            color: "#c0d0b8",
            yAxis: 1
        },
        {
            name: 'GOOD',
            //data: [3, 5, 1, 13, 10, 3, 5, 5, 1, 13, 10, 3],
            data: good,
            color: "#fec006",
            yAxis: 1
        },
        {
            name: 'Completed ',
            type: 'spline',
            color: '#3a3f45',
            data: completedPercentage,
            tooltip: {
                valueSuffix: '%'
            }
        }]
    });

    $tableOtif.bootstrapTable('destroy');

    var columns = [];
    columns.push({
        "title": "Name"
    });
    for (var i in month) {
        columns.push({
            "title": month[i]
        });
    }

    var dataSet = [
        ["POOR", ...poor],
        ["MEET", ...meet],
        ["GOOD", ...good],
        ["TOTAL", ...total]
    ];

    var tabelOtif = $tableOtif.bootstrapTable({
        scrollX: true,
        columns: columns,
        data: dataSet,
        cache: false,
        crossDomain: true,
        pagination: false,
        search: false,
        showColumns: false,
        showRefresh: false,
        smartDisplay: false,
        onLoadSuccess: function () {
        }
    });

};

function InitOtifChartDonut(response) {

    var totalGood = 0;
    var totalMeet = 0;
    var totalPoor = 0;


    $.each(response.Good, function (index, value) {
        totalGood += value;
    });
    $.each(response.Meet, function (index, value) {
        totalMeet += value;
    });
    $.each(response.Poor, function (index, value) {
        totalPoor += value;
    });

    var total = totalGood + totalMeet + totalPoor;
    var totalGoodPerformance = ((totalGood + totalMeet) / total) * 100;


    var overallStatusDonutChart = Highcharts.chart('otifChartDonut', {
        credits: false,
        exporting: { enabled: true },
        chart: {
            plotBackgroundColor: null,
            plotBorderWidth: null,
            plotShadow: false,
            type: 'pie'
        },
        title: {
            verticalAlign: 'middle',
            floating: true,
            //text: 'Overdue Status {series.name}',
        },
        tooltip: {
            enabled: true,
            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
        },
        plotOptions: {
            pie: {
                innerSize: '100%',
                allowPointSelect: true,
                cursor: 'pointer',
                showInLegend: true,
                colors: ['#55bf3b', '#9DB2BF', '#B31312'],
                dataLabels: {
                    enabled: true,
                    format: '{point.name}: {y} - ( <b>{point.percentage:.1f}%</b> )'
                }
            }
        },
        legend: {
            itemStyle: {
                fontSize: '12px',
                fontWeight: 'bold',
            },
            align: 'center',
            verticalAlign: 'bottom',
            layout: 'horizontal',
            enabled: true
        },
        series: [{
            name: 'Total',
            colorByPoint: true,
            data: [{
                name: 'GOOD',
                y: totalGood
            }, {
                name: 'MEET',
                y: totalMeet
            }, {
                name: 'POOR',
                y: totalPoor
            }],
            size: '100%',
            innerSize: '60%',
            showInLegend: true,
            dataLabels: {
                style: {
                    fontSize: 10
                }
            }
        }]
    });

    overallStatusDonutChart.setTitle({ text: "<P style='font-size: 3rem;'>" + totalGoodPerformance.toFixed(2) + " % <\p> " });


}

//END SECTION OTIF DELIVERY








//START SECTION FILL PARAMETERS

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

function InitSelect2MasterPurchasingDoc() {

    $('#select2PoDocType').select2({
        placeholder: "Document Type",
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

function InitSelect2MasterPurchasingDocCategory() {
    $('#select2PoDocTypeCategory').select2({
        placeholder: "Document Category",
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

//function InitSelect2MasterBussinessArea() {
//    var Area = $("#select2Area").val();
//    $('#select2BussinessArea').select2({
//        placeholder: "Bussiness Area Name",
//        id: "id",
//        ajax: {
//            url: '/Post/GetSelectMasterBussinessArea',
//            data: function (params) {
//                var query = {
//                    search: Area,
//                    type: 'public'
//                }
//                return query;
//            },
//            dataType: 'json',
//            allowClear: true,
//            delay: 250,
//            processResults: function (data) {
//                var newData = $.map(data.result, function (obj) {
//                    return obj;
//                });
//                return {
//                    results: newData
//                };
//            },
//            cache: true
//        }
//    }).on("select2:select", function (obj) {
//        return;
//    });
//}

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

function InitSelect2MAsterCalculateBy() {
    var data = [
        //{
        //    "id": "PoNumber",
        //    "text": "PO Number"
        //},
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

function InitSelect2StatusPO() {
    var StatusPO = [
        "CONFIRMATION"
        , "PO PROCESSING"
        , "Delivery"
        , "BAST/COP"
        , "GR/SA"
        , "Invoice Submited"
        , "Invoice Hardcopy"
        , "Invoice Posted"
        , "Paid"
    ]
    $('#select2StatusPO').select2({
        placeholder: "Status PO",
        allowClear: true,
        data: StatusPO,
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2DeliveryStatus() {
    $('#select2DeliveryStatus').select2({
        placeholder: "Delivery Status",
        id: "id",
        ajax: {
            url: '/Post/GetSelectDeliveryStatus',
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

function InitSelect2Supplier() {
    $('#select2Supplier').select2({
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

function InitSelect2MasterTrackingNo() {
    $('#select2TrackingNo').select2({
        placeholder: "Tracking Nomor",
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterTrackingNo',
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

function InitSelect2MasterInvoiceNoByVendor() {
    $('#select2InvoiceNoByVendor').select2({
        placeholder: "Invoce Number",
        allowClear: true,
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterInvoiceNoByVendor',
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

function InitDateRangePrDateRelease() {
    $('.prDateRelease').daterangepicker({
        showDropdowns: true,
        singleDatePicker: false,
        minYear: 2018,
        //maxYear: parseInt(moment().format('YYYY'), 10),
        opens: 'right',

        locale: {
            format: 'DD.MMM.YYYY'
        },

    }, function (start, end) {
        return;
    });

    $(".resetPrDateRelease").on("click", function () {
        $(".prDateRelease").val("");
    });

}

function InitSelect2UserPIC() {
    $('#select2UserPIC').select2({
        placeholder: "User",
        id: "id",
        ajax: {
            url: '/Post/GetSelectUserPIC',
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
//END SECTION FILL PARAMETERS


function InitFloatingActionButton() {
    $('.floatingButton').on('click',
        function (e) {
            e.preventDefault();
            $(this).toggleClass('open');
            if ($(this).children('.fa').hasClass('fa-plus')) {
                $(this).children('.fa').removeClass('fa-plus');
                $(this).children('.fa').addClass('fa-close');
            }
            else if ($(this).children('.fa').hasClass('fa-close')) {
                $(this).children('.fa').removeClass('fa-close');
                $(this).children('.fa').addClass('fa-plus');
            }
            $('.floatingMenu').stop().slideToggle();
        }
    );
    $(this).on('click', function (e) {

        var container = $(".floatingButton");
        // if the target of the click isn't the container nor a descendant of the container
        if (!container.is(e.target) && $('.floatButtonMoveSection').has(e.target).length === 0) {
            if (container.hasClass('open')) {
                container.removeClass('open');
            }
            if (container.children('.fa').hasClass('fa-close')) {
                container.children('.fa').removeClass('fa-close');
                container.children('.fa').addClass('fa-plus');
            }
            $('.floatingMenu').hide();
        }

        // if the target of the click isn't the container and a descendant of the menu
        if (!container.is(e.target) && ($('.floatingMenu').has(e.target).length > 0)) {
            $('.floatingButton').removeClass('open');
            $('.floatingMenu').stop().slideToggle();
        }
    });
};
