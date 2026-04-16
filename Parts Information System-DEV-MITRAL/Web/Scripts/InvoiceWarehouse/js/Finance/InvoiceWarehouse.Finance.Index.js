jQuery(function ($) {
    GetCountData();
    GenerateBatchTable(true);
    $('#financeDetailTable_wrapper').prop('hidden', true);
});
var financeTable = '';
var detailFinanceTable = '';
var isActiveDetail = false;
var isActive = true;

function GetCountData() {
    $.ajax({
        url: "GetCountData",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        success: function (response) {
            $("#total-invoice").text(response?.TotalInvoice)
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });

}
function GenerateBatchTable(isActive) {
    isActive = isActive;
    $.ajax({
        url: 'GetBatches',
        type: 'POST',
        //data: paramInput,
        dataType: 'json',
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
            
        },
        success: function (data) {
            //your code here to handle the response data
            PopulateBatches(data);
        },
        error: function (xhr, status, error) {
            console.log(xhr);
            console.log(status);
            console.log(error);
            //your code here to handle any errors
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });
}
function PopulateBatches(data) {
    jQuery.extend(jQuery.fn.dataTableExt.oSort, {
        'formatted-num-pre': function (a) {
            // Extract numeric value from formatted string
            if (a == "-") {
                return 0;
            } else {
                var numericValue = a.replace(/[^\d.-]/g, '').replace(/,/g, '').replace(/\./g, '');
                return parseFloat(numericValue);
            }
        },

        'formatted-num-asc': function (a, b) {
            return a - b;
        },

        'formatted-num-desc': function (a, b) {
            return b - a;
        }
    });

    jQuery.extend(jQuery.fn.dataTableExt.oSort, {
        'date-id-pre': function (a) {
            var parts = a.split('/');
            return Date.parse(parts[2] + '/' + parts[1] + '/' + parts[0]) || 0;
        },

        'date-id-asc': function (a, b) {
            return a - b;
        },

        'date-id-desc': function (a, b) {
            return b - a;
        }
    });
    financeTable = $("#financeTable").DataTable({
        "destroy": true,
        'paging': true,
        'sort': true,
        'data':data,
        "iDisplayLength": 10,
        columns: [
            {
                "data": "BatchID", "class": "tbody-col-sm text-center",
                "sortable": false,
                "render": function (data, type, row, meta) {
                    return `<td>
                                <label class="flex items-center justify-center">
                                    <input type="checkbox" class="custom-checkbox" />
                                </label>
                            </td>`;
                }
            },
            {
                "title": 'Action',
                data: 'Status',
                "sortable": false,
                "render": function (data, type, row) {
                    var batchID = row["BatchID"];
                    var title = row["Title"];
                    if (data == 10) {
                        return ` <div class="flex items-center justify-center gap-2">
                                    <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-cloudy-90 cursor-pointer" onclick="onDownloadExcelFileGl('${batchID}','${title}', 'batch')">
                                        <img src="/Images/InvoiceWarehouse/images/icons/Vector.svg" alt="vector">
                                    </div>
                                    
                                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer" onclick="PopulateDetails('${batchID}','${title}')">
                                            <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">
                                        </div>
                                    
                                    <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-primary-500 cursor-pointer" onclick="SendEmailtoFinance('${batchID}')">
                                        <img src="/Images/InvoiceWarehouse/images/icons/mingcute_send-fill.svg" alt="send">
                                    </div>
                                </div>`;
                    } else {
                        return `<div class="flex items-center justify-center gap-2">
                                    <a href="~/Views/InvoiceWarehouse/Finance/_Detail.cshtml">
                                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer">
                                            <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">
                                        </div>
                                    </a>
                                </div>`;
                    }

                }
            },
            
            {
                data: 'Title',
                sortable: false,
                "render": function (data) {
                    return '<td>' + data + '</td>';
                }
            },
            {
                data: 'TotalInvoice',
                sortable: false,
                "render": function (data) {
                    return '<td>' + data + '</td>';
                }
            },
            {
                title: 'Submitted Date',
                data: 'SubmittedDate',
                type: "date-id",
                render: function (data, type, row) {
                    if (data) {
                        var formattedDate = formatDateFinance(data);
                        return formattedDate;
                    } else {
                        return '-'
                    }
                }
            },
            {
                data: 'Status',
                sortable: false,
                "render": function (data) {
                    if (data == 10) {
                        return '<td class="whitespace-nowrap"><label class="inline-flex items-center badge badge-blue cursor-pointer font-medium"><span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-blue_2-500"></span>Submitted to Finance</label></td>';
                    } else {
                        return '<td class="whitespace-nowrap"><label class="inline-flex items-center badge badge-gray cursor-pointer font-medium"><span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-gray_2-500"></span>Is Collecting</label></td>';
                    }
                    
                }
            },
            {
                title:'Last Update',
                data: 'UpdatedDate',
                type: "date-id",
                render: function (data, type, row) {
                    if (data) {
                        var formattedDate = formatDateFinance(data);
                        return formattedDate;
                    } else {
                        return '-'
                    }
                }
            }
        ],
        "dom": '<"top">rt<"bottom"ilp><"clear">',
        "language": {
            "info": "Showing _START_ to _END_ of _TOTAL_ rows",
            "infoEmpty": "0 rows",
            "infoFiltered": "",
            "lengthMenu": "_MENU_ rows per page",
            "paginate": {
                "previous": `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none">
            <path d="M12.4695 4.16669L6.66684 9.96933L12.4695 15.772" stroke="#14142B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>`,
                "next": `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none" class="rotate-180">
            <path d="M12.4695 4.16669L6.66684 9.96933L12.4695 15.772" stroke="#14142B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>`,
            }
        },
        "lengthMenu": [5, 10, 25, 50],
        "responsive": true,
        "autoWidth": false,
    });
    financeTable.on('order.dt search.dt', function () {
        financeTable.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
            cell.innerHTML = i + 1;
        });
    }).draw();

    $('#search_input_vendor').keyup(function () {
        financeTable.search($(this).val()).draw();
    });
}
$('.btnBackHome').click(function () {
    isActiveDetail = false;
    GenerateBatchTable(true);
    $('#financeTable_wrapper').prop('hidden', false);
    $('#financeDetailTable_wrapper').prop('hidden', true);
    $("#titleBatch").text('');
    var toggleTitle = $(".toggleTitle svg");
    toggleTitle.toggleClass("active");
    toggleTitle.toggleClass("inactive");
});
function PopulateDetails(id, batchName) {
    if (batchName != undefined) {
        var toggleTitle = $(".toggleTitle svg");
        toggleTitle.toggleClass("active");
        toggleTitle.toggleClass("inactive");
    }
    $("#titleBatch").text(batchName);
    var paramInput = { "BatchID": id, "TabStatus": '' };
    $('#financeTable_wrapper').prop('hidden', true);
    $('#financeDetailTable_wrapper').prop('hidden', false);
    isActiveDetail = true;
    isActive = false;
    jQuery.extend(jQuery.fn.dataTableExt.oSort, {
        'formatted-num-pre': function (a) {
            // Extract numeric value from formatted string
            if (a == "-") {
                return 0;
            } else {
                var numericValue = a.replace(/[^\d.-]/g, '').replace(/,/g, '').replace(/\./g, '');
                return parseFloat(numericValue);
            }
        },

        'formatted-num-asc': function (a, b) {
            return a - b;
        },

        'formatted-num-desc': function (a, b) {
            return b - a;
        }
    });

    jQuery.extend(jQuery.fn.dataTableExt.oSort, {
        'date-id-pre': function (a) {
            var parts = a.split('/');
            return Date.parse(parts[2] + '/' + parts[1] + '/' + parts[0]) || 0;
        },

        'date-id-asc': function (a, b) {
            return a - b;
        },

        'date-id-desc': function (a, b) {
            return b - a;
        }
    });
    detailFinanceTable = $("#financeDetailTable").DataTable({
        "ajax": {
            url: 'GetDetailInvoice',
            type: 'POST',
            data: paramInput,
            "dataSrc": function (data) {
                return data?.data;
            },
        },
        "destroy": true,
        'paging': true,
        'sort': true,
        "iDisplayLength": 10,
        columns: [
            {
                "data": "DocumentID", "class": "tbody-col-sm text-center",
                "sortable": false,
                "render": function (data, type, row, meta) {
                    return `<td>
                                <label class="flex items-center justify-center">
                                    <input type="checkbox" class="custom-checkbox" />
                                </label>
                            </td>`;
                }
            },
            {
                "data": "InvoiceFiles", "class": "tbody-col-sm text-center",
                "sortable": false,
                "render": function (data, type, row, meta) {
                    let htmlStatus = ''
                    htmlStatus += `<div class="flex items-center justify-center gap-2">`;
                    data?.forEach((item) => {

                        htmlStatus += `<div class="flex items-center justify-center w-6 h-6 rounded bg-white cursor-pointer" alt="${item.FilesName}"  onclick="downloadPdf('${item?.FilesName}')">
                                          <img src="/Images/InvoiceWarehouse/images/icons/vscode-icons_file-type-pdf2.svg" alt="${item.FilesName}">
                                        </div>`;
                        
                    });
                    htmlStatus += `</div>`;
                    return htmlStatus;
                }
            },
            {
                "data": "InvoiceBastFiles", "class": "tbody-col-sm text-center",
                "sortable": false,
                "render": function (data, type, row, meta) {
                    let htmlStatus = ''
                    htmlStatus += `<div class="flex items-center justify-center gap-2">`;
                    data?.forEach((item) => {

                        htmlStatus += `<div class="flex items-center justify-center w-6 h-6 rounded bg-white cursor-pointer" alt="${item.FilesName}" onclick="downloadPdf('${item?.FilesName}')">
                                          <img src="/Images/InvoiceWarehouse/images/icons/vscode-icons_file-type-pdf2.svg" alt="${item.FilesName}">
                                        </div>`;

                    });
                    htmlStatus += `</div>`;
                    return htmlStatus;
                }
            },
            {
                "data": "DocumentID", "class": "tbody-col-sm text-center",
                "sortable": false,
                "render": function (data, type, row, meta) {
                    let htmlStatus = ''
                    var title = row["DocumentNumber"];
                    htmlStatus += `<div class="flex items-center justify-center gap-2">`;
                    htmlStatus += `<div class="flex items-center justify-center w-6 h-6 rounded bg-white cursor-pointer" onclick="onDownloadExcelFileGl('${data}','${title}', 'detail')">
                                      <img src="/Images/InvoiceWarehouse/images/icons/vscode-icons_file-type-excel.svg" alt="excel">
                                    </div>`;
                    htmlStatus += `</div>`;

                    return htmlStatus;
                }
            },
            {
                "data": "StatusDescription", "class": "tbody-col-sm text-center",
                "sortable": false,
                "render": function (data, type, row, meta) {
                    var docId = row["DocumentID"];
                    if (row["Status"] == 1) { // on_progress
                        return `<td class="whitespace-nowrap"><label class="inline-flex items-center badge badge-blue cursor-pointer font-medium" onclick="detailInvoice('drawer_invoice_detail-id', 'on_progress', ${docId})">
                    <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-blue_2-500"></span>
                    ${data}</label></td>`;
                    } else {
                        return `<td class="whitespace-nowrap"><label class="inline-flex items-center badge badge-green cursor-pointer font-medium" onclick="detailInvoice('drawer_invoice_detail-id', 'complete', ${docId})">
                    <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-green-500"></span>
                    ${data}</label></td>`;
                    }
                    
                }
            },
            {
                data: 'SubmittedDate',
                sortable: false,
                "render": function (data) {
                    if (data == null) {
                        return '<td>-</td>';
                    }
                    return '<td>' + formatDateFinance(data) + '</td>';
                }
            },
            {
                data: 'CompanyName',
                sortable: false,
                "render": function (data) {
                    return '<td>' + data + '</td>';
                }
            },
            {
                data: 'InvoiceNumber',
                sortable: false,
                "render": function (data) {
                    if (data == null) {
                        return '<td>-</td>';
                    }
                    return '<td>' + data + '</td>';
                }
            },
            {
                data: 'InvoiceDate',
                sortable: false,
                "render": function (data) {
                    if (data == null) {
                        return '<td>-</td>';
                    }
                    return '<td>' + formatDateFinance(data) + '</td>';
                }
            },
            {
                data: 'ContractNumber',
                sortable: false,
                "render": function (data) {
                    return '<td>' + data + '</td>';
                }
            }
        ],
        "dom": '<"top">rt<"bottom"ilp><"clear">',
        "language": {
            "info": "Showing _START_ to _END_ of _TOTAL_ rows",
            "infoEmpty": "0 rows",
            "infoFiltered": "",
            "lengthMenu": "_MENU_ rows per page",
            "paginate": {
                "previous": `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none">
            <path d="M12.4695 4.16669L6.66684 9.96933L12.4695 15.772" stroke="#14142B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>`,
                "next": `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none" class="rotate-180">
            <path d="M12.4695 4.16669L6.66684 9.96933L12.4695 15.772" stroke="#14142B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>`,
            }
        },
        "lengthMenu": [5, 10, 25, 50],
        "responsive": true,
        "autoWidth": false
    });
    detailFinanceTable.on('order.dt search.dt', function () {
        detailFinanceTable.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
            cell.innerHTML = i + 1;
        });
    }).draw();

    $('#search_input_vendor').keyup(function () {
        detailFinanceTable.search($(this).val()).draw();
    });
}

