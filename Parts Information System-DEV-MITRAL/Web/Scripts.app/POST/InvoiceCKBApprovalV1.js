var username = $('#userName').val();
var userid = $('#userId').val();

$(document).ready(function () {
    InitSelect2Destination();
    InitSelect2ServiceType();
    InitSelect2Status();
    InitSelect2Dano();
    InitTableInvCKBApproval();
});

function InitTableInvCKBApproval() {

    $('#table-ckb').bootstrapTable({
        detailView: false,
        url: '/Post/GetDataInvoiceCKBApproval',
        method: 'post',
        contentType: 'application/x-www-form-urlencoded',
        queryParams: function (p) {

            var param = {
                "Destination": $("#select2Destination option:selected").val() ?? "",
                "ServiceType": $("#select2ServiceType option:selected").val() ?? "",
                "Status": $("#select2Status option:selected").val() ?? "",
                "DANo": $("#select2Dano option:selected").val() ?? "",
                "ApprovalDateFrom": $("#approvalFrom").val() ?? "",
                "ApprovalDateTo": $("#approvalTo").val() ?? "",
                "PodDateFrom": $("#podFrom").val() ?? "",
                "PodDateTo": $("#podTo").val() ?? "",
                "Username": username,
                "UserId": userid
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
                title: '<input type="checkbox" id="select-all">',
                checkbox: true,
                align: 'center',
                valign: 'middle',
                formatter: function (value, row, index) {
                    // Kondisi untuk menonaktifkan atau menyembunyikan checkbox
                    if (row.StatusApproval === "Approved" || row.StatusApproval === "Rejected" || row.StatusApproval === "Fully Approved") {
                        return {
                            disabled: true
                        };
                    }

                    return {
                        disabled: false
                    };
                }
            },
            {
                // title: 'Action',
                title: `<div style="text-align: center;">Action</div>`,
                align: 'left',
                class: 'text-nowrap',
                width: '100',
                formatter: function (value, row, index) {

                    if (row.StepApproval === "0") {
                        return `
                                <button class="btn btn-primary btn-sm" onclick="showRow(${row.IdApproval})">
                                    <i class="fas fa-eye"></i>
                                </button>
                                <button class="btn btn-warning btn-sm" onclick="editRow(${row.IdApproval})">
                                    <i class="fas fa-edit"></i>
                                </button>
                            `;
                    } else {
                        return `
                                <button class="btn btn-primary btn-sm" onclick="showRow(${row.IdApproval})">
                                    <i class="fas fa-eye"></i>
                                </button>
                            `;
                    }
                }
            },
            {
                title: 'Shipment Number',
                field: 'ShipmentNumber',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Origin',
                field: 'Origin',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Destination',
                field: 'Destination',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Service Type',
                field: 'ServiceType',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Item Description',
                field: 'ItemDescription',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Chargeable Weight',
                field: 'ChargeableWeight',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'PR Number',
                field: 'PRNumber',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Cost Center',
                field: 'CostCenter',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'GL Account',
                field: 'GLAcc',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            },
            {
                title: 'Status',
                field: 'StatusApproval',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350'
            }
        ]
    });
}

function showRow(id) {
    // Bentuk URL menuju controller dan action yang diinginkan
    const url = `/Post/InvoiceCKBApprovalDetail?id=${id}&code=approval`;

    // Alihkan ke URL tersebut
    window.location.href = url;
}

function editRow(id) {
    const url = `/Post/InvoiceCKBApprovalEdit?id=${id}`;

    // Alihkan ke URL tersebut
    window.location.href = url;
}

$(document).on('change', '#select-all', function () {
    const isChecked = $(this).is(':checked');
    $('#table-ckb').bootstrapTable('checkAll', isChecked);
});

function validateDateFilter(dateFrom, dateTo) {
    if (!dateFrom && !dateTo) {
        return 1;
    }

    if (dateFrom && !dateTo) {
        return 2;
    }

    if (dateFrom && dateTo) {
        return 1;
    }
}

