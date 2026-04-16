jQuery(function ($) {
    GetCountData();
    const urlParams = new URLSearchParams(window.location.search);
    const selectedStatus = urlParams.get('status');

    if (selectedStatus) {
        $(`#filter-tab span[data-status-id=${selectedStatus}]`).click()
    } else {
        GenerateTable(null);
        handleShowHideFilterByStatus(null)
    }
});

let filesUploaded = [];
let filesUploadedForRevision = [];
let allDataDocuments = [];
let selectedDocumentForHardCopy = [];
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
    if (status == null) {
        $("#filter-by-status input:checkbox").map(function () {
            $(this).prop('checked', false);
            toggleDotVisibility(this)
        });
        $("#filter-by-status, #filter-by-status-label").addClass('hidden')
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
    openTab(data,'active')
    const paramTable = {
        TabStatus: status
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
            url: 'GetDataReport',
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
                    const status = row['StatusDescriptionReport'];
                    return '<div class="flex items-center justify-center gap-2"><div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer" onclick="detailDrawerList(\'drawer_invoice_detail-id\',\'' + status + '\',\'' + row['DocumentID'] + '\')">' +
                        '<img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">' +
                        '</div></div>';
                }
            },
            {
                data: 'StatusDescriptionReport', "class": "whitespace-nowrap",
                "sortable": false,
                "render": function (data, type, row, meta) {
                    const orange = ['Need Verification', 'Need Approval'];
                    const red = ['Action Needed - Revision Required', 'Action Needed - Waiting For Hard Copy','Rejected'];

                    if (orange.includes(data)) {
                        return '<label class="inline-flex items-center badge badge-warning font-medium">' +
                            '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-warning-500"></span>' + data +
                            '</label>';
                    } else if (red.includes(data)) {
                        return '<label class="inline-flex items-center badge badge-error font-medium">' +
                            '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-error-500"></span>' + data +
                            '</label>';
                    } else if (data == 'Submitted To Finance') {
                        return '<label class="inline-flex items-center badge badge-blue font-medium">' +
                            '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-blue_2-500"></span>' + data +
                            '</label>';
                    } else if (data == 'Completed') {
                        return '<label class="inline-flex items-center badge badge-green font-medium">' +
                            '<span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-green-500"></span>' + data +
                            '</label>';
                    } else {
                        return '';
                    }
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
                    if (!data) {
                        data = "-"
                    }
                    return '<td class="tbody-col text-center">' + data + '</td>';
                }
            },
            {
                data: 'ContractNumber',
                sortable: false,
                "render": function (data) {
                    var contractNo;
                    if (data == null) {
                        contractNo = "-";
                    }
                    else {
                        contractNo = data;
                    }
                    return '<td class="tbody-col text-center">' + contractNo + '</td>';
                }
            },
            {
                title: 'Description',
                data: 'Description',
              
                render: function (data, type, row) {
                    return '<td class="tbody-col text-center">' + data + '</td>';
                }
            },
            {
                data: 'InvoiceNumber',
                "sortable": false,
                "render": function (data, type) {
                    return '<td class="tbody-col text-center">' + data + '</td>';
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
                data: 'TotalAmount', 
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

function GetCountData(param) {
    $.ajax({
        url: "GetCountDataReport",
        method: 'POST',
        dataType: 'JSON',
        data: param,
        success: function (response) {
            const otherData = response;
            $("#all-document").text(otherData?.TotalInvoice)
            $("#need-verification").text(otherData?.TotalNeedVerification)
            $("#need-approval").text(otherData?.TotalWaitingForApproval)
            $("#need-revision").text(otherData?.TotalWaitingForRevision)
            $("#need-hardcopy").text(otherData?.TotalActionNeeded)
            $("#submit-finance").text(otherData?.TotalSubmittedToFinance)
            $("#completed").text(otherData?.TotalCompleted)
            $("#rejected").text(otherData?.TotalRejected)
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });

}

const getSelectedTabId = () => {
    return $("#filter-tab li span.active").data('status-id');
}

const onfilterDataTable = () => {
    var statusIds = $("#filter-by-status input:checkbox:checked").map(function () {
        return $(this).val();
    }).toArray();

    const dateFrom = $("#filter-by-from").val()
    const dateTo = $("#filter-by-to").val()
    const rateId = $("#rate_field-id option:selected").val()

    const filter = {
        TabStatus:getSelectedTabId(),
        statusIds,
        InvoiceDateFrom : dateFrom,
        InvoiceDateTo : dateTo,
        rateId
    }
    GenerateTable(filter);
}

const resetFilter = (type = 'vendor') => {
    $("#filter-by-status input:checkbox").map(function () {
        $(this).prop('checked', true);
        toggleDotVisibility(this)
    });

    $("#filter-by-from").val('')
    $("#filter-by-to").val('')
    $("#rate_field-id").val('').trigger('change')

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

const onDownloadReportExcelFile = () => {
    $.ajax({
        url: "DownloadErportExcelDocumentList",
        method: 'POST',
        data: {
            TabStatus: getSelectedTabId()
        },
        cache: false,
        xhrFields: {
            responseType: 'blob'
        },
        success: function (response, textStatus, request) {
            downloadBlobFile(new Blob([response], { type: request.getResponseHeader('content-type') }), `export-report-${formatDateyyyymmddhhmmss()}`);
            toggleSnackbar('snackbar-id', 'download')
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}