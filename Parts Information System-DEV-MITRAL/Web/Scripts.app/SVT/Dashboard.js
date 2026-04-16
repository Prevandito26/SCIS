var $tableStrategicVendor = $('#table-strategic-vendors');
var $tableStrategicVendorIncomplete = $('#table-strategic-vendors-incomplete');
var $tablePerformanceVendor = $('#table-performance-vendors');
var $tablePerformanceVendorIncomplete = $('#table-performance-vendors-incomplete');

function callAreaChangefunc(val) {
    var areaSelect = $('#Area').val()
    if (areaSelect.length == 0) return false
    $.ajax({
        type: "GET",
        url: "/SVT/GetRegions?areaCode=" + areaSelect,
        dataType: "json",
        success: function (data) {
            var datas = []
            var items = '';
            $.each(data, function (i, region) {
                items += "<option value='" + region.Value + "'>" + region.Text + "</option>";
                datas.push({id: region.Value, text: region.Text})
            });
            $('#regionoptions').html(items);
            $('#regionoptions').multiselect('refresh');
            //$('#regionoptions').html('').select2(
            //    {
            //        data: datas
            //    }
            //);
        }
    });
}

function callRegionChangefunc(val) {
    var regionSelect = $('#regionoptions').val()

    if (regionSelect.length == 0) return false
    $.ajax({
        type: "GET",
        url: "/SVT/GetBranchesByRegionCode?regionCode=" + regionSelect,
        dataType: "json",
        success: function (data) {
            var datas = []
            var items = '';
            $.each(data, function (i, branch) {
                items += "<option value='" + branch.Value + "'>" + branch.Text + "</option>";
                datas.push({ id: branch.Value, text: branch.Text })
            });
            $('#branchoptions').html(items);
            $('#branchoptions').multiselect('refresh');
            //$('#branchoptions').html('').select2(
            //    {
            //        data: datas
            //    }
            //);
        }
    });
}

function SendAllReminder(Type){
    Swal.fire({ title: "Confirmation", icon: "question", text: "Are you sure want to send a reminder to all branches?", showCancelButton: true }).then((res) => {
        if (res.isConfirmed) {
            $.ajax({
                type: "POST",
                url: `/SVT/SendAllReminder?Type=${Type}`,
                dataType: "json",
                success: function (data) {
                    Swal.fire({ title: "Success", icon: "success", text: data.Msg })
                },
                error: function (data) {
                    Swal.fire({ title: "Failed !", icon: "error", text: data.Msg })
                }
            });
        }
    })
}

function SendReminder(AssessmentId, BusinessArea, Branch, Type) {
    Swal.fire({ title: "Confirmation", icon: "question", text: `Are you sure want to send a reminder to branch ${Branch}?`, showCancelButton: true }).then((res) => {
        if (res.isConfirmed) {
            $.ajax({
                type: "POST",
                url: `/SVT/SendReminder?AssessmentId=${AssessmentId}&BusinessArea=${BusinessArea}&Branch=${Branch}&Type=${Type}`,
                dataType: "json",
                success: function (data) {
                    Swal.fire({ title: "Success", icon: "success", text: data.Msg })
                },
                error: function (data) {
                    Swal.fire({ title: "Failed !", icon: "error", text: data.Msg })
                }
            });
        }
    })
}

function initTable(table, url, columns, name) {
    table.DataTable({
        ajax: {
            url,
            type: "POST",
            dataType: "json",
            "data": function (d) {
                let formFilter = $("#filters-form").serializeArray();

                var grouped = formFilter.reduce((acc, item) => {
                    if (acc[item.name]) {
                        acc[item.name].push(item.value);
                    } else {
                        acc[item.name] = [item.value];
                    }
                    return acc;
                }, {});

                var resultArray = Object.entries(grouped).map(([key, values]) => {
                    return {
                        name: key,
                        value: values.join(',')
                    };
                });

                d.filters = resultArray;
            },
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
                                className: 'btn-outline',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                action: function (e, dt, node, config) {
                                    configExport(name);
                                }
                            }
                        ]
                    }
                ]

            }
        },
        processing: true,
        serverSide: true,
        columns
    })
}

