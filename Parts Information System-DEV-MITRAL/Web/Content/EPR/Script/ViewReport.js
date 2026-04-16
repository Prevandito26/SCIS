var user = '';
let chartPrProcess, chartSuperiorApproval, chartL1, chartL2, chartL3, chartL4, chartL5, chartL6, chartL7, chartSLA;
function LoadEmployee() {
    return $.ajax({
        url: '/EPR/GetDetailEmployePR',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            console.log(data.Data.Employee);
            if (data.Data.Employee.length > 0) {
                // Set pre-selected values
                user = data.Data.Employee[0].SAP_User_ID
                DeptBranch = data.Data.Employee[0].Department_Id + '-' + data.Data.Employee[0].Department_Name
                LoadGetCardReport(user, DeptBranch)
                LoadGetSpeedoReport(user)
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
function LoadGetCardReport(createdBy, deptBranch) {
    return $.ajax({
        url: '/EPR/GetCardReport',
        type: 'GET',
        dataType: 'json',
        data: {createdBy: createdBy, deptBranch: deptBranch},
        success: function (data) {
            var data = data.Data.ListCardReport;
            let total = 0;

            // Calculating total count
            $.each(data, function (key, val) {
                total += val.Count;
            });

            // Adding a "Total" entry at the end of the data array
            data.push({ 'Status': 'Total', 'Count': total });
            console.log(data);
            if (data.length > 0) {
                $.each(data, function (key, val) {
                    if (val.Status == 'Total') {
                        $("#ytd").html(val.Count);
                    } else if (val.Status == "Waiting For Approval") {
                        $("#inprocess").html(val.Count);
                    } else if (val.Status == "Rejected By SAP") {
                        $("#rejected").html(val.Count);
                    } else if (val.Status == "Approved (SAPStatus)") {
                        $("#completed").html(val.Count);
                    } 
                });
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadGetSpeedoReport(createdBy) {
    $.ajax({
        url: '/EPR/GetSpeedoReport',
        type: 'GET',
        dataType: 'json',
        data: { createdBy: createdBy },
        success: function (response) {
            const dataList = response.Data.ListSpeedoReport;

            if (chartPrProcess && !chartPrProcess.renderer.forExport) {
                const point = chartPrProcess.series[0].points[0];
                //let newVal = dataList.PRProcess / 60;
                point.update(Number(minutesToOnlyDays(dataList.PRProcess, 1)));

                $("#prProcessAVG").html("AVG Process : " + minutesToDays(dataList.PRProcess, 1));
                $("#SLA2HKProcess").html("SLA 2HK: " + dataList.SLA2HKPercentagePRProcess + '%');
            }

            if (chartSuperiorApproval && !chartSuperiorApproval.renderer.forExport) {
                const point = chartSuperiorApproval.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime1, 1)));

                $("#superiorApprovalAVG").html("AVG Process : " + minutesToDays(dataList.LeadTime1, 1));
                $("#SLA2HKsuperiorApproval").html("SLA 2HK: " + dataList.SLA2HKPercentageLT1 + '%');
            }

            if (chartL1 && !chartL1.renderer.forExport) {
                const point = chartL1.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime2, 1)));

                $("#lv1AVG").html("AVG Process : " + minutesToDays(dataList.LeadTime2, 1));
                $("#SLA2HKlv1").html("SLA 2HK: " + dataList.SLA2HKPercentageLT2 + '%');
            }

            if (chartL2 && !chartL2.renderer.forExport) {
                const point = chartL2.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime3, 1)));

                $("#lv2AVG").html("AVG Process : " + minutesToDays(dataList.LeadTime3, 1));
                $("#SLA2HKlv2").html("SLA 2HK: " + dataList.SLA2HKPercentageLT3 + '%');
            }

            if (chartL3 && !chartL3.renderer.forExport) {
                const point = chartL3.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime4, 1)));

                $("#lv3AVG").html("AVG Process : " + minutesToDays(dataList.LeadTime4, 1));
                $("#SLA2HKlv3").html("SLA 2HK: " + dataList.SLA2HKPercentageLT4 + '%');
            }

            if (chartL4 && !chartL4.renderer.forExport) {
                const point = chartL4.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime5, 1)));

                $("#lv4AVG").html("AVG Process : " + minutesToDays(dataList.LeadTime5, 1));
                $("#SLA2HKlv4").html("SLA 2HK: " + dataList.SLA2HKPercentageLT5 + '%');
            }

            if (chartL5 && !chartL5.renderer.forExport) {
                const point = chartL5.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime6, 1)));

                $("#lv5AVG").html("AVG Process : " + minutesToDays(dataList.LeadTime6, 1));
                $("#SLA2HKlv5").html("SLA 2HK: " + dataList.SLA2HKPercentageLT6 + '%');
            }

            if (chartL6 && !chartL6.renderer.forExport) {
                const point = chartL6.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime7, 1)));

                $("#lv6AVG").html("AVG Process : " + minutesToDays(dataList.LeadTime7, 1));
                $("#SLA2HKlv6").html("SLA 2HK: " + dataList.SLA2HKPercentageLT7 + '%');
            }

            if (chartL7 && !chartL7.renderer.forExport) {
                const point = chartL7.series[0].points[0];
                point.update(Number(minutesToOnlyDays(dataList.LeadTime8, 1)));

                $("#lv7AVG").html("AVG Process : " + minutesToDays(dataList.LeadTime8, 1));
                $("#SLA2HKlv7").html("SLA 2HK: " + dataList.SLA2HKPercentageLT8 + '%');
            }

            if (chartSLA && !chartSLA.renderer.forExport) {
                const point = chartSLA.series[0].points[0];
                let newVal = dataList.SLA2HKPercentagePRProcess;
                point.update(Number(newVal.toFixed(2)));

                $("#SLA2HK").html("AVG SLA 2HK Percentage : " + newVal + '%');
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function minutesToDays(min, ep) {
    let totalMinutes = min * ep,
        cd = 24 * 60,
        ch = 60,
        day = Math.floor(totalMinutes / cd),
        hour = Math.floor((totalMinutes - day * cd) / ch),
        minute = Math.round(totalMinutes - day * cd - hour * ch),
        pad = n => { return n < 10 ? '0' + n : n; };
    if (minute === 60) {
        hour++;
        minute = 0;
    }
    if (hour === 24) {
        day++;
        hour = 0;
    }
    return [(day > 0 ? `${day}` + (day > 1 ? ` days` : ` day`) : ""), (hour > 0 ? `${pad(hour)}` + (hour > 1 ? ` hours` : ` hour`) : ''), `${pad(minute)}` + (minute > 1 ? ` minutes` : ` minute`)].join(" ");
}

function minutesToOnlyDays(min, ep) {
    let totalMinutes = min * ep,
        cd = 24 * 60,
        ch = 60,
        day = Math.floor(totalMinutes / cd),
        hour = Math.floor((totalMinutes - day * cd) / ch),
        minute = Math.round(totalMinutes - day * cd - hour * ch),
        pad = n => { return n < 10 ? '0' + n : n; };
    if (minute === 60) {
        hour++;
        minute = 0;
    }
    if (hour === 24) {
        day++;
        hour = 0;
    }
    return [(day > 0 ? `${day}` : "")].join(" ");
}

$(document).ready(function () {
    // start PR PROCESS
    chartPrProcess = Highcharts.chart('prProcess', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                color: '#DDDF0D', // yellow
                thickness: 20
            }, {
                from: 7,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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


    // start Superior Approval
    chartSuperiorApproval = Highcharts.chart('superiorApproval', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Superior Approval

    // start Lv1
    chartL1 = Highcharts.chart('l1', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Lv1

    // start Lv2
    chartL2 = Highcharts.chart('l2', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Lv2

    // start Lv3
    chartL3 = Highcharts.chart('l3', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Lv3

    // start Lv4
    chartL4 = Highcharts.chart('l4', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Lv4

    // start Lv5
    chartL5 = Highcharts.chart('l5', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Lv5

    // start Lv6
    chartL6 = Highcharts.chart('l6', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Lv6

    // start Lv7
    chartL7 = Highcharts.chart('l7', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
        },

        plotOptions: {
            gauge: {
                wrap: false
            }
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
            max: 10,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 2,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 2,
                to: 10,
                color: '#DF5353', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'Lead Time',
            data: [0],
            tooltip: {
                valueSuffix: ' Days'
            },
            dataLabels: {
                format: '{y} Days',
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

    // end Lv7

    // start SLA
    chartSLA = Highcharts.chart('sla', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '80%'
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
            max: 100,
            tickPixelInterval: 72,
            tickPosition: 'inside',
            tickColor: Highcharts.defaultOptions.chart.backgroundColor || '#FFFFFF',
            tickLength: 20,
            tickWidth: 0,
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
                to: 25,
                color: '#DF5353', // green
                thickness: 20
            }, {
                from: 25,
                to: 50,
                color: '#DDDF0D', // light green
                thickness: 20
            }, {
                from: 50,
                to: 75,
                color: '#90EE90', // yellow
                thickness: 20
            }, {
                from: 75,
                to: 100,
                color: '#55BF3B', // red
                thickness: 20
            }]
        },

        series: [{
            name: 'SLA 2 HK',
            data: [0],
            tooltip: {
                valueSuffix: ' %'
            },
            dataLabels: {
                format: '{y} %',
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

    LoadEmployee();

    // Add some life
    let interval = setInterval(() => {
        LoadGetSpeedoReport(user);
    }, 600000);
    // end SLA

});