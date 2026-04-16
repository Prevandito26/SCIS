var $table = $('#table-users-branch');

function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: "/SVT/UserBranchsDelete",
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
                Swal.fire({ title: "Success", icon: "success", text: d.Msg })
            }

            $("[name=refresh]").trigger("click");
            $table.DataTable().ajax.reload();
        },
        error: function (jqXhr) {
            Swal.fire({ title: "Error", icon: "error", text: jqXhr.status + " " + jqXhr.statusText })
        },
    });
}

function bindForm(dialog) {
    $("form", dialog).submit(function () {
        //$("#progress").show();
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
                    Swal.fire({ title: "Failed !", icon: "error", text: result.Msg })
                    $("#myModalPlace").modal("hide");
                    //$('#myModalContent').html(result);
                    bindForm(dialog);
                }
            },
        });
        return false;
    });
}

function onLanIdChangefunc(val) {
    $.ajax({
        type: "POST",
        url: "/SVT/UserBranchsGetEmployeeByLanId",
        data: { LanId: val },
        dataType: "json",
        success: function (d) {
            $('#Name').attr('value', d.Employee_Name)
            $('#Email').attr('value', d.Email)
        },
        error: function (jqXhr) {
            Swal.fire({ title: "Success", icon: "success", text: jqXhr.status + " " + jqXhr.statusText })
        },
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
            url: '/SVT/UserBranchsDatatable',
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
                            placeholder: 'Search LanID/Employee'
                        },

                    },
                    {

                        buttons: [
                            {
                                className: 'btn btn-outline-secondary dropdown-toggle dropdown-category',
                            },
                            {
                                className: 'btn btn-warning add-new text-nowrap',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-plus"></i> Add User</span>',
                            }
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
                "width": "10%",
                "render": function (data, type, full) {
                    var btnEdit = "<button class='edit btn-outline' title='Edit' id='" + data + "'><i class='ti ti-pencil me-1'></i></button>";
                    var btnRemove = "<button class='remove btn-outline' title='Delete' id='" + data + "'><i class='ti ti-trash me-1'></i></button>";
                    var elm = ["<div class='d-flex justify-content-center gap-2'>", btnEdit, btnRemove, "</div>"];
                    return elm.join(" ");
                }
            },
            {
                title: 'No', className: "text-center", width: "5%",
                render: function (data, type, row, meta) {
                    return meta.row + meta.settings._iDisplayStart + 1;
                }
            },
            { data: 'LanId', title: 'Lan Id', halign: 'center', align: 'left', sortable: true, switchable: false, width: "15%" },
            { data: 'Name', title: 'Employee Name', halign: 'center', align: 'left', sortable: true, switchable: false, width: "20%" },
            { data: 'Email', title: 'E-Mail', halign: 'center', align: 'left', sortable: true, switchable: false ,width: "30%"},
            { data: 'Branchs', title: 'Branch / Site', halign: 'center', align: 'center', sortable: true, switchable: false, width: "30%" },
        ],
    })

    // Edit record
    $table.on('click', 'td button.edit', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        var url = '/SVT/UserBranchsEdit/' + Id;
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
        var url = '/SVT/UserBranchsCreate' ;
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            bindForm(this);
        });
    });

    $('.dropdown-category').select2({
        closeOnSelect: true,
        placeholder: '- Branch/Site -',
        ajax: {
            url: "/SVT/GetListBranchsAndSites",
            dataType: 'json',
            data: function (params) {
                return {
                    Name: params.term
                };
            },
            delay: 250,
            processResults: function (data) {
                return {
                    results: data.map(item => ({
                        id: item.id,
                        text: item.name
                    }))
                };
            },
            cache: true,
        }
    });

    $('.dropdown-category').on('select2:select', function (e) {
        var data = e.params.data;
        console.log("pilih")
        $('.select2-selection__placeholder').text(data.name);
        $table.DataTable().columns().every(function () {
            var column = this;
            if (column[0] == 5) {
                column.search(data.name ? data.name : '', true, false).draw();
            };
        });
    });
});
