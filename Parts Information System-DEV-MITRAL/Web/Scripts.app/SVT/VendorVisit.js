var $table = $('#table-vendor-visit');

function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: "/SVT/VendorVisitDelete",
        beforeSend: function () {
            $(".fixed-table-toolbar").hide();
            $(".fixed-table-loading").show();
        },
        complete: function () {
            $(".fixed-table-toolbar").show();
            $(".fixed-table-loading").hide();
        },
        data: { Id: id },
        dataType: "json",
        success: function (d) {
            if (d.Msg !== undefined) {
                Swal.fire({ title: "Success", icon: "success", text: result.Msg })
            }
            $("[name=refresh]").trigger("click");
            $table.DataTable().ajax.reload();
        },
        error: function (jqXhr) {
            Swal.fire({ title: "Success", icon: "success", text: jqXhr.status + " " + jqXhr.statusText })
        },
    });
}

function bindForm(dialog) {
    $("form", dialog).submit(function () {
        //console.log($(this).serialize());
        //debugger;
        $("#progress").show();
        $('.modals').removeClass('hidden');
        $.ajax({
            url: this.action,
            type: this.method,
            data: $(this).serialize(),
            success: function (result) {
                $('.modals').addClass('hidden');
                if (result.Status === 0) {
                    if (result.Msg != undefined) Swal.fire({ title: "Success", icon: "success", text: result.Msg })
                    $("#myModalPlace").modal("hide");
                    $("#progress").hide();
                    $("[name=refresh]").trigger("click");
                    $table.DataTable().ajax.reload();
                } else {
                    $('#myModalContent').html(result);
                    bindForm(dialog);
                }
            },
        });
        return false;
    });
}

$(function () {
    $.ajaxSetup({ cache: false });
    $("a[data-modal]").on("click", function () {
        $("#myModalContent").load(this.href, function () {
            $("#myModalPlace").modal(
                {
                    keyboard: true,
                },
                "show"
            );

            bindForm(this);
        });
        return false;
    });
});
$(function () {
    $table.DataTable({
        ajax: {
            url: '/SVT/VendorVisitDatatable',
            type: "POST",
            dataType: "json",
        },
        language: {
            "lengthMenu": "Show _MENU_",
            "search": "",
        },
        layout: {
            topEnd: {
                features: [
                    {
                        search: {
                            placeholder: 'Search'
                        },

                    },
                    {
                        buttons: [
                            //{
                            //    className: 'btn btn-warning add-new',
                            //    text: '<span style="vertical-align: middle;"><i class="fa fa-plus"></i> Add Vendor Visit</span>',
                            //},
                            //{
                            //    extend: 'excel',
                            //    title: 'Vendor Visit',
                            //    customize: function (xlsx) {
                            //        var sheet = xlsx.xl.worksheets['sheet1.xml'];
                            //        $('c[r=A1] t', sheet).text('Master Vendor Visit');
                            //        $('row:first c', sheet).attr('s', '2'); // first row is bold
                            //        $('row c', sheet).attr('s', '25');
                            //    },
                            //    exportOptions: {
                            //        columns: [1, 2, 3, 4]
                            //    },
                            //    className: 'btn-outline',
                            //    text: '<span style="vertical-align: middle;"<i class="fa fa-file-excel-o"></i> Export To Excel</span>'

                            //}
                        ]
                    }
                ]

            }
        },
        processing: true,
        serverSide: true,
        columns: [
            {
                "data": "Id",
                "title": "Action",
                "width": "5%",
                "render": function (data, type, full) {
                    var btnLink = "<a href='https://vendorvisit.trakindo.co.id' class='btn-outline' target='_blank'><i class='ti ti-external-link-off me-1'></i></a>";
                    var btnEdit = "<button class='edit btn-outline' id='" + data + "'><i class='ti ti-pencil me-1'></i></button>";
                    var btnRemove = "<button class='remove btn-outline' id='" + data + "'><i class='ti ti-trash me-1'></i></button>";
                    var btnView = "<button class='view btn-outline' id='" + full.VendorId + "'><i class='ti ti-menu-2 me-1'></i></button>";
                    var elm = ["<div class='d-flex items-center justify-content-center'>", btnView, "</div>"];
                    return elm.join(" ");
                }
            },
            {
                "data": "VendorName",
                "title": "Vendor Name",
                className: "text-start",
                "width": "20%",
                "render": null
            },
            {
                "data": "BranchName",
                "title": "Branch",
                "width": "20%",
                "render": null
            },
            {
                "data": "VisitDate",
                "title": "Last Visit Date",
                "width": "10%",
                render: function (data, row) {
                    return data == null ? `` : (
                        new Date().getFullYear() - dateToString(data).split("-")[2] >= 3 ? `<span class="text-danger">${dateToString(data)}</span>` : dateToString(data)
                    );
                }
            },
            {
                "data": "VisitScore",
                className: "text-center",
                "title": "Visit Score",
                "width": "5%",
            },
            {
                "data": "Result",
                "title": "Visit Score Results",
            },
            {
                "data": "Remarks",
                "title": "Visit Note",
            },
        ],
    })

    // View record
    $table.on('click', 'td button.view', function (e) {
        e.stopPropagation();
        let BusinessArea = "0G31";
        let VendorId = e.currentTarget.id;
        var url = `/SVT/VendorVisitDetail?BusinessArea=${BusinessArea}&&VendorId=${VendorId}`;
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            bindForm(this);
        });
    });

    // Delete a record
    $table.on('click', 'td button.remove', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        Swal.fire(
            {
                title: "Confirmation",
                icon: "question",
                text: "Are you sure want to delete this data?",
                showCancelButton: true,
                confirmButtonColor: "#F56954",
                confirmButtonText: "Yes",
                cancelButtonText: "No",
                closeOnConfirm: false,
                closeOnCancel: true,
            }).then(result => {
                if (result.isConfirmed) {
                    return deleteThis(Id);
                }
            })
    });

    $(".add-new").on("click", function (e) {
        e.stopPropagation();
        var url = '/SVT/VendorVisitCreate';
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            bindForm(this);
        });
    });
});
