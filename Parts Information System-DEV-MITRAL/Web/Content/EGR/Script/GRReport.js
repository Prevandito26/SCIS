var user = '';

// Kode Lama Desfara
// Tambahan Desfara
//$(document).ready(function () {
//    $('#dpCreatedBy2').append(
//        `<option value="${Email}" selected>${Email}</option>`
//    );

//    $('#dpCreatedByValue').val(Email);
//});
// Tambahan Desfara End
// Kode Lama Desfara


// Kode Lama Desfara
//function LoadEmployee() {
//    return $.ajax({
//        url: '/EPR/GetDetailEmployePR',
//        type: 'GET',
//        dataType: 'json',
//        success: function (data) {
//            console.log('Data Employee');
//            console.log(data.Data.Employee);
//            /*
//            if (data.Data.Employee.length > 0) {
//                // Set pre-selected values
//                user = data.Data.Employee[0].SAP_User_ID
//                DeptBranch = data.Data.Employee[0].Department_Id + '-' + data.Data.Employee[0].Department_Name
//                //??? LoadGetCardReport(user, DeptBranch)
//                //LoadGetSpeedoReport(user)
//            }
//            else {
//                let prUrl = $('#purchaseRequestData').data('purchase-request-url');
//                Swal.fire({
//                    title: 'Email Not Registered',
//                    text: 'Email has not been registered on the application, please contact Administration SCIS!',
//                    icon: 'error',
//                    confirmButtonText: 'OK',
//                    allowOutsideClick: false,
//                    allowEscapeKey: false
//                }).then((result) => {
//                    if (result.isConfirmed) {
//                        window.location.href = prUrl;
//                    }
//                });
//            }
//            */
//        },
//        error: function (error) {
//            console.log(error);
//        }
//    });
//}
// Kode Lama Desfara

function CustomFilterForUser() {
    return $.ajax({
        url: '/EGR/GetUserDetailForViewReport',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            console.log('Data UserDetailForViewReport');
            console.log(data.Data.UserDetailForViewReport);
            var dtv = data.Data.UserDetailForViewReport;

            if (dtv !== null) {
                if (dtv.Role == "Admin") {
                    //$("#dpBusinessArea").val('').trigger('change');
                    //$("#dpPlant").val('').trigger('change');
                    $("#dpBusinessArea").empty();
                    $("#dpPlant").empty();
                }
                else if (dtv.Role == "Branch Manager") {
                    var $BusinessArea = $("<option selected='selected'></option>").val(dtv.BusinessAreaId).text(dtv.BusinessAreaId + '-' + dtv.BusinessAreaDesc);
                    $("#dpBusinessArea").append($BusinessArea).trigger('change');

                    var $Plant = $("<option selected='selected'></option>").val(dtv.PlantId).text(dtv.PlantId + '-' + dtv.PlantDesc);
                    $("#dpPlant").append($Plant).trigger('change');

                    $("#dpBusinessArea").prop('disabled', true);
                    //$("#dpPlant").prop('disabled', true);
                }
                else {//Requestor Only
                    var $BusinessArea = $("<option selected='selected'></option>").val(dtv.BusinessAreaId).text(dtv.BusinessAreaId + '-' + dtv.BusinessAreaDesc);
                    $("#dpBusinessArea").append($BusinessArea).trigger('change');
                    $("#dpPlant").val('').trigger('change');

                    $("#dpBusinessArea").prop('disabled', true);
                    //$("#dpPlant").prop('disabled', true);
                }


            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadGetCardReport(month, year, email, bsAreas, plantIds) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetCardReport',
            type: 'GET',
            dataType: 'json',
            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
            success: function (data) {
                var data = data.Data.ListCardReport;
                let total = 0;
                console.debug(data)

                if (data !== null) {
                    if (data.length > 0) {
                        var Total = 0;
                        $.each(data, function (key, val) {
                            if (val.Status == 'Total') {
                                Total = val.Count;
                                $("#ytd").html(val.Count);
                            }

                            if (val.Status == "Cancelled") {
                                $("#canceled").html(val.Count);
                            } else if (val.Status == "NonCancelled") {
                                $("#completed").html(val.Count);
                            }
                        });
                    }
                } else {
                    $("#ytd").html(0);
                    $("#canceled").html(0);
                    $("#completed").html(0);
                }
                resolve();
            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        });
    });
}

// TODOS: Dashboard
function FillCardReport(datas) {
    if (datas !== null) {
        if (datas.length > 0) {
            var Total = 0;
            $.each(datas, function (key, val) {
                if (val.Status == 'Total') {
                    Total = val.Count;
                    $("#ytd").html(val.Count);
                }

                if (val.Status == "Cancelled") {
                    $("#canceled").html(val.Count);
                } else if (val.Status == "NonCancelled") {
                    $("#completed").html(val.Count);
                }
            })
        }
    } else {
        $("#ytd").html(0);
        $("#canceled").html(0);
        $("#completed").html(0);
    }
}

// Kode Lama Desfara
//function FillCardPerformanceReport(datas){
//    if (datas !== null){
//        if (datas.length > 0){
//            var Total = 0;
//            $.each(datas, function (key, val) {
//                if (val.Status == 'Very Satisfied') {
//                    $("#vsatisfied").html(val.Count);
//                } else if (val.Status == "Satisfied") {
//                    $("#satisfied").html(val.Count);
//                } else if (val.Status == "Unsatisfied") {
//                    $("#unsatisfied").html(val.Count);
//                } else if (val.Status == "Poor") {
//                    $("#poor").html(val.Count);
//                }
//            });
//        }
//    }else{
//        $("#ytd").html(0);
//        $("#canceled").html(0);
//        $("#completed").html(0);
//    }
//}
// Kode Lama Desfara End

// Tambahan Desfara
function FillCardPerformanceReport(datas = []) {
    resetCardPerformance();

    if (!Array.isArray(datas) || datas.length === 0) return;

    datas.forEach(val => {
        switch (val.Status) {
            case 'Very Satisfied':
                $("#vsatisfied").html(val.Count);
                break;
            case 'Satisfied':
                $("#satisfied").html(val.Count);
                break;
            case 'Unsatisfied':
                $("#unsatisfied").html(val.Count);
                break;
            case 'Poor':
                $("#poor").html(val.Count);
                break;
        }
    });
}
// Tambahan Desfara End

