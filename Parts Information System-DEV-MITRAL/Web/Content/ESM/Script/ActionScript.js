


function GetWorkflowLog(RequestNumber) {
    console.log("triggered");
    console.log(RequestNumber);

    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetWorkflowLog?&RequestNumber=' + RequestNumber,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                let x = $('#tbWorkflowLog').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: false,
                    data: data.Data.ListViewWorkflowLog,
                    columns: [

                        {
                            title: 'WorkflowLogID', data: 'WorkflowLogID'

                        },
                        {
                            title: 'Request Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Status Workflow', data: 'StatusWorkflow'

                        },
                        {
                            title: 'Reason', data: 'Reason'

                        },
                        {
                            title: 'Action Dated', data: 'ModifiedDated'

                        },
                        {
                            title: 'PIC', data: 'Actor'

                        }
                    ]
                });
            }
            else {
                alert("Service Error " + data.Data.Message);

            }



        },
        error: function (data) {

        }
    });
}
function LoadSMRequestNonTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetSMRequestNonTrading',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            console.log(data);
            if (data.Error == false) {
                let x = $('#tbMMRequestNonTrading').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListSMHeaderView,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnView" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button> <button title="Edit SM Request" type="button" id="btnEdit"  class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil"></i></button> <button title="Remove SM Request" type="button" id="btnRemove"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i></button>';
                            }
                        },

                        {
                            "bSortable": true, title: 'Request Number', data: 'RequestNumber',
                            render: function (data, type, row) {
                                return '<button type="button" title="View Detail SM Request" id="btnReq" class="btn btn-link">' + data + '</button>'
                            }
                        },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approver (CEG|Sourcing Lead|Buyer SCCP)', data: 'Approver'
                        },
                        {
                            title: 'PIC Sourcing', data: 'PICSourcing'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'SAP SM Number', data: 'SAPSMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            title: 'SAP Status', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return data;
                               
                            }
                        },
                        {
                            title: 'SLA SM Request', data: 'SlaRequest',
                            render: function (data, type, row) {
                                return data;
                            }
                        }

                    ]

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnReq', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    open("/ESM/SMRequestView?&RequestNumber=" + RN, "_self");

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    var ViewModal = document.getElementById('ViewModal');

                    ViewModal.style.display = 'block';
                    //GetMMDetailView(RN, RD);
                    GetWorkflowLog(RN);

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus != "Draft" && Data.ApprovalStatus != "Completed") {
                        alert("Data Tidak bisa Di Edit");
                    }
                    else {
                        open("/ESM/SMRequestFormEdit?&RequestNumber=" + Data.RequestNumber, "_Self");
                    }

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    console.log("Laetr");
                    if (Data.ApprovalStatus.toLowerCase() == "completed" || Data.ApprovalStatus.toLowerCase()=="draft") {
                        SoftDeleteSM(Data.RequestNumber);
                    } else {
                        alert("Request Cannot Blocked , Cause Approval status not Completed");
                    }
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}

function LoadSMRequestNonCompleted() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetSMRequestNonCompleted',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            console.log(data);
            if (data.Error == false) {
                let x = $('#tbMMRequestNonTrading').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListSMHeaderView,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnView" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button> <button title="Edit SM Request" type="button" id="btnEdit"  class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil"></i></button> <button title="Remove SM Request" type="button" id="btnRemove"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i></button>';
                            }
                        },

                        {
                            "bSortable": true, title: 'Request Number', data: 'RequestNumber',
                            render: function (data, type, row) {
                                return '<button type="button" title="View Detail SM Request" id="btnReq" class="btn btn-link">' + data + '</button>'
                            }
                        },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approver (CEG|Sourcing Lead|Buyer SCCP)', data: 'Approver'
                        },
                        {
                            title: 'PIC Sourcing', data: 'PICSourcing'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'SAP SM Number', data: 'SAPSMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            title: 'SAP Status', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return data;

                            }
                        },
                        {
                            title: 'SLA SM Request', data: 'SlaRequest',
                            render: function (data, type, row) {
                                return data;
                            }
                        }

                    ]

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnReq', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    open("/ESM/SMRequestView?&RequestNumber=" + RN, "_self");

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    var ViewModal = document.getElementById('ViewModal');

                    ViewModal.style.display = 'block';
                    //GetMMDetailView(RN, RD);
                    GetWorkflowLog(RN);

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus != "Draft" && Data.ApprovalStatus != "Completed") {
                        alert("Data Tidak bisa Di Edit");
                    }
                    else {
                        open("/ESM/SMRequestFormEdit?&RequestNumber=" + Data.RequestNumber, "_Self");
                    }

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    console.log("Laetr");
                    if (Data.ApprovalStatus.toLowerCase() == "completed" || Data.ApprovalStatus.toLowerCase() == "draft") {
                        SoftDeleteSM(Data.RequestNumber);
                    } else {
                        alert("Request Cannot Blocked , Cause Approval status not Completed");
                    }
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}

