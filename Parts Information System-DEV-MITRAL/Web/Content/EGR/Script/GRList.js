var tablePO, tableItemPO, x;
var IdPO = "";
var poNumberChecked = []
var IdPOOpened = "";
$(document).ready(function () {
    $(document).ajaxStart(function () {
        $.LoadingOverlay("show", {
            image: "",
            fontawesome: "fa fa-circle-o-notch fa-spin",
            fontawesomeAutoResize: true,
            fontawesomeResizeFactor: 0.5,
        });
    });
    $(document).ajaxStop(function () {
        $.LoadingOverlay("hide");
    });
    $("#deliveryDate").on('input', function (event) {
        var dateString = $(this).val();
        var date_regex = /^(0[1-9]|1[0-2])\/(19|20)\d{2}$/;

        if (date_regex.test(dateString)) {
            // do something for a valid value
        } else {
            // Clear the input and prevent further typing
            $(this).val('');
            // do something for an invalid value
        }
    });

    $("#deliveryDate").datepicker();

    $("#dpDestination").select2({
        placeholder: "Destination",
        allowClear: true
    })

    $(document).on('click', '.pick', function () {
        $("#itemPOWrapper").show();
        var IdPO = $(this).data('id');
        var IdRequest = $(this).data('idrequest');
        var PONumber = $(this).data('po');
        IdPOOpened = IdPO;
        var btn = $('#tablePOHeader').find('button.pick');
        btn.removeClass(" btn-warning");
        btn.html('<i class="fa fa-folder"></i>');
        //var current = tablePO.page.info().page;
        //for (let i = 0; i < tablePO.page.info().pages; i++) {
        //    tablePO.page(i).draw(false); // Move to the next page
        //}
        //tablePO.page(current).draw(false);
        $(this).addClass(" btn-warning")
        $(this).html('<i class="fa fa-folder-open"></i>');
        poNumberChecked = [];

        x = $("#tablePOItem").DataTable({
            "bPaginate": false,
            "bLengthChange": false,
            "bFilter": false,
            "bInfo": false,
            paging: true,
            scrollCollapse: true,
            responsive: true,
            destroy: true,
            scrollX: true,
            searching: true,
            //dom: 'rtip',
            ajax: {
                url: '/EGR/GetListPOItem?IdPO=' + IdPO + '&IdRequest=' + IdRequest + '&PONumber=' + PONumber,
                dataSrc: 'Data.ListDataPOItem'
            },
            columns: [
                {
                    data: "Id",
                    name: "Id",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        return '<input type="checkbox" class="select_approve">';
                    }
                },
                {
                    data: "Performance",
                    name: "Performance",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        var performance = parseFloat(data).toFixed(2);
                        var html = '';
                        if (performance > 0 && performance <= 1.50) {
                            html = '<span><img src="' + Emoji3 + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                        } else if (performance >= 1.51 && performance <= 2.50) {
                            html = '<span><img src="' + Emoji2 + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                        } else if (performance >= 2.51 && performance <= 3.25) {
                            html = '<span><img src="' + Emoji1 + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                        } else if (performance >= 3.26 && performance <= 4.00) {
                            html = '<span><img src="' + Emoji + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                        } else {
                            html = '';
                        }
                        return html;
                    }
                },
                {
                    data: "Id",
                    name: "Id",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        if (row.Percentage > 0 || row.QtyGRCancel > 0) {
                            return `<a class="btn btn-info gr_list" id="btnListGR" href="#" data-id="` + data + `" title="GR List" style="min-width: 0px;">
                                    <i class="fa fa-list"></i>
                                </a>`;
                        } else {
                            return "";
                        }
                    }

                },
                // start zenitlaena 2601212305
                {
                    data: "Id",
                    name: "ViewBAST",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        if (row.TotalBAST > 0) {
                            return '<button class="btn btn-warning preview-bast" data-iditem="' + data + '" title="view BAST">' +
                                '<i class="fa fa-eye"></i>' +
                                '</button>';
                        }
                        else {
                            return "";
                        }
                    }
                }
                // end zenitlaena 2601212305
                ,
                {
                    data: "Id",
                    name: "Id",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        if (row.Percentage < 100 && row.IsGR != 'X') {
                            return `<a class="btn btn-warning create_gr" id="btnCreateGR" href="javascript:void(0)" data-ponumber="` + row.PO_Number + `" data-idpo="` + row.IdPO + `" data-idrequest="` + row.IdRequest + `" data-idpr="` + row.IdPR + `" data-id="` + data + `" title="Create GR" style="min-width: 0px;">
                                    <i class="fa fa-plus"></i>
                                </a>`;
                        } else {
                            return "";
                        }
                    }
                },
                {
                    data: "PR_Number",
                    name: "PR_Number"
                },
                {
                    data: "ItemDescription",
                    name: "ItemDescription"
                },
                {
                    data: "POItem",
                    name: "POItem"
                },
                {
                    data: "Qty",
                    name: "Qty",
                    render: function (data, type, row, meta) {
                        return numberWithCommas(data);
                    }
                },
                {
                    data: "QtySAP",
                    name: "QtySAP",
                    render: function (data, type, row, meta) {
                        return numberWithCommas(data);
                    }
                },
                {
                    data: "QtyService",
                    name: "QtyService",
                    render: function (data, type, row, meta) {
                        if (data != null) {
                            return numberWithCommas(data);
                        }

                        return '';
                    }
                },
                {
                    data: "TotalPrice",
                    name: "TotalPrice",
                    render: function (data, type, row, meta) {
                        return numberWithCommas(data);
                    }
                },
                {
                    data: "QtyGR",
                    name: "QtyGR",
                    render: function (data, type, row, meta) {
                        return Math.round(data * 100) / 100;
                    }
                },
                {
                    data: "QtyGR",
                    name: "QtyGR",
                    render: function (data, type, row, meta) {
                        var qty = (Math.round(data * 100) / 100);
                        var Total = (qty / row.QtySAP) * parseFloat(row.PricePerUom);
                        return numberWithCommas(Total);
                    }
                },
                {
                    data: "Status",
                    name: "Status",
                    className: "text-center",
                    render: function (value, type, row, meta) {
                        var partial = row.isPartial;
                        var CountPOD = row.CountPartialPOD;
                        var color = 'badge-warning';
                        var data = '';

                        if (value != null) data = value;
                        color = getBadgeColor(value);

                        //for PO Service
                        if (value != "Complete" && row.Shipment == "SERVICE") {
                            color = 'badge-warning';
                        }

                        //for PO Material
                        if (value == "POD" && partial > 0 && CountPOD < partial) {
                            color = 'badge-warning';
                        }
                        else if (partial > 0 && CountPOD < partial) {
                            color = 'badge-warning';
                        }
                        return `<span class='badge ` + color + `'>` + data + `</span>`;
                    }
                },
                {
                    data: "Requestor",
                    name: "Requestor"
                },
                {
                    data: "VendorName",
                    name: "VendorName"
                },
                {
                    data: "Percentage",
                    name: "Percentage",
                    render: function (data, type, row, meta) {
                        if (row.IsGR == 'X') {
                            return '100%'
                        }
                        return parseFloat(data).toFixed(2) + "%";
                    }
                },
                {
                    data: "IsGR",
                    name: "IsGR",
                    render: function (data, type, ro, meta) {
                        if (data != 'X') {
                            return `<span class="status status-info" title="Not Yet"><i class="fa fa-minus-circle"></i></span>`;
                        } else {
                            return `<span class="status status-primary" title="Complete GR"><i class="fa fa-check-circle"></i></span>`;
                        }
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
                [6, 'asc']
            ]
        });

        $('#tablePOItem').on('click', 'input[class="select_approve"]', function () {
            if (this.checked) {
                var row = $(this).closest('tr');
                var rowData = x.row(row).data();
                console.log('Checked row data:', rowData);
                poNumberChecked.push({
                    poNumber: rowData.PO_Number,
                    IdPO: rowData.IdPO,
                    IdRequest: rowData.IdRequest,
                    IdItem: rowData.Id,
                    IdPR: rowData.IdPR
                });
                console.log('Checked : ', poNumberChecked);
                if (poNumberChecked.length > 0) {
                    $("#mass_approval").show();
                } else {
                    $("#mass_approval").hide();
                }
            } else {
                var row = $(this).closest('tr');
                var rowData = x.row(row).data();
                console.log('Unchecked row data:', rowData);
                $("#selectAll").prop('checked', false);
                const index = poNumberChecked.findIndex(x => x.poNumber === rowData.PO_Number && x.IdPO === rowData.IdPO && x.IdRequest == rowData.IdRequest && x.IdItem == rowData.Id);
                if (index > -1) { // only splice array when item is found
                    poNumberChecked.splice(index, 1); // 2nd parameter means remove one item only
                }
                console.log('Checked after delete : ', poNumberChecked);
                if (poNumberChecked.length > 0) {
                    $("#mass_approval").show();
                } else {
                    $("#mass_approval").hide();
                }
            }
        });

        $(document).on("click", "#selectAll", function () {
            if (!$("#selectAll").is(':checked')) {

                //for (var i = 0; i < x.page.info().pages; i++) {

                //x.rows.draw('page'); // Move to the page

                for (let i = 0; i < x.page.info().pages; i++) {
                    x.page(i).draw(false); // Move to the next page

                    // Find checkboxes and manipulate them
                    var checkboxes = $('#tablePOItem').find('input[type="checkbox"]');
                    checkboxes.prop('checked', false);
                    $.each(x.rows({ page: 'current' }).data(), function (key, rowData) {
                        const index = poNumberChecked.findIndex(x => x.poNumber === rowData.PO_Number && x.IdPO === rowData.IdPO && x.IdRequest == rowData.IdRequest && x.IdItem == rowData.Id);
                        if (index > -1) { // only splice array when item is found
                            poNumberChecked.splice(index, 1); // 2nd parameter means remove one item only
                        }
                    });
                }

                // Move back to the first page
                x.page(0).draw(false);

                //}
                console.log('Checked after delete : ', poNumberChecked);
            } else {
                //for (var i = 0; i < x.page.info().pages; i++) {

                //x.rows.draw('page'); // Move to the page

                for (let i = 0; i < x.page.info().pages; i++) {
                    x.page(i).draw(false); // Move to the next page

                    // Find checkboxes and manipulate them
                    var checkboxes = $('#tablePOItem').find('input[type="checkbox"]');
                    checkboxes.prop('checked', true);
                    $.each(x.rows({ page: 'current' }).data(), function (key, rowData) {
                        if (poNumberChecked.findIndex(x => x.poNumber === rowData.PO_Number && x.IdPO === rowData.IdPO && x.IdRequest == rowData.IdRequest && x.IdItem == rowData.Id) == -1) {
                            poNumberChecked.push({
                                poNumber: rowData.PO_Number,
                                IdPO: rowData.IdPO,
                                IdRequest: rowData.IdRequest,
                                IdItem: rowData.Id,
                                IdPR: rowData.IdPR
                            });
                        }
                    });
                }

                // Move back to the first page
                x.page(0).draw(false);

                //}
                console.log('Checked : ', poNumberChecked);
                //x.rows({ search: 'applied' }).select();
            }
        });

        $('#tablePOItem').on('draw.dt', function () {
            // Get current page info
            var pageInfo = $('#tablePOItem').DataTable().page.info();
            //console.log('Page changed to: ' + (pageInfo.page + 1));

            let allChecked = true;
            $('#tablePOItem').find('input[type="checkbox"]').each(function (k, v) {
                if (v.name != "selectAll") {
                    if (!$(this).prop('checked')) {
                        allChecked = false;
                        return false; // Break the loop if any checkbox is unchecked
                    }
                }
            });

            if (allChecked) {
                //console.log('All checkboxes are checked!');
                $("th.select-checkbox").addClass("selected");
                $("#selectAll").prop('checked', true);
            } else {
                //console.log('Not all checkboxes are checked.');
                $("th.select-checkbox").removeClass("selected");
                $("#selectAll").prop('checked', false);
            }
            // Perform actions on page change
            // For example, fetch new data, update UI, etc.
        });

    });

    $(document).on('click', '.gr_list', function () {
        var idItems = $(this).data('id');
        $('#grListModal').modal('show');

        $("#grListTable").DataTable({
            "bPaginate": false,
            "bLengthChange": false,
            "bFilter": false,
            "bInfo": false,
            paging: true,
            destroy: true,
            //scrollX: true,
            searching: true,
            //dom: 'rtip',
            ajax: {
                url: '/EGR/GetGRTr?IdItem=' + idItems,
                dataSrc: 'Data.ListDataGRTr'
            },
            columns: [
                {
                    data: "Id",
                    name: "Id",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        if (row.IsCancel != 'X') {
                            return '<button type="button" id="btnCancel" class="btn btn-danger cancel_gr" data-id="' + data + '" data-iditem="' + row.IdItem + '" title = "Cancel GR" > <i class="fa fa-times"></i></button > ';
                        } else {
                            return "";
                        }
                    }
                },
                {
                    data: "POItem",
                    name: "POItem",
                    className: "text-center",
                },
                {
                    data: "LineItem",
                    name: "LineItem",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        return (data ?? '');
                    }
                },
                // start zenitlaena 260311
                {
                    data: "ShortText",
                    name: "ShortText",
                    className: "text-center"
                },
                // end zenitlaena 260311
                {
                    data: "GRNumber",
                    name: "GRNumber",
                    className: "text-center",
                },
                {
                    data: "GRNumberCancel",
                    name: "GRNumberCancel",
                    className: "text-center",
                },
                {
                    data: "DocDate",
                    name: "DocDate",
                    render: function (data, type, row, meta) {
                        return convertToDate(data)
                    }
                },
                {
                    data: "CreatedAt",
                    name: "CreatedAt",
                    render: function (data, type, row, meta) {
                        if (data != null) {
                            return convertToDateTime(data)
                        } else {
                            return '';
                        }
                    }
                },
                {
                    data: "CanceledAt",
                    name: "CanceledAt",
                    render: function (data, type, row, meta) {
                        if (data != null) {
                            return convertToDateTime(data)
                        } else {
                            return '';
                        }
                    }
                },
                {
                    data: "QtyGR",
                    name: "QtyGR",
                    className: "text-center"
                },
                {
                    data: "QtyGR",
                    name: "QtyGR",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        return numberWithCommas((data * parseFloat(row.PricePerUom)))
                    }
                }
            ]
        });

    })

    // start zenitlaena 2601212327
    $(document).on('click', '.preview-bast', function () {
        var idItems = $(this).data('iditem');
        $('#grViewBastModal').modal('show');

        var table = $("#grListBastTable").DataTable({
            pageLength: 10,
            bLengthChange: false,
            bInfo: false,
            paging: true,
            destroy: true,
            searching: true,
            ajax: {
                url: '/POST/GetBASTFiles',
                data: { idItem: idItems },
                dataSrc: 'Data'
            },
            columns: [
                {
                    data: null,
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        return meta.row + 1 + meta.settings._iDisplayStart;
                    }
                },
                {
                    data: "FileName",
                    className: "text-center",
                    render: function (data, type, row) {
                        return `<a href="/POST/PreviewBAST?id=${row.ID}" target="_blank">${data}</a>`;
                    }
                },
                {
                    data: "UploadedDate",
                    className: "text-center",
                    render: function (data) {
                        return dateFormattertime(data);
                    }
                }
            ]
        });

        table.on('order.dt search.dt', function () {
            var info = table.page.info();
            var isSearching = table.search().length > 0;

            table.column(0, { search: 'applied', order: 'applied' })
                .nodes()
                .each(function (cell, i) {
                    if (isSearching) {
                        cell.innerHTML = i + 1;
                    } else {
                        cell.innerHTML = i + 1 + info.start;
                    }
                });
        }).draw();

    });

    // end zenitlaena 2601212327

    $(document).on('click', '#btnCreateAllGR', function () {
        if (poNumberChecked.length > 0) {
            openNewPage(poNumberChecked);
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Please select at least one item you want to GR!",
            });
        }
    })

    $(document).on('click', '.create_gr', function () {
        var PO_Number = $(this).data('ponumber');
        var IdPO = $(this).data('idpo');
        var IdRequest = $(this).data('idrequest');
        var IdItem = $(this).data('id');
        var IdPR = $(this).data('idpr');
        var dt = [{
            poNumber: PO_Number,
            IdPO: IdPO,
            IdRequest: IdRequest,
            IdItem: IdItem,
            IdPR: IdPR
        }];
        if (dt.length > 0) {
            openNewPage(dt);
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Please select at least one item you want to GR!",
            });
        }
    })

    $(document).on('click', '.cancel_gr', function () {
        var id = $(this).data('id');
        var idItem = $(this).data('iditem');
        Swal.fire({
            title: 'Are you sure?',
            text: "You won't be able to revert this!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Yes, cancel it!'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: '/EGR/CancelGR?Id=' + id + '&IdItem=' + idItem,
                    type: 'GET',
                    accepts: "application/json",
                    contentType: "application/json",
                    beforeSend: function () {
                        setTimeout(function () {
                            $.LoadingOverlay("show", {
                                image: "",
                                fontawesome: "fa fa-circle-o-notch fa-spin",
                                fontawesomeAutoResize: true,
                                fontawesomeResizeFactor: 0.5,
                            });
                        }, 2000); // Adjust the timeout duration as needed (e.g., 500 milliseconds)
                    },
                    complete: function () {
                        $.LoadingOverlay("hide");
                    },
                    success: function (response) {
                        console.log(response)
                        $.LoadingOverlay("hide");
                        if (response.Code == 200) {
                            Swal.fire({
                                title: 'Success!',
                                text: response.Reason,
                                icon: 'success',
                                confirmButtonText: 'OK',
                                allowOutsideClick: false,
                                allowEscapeKey: false
                            }).then((result) => {
                                if (result.isConfirmed) {
                                    window.location.href = '/EGR/GoodReceipt';
                                }
                            });
                        } else {
                            console.log(response)
                            let message = (response.DataAPI && response.DataAPI.messageText) ? response.DataAPI.messageText : "An error occurred!";
                            Swal.fire('Error', response.Reason, 'error');
                        }
                    },
                    error: function (error) {
                        $.LoadingOverlay("hide");
                        console.log(error);
                        alert("There was an error while sending the request.");
                    }
                });
            }
        });
    });
});