function FillPieNonSHEReport(datas) {
    let total = 0;
    var series = [{
        data: [
            {
                name: 'Very Satisfied',
                y: 30,
                color: '#3E9C46'
            },
            {
                name: 'Satisfied',
                y: 40,
                color: '#86A722'
            },
            {
                name: 'Unsatisfied',
                y: 20,
                color: '#CDB400'
            },
            {
                name: 'Poor',
                y: 10,
                color: '#B1270B'
            }
        ],
        innerSize: '80%'
    }];
    if (datas.length > 0) {
        var sum = 0;
        var count = 0;
        $.each(datas, function (key, val) {
            if (val.Status == 'Very Satisfied') {
                series[0].data[0].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Satisfied") {
                series[0].data[1].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Unsatisfied") {
                series[0].data[2].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Poor") {
                series[0].data[3].y = Math.round(val.Percentage, 2);
            }

            if (val.PerformanceReview > 0) {
                count += 1;
            }
            sum += val.PerformanceReview;
        });

        var performance = sum / (count == 0 ? 1 : count);

        if (performance > 0 && performance <= 1.50) {
            nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji3 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 1.51 && performance <= 2.50) {
            nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji2 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 2.51 && performance <= 3.25) {
            nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji1 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 3.26 && performance <= 4.00) {
            nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else {
            nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;">AVG : ' + performance.toFixed(2) + '</div>' });
        }
        nonshe.update({
            series: series
        }, true, true);
    }
}

function FillPieSHEReport(datas) {
    let total = 0;
    var series = [{
        data: [
            {
                name: 'Very Satisfied',
                y: 30,
                color: '#3E9C46'
            },
            {
                name: 'Satisfied',
                y: 40,
                color: '#86A722'
            },
            {
                name: 'Unsatisfied',
                y: 20,
                color: '#CDB400'
            },
            {
                name: 'Poor',
                y: 10,
                color: '#B1270B'
            }
        ],
        innerSize: '80%'
    }];
    if (datas.length > 0) {
        var sum = 0;
        var count = 0;
        $.each(datas, function (key, val) {
            if (val.Status == 'Very Satisfied') {
                series[0].data[0].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Satisfied") {
                series[0].data[1].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Unsatisfied") {
                series[0].data[2].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Poor") {
                series[0].data[3].y = Math.round(val.Percentage, 2);
            }
            if (val.PerformanceReview > 0) {
                count += 1;
            }
            sum += val.PerformanceReview;
        });

        var performance = sum / (count == 0 ? 1 : count);

        if (performance > 0 && performance <= 1.50) {
            she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji3 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 1.51 && performance <= 2.50) {
            she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji2 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 2.51 && performance <= 3.25) {
            she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji1 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 3.26 && performance <= 4.00) {
            she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else {
            she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;">AVG : ' + performance.toFixed(2) + '</div>' });
        }
        console.log(series);
        she.update({
            series: series
        }, true, true);
    }
}

function FillAllPieSHEReport(datas) {
    let total = 0;
    var series = [{
        data: [
            {
                name: 'Very Satisfied',
                y: 30,
                color: '#3E9C46'
            },
            {
                name: 'Satisfied',
                y: 40,
                color: '#86A722'
            },
            {
                name: 'Unsatisfied',
                y: 20,
                color: '#CDB400'
            },
            {
                name: 'Poor',
                y: 10,
                color: '#B1270B'
            }
        ],
        innerSize: '80%'
    }];
    if (datas.length > 0) {
        var sum = 0;
        var count = 0;
        $.each(datas, function (key, val) {
            if (val.Status == 'Very Satisfied') {
                series[0].data[0].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Satisfied") {
                series[0].data[1].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Unsatisfied") {
                series[0].data[2].y = Math.round(val.Percentage, 2);
            } else if (val.Status == "Poor") {
                series[0].data[3].y = Math.round(val.Percentage, 2);
            }
            if (val.PerformanceReview > 0) {
                count += 1;
            }
            sum += val.PerformanceReview
        });

        var performance = sum / (count == 0 ? 1 : count);

        if (performance > 0 && performance <= 1.50) {
            vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji3 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 1.51 && performance <= 2.50) {
            vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji2 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 2.51 && performance <= 3.25) {
            vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji1 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else if (performance >= 3.26 && performance <= 4.00) {
            vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
        } else {
            vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;">AVG : ' + performance.toFixed(2) + '</div>' });
        }
        console.log(series);
        vendorPerformance.update({
            series: series
        }, true, true);
    }
}

//function FillTrendReport(datas) {
//    let total = 0;
//    var series = [];

//    for (var i = 0; i < datas.length; i++) {
//        var yearIndex = series.findIndex(item => item.name === datas[i].YearNumber);

//        if (yearIndex === -1) {
//            series.push({
//                name: datas[i].YearNumber,
//                data: []
//            });
//            yearIndex = series.length - 1;
//        }
//        series[yearIndex].data.push(datas[i].PerformanceReview);
//    }
//    const colors = ['#F7A100', '#00E272'];
//    series.forEach((s, index) => {
//        if (colors[index]) {
//            s.color = colors[index];
//        }
//    });
//    trendPerformance.update({
//        series: series
//    }, true, true);
//}

function FillTrendReport(datas) {

    if (!datas || datas.length === 0) {
        trendPerformance.update({ series: [] }, true, true);
        return;
    }

    let series = [];

    datas.forEach(item => {

        let yearIndex = series.findIndex(s => s.name === item.YearNumber);

        if (yearIndex === -1) {
            series.push({
                name: item.YearNumber,
                data: Array(12).fill(null)
            });
            yearIndex = series.length - 1;
        }

        let monthIndex = item.Month - 1;

        if (monthIndex >= 0 && monthIndex < 12) {
            series[yearIndex].data[monthIndex] = item.PerformanceReview;
        }
    });

    const colors = ['#F7A100', '#00E272'];

    series.forEach((s, index) => {
        if (colors[index]) {
            s.color = colors[index];
        }
    });

    trendPerformance.update({
        series: series
    }, true, true);
}

//function FillSpeedoReport(data) {
//    if (data.Data.Error === false) {
//        const dtDash = data.Data.GRSpeedoReport;

//        if (chartGrProcess && !chartGrProcess.renderer.forExport) {
//            const point = chartGrProcess.series[0].points[0];
//            let newVal = dtDash.AvgLeadTime / 60 / 24;
//            newVal = RoundWorkdays(newVal);
//            point.update(Number(newVal.toFixed(2)));

//            $("#grProcessAVG").html("AVG Process : " + minutesToDays(dtDash.AvgLeadTime, 1));
//            $("#gr2HK").html("SLA 2HK : " + dtDash.SLA2HKPerc + " %");
//            $("#grMT2HK").html("SLA > 2HK : " + dtDash.SLAMoreThan2HKPerc + " %");
//        }
//    } else {
//        alert("Data is not found");
//        $("#grProcessAVG").html("AVG Process : " + "-");
//        $("#gr2HK").html("SLA 2HK : " + " - " + " %");
//        $("#grMT2HK").html("SLA > 2HK : " + " - " + " %");

//        if (chartGrProcess && !chartGrProcess.renderer.forExport) {
//            const point = chartGrProcess.series[0].points[0];
//            let newVal = 0;
//            newVal = RoundWorkdays(newVal);
//            point.update(Number(newVal.toFixed(2)));
//        }
//    }
//}

function FillSpeedoReport(data) {

    if (!data || !data.Data) {
        console.error("Invalid response structure");
        return;
    }

    if (data.Data.Error === false && data.Data.GRSpeedoReport) {

        const dtDash = data.Data.GRSpeedoReport;

        if (chartGrProcess &&
            chartGrProcess.series &&
            chartGrProcess.series.length > 0 &&
            chartGrProcess.series[0].points.length > 0 &&
            !chartGrProcess.renderer.forExport) {

            const point = chartGrProcess.series[0].points[0];

            let newVal = (dtDash.AvgLeadTime || 0) / 60 / 24;
            newVal = RoundWorkdays(newVal);

            point.update(Number(newVal.toFixed(2)));
        }

        $("#grProcessAVG").html("AVG Process : " +
            (dtDash.AvgLeadTime ? minutesToDays(dtDash.AvgLeadTime, 1) : "-"));

        $("#gr2HK").html("SLA 2HK : " +
            (dtDash.SLA2HKPerc ?? "-") + " %");

        $("#grMT2HK").html("SLA > 2HK : " +
            (dtDash.SLAMoreThan2HKPerc ?? "-") + " %");

    } else {

        alert("Data is not found");

        $("#grProcessAVG").html("AVG Process : -");
        $("#gr2HK").html("SLA 2HK : - %");
        $("#grMT2HK").html("SLA > 2HK : - %");

        if (chartGrProcess &&
            chartGrProcess.series &&
            chartGrProcess.series.length > 0 &&
            chartGrProcess.series[0].points.length > 0 &&
            !chartGrProcess.renderer.forExport) {

            const point = chartGrProcess.series[0].points[0];
            point.update(0);
        }
    }
}

//function FillTrendLine(datas) {
//    let total = 0;

//    var series = [];

//    // Iterate over the JSON data
//    for (var i = 0; i < datas.length; i++) {
//        // Check if the year already exists in the formatted data
//        var yearIndex = series.findIndex(item => item.name === datas[i].YearNumber);

//        // If the year doesn't exist, add it to the formatted data array
//        if (yearIndex === -1) {
//            series.push({
//                name: datas[i].YearNumber,
//                data: []
//            });
//            yearIndex = series.length - 1;
//        }

//        // Add performance review data for each month to the respective year
//        series[yearIndex].data.push(minutesToOnlyDaysInNumber(datas[i].PerformanceReview, 1));
//    }

//    series[0].color = '#F7A100';
//    series[1].color = '#00E272';
//    trendLeadTime.update({
//        series: series
//    }, true, true);
//}

function FillTrendLine(datas) {

    if (!datas || datas.length === 0) {
        console.warn("No trend data");
        trendLeadTime.update({ series: [] }, true, true);
        return;
    }

    let series = [];

    datas.forEach(item => {

        let yearIndex = series.findIndex(s => s.name === item.YearNumber);

        if (yearIndex === -1) {
            series.push({
                name: item.YearNumber,
                data: Array(12).fill(0) // selalu 12 bulan
            });
            yearIndex = series.length - 1;
        }

        const monthIndex = item.Month - 1;

        if (monthIndex >= 0 && monthIndex < 12) {
            series[yearIndex].data[monthIndex] =
                minutesToOnlyDaysInNumber(item.PerformanceReview || 0, 1);
        }
    });

    // Set warna aman (tidak hardcoded index)
    const colors = ['#F7A100', '#00E272'];

    series.forEach((s, index) => {
        if (colors[index]) {
            s.color = colors[index];
        }
    });

    trendLeadTime.update({
        series: series
    }, true, true);
}
function LoadDashboardReport(emails, start_date, end_date, bsAreas, plantIds, vendors, regions) {
    let param = { email: emails, start_date: start_date, end_date: end_date, bsAreas: bsAreas, plantIds: plantIds, vendors: vendors, regions: regions }
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetReportDashboard',
            type: 'GET',
            dataType: 'json',
            data: param,
            success: function (data) {
                if (data.Data.ListCardReport !== null) {
                    FillCardReport(data.Data.ListCardReport);
                }
                if (data.Data.ListCardPerformanceReport !== null) {
                    FillCardPerformanceReport(data.Data.ListCardPerformanceReport);
                }

                if (data.Data.ListPieReport !== null) {
                    FillPieNonSHEReport(data.Data.ListPieReport)
                }

                if (data.Data.ListPieSHEReport !== null) {
                    FillPieSHEReport(data.Data.ListPieSHEReport)
                }

                if (data.Data.ListPieAllSHEReport !== null) {
                    FillAllPieSHEReport(data.Data.ListPieAllSHEReport)
                }

                if (data.Data.ListTrendReport !== null) {
                    FillTrendReport(data.Data.ListTrendReport)
                }

                if (data.Data.GRSpeedoReport !== null) {
                    FillSpeedoReport(data)
                }

                if (data.Data.ListTrendLeadTimeReport !== null) {
                    FillTrendLine(data.Data.ListTrendLeadTimeReport)
                }

            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        })
    });
}
// Tambahan Desfara
function resetCardPerformance() {
    $("#vsatisfied").html(0);
    $("#satisfied").html(0);
    $("#unsatisfied").html(0);
    $("#poor").html(0);
}
// Tambahan Desfara End