function SearchInv() {
    var approvalFrom = $("#approvalFrom").val();
    var approvalTo = $("#approvalTo").val();

    var podFrom = $("#podFrom").val();
    var podTo = $("#podTo").val();

    var validateDateApproval = validateDateFilter(approvalFrom, approvalTo);
    var validateDatePod = validateDateFilter(podFrom, podTo);

    if (validateDateApproval === 1 && validateDatePod == 1) {
        $('#table-ckb').bootstrapTable("refresh");
    } else {
        swal({
            title: "Error",
            text: "If Pod/Approval Date From is filled, Pod/Approval Date To must also be filled.",
            type: "error",
            showCancelButton: true,
            focusConfirm: false,
            confirmButtonColor: "#00c0ef",
            confirmButtonText: "OK",
            //cancelButtonText: "No",
            showCloseButton: false

        }, function (isConfirm) {
            if (isConfirm) {
                return;
            }
        })
    }
}

function InitSelect2Destination() {
    $('#select2Destination').select2({
        allowClear: true,
        placeholder: "Destination",
        id: "id",
        ajax: {
            url: '/Post/GetSelectDestinationCkb',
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

    //$("#select2DeliveryPoint + span").addClass("border border-warning");
}

function InitSelect2ServiceType() {
    $('#select2ServiceType').select2({
        allowClear: true,
        placeholder: "Service Type",
        id: "id",
        ajax: {
            url: '/Post/GetSelectServiceTypeCkb',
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

    //$("#select2ServiceType + span").addClass("border border-warning");
}

function InitSelect2Dano() {
    $('#select2Dano').select2({
        allowClear: true,
        placeholder: "DA Number",
        id: "id",
        ajax: {
            url: '/Post/GetSelectDANoCkb',
            data: function (params) {
                var query = {
                    search: params.term,
                    user: username,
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

    //$("#select2ServiceType + span").addClass("border border-warning");
}

function InitSelect2Status() {

    var datas = ['Waiting Approval', 'Approved', 'Fully Approved', 'Rejected'];

    $('#select2Status').select2({
        placeholder: "Status",
        allowClear: true,
        data: datas,
    }).on("select2:select", function (obj) {
        return;
    });

    //$("#select2AccountAssignment + span").addClass("border border-warning");
}

function RejectInv() {
    var selectedData = $('#table-ckb').bootstrapTable('getSelections');

    if (selectedData.length < 1) {
        swal({
            title: "Error",
            text: "You have to check at least 1 row on the grid!",
            type: "error",
            /*showCancelButton: true,*/
            focusConfirm: false,
            confirmButtonColor: "#00c0ef",
            confirmButtonText: "OK",
            //cancelButtonText: "No",
            showCloseButton: false

        }, function (isConfirm) {
            if (isConfirm) {
                return;
            }
        })

        return;
    }

    swal({
        title: "Invoice Rejection",
        text: "<div class='row justify-content-center mb-3'><h3>Are you sure want to reject this request?</h3></div><textarea class='form-control border border-warning' id='text-reject' placeholder='Notes'></textarea>",
        html: true,
        showCancelButton: true,
        closeOnConfirm: false,
        animation: "slide-from-top",
        inputPlaceholder: "Write something",
        confirmButtonColor: '#d9534f'
    }, function (inputValue) {
        if (inputValue === false) return false;

        if ($("#text-reject").val() === "" || $("#text-reject").val() === null) {
            swal.showInputError("You need to write something!");
            return false;
        }

        var requestData = {
            model: selectedData,
            notes: $("#text-reject").val(),
            type: 'Rejected'
        };

        $.ajax({
            url: '/Post/SubmitInvoiceCKBApproval',
            type: 'POST',
            contentType: 'application/json',
            dataType: 'json',
            data: JSON.stringify(requestData),
            success: function (data) {
                swal({
                    title: "Success",
                    text: "Data has been rejected!",
                    type: "success",
                    focusConfirm: false,
                    confirmButtonColor: "#00c0ef",
                    confirmButtonText: "OK",
                    //cancelButtonText: "No",
                    //showCloseButton: false
                }, function (isConfirm) {
                    if (isConfirm) {
                        window.location.reload();
                    }
                })
            },
            error: function (error) {
                console.error('Error fetching data:', error);
            }
        });

        return;
    });
}

function ApproveInv() {

    var selectedData = $('#table-ckb').bootstrapTable('getSelections');

    var isValid = true;
    

    if (selectedData.length < 1) {
        swal({
            title: "Error",
            text: "You have to check at least 1 row on the grid!",
            type: "error",
            //showCancelButton: true,
            focusConfirm: false,
            confirmButtonColor: "#00c0ef",
            confirmButtonText: "OK",
            //cancelButtonText: "No",
            showCloseButton: false

        }, function (isConfirm) {
            if (isConfirm) {
                return;
            }
        })

        return;
    }

    selectedData.forEach(function (row) {
        

        if (row.StepApproval === '0') {
            console.log('masuk if');
            console.log(row.CostCenter);
            console.log(row.StepApproval);

            if (!row.CostCenter || row.CostCenter.trim() === '') {
                swal("Error", "Please fill Cost Center!", "error");
                isValid = false;
                return;
            }

            //if (row.CostCenter === '') {
            //    swal("Error", "Please fill Cost Center!", "error");
            //    return;
            //}

        }
    });

    if (isValid) {
        swal({
            title: "Are you sure?",
            text: "Do you want to approve?",
            type: "info",
            showCancelButton: true,
            focusConfirm: false,
            confirmButtonColor: "#00c0ef",
            confirmButtonText: "Yes",
            cancelButtonText: "No",
            showCloseButton: true

        }, function (isConfirm) {


            if (isConfirm) {
                var requestData = {
                    model: selectedData,
                    notes: '',
                    type: 'Approved'
                };

                $.ajax({
                    url: '/Post/SubmitInvoiceCKBApproval',
                    type: 'POST',
                    contentType: 'application/json',
                    dataType: 'json',
                    data: JSON.stringify(requestData),
                    success: function (data) {
                        SwalSuccessApprove();
                        //swal("Success", "Data has been approved!", "success");
                    },
                    error: function (error) {
                        console.error('Error fetching data:', error);
                    }
                });
            }
        })
    }
}


function SwalSuccessApprove() {
    swal({
        title: "Success",
        text: "Data has been approved!",
        type: "success",
        focusConfirm: false,
        confirmButtonColor: "#00c0ef",
        confirmButtonText: "OK",
        //cancelButtonText: "No",
        //showCloseButton: false
    }, function (isConfirmOk) {
        if (isConfirmOk) {
            window.location.reload();
        }
    })
}

function DownloadExcelInvoiceApproval() {

    var param = {
        "Destination": $("#select2Destination option:selected").val() ?? "",
        "ServiceType": $("#select2ServiceType option:selected").val() ?? "",
        "Status": $("#select2Status option:selected").val() ?? "",
        "DANo": $("#select2Dano option:selected").val() ?? "",
        "ApprovalDateFrom": $("#approvalFrom").val() ?? "",
        "ApprovalDateTo": $("#approvalTo").val() ?? "",
        "PodDateFrom": $("#podFrom").val() ?? "",
        "PodDateTo": $("#podTo").val() ?? "",
        "Username": username,
        "UserId": userid
    };

    $.ajax({
        cache: false,
        async: false,
        url: 'DownloadExcelInvoiceCKBApproval',
        method: 'GET',
        data: param,
        success: function (res) {
            url = "/POST/DownloadResultInvoiceApproval?guid=" + res
            window.open(url, '_blank');
        },
        error: function (err) {
            swalSuccess(' failed Download!');
        }
    })
}

