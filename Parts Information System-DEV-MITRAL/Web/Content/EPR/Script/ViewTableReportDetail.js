var months = [];
var ThisYear = [];
var LastYear = [];

function LoadTrendThisYear(prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass) {
    return $.ajax({
        url: '/EPR/GetTrendPRThisYear',
        type: 'GET',
        dataType: 'json',
        data: {
            prStatus: prStatus,
            sapStatus: sapStatus,
            createdBy: JSON.stringify(createdBy),
            deptBranch: JSON.stringify(deptBranch),
            purchasingGroup: JSON.stringify(purchasingGroup),
            businessArea: JSON.stringify(businessArea),
            plant: JSON.stringify(plant),
            materialGroup: JSON.stringify(materialGroup),
            valuationClass: JSON.stringify(valuationClass)
        },
        success: function (data) {
            // console.log(data.Data.ListTrendPR);
            if (data.Data.ListTrendPR.length > 0) {
                var monthlyData = data.Data.ListTrendPR;
                months = monthlyData.map(entry => entry.month);
                ThisYear = monthlyData.map(entry => entry.value);
                LoadTrendLastYear(prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}
function LoadTrendLastYear(prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass) {
    return $.ajax({
        url: '/EPR/GetTrendPRLastYear',
        type: 'GET',
        dataType: 'json',
        data: {
            prStatus: prStatus,
            sapStatus: sapStatus,
            createdBy: JSON.stringify(createdBy),
            deptBranch: JSON.stringify(deptBranch),
            purchasingGroup: JSON.stringify(purchasingGroup),
            businessArea: JSON.stringify(businessArea),
            plant: JSON.stringify(plant),
            materialGroup: JSON.stringify(materialGroup),
            valuationClass: JSON.stringify(valuationClass)
        },
        success: function (data) {
            // console.log(data.Data.ListTrendPR);
            if (data.Data.ListTrendPR.length > 0) {
                var monthlyData = data.Data.ListTrendPR;
                LastYear = monthlyData.map(entry => entry.value);
                var d = new Date();
                var pastYear = d.getFullYear() - 1;
                var thisYear = d.getFullYear();
                Highcharts.chart('container', {

                    title: {
                        text: ''
                    },

                    subtitle: {
                        text: ''
                    },

                    yAxis: {
                        title: {
                            text: 'Number of PR'
                        }
                    },

                    xAxis: {
                        categories: months
                    },

                    series: [
                        {
                            name: thisYear,
                            data: ThisYear, // Set the values as series data
                            dashStyle: 'Solid'
                        },
                        {
                            name: pastYear,
                            data: LastYear, // Set the values as series data
                            dashStyle: 'Dash'
                        }],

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
        },
        error: function (error) {
            console.log(error);
        }
    });
}
function LoadDataTableReportPR(from, to, prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EPR/GetReportPr',
        data: {
            from: from,
            to: to,
            prStatus: prStatus,
            sapStatus: sapStatus,
            createdBy: JSON.stringify(createdBy),
            deptBranch: JSON.stringify(deptBranch),
            purchasingGroup: JSON.stringify(purchasingGroup),
            businessArea: JSON.stringify(businessArea),
            plant: JSON.stringify(plant),
            materialGroup: JSON.stringify(materialGroup),
            valuationClass: JSON.stringify(valuationClass)
        },
        success: function (data) {
            // console.log(data);
            if (data.Error == false) {
                let x = $('#tableUser').DataTable($.extend({}, window.coonDataTableOptions, {
                    destroy: true,
                    fixedColumns: {
                        left: 1,
                        right: 1
                    },
                    orderCellsTop: true,
                    paging: true,
                    scrollX: true,
                    scrollCollapse: true,
                    searching: true,
                    data: data.Data.ListReportPr,
                    autoWidth: true,
                    columns: [
                        {
                            "data": "id",
                            render: function (data, type, row, meta) {
                                return meta.row + meta.settings._iDisplayStart + 1;
                            }
                        },
                        { data: "PrStatus" },
                        { data: "SAPStatus" },
                        { data: "EURequestName" },
                        { data: "EUBusinessArea" },
                        { data: "PlantID" },
                        { data: "EUDepartementBranch" },
                        { data: "PurchasingGroupDescription" },
                        { data: "PurchasingOrganizationDescription" },
                        { data: "PRNumber" },
                        { data: "PrNumberSAP" },
                        {
                            data: "PrType",
                            render: function (data, type, row, meta) {
                                return data + " - " + row.PrTypeDescription
                            }
                        },
                        {
                            data: "RequestDate",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { data: "RequestName" },
                        {
                            data: "LastApprovalDate",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { data: "Id" },
                        { data: "MaterialGroupDescription" },
                        { data: "MM_SM_Number" },
                        { data: "DescriptionItem" },
                        {
                            data: "Quantity",
                            render: function (data, type, row, meta) {
                                return number_format(data, 0, '.', ',');
                            }
                        },
                        { data: "UOM" },
                        { data: "Currency" },
                        {
                            data: "UnitPrice",
                            render: function (data, type, row, meta) {
                                return number_format(data, 2, '.', ',');
                            }
                        },
                        {
                            data: "TotalPrice",
                            render: function (data, type, row, meta) {
                                return number_format(data, 2, '.', ',');
                            }
                        },
                        { data: "Nakisa" },
                        { data: "AccountAssignmentDescription" },
                        { data: "ItemCategory" },
                        { data: "ValuationClassDescription" },
                        { data: "GLAccountDescription" },
                        { data: "RTN" },
                        { data: "DeliveryAddress" },
                        { data: "SourceOfSupplyDescription" },
                        { data: "Name1" },
                        {
                            data: "Date1",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            data: "LeadTime1",
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        { data: "Name2" },
                        {
                            data: "Date2",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            data: "LeadTime2",
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        { data: "Name3" },
                        {
                            data: "Date3",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { 
                            data: "LeadTime3",
                            render: function(data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        { data: "Name4" },
                        { 
                            data: "Date4",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { 
                            data: "LeadTime4",
                            render: function(data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        { data: "Name5" },
                        { 
                            data: "Date5",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { 
                            data: "LeadTime5",
                            render: function(data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        { data: "Name6" },
                        { 
                            data: "Date6",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { 
                            data: "LeadTime6",
                            render: function(data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        { data: "Name7" },
                        { 
                            data: "Date7",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { 
                            data: "LeadTime7",
                            render: function(data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        { data: "Name8" },
                        { 
                            data: "Date8",
                            render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        { 
                            data: "LeadTime8",
                            render: function(data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {   
                            data: null, // it's a computed column
                            render: function (data, type, row) {
                                if (type === 'display' || type === 'filter') {
                                    // If LastApprovalDate is null, return '-'
                                    if (row.LastApprovalDate === null) {
                                        return '-';
                                    }

                                    // Parse the dates
                                    let requestDate = new Date(parseInt(row.RequestDate.substr(6)));
                                    let lastApprovalDate = new Date(parseInt(row.LastApprovalDate.substr(6)));

                                    // Calculate the difference in days
                                    let timeDifference = lastApprovalDate - requestDate;
                                    let dayDifference = Math.round(timeDifference / (1000 * 60 * 60 * 24));

                                    // Return the result
                                    return dayDifference + (dayDifference === 1 ? ' Working Days' : ' Working Days');
                                }
                                return data;
                            }
                        },
                    ],
                    columnDefs: [
                        {
                            "targets": "_all", // Apply to all columns
                            "autoWidth": true // Auto-fit column width based on content
                        }
                    ]

                }));
            }
        },
        error: function (e) {
            Swal.fire({
                title: 'Warning!',
                text: "Service Error : " + e.responseJSON.message,
                icon: 'error',
                confirmButtonText: 'OK'
            })
            // alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        },
        complete: function () {
            $.LoadingOverlay("hide");
        }
    })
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
}
function number_format(number, decimals, dec_point, thousands_sep) {
    var n = !isFinite(+number) ? 0 : +number,
        prec = !isFinite(+decimals) ? 0 : Math.abs(decimals),
        sep = (typeof thousands_sep === 'undefined') ? ',' : thousands_sep,
        dec = (typeof dec_point === 'undefined') ? '.' : dec_point,
        toFixedFix = function (n, prec) {
            // Fix for IE parseFloat(0.55).toFixed(0) = 0;
            var k = Math.pow(10, prec);
            return Math.round(n * k) / k;
        },
        s = (prec ? toFixedFix(n, prec) : Math.round(n)).toString().split('.');
    if (s[0].length > 3) {
        s[0] = s[0].replace(/\B(?=(?:\d{3})+(?!\d))/g, sep);
    }
    if ((s[1] || '').length < prec) {
        s[1] = s[1] || '';
        s[1] += new Array(prec - s[1].length + 1).join('0');
    }
    return s.join(dec);
}
function LoadCreatedBy(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetAllEmployeePR',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            // console.log(data);
            if (data.Data.Error == false) {
                $("#dpCreatedBy option:gt(0)").remove();
                var options = "";
                var DataResult = data.Data.Employee;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option data-employee_name='" + DataResult[i].Employee_Name + "' data-email='" + DataResult[i].Email + "' data-departement_branch='" + DataResult[i].Department_Id + '-' + DataResult[i].Department_Name + "' data-bussiness_area='" + DataResult[i].Business_Area + '-' + DataResult[i].Business_Area_Desc + "' value = '" + DataResult[i].Employee_Name + "'>" + DataResult[i].SAP_User_ID + " - " + DataResult[i].Employee_Name + " </option>";
                }
                $("#dpCreatedBy").append(options);
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}
function LoadPurchasingGroup() {
    return $.ajax({
        url: '/EPR/GetPurchasingGroup',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListPurchasingGroup;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].EKGRP + "'>" + DataResult[i].EKGRP + " - " + DataResult[i].EKNAM + " </option>";
                }
                $("#dpPurchasingGroup").append(options);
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
function LoadDeptBranch() {
    return $.ajax({
        url: '/EPR/GetDeptBranch',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListReportPr;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].EUDepartementBranch + "'>" + DataResult[i].EUDepartementBranch + " </option>";
                }
                $("#dpDeptBranch").append(options);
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
function LoadEmployee() {
    return $.ajax({
        url: '/EPR/GetDetailEmployePR',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Employee.length > 0) {
                
                var $createdBy = $("<option selected='selected'></option>").val(data.Data.Employee[0].SAP_User_ID).text(data.Data.Employee[0].Employee_Name)

                $("#dpCreatedBy").append($createdBy).trigger('change');

                var $deptBranch = $("<option selected='selected'></option>").val(data.Data.Employee[0].Department_Id + "-" + data.Data.Employee[0].Department_Name).text(data.Data.Employee[0].Department_Id + "-" + data.Data.Employee[0].Department_Name)

                $("#dpDeptBranch").append($deptBranch).trigger('change');
        
                $("#dpSAPStatus").trigger('change');
                var sapStatus = $("#dpSAPStatus").val();

                $("#dpPRStatus").trigger('change');
                var prStatus = $("#dpPRStatus").val();
                console.log(prStatus);

                var createdBy = $("#dpCreatedBy").val();
                var deptBranch = $("#dpDeptBranch").val();
                //LoadDataTableReportPR(null, null, prStatus, sapStatus, createdBy, deptBranch, null, null, null, null, null);
                //LoadTrendThisYear(prStatus, sapStatus, createdBy, deptBranch, null, null, null, null, null);
            }
            else {
                let prUrl = $('#purchaseRequestData').data('purchase-request-url');
                Swal.fire({
                    title: 'Email Not Registered',
                    text: 'Email has not been registered on the application, please contact Administration SCIS!',
                    icon: 'error',
                    confirmButtonText: 'OK',
                    allowOutsideClick: false,
                    allowEscapeKey: false
                }).then((result) => {
                    if (result.isConfirmed) {
                        window.location.href = prUrl;
                    }
                });
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}
$(document).ready(function () {
    $('input[name="dpRequestDate"]').daterangepicker();

    //$.LoadingOverlay("show");

    $("#btnFilter").on('click', function () {
        var requestDate = $("#dpRequestDate").val();
        var prStatus = $("#dpPRStatus").val();
        var sapStatus = $("#dpSAPStatus").val();
        var createdBy = $("#dpCreatedBy").val();
        var deptBranch = $("#dpDeptBranch").val();
        var purchasingGroup = $("#dpPurchasingGroup").val();
        var businessArea = $("#dpBusinessArea").val();
        var plant = $("#dpPlant").val();
        var materialGroup = $("#dpMaterialGroup").val();
        var valuationClass = $("#dpValuationClass").val();

        requestDate = requestDate.split(' - ');
        var from = requestDate[0];
        var to = requestDate[1];
        LoadDataTableReportPR(from, to, prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
        LoadTrendThisYear(prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
    })

    $("#btnExport").on('click', function () {
        var requestDate = $("#dpRequestDate").val();
        var prStatus = $("#dpPRStatus").val();
        var sapStatus = $("#dpSAPStatus").val();
        var createdBy = $("#dpCreatedBy").val();
        var deptBranch = $("#dpDeptBranch").val();
        var purchasingGroup = $("#dpPurchasingGroup").val();
        var businessArea = $("#dpBusinessArea").val();
        var plant = $("#dpPlant").val();
        var materialGroup = $("#dpMaterialGroup").val();
        var valuationClass = $("#dpValuationClass").val();

        requestDate = requestDate.split(' - ');
        var from = requestDate[0];
        var to = requestDate[1];
        var url = '/EPR/ExportPR?from=' + from
            + '&to=' + to
            + '&prStatus=' + prStatus
            + '&sapStatus=' + sapStatus
            + '&createdBy=' + encodeURIComponent(JSON.stringify(createdBy))
            + '&deptBranch=' + encodeURIComponent(JSON.stringify(deptBranch))
            + '&purchasingGroup=' + encodeURIComponent(JSON.stringify(purchasingGroup))
            + '&businessArea=' + encodeURIComponent(JSON.stringify(businessArea))
            + '&plant=' + encodeURIComponent(JSON.stringify(plant))
            + '&materialGroup=' + encodeURIComponent(JSON.stringify(materialGroup))
            + '&valuationClass=' + encodeURIComponent(JSON.stringify(valuationClass))
        // console.log(url);
        window.open(url);
    });

    $("#btnDashboard").click(function () {
        open("/EPR/ReportPr", "_self");
    });

    $("#dpCreatedBy").select2({
        minimumInputLength: 3,
        ajax: {
            url: "/EPR/GetAllEmployeeSelectOptionPR?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: data.Data.ListSelectOption
                };
            },
            cache: true
        },
    });

    $("#dpDeptBranch").select2({
        minimumInputLength: 3,
        ajax: {
            url: "/EPR/GetDeptBranch?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: data.Data.ListSelectOption
                };
            },
            cache: true
        },
    });

    $("#dpPurchasingGroup").select2({
        minimumInputLength: 3,
        ajax: {
            url: "/EPR/GetPurchasingGroupSelectOption?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: data.Data.ListSelectOption
                };
            },
            cache: true
        },
    });

    LoadEmployee();

    $('#dpCreatedBy').on('select2:opening', function () {
        var debounceTimer;
        $('.select2-dropdown:visible .select2-search__field').off('input').on('input', function () {
            var query = $(this).val();

            if (debounceTimer) {
                clearTimeout(debounceTimer);
            }
            debounceTimer = setTimeout(function () {
                if (query.length >= 1) {
                    $('#dpCreatedBy').select2('close');
                    LoadCreatedBy(1, 50, query)
                        .done(function () {
                            $('#dpCreatedBy').select2('open');
                        });
                }
            }, 1000); // delay 1 second
        });
    });

    $('#dpCreatedBy').on('change', function () {
        var selectedText = $(this).find('option:selected').text();
        $('#select2-dpCreatedBy-container').text(selectedText);
    });

    $("#dpBusinessArea").select2({
        minimumInputLength: 3,
        ajax: {
            url: "/EPR/GetBusinessArea",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: data.Data.ListSelectOption
                };
            },
            cache: true
        },
    });

    $("#dpPlant").select2({
        minimumInputLength: 3,
        ajax: {
            url: "/EPR/GetPlantID",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                // console.log(data);
                var data = data.Data.ListPlantID;
                let modifiedData = data.map(obj => {
                    return {
                        ...obj,
                        id: `${obj.WERKS}`,
                        text: `${obj.WERKS} - ${obj.NAME1}` // Concatenating id and text
                    };
                });
                // console.log(modifiedData);
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
    });

    $("#dpMaterialGroup").select2({
        minimumInputLength: 3,
        ajax: {
            url: "/EPR/GetMaterialGroup",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                var data = data.Data.ListMaterialGroup;
                let modifiedData = data.map(obj => {
                    return {
                        ...obj,
                        id: `${obj.MATKL}`,
                        text: `${obj.MATKL} - ${obj.DESCRIPTION}` // Concatenating id and text
                    };
                });
                // console.log(modifiedData);
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
    });

    $("#dpValuationClass").select2({
        minimumInputLength: 3,
        ajax: {
            url: "/EPR/GetValuation",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: data.Data.ListSelectOption
                };
            },
            cache: true
        },
    });
})