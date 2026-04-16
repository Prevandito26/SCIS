$tablePo = $('#table-po');
var baseUrl = location.origin;
function showLoading() {
    $("#loadingModal").modal({ backdrop: 'static', keyboard: false });
    $("#loadingModal").modal("show");
}

function closeLoading() {
    $("#loadingModal").modal("hide");
}

$(document).ready(function () {
    $('.select2').select2();
    InitSelect2StatusPO();
    InitSelect2Supplier();
    InitSelect2UserPIC();
    InitDateRangePODate();
    InitDateRangedeliveryDate();
    InitDateRangePrDateRelease()
    InitSelectSort();
    //InitSelect2PO();
    InitSelect2InvoiceNo();
    InitSelect2MasterVendor();
    //InitSelect2PRNumber();
    InitSelect2MasterPurchasingDoc();
    InitSelect2MasterPurchasingDocCategory();
    //InitSelect2MasterPurchasingDocType();
    InitSelect2MasterArea();
    InitSelect2MasterBussinessArea();
    InitSelect2Branch();
    InitSelect2MasterPerformanceVendor();
    InitSelect2MasterInvoiceNoByVendor();
    InitSelect2MasterWbsElemnt();
    InitSelect2MasterTrackingNo();
    InitSelect2AccountAssignmentElement();
    InitSelect2PaymentMilestoneElement();
    InitSelect2PaymentMilestoneStatusElement();
    InitSelect2POCreator();
    $tablePo.bootstrapTable({
        url: '/Post/GetListReportSla',
        toolbar: '.toolbar',
        queryParams: function (p) {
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

            var listUserPIC = $("#select2UserPIC").select2('data').map(function (result) {
                return result['id'];
            });

            //var listInvoiceNoByVendor = $("#select2InvoiceNoByVendor").select2('data').map(function (result) {
            //    return result['id'];
            //});

            //var listWbsElement = $("#select2WbsElement").select2('data').map(function (result) {
            //    return result['id'];
            //});

            var listTrackingNo = $("#select2TrackingNo").select2('data').map(function (result) {
                return result['id'];
            });

            var listPOCreator = $("#select2pocreator").select2('data').map(function (result) {
                return result['id'];
            });
            var listBussinessArea = listBussinessArea.join() ?? "";
            var list2PaymentMilestone = $("#select2PaymentMilestone").select2('data').map(function (result) {
                return result['id'];
            });
            var param = {
                "statusPO": $("#select2StatusPO option:selected").val() ?? "",
                "startDeliveryDate": deliveryDateStart ?? "",
                "endDeliveryDate": deliveryDateEnd ?? "",
                "branch": listBranch.join() ?? "",
                "supplier": listSupplier.join() ?? "",
                "userPIC": listUserPIC.join() ?? "",
                "pono": $("#select2PO").val() ?? "",
                "invoiceno": $("#select2Invoice option:selected").val() ?? "",
                "startPODate": poDateStart ?? "",
                "endPODate": poDateEnd ?? "",
                "limit": p.limit,
                "offset": p.offset,
                "search": p.search,
                "sort": $("#sortBy").val(),
                "order": $("#orderBy").val(),
                "startPrDateRelease": PrDateReleaseStart ?? "",
                "endPrDateRelease": PrDateReleaseEnd ?? "",
                "prNumber": $("#select2PrNumber").val() ?? "",
                "poDocType": listDocType.join() ?? "",
                "poDocTypeCategory": listDocTypeCategory.join() ?? "",
                "bussinessArea": listBussinessArea,
                "performanceVendor": list2PerformanceVendor.join() ?? "",
                "area": listBussinessArea == "" ? $("#select2Area").val() : "",
                "invoiceNoByVendor": $("#select2InvoiceNoByVendor option:selected").val() ?? "",
                "wbsElement": $("#select2WbsElement option:selected").val() ?? "",
                "trackingNo": listTrackingNo.join() ?? "",
                "pocreator": listPOCreator.join() ?? "",
                "accountAssignment": $("#select2AccountAssignment").val() ?? "",
                "milestoneId": list2PaymentMilestone.join() ?? "",
                "milestoneStatus": $("#select2PaymentMilestoneStatus").val() ?? ""
            };

            return param;
        },
        pageSize: 10,
        pageList: [10, 25, 50, 100],
        cache: false,
        pagination: true,
        sidePagination: 'server',
        smartDisplay: false,
        trimOnSearch: false,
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
                title: 'PR Date Approval',
                field: 'PrDateApproval',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                //formatter: dateFormatter,
            },
            {
                title: 'PR Number',
                field: 'PR_Number',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'PR line item',
                field: 'PR_lineitem',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'

            },
            {
                title: 'PR Date',
                field: 'PR_Date',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                //formatter: dateFormatter,
            },
            {
                title: 'PR Creator',
                field: 'PR_Creator',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',

            },
            {
                title: 'Ordering By',
                field: 'OrderingBy',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '300',

            },
            {
                title: 'PO Creator',
                field: 'POCreator',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',

            },
            {
                title: 'Request Date',
                field: 'RequestDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
                formatter: dateFormatter,
            },
            {
                title: 'PO No',
                field: 'PO_Number',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'

            },
            {
                title: 'PO Type',
                field: 'PoTypeDesc',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'

            },
            {
                title: 'Tracking No',
                field: 'TrackingNo',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'

            },
            {
                title: 'PO Date',
                field: 'PO_Date',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: dateFormatter,
            },
            {
                title: 'Vendor',
                field: 'VendorName',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '350'
            },
            {
                title: 'PO Line Item',
                field: 'PO_lineitem',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Item Desc',
                field: 'ItemDescription',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '350'
            },
            {
                title: 'Line Item Amount',
                field: 'LineItemAmount',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'

            },
            {
                title: 'Qty PO',
                field: 'QtyPO',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'

            },
            {
                title: 'Qty Done',
                field: 'QtyDone',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'

            },
            {
                title: 'Qty Outstanding',
                field: 'QtyOutstanding',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Deletion Indicator',
                field: 'DeletionIndicator',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'Promise Date',
                field: 'PromiseDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
                formatter: dateFormatter,
            },
            {
                title: 'PO Confirm Date',
                field: 'PO_ConfirmDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: dateFormatter,
            },
            {
                title: 'Plant',
                field: 'Plant',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '350'
            },
            {
                title: 'ETD',
                field: 'ETD',
                halign: 'center',
                class: 'text-nowrap',
                align: 'right',
                width: '150px',
                formatter: dateFormatter,
            },
            {
                title: 'ATD',
                field: 'ATD',
                halign: 'center',
                class: 'text-nowrap',
                align: 'right',
                width: '150px',
                formatter: dateFormatter,
            },
            {
                title: 'ETA',
                field: 'ETA',
                halign: 'center',
                class: 'text-nowrap',
                align: 'right',
                width: '150px',
                formatter: dateFormatter,
            },
            {
                title: 'ATA',
                field: 'ATA',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '300',
                formatter: dateFormatter,
            },
            {
                title: 'PO Status',
                field: 'PO_Status',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
            },
            //{
            //    title: 'PO Last Status',
            //    field: 'PO_Status',
            //    halign: 'center',
            //    class: 'text-nowrap',
            //    align: 'center',
            //    width: '110',
            //},
            {
                title: 'Delivery Aging',
                field: 'SLA',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
            },
            {
                title: 'Delivery Performance Vendor',
                field: 'PerformanceVendor',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'Currency',
                field: 'PoAmountCurrency',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
            },
            {
                title: 'PO Amount',
                field: 'PoAmount',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
                formatter: currencyFormatter,
            },
            {
                title: 'Amount Penalty',
                field: 'AmountPenalty',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
                formatter: currencyFormatter,
            },
            //{
            //    title: 'Aging',
            //    field: 'Aging',
            //    halign: 'center',
            //    class: 'text-nowrap',
            //    align: 'center',
            //    width: '110',

            //},           
            {
                title: 'GR/SA Number',
                field: 'SA_Number',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',

            },
            {
                title: 'GR/SA Posting Date',
                field: 'SA_PostingDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
                //formatter: dateFormatter,
            },
            {
                title: 'GR/SA Document Date',
                field: 'SA_DocumentDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
                //formatter: dateFormatter,
            },
            {
                title: 'GR/SA Amount',
                field: 'SA_Amount',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
                formatter: currencyFormatter,

            },
            {
                title: 'WBS Element',
                field: 'WbsElement',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
            },
            {
                title: 'Invoice Upload Date (Vendor)',
                field: 'InvoiceUploadDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
                formatter: dateFormatter,
            },
            {
                title: 'Invoice Posting No',
                field: 'Invoice_Number',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
            },
            {
                title: 'Invoice Nomor By Vendor',
                field: 'InvoiceNoVendor',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
            },
            {
                title: 'Invoice Approval Date',
                field: 'InvoiceApprovalDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
            },
            {
                title: 'Invoice Posting Date',
                field: 'Invoice_PostingDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
                //formatter: dateFormatter,
            },
            {
                title: 'Invoice Date',
                field: 'Invoice_Date',
                halign: 'center',
                class: 'text-nowrap',
                align: 'left',
                width: '110',
                //formatter: dateFormatter,
            },
            {
                title: 'Invoice Clearing No',
                field: 'InvoiceClearingNo',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'Invoice Clearing Date',
                field: 'InvoiceClearingDate',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
                formatter: dateFormatter,
            },
            {
                title: 'SLA Purchasing',
                field: 'SlaPurchasing',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA Confirmation',
                field: 'SlaConfirmation',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA Processing',
                field: 'SlaProcessing',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA Delivering',
                field: 'SlaDelivering',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA Bast',
                field: 'SlaBast',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA GR',
                field: 'SlaGR',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA Invoice Submit',
                field: 'SlaInvoiceSubmit',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA Invoice Posted',
                field: 'SlaInvoicePosted',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            },
            {
                title: 'SLA Invoice Paid',
                field: 'SlaInvoicePaid',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '110',
            }
        ]
    });
})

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
function InitSelect2AccountAssignmentElement() {
    //var datas = ['Q', 'P', 'A', 'F', 'K'];

    var datas = [
        {
            id: "Q",
            text: "Proj. make-to-order"
        },
        {
            id: "P",
            text: "Project"
        },
        {
            id: "A",
            text: "Asset"
        },
        {
            id: "F",
            text: "Oder"
        },
        {
            id: "K",
            text: "Cost Center"
        }
    ];

    $('#select2AccountAssignment').select2({
        placeholder: "Choose Account Assignment ...",
        allowClear: true,
        id: "id",
        data: datas
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2PaymentMilestoneElement() {
    var datas = [
        {
            id: 2,
            text: "Full Payment"
        },
        {
            id: 3,
            text: "Down Payment"
        },
        {
            id: 5,
            text: "Approval Drawing"
        },
        {
            id: 6,
            text: "Material Ready to Ship"
        },
        {
            id: 7,
            text: "Material Ready on Site"
        },
        {
            id: 8,
            text: "Monthly Progress"
        },
        {
            id: 9,
            text: "F.A.T (Factory Acceptance Test)"
        },
        {
            id: 10,
            text: "Installation/Commissioning/S.A.T"
        },
        {
            id: 11,
            text: "Retention"
        }
    ];

    $('#select2PaymentMilestone').select2({
        placeholder: "Choose Payment Milestone ...",
        allowClear: true,
        id: "id",
        data: datas
    }).on("select2:select", function (obj) {
        return;
    });
}

function InitSelect2PaymentMilestoneStatusElement() {
    var datas = [
        {
            id: 1,
            text: "Oustanding"
        },
        {
            id: 2,
            text: "Created"
        },
        {
            id: 3,
            text: "Bast"
        },
        {
            id: 4,
            text: 'Invoice'
        }
    ];

    $('#select2PaymentMilestoneStatus').select2({
        placeholder: "Choose Payment Milestone Status ...",
        allowClear: true,
        data: datas
    }).on("select2:select", function (obj) {
        return;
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

function InitSelect2POCreator() {
    $('#select2pocreator').select2({
        placeholder: "POCreator",
        id: "id",
        ajax: {
            url: '/Post/GetSelectPOCreator',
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

function InitSelect2StatusPO() {
    //var StatusPO = ["On Schedule"
    //    , "Risk Delay"
    //    , "Delay"
    //    , "POD"
    //    , "In Transit"
    //    , "BAST"
    //    , "On Progress"
    //    , "Complete"
    //]
    var StatusPO = [
        "CONFIRMATION"
        , "PO PROCESSING"
        , "Delivery"
        , "BAST/COP"
        , "GR/SA"
        , "Invoice Submited"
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



function RefreshTableAdvanceSearch() {
    $tablePo.bootstrapTable("refresh");
    //$('#table-po').bootstrapTable('destroy');
    //InitTableReport();
}

function DownloadAdvanceSearch(e) {
    
    var poDate = $(".poDate").val();
    var deliveryDate = $(".deliveryDate").val();
    var PrDateRelease = $(".prDateRelease").val();
    var poDateStart = "", poDateEnd = "", deliveryDateStart = "", deliveryDateEnd = "", PrDateReleaseStart = "", PrDateReleaseEnd = "";

    if (poDate != "") {
        poDateStart = dateFormatter($(".poDate").data("daterangepicker").startDate._d);
        poDateEnd = dateFormatter($(".poDate").data("daterangepicker").endDate._d);
        //poDateStart = $(".poDate").data("daterangepicker").startDate._d;
        //poDateEnd = $(".poDate").data("daterangepicker").endDate._d;
    }

    if (deliveryDate != "") {
        deliveryDateStart = dateFormatter($(".deliveryDate").data("daterangepicker").startDate._d);
        deliveryDateEnd = dateFormatter($(".deliveryDate").data("daterangepicker").endDate._d);
        //deliveryDateStart = $(".deliveryDate").data("daterangepicker").startDate._d;
        //deliveryDateEnd = $(".deliveryDate").data("daterangepicker").endDate._d;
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

    var listUserPIC = $("#select2UserPIC").select2('data').map(function (result) {
        return result['id'];
    });

    var listPOCreator = $("#select2pocreator").select2('data').map(function (result) {
        return result['id'];
    });
    var listTrackingNo = $("#select2TrackingNo").select2('data').map(function (result) {
        return result['id'];
    });

    var listBussinessArea = listBussinessArea.join() ?? "";
    var list2PaymentMilestone = $("#select2PaymentMilestone").select2('data').map(function (result) {
        return result['id'];
    });
    showLoading();
    var param = {
        "statusPO": $("#select2StatusPO option:selected").val() ?? "",
        "startDeliveryDate": deliveryDateStart ?? "",
        "endDeliveryDate": deliveryDateEnd ?? "",
        "branch": listBranch.join() ?? "",
        "supplier": listSupplier.join() ?? "",
        "userPIC": listUserPIC.join() ?? "",
        "startPODate": poDateStart ?? "",
        "endPODate": poDateEnd ?? "",
        "pono": $("#select2PO").val() ?? "",
        "invoiceno": $("#select2Invoice option:selected").val() ?? "",
        "startPrDateRelease": PrDateReleaseStart ?? "",
        "endPrDateRelease": PrDateReleaseEnd ?? "",
        "prNumber": $("#select2PrNumber").val() ?? "",
        "poDocType": listDocType.join() ?? "",
        "poDocTypeCategory": listDocTypeCategory.join() ?? "",
        "bussinessArea": listBussinessArea,
        "performanceVendor": list2PerformanceVendor.join() ?? "",
        "area": listBussinessArea == "" ? $("#select2Area").val() : "",
        "invoiceNoByVendor": $("#select2InvoiceNoByVendor option:selected").val() ?? "",
        "wbsElement": $("#select2WbsElement option:selected").val() ?? "",
        "trackingNo": listTrackingNo.join() ?? "",
        "accountAssignment": $("#select2AccountAssignment").val() ?? "",
        "milestoneId": list2PaymentMilestone.join() ?? "",
        "milestoneStatus": $("#select2PaymentMilestoneStatus").val() ?? "",
        "pocreator": listPOCreator.join() ?? ""
    };

    $.ajax({
        cache: false,
        //async: false,
        url: 'DownloadReportExcelSLA',
        method: 'GET',
        data: param,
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

function InitSelectSort() {
    $.get(baseUrl + "/Post/GetParamByGroup?groupName=SortingReport", function (data) {
        if (data.status === "SUCCESS") {
            var options = "";
            jQuery.each(data.result, function (index, element) {
                options += "<option value='" + element.Value + "' " + ((element.Sort === 1) ? "selected" : "") + ">" + element.Name + "</option>";
            })

            $("#sortBy").append(options);
        }
    })
}