function initTableSV(table, url, columns, name, filter = null) {
    const dt = table.DataTable({
        ajax: {
            url: url,
            type: "POST",
            dataType: "json",
            data: function (d) {
                let formFilter = $("#filters-form").serializeArray();
                d.filters = formFilter;
                d.search.value = d.search.value;
            },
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
                                class: 'form-group',
                                text: `<select id="filter-dropdown" class="form-control">
                                            <option value="">-- Select Type --</option>
                                            <option value="strategic">Strategic Vendor</option>
                                            <option value="potential">Potential Vendor</option>
                                        </select>`
                            },
                            {
                                className: 'btn-outline',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                action: function (e, dt, node, config) {
                                    configExport(name);
                                }
                            }
                        ]
                    }
                ]
            }
        },
        processing: true,
        serverSide: true,
        columns: columns,
    });

    $('#filter-dropdown').on('change', function () {
        table.DataTable().ajax.reload();
    });
}

function initTableBranchStatusSVL(table, url, columns, name) {
    table.DataTable({
        ajax: {
            url: url,
            type: "POST",
            dataType: "json",
            data: function (d) {
                let formFilter = $("#filters-form").serializeArray();
                d.filters = formFilter;
                d.search.value = d.search.value;
            },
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
                                className: 'btn-outline',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                action: function (e, dt, node, config) {
                                    configExport(name);
                                }
                            }
                        ]
                    }
                ]
            }
        },
        processing: true,
        serverSide: true,
        columns: columns,
    });

    $('#filter-dropdown').on('change', function () {
        table.DataTable().ajax.reload();
    });
}

function initTableBranchStatusVPR(table, url, columns, name) {
    table.DataTable({
        ajax: {
            url: url,
            type: "POST",
            dataType: "json",
            data: function (d) {
                let formFilter = $("#filters-form").serializeArray();
                d.filters = formFilter;
                d.search.value = d.search.value;
            },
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
                                className: 'btn-outline',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                action: function (e, dt, node, config) {
                                    configExport(name);
                                }
                            }
                        ]
                    }
                ]
            }
        },
        processing: true,
        serverSide: true,
        columns: columns,
    });

    $('#filter-dropdown').on('change', function () {
        table.DataTable().ajax.reload();
    });
}

