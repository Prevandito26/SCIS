jQuery(function ($) {
    GetCountData();
    GenerateTable(null);
    handleShowHideFilterByStatus(null)
    $('#faktur-pajak').mask('000.000-00.000000000', {
        translation: {
            '0': { pattern: /\d/ },
        },
    });
});
let filesUploaded = [];
let filesUploadedForRevision = [];
let allDataDocuments = [];
let selectedDocumentForHardCopy = [];
let countRowGoods = 0;
let selectedFileRevision = null;
function MappingStatusDoc(status) {
    if (status === "Draft") {
        return "draft";
    }
    if (status === "Rejected") {
        return "reject";
    }
    if (status === "In Progress") {
        return "in_progress";
    }
    if (status === "Action Needed") {
        return "action_needed-revise";
    }
    if (status === "Completed") {
        return "completed";
    }
}
const roleSpec = ["Warehouse PIC", "Yard Leader","Warehouse Manager","Division Head", "Chief_BOD"]
const actionRoleSpec = ["Need Verification", "Need Approval"]

function MappingStatusDocPic(status) {
    if (actionRoleSpec.includes(status)) {
        return 1;
    } else if (status == "Waiting For Revision") {
        return 2;
    }else if (status == "Rejected") {
        return 3;
    }
}

const handleShowHideFilterByStatus = (status) => {
    if (currentRole != 'Vendor Warehouse' && status == null) {
        $("#filter-by-status input:checkbox").map(function () {
            $(this).prop('checked', true);
            toggleDotVisibility(this)
        });
        $("#filter-by-status, #filter-by-status-label").removeClass('hidden')
    } else {
        $("#filter-by-status input:checkbox").map(function () {
            $(this).prop('checked', false);
            toggleDotVisibility(this)
        });
        $("#filter-by-status, #filter-by-status-label").addClass('hidden')
    }
}

function ChangeTabs(data, status) {
    handleShowHideFilterByStatus(status)
    openTab(data)
    const paramTable = {
        Status: status
    }
    GenerateTable(paramTable)
}