// Kode Lama Desfara

//function LoadGetCardPerformanceReport(month, year, email, bsAreas, plantIds) {
//    resetCardPerformance();
//    return new Promise((resolve, reject) => {
//        $.ajax({
//            url: '/EGR/GetCardPerformanceReport',
//            type: 'GET',
//            dataType: 'json',
//            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
//            success: function (data) {
//                var data = data.Data.ListCardReport;
//                let total = 0;

//                if (data.length > 0) {
//                    $.each(data, function (key, val) {
//                        if (val.Status == 'Very Satisfied') {
//                            $("#vsatisfied").html(val.Count);
//                        } else if (val.Status == "Satisfied") {
//                            $("#satisfied").html(val.Count);
//                        } else if (val.Status == "Unsatisfied") {
//                            $("#unsatisfied").html(val.Count);
//                        } else if (val.Status == "Poor") {
//                            $("#poor").html(val.Count);
//                        }
//                    });
//                } else {
//                    $("#vsatisfied").html(0);
//                    $("#satisfied").html(0);
//                    $("#unsatisfied").html(0);
//                    $("#poor").html(0);
//                }
//                resolve();
//            },
//            error: function (error) {
//                console.log(error);
//                reject(error);
//            }
//        });
//    });
//}

// Kode Lama Desfara End

// Tambahan Desfara
function LoadGetCardPerformanceReport(month, year, email, bsAreas, plantIds) {
    resetCardPerformance();

    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetCardPerformanceReport',
            type: 'GET',
            dataType: 'json',
            data: { month, year, email, bsAreas, plantIds },
            success: function (res) {

                const list = res && res.Data && Array.isArray(res.Data.ListCardReport)
                    ? res.Data.ListCardReport
                    : [];

                if (list.length === 0) {
                    resolve();
                    return;
                }

                list.forEach(val => {
                    switch (val.Status) {
                        case 'Very Satisfied':
                            $("#vsatisfied").html(val.Count);
                            break;
                        case 'Satisfied':
                            $("#satisfied").html(val.Count);
                            break;
                        case 'Unsatisfied':
                            $("#unsatisfied").html(val.Count);
                            break;
                        case 'Poor':
                            $("#poor").html(val.Count);
                            break;
                    }
                });

                resolve();
            },
            error: function (error) {
                console.error(error);
                resetCardPerformance();
                reject(error);
            }
        });
    });
}
// Tambahan Desfara End