function LoadSMReport(type) {
    var uri = "/ESM/GetSMReport?&JenisSM=" + type;
    console.log(uri);
    $.ajax({
        async: false,
        type: "GET",
        url: uri,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            console.log(data);
            if (data.Error == false) {
                let x = $('#tbSMRequest').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListReportView,
                    columns: [

                        {
                            title: 'E-SM REQUEST #', data: 'RequestNumber',

                        },
                        {
                            title: 'CREATED BY', data: 'RequestorName',

                        },
                        {
                            title: 'E-SM CREATED ON', data: 'RequestDate',

                        },
                        {
                            title: 'E-SM STATUS', data: 'ApprovalStatus',

                        },
                        //{
                        //    title: 'AREA', data: 'SAPStatus',
                        //    render: function (data, type, row) {
                        //        return "-"
                        //    }

                        //},
                        //{
                        //    title: 'DEPT/BRANCH', data: 'SAPStatus',
                        //    render: function (data, type, row) {
                        //        return "-"
                        //    }

                        //},
                        {
                            title: 'PURCHASING GROUP', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                return data.PurchasingGroup;
                            }

                        },
                        {
                            title: 'ACCOUNT GROUP', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return "-"
                            }

                        },
                        {
                            title: 'SERVICE GROUP', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.ServiceGroup;
                                }
                            }

                        },
                        {
                            title: 'SERVICE  DESCRIPTION', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.ServiceDesc;
                                }
                            }

                        },
                        {
                            title: 'UOM', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.UOM;
                                }
                            }

                        },
                        {
                            title: 'VALUATION CLASS NO & DESCRIPTION', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.ValuationClass;
                                }
                            }

                        },
                        {
                            title: 'GL NO & DESCRIPTION', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.GL + "-" + data.GLDesc;
                                }
                            }

                        },
                        {
                            title: 'E-SM FINAL APPROVAL DATE', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return "-"
                            }

                        },
                        {
                            title: 'SAP STATUS', data: 'SAPStatus',

                        },
                        {
                            title: 'SAP SM#', data: 'SAPSMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        }

                    ]

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}
function LoadSMReportParams() {
    let StartDate = $("#txtParamStartDate").val();
    let EndDate = $("#txtParamEndDate").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let SMStatus = "";// $("#dpSMStatus").val();
    let ServiceDescription = $("#txtSearchServiceDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let ServiceGroup = $("#dpServiceGroup").val();
    let Plant = $("#dpPlant").val();
    let SMCategory = "";//$("#dpServiceCategory").val();

    let DataObject =
    {
        StartDate: StartDate,
        PlantCode: Plant,
        ServiceCategory: SMCategory,
        EndDate: EndDate,
        StatusWorkflow: StatusWorkflow,
        SMStatus: SMStatus,
        Purchasing: Purchasing,
        ServiceDescription: ServiceDescription,
        Valuation: Valuation,
        UOM: UOM,
        ServiceGroup: ServiceGroup

    };

    $.ajax({
        async: false,
        type: "POST",
        url: '/ESM/GetSMReqTrend',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Error == false) {
                const currentYear = new Date().getFullYear();
                const yearCurrTotals = getMonthlyTotals(currentYear, data.Data.ListSMReqTrend).slice(0, (new Date().getMonth() + 1));//hingga bulan terakhir saja;
                const yearPrevTotals = getMonthlyTotals(currentYear - 1, data.Data.ListSMReqTrend);
                //const formattedYear2024Data = year2024Totals.map((value, index) => [Date.UTC(currentYear, index, 1), value]).slice(0, (new Date().getMonth() + 1));//hingga bulan terakhir saja
                //const formattedYear2023Data = year2023Totals.map((value, index) => [Date.UTC(currentYear, index, 1), value]);

                const divElement = document.getElementById("container2");
                divElement.innerHTML = '';

                Highcharts.chart('container2', {

                    title: {
                        text: ''
                    },

                    xAxis: {
                        /*type: 'datetime'*/
                        categories : ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'] 
                    },

                    yAxis: {
                        title: {
                            text: 'Number of Requests'
                        }
                    },

                    //plotOptions: {
                    //    series: {
                    //        pointStart: Date.UTC(currentYear, 0, 1),
                    //        pointIntervalUnit: 'month'
                    //    }
                    //},

                    series: [
                        {
                            name: (currentYear - 1).toString(),
                            data: yearPrevTotals
                        },
                        {
                            name: currentYear.toString(),
                            data: yearCurrTotals
                        }
                    ],

                    responsive: {
                        rules: [{
                            condition: {
                                maxWidth: 500
                            },
                            chartOptions: {
                                legend: {
                                    layout: 'horizontal',
                                    align: 'center',
                                    verticalAlign: 'top'
                                }
                            }
                        }]
                    }

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

    $.ajax({
        async: false,
        type: "POST",
        url: '/ESM/GetSMReport',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Error == false) {
                //console.log('data.Data.ListReportView');
                //console.log(data.Data.ListReportView);
                //console.log(data.Data.ListReportView.SMReportDetailView);
                let y = $('#tbSMRequest').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    scrollX: true,
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListReportView,
                    columns: [

                        {
                            title: 'E-SM REQUEST #', data: 'RequestNumber',

                        },
                        {
                            title: 'CREATED BY', data: 'RequestorName',

                        },
                        {
                            title: 'E-SM CREATED ON', data: 'RequestDate',

                        },
                        {
                            title: 'E-SM STATUS', data: 'ApprovalStatus',

                        },
                        {
                            title: 'PURCHASING GROUP', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                let PurchasingGroup = '';
                                if (data != null) {
                                    PurchasingGroup = data.PurchasingGroup;
                                }
                                return PurchasingGroup;
                            }

                        },
                        {
                            title: 'AREA', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                let PlantCode = '';
                                if (data != null) {
                                    PlantCode = data.PlantCode;
                                }
                                return PlantCode;
                            }

                        },
                        {
                            title: 'DEPT/BRANCH', data: 'Dept'
                        },
                        {
                            title: 'SERVICE GROUP', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.ServiceGroup;
                                }
                            }

                        },
                        {
                            title: 'SERVICE  DESCRIPTION', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.ServiceDesc;
                                }
                            }

                        },
                        {
                            title: 'UOM', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.UOM;
                                }
                            }

                        },
                        {
                            title: 'VALUATION CLASS NO & DESCRIPTION', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.ValuationClass;
                                }
                            }

                        },
                        {
                            title: 'GL NO & DESCRIPTION', data: 'SMReportDetailView',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data.GL + "-" + data.GLDesc;
                                }
                            }

                        },
                        {
                            title: 'E-SM FINAL APPROVAL DATE', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return "-"
                            }

                        },
                        {
                            title: 'SAP STATUS', data: 'SAPStatus',

                        },
                        {
                            title: 'SAP SM#', data: 'SAPSMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            name: 'CEG', data: 'CEG'
                        },
                        {
                            name: 'DateCEG', data: 'DateCEG', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeCEG', data: 'LeadTimeCEG',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'SourcingLead', data: 'SourcingLead'
                        },
                        {
                            name: 'DateSL', data: 'DateSL', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSL', data: 'LeadTimeSL',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Sourcing', data: 'Sourcing'
                        },
                        {
                            name: 'DateSourcing', data: 'DateSourcing', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSourcing', data: 'LeadTimeSourcing',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Buyer', data: 'Buyer'
                        },
                        {
                            name: 'DateBuyer', data: 'DateBuyer', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeBuyer', data: 'LeadTimeBuyer',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },

                    ]

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}

function convertToDate(input) {
    if (!input) return "";
    let match = input.match(/\d+/);
    if (match) {
        let timestamp = parseInt(match[0]);
        let date = new Date(timestamp);
        return date.getFullYear() + '-' + (date.getMonth() + 1).toString().padStart(2, '0') + '-' + date.getDate().toString().padStart(2, '0');
    }
    return input;
}

function minutesToDays(min, ep) {
    let totalMinutes = min * ep,
        cd = 24 * 60,
        ch = 60,
        day = Math.floor(totalMinutes / cd),
        hour = Math.floor((totalMinutes - day * cd) / ch),
        minute = Math.round(totalMinutes - day * cd - hour * ch),
        pad = n => { return n < 10 ? '0' + n : n; };
    if (minute === 60) {
        hour++;
        minute = 0;
    }
    if (hour === 24) {
        day++;
        hour = 0;
    }
    return [(day > 0 ? `${day}` + (day > 1 ? ` days` : ` day`) : ""), (hour > 0 ? `${pad(hour)}` + (hour > 1 ? ` hours` : ` hour`) : ''), `${pad(minute)}` + (minute > 1 ? ` minutes` : ` minute`)].join(" ");
}

