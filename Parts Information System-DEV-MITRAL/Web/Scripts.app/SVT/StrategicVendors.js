var $table = $('#table-strategic-vendors');
const urlParams = new URLSearchParams(window.location.search);

function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: "/SVT/StrategicVendorsDelete",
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
    $("form", dialog).submit(function (event) {
        event.preventDefault();
        location.href = "/SVT/StrategicVendorDetails?" + $(this).serialize();
        $("#myModalPlace").modal("hide");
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

var industriStock = {};
var itemCategories = {};
function GetItemCategories() {
    $.ajax({
        type: 'GET',
        url: '/SVT/GetItemCategories',
        success: function (data) {
            if (data.length) {
                data.forEach((item, index) => {
                    itemCategories[item.score] = item.description
                });
            }
        }
    });
}
function GetIndustryStock() {
    $.ajax({
        type: 'GET',
        url: '/SVT/GetIndustryStock',
        success: function (data) {
            if (data.length > 0) {
                data.forEach((item, index) => {
                    industriStock[item.Id] = item.Description
                });
            }
        }
    });
}

function getAllVendorList() {
    var cari = $('#dt-search-0').val();

    $.ajax({
        url: '/SVT/StrategicVendorsDatatable',
        type: 'POST',
        data: {
            draw: 2,
            columns: [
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
                    data: 'Type',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'StartPeriodDate',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'EndPeriodDate',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'CreatedDate',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'CreatedBy',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'InitiatedBy',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'ApprovedDate',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'ApprovedBy',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'AcknowledgeDate',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'AcknowledgeBy',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'Status',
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
            length: 999999,
            search: {
                value: cari,
                regex: false,
            }
        },
        success: function (result) {
            console.log("ressss: ", result);
            exportVendorList('Vendor List.xlsx', 'Vendor List', result)
        },
    });
}

async function exportVendorList(filename, sheet, datas) {
    const workbook = new ExcelJS.Workbook();

    // set properties of workbook
    workbook.creator = 'PT Trakindo Utama';
    workbook.created = new Date();
    workbook.modified = new Date();

    // add a new worksheet to workbook variable
    const worksheet = workbook.addWorksheet(sheet);

    worksheet.getCell('A1').value = "No";
    worksheet.getCell('B1').value = "Name";
    worksheet.getCell('C1').value = "Type";
    worksheet.getCell('D1').value = "Start";
    worksheet.getCell('E1').value = "End";
    worksheet.getCell('F1').value = "Created Date";
    worksheet.getCell('G1').value = "Created By";
    worksheet.getCell('H1').value = "Initiate By";
    worksheet.getCell('I1').value = "Approved Date";
    worksheet.getCell('J1').value = "Approved By";
    worksheet.getCell('K1').value = "Acknowledge Date";
    worksheet.getCell('L1').value = "Acknowledge By";
    worksheet.getCell('M1').value = "Status";

    worksheet.getColumn('B').width = 40;
    worksheet.getColumn('C').width = 20;
    worksheet.getColumn('D').width = 20;
    worksheet.getColumn('E').width = 20;
    worksheet.getColumn('F').width = 20;
    worksheet.getColumn('G').width = 20;
    worksheet.getColumn('H').width = 20;
    worksheet.getColumn('I').width = 20;
    worksheet.getColumn('J').width = 20;
    worksheet.getColumn('K').width = 20;
    worksheet.getColumn('L').width = 20;
    worksheet.getColumn('M').width = 20;

    let header = ['A1', 'B1', 'C1', 'D1', 'E1', 'F1', 'G1', 'H1', 'I1', 'J1', 'K1', 'L1', 'M1'];
    let border = {
        top: { style: 'thin' },
        left: { style: 'thin' },
        bottom: { style: 'thin' },
        right: { style: 'thin' }
    };

    header.forEach((item, index) => {
        worksheet.getCell(item).border = border;
        worksheet.getCell(item).alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
    });

    let startRow = 2;
    if (datas?.data) {
        datas.data.forEach((item, index) => {
            var StartPeriodDate = item.StartPeriodDate ? new Date(parseInt(item.StartPeriodDate.substring(6, 13) + '000000')).toLocaleDateString("id") : '-';
            var EndPeriodDate = item.EndPeriodDate ? new Date(parseInt(item.EndPeriodDate.substring(6, 13) + '000000')).toLocaleDateString("id") : '-';
            var CreatedDate = item.CreatedDate == null ? "-" : dateToString(item.CreatedDate)
            var ApprovedDate = item.ApprovedDate == null ? "-" : dateToString(item.ApprovedDate)
            var AcknowledgeDate = item.AcknowledgeDate == null ? "-" : dateToString(item.AcknowledgeDate)
            worksheet.addRow([++index, item.Name, item.Type, StartPeriodDate, EndPeriodDate, CreatedDate, item.CreatedBy, item.InitiatedBy, ApprovedDate, item.ApprovedBy, AcknowledgeDate, item.AcknowledgeBy, item.Status]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            worksheet.getCell('E' + startRow).border = border;
            worksheet.getCell('F' + startRow).border = border;
            worksheet.getCell('G' + startRow).border = border;
            worksheet.getCell('H' + startRow).border = border;
            worksheet.getCell('I' + startRow).border = border;
            worksheet.getCell('J' + startRow).border = border;
            worksheet.getCell('K' + startRow).border = border;
            worksheet.getCell('L' + startRow).border = border;
            worksheet.getCell('M' + startRow).border = border;
            startRow++
        });
    }

    workbook.xlsx.writeBuffer().then(data => {
        const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
        saveAs(file, filename);
    });
}

$(function () {
    GetIndustryStock();
    GetItemCategories();

    $table.DataTable({
        ajax: {
            url: '/SVT/StrategicVendorsDatatable',
            type: "POST",
            dataType: "json",
            data: function (d) {
                if (urlParams.has("Search")) {
                    d.search.value = urlParams.get('Search');
                }
                console.log("data nih", d)

                return {
                    draw: d.draw,
                    start: d.start,
                    length: d.length,
                    search: d.search,
                    columns: d.columns,
                    orders: d.order,
                    filters: [
                        {
                            name: "ShowAll",
                            value: $('#showAll').prop('checked') ? true : false
                        },
                        {
                            name: "Status",
                            value: urlParams.get('Status')
                        }
                    ]
                }
            }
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
                                className: 'btn btn-warning add-new',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-plus"></i> Add Potential Strategic Vendor</span>',
                            },
                            {
                                //extend: 'excel',
                                //title: 'Vendor List',
                                //customize: function (xlsx) {
                                //    var sheet = xlsx.xl.worksheets['sheet1.xml'];
                                //    $('c[r=A1] t', sheet).text('Master Strategic Vendor');
                                //    $('row:first c', sheet).attr('s', '2'); // first row is bold
                                //    $('row c', sheet).attr('s', '25');
                                //},
                                //exportOptions: {
                                //    columns: [0, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13]
                                //},
                                className: 'btn-outline',
                                text: '<span style="vertical-align: middle;"<i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                action: function (e, dt, node, config) {
                                    getAllVendorList();
                                }

                            }
                        ]
                    },
                ]

            }
        },
        processing: true,
        serverSide: true,
        fixedColumns: {
            leftColumns: 4
        },
        columns: [
            {
                data: 'Id', title: 'No', className: "text-center", width: "5%",
                render: function (data, type, row, meta) {
                    return meta.row + meta.settings._iDisplayStart + 1;
                }
            },
            {
                data: 'buttons',
                title: 'Action',
                halign: 'center',
                align: 'center',
                width: '20%',
                sortable: false,
                render: function (data, row, alldata) {
                    var buttons = "";
                    var btnEdit = "<button title='Edit' class='edit btn-outline' id='" + data + "'><i class='ti ti-pencil me-1'></i> </button>";
                    var btnRemove = "<button title='Delete' class='remove btn-outline' id='" + data + "'><i class='ti ti-trash me-1'></i> </button>";
                    var btnView = "<button title='View' class='view btn-outline' id='" + data + "'><i class='ti ti-eye me-1'></i> </button>";
                    var btnViewOriginal = "<button title='Original' class='viewOriginal btn-outline' id='" + data + "'><i class='ti ti-history me-1'></i> </button>";
                    var btnApprove = "<button title='Approval' class='approve btn-outline' id='" + data + "'><i class='ti ti-checklist me-1'></i> </button>";
                    var btnAcknowledge = "<button title='Acknowledge' class='acknowledge btn-outline' id='" + data + "'><i class='ti ti-checkup-list me-1'></i> </button>";
                    var exportExcel = "<button title='Export Excel' class='exportExcel btn-outline' id='" + data + "'><i class='fa fa-file-excel-o' style='padding-right:5px;'> </i> </button>";

                    //if (alldata.Status == "submitted") buttons += btnView;
                    if (alldata.Status == "new" || alldata.Status == "draft" || alldata.Status == "revise") {
                        buttons += btnEdit;
                        if (alldata.Status != "revise" && alldata.InitiatedBy != "system") buttons += btnRemove;
                    }
                    else if (alldata.Status == "acknowledged") buttons += btnEdit;
                    else if (alldata.Status == "approved") buttons += btnAcknowledge;
                    else if (alldata.Status == "submitted") buttons += btnApprove;
                    else buttons += btnView;

                    if (alldata.Status != "new") buttons += btnViewOriginal;

                    var elm = ["<div class='d-flex justify-content-center gap-2'>", buttons, exportExcel, "</div>"];
                    //return elm.join(" ");
                    return data;
                }
            },
            {
                data: 'Status', title: 'Status', class: 'text-center', sortable: true, switchable: false,
                render: function (data, row) {
                    let s = "secondary";
                    if (data == 'completed') s = "success";
                    if (data == 'approved') s = "info";
                    if (data == 'submitted') s = "primary";
                    if (data == 'acknowledged') s = "primary";
                    if (data == 'need approval') s = "warning";
                    if (data == 'need acknowledgement') s = "warning";
                    if (data == 'revise') s = "danger";

                    return `<span class='badge bg-label-${s} me-1'>${data}</span>`;
                }
            },
            { data: 'Name', title: 'Name', halign: 'center', align: 'left', sortable: true, switchable: false },
            { data: 'Type', title: 'Type', halign: 'center', align: 'left', sortable: false, switchable: false },
            {
                data: 'StartPeriodDate', title: 'Start', halign: 'center', align: 'left', sortable: true, switchable: false,
                render: function (data, row) {
                    return new Date(parseInt(data.substring(6, 13) + '000000')).toLocaleDateString("id");
                }
            },
            {
                data: 'EndPeriodDate', title: 'End', halign: 'center', align: 'left', sortable: true, switchable: false,
                render: function (data, row) {
                    return new Date(parseInt(data.substring(6, 13) + '000000')).toLocaleDateString("id");
                }
            },
            {
                data: 'CreatedDate',
                title: 'Created Date', halign: 'center', align: 'left', sortable: false, switchable: false,
                render: function (data, row) {
                    return data == null ? "-" : dateToString(data);
                }
            },
            //{ data: 'CreatedBy', title: 'Created By', halign: 'center', align: 'left', sortable: true, switchable: false },
            { data: 'InitiatedBy', title: 'Initiate By', halign: 'center', align: 'left', sortable: false, switchable: false },
            { data: 'UpdatedBy', title: 'Last Updated By', halign: 'center', align: 'left', sortable: false, switchable: false },
            {
                data: 'SubmitSRMDate', 
                title: `
    <div class="d-flex flex-column text-center">
        <div>Pureps/SRM</div>
        <div class="d-flex align-items-center justify-content-center" style="min-height: 1.5em;">
            <div class="text-center" style="min-width: 100px;">Submitted Date</div>
            <div class="border-start mx-2" style="height: 1.25em;"></div>
            <div class="text-center" style="min-width: 100px;">Submitted By</div>
        </div>
    </div>`,
                halign: 'center', align: 'left', sortable: false, switchable: false,
                render: function (data, row, alldata) {
                    const date = data == null ? "-" : dateToString(data);
                    const submitBy = alldata.SubmitSRMBy == null ? "-" : alldata.SubmitSRMBy;

                    return `
        <div class="d-flex align-items-center justify-content-center" style="min-height: 1.5em;">
            <div class="text-center" style="min-width: 100px;">${date}</div>
            <div class="border-start mx-2" style="height: 1.25em;"></div>
            <div class="text-center" style="min-width: 100px;">${submitBy}</div>
        </div>`;
                }

            },
            {
                data: 'ApprovedDate',
                title: `
        <div class="d-flex flex-column text-center">
            <div>Direct Superior</div>
            <div class="d-flex align-items-center justify-content-center" style="min-height: 1.5em;">
                <div class="text-center" style="min-width: 100px;">Approved Date</div>
                <div class="border-start mx-2" style="height: 1.25em;"></div>
                <div class="text-center" style="min-width: 100px;">Approved By</div>
            </div>
        </div>`,
                halign: 'center',
                align: 'left',
                sortable: false,
                switchable: false,
                render: function (data, row, alldata) {
                    const date = data == null ? "-" : dateToString(data);
                    const by = alldata.ApprovedBy == null ? "-" : alldata.ApprovedBy;

                    return `
            <div class="d-flex align-items-center justify-content-center" style="min-height: 1.5em;">
                <div class="text-center" style="min-width: 100px;">${date}</div>
                <div class="border-start mx-2" style="height: 1.25em;"></div>
                <div class="text-center" style="min-width: 100px;">${by}</div>
            </div>`;
                }
            },
            {
                data: 'AcknowledgeDate',
                title: `
        <div class="d-flex flex-column text-center">
            <div>Branch/Site/HO Management</div>
            <div class="d-flex align-items-center justify-content-center" style="min-height: 1.5em;">
                <div class="text-center" style="min-width: 100px;">Acknowledge Date</div>
                <div class="border-start mx-2" style="height: 1.25em;"></div>
                <div class="text-center" style="min-width: 100px;">Acknowledge By</div>
            </div>
        </div>`,
                halign: 'center',
                align: 'left',
                sortable: false,
                switchable: false,
                render: function (data, row, alldata) {
                    const date = data == null ? "-" : dateToString(data);
                    const by = alldata.AcknowledgeBy == null ? "-" : alldata.AcknowledgeBy;

                    return `
            <div class="d-flex align-items-center justify-content-center" style="min-height: 1.5em;">
                <div class="text-center" style="min-width: 100px;">${date}</div>
                <div class="border-start mx-2" style="height: 1.25em;"></div>
                <div class="text-center" style="min-width: 100px;">${by}</div>
            </div>`;
                }
            }

        ],
        initComplete: function () {
            let table = this.api();

            // Find the DataTables filter container and append the checkbox
            let filterContainer = $('.dt-search');
            console.log(filterContainer);
            filterContainer.append(`
            <label style="margin-left:10px;width: 200px">
                <input type="checkbox" id="showAll"> Show All           
            </label>
        `);

            // Add event listener to filter based on checkbox
            $('#showAll').on('change', function () {
                let checked = $(this).prop('checked');
                table.column(2).search(checked ? 'Yes' : '', true, false).draw();
            });

            const ShowAll = urlParams.get('ShowAll');

            $('#showAll').prop('checked', ShowAll == "true");
            table.column(2).search($('#showAll').prop('checked') ? 'Yes' : '', true, false).draw();
        }
    })

    // Edit record
    $table.on('click', 'td button.edit', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        location.href = "/SVT/StrategicVendorDetails?Id=" + parseInt(Id);
    });

    $table.on('click', 'td button.view', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        location.href = "/SVT/StrategicVendorDetailsView?Id=" + parseInt(Id);
    });

    $table.on('click', 'td button.viewOriginal', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        location.href = "/SVT/StrategicVendorDetails?Id=" + parseInt(Id) + "&viewOriginal=true";
    });

    $table.on('click', 'td button.acknowledge', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        location.href = "/SVT/StrategicVendorDetailsAck?Id=" + parseInt(Id);
    });

    $table.on('click', 'td button.approve', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        location.href = "/SVT/StrategicVendorDetailsAppr?Id=" + parseInt(Id);
    });

    $table.on('click', 'td button.exportExcel', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        $.ajax({
            type: 'GET',
            url: "/SVT/GetAssessmentById?Id=" + parseInt(Id),
            success: function (data) {
                exportExcelJS('Strategic Vendor.xlsx', 'Strategic Vendor', data);
            }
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
        var url = '/SVT/StrategicVendorsCreate';
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            bindForm(this);
        });
    });

    //export excel index
    $(".export-excel").on("click", async function (e) {
        let url = $('#dt-search-0').val() == '' ? '/SVT/GetStrategicVendors' : '/SVT/GetStrategicVendors?name=' + $('#dt-search-0').val();
        $.ajax({
            type: 'GET',
            url: url, 
            success: function (data) {
                console.log(data) 
                //let setData = data ? setAllSV(data) : [];
                //if (setData.length > 0) {
                //    exportExcelIndex("Strategic Vendors.xlsx", 'Strategic Vendors', setData);
                //}
            }
        });
    });

    function setAllSV(datas) {
        let value = [];
        datas.forEach((item, index) => {
            value.push({
                "no": index + 1,
                "name": item.Name,
                "type": item.Category,
                "start": item.Category,
                "end": item.Category,
                "created_date": item.Category,
                "created_by": item.Category,
                "initiate_by": item.Category,
                "approved_date": item.Category,
                "approved_by": item.Category,
                "acknowledge_date": item.Category,
                "acknowledge_by": item.Category,
                "status": item.Category,
            });
        });

        return value;
    }

    async function exportExcelIndex(filename, sheetname, datas) {
        const workbook = new ExcelJS.Workbook();
        // set properties of workbook
        workbook.creator = 'PT Trakindo Utama';
        workbook.created = new Date();
        workbook.modified = new Date();

        // add a new worksheet to workbook variable
        const worksheet = workbook.addWorksheet(sheetname);

        worksheet.getCell('A1').value = "No";
        worksheet.getCell('B1').value = "Name";
        worksheet.getCell('C1').value = "Type";
        worksheet.getCell('D1').value = "Start";
        worksheet.getCell('E1').value = "End";
        worksheet.getCell('F1').value = "Created Date";
        worksheet.getCell('G1').value = "Created By";
        worksheet.getCell('H1').value = "Initiate By";
        worksheet.getCell('I1').value = "Approved Date";
        worksheet.getCell('J1').value = "Approved By";
        worksheet.getCell('K1').value = "Acknowledge Date";
        worksheet.getCell('L1').value = "Acknowledge By";
        worksheet.getCell('M1').value = "Status";
        worksheet.getColumn('B').width = 30;

        let header = ['A1', 'B1', 'C1', 'D1', 'E1', 'F1', 'G1', 'H1', 'I1', 'J1', 'K1', 'L1', 'M1'];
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
        datas.forEach((item, index) => {
            worksheet.addRow([item.no, item.name, item.category]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            worksheet.getCell('E' + startRow).border = border;
            worksheet.getCell('F' + startRow).border = border;
            worksheet.getCell('G' + startRow).border = border;
            worksheet.getCell('H' + startRow).border = border;
            worksheet.getCell('I' + startRow).border = border;
            worksheet.getCell('J' + startRow).border = border;
            worksheet.getCell('K' + startRow).border = border;
            worksheet.getCell('L' + startRow).border = border;
            worksheet.getCell('M' + startRow).border = border;
            startRow++
        });

        workbook.xlsx.writeBuffer().then(data => {
            const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
            saveAs(file, filename);
        });
    }

    function setDataHeader(data) {
        let result = [];
        if (data?.Assessment) {
            let start = new Date(parseInt(data.Assessment.StartPeriodDate.substring(6, 13) + '000000')).toLocaleDateString();
            let end = new Date(parseInt(data.Assessment.EndPeriodDate.substring(6, 13) + '000000')).toLocaleDateString();
            let created_date = data.Assessment.CreatedDate == null ? "-" : dateToString(data.Assessment.CreatedDate);
            let approved_date = data.Assessment.ApprovedDate == null ? "-" : dateToString(data.Assessment.ApprovedDate);
            let acknowledge_date = data.Assessment.AcknowledgeDate == null ? "-" : dateToString(data.Assessment.AcknowledgeDate);
            result = [data.Assessment.Name, data.Assessment.Type, start, end, created_date, data.Assessment.CreatedBy, data.Assessment.InitiatedBy, approved_date, data.Assessment.ApprovedBy, acknowledge_date, data.Assessment.AcknowledgeBy, data.Assessment.Status]
        }

        return result;
    }

    function setDataDetails(data) {
        let result = [];
        let USDollar = new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD',
        });
        if (data?.Vendors) {
            data.Vendors.forEach((item, index) => {
                let no = index + 1;
                let evaluation = item.TotalScore >= 10 ? 'Yes' : 'No';
                let category = itemCategories[item.RCAIC] == undefined ? '' : itemCategories[item.RCAIC];
                let IndustryCode = industriStock[item.IndustryCode] == undefined ? '' : industriStock[item.IndustryCode];

                //itemCategories.forEach((category, i) => {
                //    itemcategory = category.score == item.RCAIC ? category.description : '';
                //})

                let category_transaction = ''
                if (item.TransactionCategory == 'trade') {
                    category_transaction = 'Trade'
                } else if (item.TransactionCategory == 'nonTrade') {
                    category_transaction = 'Non Trade'
                }
                
                result.push({
                    "no": no,
                    "vendor_id": item.VendorId,
                    "vendor_name": item.Name,
                    "yearly": USDollar.format(item.TransactionAmount),
                    "category_transaction": category_transaction,
                    "category_industry": IndustryCode,
                    "safety": item.RCASafety,
                    "score": item.RCAScore,
                    "no_of_line_item": item.RCAOLI,
                    "line_item_desc": item.RCAOLIDesc,
                    "score2": item.RCAOLIScore,
                    "spending_level": item.RCASL,
                    "score3": item.RCASLScore,
                    "item_category": category,
                    "score4": item.RCAICScore,
                    "branch_usage": item.RCABU,
                    "usage_desc": item.RCABUDesc,
                    "score5": item.RCABUScore,
                    "total_score": item.TotalScore,
                    "risk_assesment": item.RiskAssessment,
                    "evaluation": evaluation,
                });
            })
        }

        return result;
    }

    async function exportExcelJS(filename, sheetname, datas) {
        let dataHeader = await setDataHeader(datas);
        let dataDetails = await setDataDetails(datas);
        filename = dataHeader[0] + '.xlsx';

        const workbook = new ExcelJS.Workbook();
        // set properties of workbook
        workbook.creator = 'PT Trakindo Utama';
        workbook.created = new Date();
        workbook.modified = new Date();

        // add a new worksheet to workbook variable
        const worksheet = workbook.addWorksheet(sheetname);

        let border = {
            top: { style: 'thin' },
            left: { style: 'thin' },
            bottom: { style: 'thin' },
            right: { style: 'thin' }
        };

        worksheet.getColumn('A').width = 40;
        worksheet.getColumn('B').width = 20;
        worksheet.getColumn('C').width = 40;
        worksheet.getColumn('D').width = 40;
        worksheet.getColumn('E').width = 40;
        worksheet.getColumn('F').width = 40;
        worksheet.getColumn('G').width = 15;
        worksheet.getColumn('H').width = 15;
        worksheet.getColumn('I').width = 20;
        worksheet.getColumn('J').width = 40;
        worksheet.getColumn('K').width = 20;
        worksheet.getColumn('L').width = 40;
        worksheet.getColumn('M').width = 10;
        worksheet.getColumn('N').width = 40;
        worksheet.getColumn('O').width = 10;
        worksheet.getColumn('P').width = 20;
        worksheet.getColumn('Q').width = 20;
        worksheet.getColumn('R').width = 10;
        worksheet.getColumn('S').width = 15;
        worksheet.getColumn('T').width = 20;
        worksheet.getColumn('U').width = 20;

        //set Header table 1
        let header = ['A1', 'B1', 'C1', 'D1', 'E1', 'F1', 'G1', 'H1', 'I1', 'J1', 'K1', 'L1'];
        worksheet.getCell('A1').value = "Name";
        worksheet.getCell('B1').value = "Type";
        worksheet.getCell('C1').value = "Start";
        worksheet.getCell('D1').value = "End";
        worksheet.getCell('E1').value = "Created Date";
        worksheet.getCell('F1').value = "Created By";
        worksheet.getCell('G1').value = "Initiate";
        worksheet.getCell('H1').value = "Approved Date";
        worksheet.getCell('I1').value = "Approved By";
        worksheet.getCell('J1').value = "Acknowledge Date";
        worksheet.getCell('K1').value = "Acknowledge By";
        worksheet.getCell('L1').value = "Status";
        //worksheet.getColumn('B').width = 40;

        let dataTable1 = ['A2', 'B2', 'C2', 'D2', 'E2', 'F2', 'G2', 'H2', 'I2', 'J2', 'K2', 'L2'];
        worksheet.addRow(dataHeader);

        //add row #3 blank
        worksheet.addRow([]);

        //set Border
        header.forEach((item, index) => {
            worksheet.getCell(item).border = border;
            worksheet.getCell(item).alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
        });
        dataTable1.forEach((item, index) => {
            worksheet.getCell(item).border = border;
            worksheet.getCell(item).alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
        });

        //create header table 2
        worksheet.mergeCells('A4:A5');
        worksheet.getCell('A4').value = "No";
        worksheet.mergeCells('B4:B5');
        worksheet.getCell('B4').value = "Vendor Id";
        worksheet.mergeCells('C4:C5');
        worksheet.getCell('C4').value = "Vendor Name";
        worksheet.mergeCells('D4:D5');
        worksheet.getCell('D4').value = "Yearly Transaction (USD)";
        worksheet.mergeCells('E4:E5');
        worksheet.getCell('E4').value = "Category Transaction";
        worksheet.mergeCells('F4:F5');
        worksheet.getCell('F4').value = "category / Industry Stock";
        worksheet.mergeCells('G4:R4');
        worksheet.getCell('G4').value = "Risk Category Assessment";
        worksheet.getCell('G4').alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
        worksheet.getCell('G5').value = "Safety";
        worksheet.getCell('H5').value = "Score";
        worksheet.getCell('I5').value = "No Of Line Item";
        worksheet.getCell('J5').value = "Line Item Description";
        worksheet.getCell('K5').value = "Score";
        worksheet.getCell('L5').value = "Spending Level";
        worksheet.getCell('M5').value = "Score";
        worksheet.getCell('N5').value = "Item Category";
        worksheet.getCell('O5').value = "Score";
        worksheet.getCell('P5').value = "Branch Usage";
        worksheet.getCell('Q5').value = "Usage Description";
        worksheet.getCell('R5').value = "Score";
        worksheet.mergeCells('S4:S5');
        worksheet.getCell('S4').value = "Total Score";
        worksheet.mergeCells('T4:T5');
        worksheet.getCell('T4').value = "Risk Assessment";
        worksheet.mergeCells('U4:U5');
        worksheet.getCell('U4').value = "Evaluation Needed ?";

        //create border header table 2
        let borderHeader2 = ['A4:A5', 'B4:B5', 'C4:C5', 'D4:D5', 'E4:E5', 'F4:F5', 'G4:R4', 'G5', 'H5', 'I5', 'J5', 'K5', 'L5', 'M5', 'N5', 'O5', 'P5', 'Q5', 'R5', 'S4:S5', 'T4:T5', 'U4:U5'];
        borderHeader2.forEach((item, index) => {
            worksheet.getCell(item).border = border;
            worksheet.getCell(item).alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
        })

        //add data table 2
        let startRow = 6;
        dataDetails.forEach((item, index) => {
            worksheet.addRow([item.no, item.vendor_id, item.vendor_name, item.yearly, item.category_transaction, item.category_industry, item.safety, item.score, item.no_of_line_item, item.line_item_desc, item.score2, item.spending_level, item.score3, item.item_category, item.score4, item.branch_usage, item.usage_desc, item.score5, item.total_score, item.risk_assesment, item.evaluation]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            worksheet.getCell('D' + startRow).alignment = {horizontal: 'right', wrapText: true };
            worksheet.getCell('E' + startRow).border = border;
            worksheet.getCell('E' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('F' + startRow).border = border;
            worksheet.getCell('G' + startRow).border = border;
            worksheet.getCell('G' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('H' + startRow).border = border;
            worksheet.getCell('H' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('I' + startRow).border = border;
            worksheet.getCell('I' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('J' + startRow).border = border;
            worksheet.getCell('J' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('K' + startRow).border = border;
            worksheet.getCell('K' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('L' + startRow).border = border;
            worksheet.getCell('L' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('M' + startRow).border = border;
            worksheet.getCell('M' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('N' + startRow).border = border;
            worksheet.getCell('N' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('O' + startRow).border = border;
            worksheet.getCell('O' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('P' + startRow).border = border;
            worksheet.getCell('P' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('Q' + startRow).border = border;
            worksheet.getCell('Q' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('R' + startRow).border = border;
            worksheet.getCell('R' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('S' + startRow).border = border;
            worksheet.getCell('S' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('T' + startRow).border = border;
            worksheet.getCell('T' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('U' + startRow).border = border;
            worksheet.getCell('U' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('U' + startRow).fill = item.evaluation == 'Yes' ? { type: "pattern", pattern: "solid", fgColor: { argb: "008000" } } : { type: "pattern", pattern: "solid", fgColor: { argb: "ff0000" } };
            startRow++
        });

        workbook.xlsx.writeBuffer().then(data => {
            const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
            saveAs(file, filename);
        });
    }
 
});