function ChangeTabsPic(data, status) {
    handleShowHideFilterByStatus(status)
    openTab(data)
    const paramTable = {
        TabStatus: status
    }
    GenerateTable(paramTable)
}
function SortDatatable(event) {
    const value = $('input[name="sortby"]:checked').val();
    const selectedTab = getSelectedTabId();
    if (value) {
        const paramTable = {
            SortBy: value,
            Status: selectedTab
        }
        GenerateTable(paramTable)
        openDropdown(event, 'filterSortby-id', 'bottom-end', 'fixed')
    }
}
function GenerateTable(param) {
    toggleModalDialog('modal_loading-id');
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


    var vendorTable = $(`#${idElementTable}`).DataTable({
        "ajax": {
            url: 'GetDatatable',
            type: 'POST',
            data: param,
            "dataSrc": function (data) {
                if (!param) {
                    allDataDocuments = data?.data;
                }
                toggleModalDialog('modal_loading-id')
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
                    return meta.row + 1;
                }
            },
            {
                "title": 'Action', data: 'DocumentID',
                "sortable": false,
                "render": function (data, type, row, meta) {
                    if (roleSpec.includes(currentRole)) {
                        var status = row["StatusDescriptionWarehousePIC"];
                        var arrStatus = status?.split(",")
                        var statusId = MappingStatusDocPic(arrStatus[0] ?? '')
                        var documentId = row["DocumentID"];
                        if (actionRoleSpec.includes(status)) {
                            return `
                            
                            <div class="flex items-center justify-center gap-2">
                                <a href="/InvoiceWarehouse/InvoiceRequest?Length=14&id=${documentId}&status=${statusId}" class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-green-90 cursor-pointer">
                                  <img src="/Images/InvoiceWarehouse/images/icons/mdi_edit_white.svg" alt="edit">
                                </a>
                             </div>
                            
                            `
                        } else {
                            return `
                            
                            <div class="flex items-center justify-center gap-2">
                                <a href="/InvoiceWarehouse/InvoiceRequest?Length=14&id=${documentId}&status=${statusId}" class="flex items-center justify-center w-6 h-6 rounded cursor-pointer shadow-one bg-blue-90">
                                  <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">
                                </a>
                            </div>
                            
                            `
                        }
                    } else {
                        var status = MappingStatusDoc(row["StatusDescription"]);
                        if (status === "draft") {
                            return `
                        <div class="flex items-center justify-center gap-2">
                            <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-green-90 cursor-pointer"
                            onclick="detailDrawerList('drawer_document-id','${status}','${row['DocumentID']}')">
                              <img src="/Images/InvoiceWarehouse/images/icons/mdi_edit_white.svg" alt="edit">
                            </div>
                            <div onclick='deleteDraft("${row['DocumentID']}")' class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-red-90 cursor-pointer">
                              <img src="/Images/InvoiceWarehouse/images/icons/material-symbols_delete.svg" alt="delete">
                            </div>
                         </div>`;
                        } else if (status == "action_needed-revise") {
                            const isSendHarcopy = row?.Files?.every(x => x?.FilesStatus == 9)
                            if (isSendHarcopy && row?.DeliveryDate == null) {
                                return `
                                    <div class="flex items-center justify-center gap-2">
                                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-green-90 cursor-pointer"
                                        onclick="detailDrawerList('drawer_document_detail-id','action_needed-hardcopy','${row['DocumentID']}')">
                                          <img src="/Images/InvoiceWarehouse/images/icons/mdi_edit_white.svg" alt="edit">
                                        </div>
                                    </div>`;

                            }

                            if (isSendHarcopy && row?.DeliveryDate != null) {
                                return `
                                    <div class="flex items-center justify-center gap-2">
                                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-green-90 cursor-pointer"
                                        onclick="detailDrawerList('drawer_document_detail-id','action_needed-hardcopy','${row['DocumentID']}')">
                                          <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="edit">
                                        </div>
                                    </div>`;
                            }
                            else {
                                return `
                                    <div class="flex items-center justify-center gap-2">
                                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-green-90 cursor-pointer"
                                        onclick="detailDrawerList('drawer_document_detail-id','${status}','${row['DocumentID']}')">
                                          <img src="/Images/InvoiceWarehouse/images/icons/mdi_edit_white.svg" alt="edit">
                                        </div>
                                    </div>`;
                            }

                        } else {
                            return '<div class="flex items-center justify-center gap-2"><div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer" onclick="detailDrawerList(\'drawer_document_detail-id\',\'' + status + '\',\'' + row['DocumentID'] + '\')">' +
                                '<img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">' +
                                '</div></div>';
                        }
                    }
                }
            },
            {
                data: 'StatusDescription', "class": "whitespace-nowrap",
                "sortable": !roleSpec.includes(currentRole),
                "render": function (data, type, row, meta) {
                    if (roleSpec.includes(currentRole)) {
                        var status = row["StatusDescriptionWarehousePIC"];
                        if (status) {
                            let htmlStatus = ''
                            const arrStatus = status?.split(",");
                            arrStatus?.forEach((item) => {
                                if (actionRoleSpec.includes(item)) {
                                    htmlStatus += `
                                    <label class="inline-flex items-center font-medium badge badge-warning">
                                        <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-warning-500"></span>
                                        ${item} 
                                    </label>
                                    `;
                                } else if (item == 'Waiting For Revision') {
                                    htmlStatus += `
                                    <label class="inline-flex items-center font-medium badge badge-blue">
                                        <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-blue_2-500"></span>
                                        ${item}
                                    </label>
                                    `
                                } else {
                                    htmlStatus += `
                                    <label class="inline-flex items-center font-medium badge badge-error">
                                        <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-error-500"></span>
                                        ${item}
                                    </label>
                                    `;
                                }
                            })

                            return htmlStatus;
                        }
                        return ''

                    } else {
                        var status = MappingStatusDoc(row["StatusDescription"]);
                        if (data === 'Draft')
                            return '<label class="inline-flex items-center badge badge-gray font-medium">' +
                                '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-gray_2-500"></span>' + data +
                                '</label>';
                        if (data === 'Rejected')
                            return '<label class="inline-flex items-center badge badge-error font-medium">' +
                                '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-error-500"></span>' + data +
                                '</label>';
                        if (data === 'In Progress')
                            return '<label class="inline-flex items-center badge badge-blue font-medium">' +
                                '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-blue_2-500"></span>' + data +
                                '</label>';
                        if (data === 'Action Needed') {
                            const isSendHarcopy = row?.Files?.every(x => x?.FilesStatus == 9)
                            const dataText = isSendHarcopy ? `${data} - Send Hard Copy` : `${data} - Revise File`
                            return '<label class="inline-flex items-center badge badge-warning font-medium">' +
                                '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-warning-500"></span>' + dataText +
                                '</label>';
                        }
                        if (data === 'Submitted to Finance')
                            return '<label class="inline-flex items-center badge badge-error font-medium">' +
                                '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-error-500"></span>' + data +
                                '</label>';
                        if (data === 'Completed')
                            return '<label class="inline-flex items-center badge badge-green font-medium">' +
                                '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-green-500"></span>' + data +
                                '</label>';
                    }
                    
                    return '';
                }
            },
            {
                data: 'CreatedDate',
                type: "date-id",
                render: function (data, type, row) {
                    if (data) {
                        var formattedDate = formatDate(data);
                        return formattedDate;
                    } else {
                        return '-'
                    }
                }
            },
            {
                data: 'DocumentNumber',
                sortable: false,
                "render": function (data) {
                    if (data) {
                        return data
                    }
                    return '-'
                }
            },
            {
                data: 'ContractNumber',
                sortable: false,
                "render": function (data) {
                    if (data) {
                        return data
                    }
                    return '-'
                }
            },
            {
                data: 'InvoiceNumber',
                "sortable": false,
                "render": function (data, type) {
                    if (data) {
                        return data
                    }
                    return '-'
                }
            },
            {
                title: 'Invoice Date',
                data: 'InvoiceDate',
                type: "date-id",
                render: function (data, type, row) {
                    if (data) {
                        var formattedDate = formatDate(data);
                        return formattedDate;
                    } else {
                        return '-'
                    }
                }
            },
            {
                title: 'Total Amount',
                data: 'TotalAmountTax', 
                type:"formatted-num",
                render: function (data, type, row) {
                    if (data) {
                        return parseInt(data).toLocaleString('id-ID', {
                            style: 'currency',
                            currency: 'IDR',
                            minimumFractionDigits: 0,
                            maximumFractionDigits: 0,
                        });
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

    vendorTable.on('order.dt search.dt', function () {
        vendorTable.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
            cell.innerHTML = i + 1;
        });
    }).draw();

    $('#search_input_vendor').keyup(function () {
        vendorTable.search($(this).val()).draw();
    });
}

const getSelectedTabId = () => {
    return $("#filter-tab li span.active-tab").data('status-id');
}
function GetCountData() {
    $.ajax({
        url: "GetCountData",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        success: function (response) {
            $("#total-draft").text(response?.TotalDraft)
            $("#total-inprogress").text(response?.TotalInprogressVendor)
            $("#total-completed").text(response?.TotalCompleted)
            $("#total-rejected").text(response?.TotalRejected)
            $("#total-actionneeded").text(response?.TotalActionNeeded)

            $("#total-need-verification").text(response?.TotalNeedVerification)
            $("#total-waiting-revision").text(response?.TotalWaitingForRevision)
            $("#total-waiting-approval").text(response?.TotalWaitingForApproval)
            $("#total-submitted-finance").text(response?.TotalSubmittedToFinance)
            $("#total-rejected-warehouse").text(response?.TotalRejected)

            // warehouse pic 
            $("#totalNeedVerification").text(response?.TotalNeedVerification);
            $("#totalWaitingRevision").text(response?.TotalWaitingForRevision);
            $("#totalReject").text(response?.TotalRejected);
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });

}
const deleteDraft = (documentId) => {
    toggleModalDialog('modal_alert_confirm-id', 'z-60')
    $("#document-id-for-delete").val(documentId);
}

const onDeleteDraftYes = () => {
    const documentId = $("#document-id-for-delete").val();
    $.ajax({
        url: "UpdateIsActiveDocument",
        method: 'POST',
        data: {
            documentId,
            status : false
        },
        dataType: 'JSON',
        cache: false,
        success: function (response) {
            const selectedTabId = getSelectedTabId();
            if (selectedTabId) {
                $(`#filter-tab li span[data-status-id='${selectedTabId}']`).click()
            } else {
                GenerateTable(null)
            }
            toggleModalDialog('modal_alert_confirm-id', 'z-60')
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}

const onfilterDataTable = () => {
    var statusIds = $("#filter-by-status input:checkbox:checked").map(function () {
        return $(this).val();
    }).toArray();

    const dateFrom = $("#filter-by-from").val()
    const dateTo = $("#filter-by-to").val()
    const rateId = $("#rate_field-id option:selected").val()

    const filter = {
        statusIds,
        InvoiceDateFrom : dateFrom,
        InvoiceDateTo : dateTo,
        rateId
    }

    GenerateTable(filter)
}

const onDownloadExcelFile = () => {
    $.ajax({
        url: "DownloadExcelDocumentList",
        method: 'POST',
        data: {
            Status: getSelectedTabId()
        },
        cache: false,
        xhrFields: {
            responseType: 'blob'
        },
        success: function (response, textStatus, request) {
            downloadBlobFile(new Blob([response], { type: request.getResponseHeader('content-type') }), `export-document-${formatDateyyyymmddhhmmss()}`);
            toggleSnackbar('snackbar-id', 'download')
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}

function detailDrawerList(drawerID, type, documentId) {
    $.ajax({
        url: "/InvoiceWarehouse/GetDocumentById",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        data: {
            DocumentId: documentId
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            toggleDrawerList(drawerID, type)
            detailContentList(type, response)
        },
        error: function (error) {
            alert('Error: ' + error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });

}

function toggleBackdropdrawer(drawerID, index = 'z-50') {
    let backdropEl = document.getElementById(drawerID);
    if (backdropEl.classList.contains("translate-x-full")) {
        let backdropEl = document.createElement('div');
        backdropEl.innerHTML = `<div id="${drawerID}-backdrop" class="flex bg-black/20 fixed inset-0 ${index}"></div>`;
        document.body.appendChild(backdropEl);
        document.body.style.overflow = "hidden"
    } else {
        document.getElementById(`${drawerID}-backdrop`).remove();
        document.body.style.overflow = "auto"
    }
}

function toggleDrawerList(drawerID, type, index) {
    let drawerEl = document.getElementById(drawerID);

    toggleBackdropdrawer(drawerID, index);
    drawerEl.classList.toggle("transform-none");
    drawerEl.classList.toggle("translate-x-full");
}

function detailContentList(type, data) {
    //$("#document-number").parent().parent().removeClass("hidden")
    let colStatus = document.getElementById('detail_status-id');
    let colLastupdate = document.getElementById('detail_lastupdate-id');
    let colDate = document.getElementById('detail_date-id');
    let colNumber = document.getElementById('detail_number-id');
    filesUploadedForRevision = [];
    filesUploaded = [];

    let resubmitBtn = document.getElementById('resubmit_button-id');
    let historyButton = document.getElementById('history_button-id');

    let detailStatus = document.getElementById('status_detail-id');
    let iconStatus = document.getElementById('status_detail_icon-id');
    let textStatus = document.getElementById('status_detail_name-id');
    let textStatusFile = document.getElementById('status_detail_name_file-id');
    let documentId = $("#document-id");
    let companyName = $("#company-name");
    let documentNumber = $("#document-number");
    let transactionTye = $("#transaction-type");
    let transactionTyeNew = $("#transaction-type-new");
    let invoiceNumber = $("#invoice_number-detail-id");
    let invoiceNumberInput = $("#invoice_number-id");
    let invoiceDate = $("#invoice-date-data");
    let invoiceDateInput = $("#invoice-date")
    let taxNumber = $("#tax-number");
    let taxNumberInput = $("#faktur-pajak");
    let contractNo = $("#contract-no");
    let contractNoInput = $("#contract-number");
    let whtTax = $("#whtTaxView");
    $("#whtTax").val(data?.WhtTax);
    let taxRate = data?.TaxValue;
    if (type != 'draft') {
        $("#taxvalue").text(data?.TaxValue);
    } else {
        $("#ddtaxvalue").select2().val(data?.TaxValue).trigger("change");
    }
    
    // clear data
    colLastupdate.classList.remove("hidden");
    colStatus.children[0].classList.add("rounded-bl-lg");
    colStatus.children[1].classList.remove("bg-cloudy-20", "bg-white");
    colStatus.children[1].classList.add("rounded-br-lg", "bg-cloudy-20");
    colDate.classList.add("hidden");
    colNumber.classList.add("hidden");

    detailStatus.children[1].classList.remove("hidden");
    detailStatus.children[1].classList.add("hidden");

    iconStatus.classList.remove("bg-warning-50", "bg-blue_2-20", "bg-warning-100", "bg-success-100");
    iconStatus.innerHTML = "";

    resubmitBtn.classList.add("hidden");
    resubmitBtn.removeAttribute("onclick")

    colDate.children[1].classList.remove("italic");
    colNumber.children[1].classList.remove("italic");

    detailStatus.removeAttribute("onclick")
    detailStatus.classList.remove("cursor-pointer")

    documentId.val(data?.DocumentID)
    companyName.text(data?.CompanyName)
    transactionTye.text(data?.TransactionType)
    transactionTyeNew.text(data?.TransactionType)
    invoiceNumber.text(data?.InvoiceNumber)
    invoiceNumberInput.val(data?.InvoiceNumber)
    invoiceDate.text(formatDate(data?.InvoiceDate))
    invoiceDateInput.val(formatDate(data?.InvoiceDate))
    taxNumber.text(data?.FakturPajakNumber)
    taxNumberInput.val(data?.FakturPajakNumber)
    contractNo.text(data?.ContractNumber)
    contractNoInput.val(data?.ContractNumber)
    documentNumber.text(data?.DocumentNumber)
    $("#documentId").text(data?.DocumentID)
    historyButton.setAttribute("onclick", `openModalFileHistory()`)
    
    //openModalFileHistory()

    if (data?.PricingDetail) {
        let htmlTable = '';
        let htmlTableDraft = '';
        let totalAmount = 0;
        countRowGoods = data?.PricingDetail?.length;
        (data?.PricingDetail ?? []).forEach((item,index) => {
            htmlTable += `<tr>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 w-8/12">
                            ${item?.Description}
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap w-1/12">
                            ${item?.Qty}
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 bg-cloudy-10 w-8/12">
                            ${IdrFormat(item?.Rate) }
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 bg-cloudy-10 w-8/12 whitespace-nowrap">
                            ${IdrFormat(item?.Amount)}
                        </td>
                        </tr>
             `;

            htmlTableDraft += `<tr>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 md:w-96 bg-white">
                            <input type="text" value="${item?.Description}" name="desc[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap" id="pricingdetaildesc_${index}">
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-white md:w-24 whitespace-nowrap">
                            <input type="number" value="${item?.Qty}" name="qty[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap" id="pricingdetailqty_${index}" onkeyup="calculate('${index}')">
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 text-right md:w-48 bg-white">
                            <input type="number" value="${item?.Rate}" name="rate[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap text-right" id="pricingdetailrate_${index}" onkeyup="calculate('${index}')">
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 text-right md:w-48 bg-cloudy-30 whitespace-nowrap">
                            <input type="text" value="${item?.Amount}" name="amount[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap text-right" id="pricingdetailamount_${index}" disabled hidden>
                            <span id="pricingdetailamountval_${index}">${parseIntToIdr(item?.Amount)}</span>
                        </td>
                        <td class="px-3 py-3 text-sm text-center font-medium border text-secondary-900 border-cloudy-140 bg-white whitespace-nowrap md:w-20">
                          <div class="flex items-center justify-center gap-2">
                            <div class="flex items-center justify-center w-6 h-6 rounded cursor-pointer shadow-one bg-red-90" onclick="removeRowGoods(this)">
                              <img src="/Images/InvoiceWarehouse/images/icons/material-symbols_delete.svg" alt="delete">
                            </div>
                          </div>
                        </td>
                        </tr>`;

            totalAmount = totalAmount + item?.Amount;
        })
        // when click edit
        $("#table-pricing-detail-data-draft").html(htmlTableDraft)
        
        let whtTaxRate = data?.WhtTax == null ? 0 : data?.WhtTax;
        let amountWhtTax = calculateTaxByNumber(totalAmount, whtTaxRate);
        // wht
        whtTax.text(whtTaxRate)
        $("#whtTaxLabel").text(parseIntToIdr(amountWhtTax));
        $("#whtTaxVal").text(amountWhtTax);
        // tax
        let amountWithTax = calculateTaxByNumber(totalAmount, taxRate);
        $("#totalamountwithtax").text(parseIntToIdr(amountWithTax));
        $("#totalamountwithtaxVal").text(amountWithTax);

        $("#subtotalAmount").text(parseIntToIdr(data?.TotalAmountTax));
        $("#subtotalAmountVal").text(data?.TotalAmountTax);

        // when click view icon
        $("#table-pricing-detail-data").html(htmlTable)
        $("#table-pricing-detail-amount").text(parseIntToIdr(totalAmount))
        $("#totalamount").text(parseIntToIdr(totalAmount))
        $("#whtTax").text(data?.WhtTax)
        $("#whtTaxLabelView").text(parseIntToIdr(amountWhtTax));
        $("#totalamountwithtaxprogress").text(parseIntToIdr(amountWithTax));

        $("#subtotalAmountView").text(parseIntToIdr(data?.TotalAmountTax));
    } else {
        $("#table-pricing-detail").hide();
        $("#remove_goods_row-id").addClass('hidden').removeClass('inline-flex');
    }
    
    if (data?.Files) {
        if (data?.Status === 0) {
            (data?.Files ?? []).forEach((item) => {
                filesUploaded.push({
                    fileTypeId: item?.Type,
                    id: item?.FilesId,
                    idUnique: item?.FilesId,
                    fileName: item?.FilesName,
                    fileCreated: item?.CreatedDate,
                    files:[]
                })
            })
            rerenderTableSupportingFiles()
        } else {
            let revisionNoteFormat = ''
            let rejectReasonFormat = ''
            $("#revision-note-ready-only-id").val(revisionNoteFormat);
            $("#note_text-id").val(rejectReasonFormat);
            (data?.Files ?? []).forEach((item) => {
                filesUploadedForRevision = [...filesUploadedForRevision, {
                    FilesId: item?.FilesId,
                    FilesName: item?.FilesName,
                    FilesStatus: item?.FilesStatus,
                    FilesStatusDescription: item?.FilesStatusDescription,
                    TypeDescription: item?.TypeDescription,
                    RevisedReason: item?.RevisedReason,
                    RejectReason: item?.RejectReason
                }]

                if (item?.RevisedReason) {
                    revisionNoteFormat += `[${item?.FilesName} (${item?.RevisedReason})], `
                }

                if (item?.RejectReason) {
                    rejectReasonFormat += `[${item?.FilesName} (${item?.RejectReason})], `
                }
            })
            $("#revision-note-ready-only-id").val(revisionNoteFormat);
            $("#note_text-id").val(rejectReasonFormat);
            renderTableSupportingFilesNotDraft();
        }
    } else {
        $("#table-supporting-files").hide();
    }

    const actionType = type.split('-')[1];
    let actionName = "";
    if (actionType) {
        if (actionType == 'revise') {
            actionName = "Revise File";
        } else if (actionType == 'hardcopy') {
            actionName = "Send Hard Copy";
        }
    } else {
        textStatusFile.textContent = actionName;
    }

    if (type == 'reject') {
        // closeDoc.setAttribute("onclick", "toggleDetailDocument('" + drawerID + "', 'snackbar-id', '" + type + "', true)")
        detailStatus.classList.add('cursor-pointer');
        detailStatus.setAttribute("onclick", `toggleNotes('modal_status-id', 'z-60', 'static', 'inline', '${type}')`)
        textStatus.textContent = "Rejected";
        iconStatus.classList.add('bg-warning-50');
        iconStatus.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/round-alert-filled.svg" alt="alert">`;

    } else if (type == 'waiting_verification' || type == 'need_approval' || type == 'need_verification' || type == 'waiting_approval') {
        // closeDoc.setAttribute("onclick", "toggleDetailDocument('" + drawerID + "', 'snackbar-id', '" + type + "', true)")
        if (type == 'waiting_verification') {
            textStatus.textContent = "Waiting for Verification";
        } else if (type == 'need_approval') {
            textStatus.textContent = "Need Approval";
        } else if (type == 'waiting_approval') {
            textStatus.textContent = "Waiting for Approval";
        } else if (type == 'need_verification') {
            textStatus.textContent = "Need Verification";
        }
        iconStatus.classList.add('bg-warning-100');
        iconStatus.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/round-warning-filled.svg" alt="warning">`;
    } else if (type == 'submitted' || type == 'revision' || type == 'in_progress') {
        detailStatus.classList.remove('cursor-pointer');
        // detailStatus.setAttribute("onclick", "toggleModal('modal_status-id', '" + type + "')")
        if (type == 'in_progress') {
            textStatus.textContent = "In Progress";
        } else if (type == 'revision') {
            textStatus.textContent = "Waiting for Revision";
        } else if (type == 'submitted') {
            textStatus.textContent = "Submitted to Finance";
        }
        iconStatus.classList.add('bg-blue_2-20');
        iconStatus.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/round-history-filled.svg" alt="history">`;

        colLastupdate.classList.add("hidden");
        colStatus.children[0].classList.remove("rounded-bl-lg");
        colStatus.children[1].classList.remove("rounded-br-lg");

        if (data?.RecipientName) {
            colDate.children[1].classList.add("italic");
            colDate.classList.remove("hidden");
            colDate.children[1].innerHTML = formatDate(data?.ClearingDate);
            colNumber.classList.remove("hidden");
            colNumber.children[1].classList.add("italic");
            colNumber.children[1].innerHTML = data?.ClearingNumber;
        }
    } else if (type == 'approve' || type == 'verified' || type == 'completed') {
        detailStatus.classList.remove('cursor-pointer');
        // detailStatus.setAttribute("onclick", "toggleModal('modal_status-id', '" + type + "')")
        if (type == 'approve') {
            textStatus.textContent = "Approved";
        } else if (type == 'verified') {
            textStatus.textContent = "Verified";
        } else if (type == 'completed') {
            textStatus.textContent = "Completed";
        }
        iconStatus.classList.add('bg-success-100');
        iconStatus.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/round-check-filled.svg" alt="check">`;

        colLastupdate.classList.add("hidden");
        colStatus.children[0].classList.remove("rounded-bl-lg");
        colStatus.children[1].classList.remove("rounded-br-lg");
        colDate.classList.remove("hidden");
        colDate.children[1].innerHTML = "26/04/2023";
        colNumber.classList.remove("hidden");
        colNumber.children[1].innerHTML = "CN-004";
    } else if (type == 'action_needed-revise') {

        colStatus.children[1].classList.remove("bg-cloudy-20");
        colStatus.children[1].classList.add("bg-white");

        detailStatus.children[1].classList.remove("hidden");
        detailStatus.classList.add('cursor-pointer');
        detailStatus.setAttribute("onclick", `toggleModalDialog('modal_status_${actionType}-note-id', 'z-60', 'static', 'inline', '${type}')`)

        textStatus.textContent = "Action Needed";
        textStatusFile.textContent = actionName;
        iconStatus.classList.add('bg-warning-100');
        iconStatus.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/round-warning-filled.svg" alt="warning">`;

        resubmitBtn.classList.remove("hidden");
        resubmitBtn.classList.add("flex");
        resubmitBtn.setAttribute("onclick", `onResubmitDocument()`)
        resubmitBtn.disabled = true

    } else if (type == 'action_needed-hardcopy') {
        if (data?.RecipientName) {
            colStatus.children[1].classList.add("bg-cloudy-20");
            colStatus.children[1].classList.remove("bg-white");
            detailStatus.classList.remove('cursor-pointer');
            $("#status_detail-id button").hide();
            textStatusFile.textContent = 'Hardcopy Sent';

            colNumber.classList.remove("hidden");
            colNumber.children[1].classList.add("italic");
            colNumber.children[1].innerHTML = "Waiting from Finance";
            colDate.children[1].classList.add("italic");
            colDate.classList.remove("hidden");
            colDate.children[1].innerHTML = "Waiting from Finance";
        } else {
            colStatus.children[1].classList.remove("bg-cloudy-20");
            colStatus.children[1].classList.add("bg-white");
            detailStatus.classList.add('cursor-pointer');
            $("#status_detail-id button").show();
            detailStatus.setAttribute("onclick", `onShowModalSendHardCopy('${data?.DocumentID}')`)
            textStatusFile.textContent = actionName;
        }

        detailStatus.children[1].classList.remove("hidden");
        textStatus.textContent = "Action Needed";
        iconStatus.classList.add('bg-warning-100');
        iconStatus.innerHTML += `<img src="/Images/InvoiceWarehouse/images/icons/round-warning-filled.svg" alt="warning">`;

        resubmitBtn.classList.add("flex");
        resubmitBtn.setAttribute("onclick", `onResubmitDocument()`)
        resubmitBtn.disabled = true
    }
}

const renderTableSupportingFilesNotDraft = () => {
    let htmlTable = '';
    let indexumber = 1;

    const isFileSelected = filesUploadedForRevision?.some(x => x?.file != null);
    let resubmitBtn = document.getElementById('resubmit_button-id');
    if (resubmitBtn) {
        resubmitBtn.disabled = !isFileSelected
    }

    (filesUploadedForRevision ?? []).forEach((item) => {
        let labelStatus = `
                    <div class="flex items-center justify-between">
                        <label class="inline-flex items-center badge badge-blue cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-blue_2-500"></span>${item?.FilesStatusDescription}
                        </label>
                    </div>
                `

        if ([8].includes(item?.FilesStatus)) {
            labelStatus = `
                    <div class="flex items-center justify-between cursor-pointer" onclick="openModalRevisionNote('${item?.FilesId}')">
                        <label class="inline-flex items-center badge badge-warning cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-warning-500"></span>
                            ${item?.FilesStatusDescription}
                        </label>
                        <div class="flex-shrink-0">
                          <img src="/Images/InvoiceWarehouse/images/icons/fi_chevron-right.svg" alt="chevron">
                        </div>
                      </div>
                    `
        } else if (item?.FilesStatus == 9) {
            labelStatus = `
                    <div class="flex items-center justify-between">
                        <label class="inline-flex items-center badge badge-green cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-green-500"></span>Approved
                        </label>
                    </div>
                `
        } else if (item?.FilesStatus == -1) {
            labelStatus = `
                    <div class="flex items-center justify-between">
                        <label class="inline-flex items-center badge badge-error cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-error-500"></span>${item?.FilesStatusDescription}
                        </label>
                    </div>
                `
        }

        htmlTable += `

            <tr>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10">
                    ${indexumber}
                </td>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${item?.FilesName}
                </td>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${item?.TypeDescription}
                </td>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 whitespace-nowrap" id="detail_action1-id">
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
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 bg-cloudy-10 whitespace-nowrap" id="detail_decision1-id">
                    ${labelStatus}
                </td>
            </tr>

             `;
        indexumber++;
    })
    $("#table-supporting-files-data").html(htmlTable)
}

const renderTableSupportingFiles = (inputID, buttonID, tableID, dropzoneID, type, fileTypeId) => {
    let fileInput = document.getElementById(inputID);
    let buttonUpload = document.getElementById(buttonID);
    let dropZone = document.getElementById(dropzoneID);
    let fileTable = document.getElementById(tableID);
    let tbody = fileTable.querySelector("tbody");

    tbody.innerHTML = ''
    if (type === 'single') {
        const fileUpload = filesUploaded?.filter(x => x?.fileTypeId == fileTypeId)?.pop();
        const fileSelected = fileUpload?.files
        if (fileSelected || fileUpload?.fileName) {
            dropZone.classList.remove("hidden", "flex");
            dropZone.classList.add("hidden");

            fileTable.classList.remove("hidden", "block");
            fileTable.classList.add("block");

            // Insert a new row at the end of the tbody
            let newRow = tbody.insertRow(tbody.rows.length);

            // Insert cells in the new row
            let cell1 = newRow.insertCell(0);
            let cell2 = newRow.insertCell(1);
            let cell3 = newRow.insertCell(2);
            let cell4 = newRow.insertCell(3);
            let idUnique = fileUpload?.idUnique
            const isReadyFileSelected = fileSelected.length > 0;

            // Add classes to the cells
            cell1.className = "px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 rounded-bl-lg"; // no
            cell2.className = "px-3 py-3 md:px-6 md:py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 whitespace-nowrap"; // filename
            cell3.className = "px-3 py-3 md:px-6 md:py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 whitespace-nowrap";// time
            cell4.className = "px-3 py-3 md:px-6 md:py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 rounded-br-lg whitespace-nowrap"; // action

            // Set the content of cells (you can set this dynamically based on user input)
            cell1.innerHTML = 1;
            cell2.innerHTML = isReadyFileSelected ? fileSelected[0]?.name : fileUpload?.fileName;
            cell3.innerHTML = isReadyFileSelected ? formatDate(new Date()) : formatDate(fileUpload?.fileCreated);
            const htmlbuttonDetail = `
            <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer" onclick="previewPdf('${fileUpload?.fileName}')"">
                <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">
            </div>
            `

            cell4.innerHTML = `

            <div class="flex items-center justify-center gap-2">
                ${fileUpload?.id ? htmlbuttonDetail : ''}
                <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-red-90 cursor-pointer" onclick="deletRowTableSupportingFile('${idUnique}')">
                    <img src="/Images/InvoiceWarehouse/images/icons/material-symbols_delete.svg" alt="delete">
                </div>
            </div>

            `;
        } else {
            dropZone.classList.add("hidden", "flex");
            dropZone.classList.remove("hidden");

            fileTable.classList.add("hidden", "block");
            fileTable.classList.remove("block");
        }
    }

    if (type === 'multiple') {
        const fileUpload = filesUploaded?.filter(x => x?.fileTypeId == fileTypeId);
        let extractFiles = [];
        const fileUploadDb = fileUpload?.filter(x => x?.files?.length == 0);
        (fileUploadDb ?? []).forEach((item) => {
            extractFiles = [...extractFiles, {
                idUnique: item?.idUnique,
                file: [{
                    name: item?.fileName,
                    lastModified: item?.fileCreated,
                    id: item?.id
                }]
            }]
        })
        fileUpload?.forEach((item) => {
            if (item?.files?.length > 0) {
                extractFiles = [...extractFiles, {
                    idUnique: item?.idUnique,
                    file: [...item?.files]
                }]
            }
        })
        // add logic here
        // addRowsTable(tbody)
        for (var i = 0; i < extractFiles.length; i++) {
            // Insert a new row at the end of the tbody
            let newRow = tbody.insertRow(tbody.rows.length);
            const rows = tbody.getElementsByTagName('tr');
            const currentRow = rows.length;
            const selectedFile = extractFiles[i]?.file?.pop();

            // Insert cells in the new row
            let cell1 = newRow.insertCell(0);
            let cell2 = newRow.insertCell(1);
            let cell3 = newRow.insertCell(2);
            let cell4 = newRow.insertCell(3);

            // Add classes to the cells
            cell1.className = "px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 rounded-bl-lg"; // no
            cell2.className = "px-3 py-3 md:px-6 md:py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 whitespace-nowrap"; // filename
            cell3.className = "px-3 py-3 md:px-6 md:py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 whitespace-nowrap";// time
            cell4.className = "px-3 py-3 md:px-6 md:py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 rounded-br-lg whitespace-nowrap"; // action

            const htmlbuttonDetail = `
            <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer" onclick="previewPdf('${selectedFile?.name}')">
                <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">
            </div>
            `

            // Set the content of cells (you can set this dynamically based on user input)
            cell1.innerHTML = currentRow;
            cell2.innerHTML = selectedFile?.name;
            cell3.innerHTML = selectedFile?.id ? formatDate(selectedFile?.lastModified) : formatDate(new Date());
            cell4.innerHTML = `

                <div class="flex items-center justify-center gap-2">
                    ${selectedFile?.id ? htmlbuttonDetail : ''}
                    <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-red-90 cursor-pointer" onclick="deletRowTableSupportingFile('${extractFiles[i]?.idUnique}')">
                        <img src="/Images/InvoiceWarehouse/images/icons/material-symbols_delete.svg" alt="delete">
                    </div>
                </div>

                `;
        }

        if (tbody.rows.length > 0) {
            fileTable.classList.remove("hidden", "block");
            fileTable.classList.add("block");
        } else {
            fileTable.classList.remove("hidden", "block");
            fileTable.classList.add("hidden");
        }
    }

    if (buttonUpload) {
        buttonUpload.disabled = false;
        buttonUpload.setAttribute("onclick", `handleSubmitFile()`)
    }
}

const rerenderTableSupportingFiles = () => {
    renderTableSupportingFiles('upload_invoice_pajak_input-id', '', 'invoice_pajak_table-id', 'upload_invoice_pajak-id', 'single', 1)
    renderTableSupportingFiles('upload_bast_input-id', '', 'bast_table-id', 'upload_bast-id', 'multiple', 2)
    renderTableSupportingFiles('upload_other_doc_input-id', '', 'others_doc_table-id', 'upload_other_doc-id', 'multiple', 3)
}

const deletRowTableSupportingFile = (idUnique) => {
    const dataAfterdelete = filesUploaded?.filter(x => x.idUnique != idUnique);
    filesUploaded = [...dataAfterdelete];
    rerenderTableSupportingFiles()
}

const resetFilter = (type = 'vendor') => {
    $("#filter-by-status input:checkbox").map(function () {
        $(this).prop('checked', true);
        toggleDotVisibility(this)
    });

    $("#filter-by-from").val('')
    $("#filter-by-to").val('')
    $("#rate_field-id").val('').change()

    if (type == 'pic') {
        const paramTable = {
            TabStatus: getSelectedTabId()
        }
        GenerateTable(paramTable)
    } else {
        const paramTable = {
            Status: getSelectedTabId()
        }
        GenerateTable(paramTable)
    }
}

const onShowModalSendHardCopy = (documentId) => {
    selectedDocumentForHardCopy = []
    toggleModalDialog('modal_status_hardcopy-id', 'z-60', 'static', 'inline', 'action_needed-hardcopy')
    const selectedData = allDataDocuments?.filter(x => x.DocumentID == documentId)?.pop();
    selectedDocumentForHardCopy.push({
        DocumentID: selectedData?.DocumentID,
        InvoiceDate: selectedData?.InvoiceDate,
        InvoiceNumber: selectedData?.InvoiceNumber,
        DocumentNumber: selectedData?.DocumentNumber,
        TotalAmount:selectedData?.TotalAmount
    })
    renderTableSendHardCopy();
}

const onShowModalChooseSendHardCopy = () => {
    toggleModalDialog('modal_choose_invoice-id', 'z-80', 'static', 'inline')
    renderTableChooseSendHardCopy()
}

const renderTableSendHardCopy = () => {
    let htmlTable = '';
    let indexumber = 1;
    (selectedDocumentForHardCopy ?? []).forEach((item) => {
        const totalAmount = item?.TotalAmount ? parseInt(item?.TotalAmount).toLocaleString('id-ID', {
            style: 'currency',
            currency: 'IDR',
            minimumFractionDigits: 0,
            maximumFractionDigits: 0,
        }) : '-';
        htmlTable += `

            <tr>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140 rounded-bl-lg">
                ${indexumber}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140 whitespace-nowrap">
                ${item?.InvoiceNumber}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140">
                ${formatDate(item?.InvoiceDate)}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140">
                ${item?.DocumentNumber}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 whitespace-nowrap rounded-br-lg">
                ${totalAmount}
                </td>
            </tr>

             `;
        indexumber++;
    })
    $(".table-hardcopy-data").html(htmlTable)
}

const renderTableChooseSendHardCopy = () => {
    let htmlTable = '';
    let indexumber = 1;
    const selectedDocument = $("#document-id").val();
    const dataforSelectedDefault = allDataDocuments?.filter(x => x.DocumentID == selectedDocument &&
        x.Files.length > 0 &&
        x.RecipientName == null &&
        x.Files.every(y => y.FilesStatus == '9'));
    (dataforSelectedDefault ?? []).forEach((item) => {
        const totalAmount = item?.TotalAmount ? parseInt(item?.TotalAmount).toLocaleString('id-ID', {
            style: 'currency',
            currency: 'IDR',
            minimumFractionDigits: 0,
            maximumFractionDigits: 0,
        }) : '-';
        htmlTable += `

            <tr class="hover:bg-cloudy-20">
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140">
                    <label class="flex items-center justify-center">
                        <input type="checkbox" class="custom-checkbox" name="invoice-hardcopy[]" value='${item?.DocumentID}' disabled checked>
                    </label>
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140 whitespace-nowrap">
                    ${item?.InvoiceNumber}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140">
                    ${formatDate(item?.InvoiceDate)}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140">
                    ${item?.DocumentNumber}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 whitespace-nowrap">
                    ${totalAmount}
                </td>
            </tr>

             `;
        indexumber++;
    })

    const dataforSelected = allDataDocuments?.filter(x => x.DocumentID != selectedDocument &&
        x.Files.length > 0 &&
        x.RecipientName == null &&
        x.Files.every(y => y.FilesStatus == '9'));
    const arrselectedDocumentForHardCopy = selectedDocumentForHardCopy.filter(x => x.DocumentID != selectedDocument).map(x => x.DocumentID);
    (dataforSelected ?? []).forEach((item) => {
        const totalAmount = item?.TotalAmount ? parseInt(item?.TotalAmount).toLocaleString('id-ID', {
            style: 'currency',
            currency: 'IDR',
            minimumFractionDigits: 0,
            maximumFractionDigits: 0,
        }) : '-';
        let htmlInput = `<input type="checkbox" class="custom-checkbox" name="invoice-hardcopy[]" value='${item?.DocumentID}'>`;
        if (arrselectedDocumentForHardCopy.includes(item?.DocumentID)) {
            htmlInput = `<input type="checkbox" class="custom-checkbox" name="invoice-hardcopy[]" value='${item?.DocumentID}' checked>`;
        }
        htmlTable += `

            <tr class="hover:bg-cloudy-20">
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140">
                    <label class="flex items-center justify-center">
                        ${htmlInput}
                    </label>
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140 whitespace-nowrap">
                    ${item?.InvoiceNumber}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140">
                    ${formatDate(item?.InvoiceDate)}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140">
                    ${item?.DocumentNumber}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 whitespace-nowrap">
                    ${totalAmount}
                </td>
            </tr>

             `;
        indexumber++;
    })
    $("#table-hardcopy-select-data").html(htmlTable)
}

const onSelectedInvoices = () => {
    let arrSelectedData = []
    $('input[name="invoice-hardcopy[]"]:checked').each(function () {
        arrSelectedData.push($(this).val());
    });
    const arrSelectedDataNumber = arrSelectedData.map(Number)
    selectedDocumentForHardCopy = allDataDocuments.filter(x => arrSelectedDataNumber.includes(x?.DocumentID));
    renderTableSendHardCopy();
    toggleModalDialog('modal_choose_invoice-id', 'z-80', 'static', 'inline')
}

function handleSubmitSendHardCopy(e) {
    e.preventDefault()
    const sendHardCopyType = $("#sendhardcopy-tab .active-tab-2").data('sendhardcopy-id');
    const awb_number = $("#awb_number").val();
    const recipent_name = $("#recipent_name").val();
    const expedition = $("#expedition_select-id option:selected").val();
    const delivery_date = $("#delivery_date").val();
    const courier_name = $("#courier_name").val();
    const recipent_name_c = $("#recipent_name_c").val();
    const delivery_date_c = $("#delivery_date_c").val();
    let params = []
    selectedDocumentForHardCopy?.forEach(x => {
        params.push({
            DocumentID: x?.DocumentID,
            AWBNumber: awb_number,
            TypeSendHardCopy: sendHardCopyType,
            RecipientName: sendHardCopyType == 2 ? recipent_name_c : recipent_name,
            ExpeditionService: expedition,
            DeliveryDateString: sendHardCopyType == 2 ? delivery_date_c : delivery_date,
            CourierName: courier_name
        })
    });
    $.ajax({
        url: "SendHardCopy",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        data: {
            paramsRequest : params
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            toggleModalDialog('modal_status_hardcopy-id')
            toggleDrawer('drawer_document_detail-id')
            const paramTable = {
                Status: getSelectedTabId()
            }
            GenerateTable(paramTable);
            toggleSnackbar("snackbar-id", 'revision', 'datas');
        },
        error: function (error) {
            alert('Error: ' + error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });
}