function getMonthlyTotals(year, data) {
    const monthlyTotals = Array.from({ length: 12 }, () => 0);

    for (const record of data) {
        const recordYear = Math.floor(record.YearMonth / 100);
        const recordMonth = record.YearMonth % 100 - 1; // Adjust month to be 0-based

        if (recordYear === year) {
            monthlyTotals[recordMonth] = record.TotalSMReq;
        }
    }

    return monthlyTotals;
}


function SoftDeleteSM(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/SoftDeleteSM?&RequestNumber=' + RequestNumber,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                alert("SM Request with Request Number " + RequestNumber + " Has been Blocked.");
                location.reload();
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (data) {
            alert("Service Error");
        }
    });
}
function CheckSAP2() {
    let Descriptions = $("#txtSAPSearchSMNR").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/CheckAvailabilitySMNew?&Descriptions=' + Descriptions,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error == false) {
                var CheckModal = document.getElementById('CheckModal');
                //CheckModal.style.display = 'block';
                $('#CheckModal').modal('show');
                openTab('tabx1');

                let x = $('#tbMMAvailability').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListAvailabilitySMDTO,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnDeletion" title="Deletion"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i></button>' +
                                    '<button title="Modify" type="button" id="btnModify" class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil" aria-hidden="true"></i></button>' +
                                    '<button title="Workflow Log" type="button" id="btnLog" class="btn btn-success detail">' +
                                    '<i class="fa fa-list" aria-hidden="true"></i></button>'

                            }
                        },
                        {
                            title: 'SAP SM Number',
                            data: 'SAPSMNo',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            title: 'Descriptions',
                            data: 'ReqDesc'

                        },
                        {
                            title: 'Service Group',
                            data: null,
                            render: function (data, type, row) {
                                return row.ServiceCode + ' - ' + row.ServiceDesc;
                            }
                        },
                        {
                            title: 'Valuation Class',
                            data: null,
                            render: function (data, type, row) {
                                return row.VClassCode + ' - ' + row.VClassDesc;
                            }
                        },
                        {
                            title: 'UOM',
                            data: 'UOM'
                        },
                        {
                            title: 'SM Status',
                            data: 'Status',
                            
                        },

                    ]

                });

                $('#tbMMAvailability tbody').on('click', '#btnDeletion', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMAvailability').DataTable().row($(this).parents('tr')).data();

                    ValidatioNDeletionSAP(Data.SAPSMNo, Data.ReqDesc, Data.VClassCode + ' - ' + Data.VClassDesc, Data.UOM, Data.Status);
                });
                $('#tbMMAvailability tbody').on('click', '#btnLog', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMAvailability').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.SAPSMNo;

                    GetWorkflowLogSAP(ID);
                });
                $('#tbMMAvailability tbody').on('click', '#btnModify', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMAvailability').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.Id;
                    let MATNR = Data.SAPSMNo;
                    //let BWKEY = Data.PlantCode;
                    let UOM = Data.UOM;
                    let Valuation = Data.VClassCode;
                    let MaterialGroup = Data.ServiceCode;
                    let Description = Data.ReqDesc;
                    //var Data = $('#tbMMAvailability').DataTable().row(this).data();
                    //console.log(s);
                    SAPSubmitDraftReq(ID, MATNR, UOM, Valuation, MaterialGroup, Description);

                });
                
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}
function CheckSAP() {
    let Descriptions = $("#txtSAPSearchMM").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/CheckAvailabilitySMNew?&Descriptions=' + Descriptions,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error == false) {
                var CheckModal = document.getElementById('CheckModal');
                //CheckModal.style.display = 'block';
                $('#CheckModal').modal('show');
                let x = $('#tbMMAvailability').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListAvailabilityMMDTO,
                    columns: [

                        {
                            title: 'SAP SM Number', data: 'MATNR',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            title: 'Descriptions', data: 'MAKTG'

                        },
                        {
                            title: 'UOM', data: 'MEINS'
                        }

                    ]

                });
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}
function ValidasiEditRemove(RequestNumber) {

    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/ValidasiEditDelete?&RequestNumber=' + RequestNumber,
        data: null,

        success: function (data) {

            if (data.Data.Error == true) {
                alert(data.Data.Message);
            }
            else {
                open("/ESM/MSEditRequestFormNonTrading?&RequestNumber=" + RequestNumber, "_Self");

            }

        },
        error: function (data) {

        }
    });
}
function CreateDraft() {
    let txtRequestNumber = $("#txtReqNumber").val();
    let txtRequestorName = $("#txtReqName").val();
    let txtRequestorEmail = $("#txtEmail").val();
    let txtPlantCode = $("#txtPlantCode").val();
    let txtPurchasing = $("#txtPurchasingGroup").val();
    let dpMMType = $("#dpMMType").val() + "-" + $("#dpMMType option:selected").text();
    let txtUOM = $("#txtUOM").val();
    let dpMaterialCategory = $("#dpMaterialCategory").val() + "-" + $("#dpMaterialCategory option:selected").text();
    let txtMaterialGroup = $("#txtMaterialGroupHdn").val();
    let txtGLDesc = $("#txtGLDesc").val();
    let txtGL = $("#txtGL").val();
    let Purpose = $("#txtPurpose").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();
    let WorkflowRole = $("#txtWorkflowRole").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let AdditionalText = $("#txtAdditionalText").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(filesUploads);

    console.log(fileupload[0]);
    let fileData = new FormData();


    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }



    fileData.append("IndustrySector", IndustrySector);

    fileData.append("WorkflowRole", WorkflowRole);
    fileData.append("RequestNumber", txtRequestNumber);
    fileData.append("ServiceCategory", dpMaterialCategory);
    fileData.append("PurchasingGroup", txtPurchasing);
    fileData.append("RequestorName", txtRequestorName);
    fileData.append("RequestorEmail", txtRequestorEmail);
    fileData.append("PlantCode", txtPlantCode);
    fileData.append("Purchasing", txtPurchasing);
    fileData.append("SMType", dpMMType);
    fileData.append("ServiceGroups", txtMaterialGroup);
    fileData.append("UOM", txtUOM);
    fileData.append("GL", txtGL);
    fileData.append("GLDesc", txtGLDesc);
    fileData.append("Purpose", Purpose);
    fileData.append("ServiceDescription", MaterialDescription);
    fileData.append("ValuationClass", ValuationClass);
    fileData.append("AdditionalText", AdditionalText);

    $.ajax({
        async: false,
        type: "POST",
        url: '/ESM/CreateDraft',
        data: fileData,
        /*accepts: "application/json",*/
        processData: false,
        contentType: false,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error == false) {
                alert("SM Request Has Been Saved As A Draft");
                open("/ESM/SMRequest", "_self");
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}
function CreateSMNonTrading() {
    let txtRequestNumber = $("#txtReqNumber").val();
    let txtRequestorName = $("#txtReqName").val();
    let txtRequestorEmail = $("#txtEmail").val();
    let txtPlantCode = $("#txtPlantCode").val();
    let txtPurchasing = $("#txtPurchasingGroup").val();
    let dpMMType = $("#dpMMType").val() + "-" + $("#dpMMType option:selected").text();
    let txtUOM = $("#txtUOM").val();
    let dpMaterialCategory = $("#dpMaterialCategory").val() + "-" + $("#dpMaterialCategory option:selected").text();
    let txtMaterialGroup = $("#txtMaterialGroupHdn").val();
    let txtGLDesc = $("#txtGLDesc").val();
    let txtGL = $("#txtGL").val();
    let Purpose = $("#txtPurpose").val();
    let ServiceDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();
    let WorkflowRole = $("#txtWorkflowRole").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let AdditionalText = $("#txtAdditionalText").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    if (fileupload.length < 0 || fileupload == null) {
        alert("Attachment Is Required");
    }


    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
    fileData.append("IndustrySector", IndustrySector);

    fileData.append("WorkflowRole", WorkflowRole);
    fileData.append("RequestNumber", txtRequestNumber);
    fileData.append("ServiceCategory", dpMaterialCategory);
    fileData.append("PurchasingGroup", txtPurchasing);
    fileData.append("RequestorName", txtRequestorName);
    fileData.append("RequestorEmail", txtRequestorEmail);
    fileData.append("PlantCode", txtPlantCode);
    fileData.append("Purchasing", txtPurchasing);
    fileData.append("SMType", dpMMType);
    fileData.append("ServiceGroups", txtMaterialGroup);
    fileData.append("UOM", txtUOM);
    fileData.append("GL", txtGL)
    fileData.append("GLDesc", txtGLDesc);
    fileData.append("Purpose", Purpose);
    fileData.append("ServiceDescription", ServiceDescription);
    fileData.append("ValuationClass", ValuationClass);
    fileData.append("AdditionalText", AdditionalText);

    if (filesUploads == null || fileupload == null || fileupload == "" || fileupload.length < 0 || $("#dpMaterialCategory").val() == "0" || $("#dpMaterialCategory").val() == 0 || txtPlantCode == "" || txtPlantCode == null || txtMaterialGroup == null || txtMaterialGroup == "" || txtUOM == "" || txtUOM == null
        || txtGL == "" || txtGL == null || txtGLDesc == "" || txtGLDesc == null || Purpose == "" || Purpose == null || ServiceDescription == "" || ServiceDescription == null || ValuationClass == "" || ValuationClass == null) {
        alert("Cannot Leave a Blank, Value Must Be Inputted");
    }

    else {
        console.log(AdditionalText);
        $.ajax({
            async: false,
            type: "POST",
            url: '/ESM/CreateSMNonTrading',
            data: fileData,
            /*accepts: "application/json",*/
            processData: false,
            contentType: false,
            beforeSend: function () {
                $.LoadingOverlay("show");
            },
            success: function (data) {
                if (data.Data.Error == false) {
                    alert("SM Request Has Been Submitted to CEG");
                    open("/ESM/SMRequest", "_self");


                }
                else {
                    alert(data.Data.Message);
                }
            },
            error: function (data) {

            },
            complete: function () {
                setTimeout(function () {
                    $.LoadingOverlay("hide");
                }, 1000);
            }
        });
    }
}
function LoadMMRequestForApprover() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetSMRequestForApprover',
        data: null,

        success: function (data) {
            console.log(data);
            if (data.Data.Error == false) {
                let x = $('#tbApprovalRequest').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListSMHeaderView,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnView" class="btn btn-warning">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'RequestNumber' },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approval Status', data: 'StatusWorkflowDesc'
                        },
                        {
                            title: 'SAP SM Number', data: 'SAPSMNumber'
                        }

                    ]

                });
                $('#tbApprovalRequest tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    if (RN == 'Non-Request') {
                        open("/ESM/SMApprovalViewSAP?&RequestNumber=" + Data.SAPSMNumber + "&AppStat=" + Data.ApprovalStatus, "_self");
                    } else {
                        open("/ESM/SMApprovalDetail?&RequestNumber=" + RN, "_self");
                    }
                    
                    //GetMMDetailView(RN, RD);

                });

            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}
