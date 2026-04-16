let repliacateStatus = ["Rejected By SAP", "Rejected", "Deleted"];
//faiz fernanda
let editStatus = ["Approved", "Save as Draft", "Revised"];
function LoadEmployee() {
    return $.ajax({
        url: '/EPR/GetDetailEmployePR',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            console.log(data.Data.Employee.length);
            if (data.Data.Employee.length > 0) {
                $("#txtEmployeeName").val(data.Data.Employee[0].Employee_Name);
                $("#txtEmail").val(data.Data.Employee[0].Email);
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
function LoadDataTablePR() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EPR/GetDataPR',
        data: null,
        success: function (data) {
            console.log(data);
            if (data.Error == false) {
                let x = $('#tableUser').DataTable({
                    "bPaginate": false,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bInfo": false,
                    "order": [[1, "desc"]],
                    columnDefs: [{ width: 100, targets: 0 }],
                    paging: true,
                    scrollCollapse: true,
                    searching: true,
                    data: data.Data.ListDataPR,
                    columns: [
                        {
                            title: 'Action',
                            data: null,
                            render: function (data, type, row) {
                                var html = '';
                                html += '<div  class="action-cell">';
                                html += '<div class="btn-row">';
                                html += '<button type="button" id="btnView" class="btn btn-success detail btn-detail" title="Detail"><i class="fa fa-eye"></i></button> ';
                                if (row.PrNumberSAP != null || repliacateStatus.includes(row.ApprovalStatus)) {
                                    html += '<button type="button" id="btnReplicate" class="btn btn-primary detail btn-detail" title="Replicate"><i class="fa fa-clone"></i></button>';
                                }
                                html += '</div>';
                                html += '<div class="btn-row">';
                                var status = (row.ApprovalStatus || "").trim();
                                // Update 27 01 2026: allow edit when status is Revised (incl. variants)
                                var statusLower = status.toLowerCase();
                                if ((editStatus.includes(status) || statusLower.includes("revised")) && statusLower !== "rejected by sap") {
                                    html += '<button type="button" id="btnEditSAP" class="btn btn-warning detail btn-detail" title="Modify"><i class="fa fa-pencil"></i></button> ';
                                }
                                // html += '<button type="button" id="btnEdit" class="btn btn-warning detail btn-detail"><i class="fa fa-pencil"></i></button> ' ;
                                if (editStatus.includes(row.ApprovalStatus)) {
                                    html += '<button type="button" id="btnRemove" class="btn btn-danger detail btn-detail" title="Delete"><i class="fa fa-remove"></i></button> ';
                                }
                                html += '</div>';
                                html += '</div>';
                                return html;
                            }
                        },
                        {
                            title: 'Request Number', data: 'PrNumber'

                        },
                        {
                            title: 'Requestor', data: 'RequestName'
                        },
                        {
                            title: 'Request Date', data: 'RequestDate', render: function (data, type, row) {
                                if (type === 'display' || type === 'filter') {
                                    return convertToDate(data);
                                }
                                return data;
                            }
                        },
                        {
                            title: 'Approval Status',
                            data: 'ApprovalStatus',
                            render: function (data, type, row) {
                                if (data === "Rejected By SAP") {
                                    return '<span class="clickable-reject">' + data + '</span>';
                                } else {
                                    return data;
                                }
                            }
                        },
                        {
                            title: 'Approval History',
                            data: 'PrNumber',
                            render: function (data, type, row) {
                                return '<a href="#" class="show-approval" data-prnumber="' + data + '">Show Approval</a>';
                            }
                        },
                        {
                            title: 'Request SLA',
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
                        { title: 'PR Number', data: 'PrNumberSAP' },
                        {
                            title: 'Creation Date', data: 'RequestDate', render: function (data, type, row) {
                                if (type === 'display' || type === 'filter') {
                                    return convertToDate(data);
                                }
                                return data;
                            }
                        },
                        {
                            title: 'Total Price',
                            data: 'TotalAmount',
                            render: function (data, type, row) {
                                if (type === 'display' || type === 'filter') {
                                    if (data === null || isNaN(parseFloat(data))) {
                                        return '0.00';
                                    }
                                    return parseFloat(data).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                                }
                                return data;
                            }
                        }
                    ]

                });

                $('#tableUser tbody').on('click', '.clickable-reject', function () {
                    let table = $('#tableUser').DataTable();
                    let data = table.row($(this).closest('tr')).data();
                    let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
                    if (data && data.SAPError && data.SAPError.includes('Cannot Connect to SAP')) {

                        let prNumber = data.PrNumber
                        let ObjectData = {
                            prNumber: prNumber
                        };

                        let combinedData = {
                            objectData: ObjectData
                        };

                        Swal.fire({
                            title: 'Rejected By SAP!',
                            text: data.SAPError,
                            icon: 'error',
                            showCancelButton: true,
                            confirmButtonText: 'OK',
                            confirmButtonColor: 'black',
                            cancelButtonText: 'Resend to SAP',
                            cancelButtonColor: '#3085d6',
                            allowOutsideClick: false
                        }).then((result) => {
                            if (result.dismiss === Swal.DismissReason.cancel) {
                                $.ajax({
                                    async: false,
                                    url: '/EPR/ResendPRtoSAP',
                                    type: 'POST',
                                    data: JSON.stringify(combinedData),
                                    accepts: "application/json",
                                    contentType: "application/json",
                                    success: function (response) {
                                        if (response.Code == 200) {
                                            Swal.fire({
                                                title: 'Success!',
                                                text: response.Reason,
                                                icon: 'success',
                                                confirmButtonText: 'OK',
                                                allowOutsideClick: false
                                            }).then((result) => {
                                                if (result.isConfirmed) {
                                                    window.location.href = purchaseRequestUrl;
                                                }
                                            });
                                        } else {
                                            console.log(response);
                                            let message = (response.DataAPI && response.DataAPI.messageText) ? response.DataAPI.messageText : "An error occurred!";
                                            Swal.fire('Error', message, 'error');
                                        }
                                    },
                                    error: function (error) {
                                        console.log(error);
                                        alert("There was an error while sending the request.");
                                    }
                                });
                            }
                        });
                    } else {
                        Swal.fire({
                            title: 'Rejected By SAP!',
                            text: data.SAPError,
                            icon: 'error',
                            confirmButtonText: 'OK',
                            confirmButtonColor: 'black',
                            allowOutsideClick: false
                        });
                    }
                });

                // $('#tableUser tbody').on('click', '.show-approval', function (e) {
                //     e.preventDefault();

                //     let prNumber = $(this).data('prnumber');
                //     $.ajax({
                //         type: "GET",
                //         url: '/EPR/GetPRApprovalLogList',
                //         data: { prNumber: prNumber },
                //         cache: true,
                //         success: function (data) {
                //             console.log(data.Data.GetPRApprovalLogListData);
                //             populateModal(data.Data.GetPRApprovalLogListData);
                //         },
                //         error: function (error) {
                //             console.error(error);
                //             Swal.fire({
                //                 title: 'Warning!',
                //                 text: "Service Error : " + error.responseJSON.message,
                //                 icon: 'error',
                //                 confirmButtonText: 'OK'
                //             });
                //         }
                //     });
                // });

                // function populateModal(data) {
                //     let table = $('#modalTable').DataTable({
                //         data: data,
                //         columns: [
                //             {
                //                 title: 'Hierarki',
                //                 data: 'StepApproval',
                //                 render: function (data, type, row) {
                //                     if (type === 'display' || type === 'filter') {
                //                         return 'Approval ' + data;
                //                     }
                //                     return data;
                //                 }
                //             },
                //             { title: 'Email', data: 'Email' },
                //             { title: 'Employee Name', data: 'Employee_Name', defaultContent: '-' },
                //             { title: 'Status Approval', data: 'StatusApproval', defaultContent: '-' },
                //             {
                //                 title: 'Date Approval',
                //                 data: null,
                //                 render: function (data, type, row) {
                //                     if (type === 'display' || type === 'filter') {
                //                         if (row.ApprovalDate !== null) {
                //                             return convertToDate(row.ApprovalDate);
                //                         } else if (row.RejectedDate !== null) {
                //                             return convertToDate(row.RejectedDate);
                //                         }
                //                     }
                //                     return '-';
                //                 },
                //                 defaultContent: '-'
                //             },
                //             { title: 'Rejected Note', data: 'RejectedNote', defaultContent: '-' }
                //         ],
                //         destroy: true,
                //         ordering: false
                //     });
                //     $('#myModal').modal('show');
                // }

                $('#tableUser tbody').on('click', '.show-approval', function (e) {
                    e.preventDefault();

                    let prNumber = $(this).data('prnumber');

                    // Reset ke tab 1
                    $('#myTab a[href="#tab1"]').tab('show');

                    // Destroy semua tabel dulu sebelum request
                    if ($.fn.DataTable.isDataTable('#modalTable')) {
                        $('#modalTable').DataTable().destroy();
                        $('#modalTable').empty();
                    }
                    if ($.fn.DataTable.isDataTable('#modalTableWorkflow')) {
                        $('#modalTableWorkflow').DataTable().destroy();
                        $('#modalTableWorkflow').empty();
                    }

                    let request1 = $.ajax({
                        type: "GET",
                        url: '/EPR/GetPRApprovalLogList',
                        data: { prNumber: prNumber },
                        cache: true
                    });

                    let request2 = $.ajax({
                        type: "GET",
                        url: '/EPR/GetPRWorkflowLogList',
                        data: { prNumber: prNumber },
                        cache: true
                    });

                    $.when(request1, request2)
                        .done(function (response1, response2) {
                            let approvalData = response1[0].Data.GetPRApprovalLogListData;
                            let workflowData = response2[0].Data.GetPRWorkflowLogListData; // sesuaikan key-nya

                            $('#myModal').modal('show');

                            $('#myModal').one('shown.bs.modal', function () {
                                populateModal(approvalData);
                                
                                // Adjust columns setelah modal visible
                                $('#modalTable').DataTable().columns.adjust();

                                $('#myTab a[href="#tab2"]').one('shown.bs.tab', function () {
                                    populateWorkflowModal(workflowData);
                                    $('#modalTableWorkflow').DataTable().columns.adjust();
                                });
                            });
                        })
                        .fail(function (error) {
                            console.error(error);
                            Swal.fire({
                                title: 'Warning!',
                                text: "Service Error : " + error.responseJSON.message,
                                icon: 'error',
                                confirmButtonText: 'OK'
                            });
                        });
                });

                // Tab 1 - Log Approval
                function populateModal(data) {
                    $('#modalTable').DataTable({
                        data: data,
                        columns: [
                            {
                                title: 'Hierarki',
                                data: 'StepApproval',
                                render: function (data, type, row) {
                                    if (type === 'display' || type === 'filter') {
                                        return 'Approval ' + data;
                                    }
                                    return data;
                                }
                            },
                            { title: 'Email', data: 'Email' },
                            { title: 'Employee Name', data: 'Employee_Name', defaultContent: '-' },
                            { title: 'Status Approval', data: 'StatusApproval', defaultContent: '-' },
                            {
                                title: 'Date Approval',
                                data: null,
                                render: function (data, type, row) {
                                    if (type === 'display' || type === 'filter') {
                                        if (row.ApprovalDate !== null) {
                                            return convertToDate(row.ApprovalDate);
                                        } else if (row.RejectedDate !== null) {
                                            return convertToDate(row.RejectedDate);
                                        }
                                    }
                                    return '-';
                                },
                                defaultContent: '-'
                            },
                            { title: 'Rejected Note', data: 'RejectedNote', defaultContent: '-' }
                        ],
                        destroy: true,
                        ordering: false
                    });
                }

                // Tab 2 - History Workflow
                function populateWorkflowModal(data) {
                    $('#modalTableWorkflow').DataTable({
                        data: data,
                        columns: [
                            {
                                title: "No",
                                data: null,
                                render: function (data, type, row, meta) {
                                    return meta.row + 1;
                                }
                            },
                            { title: "Full Name",   data: "FullName"          },
                            { title: "Position",    data: "PositionName"       },
                            { title: "Status",      data: "Status"             },
                            { title: "Description", data: "StatusDescription"  },
                            { title: "Note",        data: "Description"        },
                            {
                                title: "Date",
                                data: "UpdatedDate",
                                render: function (data) {
                                    if (!data) return '-';
                                    return moment(data).format('DD MMM YYYY HH:mm');
                                }
                            }
                        ],
                        destroy: true,
                        ordering: false,
                        responsive: true,
                        language: {
                            emptyTable: "No workflow history available"
                        }
                    });
                }

                $('#tableUser tbody').on('click', '#btnRemove', function () {
                    let Data = x.row($(this).parents('tr')).data();
                    if (editStatus.includes(Data.ApprovalStatus)) {
                        let RN = Data.PrNumber;
                        RemovePR(RN);
                    }
                    else {
                        Swal.fire({
                            title: 'Warning!',
                            text: "Data cannot be delete",
                            icon: 'warning',
                            confirmButtonText: 'OK'
                        })
                    }

                });
                $('#tableUser tbody').on('click', '#btnEdit', function () {
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus == "Waiting For Approval" || Data.ApprovalStatus == "Approved" || Data.ApprovalStatus == "Rejected By SAP" || Data.ApprovalStatus == "Rejected") {
                        Swal.fire({
                            title: 'Warning!',
                            text: "Data cannot be edit",
                            icon: 'warning',
                            confirmButtonText: 'OK'
                        })
                    }
                    else {
                        //console.log("/EPR/PRRequestDetailForm?&PrNumber=" + Data.PrNumber + "&Id=" + Data.Id);
                        open("/EPR/PurchaseRequestEditForm/" + Data.PrNumber, "_Self");
                    }
                });

                $('#tableUser tbody').on('click', '#btnEditSAP', function () {
                    let Data = x.row($(this).parents('tr')).data();
                    var status = (Data.ApprovalStatus || "").trim();
                    var statusLower = status.toLowerCase();
                    if ((!editStatus.includes(status) && !statusLower.includes("revised")) || statusLower === "rejected by sap") {
                        Swal.fire({
                            title: 'Warning!',
                            text: "Data cannot be modify",
                            icon: 'warning',
                            confirmButtonText: 'OK'
                        })
                    }
                    else {
                        if (statusLower === "approved") {
                            open("/EPR/PurchaseRequestEditFormSAP/" + Data.PrNumber, "_Self");
                        } else if (statusLower === "save as draft") {
                            open("/EPR/PurchaseRequestEditDraftForm/" + Data.PrNumber, "_Self");
                        } else if (statusLower === "revised") {
                            open("/EPR/PurchaseRequestEditRevised/" + Data.PrNumber, "_Self");
                        }
                    }
                });

                $('#tableUser tbody').on('click', '#btnView', function () {
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus == "Save As Draft") {
                        Swal.fire({
                            title: 'Warning!',
                            text: "Data cannot be view",
                            icon: 'warning',
                            confirmButtonText: 'OK'
                        })
                    }
                    else {
                        //console.log("/EPR/PRRequestDetailForm?&PrNumber=" + Data.PrNumber + "&Id=" + Data.Id);
                        open("/EPR/PurchaseRequestViewForm/" + Data.PrNumber, "_Self");
                    }

                });

                $('#tableUser tbody').on('click', '#btnReplicate', function () {
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus == "Save As Draft") {
                        Swal.fire({
                            title: 'Warning!',
                            text: "Data cannot be view",
                            icon: 'warning',
                            confirmButtonText: 'OK'
                        })
                    }
                    else {
                        //console.log("/EPR/PRRequestDetailForm?&PrNumber=" + Data.PrNumber + "&Id=" + Data.Id);
                        open("/EPR/ReplicatePurchaseRequestForm/" + Data.PrNumber, "_Self");
                    }

                });

            }
            else {
                Swal.fire({
                    title: 'Email Not Registered',
                    text: 'Email has not been registered on the application, please contact Administration SCIS!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });
                // alert("Service Error " + data.Data.Message);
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
function RemovePR(PrNumber) {

    Swal.fire({
        title: 'Do you want to delete this request?',
        text: "This action can't be revert!",
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Yes',
        confirmButtonColor: '#00a65a',
        cancelButtonText: 'No',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {

            $.ajax({
                async: false,
                type: "GET",
                url: '/EPR/SoftDeletePRRequest?&PrNumber=' + PrNumber,
                data: null,

                success: function (data) {
                    if (data.Data.Error == false) {
                        Swal.fire({
                            title: 'Deletion Requested!',
                            text: "Request with PR Number " + PrNumber + " success to request delete",
                            icon: 'success',
                            confirmButtonText: 'OK'
                        }).then((result) => {
                            if (result.isConfirmed) {
                                location.reload();
                            }
                        });
                    }
                    else {
                        Swal.fire({
                            title: 'Error!',
                            text: "Service Error " + data.Data.Message,
                            icon: 'error',
                            confirmButtonText: 'OK'
                        })
                    }
                },
                error: function (data) {
                    Swal.fire({
                        title: 'Error!',
                        text: "Service Error",
                        icon: 'error',
                        confirmButtonText: 'OK'
                    });
                }
            });

        }
    });

}
function LoadDataTableByPrNumber(prNumber) {
    console.log("Pr Number : " + prNumber);
    $.ajax({
        async: false,
        type: "GET",
        url: '/EPR/GetDataByPrNumber?&PrNumber=' + prNumber,
        data: null,

        success: function (data) {
            console.log(data.Data.ListDataPR[0]);
            var val = data.Data.ListDataPR[0];
            //LoadDataItemById(val.Id);
            if (data.Data.Error == false) {
                LoadDataItemById(val.Id, val.RequestName)
                $('#RequestNumber').val(val.PrNumber);
                $('#txtSNEmployee').val(val.SNEmployee);
                $('#txtEmployeeName').val(val.SNEmployee);
                $('#txtEmail').val(val.Email);
                $('#txtDepartemen').val(val.DepartementBranch);
                $('#txtRequestDate').val(val.RequestDate);
                $('#DeliveryAddress').val(val.DeliveryAddress);
                $('#TotalLine').val(val.TotalLine);
                $('#CustomerDataActivity').val(val.CustomerDataActivity);
                $('#IFRS16ContractNumber').val(val.IFRS16ContractNumber);
                $('#PRDescription').val(val.PRDescription);
                $('#PRPurpose').val(val.PRPurpose);
                $('#txtBusinessArea').val(val.BusinessArea);
                $('#NoteForInternal').val(val.NoteForInternal);
                $('#NoteForVendor').val(val.NoteForVendor);
                $('#StorageLocation[name="StorageLocation"]').val(val.StorageLocation).trigger('change');
                $('#dpPRType[name="PRType"]').val(val.PrType).trigger('change');
                $('#dpPlantID[name="PlantID"]').val(val.PlantID).trigger('change');
            }
            else {
                Swal.fire({
                    title: 'Error!',
                    text: "Service Error " + data.Data.Message,
                    icon: 'error',
                    confirmButtonText: 'OK'
                });
                // alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            Swal.fire({
                title: 'Error!',
                text: "Service Error : " + e.responseJSON.message,
                icon: 'error',
                confirmButtonText: 'OK'
            });
            // alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadDataItemById(Id, requstName) {
    console.log(Id);
    $.ajax({
        async: false,
        type: "GET",
        url: '/EPR/GetDataItemById?&Id=' + Id,
        data: null,

        success: function (data) {
            console.log(data.Data.ListDataItemPR);
            if (data.Data.Error == false) {
                $.each(data.Data.ListDataItemPR, function (k, modalData) {
                    console.log(modalData);
                    var newRow = '<tr class="itemRow_' + k + ' itemRowDataSAP">' +
                        `<td style="text-align: center; width: 130px; ">
                            <div class="btn-group">
                                #
                                
                            </div>
                        </td>` +
                        '<td>' + modalData.ServiceNumber + '</td>' +
                        '<td>' + requstName + '</td>' +
                        '<td>' + modalData.DescriptionItem + '</td>' +
                        '<td>' + modalData.MaterialGroup + '</td>' +
                        '<td>' + modalData.Quantity + '</td>' +
                        '<td>' + modalData.UnitPrice + '</td>' +
                        '<td>' + modalData.TotalPrice + '</td>' +
                        '<td>' + modalData.Currency + '</td>' +
                        '<td>' + modalData.ValuationClass + '</td>';
                    newRow += `</tr>`;
                    $('#tableUser tbody').append(newRow);
                });
            }
            else {
                Swal.fire({
                    title: 'Error!',
                    text: "Service Error " + data.Data.Message,
                    icon: 'error',
                    confirmButtonText: 'OK'
                });
                // alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            Swal.fire({
                title: 'Error!',
                text: "Service Error : " + e.responseJSON.message,
                icon: 'error',
                confirmButtonText: 'OK'
            });
            // alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

