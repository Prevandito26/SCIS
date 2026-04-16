var $table = $('#table-performance-vendors');
const urlParams = new URLSearchParams(window.location.search);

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

function getAllPerformanceVendor() {
    var cari = $('#dt-search-0').val();

    $.ajax({
        url: '/SVT/PerformanceVendorsDatatable',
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
            exportPerformanceVendor('Performance Vendor.xlsx', 'Performance Vendor', result)
        },
    });
}

async function exportPerformanceVendor(filename, sheet, datas) {
    const workbook = new ExcelJS.Workbook();

    // set properties of workbook
    workbook.creator = 'PT Trakindo Utama';
    workbook.created = new Date();
    workbook.modified = new Date();

    // add a new worksheet to workbook variable
    const worksheet = workbook.addWorksheet(sheet);

    worksheet.getCell('A1').value = "No";
    worksheet.getCell('B1').value = "Name";
    worksheet.getCell('C1').value = "Start";
    worksheet.getCell('D1').value = "End";
    worksheet.getCell('E1').value = "Created Date";
    worksheet.getCell('F1').value = "Created By";
    worksheet.getCell('G1').value = "Initiate By";
    worksheet.getCell('H1').value = "Status";

    worksheet.getColumn('B').width = 40;
    worksheet.getColumn('C').width = 20;
    worksheet.getColumn('D').width = 20;
    worksheet.getColumn('E').width = 20;
    worksheet.getColumn('F').width = 20;
    worksheet.getColumn('G').width = 20;
    worksheet.getColumn('H').width = 20;

    let header = ['A1', 'B1', 'C1', 'D1', 'E1', 'F1', 'G1', 'H1'];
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
            //var ApprovedDate = item.ApprovedDate == null ? "-" : dateToString(item.ApprovedDate)
            //var AcknowledgeDate = item.AcknowledgeDate == null ? "-" : dateToString(item.AcknowledgeDate)
            worksheet.addRow([++index, item.Name, StartPeriodDate, EndPeriodDate, CreatedDate, item.CreatedBy, item.InitiatedBy, item.Status]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            worksheet.getCell('E' + startRow).border = border;
            worksheet.getCell('F' + startRow).border = border;
            worksheet.getCell('G' + startRow).border = border;
            worksheet.getCell('H' + startRow).border = border;
            startRow++
        });
    }

    workbook.xlsx.writeBuffer().then(data => {
        const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
        saveAs(file, filename);
    });
}