function UpdateSMRequestSubmitNonTradingApproval() {

    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtReqEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let PurchasingGrp = $("#txtPurchasingGroup").val();
    let MaterialCategory = $("#txtMaterialCategory").val();
    let MaterialGrp = $("#txtMaterialGroupHdn").val();
    let GL = $("#txtGL").val();
    let GLDesc = $("#txtGLDesc").val();


    let Purpose = $("#txtPurpose").val();

    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let IndustrySector = $("#txtIndustrySector").val();
    //let MaterialType = $("#txtMM").val();
    let UOM = $("#txtUOM").val();
    let Reason = $("#txtReason").val();
    let AdditionalText = $("#txtAdditionalText").val();
    let EmailSourcings = "";
    if ($("#lbRole").val() == "SCCP") {
        EmailSourcings = $("dpSourcing").val();

    }
    else {
        EmailSourcings = $("dpSourcing").val("");

    }

    let valPlantCode = "";
    if ($('#ckPlant').is(':checked')) {
        valPlantCode = "All";
    }
    else {
        valPlantCode = $("#txtPlantCode").val();

    }
    let DataObject =
    {
        EmailSourcing: EmailSourcings,
        Reason: Reason,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        PlantCode: valPlantCode,
        PurchasingGroup: PurchasingGrp,
        ServiceCategory: MaterialCategory,
        UOM: UOM,
        ServiceGroups: MaterialGrp,
        GL: GL,
        GLDesc: GLDesc,
        Purpose: Purpose,
        ServiceDescription: MaterialDescription,
        ValuationClass: ValuationClass,
        IndustrySector: IndustrySector,
        AdditionalText:AdditionalText
        // MaterialType: MaterialType
    };
    if (PurchasingGrp == null || valPlantCode == null || UOM == null
        || GL == null || GLDesc == null || Purpose == null || MaterialDescription == null || ValuationClass == null) {
        alert("Value Must Be Inputted");
    }
    else {

        $.ajax({
            async: false,
            type: "POST",
            url: "/ESM/UpdateSMReqSubmitNonTradingApproval",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error == true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Data Have Been Updated See The OutComing Status ");
                    open("/ESM/SMApproval", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}
function Disposisi() {
    let RequestNumber = $("#txtReqNumber").val();
    let EmailDispo = $("#dpDisposisi").val();
    let Reason = $("#txtReason").val();
    if (Reason == "" || Reason == null || EmailDispo == "" || EmailDispo.includes("-- Select PIC --") || EmailDispo == null ) {
        alert("For Re-Assigning must be accompanied by a Reason and Selected Assignee");
    }
    else {
        $.ajax({
            async: false,
            type: "GET",
            url: '/ESM/Disposisi?&EmailDispo=' + EmailDispo + "&RequestNumber=" + RequestNumber + "&Reason=" + Reason,
            data: null,

            success: function (data) {

                if (data.Data.Error == false) {
                    alert("The Changes Have Been Saved Successfully. However, You Are No Longer Authorized to View The Request");
                    open("/ESM/SMApproval", "_self");
                }
                else {
                    alert("Service Error " + data.Data.Message);
                }

            },
            error: function (data) {

            }
        });

    }
}

function ViewWorkflowLog(RequestNumber) {

    $.ajax({
        async: false,
        type: "GET",
        url: "/ESM/GetSMWorkflowLog?&RequestNumber=" + RequestNumber,
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbWorkflowLog').DataTable({
                    "bDestroy": true,

                    paging: false,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: false,
                    bAutoWidth: false,
                    searching: false,
                    data: data.Data.ListViewWorkflowLog,
                    columns: [

                        { title: 'Workflow Log ID', data: 'WorkflowLogID', className: 'text-center' },
                        {
                            title: 'Request Number', data: 'RequestNumber', className: 'text-center'

                        },
                        {
                            title: 'Status Workflow', data: 'StatusWorkflow', className: 'text-center'
                        },
                        {
                            title: 'Reason', data: 'Reason', className: 'text-center'
                        },
                        {
                            title: 'Modified Dated', data: 'ModifiedDated', className: 'text-center'
                        },
                        {
                            title: 'PIC', data: 'ModifiedBy', className: 'text-center'
                        }

                    ]

                });

            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}
function Upload(RequestNumber) {
    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }

    fileData.append("RequestNumber", RequestNumber);


    $.ajax({
        async: false,
        type: "POST",
        url: '/ESM/SMUpload',
        data: fileData,
        cache: false,
        contentType: false,
        processData: false,
        success: function (data) {
            if (data.Error == true) {
                alert("Terjadi Kegagalan Upload Data :" + data.Message);
            }
            else {
                alert("Upload Berhasil");
                location.reload();
            }
        },
        error: function (data) {

        }
    });
}
function GetSMDetailForEdit(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/ESM/GetSMDetailForEdit?&RequestNumber=" + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            console.log(data);
            if (data.Data.Error == false) {
                let reqWFStatus = data.Data.DataSMHeaderView.WorkflowStatus;
                if (reqWFStatus == '09') {
                    $("#btnDirectBuyer").show();
                    $("#lblReason").show();
                    $("#txtReason").show();

                    $("#btnUpdateDraft").hide();
                    $("#btnUpdateSubmit").hide();
                }

                $("#txtReqDate").val(data.Data.DataSMHeaderView.RequestDate);
                $("#txtReqNumber").val(RequestNumber);

                $("#txtEmail").val(data.Data.DataSMHeaderView.RequestorEmail);
                $("#txtSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
                $("#txtApprover").val(data.Data.DataSMHeaderView.Approver);

                $("#txtReqName").val(data.Data.DataSMHeaderView.RequestorName);
                $("#txtBusinessArea").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#txtDepartemen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);

                //$("#txtItemCategoryGrp").val(data.Data.DataSMRequestDetail.ItemCategoryGroup);

                $("#txtPlantCode").val(data.Data.SMDetail.PlantCode);
                $("#txtPurchasingGroup").val(data.Data.SMDetail.PurchasingGroup);
                // $("#txtMMNumber").val(data.Data.DataMMRequestDetail.MMType);
                $("#txtAuthorization").val(data.Data.SMDetail.AuthorizationGroup);
                var servicGRP = data.Data.SMDetail.ServiceGroup;
                servicGRP = "Purchasing";
                $("#txtMaterialCategory").val(servicGRP);

                $("#txtDistrChanel").val(data.Data.SMDetail.DistrChanel);
                $("#txtUOM").val(data.Data.SMDetail.UOM);
                $("#txtTaxData").val(data.Data.SMDetail.TaxData);
                $("#txtExtend").val(data.Data.SMDetail.Extend);

                $("#txtSerialNoProfile").val(data.Data.SMDetail.SerialNumber);
                $("#txtManuf").val(data.Data.SMDetail.Manufacturer);
                $("#txtLoadingGrp").val(data.Data.SMDetail.LoadingGroup);
                $("#txtTransGrp").val(data.Data.SMDetail.TransGrp);
                $("#txtBatch").val(data.Data.SMDetail.Batch);
                $("#txtAvailability").val(data.Data.SMDetail.Availabilitys);
                $("#txtMaterialGroupHdn").val(data.Data.SMDetail.ServiceGroup);
                $("#txtMaterialGroup").val(data.Data.SMDetail.ServiceGroup + ' - ' + data.Data.SMDetail.ServiceGroupDesc);
                $("#txtMRP").val(data.Data.SMDetail.MRPType);
                $("#txtGL").val(data.Data.SMDetail.GL);
                $("#txtGLDesc").val(data.Data.SMDetail.GLDesc);
                $("#txtAdditionalText").text(data.Data.SMDetail.AdditionalText);

                $("#txtValuation").val(data.Data.SMDetail.ValuationClass);
                $("#txtPurpose").val(data.Data.SMDetail.Purpose);
                $("#txtWarehouseNumber").val(data.Data.SMDetail.WarehouseNumber);
                $("#txtExternalManufacturer").val(data.Data.SMDetail.ExternalManufacturer);
                $("#txtMaterialDescription").val(data.Data.SMDetail.ServiceDesc);
                $("#txtProfit").val(data.Data.SMDetail.ProfitCentre);
                $("#txtSalesOrg").val(data.Data.SMDetail.SalesOrg);
                $("#txtIndustrySector").val(data.Data.SMDetail.IndustrySector);
                $("#txtProd").val(data.Data.SMDetail.ProdHierarchy);
                $("#txtStoreLocation").val(data.Data.SMDetail.StoredLocation);
                $("#txtMM").val(data.Data.SMDetail.SMType);
                $("#txtAcct").val(data.Data.SMDetail.AcctAssmtGrpMat);
                $("#txtWorkflowRole").val(data.Data.EmployeeDetail.WorkflowRole);
                $("#lbDoc").html(data.Data.SMDetail.FileNames);
                $("#lbDoc").attr("href", data.Data.SMDetail.FileUrl)
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}
function LoadGL(valuationClass) {
    //let valuationClass = $("#txtValuationClass").val();
    console.log(valuationClass);
    var uri = "/ESM/LoadGl?&valuationClass=" + valuationClass;
    $.ajax({
        async: false,
        type: "GET",
        url: uri,
        //data: { pageNumber: pageNumber, pageSize: pageSize },

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbSKA1').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    data: data.Data.ListSKAT,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Number', data: 'SAKNR',
                            render: function (data, type, row) {
                                return data.replace(/^0+/, '');
                            }

                        },
                        {
                            title: 'Description', data: 'MCOD1'
                        }

                    ]

                });
                $('#tbSKA1 tbody').on('click', '#btnCheckout', function () {
                    var row = this.parentNode.parentNode;
                    var cells = row.getElementsByTagName('td');
                    $("#txtGL").val(cells[1].innerText);
                    $("#txtGLDesc").val(cells[2].innerText);
                    var GLmodal = document.getElementById('GLmodal');
                    GLmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.Message);
            console.log(e);
        },

        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}
function LoadEmployee() {
    $.ajax({
        url: '/ESM/GetEmployeeLogon', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error == false) {
                $("#txtSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
                $("#txtReqName").val(data.Data.EmployeeDetail.Employee_Name);
                $("#txtEmail").val(data.Data.EmployeeDetail.Email);
                $("#txtBusinessArea").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#txtDepartemen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);
                $("#txtWorkflowRole").val(data.Data.EmployeeDetail.WorkflowRole);

            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}
function LoadRequestNumber() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetRequestNumber',
        data: null,

        success: function (data) {
            $("#txtReqNumber").val(data.Data.RequestNumber);
        },
        error: function (data) {

        }
    });
}
function LoadBatchNonTrading() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetServiceNumber',
        data: null,

        success: function (data) {
            console.log(data);
            if (data.Data.Error == false) {
                let x = $('#tbBatch').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,

                    data: data.Data.ListT023,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'MATKL'

                        },
                        {
                            title: 'Description', data: 'Description'
                        },
                        { title: 'Category', data: 'Category' }


                    ]


                });
                $('#tbBatch tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MATKL = Data.MATKL;
                    let Desc = Data.Description;

                    $("#txtMaterialGroup").val(MATKL + ' - ' + Desc);
                    $("#txtMaterialGroupHdn").val(MATKL);
                
                    var Batchmodal = document.getElementById('BatchModal');
                    Batchmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadServiceGroupLongDesc() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/LoadServiceGroupLongDesc',
        data: null,

        success: function (data) {
            console.log(data);
            if (data.Data.Error == false) {
                let x = $('#tbBatch').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,

                    data: data.Data.ListT023LongDesc,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'MATKL'

                        },
                        {
                            title: 'Description', data: 'Description'
                        },
                        { title: 'Category', data: 'Category' },
                        { title: 'CEG', data: 'CEG' },
                        { title: 'Sourcing Lead', data: 'SourcingLead' },
                        { title: 'Buyer SCCP', data: 'BuyerSCCP' },
                        { title: 'Valuation Class', data: 'ValuationClass' }


                    ]


                });
                $('#tbBatch tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MATKL = Data.MATKL;
                    let Desc = Data.Description;

                    $("#txtMaterialGroup").val(MATKL + ' - ' + Desc);
                    $("#txtMaterialGroupHdn").val(MATKL);

                    var Batchmodal = document.getElementById('BatchModal');
                    Batchmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadServiceGroupLongDescForApproval() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/LoadServiceGroupLongDesc',
        data: null,

        success: function (data) {
            console.log(data);
            if (data.Data.Error == false) {
                let x = $('#tbBatch').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,

                    data: data.Data.ListT023LongDesc,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'MATKL'

                        },
                        {
                            title: 'Description', data: 'Description'
                        },
                        { title: 'Category', data: 'Category' },
                        { title: 'CEG', data: 'CEG' },
                        { title: 'Sourcing Lead', data: 'SourcingLead' },
                        { title: 'Buyer SCCP', data: 'BuyerSCCP' },
                        { title: 'Valuation Class', data: 'ValuationClass' }


                    ]


                });
                $('#tbBatch tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MATKL = Data.MATKL;
                    let Desc = Data.Description;

                    $("#txtMaterialGroup").val(MATKL + ' - ' + Desc);
                    $("#txtMaterialGroupHdn").val(MATKL);

                    var Batchmodal = document.getElementById('ServiceModal');
                    Batchmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadUOM() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT006',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbUOM').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    data: data.Data.ListT006,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Satuan', data: 'MSEHI'

                        },
                        {
                            title: 'Description', data: 'TEXT'
                        }

                    ]

                });
                $('#tbUOM tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MSEHI = Data.MSEHI;

                    $("#txtUOM").val(MSEHI + "-" + Data.TEXT);
                    $("#txtUOMHdn").val(MSEHI);
                    var UOMmodal = document.getElementById('UOMModal');
                    UOMmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}