$(function () {

    var columnsVendor = [
        {
            "data": "Name",
            "title": "Name",
            width: "30%",
            render: (data) => {
                return `<a href="/SVT/StrategicVendors?Search=${data}&ShowAll=true">${data}</a>`;
            }
        },
        {
            "data": "Branch",
            "title": "Branch Type",
            width: "30%",
            "render": (data) => {
                return data?.Category;
            }
        },
        {
            "data": "CreatedDate",
            "title": "Created Date",
            width: "30%",
            render: (data) => {
                return data ? new Date(parseInt(data.substring(6, 13) + '000000')).toLocaleDateString("id") : "-";
            }
        },
        {
            "data": "CompletedDate",
            "title": "Completed Date",
            width: "30%",
            render: (data) => {
                return data ? new Date(parseInt(data.substring(6, 13) + '000000')).toLocaleDateString("id") : "-";
            }
        }
    ];

    var columnsBranchStatusSVL = [
        {
            "data": "Name",
            "title": `<div class='d-flex justify-content-between align-items-center'>Branch Name <button onclick='SendAllReminder("svl")' class='btn btn-warning btn-xs gap-1'><i class='ti ti-alarm'></i> Send All Reminder</button></div>`,
            "width": "100%",
            render: (data, type, row) => {
                return `<div class='d-flex justify-content-between align-items-center'>${data}</div>`;
            }
        },
        {
            "data": "IsCompleted",
            "title": "Status",
            "width": "100%",
            render: (data) => {
                return data == 'true' ? 'Completed' : 'Incomplete';
            }
        },
        {
            "data": "IsCompleted",
            "title": "",
            "width": "100%",
            render: (data, type, row) => {
                if (row.IsCompleted == 'false') return `<button onclick='SendReminder(${row.Id}, "${row.BusinessArea}", "${row.Name}", "svl")' class='btn btn-outline gap-1'><i class='ti ti-alarm'></i> Send Reminder</button>`;
                return '';
            }
        }
    ];

    var columnsBranchStatusVPR = [
        {
            "data": "Name",
            "title": `<div class='d-flex justify-content-between align-items-center'>Branch Name <button onclick='SendAllReminder("vpr")' class='btn btn-warning btn-xs gap-1'><i class='ti ti-alarm'></i> Send All Reminder</button></div>`,
            "width": "100%",
            render: (data, type, row) => {
                return `<div class='d-flex justify-content-between align-items-center'>${data}</div>`;
            }
        },
        {
            "data": "IsCompleted",
            "title": "Status",
            "width": "100%",
            render: (data) => {
                return data == 'true' ? 'Completed' : 'Incomplete';
            }
        },
        {
            "data": "IsCompleted",
            "title": "",
            "width": "100%",
            render: (data, type, row) => {
                if (row.IsCompleted == 'false' && row.Id != null) return `<button onclick='SendReminder(${row.Id}, "${row.BusinessArea}", "${row.Name}", "vpr")' class='btn btn-outline gap-1'><i class='ti ti-alarm'></i> Send Reminder</button>`;
                return '';
            }
        }
    ];


    initTableSV($tableStrategicVendor, '/SVT/AssessmentBranchDatatable', columnsVendor, 'Strategic Vendor');
    initTableBranchStatusSVL($tableStrategicVendorIncomplete, '/SVT/BranchStatusAssessmentDatatable', columnsBranchStatusSVL, 'Strategic Vendor Incomplete')
    initTable($tablePerformanceVendor, '/SVT/PerformanceVendorsDatatable', columnsVendor, 'Vendor Performance Review');
    initTableBranchStatusVPR($tablePerformanceVendorIncomplete, '/SVT/BranchStatusAssessmentVPRDatatable', columnsBranchStatusVPR, 'VPR Incomplete');

    $("form").submit(function (e) {
        e.preventDefault();
        e.stopPropagation();

        $tableStrategicVendor.DataTable().ajax.reload();
        $tableStrategicVendorIncomplete.DataTable().ajax.reload();
        $tablePerformanceVendor.DataTable().ajax.reload();
        $tablePerformanceVendorIncomplete.DataTable().ajax.reload();
        getVPRScore();
    });

    let donutChart = Highcharts.chart('donut-score', {
        chart: {
            type: 'pie',
            custom: {},
        },
        title: {
            text: 'VPR Score (SVT)'
        },
        tooltip: {
            pointFormat: '{point.y} {series.name}</b>'
        },
        legend: {
            enabled: false
        },
        credits: {
            enabled: false
        },
        plotOptions: {
            series: {
                allowPointSelect: true,
                cursor: 'pointer',
                borderRadius: 8,
                dataLabels: [{
                    enabled: true,
                    distance: 20,
                    format: '{point.name}'
                }, {
                    enabled: true,
                    distance: -15,
                    format: '{point.percentage:.0f}%',
                    style: {
                        fontSize: '0.9em'
                    }
                }],
                showInLegend: true
            }
        },
        series: [{
            name: 'vendor',
            colorByPoint: true,
            innerSize: '75%',
            data: [{
                name: 'Score >= 3',
                y: 0,
                color: '#FDBA12'
            }, {
                name: 'Score < 3',
                y: 0,
                color: '#2196F3'
            }]
        }]
    });

    let donutChartAvg = Highcharts.chart('donut-avg-score', {
        chart: {
            type: 'pie',
            custom: {},
        },
        title: {
            text: 'Average VPR Score (SVT + e-GR + e-Proc)'
        },
        tooltip: {
            pointFormat: '{point.y} {series.name}</b>'
        },
        legend: {
            enabled: false
        },
        credits: {
            enabled: false
        },
        plotOptions: {
            series: {
                allowPointSelect: true,
                cursor: 'pointer',
                borderRadius: 8,
                dataLabels: [{
                    enabled: true,
                    distance: 20,
                    format: '{point.name}'
                }, {
                    enabled: true,
                    distance: -15,
                    format: '{point.percentage:.0f}%',
                    style: {
                        fontSize: '0.9em'
                    }
                }],
                showInLegend: true
            }
        },
        series: [{
            name: 'vendor',
            colorByPoint: true,
            innerSize: '75%',
            data: [{
                name: 'Score >= 3',
                y: 0,
                color: '#FDBA12'
            }, {
                name: 'Score < 3',
                y: 0,
                color: '#2196F3'
            }]
        }]
    });

    donutChartAvg.series[0].setData(
        [{
            name: 'Score >= 3',
            y: 113
        }, {
            name: 'Score < 3',
            y: 21
        }]
    )

    $("#btnLoadTaskSVL").on("click", () => {
        console.log("Load Task")
        initTableSV($tableStrategicVendor, '/SVT/AssessmentBranchDatatable', columnsVendor, 'Strategic Vendor');
    })

    function getVPRScore() {
        let formFilter = $("#filters-form").serializeArray();

        var grouped = formFilter.reduce((acc, item) => {
            if (acc[item.name]) {
                acc[item.name].push(item.value);
            } else {
                acc[item.name] = [item.value];
            }
            return acc;
        }, {});

        var resultArray = Object.entries(grouped).map(([key, values]) => {
            return {
                name: key,
                value: values.join(',')
            };
        });

        let Branches = resultArray.filter(f => f.name == "Branch")[0].value;

        $.ajax({
            url: `/SVT/GetVPRScore?Branches=${Branches}`,
            type: "GET",
            dataType: "json",
            success: function (result) {
                let gt = result[0].GT;
                let lt = result[0].LT;

                donutChart.series[0].setData(
                    [{
                        name: 'Score >= 3',
                        y: gt
                    }, {
                        name: 'Score < 3',
                        y: lt
                    }]
                )
            },
        });
    }

});

