$tablePo = $('#table-po');
var baseUrl = location.origin;
var myMultipleLineChart;

$(document).ready(function () {
    InitSelect2AccountAssignment();
    InitSelect2PaymentMilestone();
    InitTableBopMonthlyReport();
    GetData();
    //InitPlanVsActualChart();
})

function InitSelect2PaymentMilestone() {
    var datas = [
        {
            id: 2,
            text: 'Full Payment'
        },
        {
            id: 3,
            text: 'Down Payment'
        },
        {
            id: 5,
            text: 'Approval Drawing'
        },
        {
            id: 6,
            text: 'Material Ready to Ship'
        },
        {
            id: 7,
            text: 'Material on Site'
        },
        {
            id: 8,
            text: 'Installation/Commissioning'
        },
        {
            id: 9,
            text: 'Retention'
        }
    ];

    $('#select2PaymentMilestone').select2({
        placeholder: "Payment Milestone",
        allowClear: true,
        data: datas,
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2PaymentMilestone + span").addClass("border border-warning");
}

function InitSelect2AccountAssignment() {

    var datas = [
        {
            id: 'Q',
            text: 'Q - Proj. make-to-order'
        },
        {
            id: 'P',
            text: 'P - Project'
        },
        {
            id: 'A',
            text: 'A - Asset'
        },
        {
            id: 'F',
            text: 'F - Order'
        },
        {
            id: 'K',
            text: 'K - Cost Center'
        }
    ];

    $('#select2AccountAssignment').select2({
        placeholder: "Account Assignment",
        allowClear: true,
        data: datas,
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2AccountAssignment + span").addClass("border border-warning");
}

function GetData() {
    /*var actionUrlGrid = '/Post/BopMonthlyReportChart';*/
    var actionUrlChart = '/Post/BopMonthlyReportTopChart';

    var param = {
        "PeriodFrom": $("#periodFrom").val() ?? "",
        "PeriodTo": $("#periodTo").val() ?? "",
        "AccountAssignment": $("#select2AccountAssignment option:selected").val() ?? "",
        "PaymentMilestone": $("#select2PaymentMilestone option:selected").val() ?? "",
    };

    $.getJSON(actionUrlChart, param, function (response) {
        if (response != null) {
            //console.log(response);
            InitPlanVsActualChart(response);
        } else {
            console.log("kosong");
        }
    });

    //$.getJSON(actionUrlGrid, function (response) {
    //    if (response != null) {
    //        console.log(response);
    //    } else {
    //        console.log("kosong");
    //    }
    //});
}


function InitTableBopMonthlyReport() {
    $('#table-po').bootstrapTable({
        detailView: false,
        url: '/Post/BopMonthlyReportChart',
        method: 'post',
        contentType: 'application/x-www-form-urlencoded',
        queryParams: function (p) {

            var param = {
                "PeriodFrom": $("#periodFrom").val() ?? "",
                "PeriodTo": $("#periodTo").val() ?? "",
                "AccountAssignment": $("#select2AccountAssignment option:selected").val() ?? "",
                "PaymentMilestone": $("#select2PaymentMilestone option:selected").val() ?? "",
            };

            return {
                model: param,
            };
        },
        pagination: true,
        serverSort: false,
        responseHandler: function (res) {
            return res.result;
        },
        columns: [
            {
                title: 'No',
                field: 'No',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                formatter: runningFormatterNoPaging
            },
            {
                title: 'PO Number',
                field: 'PO_Number',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Vendor Name',
                field: 'VendorName',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Currency',
                field: 'Currency',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Total Amount Plan',
                field: 'PlanAmount',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: currencyFormatter,
            },
            {
                title: 'Total Amount Actual',
                field: 'ActualAmount',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: currencyFormatter,
            },
            {
                title: 'Plan Due Date',
                field: 'PlanDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: dateSAPFormatter
            },
            {
                title: 'Actual Due Date',
                field: 'ActualDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: dateSAPFormatter
            },
            {
                title: 'Diff Amount',
                field: 'DiffAmount',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: currencyFormatter,
            },
            {
                title: 'Milestone Status',
                field: 'MilestoneStatusText',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
            }
        ]
    });
}

function InitPlanVsActualChart(response) {

    /*   console.log(response);*/
    var data = response.result;

    var month = [];
    var planAmount = [];
    var actualAmount = [];

    //var month = ['January', 'February', 'March', 'April', 'May', 'June',
    //    'July', 'August', 'September', 'October', 'November', 'December'];

    //data.forEach(function (result) {
    //    month.forEach(function (item) {
    //        if (item != result.MMonth) {
    //            month.push(item + " " + result.IYear);
    //            planAmount.push(0);
    //            actualAmount.push(0);
    //        } else {
    //            month.push(result.MMonth + " " + result.IYear);
    //            planAmount.push(result.PlanAmount);
    //            actualAmount.push(result.ActualAmount);
    //        }
    //    });

    //});

    //console.log(month);
    //console.log(planAmount);
    //console.log(actualAmount);

    data.forEach(function (result) {
        month.push(result.MMonth + " " + result.IYear);
        planAmount.push(result.PlanAmount);
        actualAmount.push(result.ActualAmount);
    });

    const planAmountSum = planAmount.reduce((partialSum, a) => partialSum + a, 0);
    const actualAmountSum = actualAmount.reduce((partialSum, a) => partialSum + a, 0);

    InitDetailGrid(planAmountSum, actualAmountSum);

    var multipleLineChart = document.getElementById('planVsActualChart').getContext('2d');

    myMultipleLineChart = new Chart(multipleLineChart, {
        type: 'bar',
        data: {
            labels: month,
            datasets: [{
                label: "Bop Incoming Plan",
                borderColor: "#000000",
                pointBorderColor: "#FFF",
                pointBackgroundColor: "#000000",
                pointBorderWidth: 2,
                pointHoverRadius: 4,
                pointHoverBorderWidth: 1,
                pointRadius: 4,
                backgroundColor: '#000000',
                fill: true,
                borderWidth: 2,
                data: planAmount,
            }, {
                label: "Bop Incoming Actual",
                borderColor: "#f0ad4e",
                pointBorderColor: "#FFF",
                pointBackgroundColor: "#f0ad4e",
                pointBorderWidth: 2,
                pointHoverRadius: 4,
                pointHoverBorderWidth: 1,
                pointRadius: 4,
                backgroundColor: '#f0ad4e',
                fill: true,
                borderWidth: 2,
                data: actualAmount
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            legend: {
                position: 'bottom',
            },
            animation: {
                duration: 1,
                onComplete: function () {
                    var chartInstance = this.chart,
                        ctx = chartInstance.ctx;
                    ctx.textAlign = 'center';
                    ctx.fillStyle = "rgba(0, 0, 0, 1)";
                    ctx.textBaseline = 'bottom';

                    // Loop through each data in the datasets

                    this.data.datasets.forEach(function (dataset, i) {
                        var meta = chartInstance.controller.getDatasetMeta(i);
                        meta.data.forEach(function (bar, index) {
                            var data = dataset.data[index];

                            var dataCustom;
                            if (data >= 1e9) {
                                dataCustom = parseInt((data / 1e6).toFixed(0)).toLocaleString() + ' million';
                            } else if (data >= 1e6) {
                                dataCustom = parseInt((data / 1e6).toFixed(1)).toLocaleString() + ' million';
                            } else if (data >= 1e3) {
                                dataCustom = parseInt((data / 1e3).toFixed(1)).toLocaleString() + ' thousand';
                            } else {
                                dataCustom = parseInt(data).toLocaleString();
                            }

                            ctx.fillText(dataCustom, bar._model.x, bar._model.y - 5);

                        });
                    });
                }
            },
            tooltips: {
                bodySpacing: 4,
                mode: "nearest",
                intersect: 0,
                position: "nearest",
                xPadding: 10,
                yPadding: 10,
                caretPadding: 10,
                callbacks: {
                    label: function (tooltipItem, data) {
                        return tooltipItem.yLabel.toFixed(2).replace(/\d(?=(\d{3})+\.)/g, '$&,');
                    }
                }
            },
            layout: {
                padding: { left: 15, right: 15, top: 15, bottom: 15 }
            },
            scales: {
                yAxes: [{
                    display: true,
                    ticks: {
                        suggestedMin: 0,    // minimum will be 0, unless there is a lower value.
                        callback: function (value, index, values) {
                            if (value >= 1e9) {
                                return parseInt((value / 1e6).toFixed(0)).toLocaleString() + ' million';
                            } else if (value >= 1e6) {
                                return parseInt((value / 1e6).toFixed(1)).toLocaleString() + ' million';
                            } else if (value >= 1e3) {
                                return parseInt((value / 1e6).toFixed(1)).toLocaleString() + ' thousand';
                            } else {
                                return parseInt(value).toLocaleString();
                            }
                        }
                    }
                }]
            }
        }
    });

    myMultipleLineChart.update();
}

function InitDetailGrid(incomingPlan, incomingActual) {
    $incomingPlan = $('#totIncomingPlan');
    $incomingActual = $('#totIncomingActual');

    $incomingActual.text(incomingPlan.toLocaleString('en-US'));
    $incomingPlan.text(incomingActual.toLocaleString('en-US'));
}

function DestroyChart() {
    if (myMultipleLineChart) {
        myMultipleLineChart.destroy();
        myMultipleLineChart = null;
    }
}

function validateDateFilter(dateFrom, dateTo) {
    if (!dateFrom && !dateTo) {
        return 1;
    }

    if (dateFrom && !dateTo) {
        return 2;
    }

    if (dateFrom && dateTo) {
        var dateFrom = new Date(dateFrom);
        var dateTo = new Date(dateTo);

        var monthFrom = dateFrom.getFullYear() * 12 + dateFrom.getMonth();
        var monthTo = dateTo.getFullYear() * 12 + dateTo.getMonth();
        var differenceInMonths = monthTo - monthFrom;

        // Check if the difference is greater than 365 days
        if (differenceInMonths > 12) {
            return 3;
        } else {
            return 1;
        }
    }
}

function SearchClick() {
    var PeriodFrom = $("#periodFrom").val();
    var PeriodTo = $("#periodTo").val();

    var validateDate = validateDateFilter(PeriodFrom, PeriodTo);

    if (validateDate == 1) {
        DestroyChart();
        $('#table-po').bootstrapTable("refresh");
        GetData();
    } else if (validateDate == 2) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "If Date From is filled, Date To must also be filled.",
        });
    } else {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "The difference between Date From and Date To should not be more than 1 year.",
        });
    }
}

function DownloadReportBOP() {

    var param = {
        "PeriodFrom": $("#periodFrom").val() ?? "",
        "PeriodTo": $("#periodTo").val() ?? "",
        "AccountAssignment": $("#select2AccountAssignment option:selected").val() ?? "",
        "PaymentMilestone": $("#select2PaymentMilestone option:selected").val() ?? "",
    };

    $.ajax({
        cache: false,
        async: false,
        url: 'DownloadBOPData',
        method: 'GET',
        data: param,
        success: function (res) {
            url = "/POST/DownloadResultReportExcelBOP?guid=" + res
            window.open(url, '_blank');
        },
        error: function (err) {
            swalSuccess(' failed Download!');
        }
    })
}