function LoadPurchasing() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT024',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbPurchasing').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    bAutoWidth: false,
                    //scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListT024,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'EKGRP'

                        },
                        {
                            title: 'Name', data: 'EKNAM'
                        }

                    ]

                });
                $('#tbPurchasing tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    //let EKGRP = Data.EKGRP;

                    $("#txtPurchasingGroup").val(Data.EKGRP + "-" + Data.EKNAM);
                    var Purchasingmodal = document.getElementById('PurchasingModal');
                    Purchasingmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}

function LoadPlantCode() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT001W',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbPlantCode').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,
                    data: data.Data.ListT001W,
                    columns: [
                        {

                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'WERKS'

                        },
                        {
                            title: 'Name', data: 'NAME1'
                        },
                        { title: 'Address', data: 'STRAS' },
                        { title: 'City', data: 'ORT01' }


                    ]


                });
                $('#tbPlantCode tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    console.log(Data);
                    $("#txtPlantCode").val(Data.WERKS + "-" + Data.NAME1);
                    $("#txtStoreLocation").val(Data.STRAS);
                    let Plantmodal = document.getElementById('PlantModal');
                    Plantmodal.style.display = 'none';

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadVCT025T() {
    let x = "";
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetVCT025T',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbT025T').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListT025T,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'BKLAS'

                        },
                        {
                            title: 'Description', data: 'BKBEZ'
                        }

                    ]

                });
                $('#tbT025T tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let BKLAS = Data.BKLAS;

                    $("#txtValuation").val(BKLAS);
                    $("#txtValuationClass").val(BKLAS);
                    var Valuationmodal = document.getElementById('Valuationmodal');
                    Valuationmodal.style.display = 'none';
                    
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadServiceCategory() {
    $.ajax({
        url: '/EMM/GetMaterialCategory', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            // Handle the response from the controller here
            if (data.Data.Error == false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListMaterialCategory;
                for (var i = 0; i < 2; i++) {
                    RoleData1 += "<option value = 'SERV'>Purcasing</option>";
                }
                $("#dpMaterialCategory").append(RoleData1);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}

function ValidatioNDeletionSAP(SAPSMNumber, Descriptions, ValClass, UOM, Prefix) {
    openTab('tabx2');
    if (Prefix === "ACTIVE") {
        $("#lbTypeSAP").text("Blocked Request");
    }
    else {
        $("#lbTypeSAP").text("UnBlocked Request");
    }
    $("#lbROWID").text("xxx");
    $("#lbSAPMMNumber").text(SAPSMNumber);
    $("#lbSAPDescription").text(Descriptions);
    $("#lbValClassSAP").text(ValClass);
    $("#lbUOMSAP").text(UOM);

}

function SubmitDeletionNonRequest() {
    let RowID = $("#lbROWID").text();
    let SAPSMNumber = $("#lbSAPMMNumber").text();
    let Description = $("#lbSAPDescription").text();
    //let Plant = $("#lbPlantSAP").text();
    let UOM = $("#lbUOMSAP").text();
    let Reason = $("#txtReasonSAP").val();

    if (Reason === null || Reason === "") {
        alert("You Must Enter The Reason For The Request");
    }
    else {

        let DataObject =
        {
            SAPMMNumber: SAPSMNumber,
            Description: Description,
            UOM: UOM,
            Reason: Reason
        };

        $.ajax({
            async: false,
            type: "POST",
            url: "/ESM/DeletionNonRequest",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error === true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert(data.Data.Message);
                    open("/ESM/SMCompletedList", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}

function SAPSubmitDraftReq(ID, MATNR, UOM, Valuation, MaterialGroup, Description) {
    
    let DataObject =
    {
        MATNR: MATNR,
        MarcId: ID,
        //Plant: BWKEY,
        UOM: UOM,
        ValuationClass: Valuation,
        MaterialGroup: MaterialGroup,
        MaterialDescription: Description,
        ModifyReason: "Modify SAP Non Request"

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/ESM/SAPSubmitDraftReq',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                alert("Modify Request as Draft")
                location.reload();
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }

    });
}

function ViewSAPModify() {
    //console.log('ViewSAPModify');
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/ViewSAPModify',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                var CheckModal = document.getElementById('CheckModal');
                $('#tbSAPModify').DataTable({
                    "bDestroy": true,
                    //retrieve: true,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ViewSAPModify,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnRemove" title="Remove Request"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i></button>' +
                                    '<button type="button" id="btnSLALog" title="View SLA"  class="btn btn-primary detail">' +
                                    '<i class="fa fa-calendar"></i></button>' +
                                    '<button title="Edit Modify Request" type="button" id="btnEdit" class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil" aria-hidden="true"></i></button>' +
                                    '<button title="Workflow Log" type="button" id="btnLog" class="btn btn-success detail">' +
                                    '<i class="fa fa-list" aria-hidden="true"></i></button>'

                            }
                        },
                        {
                            title: 'Request Number',
                            data: null,
                            render: function (data, type, row) {
                                return '-';
                            }
                        },
                        {
                            title: 'SAP SM Number', data: 'MATNR'
                        },
                        {
                            title: 'Service Descriptions', data: 'MaterialDescription'
                        },
                        {
                            title: 'Service Group', data: 'MaterialGroup'
                        },
                        {
                            title: 'Requested Date', data: 'RequestedDated'
                        },
                        {
                            title: 'Valuation Class', data: 'ValuationClass'
                        },
                        {
                            title: 'UOM', data: 'UOM'
                        },
                        {
                            title: 'Approver', data: 'ModifyApprover'
                        },
                        {
                            title: 'SM Status', data: 'WorkflowStatus'
                        }

                    ],


                });


                $('#tbSAPModify tbody').on('click', '#btnSLALog', function () {
                    // Get the DataTable API
                    let Data = $('#tbSAPModify').DataTable().row($(this).parents('tr')).data();


                    var ViewModal = document.getElementById('SAPSLAModal');
                    ViewModal.style.display = 'block';
                    ViewSLASAP(Data.MATNR);
                });
                $('#tbSAPModify tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = $('#tbSAPModify').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.MATNR;
                    SAPRemoveValidation(ID)
                });

                $('#tbSAPModify tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = $('#tbSAPModify').DataTable().row($(this).parents('tr')).data();
                    //console.log(Data);
                    let MATNR = Data.MATNR;
                    SAPModifyValidation(MATNR)
                });
            }
            else {
                alert(data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}

function SAPModifyValidation(RequestNumber) {


    let DataObject =
    {
        MATNR: RequestNumber
    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/ESM/SAPModifyValidation',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                open("/ESM/SMNonRequestFormEdit?&RequestNumber=" + RequestNumber + "&ReqType=Modify Request", "_self");
            }
            else {
                if (data.Data.Message === "Proceed") {
                    alert("The Request Cannot Be Edited, Because It Already Proceed To Active Workflow");

                }
                else {
                    alert(data.Data.Message);

                }
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }

    });
}