function LoadGetPieNonSHEReport(month, year, email, bsAreas, plantIds) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetPieNonSHEReport',
            type: 'GET',
            dataType: 'json',
            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
            success: function (data) {
                var data = data.Data.ListPieReport;
                let total = 0;
                var series = [{
                    data: [
                        {
                            name: 'Very Satisfied',
                            y: 30,
                            color: '#3E9C46'
                        },
                        {
                            name: 'Satisfied',
                            y: 40,
                            color: '#86A722'
                        },
                        {
                            name: 'Unsatisfied',
                            y: 20,
                            color: '#CDB400'
                        },
                        {
                            name: 'Poor',
                            y: 10,
                            color: '#B1270B'
                        }
                    ],
                    innerSize: '80%'
                }];
                if (data.length > 0) {
                    var sum = 0;
                    var count = 0;
                    $.each(data, function (key, val) {
                        if (val.Status == 'Very Satisfied') {
                            series[0].data[0].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Satisfied") {
                            series[0].data[1].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Unsatisfied") {
                            series[0].data[2].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Poor") {
                            series[0].data[3].y = Math.round(val.Percentage, 2);
                        }

                        if (val.PerformanceReview > 0) {
                            count += 1;
                        }
                        sum += val.PerformanceReview;
                    });

                    var performance = sum / (count == 0 ? 1 : count);

                    if (performance > 0 && performance <= 1.50) {
                        nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji3 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 1.51 && performance <= 2.50) {
                        nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji2 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 2.51 && performance <= 3.25) {
                        nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji1 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 3.26 && performance <= 4.00) {
                        nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else {
                        nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;">AVG : ' + performance.toFixed(2) + '</div>' });
                    }
                    console.log(series);
                    nonshe.update({
                        series: series
                    }, true, true);
                }
                resolve();
            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        });
    });
}

function LoadGetPieSHEReport(month, year, email, bsAreas, plantIds) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetPieSHEReport',
            type: 'GET',
            dataType: 'json',
            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
            success: function (data) {
                var data = data.Data.ListPieReport;
                let total = 0;

                var series = [{
                    data: [
                        {
                            name: 'Very Satisfied',
                            y: 30,
                            color: '#3E9C46'
                        },
                        {
                            name: 'Satisfied',
                            y: 40,
                            color: '#86A722'
                        },
                        {
                            name: 'Unsatisfied',
                            y: 20,
                            color: '#CDB400'
                        },
                        {
                            name: 'Poor',
                            y: 10,
                            color: '#B1270B'
                        }
                    ],
                    innerSize: '80%'
                }];
                if (data.length > 0) {
                    var sum = 0;
                    var count = 0;
                    $.each(data, function (key, val) {
                        if (val.Status == 'Very Satisfied') {
                            series[0].data[0].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Satisfied") {
                            series[0].data[1].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Unsatisfied") {
                            series[0].data[2].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Poor") {
                            series[0].data[3].y = Math.round(val.Percentage, 2);
                        }
                        if (val.PerformanceReview > 0) {
                            count += 1;
                        }
                        sum += val.PerformanceReview;
                    });

                    var performance = sum / (count == 0 ? 1 : count);

                    if (performance > 0 && performance <= 1.50) {
                        she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji3 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 1.51 && performance <= 2.50) {
                        she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji2 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 2.51 && performance <= 3.25) {
                        she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji1 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 3.26 && performance <= 4.00) {
                        she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else {
                        she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;">AVG : ' + performance.toFixed(2) + '</div>' });
                    }
                    console.log(series);
                    she.update({
                        series: series
                    }, true, true);
                }
                resolve();
            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        });
    });
}

function LoadGetPieAllSHEReport(month, year, email, bsAreas, plantIds) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetPieAllSHEReport',
            type: 'GET',
            dataType: 'json',
            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
            success: function (data) {
                var data = data.Data.ListPieReport;
                let total = 0;

                var series = [{
                    data: [
                        {
                            name: 'Very Satisfied',
                            y: 30,
                            color: '#3E9C46'
                        },
                        {
                            name: 'Satisfied',
                            y: 40,
                            color: '#86A722'
                        },
                        {
                            name: 'Unsatisfied',
                            y: 20,
                            color: '#CDB400'
                        },
                        {
                            name: 'Poor',
                            y: 10,
                            color: '#B1270B'
                        }
                    ],
                    innerSize: '80%'
                }];
                if (data.length > 0) {
                    var sum = 0;
                    var count = 0;
                    $.each(data, function (key, val) {
                        if (val.Status == 'Very Satisfied') {
                            series[0].data[0].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Satisfied") {
                            series[0].data[1].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Unsatisfied") {
                            series[0].data[2].y = Math.round(val.Percentage, 2);
                        } else if (val.Status == "Poor") {
                            series[0].data[3].y = Math.round(val.Percentage, 2);
                        }
                        if (val.PerformanceReview > 0) {
                            count += 1;
                        }
                        sum += val.PerformanceReview
                    });

                    var performance = sum / (count == 0 ? 1 : count);

                    if (performance > 0 && performance <= 1.50) {
                        vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji3 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 1.51 && performance <= 2.50) {
                        vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji2 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 2.51 && performance <= 3.25) {
                        vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji1 + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else if (performance >= 3.26 && performance <= 4.00) {
                        vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji + '" alt="SVG Demo"/><br>AVG : ' + performance.toFixed(2) + '</div>' });
                    } else {
                        vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;">AVG : ' + performance.toFixed(2) + '</div>' });
                    }
                    console.log(series);
                    vendorPerformance.update({
                        series: series
                    }, true, true);
                }

                resolve();
            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        });
    });
}

function LoadGetTrendPerformance(month, year, email, bsAreas, plantIds) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetTrendPerformance',
            type: 'GET',
            dataType: 'json',
            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
            success: function (data) {
                var data = data.Data.ListTrendReport;
                let total = 0;

                var series = [];

                // Iterate over the JSON data
                for (var i = 0; i < data.length; i++) {
                    console.log(data[i]);
                    // Check if the year already exists in the formatted data
                    var yearIndex = series.findIndex(item => item.name === data[i].YearNumber);

                    // If the year doesn't exist, add it to the formatted data array
                    if (yearIndex === -1) {
                        series.push({
                            name: data[i].YearNumber,
                            data: []
                        });
                        yearIndex = series.length - 1;
                    }

                    // Add performance review data for each month to the respective year
                    series[yearIndex].data.push(data[i].PerformanceReview);
                }

                const colors = ['#F7A100', '#00E272'];
                series.forEach((s, index) => {
                    if (colors[index]) {
                        s.color = colors[index];
                    }
                });
                trendPerformance.update({
                    series: series
                }, true, true);

                resolve();
            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        });
    });
}

