var baseUrl = location.origin;
$(document).ready(function () {
    $('.select2').select2();    
    InitSelect2MasterInvoiceNoByVendor();
    InitSelect2PONumber();
    InitSelect2ClearingNumber();
    ////InitUpcomingPaymentScheduleDateInput();
    InitSelect2InvoiceStatus();
    ////InitTabelPaymentProgressReport();   
    InitRangeinvoiceDate();
    InitRangePaymentSchedule();
    InitSelectSort();
    InitPaymentProgress();
});
function InitSelect2PONumber() {
    $('#select2PONumber').select2({
        placeholder: "PO Number",

        id: "text",
        ajax: {
            url: '/Post/GetPONumberAsync',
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
        placeholder: "Invoice Number",
        
        id: "id",
        ajax: {
            url: '/Post/GetSelectMasterInvoiceNoByVendorAsync',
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

function InitSelect2ClearingNumber() {
    $('#select2ClearingNumber').select2({
        placeholder: "Clearing Number",
       
        id: "text",
        ajax: {
            url: '/Post/GetSelectClearingNumberByVendorAsync',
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

function InitSelect2InvoiceStatus() {
    $('#select2InvoiceStatus').select2({
        placeholder: 'Invoice Status',
        data: [
            { id: 'Paid', text: 'Paid' },
            { id: 'Unpaid', text: 'Unpaid' },
        ],
        allowClear: true,
        minimumResultsForSearch: Infinity     
    });

    $('#select2InvoiceStatus').val('').trigger('change');
    }

function InitPaymentProgress() {
    $('#tablePaymentProgressReport').bootstrapTable({
        
        url: '/Post/GetPaymentProgressReportAsync',
        toolbar: '.toolbar',
        queryParams: function (p) {           

            var invoiceDate = $(".invoiceDate").val();
            var paymentScheduleDate = $(".PaymentSchedule").val();
            var InvoiceDateStart = "", InvoiceDateEnd = "", PaymentScheduleStart = "", PaymentScheduleEnd = "";

            if (invoiceDate != "") {
                var invoiceStartDate = invoiceDate.split(' - ');
                InvoiceDateStart = invoiceStartDate[0] + ' 00:00:00';
                InvoiceDateEnd = invoiceStartDate[1] + ' 23:59:59';
            }

            // if (paymentScheduleDate != "") {
                // PaymentScheduleStart = dateFormatter($(".PaymentSchedule").data("daterangepicker").startDate._d);
                // PaymentScheduleEnd = dateFormatter($(".PaymentSchedule").data("daterangepicker").endDate._d);
            // }

         
            var param = {
                "InvoiceNo": $("#select2InvoiceNoByVendor option:selected").val() ?? "",
                "InvoiceDateStart": InvoiceDateStart ?? "",
                "InvoiceDateEnd": InvoiceDateEnd ?? "",
                "ClearingNumber": $("#select2ClearingNumber option:selected").val() ?? "",
                "invoiceStatus": $("#select2InvoiceStatus option:selected").val() ?? "",                
                "PaymentScheduleStart": "",
                "PaymentScheduleEnd": "",
                "PoNo": $("#select2PONumber option:selected").val() ?? "",
                "limit": p.limit,
                "offset": p.offset,
                "search": p.search,
                "sort": $("#sortBy").val(),
                "order": $("#orderBy").val(),
            };
            return param;
        },
        pageSize: 10,
        pageList: [10, 25, 50, 100],
        cache: false,
        pagination: true,
        sortable: false,
        sidePagination: 'server',
        smartDisplay: false,
        trimOnSearch: false,
        toolbar: '#totalAmount',
        // onBeforeLoad: function () {
        //     var $tableContainer = $('#tablePaymentProgressReport').closest('.bootstrap-table');
        //     if ($tableContainer.find('.my-custom-section')) {
        //         $tableContainer.find('.my-custom-section').remove()
        //     }
        //    
        // },
        onLoadSuccess: function(data) {
            // Find the container for this specific table instance
            var $tableContainer = $('#tablePaymentProgressReport').closest('.bootstrap-table');

            var customHtml = `
            <div class="my-custom-section" style="padding: 10px; border-top: 1px solid #ddd; text-align: right;">
                Total Payment Amount Rp. ` + new Intl.NumberFormat('de-DE', {
                useGrouping: true,
            }).format(Number(data.amount))+ `</div>`;

            if ($tableContainer.find('.my-custom-section').length === 0) {
                $tableContainer.find('.fixed-table-pagination').before(customHtml);
            } else {
                $(".my-custom-section").text(`Total Payment Amount Rp. ` + new Intl.NumberFormat('de-DE', {
                    useGrouping: true,
                }).format(Number(data.amount)))
            }
        },
        // onLoad
        columns: [
            {
                field: 'VendorID',
                title: 'Vendor ID',
                sortable: true,    
                //valign: 'middle',
                //align: 'center',
                style: 'width: 1000px;',
            },
            {
                field: 'VendorName',
                title: 'Vendor Name',
                sortable: true,
                valign: 'middle',
                align: 'left',
                class: 'text-nowrap',
            },
            {
                field: 'PONumber',
                title: 'PO Number',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'InvoiceDate',
                title: 'Invoice Date',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'VendorInvoiceNumber',
                title: 'Invoice Number',
                sortable: true,
                valign: 'middle',
                align: 'left'
            },
            {
                field: 'Currency',
                title: 'Currency',
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'Amount',
                title: 'Amount',
                sortable: true,
                valign: 'middle',
                align: 'center',
                formatter: currencyFormatter,
            },
            // {
            //     field: 'InvoiceUploadDate',
            //     title: 'Invoice Upload Date',
            //     sortable: true,
            //     valign: 'middle',
            //     align: 'center'
            // },
            // {
            //     field: 'InvoiceFileName',
            //     title: 'File Name Invoice',
            //     valign: 'middle',
            //     align: 'left',
            //     class: 'text-nowrap',
            // },
            //{
            //    field: 'ParkingNumber',
            //    title: 'Parking Number',
            //    valign: 'middle',
            //    align: 'left',
            //    class: 'text-nowrap',
            //},     
            {
                field: 'SAPDocumentNumber',
                title: 'SAP Document Number',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'ActualPostingDate',
                title: 'Actual Posting Date',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'Period',
                title: 'Period',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            // {
            //     field: 'EstimatePaymentDue',
            //     title: 'Estimate Payment Due',
            //     sortable: true,
            //     valign: 'middle',
            //     align: 'center'
            // },
            {
                field: 'ClearingNumber',
                title: 'Clearing Number',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'ClearingDate',
                title: 'Actual Clearing Date',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'InvoiceStatus',
                title: 'Invoice Status',
                sortable: true,
                valign: 'middle',
                align: 'center'
            },
            {
                field: 'Remark',
                title: 'Remark',
                valign: 'middle',
                align: 'left',
              cellStyle: function(value, row, index) {
                    return {
                        css: {
                            "min-width": "400px" 
            }
                   };
                }
            }
        ]        
    });
}
function InitSelectSort() {  
    var options = "";       
    options += "<option value='TrPo.PO_number' selected >PO Number</option>"
    options += "<option value='ClearingNumber'>Clearing Number</option>"
    options += "<option value='VendorInvoiceNumber'>Invoice Number</option>"
    $("#sortBy").append(options);
   
}

function buildFilterParamaters(params) {
    const inputDates = $('.invoiceDate').val()?.split(' - ');
    const paymentScheduleDates = $('#upcomingPaymentScheduleDateInput').val()?.split('-');

    const invoiceDateFrom = inputDates?.[0]?.trim() ?? '';
    const invoiceDateTo = inputDates?.[1]?.trim() ?? '';
    const vendorInvoiceNumber = $('#select2VendorInvoiceNumber').val() ?? '';
    const poNumber = $('#select2PONumber').val() ?? '';

    const paymentScheduleFrom = paymentScheduleDates?.[0]?.trim() ?? '';
    const paymentScheduleTo = paymentScheduleDates?.[1]?.trim() ?? '';

    const clearingNumber = $('#select2ClearingNumber').val() ?? '';
    const invoiceStatus = $('#select2InvoiceStatus').val() ?? '';
    const offset = params.offset ?? 0;
    const limit = params.limit ?? 10;
    const sort = params.sort ?? '';
    const order = params.order ?? 'asc'; //asc | desc

    return {
        invoiceDateFrom,
        invoiceDateTo,
        vendorInvoiceNumber,
        poNumber,
        clearingNumber,
        paymentScheduleFrom,
        paymentScheduleTo,
        invoiceStatus,
        offset,
        limit,
        sort,
        order
    };
}

async function downloadReport() {
    // ShowLoading();

    await new Promise(resolve => setTimeout(resolve, 500));


    try {
        const url = '/POST/DownloadPaymentProgressReportAsync?' + new URLSearchParams(buildFilterParamaters({})).toString();

        const response = await fetch(url);
        console.log(response)
        if (!response.ok) throw new Error();

        const blob = await response.blob();

        const objectURL = window.URL.createObjectURL(blob);

        const a = document.createElement('a');
        a.href = objectURL;
        a.download = 'PaymentProgressReport.xlsx'; 
        document.body.appendChild(a);
        a.click();  
        document.body.removeChild(a);  

        window.URL.revokeObjectURL(objectURL);

    } catch (e) {
        // closeLoading();
        console.log(e)
        swal({
            title: "Failed to Download",
            text: "",
            type: "error"
        });
    }

    // closeLoading();
}

function InitRangeinvoiceDate() {
    $('.invoiceDate').daterangepicker({
        opens: 'right',
        locale: {
            format: 'DD.MMM.YYYY'
        },

    }, function (start, end) {
        return;
    });
}
function InitRangePaymentSchedule() {
    $('.PaymentSchedule').daterangepicker({
        opens: 'right',
        locale: {
            format: 'DD.MMM.YYYY'
        },

    }, function (start, end) {
        return;
    });
}



function searchReport() {
    $("#tablePaymentProgressReport").bootstrapTable("refresh");
}