var grFilter = ""; // START zenitlaena 260223
function LoadPO(email) {
    tablePO = $("#tablePOHeader").DataTable({
        responsive: true,
        scrollX: true,
        //dom: 'rtip',
        "ordering": false,
        "searching": true,
        "processing": true,
        "serverSide": true,
        ajax: {
            url: '/EGR/GetListPOHeader', // Endpoint URL
            type: "POST",
            data: function (d) {
                d.email = email; // Pass email as a parameter
                d.grFilter = grFilter; // START zenitlaena 260223
            },
            //dataSrc: 'Data.ListDataPOHeader'
        },
        columns: [
            {
                data: "IdPO",
                name: "IdPO",
                className: "text-center",
                render: function (data, type, row, meta) {
                    if (row.TotalNotGR != 0) {
                        return '<button class="btn btn-success pick" data-id="' + data + '" data-idrequest="' + row.IdRequest + '" data-po="' + row.PO_Number + '"><i class="fa fa-folder"></i></button>'
                    } else {
                        return "";
                    }
                }
            },
            {
                data: "PerformanceReview",
                name: "PerformanceReview",
                className: 'text-center',
                render: function (data, type, row, meta) {
                    var performance = parseFloat(data).toFixed(2);
                    var html = '';
                    if (performance > 0 && performance <= 1.50) {
                        html = '<span><img src="' + Emoji3 + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                    } else if (performance >= 1.51 && performance <= 2.50) {
                        html = '<span><img src="' + Emoji2 + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                    } else if (performance >= 2.51 && performance <= 3.25) {
                        html = '<span><img src="' + Emoji1 + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                    } else if (performance >= 3.26 && performance <= 4.00) {
                        html = '<span><img src="' + Emoji + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + performance + '</span>'
                    } else {
                        html = '';
                    }
                    return html;
                }
            },
            {
                data: "VendorName",
                name: "VendorName"
            },
            {
                data: "PO_Number",
                name: "PO_Number"
            },
            {
                data: "PO_Date",
                name: "PO_Date"
            },
            {
                data: "DeliveryDate",
                name: "DeliveryDate"
            },
            {
                data: "Shipment",
                name: "Shipment"
            },
            {
                data: "IsGR",
                name: "IsGR",
                className: 'text-center',
                render: function (data, type, row, meta) {
                    if (data == '' || data == null) {
                        return `<span class="status status-info" title="Not Yet"><i class="fa fa-minus-circle"></i></span>`;
                    }
                    else if (data == 'X') {
                        return `<span class="status status-primary" title="Complete GR"><i class="fa fa-check-circle"></i></span>`;
                    }
                    else if (data == 'partial') {
                        return `<span class="status status-success" title="Partial GR"><i class="fa fa-spinner"></i></span>`;
                    }
                }
            }
            // Add more columns as needed
        ],
        columnDefs: [{ orderable: false, targets: 0 }],
        "lengthMenu": [[5, 10, 25, 50, 100, -1], [5, 10, 25, 50, 100, "All"]],
        drawCallback: function (settings) {
            var btn = $('#tablePOHeader').find('button.pick');
            btn.removeClass(" btn-warning");
            btn.html('<i class="fa fa-folder"></i>');
            $('.pick').each(function (i, obj) {
                if ($(this).data('id') == IdPOOpened) {
                    $(this).addClass(" btn-warning")
                    $(this).html('<i class="fa fa-folder-open"></i>');
                }
            });
        },

        // START zenitlaena 260223
        initComplete: function () {
            var api = this.api();

            // Ambil icon yang sudah ada di HTML, tidak perlu append lagi
            var filterIcon = $('.gr-filter-icon');

            var dropdown = $(`
            <div class="gr-filter-dropdown" style="
                display:none;
                position:fixed;
                background:#fff;
                border:1px solid #ccc;
                border-radius:4px;
                box-shadow:0 3px 8px rgba(0,0,0,0.15);
                z-index:9999;
                min-width:160px;
                padding:5px 0;
                font-weight:normal;
                font-size:13px;
            ">
                <div class="gr-filter-item" data-value="" style="padding:6px 14px; cursor:pointer;">
                    <i class="fa fa-list" style="color:#888; width:16px;"></i> All Status
                </div>
                <div class="gr-filter-item" data-value="notyet" style="padding:6px 14px; cursor:pointer;">
                    <i class="fa fa-minus-circle status-info" style="width:16px;"></i> Not Yet
                </div>
                <div class="gr-filter-item" data-value="X" style="padding:6px 14px; cursor:pointer;">
                    <i class="fa fa-check-circle status-primary" style="width:16px;"></i> Complete GR
                </div>
                <div class="gr-filter-item" data-value="partial" style="padding:6px 14px; cursor:pointer;">
                    <i class="fa fa-spinner status-success" style="width:16px;"></i> Partial GR
                </div>
            </div>
            `).appendTo('body');

            dropdown.on('mouseenter', '.gr-filter-item', function () {
                $(this).css('background', '#f0f0f0');
            }).on('mouseleave', '.gr-filter-item', function () {
                $(this).css('background', '#fff');
            });

            filterIcon.on('click', function (e) {
                e.stopPropagation();
                // Hitung ulang posisi setiap klik pakai getBoundingClientRect
                var rect = filterIcon[0].getBoundingClientRect();
                dropdown.css({
                    top: rect.bottom + 5,
                    left: rect.right - dropdown.outerWidth()
                }).toggle();
            });

            dropdown.on('click', '.gr-filter-item', function () {
                grFilter = $(this).data('value');
                api.draw();
                dropdown.hide();

                if (grFilter !== '') {
                    filterIcon.find('i')
                        .removeClass('text-white')
                        .addClass('status-primary');
                } else {
                    filterIcon.find('i')
                        .removeClass('status-primary')
                        .addClass('text-white');
                }
            });

            $(document).on('click', function () {
                dropdown.hide();
            });
            // END
        }
    });

    $('#tablePO').on('draw.dt', function () {
        $('.pick').each(function (i, obj) {
            console.log($(this).data('id'));
        });
    });
}