function detailInvoice(drawerID, type, docid) {
    toggleDrawer(drawerID, type)
    ClearFormDetail();
    let statusIcon = document.getElementById('status_detail_icon-id');
    let statusText = document.getElementById('status_detail_name-id');
    let historyButton = document.getElementById('history_button-id');
    statusIcon.innerHTML = "";
    statusText.innerHTML = "";
    historyButton.setAttribute("onclick", `openModalFileHistory()`)

    if (type == 'complete') {
        statusIcon.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/round-check-filled.svg" alt="check">`;
        statusText.innerHTML = "Payment Complete";
    } else if (type == 'on_progress') {
        statusIcon.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/AccessTimeFilled2.svg" alt="AccessTimeFilled2">`;
        statusText.innerHTML = "Payment on Progress";
    }

    var paramInput = { "DocumentID": docid, "TabStatus": '' };
    $.ajax({
        url: 'GetDocumentById',
        type: 'POST',
        data: paramInput,
        dataType: 'json',
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (data) {
            RenderDetailInvoiceModal(data);
            //your code here to handle the response data
        },
        error: function (xhr, status, error) {
            console.log(xhr);
            console.log(status);
            console.log(error);
            //your code here to handle any errors
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });
}

const onDownloadExcelFileGl = (id, title, tablename) => {
    var param = {
        ID: id,
        TabStatus: tablename
    }
    $.ajax({
        url: "DownloadBatchGlAccount",
        method: 'POST',
        data: param,
        cache: false,
        xhrFields: {
            responseType: 'blob'
        },
        success: function (response, textStatus, request) {
            downloadBlobFile(new Blob([response], { type: request.getResponseHeader('content-type') }), "GL_" + title);
            toggleSnackbar('snackbar-id', 'gl-download')
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}
function ClearFormDetail() {
    $("#doc_number-detail-id").text('');
    $("#company_number-detail-id").text('');
    $("#fakturpajak_number-detail-id").text('');
    $("#invoice_number-detail-id").text('');
    $("#invoice_date-detail-id").text('');
    $("#contract_number-detail-id").text('');
    $("#glAccount").text('');
    $("#costCenterId").text('');
    $("#submit_date-id").text('');
    $("#ioNumber").text('');
    $("#clearingDate").text('');
    $("#clearingNumber").text('');
    /*$("#totalamountwithtax").text('');*/
    //$("#table-detail-supporting-files").html('');
}
function RenderDetailInvoiceModal(data) {
    
    $("#documentId").text(data?.DocumentID);
    $("#doc_number-detail-id").text(data?.DocumentNumber);
    $("#company_number-detail-id").text(data?.CompanyName);
    $("#fakturpajak_number-detail-id").text(data?.FakturPajakNumber);
    $("#invoice_number-detail-id").text(data?.InvoiceNumber);
    $("#invoice_date-detail-id").text(formatDateFinance(data?.InvoiceDate));
    $("#contract_number-detail-id").text(data?.ContractNumber);
    $("#glAccount").text(data?.GLAccountld);
    $("#costCenterId").text(data?.CostCenterld);
    $("#submit_date-id").text(formatDateFinance(data?.CreatedDate));
    $("#ioNumber").text(data?.IONumberId);
    $("#clearingDate").text('');
    $("#clearingNumber").text('');
    $("#taxvalue").text(data?.TaxValue);
    GeneratePricingDetail(data?.PricingDetail, data?.TotalAmountTax);
    GenerateDetailFiles(data?.Files);
}

function GeneratePricingDetail(pricingdetail, totalamounttax) {
    if (pricingdetail) {
        let htmlTable = '';
        let totalAmount = 0;
        (pricingdetail ?? []).forEach((item) => {
            htmlTable += `<tr>
                    <td class="w-8/12 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10">
                        ${item?.Description}
                    </td>
                    <td id="ionumber-column-${item?.PricingDetailId}" class="w-1/12 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                        <div class="relative">
                            <input type="text" class="w-full pr-5 form-control-none form-control-wcustom bg-transparent text-secondary-900 io_number_data-id" id="io_number_data-${item?.PricingDetailId}" readonly>
                            <input type="hidden" id="io_number_value-${item?.PricingDetailId}" readonly name="ioNumber[]">
                        </div>
                    </td>
                    <td id="glaccount-column-${item?.PricingDetailId}" class="w-1/12 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                        <div class="relative">
                            <input type="text" class="w-full pr-5 form-control-none form-control-wcustom bg-transparent text-secondary-900 gl_search_data-id" id="gl_search_data-${item?.PricingDetailId}" readonly>
                            <input type="hidden" id="gl_search_value-${item?.PricingDetailId}" readonly name="glAccount[]">
                        </div>
                    </td>
                    <td id="costcenter-column-${item?.PricingDetailId}" class="w-1/12 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                        <div class="relative">
                            <input type="text" class="w-full pr-5 form-control-none form-control-wcustom bg-transparent text-secondary-900 cost_center_data-id" id="cost_center_data-${item?.PricingDetailId}" readonly>
                            <input type="hidden" id="cost_center_value-${item?.PricingDetailId}" readonly name="costCenter[]">
                        </div>
                    </td>
                    <td class="w-1/12 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                        ${item?.Qty}
                    </td>
                    <td class="w-8/12 px-6 py-4 text-sm font-medium text-right border text-secondary-900 border-cloudy-140 bg-cloudy-10">
                        ${IdrFormat(item?.Rate)}
                    </td>
                    <td class="w-8/12 px-6 py-4 text-sm font-medium text-right border text-secondary-900 border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                        ${IdrFormat(item?.Amount)}
                    </td>
                    </tr>
            `;

            totalAmount = totalAmount + item?.Amount;
        });

        
        //var taxRate = 11;
        //let amountWithTax = totalAmount * (1 + taxRate / 100);
        $("#table-detail-price").html(htmlTable);
        $("#totalamount").text(IdrFormat(totalAmount));
        $("#totalamountwithtax").text(IdrFormat(totalamounttax));

        (pricingdetail ?? []).forEach((item) => {
            $("#gl_search_data-" + item?.PricingDetailId).prop("disabled", true);
            $("#cost_center_data-" + item?.PricingDetailId).prop("disabled", true);
            $("#io_number_data-" + item?.PricingDetailId).prop("disabled", true);

            $("#gl_search_data-" + item?.PricingDetailId).val(item?.GLAccount);
            $("#cost_center_data-" + item?.PricingDetailId).val(item?.CostCenter);
            $("#io_number_data-" + item?.PricingDetailId).val(item?.IONumber);

            $("#gl_search_data-" + item?.PricingDetailId).attr("title", item?.GLAccount);
            $("#cost_center_data-" + item?.PricingDetailId).attr("title", item?.CostCenter);
            $("#io_number_data-" + item?.PricingDetailId).attr("title", item?.IONumber);

            //$("#glaccount-column-" + item?.PricingDetailId).removeClass('bg-white').addClass('bg-cloudy-30');
            //$("#costcenter-column-" + item?.PricingDetailId).removeClass('bg-white').addClass('bg-cloudy-30');
            //$("#ionumber-column-" + item?.PricingDetailId).removeClass('bg-white').addClass('bg-cloudy-30');
        });
    } else {
        $("#table-pricing-detail").hide();
    }
}

function GenerateDetailFiles(files) {
    var tableHtml = '';
    var count = 1;
    var type = '';
    (files ?? []).forEach((item) => {
        if (item?.Type == 1) {
            type = 'Invoice'
        } else if (item?.Type == 2) {
            type = 'Bast'
        } else {
            type = 'Others'
        }
        tableHtml +=
            `
            <tr>
                <td class="px-3 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 text-center">
                    ${count}
                </td>
                <td class="px-3 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${item?.FilesName}
                </td>
                <td class="px-3 py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${type}
                </td>
                <td class="px-3 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    <div class="flex items-center justify-center gap-2">
                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer"
                                onclick="previewPdf('${item?.FilesName}')">
                            <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">
                        </div>
                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-cloudy-90 cursor-pointer"
                                onclick="downloadPdf('${item?.FilesName}')">
                            <img src="/Images/InvoiceWarehouse/images/icons/download.svg" alt="download">
                        </div>
                    </div>
                </td>
                <td class="px-3 py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    <div class="flex items-center justify-between">
                        <span class="text-sm font-medium inline-flex items-center px-3 py-1 rounded-2xl bg-success-50 text-success-700">
                            <svg xmlns="http://www.w3.org/2000/svg" width="8" height="8" viewbox="0 0 8 8" fill="none" class="me-1.5">
                                <circle cx="4" cy="4" r="3" fill="#12B76A"></circle>
                            </svg> Approved
                        </span>
                    </div>
                </td>
            </tr>
        `
        count++;
    });
    $("#table-supporting-files-data").html(tableHtml);

}

function SendEmailtoFinance(batchId) {
    $.ajax({
        url: 'SendEmailInfoBacth',
        type: 'POST',
        data: {
            batchId
        },
        dataType: 'json',
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (data) {
            if (data?.status == true) {
                toggleSnackbar('snackbar-id', 'other','','','Email Sent')
            }
        },
        error: function (xhr, status, error) {
            console.log(xhr);
            console.log(status);
            console.log(error);
            //your code here to handle any errors
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });
}