$(function () {
    GetItemCategories();
    GetIndustryStock();
    $table.DataTable({
        ajax: {
            url: '/SVT/PerformanceVendorsDatatable',
            type: "POST",
            dataType: "json",
            data: function (d) {
                return {
                    draw: d.draw,
                    start: d.start,
                    length: d.length,
                    search: d.search,
                    columns: d.columns,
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
                                //extend: 'excel',
                                //customize: function (xlsx) {
                                //    var sheet = xlsx.xl.worksheets['sheet1.xml'];
                                //    $('c[r=A1] t', sheet).text('Master Performance Vendors');
                                //    $('row:first c', sheet).attr('s', '2'); // first row is bold
                                //    $('row c', sheet).attr('s', '25');
                                //},
                                //exportOptions: {
                                //    columns: [1, 2, 3, 4, 5, 6, 7]
                                //},
                                className: 'btn-outline',
                                text: '<span style="vertical-align: middle;"<i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                action: function (e, dt, node, config) {
                                    getAllPerformanceVendor();
                                }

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
                data: 'buttons',
                title: 'Action',
                render: function (data) {
                    return data;
                }
            },
            { data: 'Name', title: 'Name', halign: 'center', align: 'left', sortable: true, switchable: false },
            //{ data: 'Type', title: 'Type', halign: 'center', align: 'left', sortable: true, switchable: false },
            {
                data: 'StartPeriodDate', title: 'Start', halign: 'center', align: 'left', sortable: false, switchable: false,
                render: function (data, row) {
                    return new Date(parseInt(data.substring(6, 13) + '000000')).toLocaleDateString();
                }
            },
            {
                data: 'EndPeriodDate', title: 'End', halign: 'center', align: 'left', sortable: false, switchable: false,
                render: function (data, row) {
                    return new Date(parseInt(data.substring(6, 13) + '000000')).toLocaleDateString();
                }
            },
            {
                data: 'CreatedDate',
                title: 'Created Date', halign: 'center', align: 'left', sortable: true, switchable: false,
                render: function (data, row) {
                    return data == null ? "-" : dateToString(data);
                }
            },
            { data: 'CreatedBy', title: 'Created By', halign: 'center', align: 'left', sortable: true, switchable: false },
            { data: 'InitiatedBy', title: 'Initiate By', halign: 'center', align: 'left', sortable: true, switchable: false },
            //{
            //    data: 'ApprovedDate', title: 'Approved Date', halign: 'center', align: 'left', sortable: true, switchable: false,
            //    render: function (data, row) {
            //        return data == null ? "-" : dateToString(data);
            //    }
            //},
            //{ data: 'ApprovedBy', title: 'Approved By', halign: 'center', align: 'left', sortable: true, switchable: false },
            //{
            //    field: 'AcknowledgeDate', title: 'Acknowledge Date', halign: 'center', align: 'left', sortable: true, switchable: false,
            //    render: function (data, row, alldata) {
            //        return alldata.AcknowledgeDate == null ? "-" : dateToString(alldata.AcknowledgeDate);
            //    }
            //},
            //{ data: 'AcknowledgeBy', title: 'Acknowledge By', halign: 'center', align: 'left', sortable: true, switchable: false },
            {
                data: 'Status', title: 'Status', sortable: true, switchable: false,
                render: function (data, row) {
                    return `<span class='badge bg-label-success me-1'>${data}</span>`;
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
    //$table.on('click', 'td button.edit', function (e) {
    //    e.stopPropagation();
    //    let Id = e.target.id;
    //    $(".editBranchRecord").attr("href", `/SVT/StrategicVendorDetails/${Id}`).trigger("click");
    //});
    $table.on('click', 'td button.edit', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        location.href = "/SVT/VendorPerformanceReviewDetails?Id=" + parseInt(Id);
    });

    $table.on('click', 'td button.view', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        location.href = "/SVT/VendorPerformanceReviewDetailsView?Id=" + parseInt(Id);
    });

    // Delete a record
    $table.on('click', 'td button.remove', function (e) {
        e.stopPropagation();
        let Id = e.target.id;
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

    //export excel index
    $(".export-excel").on("click", async function (e) {
        let url = $('#dt-search-0').val() == '' ? '/SVT/GetPerformanceVendors' : '/SVT/GetPerformanceVendors?Name=' + $('#dt-search-0').val();
        $.ajax({
            type: 'GET',
            url: url,
            success: function (data) {
                console.log(data)
                //let setData = data ? setAllPV(data) : [];
                //if (setData.length > 0) {
                //    exportExcelIndex("Performance Vendors.xlsx", 'Performance Vendors', setData);
                //}
            }
        });
    });

    function setAllPV(datas) {
        let value = [];
        datas.forEach((item, index) => {
            value.push({
                "no": index + 1,
                "name": item.Name,
                "start": item.Category,
                "end": item.Category,
                "created_date": item.Category,
                "created_by": item.Category,
                "initiate_by": item.Category,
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
        worksheet.getCell('C1').value = "Start";
        worksheet.getCell('D1').value = "End";
        worksheet.getCell('E1').value = "Created Date";
        worksheet.getCell('F1').value = "Created By";
        worksheet.getCell('G1').value = "Initiate By";
        worksheet.getCell('H1').value = "Status";
        worksheet.getColumn('B').width = 30;

        let header = ['A1', 'B1', 'C1', 'D1', 'E1', 'F1', 'G1', 'H1'];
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
            startRow++
        });

        workbook.xlsx.writeBuffer().then(data => {
            const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
            saveAs(file, filename);
        });
    }

    $table.on('click', 'td button.exportExcel', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        $.ajax({
            type: 'GET',
            url: "/SVT/GetAssessmentById?Id=" + parseInt(Id),
            success: function (data) {
                console.log(data)
                exportExcelJS('Performance Vendors.xlsx', 'Performance Vendors', data);
            }
        });
    });

    function setDataHeader(data) {
        let result = [];
        if (data?.Assessment) {
            let start = new Date(parseInt(data.Assessment.StartPeriodDate.substring(6, 13) + '000000')).toLocaleDateString();
            let end = new Date(parseInt(data.Assessment.EndPeriodDate.substring(6, 13) + '000000')).toLocaleDateString();
            let created_date = data.Assessment.CreatedDate == null ? "-" : dateToString(data.Assessment.CreatedDate);
            let approved_date = data.Assessment.ApprovedDate == null ? "-" : dateToString(data.Assessment.ApprovedDate);
            let acknowledge_date = data.Assessment.AcknowledgeDate == null ? "-" : dateToString(data.Assessment.AcknowledgeDate);
            result = [data.Assessment.Name, start, end, created_date, data.Assessment.CreatedBy, data.Assessment.InitiatedBy, data.Assessment.Status]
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

                let category_transaction = ''
                if (item.TransactionCategory == 'trade') {
                    category_transaction = 'Trade'
                } else if (item.TransactionCategory == 'nonTrade') {
                    category_transaction = 'Non Trade'
                }

                let performance_ev_date = item.VPREvaluateDate == null ? "-" : dateToString(data.Assessment.CreatedDate);

                result.push({
                    "no": no,
                    "vendor_id": item.VendorId,
                    "vendor_name": item.Name,
                    "yearly": USDollar.format(item.TransactionAmount),
                    "category_transaction": category_transaction,
                    "category_industry": IndustryCode,
                    "vpr_score": item.VPRScore,
                    "performance_ev_date": performance_ev_date,
                    "result": item.VPRResult,
                    "remarks": `=HYPERLINK("${item.VPRFile}", "VPR File")`,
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
        workbook.creator = 'Babatunde Adelabu';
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

        worksheet.getColumn('K').width = 15;
        worksheet.getColumn('L').width = 15;
        worksheet.getColumn('M').width = 20;
        worksheet.getColumn('N').width = 40;
        worksheet.getColumn('O').width = 20;
        worksheet.getColumn('P').width = 40;
        worksheet.getColumn('Q').width = 10;
        worksheet.getColumn('R').width = 40;
        worksheet.getColumn('S').width = 10;
        worksheet.getColumn('T').width = 20;
        worksheet.getColumn('U').width = 20;
        worksheet.getColumn('V').width = 10;
        worksheet.getColumn('W').width = 15;
        worksheet.getColumn('X').width = 20;
        worksheet.getColumn('Y').width = 20;

        //set Header table 1
        let header = ['A1', 'B1', 'C1', 'D1', 'E1', 'F1', 'G1'];
        worksheet.getCell('A1').value = "Name";
        worksheet.getCell('B1').value = "Start";
        worksheet.getCell('C1').value = "End";
        worksheet.getCell('D1').value = "Created Date";
        worksheet.getCell('E1').value = "Created By";
        worksheet.getCell('F1').value = "Initiate";
        worksheet.getCell('G1').value = "Status";
        //worksheet.getColumn('B').width = 40;

        let dataTable1 = ['A2', 'B2', 'C2', 'D2', 'E2', 'F2', 'G2'];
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

        worksheet.mergeCells('G4:J4');
        worksheet.getCell('G4').value = "Vendor Performance Report";
        worksheet.getCell('G4').alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
        worksheet.getCell('G5').value = "Score";
        worksheet.getCell('H5').value = "Performance Evaluation Date";
        worksheet.getCell('I5').value = "Result";
        worksheet.getCell('J5').value = "VPR File";

        worksheet.mergeCells('K4:V4');
        worksheet.getCell('K4').value = "Risk Category Assessment";
        worksheet.getCell('K4').alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
        worksheet.getCell('K5').value = "Safety";
        worksheet.getCell('L5').value = "Score";
        worksheet.getCell('M5').value = "No Of Line Item";
        worksheet.getCell('N5').value = "Line Item Description";
        worksheet.getCell('O5').value = "Score";
        worksheet.getCell('P5').value = "Spending Level";
        worksheet.getCell('Q5').value = "Score";
        worksheet.getCell('R5').value = "Item Category";
        worksheet.getCell('S5').value = "Score";
        worksheet.getCell('T5').value = "Branch Usage";
        worksheet.getCell('U5').value = "Usage Description";
        worksheet.getCell('V5').value = "Score";
        worksheet.mergeCells('W4:W5');
        worksheet.getCell('W4').value = "Total Score";
        worksheet.mergeCells('X4:X5');
        worksheet.getCell('X4').value = "Risk Assessment";
        worksheet.mergeCells('Y4:Y5');
        worksheet.getCell('Y4').value = "Evaluation Needed ?";

        //create border header table 2
        let borderHeader2 = ['A4:A5', 'B4:B5', 'C4:C5', 'D4:D5', 'E4:E5', 'F4:F5', 'G4:J5', 'G5', 'H5', 'I5', 'J5', 'K4:V4', 'K5', 'L5', 'M5', 'N5', 'O5', 'P5', 'Q5', 'R5', 'S5', 'T5', 'U5', 'V5', 'W4:W5', 'X4:X5', 'Y4:Y5'];
        borderHeader2.forEach((item, index) => {
            worksheet.getCell(item).border = border;
            worksheet.getCell(item).alignment = { vertical: 'middle', horizontal: 'center', wrapText: true };
        })

        //add data table 2
        let startRow = 6;
        dataDetails.forEach((item, index) => {
            worksheet.addRow([item.no, item.vendor_id, item.vendor_name, item.yearly, item.category_transaction, item.category_industry, item.vpr_score, item.performance_ev_date, item.result, item.remarks, item.safety, item.score, item.no_of_line_item, item.line_item_desc, item.score2, item.spending_level, item.score3, item.item_category, item.score4, item.branch_usage, item.usage_desc, item.score5, item.total_score, item.risk_assesment, item.evaluation]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            worksheet.getCell('D' + startRow).alignment = { horizontal: 'right', wrapText: true };
            worksheet.getCell('E' + startRow).border = border;
            worksheet.getCell('E' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('F' + startRow).border = border;

            worksheet.getCell('G' + startRow).border = border;
            worksheet.getCell('H' + startRow).border = border;
            worksheet.getCell('I' + startRow).border = border;
            worksheet.getCell('J' + startRow).border = border;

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
            worksheet.getCell('V' + startRow).border = border;
            worksheet.getCell('V' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('W' + startRow).border = border;
            worksheet.getCell('W' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('X' + startRow).border = border;
            worksheet.getCell('X' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('Y' + startRow).border = border;
            worksheet.getCell('Y' + startRow).alignment = { horizontal: 'center', wrapText: true };
            worksheet.getCell('Y' + startRow).fill = item.evaluation == 'Yes' ? { type: "pattern", pattern: "solid", fgColor: { argb: "008000" } } : { type: "pattern", pattern: "solid", fgColor: { argb: "ff0000" } };
            startRow++
        });

        workbook.xlsx.writeBuffer().then(data => {
            const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
            saveAs(file, filename);
        });
    }


});
