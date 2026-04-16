var $table = $('#table-branchs');
function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: "/SVT/BranchsDelete",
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
            Swal.fire({ title: "Failed !", icon: "error", text: jqXhr.status + " " + jqXhr.statusText })
        },
    });
}
function bindForm(dialog) {
    $("form", dialog).submit(function () {
        //console.log($(this).serialize());
        //debugger;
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
                    $table.DataTable().ajax.reload();
                } else {
                    $("#myModalPlace").modal("hide");
                    Swal.fire({ title: "Failed !", icon: "error", text: result.Msg }).then(e => {
                        window.location.reload();
                    })
                }
            },
        });
        return false;
    });
}

$(function () {
    $.ajaxSetup({ cache: false });

    $table.DataTable({
        ajax: {
            url: '/SVT/BranchsDatatable',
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
                            {
                                className: 'btn btn-warning text-black add-new',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-plus"></i> Add Branch</span>'
                            },
                            {
                                //extend: 'excel',
                                //customize: function (xlsx) {
                                //    var sheet = xlsx.xl.worksheets['sheet1.xml'];
                                //    $('c[r=A1] t', sheet).text('Master Branch');
                                //    $('row:first c', sheet).attr('s', '2'); // first row is bold
                                //},
                                //exportOptions: {
                                //    columns: [1, 2, 3]
                                //},
                                className: 'btn-outline export-excel',
                                text: '<span style="vertical-align: middle;"<i class="fa fa-file-excel-o"></i> Export To Excel</span>'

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
                title: 'No', className: "text-center", width: "5%",
                render: function (data, type, row, meta) {
                    return meta.row + meta.settings._iDisplayStart + 1;
                }
            },
            {
                "data": "BusinessArea",
                "title": "Action",
                "width": "10%",
                "render": function (data, type, full) {
                    var btnEdit = "<button class='edit btn-outline' title='Edit' id='" + data + "'><i class='ti ti-pencil me-1'></i> </button>";
                    var btnRemove = "<button href='#' class='remove btn-outline' title='Delete' id='" + data + "'><i class='ti ti-trash me-1'></i> </button>";
                    var elm = ["<div class='d-flex justify-content-center gap-2'>", btnEdit, btnRemove, "</div>"];
                    return elm.join(" ");
                }
            },
            {
                "data": "Name",
                "title": "Branch",
                "width": "100%",
                "render": null
            },
            {
                "data": "Category",
                "title": "Category",
                "width": "10%",
                "render": function (data) {
                    return `<span class='badge text-bg-secondary d-flex justify-content-center mx-4 select-none'>${data}</span>`;
                }
            }
        ],
    })

    // Edit record
    $table.on('click', 'td button.edit', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        var url = '/SVT/BranchsEdit/' + Id;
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
        var url = '/SVT/BranchCreate';
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            bindForm(this);
        });
    });

    $(".export-excel").on("click", async function (e) {
        var cari = $('#dt-search-0').val();
        $.ajax({
            url: '/SVT/BranchsDatatable',
            type: 'POST',
            data: {
                draw: 2,
                columns: [
                    {
                        data: 'BusinessArea',
                        name: '',
                        searchable: true,
                        orderable: true,
                        search: {
                            value: '',
                            regex: false
                        },
                    },
                    {
                        data: 'Name',
                        name: '',
                        searchable: true,
                        orderable: true,
                        search: {
                            value: '',
                            regex: false
                        },
                    },
                    {
                        data: 'Category',
                        name: '',
                        searchable: true,
                        orderable: true,
                        search: {
                            value: '',
                            regex: false
                        },
                    },
                ],
                order: [
                    {
                        column: 0,
                        dir: 'asc',
                        name: '',
                    }
                ],
                start: 0,
                length: 1000,
                search: {
                    value: cari,
                    regex: false,
                },
            },
            success: function (result) {
                exportMasterBranch('Branch.xlsx', 'Branch', result)
            },
        });
    });

});

function setAllBranch(datas) {
    let value = [];
    datas.forEach((item, index) => {
        value.push({
            "no": index + 1,
            "name": item.Name,
            "category": item.Category
        });
    });

    return value;
}

async function exportMasterBranch(filename, sheetname, datas) {
    const workbook = new ExcelJS.Workbook();
    // set properties of workbook
    workbook.creator = 'PT Trakindo Utama';
    workbook.created = new Date();
    workbook.modified = new Date();

    // add a new worksheet to workbook variable
    const worksheet = workbook.addWorksheet(sheetname);

    worksheet.getCell('A1').value = "No";
    worksheet.getCell('B1').value = "Branch";
    worksheet.getCell('C1').value = "Category";
    worksheet.getColumn('B').width = 40;

    let header = ['A1', 'B1', 'C1'];
    let border = {
        top: { style: 'thin' },
        left: { style: 'thin' },
        bottom: { style: 'thin' },
        right: { style: 'thin' }
    };

    header.forEach((item, index) => {
        worksheet.getCell(item).border = border;
    });

    let startRow = 2;
    if (datas.data.length > 0) {
        datas.data.forEach((item, index) => {
            worksheet.addRow([++index, item.Name, item.Category]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            startRow++
        });
    }

    workbook.xlsx.writeBuffer().then(data => {
        const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
        saveAs(file, filename);
    });
}