function getAllStrategicVendorIncomplete() {
    var search = $('#dt-search-1').val();
    var area = $('#Area').val()
    var region = $('#regionoptions').val();
    var branch = $('#branchoptions').val();
    var category = $('#Category').val();
    var year = $('#Year').val();

    $.ajax({
        url: '/SVT/BranchStatusAssessmentDatatable',
        type: 'POST',
        data: {
            draw: 2,
            columns: [
                {
                    data: 'Incomplete',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'Complete',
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
            strat: 0,
            length: 500,
            search: {
                value: search,
                regex: false,
            },
            filters: [
                {
                    name: 'Area',
                    value: area
                },
                {
                    name: 'Region',
                    value: region,
                },
                {
                    name: 'Branch',
                    value: branch,
                },
                {
                    name: 'Category',
                    value: category,
                },
                {
                    name: 'Year',
                    value: year,
                },
            ],
        },
        success: function (result) {
            exportCompleteIncomplete('Strategic Vendor Incomplete.xlsx', 'Strategic Vendor Incomplete', result);
        },
    });
}

function getAllAssessmentVPR() {
    var search = $('#dt-search-3').val();
    var area = $('#Area').val()
    var region = $('#regionoptions').val();
    var branch = $('#branchoptions').val();
    var category = $('#Category').val();
    var year = $('#Year').val();

    $.ajax({
        url: '/SVT/BranchStatusAssessmentVPRDatatable',
        type: 'POST',
        data: {
            draw: 2,
            columns: [
                {
                    data: 'Incomplete',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'Complete',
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
            strat: 0,
            length: 500,
            search: {
                value: search,
                regex: false,
            },
            filters: [
                {
                    name: 'Area',
                    value: area
                },
                {
                    name: 'Region',
                    value: region,
                },
                {
                    name: 'Branch',
                    value: branch,
                },
                {
                    name: 'Category',
                    value: category,
                },
                {
                    name: 'Year',
                    value: year,
                },
            ],
        },
        success: function (result) {
            exportCompleteIncomplete('VPR Incomplete.xlsx', 'VPR Incomplete', result);
        },
    });
}

function getAllSV() {
    var search = $('#dt-search-0').val();
    var sv = $('#filter-dropdown').val();
    var area = $('#Area').val();
    var region = $('#regionoptions').val();
    var branch = $('#branchoptions').val();
    var category = $('#Category').val();
    var year = $('#Year').val();

    $.ajax({
        url: '/SVT/AssessmentBranchDatatable',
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
                    data: 'Branch',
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
                    data: 'CompletedDate',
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
            strat: 0,
            length: 500,
            search: {
                value: sv,
                regex: false,
            },
            filters: [
                {
                    name: 'Area',
                    value: area
                },
                {
                    name: 'Region',
                    value: region,
                },
                {
                    name: 'Branch',
                    value: branch,
                },
                {
                    name: 'Category',
                    value: category,
                },
                {
                    name: 'Year',
                    value: year,
                },
            ],
        },
        success: function (result) {
            exportSVandPVR('Strategic Vendors.xlsx', 'Strategic Vendors', result)
        },
    });
}

function getAllPVR() {
    var cari = $('#dt-search-2').val();
    var area = $('#Area').val();
    var region = $('#regionoptions').val();
    var branch = $('#branchoptions').val();
    var category = $('#Category').val();
    var year = $('#Year').val();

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
                    data: 'Branch',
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
                    data: 'CompletedDate',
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
            length: 500,
            search: {
                value: cari,
                regex: false
            },
            filters: [
                {
                    name: 'Area',
                    value: area
                },
                {
                    name: 'Region',
                    value: region,
                },
                {
                    name: 'Branch',
                    value: branch,
                },
                {
                    name: 'Category',
                    value: category,
                },
                {
                    name: 'Year',
                    value: year,
                },
            ],
        },
        success: function (result) {
            exportSVandPVR('Performance Vendors Review.xlsx', 'Performance Vendors Review', result)
        },
    });
}

