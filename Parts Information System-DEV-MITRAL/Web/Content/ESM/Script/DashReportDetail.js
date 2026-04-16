$(document).ready(function () {

    //LoadSMReport("Non Trading");
    LoadDPPurchasing();
    LoadDPServiceGroup();
    LoadDPValuation();
    LoadDPUOM();
    LoadDPPlantCode();

    var queryString = window.location.search;
    var urlParams = new URLSearchParams(queryString);
    var fStsWorkFlow = urlParams.get('fStsWorkFlow');

    $("#dpWorkflow").val(fStsWorkFlow);

    LoadSMReportParams();

function exportToExcel() {
    var table = document.getElementById('tbSMRequestForExcel');

    var wb = XLSX.utils.table_to_book(table);
    $('#tbSMRequestForExcel tbody').empty();
    var ws = wb.Sheets[wb.SheetNames[0]];

    var wscols = [
        {wch: 14 },
        {wch: 20 },
        {wch: 16 },
        {wch: 25 },
        {wch: 23 },
        {wch: 35 },
        {wch: 14 },
        {wch: 25 },
        {wch: 14 },
        {wch: 35 },
        {wch: 40 },
        {wch: 25 },
        {wch: 10 },
        {wch: 10 },
    ];
    ws['!cols'] = wscols;

    var wbout = XLSX.write(wb, {bookType: 'xlsx', type: 'binary' });

    function s2ab(s) {
        var buf = new ArrayBuffer(s.length);
        var view = new Uint8Array(buf);
        for (var i = 0; i < s.length; i++) view[i] = s.charCodeAt(i) & 0xFF;
        return buf;
    }

    const d = Date.now();
    saveAs(new Blob([s2ab(wbout)], {type: "application/octet-stream" }), 'SMReportDownload' + d + '.xlsx');
}

    var ViewModal = document.getElementById('ViewModal');
    var CheckModal = document.getElementById('CheckModal');

    ViewModal.style.display = 'none';
    CheckModal.style.display = 'none';

    $("#btnReload").click(function () {
        location.reload();
        });
    $("#btnPrint").click(function () {
        ExportToExcelDataTableSMReport();
        });
    $("#btnSearch").click(function () {
        LoadSMReportParams();
        });
    $("#btnDashboard").click(function () {
        open("/ESM/SMReport", "_self");
        });

function ExportToExcelDataTableSMReport() {
    let StartDate = $("#txtParamStartDate").val();
    let EndDate = $("#txtParamEndDate").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let SMStatus = "";
    let ServiceDescription = $("#txtSearchServiceDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let ServiceGroup = $("#dpServiceGroup").val();
    let Plant = $("#dpPlant").val();
    let SMCategory = "";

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
    url: '/ESM/GetSMReport',
    accepts: "application/json",
    contentType: "application/json",
    data: JSON.stringify(DataObject),
    beforeSend: function () {
        $.LoadingOverlay("show");
    },
    success: function (data) {
        if (data.Error == false) {
            let y = $('#tbSMRequestForExcel').DataTable({
            "bDestroy": true,
            "bAutoWidth": false,
            "bFilter": false,
            paging: false,
            bAutoWidth: false,
            searching: false,
            data: data.Data.ListReportView,
            columns: [

                {
                    title: 'E-SM REQUEST #', data: 'RequestNumber'
                },
                {
                    title: 'CREATED BY', data: 'RequestorName'
                },
                {
                    title: 'E-SM CREATED ON', data: 'RequestDate'
                },
                {
                    title: 'E-SM STATUS', data: 'ApprovalStatus'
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

            exportToExcel();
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
});



function LoadDPPurchasing() {
    $.ajax({
        url: '/EMM/GetT024',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT024;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].EKGRP + " - " + DataMaterial[i].EKNAM + "'>" + DataMaterial[i].EKGRP + " - " + DataMaterial[i].EKNAM + " </option>";
                }
                $("#dpPurchasing").append(RoleData1);

            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });

}

function LoadDPServiceGroup() {
    $.ajax({
        url: '/ESM/GetServiceNumber',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            //console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT023;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].MATKL + "'>" + DataMaterial[i].MATKL + " - " + DataMaterial[i].Description + " - " + DataMaterial[i].Category + " </option>";
                }
                $("#dpServiceGroup").append(RoleData1);

            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });

}

function LoadDPValuation() {
    $.ajax({
        url: '/ESM/GetVCT025T',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            //console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT025T;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].BKLAS + "'>" + DataMaterial[i].BKLAS + " - " + DataMaterial[i].BKBEZ + " </option>";
                }
                $("#dpValuation").append(RoleData1);

            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });

}

function LoadDPUOM() {
    $.ajax({
        url: '/EMM/GetT006',
        type: 'GET',
        dataType: 'json',
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT006;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].MSEHI + "-" + DataMaterial[i].TEXT + " '>" + DataMaterial[i].MSEHI + " - " + DataMaterial[i].TEXT + " </option>";
                }
                let text = "<input type='text' id='txtcari'/>";
                $("#dpUOM").append(RoleData1);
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

function LoadDPPlantCode() {
    $.ajax({
        url: '/EMM/GetT001W',
        type: 'GET',
        success: function (data) {
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT001W;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].WERKS + "-" + DataMaterial[i].NAME1 + " '>" + DataMaterial[i].WERKS + " - " + DataMaterial[i].NAME1 + " </option>";
                }
                $("#dpPlant").append(RoleData1);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });

}

