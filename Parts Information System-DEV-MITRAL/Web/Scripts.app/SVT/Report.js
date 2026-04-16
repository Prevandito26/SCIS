var $tableStrategicVendor = $('#table-strategic-vendors');
var $tableStrategicVendorSLA = $('#table-strategic-vendors-sla');
var $tableTop10 = $('#table-top10');
var $tablePerformanceVendor = $('#table-performance-vendors');
var $tablePerformanceVendorIncomplete = $('#table-performance-vendors-incomplete');
var $tableVendorsNonactive = $('#table-vendors-nonactive');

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
                datas.push({ id: region.Value, text: region.Text })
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

function initTable(table, url, columns, name) {
    table.DataTable({
        ajax: {
            url,
            type: "POST",
            dataType: "json",
            "data": function (d) {
                let formFilter = $("#filters-form").serializeArray();
                d.filters = formFilter;
                d.search.value = $("#filter-dropdown").val();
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
                        //search: {
                        //    placeholder: 'Search'
                        //},

                    },
                    {
                        buttons: [
                            {
                                //extend: 'excel',
                                //title: name,
                                //customize: function (xlsx) {
                                //    var sheet = xlsx.xl.worksheets['sheet1.xml'];
                                //    $('c[r=A1] t', sheet).text(name);
                                //    $('row:first c', sheet).attr('s', '2'); // first row is bold
                                //    $('row c', sheet).attr('s', '25');
                                //},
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
        columns,
        drawCallback: function (settings) {
            if (url == "/SVT/AssessmentSLADatatable") {
                console.log(url, 'collectDataSpeedo', settings.json.data);
                collectDataSpeedo(settings.json.data)
            }
        }
    })
}

function getDataSpeedo() { //get data for chart speedo
    console.log("getDataSpeedo")
    $.ajax({
        type: 'POST',
        url: '/svt/AssessmentSLADatatable',
        dataType: "json",
        data: function (d) {
            let formFilter = $("#filters-form").serializeArray();
            d.filters = formFilter;
            d.search.value = $("#filter-dropdown").val();
            d.start = null;
            d.length = null;
        },
        success: function (data) {
                console.log("speedo", data)
            if (data?.data) {
                collectDataSpeedo(data.data);
            }
        },
        error: function(err){
            console.log("speedo error", err)
        }
    });
}

//chart overall SLA
let overall_sla = Highcharts.chart('overall-sla', {
    tooltip: {
        formatter: function () {
            return this.series.name + ': ' + this.y.toFixed(2) + ' of 90';
        }
    },
    chart: {
        type: 'gauge',
        plotBackgroundColor: null,
        plotBackgroundImage: null,
        plotBorderWidth: 0,
        plotShadow: false,
        height: '300px'
    },
    credits: {
        enabled: false
    },
    title: {
        text: ''
    },

    pane: {
        startAngle: -90,
        endAngle: 89.9,
        background: null,
        center: ['50%', '75%'],
        size: '110%'
    },

    // the value axis
    yAxis: {
        min: 0,
        max: 120,
        tickPixelInterval: 80,
        tickPosition: 'inside',
        tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
        tickLength: 20,
        tickWidth: 2,
        minorTickInterval: null,
        labels: {
            distance: 20,
            style: {
                fontSize: '14px'
            }
        },
        lineWidth: 0,
        plotBands: [{
            from: 0,
            to: 90,
            color: '#55BF3B', // green
            thickness: 20
        }, {
            from: 90,
            to: 120,
            color: '#DF5353', // red
            thickness: 20
        }]
    },

    series: [{
        name: 'Overall SLA',
        data: [0],
        dataLabels: {
            formatter: function () {
                return this.y.toFixed() + ' Day(s)';
            },
            borderWidth: 0,
            color: (
                Highcharts.defaultOptions.title &&
                Highcharts.defaultOptions.title.style &&
                Highcharts.defaultOptions.title.style.color
            ) || '#333333',
            style: {
                fontSize: '16px'
            }
        },
        dial: {
            radius: '80%',
            backgroundColor: 'gray',
            baseWidth: 12,
            baseLength: '0%',
            rearLength: '0%'
        },
        pivot: {
            backgroundColor: 'gray',
            radius: 6
        }

    }]

});

// chart Submission SLA
var options_submission_sla = Highcharts.chart('submission-sla', {
    tooltip: {
        formatter: function () {
            return this.series.name + ': ' + this.y.toFixed(2) + ' of 30';
        }
    },
    chart: {
        type: 'gauge',
        plotBackgroundColor: null,
        plotBackgroundImage: null,
        plotBorderWidth: 0,
        plotShadow: false,
        height: '130px'
    },
    credits: {
        enabled: false
    },
    title: {
        text: ''
    },

    pane: {
        startAngle: -90,
        endAngle: 89.9,
        background: null,
        center: ['50%', '75%'],
        size: '110%'
    },

    // the value axis
    yAxis: {
        min: 0,
        max: 45,
        //tickPixelInterval: 45,
        //tickPosition: 'inside',
        tickPositions: [0, 15, 30, 45],
        tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
        tickLength: 30,
        tickWidth: 2,
        minorTickInterval: null,
        labels: {
            distance: 20,
            style: {
                fontSize: '14px'
            }
        },
        lineWidth: 0,
        plotBands: [{
            from: 0,
            to: 45,
            color: '#55BF3B', // green
            thickness: 20
        }, {
            from: 30,
            to: 45,
            color: '#DF5353', // red
            thickness: 20
        }]
    },

    series: [{
        name: 'Submission SLA',
        data: [0],
        dataLabels: {
            formatter: function () {
                if (this.point.realy > 45) {
                    return this.point.realy.toFixed() + ' of 30 Day(s)';
                } else {
                    return this.y.toFixed() + ' of 30 Day(s)';
                }
            },
            borderWidth: 0,
            color: (
                Highcharts.defaultOptions.title &&
                Highcharts.defaultOptions.title.style &&
                Highcharts.defaultOptions.title.style.color
            ) || '#333333',
            style: {
                fontSize: '16px'
            }
        },
        dial: {
            radius: '80%',
            backgroundColor: 'gray',
            baseWidth: 12,
            baseLength: '0%',
            rearLength: '0%'
        },
        pivot: {
            backgroundColor: 'gray',
            radius: 6
        }

    }]

});

//chart Approval SLA
let options_approval_sla = Highcharts.chart('approval-sla', {
    tooltip: {
        formatter: function () {
            return this.series.name + ': ' + this.y.toFixed(2) + ' of 2';
        }
    },
    chart: {
        type: 'gauge',
        plotBackgroundColor: null,
        plotBackgroundImage: null,
        plotBorderWidth: 0,
        plotShadow: false,
        height: '130px'
    },
    credits: {
        enabled: false
    },
    title: {
        text: ''
    },

    pane: {
        startAngle: -90,
        endAngle: 89.9,
        background: null,
        center: ['50%', '75%'],
        size: '110%'
    },

    // the value axis
    yAxis: {
        min: 0,
        max: 7,
        //tickPixelInterval: 40,
        //tickPosition: 'inside',
        tickPositions: [0, 2, 4, 7],
        tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
        tickLength: 20,
        tickWidth: 2,
        minorTickInterval: null,
        labels: {
            distance: 20,
            style: {
                fontSize: '14px'
            }
        },
        lineWidth: 0,
        plotBands: [{
            from: 0,
            to: 3,
            color: '#55BF3B', // green
            thickness: 20
        }, {
            from: 3,
            to: 7,
            color: '#DF5353', // red
            thickness: 20
        }]
    },

    series: [{
        name: 'Approval SLA',
        data: [0],
        dataLabels: {
            formatter: function () {
                if (this.point.realy > 7) {
                    return this.point.realy.toFixed(2) + ' of 3 Day(s)';
                } else {
                    return this.y.toFixed() + ' of 3 Day(s)';
                }
            },
            borderWidth: 0,
            color: (
                Highcharts.defaultOptions.title &&
                Highcharts.defaultOptions.title.style &&
                Highcharts.defaultOptions.title.style.color
            ) || '#333333',
            style: {
                fontSize: '16px'
            }
        },
        dial: {
            radius: '80%',
            backgroundColor: 'gray',
            baseWidth: 12,
            baseLength: '0%',
            rearLength: '0%'
        },
        pivot: {
            backgroundColor: 'gray',
            radius: 6
        }

    }]

});

//chart Revision SLA
let options_revision_sla = Highcharts.chart('revision-sla', {
    tooltip: {
        formatter: function () {
            return this.series.name + ': ' + this.y.toFixed(2) + ' of 5';
        }
    },
    chart: {
        type: 'gauge',
        plotBackgroundColor: null,
        plotBackgroundImage: null,
        plotBorderWidth: 0,
        plotShadow: false,
        height: '130px'
    },
    credits: {
        enabled: false
    },
    title: {
        text: ''
    },

    pane: {
        startAngle: -90,
        endAngle: 89.9,
        background: null,
        center: ['50%', '75%'],
        size: '110%'
    },

    // the value axis
    yAxis: {
        min: 0,
        max: 7,
        //tickPixelInterval: 72,
        //tickPosition: 'inside',
        tickPositions: [0, 2, 4, 7],
        tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
        tickLength: 20,
        tickWidth: 2,
        minorTickInterval: null,
        labels: {
            distance: 20,
            style: {
                fontSize: '14px'
            }
        },
        lineWidth: 0,
        plotBands: [{
            from: 0,
            to: 5,
            color: '#55BF3B', // green
            thickness: 20
        }, {
            from: 5,
            to: 7,
            color: '#DF5353', // red
            thickness: 20
        }]
    },

    series: [{
        name: 'Revision SLA',
        data: [0],
        dataLabels: {
            formatter: function () {
                if (this.point.realy > 7) {
                    return this.point.realy.toFixed() + ' of 5 Day(s)';
                } else {
                    return this.y.toFixed() + ' of 5 Day(s)';
                }
            },
            borderWidth: 0,
            color: (
                Highcharts.defaultOptions.title &&
                Highcharts.defaultOptions.title.style &&
                Highcharts.defaultOptions.title.style.color
            ) || '#333333',
            style: {
                fontSize: '16px'
            }
        },
        dial: {
            radius: '80%',
            backgroundColor: 'gray',
            baseWidth: 12,
            baseLength: '0%',
            rearLength: '0%'
        },
        pivot: {
            backgroundColor: 'gray',
            radius: 6
        }

    }]

});

//chart Revision Approfal SLA
let options_revision_approval_sla = Highcharts.chart('revision-approval-sla', {
    tooltip: {
        formatter: function () {
            return this.series.name + ': ' + this.y.toFixed(2) + ' of 3';
        }
    },
    chart: {
        type: 'gauge',
        plotBackgroundColor: null,
        plotBackgroundImage: null,
        plotBorderWidth: 0,
        plotShadow: false,
        height: '130px'
    },
    credits: {
        enabled: false
    },
    title: {
        text: ''
    },

    pane: {
        startAngle: -90,
        endAngle: 89.9,
        background: null,
        center: ['50%', '75%'],
        size: '110%'
    },

    // the value axis
    yAxis: {
        min: 0,
        max: 7,
        //tickPixelInterval: 72,
        //tickPosition: 'inside',
        tickPositions: [0, 2, 4, 7],
        tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
        tickLength: 20,
        tickWidth: 2,
        minorTickInterval: null,
        labels: {
            distance: 20,
            style: {
                fontSize: '14px'
            }
        },
        lineWidth: 0,
        plotBands: [{
            from: 0,
            to: 3,
            color: '#55BF3B', // green
            thickness: 20
        }, {
            from: 3,
            to: 7,
            color: '#DF5353', // red
            thickness: 20
        }]
    },

    series: [{
        name: 'Revision Approval SLA',
        data: [0],
        dataLabels: {
            formatter: function () {
                if (this.point.realy > 7) {
                    return this.point.realy.toFixed(2) + ' of 3 Day(s)';
                } else {
                    return this.y.toFixed() + ' of 3 Day(s)';
                }
            },
            borderWidth: 0,
            color: (
                Highcharts.defaultOptions.title &&
                Highcharts.defaultOptions.title.style &&
                Highcharts.defaultOptions.title.style.color
            ) || '#333333',
            style: {
                fontSize: '16px'
            }
        },
        dial: {
            radius: '80%',
            backgroundColor: 'gray',
            baseWidth: 12,
            baseLength: '0%',
            rearLength: '0%'
        },
        pivot: {
            backgroundColor: 'gray',
            radius: 6
        }

    }]

});

//chart Acknowledge SLA
let options_acknowledge_sla = Highcharts.chart('acknowledge-sla', {
    tooltip: {
        formatter: function () {
            return this.series.name + ': ' + this.y.toFixed(2) + ' of 4';
        }
    },
    chart: {
        type: 'gauge',
        plotBackgroundColor: null,
        plotBackgroundImage: null,
        plotBorderWidth: 0,
        plotShadow: false,
        height: '130px'
    },
    credits: {
        enabled: false
    },
    title: {
        text: ''
    },

    pane: {
        startAngle: -90,
        endAngle: 89.9,
        background: null,
        center: ['50%', '75%'],
        size: '110%'
    },

    // the value axis
    yAxis: {
        min: 0,
        max: 7,
        //tickPixelInterval: 72,
        //tickPosition: 'inside',
        tickPositions: [0, 2, 4, 7],
        tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
        tickLength: 20,
        tickWidth: 2,
        minorTickInterval: null,
        labels: {
            distance: 20,
            style: {
                fontSize: '14px'
            }
        },
        lineWidth: 0,
        plotBands: [{
            from: 0,
            to: 4,
            color: '#55BF3B', // green
            thickness: 20
        }, {
            from: 4,
            to: 7,
            color: '#DF5353', // red
            thickness: 20
        }]
    },

    series: [{
        name: 'Acknowledge SLA',
        data: [0],
        dataLabels: {
            formatter: function () {
                if (this.point.realy > 7) {
                    return this.point.realy.toFixed(2) + ' of 4 Day(s)';
                } else {
                    return this.y.toFixed() + ' of 4 Day(s)';
                }
            },
            borderWidth: 0,
            color: (
                Highcharts.defaultOptions.title &&
                Highcharts.defaultOptions.title.style &&
                Highcharts.defaultOptions.title.style.color
            ) || '#333333',
            style: {
                fontSize: '16px'
            }
        },
        dial: {
            radius: '80%',
            backgroundColor: 'gray',
            baseWidth: 12,
            baseLength: '0%',
            rearLength: '0%'
        },
        pivot: {
            backgroundColor: 'gray',
            radius: 6
        }

    }]

});

//chart VPR SLA
let options_vpr_sla = Highcharts.chart('vpr-sla', {
    tooltip: {
        formatter: function () {
            return this.series.name + ': ' + this.y.toFixed(2) + ' of 45';
        }
    },
    chart: {
        type: 'gauge',
        plotBackgroundColor: null,
        plotBackgroundImage: null,
        plotBorderWidth: 0,
        plotShadow: false,
        height: '130px'
    },
    credits: {
        enabled: false
    },
    title: {
        text: ''
    },

    pane: {
        startAngle: -90,
        endAngle: 89.9,
        background: null,
        center: ['50%', '75%'],
        size: '110%'
    },

    // the value axis
    yAxis: {
        min: 0,
        max: 60,
        //tickPixelInterval: 45,
        //tickPosition: 'inside',
        tickPositions: [0, 15, 45, 60],
        tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
        tickLength: 30,
        tickWidth: 2,
        minorTickInterval: null,
        labels: {
            distance: 20,
            style: {
                fontSize: '14px'
            }
        },
        lineWidth: 0,
        plotBands: [{
            from: 0,
            to: 45,
            color: '#55BF3B', // green
            thickness: 20
        }, {
            from: 45,
            to: 60,
            color: '#DF5353', // red
            thickness: 20
        }]
    },

    series: [{
        name: 'VPR SLA',
        data: [0],
        dataLabels: {
            formatter: function () {
                if (this.point.realy > 45) {
                    return this.point.realy.toFixed() + ' of 45 Day(s)';
                } else {
                    return this.y.toFixed() + ' of 45 Day(s)';
                }
            },
            borderWidth: 0,
            color: (
                Highcharts.defaultOptions.title &&
                Highcharts.defaultOptions.title.style &&
                Highcharts.defaultOptions.title.style.color
            ) || '#333333',
            style: {
                fontSize: '16px'
            }
        },
        dial: {
            radius: '80%',
            backgroundColor: 'gray',
            baseWidth: 12,
            baseLength: '0%',
            rearLength: '0%'
        },
        pivot: {
            backgroundColor: 'gray',
            radius: 6
        }

    }]

});
function collectDataSpeedo(data) {
    console.log("update speedo");
    let temp = {
        SubmissionSLA: 0,
        ApprovalSLA: 0,
        RevisionSLA: 0,
        RevisionApprovalSLA: 0,
        AcknowledgeSLA: 0,
        TotalSLA: 0
    };
    if (data.length > 0) {
        let totalRow = data.length
        data.forEach((item, index) => {
            temp.SubmissionSLA += item.SubmissionSLA
            temp.ApprovalSLA += item.ApprovalSLA
            temp.RevisionSLA += item.RevisionSLA
            temp.RevisionApprovalSLA += item.RevisionApprovalSLA
            temp.AcknowledgeSLA += item.AcknowledgeSLA
            temp.TotalSLA += item.TotalSLA
        });

        temp.SubmissionSLA = temp.SubmissionSLA / totalRow
        temp.ApprovalSLA = temp.ApprovalSLA / totalRow
        temp.RevisionSLA = temp.RevisionSLA / totalRow
        temp.RevisionApprovalSLA = temp.RevisionApprovalSLA / totalRow
        temp.AcknowledgeSLA = temp.AcknowledgeSLA / totalRow
        temp.TotalSLA = temp.TotalSLA / totalRow

        let subSla = options_submission_sla.series[0].points[0]
        if (temp.SubmissionSLA > 45) {
            subSla.update({
                realy: temp.SubmissionSLA,
                y: 45
            })
        } else {
            subSla.update({
                realy: temp.SubmissionSLA,
                y: temp.SubmissionSLA
            })
        }

        let appSla = options_approval_sla.series[0].points[0]
        if (temp.ApprovalSLA > 7) {
            appSla.update({
                realy: temp.ApprovalSLA,
                y: 7
            })
        } else {
            appSla.update({
                realy: temp.ApprovalSLA,
                y: temp.ApprovalSLA
            })
        }

        let revSla = options_revision_sla.series[0].points[0]
        if (temp.RevisionSLA > 7) {
            revSla.update({
                realy: temp.RevisionSLA,
                y: 7
            })
        } else {
            revSla.update({
                realy: temp.RevisionSLA,
                y: temp.RevisionSLA
            })
        }

        let revappSla = options_revision_approval_sla.series[0].points[0]
        if (temp.RevisionApprovalSLA > 7) {
            revappSla.update({
                realy: temp.RevisionApprovalSLA,
                y: 7
            })
        } else {
            revappSla.update({
                realy: temp.RevisionApprovalSLA,
                y: temp.RevisionApprovalSLA
            })
        }

        let ackSla = options_acknowledge_sla.series[0].points[0]
        ackSla.update(temp.AcknowledgeSLA)
        if (temp.AcknowledgeSLA > 7) {
            ackSla.update({
                realy: temp.AcknowledgeSLA,
                y: 7
            })
        } else {
            ackSla.update({
                realy: temp.AcknowledgeSLA,
                y: temp.AcknowledgeSLA
            })
        }

        let vprSla = options_vpr_sla.series[0].points[0]
            vprSla.update({
                realy: 1 - temp.TotalSLA,
                y: 0
            })

        //let totSla = options_total_sla.series[0].points[0]
        //if (temp.TotalSLA > 120) {
        //    totSla.update({
        //        realy: temp.TotalSLA,
        //        y: 120
        //    })
        //} else {
        //    totSla.update({
        //        realy: temp.TotalSLA,
        //        y: temp.TotalSLA
        //    })
        //}

        let ovrSla = overall_sla.series[0].points[0]
        ovrSla.update(temp.TotalSLA)
        ovrSla.update({
            realy: temp.TotalSLA,
            y: temp.TotalSLA
        })
    }

    console.log("data: ", temp);
}

$(function () {
    var columnsVendor = [
        {
            "data": "Name",
            "title": "Name",
            width: "30%"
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

    var columnsSLA = [
        {
            "data": "Name",
            "title": "Name",
            "width": "30%",
        },
        {
            "data": "Branch",
            "title": "Branch",
        },
        {
            "data": "SubmissionSLA",
            "title": "Submission",
            "render": (data) => {
                return data + " days"
            }
        },
        {
            "data": "ApprovalSLA",
            "title": "Submission Approval",
            "render": (data) => {
                return data + " days"
            }
        },
        {
            "data": "RevisionSLA",
            "title": "Revision",
            "render": (data) => {
                return data + " days"
            }
        },
        {
            "data": "RevisionApprovalSLA",
            "title": "Revision Approval",
            "render": (data) => {
                return data + " days"
            }
        },
        {
            "data": "AcknowledgeSLA",
            "title": "Acknowledge",
            "render": (data) => {
                return data + " days"
            }
        },
        {
            "data": "VPRSLA",
            "title": "VPR SLA",
            "render": (data) => {
                return data + " days"
            }
        },
        {
            "data": "TotalSLA",
            "title": "Total SLA",
            "render": (data) => {
                return data + " days"
            }
        },
    ];

    var columnsTop10 = [
        //{
        //    data: "Id",
        //    title: "Action",
        //    width: "10%",
        //    class: "d-flex justify-content-center",
        //    render: (data, type, row, meta) => {
        //        return `<a title='View' href="/SVT/BranchUsageVendor?VendorId=${row.VendorId}" class="btn-outline bg-white text-center"><i class='ti ti-eye me-1'></i></a>`;
        //    }
        //},
        {
            data: "Id",
            title: "Rank",
            width: "5%",
            class: "text-center",
            render: (data, type, row, meta) => {
                return meta.row + 1;
            }
        },
        {

            data: "Name",
            title: "Vendor Name",
            width: "35%"
        },
        {
            data: "RCABU",
            title: "Branch Usage",
            render: (data, type, row, meta) => {
                return `<a href="/SVT/BranchUsageVendor?VendorId=${row.VendorId}" target="_blank">${data}</a>`
            }
        },
        {
            data: "VPRScore",
            title: "VPR Score"
        }
    ]

    var columnsVendorNonActive = [
        {
            data: "VendorId",
            title: "Vendor ID"
        },
        {
            data: "CompanyCode",
            title: "Company Code"
        },
        {
            data: "Name",
            title: "Name",
            width: "60%"
        },
        {
            data: "Month",
            title: "Last Transaction Date",
            width: "60%",
            //render: (data, type, row) => {
            //    return `${row.Month} ${row.Year}`
            //}
        }
    ]


    initTable($tableStrategicVendor, '/SVT/AssessmentBranchDatatable', columnsVendor, 'Strategic Vendor');
    initTable($tableStrategicVendorSLA, '/SVT/AssessmentSLADatatable', columnsSLA, 'Strategic Vendor SLA')
    initTable($tableTop10, '/SVT/Top10VendorDatatable', columnsTop10, 'TOP 10 Strategic Vendor')
    //initTable($tablePerformanceVendor, '/SVT/BranchsDatatable', columnsVendor, 'Performance Vendor');
    //initTable($tablePerformanceVendorIncomplete, '/SVT/BranchsDatatable', columnsVendor, 'Performance Vendor Incomplete');
    initTable($tableVendorsNonactive, '/SVT/VendorNonActiveDatatable', columnsVendorNonActive, 'Vendor Non Active');

    $("form").submit(function (e) {
        e.preventDefault();
        e.stopPropagation();

        $tableStrategicVendor.DataTable().ajax.reload();
        $tableStrategicVendorSLA.DataTable().ajax.reload();
        $tableTop10.DataTable().ajax.reload();
        $tableVendorsNonactive.DataTable().ajax.reload();
        //getDataSpeedo();
    });

    //getDataSpeedo();
});

function configExport(name) {
    console.log("export2222 ", name);
    if (name == 'Strategic Vendor') {
        getAllStrategicVendor()
    } else if (name == 'Strategic Vendor SLA') {
        getAllStrategicVendorSLA();
    } else if (name == 'TOP 10 Strategic Vendor') {
        getAllTOPStrategicVendor();
    } else if (name == 'Vendor Non Active') {
        window.open('ExportVendorNonActive', '_blank');
        console.log("exporrrrrtttt");
    }
}

function getAllStrategicVendor() {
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
            start: 0,
            length: 10,
            search: {
                value: 'strategic',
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
            exportStrategicVendor('Strategic Vendor.xlsx', 'Strategic Vendor', result)
        },
    });
}

async function exportStrategicVendor(filename, sheet, datas) {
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

function getAllStrategicVendorSLA() {
    var area = $('#Area').val();
    var region = $('#regionoptions').val();
    var branch = $('#branchoptions').val();
    var category = $('#Category').val();
    var year = $('#Year').val();

    $.ajax({
        url: '/SVT/AssessmentSLADatatable',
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
                    data: 'SubmissionSLA',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'ApprovalSLA',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'RevisionSLA',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'RevisionApprovalSLA',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'AcknowledgeSLA',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'TotalSLA',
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
            exportStrategicVendorSLA('Strategic Vendor SLA.xlsx', 'Strategic Vendor SLA', result)
        },
    });
}

async function exportStrategicVendorSLA(filename, sheet, datas) {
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
    worksheet.getCell('D1').value = "Submission";
    worksheet.getCell('E1').value = "Submission Approval";
    worksheet.getCell('F1').value = "Revision";
    worksheet.getCell('G1').value = "Revision Approval";
    worksheet.getCell('H1').value = "Acknowledge";
    worksheet.getCell('I1').value = "Total SLA";
    worksheet.getColumn('B').width = 40;
    worksheet.getColumn('C').width = 25;
    worksheet.getColumn('D').width = 20;
    worksheet.getColumn('E').width = 25;
    worksheet.getColumn('F').width = 15;
    worksheet.getColumn('G').width = 25;
    worksheet.getColumn('H').width = 20;
    worksheet.getColumn('I').width = 20;

    let header = ['A1', 'B1', 'C1', 'D1', 'E1', 'F1', 'G1', 'H1', 'I1'];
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
            var SubmissionSLA = item.SubmissionSLA + ' days';
            var ApprovalSLA = item.ApprovalSLA + ' days';
            var RevisionSLA = item.RevisionSLA + ' days';
            var RevisionApprovalSLA = item.RevisionApprovalSLA + ' days';
            var AcknowledgeSLA = item.AcknowledgeSLA + ' days';
            var TotalSLA = item.TotalSLA + ' days';

            worksheet.addRow([++index, item.Name, item.Branch, SubmissionSLA, ApprovalSLA, RevisionSLA, RevisionApprovalSLA, AcknowledgeSLA, TotalSLA]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            worksheet.getCell('E' + startRow).border = border;
            worksheet.getCell('F' + startRow).border = border;
            worksheet.getCell('G' + startRow).border = border;
            worksheet.getCell('H' + startRow).border = border;
            worksheet.getCell('I' + startRow).border = border;
            startRow++
        });
    }

    workbook.xlsx.writeBuffer().then(data => {
        const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
        saveAs(file, filename);
    });
}

function getAllTOPStrategicVendor() {
    var area = $('#Area').val();
    var region = $('#regionoptions').val();
    var branch = $('#branchoptions').val();
    var category = $('#Category').val();
    var year = $('#Year').val();

    $.ajax({
        url: '/SVT/Top10VendorDatatable',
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
                    data: 'RCABU',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'VPRScore',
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
            exportTOPStrategicVendor('TOP 10 Strategic Vendor.xlsx', 'TOP 10 Strategic Vendor', result)
        },
    });
}

async function exportTOPStrategicVendor(filename, sheet, datas) {
    const workbook = new ExcelJS.Workbook();

    // set properties of workbook
    workbook.creator = 'PT Trakindo Utama';
    workbook.created = new Date();
    workbook.modified = new Date();

    // add a new worksheet to workbook variable
    const worksheet = workbook.addWorksheet(sheet);

    worksheet.getCell('A1').value = "Rank";
    worksheet.getCell('B1').value = "Vendor Name";
    worksheet.getCell('C1').value = "Branch Usage";
    worksheet.getCell('D1').value = "VPR Score";
    worksheet.getColumn('B').width = 40;
    worksheet.getColumn('C').width = 15;
    worksheet.getColumn('D').width = 20;

    let header = ['A1', 'B1', 'C1', 'D1'];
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
            worksheet.addRow([++index, item.Name, item.RCABU, item.VPRScore]);
            worksheet.getCell('A' + startRow).border = border;
            worksheet.getCell('B' + startRow).border = border;
            worksheet.getCell('C' + startRow).border = border;
            worksheet.getCell('D' + startRow).border = border;
            startRow++
        });
    }

    workbook.xlsx.writeBuffer().then(data => {
        const file = new Blob([data], { type: 'appplication/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8' });
        saveAs(file, filename);
    });
}