function LoadGetTrendLeadTime(month, year, email, bsAreas, plantIds) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetTrendLeadTime',
            type: 'GET',
            dataType: 'json',
            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
            success: function (data) {
                var data = data.Data.ListTrendReport;
                let total = 0;

                var series = [];

                // Iterate over the JSON data
                for (var i = 0; i < data.length; i++) {
                    // Check if the year already exists in the formatted data
                    var yearIndex = series.findIndex(item => item.name === data[i].YearNumber);

                    // If the year doesn't exist, add it to the formatted data array
                    if (yearIndex === -1) {
                        series.push({
                            name: data[i].YearNumber,
                            data: []
                        });
                        yearIndex = series.length - 1;
                    }

                    // Add performance review data for each month to the respective year
                    series[yearIndex].data.push(minutesToOnlyDaysInNumber(data[i].PerformanceReview, 1));
                }

                series[0].color = '#F7A100';
                series[1].color = '#00E272';
                trendLeadTime.update({
                    series: series
                }, true, true);

                resolve();
            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        });
    });
}

function LoadGetSpeedoReport(month, year, email, bsAreas, plantIds) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/EGR/GetSpeedoReport',
            type: 'GET',
            dataType: 'json',
            data: { month: month, year: year, email: email, bsAreas: bsAreas, plantIds: plantIds },
            success: function (response) {
                if (response.Data.Error === false) {

                    const dtDash = response.Data.GRSpeedoReport;

                    if (chartGrProcess && !chartGrProcess.renderer.forExport) {
                        const point = chartGrProcess.series[0].points[0];
                        let newVal = dtDash.AvgLeadTime / 60 / 24;
                        newVal = RoundWorkdays(newVal);
                        point.update(Number(newVal.toFixed(2)));

                        $("#grProcessAVG").html("AVG Process : " + minutesToDays(dtDash.AvgLeadTime, 1));
                        $("#gr2HK").html("SLA 2HK : " + dtDash.SLA2HKPerc + " %");
                        $("#grMT2HK").html("SLA > 2HK : " + dtDash.SLAMoreThan2HKPerc + " %");
                    }
                } else {
                    alert("Data is not found");
                    $("#grProcessAVG").html("AVG Process : " + "-");
                    $("#gr2HK").html("SLA 2HK : " + " - " + " %");
                    $("#grMT2HK").html("SLA > 2HK : " + " - " + " %");

                    if (chartGrProcess && !chartGrProcess.renderer.forExport) {
                        const point = chartGrProcess.series[0].points[0];
                        let newVal = 0;
                        newVal = RoundWorkdays(newVal);
                        point.update(Number(newVal.toFixed(2)));
                    }
                }

                resolve();
            },
            error: function (error) {
                console.log(error);
                reject(error);
            }
        });
    })
}