function configExport(name) {
    console.log(name, 'test');
    if (name == 'Strategic Vendor Incomplete') {
        getAllStrategicVendorIncomplete()
    } else if (name == 'VPR Incomplete') {
        getAllAssessmentVPR();
    } else if (name == 'Strategic Vendor') {
        getAllSV();
    } else if (name == 'Vendor Performance Review') {
        getAllPVR();
    }
}

async function exportCompleteIncomplete(filename, sheet, datas) {
    const workbook = new ExcelJS.Workbook();
    // set properties of workbook
    workbook.creator = 'PT Trakindo Utama';
    workbook.created = new Date();
    workbook.modified = new Date();

    // add a new worksheet to workbook variable
    const worksheet = workbook.addWorksheet(sheet);

    worksheet.getCell('A1').value = "No";
    worksheet.getCell('B1').value = "Incomplete";
    worksheet.getCell('C1').value = "Complete";
    worksheet.getColumn('B').width = 40;
    worksheet.getColumn('C').width = 40;

    let header = ['A1', 'B1', 'C1'];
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
            worksheet.addRow([++index, item.Incomplete, item.Complete]);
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

async function exportSVandPVR(filename, sheet, datas) {
    const workbook = new ExcelJS.Workbook();

    // set properties of workbook
    workbook.creator = 'PT Trakindo Utama';
    workbook.created = new Date();
    workbook.modified = new Date();

    // add a new worksheet to workbook variable
    const worksheet = workbook.addWorksheet(sheet);

    worksheet.getCell('A1').value = "No";
    worksheet.getCell('B1').value = "Name";
    worksheet.getCell('C1').value = "Branch Type";
    worksheet.getCell('D1').value = "Created Date";
    worksheet.getCell('E1').value = "Completed Date";
    worksheet.getColumn('B').width = 40;
    worksheet.getColumn('C').width = 15;
    worksheet.getColumn('D').width = 20;
    worksheet.getColumn('E').width = 20;

    let header = ['A1', 'B1', 'C1', 'D1', 'E1'];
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
        console.log()
        datas.data.forEach((item, index) => {
            var createdDate = item.CreatedDate ? new Date(parseInt(item.CreatedDate.substring(6, 13) + '000000')).toLocaleDateString("id") : '-';
            var completeDate = item.CompletedDate ? new Date(parseInt(item.CompletedDate.substring(6, 13) + '000000')).toLocaleDateString("id") : '-';
            worksheet.addRow([++index, item.Name, item?.Branch?.Category, createdDate, completeDate]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            worksheet.getCell('E' + startRow).border = border;
            startRow++
        });
    }

    workbook.xlsx.writeBuffer().then(data => {
        const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
        saveAs(file, filename);
    });
}