function getAllVendorNonActive() {
    var area = $('#Area').val();
    var region = $('#regionoptions').val();
    var branch = $('#branchoptions').val();
    var category = $('#Category').val();
    var year = $('#Year').val();

    $.ajax({
        url: '/SVT/VendorNonActiveDatatable',
        type: 'POST',
        data: {
            draw: 2,
            columns: [
                {
                    data: 'VendorId',
                    name: '',
                    searchable: true,
                    orderable: true,
                    search: {
                        value: '',
                        regex: false
                    },
                },
                {
                    data: 'CompanyCode',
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
                    data: 'Month',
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
            length: 99999,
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
            console.log("export vendor non active result: ", result);
            exportVendorNonActive('Vendor Non Active.xlsx', 'Vendor Non Active', result)
        },
    });
}

async function exportVendorNonActive(filename, sheet, datas) {
    const workbook = new ExcelJS.Workbook();

    // set properties of workbook
    workbook.creator = 'PT Trakindo Utama';
    workbook.created = new Date();
    workbook.modified = new Date();

    // add a new worksheet to workbook variable
    const worksheet = workbook.addWorksheet(sheet);

    worksheet.getCell('A1').value = "No";
    worksheet.getCell('B1').value = "Vendor ID";
    worksheet.getCell('C1').value = "Company Code";
    worksheet.getCell('D1').value = "Name";
    worksheet.getCell('E1').value = "Last Transaction Date";
    worksheet.getColumn('B').width = 20;
    worksheet.getColumn('C').width = 20;
    worksheet.getColumn('D').width = 30;
    worksheet.getColumn('E').width = 30;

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
        datas.data.forEach((item, index) => {
            var lastTransaction = `${item.Month ?? ''} ${item.Year ?? ''}`;
            worksheet.addRow([++index, item.VendorId, item.CompanyCode, item.Name, lastTransaction]);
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