function loadDataSequential(month, year, email, bsAreas, plantIds) {
    LoadGetCardReport(month, year, email, bsAreas, plantIds)
        .then(() => {
            return LoadGetCardPerformanceReport(month, year, email, bsAreas, plantIds);
        })
        .then(() => {
            return LoadGetPieNonSHEReport(month, year, email, bsAreas, plantIds);
        })
        .then(() => {
            return LoadGetPieSHEReport(month, year, email, bsAreas, plantIds);
        })
        .then(() => {
            return LoadGetPieAllSHEReport(month, year, email, bsAreas, plantIds);
        })
        .then(() => {
            return LoadGetTrendPerformance(month, year, email, bsAreas, plantIds);
        })
        .then(() => {
            return LoadGetTrendLeadTime(month, year, email, bsAreas, plantIds);
        })
        .then(() => {
            return LoadGetSpeedoReport(month, year, email, bsAreas, plantIds);
        })
        .then(() => {
            console.log("All reports loaded successfully");
        })
        .catch((error) => {
            console.error("Error loading reports:", error);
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

function minutesToOnlyDaysInNumber(min, ep) {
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
    return day ?? 0;
}

function RoundWorkdays(days) {
    if (days > 0 && days < 1) {
        return 1;
    } else {
        return days
    }
}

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



    var date = new Date();
    var month = date.getMonth() + 1;
    var year = date.getFullYear();

    // Get the current year
    var currentYear = date.getFullYear();

    // Get the select element
    var selectElement = document.getElementById("dpYear");

    //// Loop from 2018 until the current year and add options
    for (i = 2018; i <= currentYear; i++) {
        $("#dpYear").append('<option value="' + i + '">' + i + '</option>')
    }

    $("#dpBusinessArea").select2({
        minimumInputLength: 3,
        placeholder: "Select Business Area",
        ajax: {
            url: "/EGR/GetBusinessAreaFilter",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    start_date: $("#dpStartDate").val(),
                    end_date: $("#dpEndDate").val(),
                    search: params.term
                }
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                var data = data.Data.ReportFilterBusinessArea;
                let modifiedData = data.map(obj => {
                    return {
                        ...obj,
                        id: `${obj.Area}`,
                        text: `${obj.Area}`
                    }
                })
                return {
                    results: modifiedData
                }
            },
            cache: true
        },
    });


    // Start zenitlaena 260302
    $("#dpPlant").select2({
        minimumInputLength: 3,
        placeholder: "Select a Plant",
        ajax: {
            url: "/EGR/GetPlantFilter",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                var data = data.Data.ReportFilterPlant;
                let modifiedData = data.map(obj => {
                    const normalized = obj.Plant
                        ? obj.Plant.trim().replace(/\s*-\s*/g, ' - ')
                        : obj.PlantId;
                    return {
                        ...obj,
                        id: `${obj.PlantId}`,
                        text: normalized
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
    });
    // END

    //$("#dpPlant").select2({
    //    //minimumInputLength: 3,
    //    placeholder: "Select Plant",
    //    //ajax: {
    //    //    url: "/EGR/GetPlantFilter",
    //    //    dataType: 'json',
    //    //    delay: 1000,
    //    //    data: { businessAreaId: $("#dpBusinessArea").val()},
    //    //    processResults: function (data) {
    //    //        // Transforms the top-level key of the response object from 'items' to 'results'
    //    //        // console.log(data);
    //    //        var data = data.Data.ListPlantID;
    //    //        let modifiedData = data.map(obj => {
    //    //            return {
    //    //                ...obj,
    //    //                id: `${obj.PlantCode}`,
    //    //                text: `${obj.PlantCode} - ${obj.Name1}` // Concatenating id and text
    //    //            };
    //    //        });
    //    //        // console.log(modifiedData);
    //    //        // Transforms the top-level key of the response object from 'items' to 'results'
    //    //        return {
    //    //            results: modifiedData
    //    //        };
    //    //    },
    //    //    cache: true
    //    //},
    //});

    $("#dpCreatedBy").select2({
        minimumInputLength: 3,
        placeholder: "Select User"
    });

    $("#dpVendor").select2({
        minimumInputLength: 3,
        placeholder: "Select Vendor"
    });

    $("#dpMonth").select2({
        placeholder: "Select a Month"
    });

    $("#dpYear").select2({
        placeholder: "Select a Year"
    });

    //$("#dpMonth").val(month).trigger('change');

    $("#dpYear").val(currentYear).trigger('change');

    // $("#dpBusinessArea").on('change', function () {
    //     const ba = $("#dpBusinessArea").val();
    //     console.log(ba)
    //     // Reset plant setiap BA berubah
    //     $("#dpPlant").val(null).trigger('change');
    //     $("#dpPlant").empty();

    //     if (ba && ba.length > 0) {
    //         $("#dpPlant").prop('disabled', false);

    //         // Pindahkan proses ajax dpPlant ke sini
    //         $.ajax({
    //             url: "/EGR/GetPlantFilter",
    //             type: "GET",
    //             dataType: "json",
    //             data: {
    //                 // jika endpoint butuh pencarian, bisa tambahkan parameter search sesuai kebutuhan
    //                 businessAreaId: ba // kirim BA terpilih agar server memfilter plant
    //             },
    //             success: function (resp) {
    //                 var list = resp?.Data?.ReportFilterPlant || [];
    //                 // Map hasil API ke opsi select2
    //                 list.forEach(obj => {
    //                     const $opt = $("<option></option>")
    //                         .val(obj.PlantCode)
    //                         .text(`${obj.PlantCode} - ${obj.Name1}`);
    //                     $("#dpPlant").append($opt);
    //                 });
    //                 // Trigger agar select2 render opsi baru
    //                 $("#dpPlant").trigger('change.select2');
    //             },
    //             error: function (err) {
    //                 console.log(err);
    //                 // Jika error, disable kembali plant
    //                 $("#dpPlant").prop('disabled', true);
    //             }
    //         });
    //     } else {
    //         // Jika BA kosong, disable plant dan kosongkan opsi
    //         $("#dpPlant").prop('disabled', true);
    //     }
    // });


    // $("#dpPlant").on('select2:select', function () {
    //     const plantId = $("#dpPlant").val();
    //     // Reset createdBy setiap plant berubah
    //     $("#dpCreatedBy").val(null).trigger('change');
    //     $("#dpCreatedBy").empty();
    //     console.log(plantId)
    //     $("#dpCreatedBy").prop('disabled', false);
    //     if (plantId && plantId.length > 0) {


    //         $.ajax({
    //             url: "/EGR/GetCreatedByFilter",
    //             type: "GET",
    //             dataType: "json",
    //             data: {
    //                 plantId: plantId
    //             },
    //             success: function (resp) {
    //                 console.log(resp)
    //                 var list = resp?.Data?.ReportFilterCreatedBy || [];
    //                 list.forEach(obj => {
    //                     const $opt = $("<option></option>")
    //                         .val(obj.Employee_Id)
    //                         .text(`${obj.Employee_Id} - ${obj.Employee_Name}`);
    //                     $("#dpCreatedBy").append($opt);
    //                 });
    //                 // Trigger agar select2 render opsi baru
    //                 $("#dpCreatedBy").trigger('change.select2');
    //             },
    //             error: function (err) {
    //                 console.log(err);
    //                 $("#dpCreatedBy").prop('disabled', true);
    //             }
    //         });
    //     } else {
    //         $("#dpCreatedBy").prop('disabled', true);
    //     }
    // });

    $(function () {
        // Init select2 sekali di awal
        $("#dpCreatedBy").select2({
            placeholder: "-- Please Select --",
            allowClear: true,
            width: "100%"
        });

        // Set initial state
        $("#dpBusinessArea").prop("disabled", true); // Tambahan Desfara
        $("#dpPlant").prop("disabled", true);
        $("#dpCreatedBy").prop("disabled", true);
        $("#dpVendor").prop("disabled", true); // Tambahan Desfara
    });

    // BA -> Plant
    //$(document).on("select2:select", "#dpBusinessArea", function () {
    //    const ba = $(this).val();

    //    // reset plant & createdBy
    //    $("#dpPlant").val(null).empty().trigger("change.select2");
    //    $("#dpCreatedBy").val(null).empty().trigger("change.select2");
    //    $("#dpCreatedBy").prop("disabled", true);

    //    if (!ba) {
    //        $("#dpPlant").prop("disabled", true);
    //        return;
    //    }

    //    $("#dpPlant").prop("disabled", false);

    //    $.ajax({
    //        url: "/EGR/GetPlantFilter",
    //        type: "GET",
    //        dataType: "json",
    //        data: { businessAreaId: ba },
    //        success: function (resp) {
    //            const list = resp?.Data?.ReportFilterPlant || [];
    //            list.forEach(obj => {
    //                $("#dpPlant").append(
    //                    $("<option></option>").val(obj.PlantCode).text(`${obj.PlantCode} - ${obj.Name1}`)
    //                );
    //            });
    //            // refresh select2
    //            $("#dpPlant").trigger("change.select2");
    //        },
    //        error: function (err) {
    //            console.log(err);
    //            $("#dpPlant").prop("disabled", true);
    //        }
    //    });
    //});

    // Tambahan Desfara
    $(document).on("change", "#dpStartDate", function () {
        var startDate = $(this).val();

        if (startDate && /^\d{4}-\d{2}-\d{2}$/.test(startDate)) {
            $("#dpBusinessArea")
                .val(null)
                .empty()
                .trigger("change.select2")
                .prop("disabled", false);
        }
    });
    // Tambahan Desfara

    //$(document).on("select2:select select2:unselect", "#dpBusinessArea", function () {
    //    const baArr = $(this).val(); // array
    //    const ba = baArr && baArr.length > 0 ? baArr.join(",") : null;

    //    // reset plant & createdBy
    //    $("#dpPlant").val(null).empty().trigger("change.select2");
    //    $("#dpCreatedBy").val(null).empty().trigger("change.select2").prop("disabled", true);
    //    $('#dpVendor').val(null).empty().trigger('change.select2');

    //    if (!ba) {
    //        $("#dpPlant").prop("disabled", true);
    //        return;
    //    }

    //    $("#dpPlant").prop("disabled", false);

    //    $.ajax({
    //        url: "/EGR/GetPlantFilter",
    //        type: "GET",
    //        dataType: "json",
    //        data: {
    //            start_date: $("#dpStartDate").val(),
    //            end_date: $("#dpEndDate").val(),
    //            businessAreaId: ba
    //        },
    //        success: function (resp) {
    //            const list = resp?.Data?.ReportFilterPlant ?? [];
    //            list.forEach(obj => {
    //                $("#dpPlant").append(
    //                    $("<option></option>")
    //                        .val(obj.PlantCode)
    //                        .text(`${obj.PlantCode} - ${obj.Name1}`)
    //                );
    //            });
    //            $("#dpPlant").trigger("change.select2");
    //        },
    //        error: function () {
    //            $("#dpPlant").prop("disabled", true);
    //        }
    //    });
    //});



    // Plant -> CreatedBy
    $(document).on("select2:select", "#dpPlant", function () {
        const plantId = $(this).val();

        // reset createdBy
        $("#dpCreatedBy").val(null).empty().trigger("change.select2");

        if (!plantId) {
            $("#dpCreatedBy").prop("disabled", true);
            return;
        }

        $("#dpCreatedBy").prop("disabled", false);

        $.ajax({
            url: "/EGR/GetCreatedByFilter",
            type: "GET",
            dataType: "json",
            data: { plantId },
            success: function (resp) {
                const list = resp?.Data?.ReportFilterCreatedBy || [];
                list.forEach(obj => {
                    $("#dpCreatedBy").append(
                        $("<option></option>").val(obj.Employee_Id).text(`${obj.Employee_Id} - ${obj.Employee_Name}`)
                    );
                });
                $("#dpCreatedBy").trigger("change.select2");
            },
            error: function (err) {
                console.log(err);
                $("#dpCreatedBy").prop("disabled", true);
            }
        });
    });

    // Start zenitlaena 260302
    $('#dpRegion').on('change', function () {
        const selectedRegion = $(this).val() || [];
        if (selectedRegion.length > 0) {
            $("#dpPlant").prop("disabled", false);
        } else {
            $("#dpPlant").val(null).trigger("change");
            $("#dpPlant").prop("disabled", true);
        }
    });
    // END

    // Tamabahan Desfara
    $("#dpPlant").on("change", function () {

        const selectedPlant = $(this).val() || [];

        if (selectedPlant.length > 0) {
            $("#dpVendor").prop("disabled", false);
        } else {
            $("#dpVendor").val(null).trigger("change");
            $("#dpVendor").prop("disabled", true);
        }

    });
    // Tambahan Desfara End

    $('#dpVendor').select2({
        minimumInputLength: 3,
        placeholder: '-- Please Select Vendor --',
        ajax: {
            url: '/EGR/GetVendorV2',
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                // Ambil business area yang dipilih
                //const businessArea = $('#dpBusinessArea').val();
                //const ba = businessArea && businessArea.length > 0 ? businessArea.join(",") : null;
                return {
                    start_date: $("#dpStartDate").val(),
                    end_date: $("#dpEndDate").val(),
                    search: params.term           // kata kunci pencarian
                };
            },
            processResults: function (data) {
                if (data && data.Data && data.Data.ListGRVendor) {
                    var listVendor = data.Data.ListGRVendor;
                    console.log(listVendor);
                    let modifiedData = listVendor.map(obj => {
                        return {
                            id: `${obj.VendorId}`,
                            text: `${obj.VendorId} - ${obj.VendorName}`
                        };
                    });
                    return {
                        results: modifiedData
                    };
                } else {
                    return {
                        results: []
                    };
                }
            }
        }
    });

    $('#dpRegion').select2({
        minimumInputLength: 3,
        placeholder: '-- Please Select Region --',
        ajax: {
            url: '/EGR/GetRegion',
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term
                };
            },
            processResults: function (data) {

                if (!data || !data.Data) {
                    return { results: [] };
                }

                var listRegion = data.Data.ReportFilterRegion || [];

                if (!Array.isArray(listRegion)) {
                    return { results: [] };
                }

                let modifiedData = listRegion.map(obj => {
                    return {
                        id: obj.RegionOrSite,
                        text: obj.RegionOrSite
                    };
                });

                return {
                    results: modifiedData
                };
            }
        }
    });

    //// start GR PROCESS
    chartGrProcess = Highcharts.chart('grProcess', {

        chart: {
            type: 'gauge',
            plotBackgroundColor: null,
            plotBackgroundImage: null,
            plotBorderWidth: 0,
            plotShadow: false,
            height: '300px'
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
            tickPixelInterval: 72,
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
                to: 20,
                color: '#55BF3B', // green
                thickness: 20
            }, {
                from: 20,
                to: 40,
                color: '#DDDF0D', // yellow
                thickness: 20
            }, {
                from: 40,
                to: 60,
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

    vendorPerformance = Highcharts.chart('vendorPerformance', {
        chart: {
            type: 'pie',
            height: '300px'
        },
        title: {
            text: '',
            useHTML: true,
            align: 'center',
            verticalAlign: 'middle'
        },
        plotOptions: {
            pie: {
                allowPointSelect: true,
                cursor: 'pointer',
                dataLabels: {
                    enabled: false
                },
                showInLegend: true,
                dataLabels: {
                    enabled: false,
                },
                point: {
                    events: {

                    }
                }
            },
        },
        series: [{
            data: [
                {
                    name: 'Very Satisfied',
                    y: 0,
                    color: '#3E9C46'
                },
                {
                    name: 'Satisfied',
                    y: 0,
                    color: '#86A722'
                },
                {
                    name: 'Unsatisfied',
                    y: 0,
                    color: '#CDB400'
                },
                {
                    name: 'Poor',
                    y: 0,
                    color: '#B1270B'
                }
            ],
            innerSize: '80%'
        }]
    });

    vendorPerformance.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji + '" alt="SVG Demo"/><br>AVG : 0</div>' });

    she = Highcharts.chart('she', {
        chart: {
            type: 'pie',
            height: '300px'
        },
        title: {
            text: '',
            useHTML: true,
            align: 'center',
            verticalAlign: 'middle'
        },
        plotOptions: {
            pie: {
                allowPointSelect: true,
                cursor: 'pointer',
                dataLabels: {
                    enabled: false
                },
                showInLegend: true,
                dataLabels: {
                    enabled: false,
                },
                point: {
                    events: {

                    }
                }
            },
        },
        series: [{
            data: [
                {
                    name: 'Very Satisfied',
                    y: 0,
                    color: '#3E9C46'
                },
                {
                    name: 'Satisfied',
                    y: 0,
                    color: '#86A722'
                },
                {
                    name: 'Unsatisfied',
                    y: 0,
                    color: '#CDB400'
                },
                {
                    name: 'Poor',
                    y: 0,
                    color: '#B1270B'
                }
            ],
            innerSize: '80%'
        }]
    });

    she.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji1 + '" alt="SVG Demo"/><br>AVG : 0</div>' });

    nonshe = Highcharts.chart('nonshe', {
        chart: {
            type: 'pie',
            height: '300px'
        },
        title: {
            text: '',
            useHTML: true,
            align: 'center',
            verticalAlign: 'middle'
        },
        plotOptions: {
            pie: {
                allowPointSelect: true,
                cursor: 'pointer',
                dataLabels: {
                    enabled: false
                },
                showInLegend: true,
                dataLabels: {
                    enabled: false,
                },
                point: {
                    events: {

                    }
                }
            },
        },
        series: [{
            data: [
                {
                    name: 'Very Satisfied',
                    y: 0,
                    color: '#3E9C46'
                },
                {
                    name: 'Satisfied',
                    y: 0,
                    color: '#86A722'
                },
                {
                    name: 'Unsatisfied',
                    y: 0,
                    color: '#CDB400'
                },
                {
                    name: 'Poor',
                    y: 0,
                    color: '#B1270B'
                }
            ],
            innerSize: '80%'
        }]
    });

    nonshe.setTitle({ text: '<div style="text-align: center; margin-top: -35px;"><img style="height: 35px; width: 35px" src="' + Emoji2 + '" alt="SVG Demo"/><br>AVG : 0</div>' });

    trendLeadTime = Highcharts.chart('trendLeadTime', {
        chart: {
            type: 'column'
        },
        title: {
            text: '',
            align: 'left'
        },
        xAxis: {
            categories: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
            crosshair: true,
            accessibility: {
                description: 'Month'
            }
        },
        yAxis: {
            min: 0,
            title: {
                text: 'Lead Time GR/SA (AVG)'
            }
        },
        tooltip: {
            valueSuffix: '',
            useHTML: true,
            formatter: function () {
                var performance = this.y;
                var s = '<b>' + this.x + '</b>';
                var legendSymbol = '<span style="color: ' + this.series.color + '; font-size: 12px;"> ● </span>';
                if (performance > 0 && performance <= 1.50) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji3 + '" alt="SVG Demo"/>';
                } else if (performance >= 1.51 && performance <= 2.50) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji2 + '" alt="SVG Demo"/>';
                } else if (performance >= 2.51 && performance <= 3.25) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji1 + '" alt="SVG Demo"/>';
                } else if (performance >= 3.26 && performance <= 4.00) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji + '" alt="SVG Demo"/>';
                }
                $.each(this.points, function () {
                    s += '<br/>' + this.series.name + ': ' +
                        this.y + '%';
                });
                return s;
            },
        },
        plotOptions: {
            column: {
                pointPadding: 0.2,
                borderWidth: 0
            },
            series: {
                borderWidth: 0,
                dataLabels: {
                    enabled: true,
                    format: '{point.y:.1f}'
                }
            }
        },
        series: [

        ]
    });

    trendPerformance = Highcharts.chart('trendPerformance', {
        chart: {
            type: 'column'
        },
        title: {
            text: '',
            align: 'left'
        },
        xAxis: {
            categories: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
            crosshair: true,
            accessibility: {
                description: 'Month'
            }
        },
        yAxis: {
            min: 0,
            title: {
                text: 'Performance Review (AVG)'
            }
        },
        tooltip: {
            valueSuffix: '',
            useHTML: true,
            formatter: function () {
                var performance = this.y;
                var s = '<b>' + this.x + '</b>';
                var legendSymbol = '<span style="color: ' + this.series.color + '; font-size: 12px;"> ● </span>';
                if (performance > 0 && performance <= 1.50) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji3 + '" alt="SVG Demo"/>';
                } else if (performance >= 1.51 && performance <= 2.50) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji2 + '" alt="SVG Demo"/>';
                } else if (performance >= 2.51 && performance <= 3.25) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji1 + '" alt="SVG Demo"/>';
                } else if (performance >= 3.26 && performance <= 4.00) {
                    s += '<br/> ' + legendSymbol + ' <b style="font-size: 12px;">' + this.series.name + ': ' + performance.toFixed(2) + '</b> <img style="height: 25px; width: 25px" src="' + Emoji + '" alt="SVG Demo"/>';
                }
                $.each(this.points, function () {
                    s += '<br/>' + this.series.name + ': ' +
                        this.y + '%';
                });
                return s;
            },
        },
        plotOptions: {
            column: {
                pointPadding: 0.2,
                borderWidth: 0
            },
            series: {
                borderWidth: 0,
                dataLabels: {
                    enabled: true,
                    format: '{point.y:.1f}'
                }
            }
        },
        series: [

        ]
    });

    var months = $("#dpMonth").val();

    function showError(message) {
        Swal.fire({
            title: 'Error',
            text: message,
            icon: 'error',
            confirmButtonText: 'OK'
        });
    }

    $("#btnFilter").on('click', function () {
        const bsArea = $("#dpBusinessArea").val() || [];
        const plant = $("#dpPlant").val() || [];
        const vendors = $("#dpVendor").val() || [];
        const start_date = $("#dpStartDate").val();
        const end_date = $("#dpEndDate").val();
        const email = $("#dpCreatedByValue").data("emails") || [];
        const regions = $("#dpRegion").val() || [];
        

        console.log("Email data:", email); // Log email data for debugging

        if (!start_date || !end_date) {
            showError('Start Date dan End Date wajib diisi');
            return false;
        }

        if (new Date(start_date) > new Date(end_date)) {
            showError('Start Date tidak boleh lebih besar dari End Date');
            return false;
        }

        //if (!email || email.length === 0) {
        //    showError("Email tidak boleh kosong");
        //    return false;
        //}

        LoadDashboardReport(encodeURI(email), start_date, end_date, encodeURI(bsArea), encodeURI(plant), encodeURI(vendors), encodeURI(regions));


        $('a[href*="GoodReceiptReportDetail"]').each(function () {

            let createdByText = "";


            const vendorText = $("#dpVendor").select2('data')
                .map(v => v.text.split(" - ")[1])
                .join(",");

            if ($("#dpCreatedBySelect").hasClass("select2-hidden-accessible")) {
                createdByText = $("#dpCreatedBySelect").select2('data')
                    .map(v => v.text.split(" - ")[1])
                    .join(",");
            } else {
                createdByText = $("#dpCreatedBy").val() || "";
            }


            const currentHref = $(this).attr("href");

            const url = new URL(currentHref, window.location.origin);

            url.searchParams.set("startDate", start_date);
            url.searchParams.set("endDate", end_date);
            url.searchParams.set("bsArea", bsArea);
            url.searchParams.set("plant", plant);
            url.searchParams.set("vendors", vendorText);
            url.searchParams.set("regions", regions);
            url.searchParams.set("email", createdByText);

            $(this).attr("href", url.pathname + url.search);

        });


    });

    $("#btnReset").on('click', function () {
        //$("#dpMonth").val('').trigger('change');
        //$("#dpYear").val(currentYear).trigger('change');
        $("#dpStartDate").val('').trigger('change');
        $("#dpEndDate").val('').trigger('change');

        $("#dpBusinessArea").val('').trigger('change');
        $("#dpPlant").val('').trigger('change');
        $("#dpBusinessArea").empty();
        $("#dpPlant").empty();

        //CustomFilterForUser();
        var months = $("#dpMonth").val();
        LoadGetCardReport(m, y, Email, encodeURI(bsArea), encodeURI(plant))
            .then(() => LoadGetCardPerformanceReport(m, y, Email, encodeURI(bsArea), encodeURI(plant)))
            .then(() => LoadGetPieNonSHEReport(m, y, Email, encodeURI(bsArea), encodeURI(plant)))
            .then(() => LoadGetPieSHEReport(m, y, Email, encodeURI(bsArea), encodeURI(plant)))
            .then(() => LoadGetPieAllSHEReport(m, y, Email, encodeURI(bsArea), encodeURI(plant)))
            .then(() => LoadGetTrendPerformance(m, y, Email, encodeURI(bsArea), encodeURI(plant)))
            .then(() => LoadGetSpeedoReport(m, y, Email, encodeURI(bsArea), encodeURI(plant)))
            .then(() => LoadGetTrendLeadTime(m, y, Email, encodeURI(bsArea), encodeURI(plant)))
            .catch((error) => {
                console.error("Error executing reports:", error);
            });
    });

});