function GetSMNonRequestDetailForEdit(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/ESM/GetSMNonRequestDetailForEdit?&RequestNumber=" + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            console.log(data);
            if (data.Data.Error == false) {
                let reqWFStatus = data.Data.DataSMHeaderView.WorkflowStatus;
                if (reqWFStatus == '09') {
                    $("#btnDirectBuyer").show();
                    $("#lblReason").show();
                    $("#txtReason").show();

                    $("#btnUpdateDraft").hide();
                    $("#btnUpdateSubmit").hide();
                }

                $("#txtReqDate").val(data.Data.DataSMHeaderView.RequestDate);
                $("#txtReqNumber").val(RequestNumber);

                $("#txtEmail").val(data.Data.DataSMHeaderView.RequestorEmail);
                $("#txtSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
                $("#txtApprover").val(data.Data.DataSMHeaderView.Approver);

                $("#txtReqName").val(data.Data.DataSMHeaderView.RequestorName);
                $("#txtBusinessArea").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#txtDepartemen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);

                //$("#txtPlantCode").val(data.Data.SMDetail.PlantCode);
                //$("#txtPurchasingGroup").val(data.Data.SMDetail.PurchasingGroup);
                $("#txtAuthorization").val(data.Data.SMDetail.AuthorizationGroup);
                //var servicGRP = data.Data.SMDetail.ServiceGroup;
                //servicGRP = "SERV";
                $("#txtMaterialCategory").val('SERV');

                //$("#txtDistrChanel").val(data.Data.SMDetail.DistrChanel);
                $("#txtUOM").val(data.Data.SMDetail.UOM);
                $("#txtUOMHdn").val(data.Data.SMDetail.UOM);
                //$("#txtTaxData").val(data.Data.SMDetail.TaxData);
                //$("#txtExtend").val(data.Data.SMDetail.Extend);

                //$("#txtSerialNoProfile").val(data.Data.SMDetail.SerialNumber);
                //$("#txtManuf").val(data.Data.SMDetail.Manufacturer);
                //$("#txtLoadingGrp").val(data.Data.SMDetail.LoadingGroup);
                //$("#txtTransGrp").val(data.Data.SMDetail.TransGrp);
                //$("#txtBatch").val(data.Data.SMDetail.Batch);
                //$("#txtAvailability").val(data.Data.SMDetail.Availabilitys);
                $("#txtMaterialGroupHdn").val(data.Data.SMDetail.ServiceGroup);
                $("#txtMaterialGroup").val(data.Data.SMDetail.ServiceGroup + ' - ' + data.Data.SMDetail.ServiceGroupDesc);
                //$("#txtMRP").val(data.Data.SMDetail.MRPType);
                //$("#txtGL").val(data.Data.SMDetail.GL);
                //$("#txtGLDesc").val(data.Data.SMDetail.GLDesc);
                $("#txtAdditionalText").text(data.Data.SMDetail.AdditionalText);

                $("#txtValuation").val(data.Data.SMDetail.ValuationClass);
                $("#txtPurpose").val(data.Data.SMDetail.Purpose);
                //$("#txtWarehouseNumber").val(data.Data.SMDetail.WarehouseNumber);
                //$("#txtExternalManufacturer").val(data.Data.SMDetail.ExternalManufacturer);
                $("#txtMaterialDescription").val(data.Data.SMDetail.ServiceDesc);
                //$("#txtProfit").val(data.Data.SMDetail.ProfitCentre);
                //$("#txtSalesOrg").val(data.Data.SMDetail.SalesOrg);
                //$("#txtIndustrySector").val(data.Data.SMDetail.IndustrySector);
                //$("#txtProd").val(data.Data.SMDetail.ProdHierarchy);
                //$("#txtStoreLocation").val(data.Data.SMDetail.StoredLocation);
                //$("#txtMM").val(data.Data.SMDetail.SMType);
                //$("#txtAcct").val(data.Data.SMDetail.AcctAssmtGrpMat);
                $("#txtWorkflowRole").val(data.Data.EmployeeDetail.WorkflowRole);
                //$("#lbDoc").html(data.Data.SMDetail.FileNames);
                //$("#lbDoc").attr("href", data.Data.SMDetail.FileUrl)
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}

function SAPSubmitModify(RequestNumber) {
    let ValuationClass = $("#txtValuation").val();
    let UOM = $("#txtUOMHdn").val();
    let ModifyReason = $("#txtReason").val();
    let MaterialGroup = $("#txtMaterialGroupHdn").val();
    let Descriptions = $("#txtMaterialDescription").val();
    let MATNR = RequestNumber;


    let ObjectData =
    {
        MATNR: MATNR,
        ModifyReason: ModifyReason,
        ValuationClass: ValuationClass,
        UOM: UOM,
        MaterialGroup: MaterialGroup,
        MaterialDescription: Descriptions
    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/ESM/SAPSubmtiModify',
        data: JSON.stringify(ObjectData),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {

            if (data.Data.Error == false) {
                alert("Modify Request Has Been Submitted");
                open("/ESM/SMCompletedList", "_self");
            }
            else {
                alert("Service Error " + data.Data.Message);
            }

        },
        error: function (data) {

        }
    });


}
function UpdateSMGroup2() {

    let Reason = $("#txtReasonForSGChange").val();
    let ReqNumber = $("#txtReqNumber").val();
    let SrvGroup = $("#txtMaterialGroupHdn").val();

    if (Reason === "" || Reason === null) {
        alert("Reason For Service Group Change Is Required");
    }
    else {
        let DataObject =
        {
            Reason: Reason,
            RequestNumber: ReqNumber,
            ServiceGroup: SrvGroup

        };

        $.ajax({
            async: false,
            type: "POST",
            url: "/ESM/UpdateServiceGroup",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error === true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert(data.Data.Message);
                    open("/ESM/SMApproval", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}

function UpdateSMGroup() {

    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtReqEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let PurchasingGrp = $("#txtPurchasingGroup").val();
    let MaterialCategory = $("#txtMaterialCategory").val();
    let MaterialGrp = $("#txtMaterialGroupHdn").val();
    let GL = $("#txtGL").val();
    let GLDesc = $("#txtGLDesc").val();
    let Purpose = $("#txtPurpose").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let UOM = $("#txtUOM").val();
    let Reason = $("#txtReasonForSGChange").val();
    let AdditionalText = $("#txtAdditionalText").val();
    let EmailSourcings = "";

    if (Reason == null || Reason == "") {
        alert("Please Input Reason Of The Changes");
        return false;
    }

    if ($("#lbRole").val() == "SCCP") {
        EmailSourcings = $("dpSourcing").val();

    }
    else {
        EmailSourcings = $("dpSourcing").val("");

    }

    let valPlantCode = "";
    if ($('#ckPlant').is(':checked')) {
        valPlantCode = "All";
    }
    else {
        valPlantCode = $("#txtPlantCode").val();

    }
    let DataObject =
    {
        EmailSourcing: EmailSourcings,
        Reason: Reason,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        PlantCode: valPlantCode,
        PurchasingGroup: PurchasingGrp,
        ServiceCategory: MaterialCategory,
        UOM: UOM,
        ServiceGroups: MaterialGrp,
        GL: GL,
        GLDesc: GLDesc,
        Purpose: Purpose,
        ServiceDescription: MaterialDescription,
        ValuationClass: ValuationClass,
        IndustrySector: IndustrySector,
        AdditionalText: AdditionalText
    };
    if (PurchasingGrp == null || valPlantCode == null || UOM == null
        || GL == null || GLDesc == null || Purpose == null || MaterialDescription == null || ValuationClass == null) {
        alert("Value Must Be Inputted");
    }
    else {

        $.ajax({
            async: false,
            type: "POST",
            url: "/ESM/UpdateServiceGroup",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error == true) {
                    alert(data.Data.Message);
                }
                else {
                    alert(data.Data.Message);
                    open("/ESM/SMApproval", "_self");


                }
            },
            error: function (data) {
                alert("An error occurred. Please try refreshing the page or logging in again. If the issue persists, please contact your SCIS admin support!");
            }
        });
    }
}

function GetWorkflowLogSAP(Id) {
    openTab('tabx3');
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetWorkflowLog?&RequestNumber=NR-' + Id,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                $('#tbMMAvailabilityLog').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: false,
                    searching: false,
                    data: data.Data.ListViewWorkflowLog,
                    columns: [

                        //{
                        //  title:'WorkflowLogID',  data: 'WorkflowLogID'

                        //},
                        {
                            title: 'Request Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Status Workflow', data: 'StatusWorkflow'

                        },
                        {
                            title: 'Reason', data: 'Reason'

                        },
                        {
                            title: 'Action Dated', data: 'ModifiedDated'

                        },
                        {
                            title: 'PIC', data: 'Actor'

                        }
                    ]
                });
            }
            else {
                alert("Service Error " + data.Data.Message);

            }



        },
        error: function (data) {

        }
    });
}