let prNumberChecked = [];
function LoadDataTablePR() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EPR/GetDataApprovalPR',
        data: null,
        success: function (data) {
            
            if (data.Error == false) {
                let x = $('#tableUser').DataTable({
                    "bPaginate": false,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bInfo": false,
                    paging: true,
                    scrollCollapse: true,
                    searching: true,
                    data: data.Data.ListDataPR,
                    columns: [
                        {
                            data:null
                        },
                        {
                            title: 'Action',
                            data: null,
                            render: function (data, type, row) {
                                return '<div style="text-align: center;">' + '<button type="button" id="btnView" class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button></div>';
                            }
                        },
                        {
                            title: 'Request Number', data: 'PrNumber'

                        },
                        {
                            title: 'Requestor', data: 'RequestName'
                        },
                        { title: 'Request Date', data: 'RequestDate', render: function(data, type, row) {
                            if (type === 'display' || type === 'filter') {
                                return convertToDate(data);
                            }
                            return data;
                        } },
                        { title: 'Approval Status', data: 'ApprovalStatus' },
                        {
                            title: 'Creation SLA',
                            data: null, // it's a computed column
                            render: function(data, type, row) {
                                if (type === 'display' || type === 'filter') {
                                    // If LastApprovalDate is null, return '-'
                                    if(row.LastApprovalDate === null) {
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
                        { title: 'Creation Date', data: 'RequestDate', render: function(data, type, row) {
                            if (type === 'display' || type === 'filter') {
                                return convertToDate(data);
                            }
                            return data;
                        } },
                        { 
                            title: 'Total Price',
                            data: 'TotalAmount',
                            render: function(data, type, row) {
                                if (type === 'display' || type === 'filter') {
                                    if (data === null || isNaN(parseFloat(data))) {
                                        return '0.00';
                                    }
                                    return parseFloat(data).toLocaleString('en-US', {minimumFractionDigits: 2, maximumFractionDigits: 2});
                                }
                                return data;
                            }
                        }
                    ],
                    columnDefs: [{
                        orderable: false,
                        className: 'select-checkbox',
                        targets: 0
                    }],
                    select: {
                        style: 'os',
                        selector: 'td:first-child'
                    },
                    order: [
                        [1, 'asc']
                    ]

                });

                // Add checkboxes to the first column
                x.column(0).nodes().to$().each(function (key, val) {
                    $(this).html('<input type="checkbox" class="select_approve">');
                });

                // Event listener for checkbox change
                $('#tableUser').on('click', 'input[class="select_approve"]', function () {
                    if (this.checked) {
                        var row = $(this).closest('tr');
                        var rowData = x.row(row).data();
                        console.log('Checked row data:', rowData);
                        prNumberChecked.push({
                            prNumber: rowData.PrNumber,
                            approvalStatus: rowData.ApprovalStatus
                        });
                        console.log('Checked : ', prNumberChecked);
                        if (prNumberChecked.length > 0) {
                            $("#mass_approval").show();
                        } else {
                            $("#mass_approval").hide();
                        }
                    } else {
                        var row = $(this).closest('tr');
                        var rowData = x.row(row).data();
                        console.log('Unchecked row data:', rowData);
                        const index = prNumberChecked.findIndex(x => x.prNumber == rowData.PrNumber);
                        if (index > -1) { // only splice array when item is found
                            prNumberChecked.splice(index, 1); // 2nd parameter means remove one item only
                        }
                        console.log('Checked after delete : ', prNumberChecked);
                        if (prNumberChecked.length > 0) {
                            $("#mass_approval").show();
                        } else {
                            $("#mass_approval").hide();
                        }
                    }
                });

                $('#tableUser').on("click", "th.select-checkbox", function () {
                    var checkboxes = $('#tableUser').find('input[type="checkbox"]');
                    if ($("th.select-checkbox").hasClass("selected")) {
                        
                        $("th.select-checkbox").removeClass("selected");
                        //for (var i = 0; i < x.page.info().pages; i++) {
                            
                            //x.rows.draw('page'); // Move to the page
                            checkboxes.prop('checked', false);
                        $.each(x.rows({ page: 'current' }).data(), function (key, rowData) {
                                const index = prNumberChecked.findIndex(x => x.prNumber == rowData.PrNumber);
                                if (index > -1) { // only splice array when item is found
                                    prNumberChecked.splice(index, 1); // 2nd parameter means remove one item only
                                }
                            });
                        //}
                        console.log('Checked after delete : ', prNumberChecked);
                        if (prNumberChecked.length > 0) {
                            $("#mass_approval").show();
                        } else {
                            $("#mass_approval").hide();
                        }
                    } else {
                        $("th.select-checkbox").addClass("selected");
                        //for (var i = 0; i < x.page.info().pages; i++) {
                            
                            //x.rows.draw('page'); // Move to the page
                            checkboxes.prop('checked', true);
                        $.each(x.rows({ page: 'current' }).data(), function (key, rowData) {
                                if (prNumberChecked.findIndex(x => x.prNumber == rowData.PrNumber) == -1) {
                                    prNumberChecked.push({
                                        prNumber: rowData.PrNumber,
                                        approvalStatus: rowData.ApprovalStatus
                                    });
                                }
                            });
                        //}
                        console.log('Checked : ', prNumberChecked);
                        if (prNumberChecked.length > 0) {
                            $("#mass_approval").show();
                        } else {
                            $("#mass_approval").hide();
                        }
                        //x.rows({ search: 'applied' }).select();
                    }
                });

                $('#tableUser').on('draw.dt', function () {
                    // Get current page info
                    var pageInfo = x.page.info();
                    console.log('Page changed to: ' + (pageInfo.page + 1));
                    let allChecked = true;
                    $('#tableUser').find('input[type="checkbox"]').each(function (k, v) {
                        if (v.name != "selectAll") {
                            if (!$(this).prop('checked')) {
                                allChecked = false;
                                return false; // Break the loop if any checkbox is unchecked
                            }
                        }
                    });

                    if (allChecked) {
                        console.log('All checkboxes are checked!');
                        $("th.select-checkbox").addClass("selected");
                        $("#selectAll").prop('checked', true);
                    } else {
                        console.log('Not all checkboxes are checked.');
                        $("th.select-checkbox").removeClass("selected");
                        $("#selectAll").prop('checked', false);
                    }
                    // Perform actions on page change
                    // For example, fetch new data, update UI, etc.
                });

                $('#tableUser tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus == "Waiting For Approval" || Data.ApprovalStatus == "Approved" || Data.ApprovalStatus == "Revised") {
                        // alert("Data Tidak bisa Di Hapus");
                        Swal.fire({
                            title: 'Warning!',
                            text: "Data Tidak bisa Di Hapus",
                            icon: 'warning',
                            confirmButtonText: 'OK'
                        })
                    }
                    else {
                        console.log(Data);
                        let RN = Data.PrNumber;
                        RemovePR(RN);
                    }

                });
                $('#tableUser tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus == "Waiting For Approval" || Data.ApprovalStatus == "Approved") {
                        // alert("Data Tidak bisa Di Edit");
                        Swal.fire({
                            title: 'Warning!',
                            text: "Data Tidak bisa Di Edit",
                            icon: 'warning',
                            confirmButtonText: 'OK'
                        })
                    }
                    else {
                        //console.log("/EPR/PRRequestDetailForm?&PrNumber=" + Data.PrNumber + "&Id=" + Data.Id);
                        open("/EPR/PRRequestDetailForm?&PrNumber=" + Data.PrNumber+"&Id="+Data.Id, "_Self");
                    }
                });
                $('#tableUser tbody').on('click', '#btnView', function () {
                    let Data = x.row($(this).parents('tr')).data();
                        open("/EPR/ApprovalPurchaseRequest/" + Data.PrNumber, "_Self");
                        // open("/EPR/ApprovalPurchaseRequest", "_Self");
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
        complete: function() {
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
    $.ajax({
        async: false,
        type: "GET",
        url: '/EPR/SoftDeletePRRequest?&PrNumber=' + PrNumber,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                Swal.fire({
                    title: 'Deleted!',
                    text: "Data PR Request dengan PR Number " + PrNumber + " Berhasil Di Delete",
                    icon: 'success',
                    confirmButtonText: 'OK'
                }).then((result) => {
                    if (result.isConfirmed) {
                        location.reload();
                    }
                });
                // alert("Data PR Request dengan PR Number " + PrNumber + " Berhasil Di Delete");
                // location.reload();
            }
            else {
                Swal.fire({
                    title: 'Error!',
                    text: "Service Error " + data.Data.Message,
                    icon: 'error',
                    confirmButtonText: 'OK'
                })
                // alert("Service Error " + data.Data.Message);
            }
        },
        error: function (data) {
            Swal.fire({
                title: 'Error!',
                text: "Service Error",
                icon: 'error',
                confirmButtonText: 'OK'
            });
            // alert("Service Error");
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

function LoadDataItemById(Id,requstName) {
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
                    //<button type="button" class="btn btn-info detail" title="Detail">
                    //<i class="fa fa-eye"></i>
                    //            </button >
                    //    <button type="button" class="btn btn-warning edit" title="Edit" style="display:block;">
                    //        <i class="fa fa-edit"></i>
                    //    </button>
                    //<button type="button" class="btn btn-danger remove delete-row" title="Delete">
                    //    <i class="fa fa-trash-o"></i>
                    //</button>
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

$(document).ready(function () {
    $(document).on('click', "#mass_approval", function (e) {
        e.preventDefault();
        // Add the SweetAlert confirmation
        Swal.fire({
            title: 'Do you want to approve this request?',
            text: "",
            icon: 'question', // Use 'question' for a neutral tone
            showCancelButton: true,
            confirmButtonText: 'Yes',
            confirmButtonColor: '#00a65a',
            cancelButtonText: 'No',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                let prApproved = [];
                let prDeleted = [];
                $.each(prNumberChecked, function (key, val) {
                    let ObjectData = {
                        prNumber: val.prNumber
                    };

                    let combinedData = {
                        objectData: ObjectData
                    };

                    let typeApprove = val.approvalStatus
                    if (typeApprove == 'Waiting For Deletion') {
                        $.ajax({
                            async: false,
                            url: '/EPR/DeletePR',
                            type: 'POST',
                            data: JSON.stringify(combinedData),
                            accepts: "application/json",
                            contentType: "application/json",
                            success: function (response) {
                                if (response.Code == 200) {
                                   
                                    let prSuccessed = response.Reason.replace("Deletion Request: ", "").replace(" !", "");
                                    prDeleted.push(prSuccessed);
                                    Swal.fire({
                                        title: 'Success!',
                                        text: response.Reason,
                                        icon: 'success',
                                        confirmButtonText: 'OK'
                                    }).then((result) => {
                                        if (result.isConfirmed) {
                                            window.location.reload()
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
                    } else if (typeApprove != 'Deleted' || typeApprove != 'Approved') {
                        $.ajax({
                            async: false,
                            url: '/EPR/ApprovePR',
                            type: 'POST',
                            data: JSON.stringify(combinedData),
                            accepts: "application/json",
                            contentType: "application/json",
                            success: function (response) {
                                if (response.Code == 200) {

                                    let prSuccessed = response.Reason.replace("Approved successfully Request: ", "").replace(" .", "");
                                    prApproved.push(prSuccessed);
                                    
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
                })

                if (prApproved.length > 0 || prDeleted.length > 0) {
                    let text = "";
                    if (prApproved.length > 0) {
                        text += "Total Request Approved : " + prApproved.length + (prDeleted.length > 0 ? ", " : ".");
                    }
                    if (prDeleted.length > 0) {
                        text += "Total Deletion Approved : " + prDeleted.length + ".";
                    }
                    Swal.fire({
                        title: 'Success!',
                        text: text,
                        icon: 'success',
                        confirmButtonText: 'OK'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            window.location.reload()
                        }
                    });
                }
            }
        });
    });
});