function getBadgeColor(status) {
    var color = "";
    switch (status) {
        case "RISK DELAY":
            color = "badge-warning";
            break;
        case "DELAY":
            color = "badge-danger";
            break;
        default:
            color = "badge-success";
            break;
    }
    return color;
}

function numberWithCommas(number, decimalPlaces) {
    // Ensure the number is a valid number
    if (isNaN(number) || number === null) {
        return "Invalid Number";
    }

    number = parseFloat(number);

    // Convert the number to a string
    const numString = number.toFixed(decimalPlaces);

    // Split the string into integer and decimal parts
    const [integerPart, decimalPart] = numString.split(".");

    // Add commas for thousands separators to the integer part
    const formattedIntegerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    // Combine the formatted integer and decimal parts
    const formattedNumber = decimalPart
        ? `${formattedIntegerPart}.${decimalPart}`
        : formattedIntegerPart;

    return formattedNumber;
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

function convertToDateTime(input) {
    if (!input) return "";

    let match = input.match(/\d+/);

    if (match) {
        let timestamp = parseInt(match[0]);
        let date = new Date(timestamp);

        let year = date.getFullYear();
        let month = (date.getMonth() + 1).toString().padStart(2, '0');
        let day = date.getDate().toString().padStart(2, '0');
        let hours = date.getHours().toString().padStart(2, '0');
        let minutes = date.getMinutes().toString().padStart(2, '0');
        let seconds = date.getSeconds().toString().padStart(2, '0');

        return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
    }

    return input;
}


// start zenitlaena 2601212327
function dateFormattertime(value, row, index) {
    if (value) {
        return moment(value).format("DD/MM/YYYY HH:mm:ss"); 
    } else {
        return "-";
    }
}
// end zenitlaena 2601212327
