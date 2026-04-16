$(document).ready(function () {


    FilterVendorActicev2();
    FilterEmployeeActicev2();  
    InitSelect2AreaMultiple();
    InitSelect2PurchasingDocTypeMultiple();
    InitSelect2AreaEmployeeMultiple();
    PageLoadActiveVendorV2();   
    InitChartBasicLineVendorHitrate();
    PageLoadActiveEmpV2();
    InitChartBasicLineEmployeeHitrate();
   
});

var selectyear5VendorDelay = $("#year5VendorDelay");
var selectmonth5VendorDelay = $("#month5VendorDelay");
var selectdayTop5VendorDelay = $("#dayTop5VendorDelay");
var selectyear5PODelay = $("#year5PODelay");
var selectmonth5PODelay = $("#month5PODelay");
var selectdayTop5PODelay = $("#dayTop5PODelay");
var selectyearVendorActice = $("#yearVendorActice");
var selectmonthVendorActice = $("#monthVendorActice");
var selectdayVendorActice = $("#dayVendorActice");

var selectyearVendorActicev2 = $("#yearVendorActicev2");
var selectmonthVendorActicev2 = $("#monthVendorActicev2");
var selectdayVendorActicev2 = $("#dayVendorActicev2");


var selectyearEmployeeActicev2 = $("#yearEmployeeActicev2");
var selectmonthEmployeeActicev2 = $("#monthEmployeeActicev2");
var selectdayEmployeeActicev2 = $("#dayEmployeeActicev3");


var selectyearVendorActiceFrom = $("#yearVendorActiceFrom");
var selectyearVendorActiceTo = $("#yearVendorActiceTo");
var selectmonthVendorActiceFrom = $("#monthVendorActiceFrom");
var selectmonthVendorActiceTo = $("#monthVendorActiceTo");
var selectdayVendorActiceFrom = $("#dayVendorActiceFrom");
var selectdayVendorActiceTo = $("#dayVendorActiceTo");

var selectyearVendorActiceFromv2 = $("#yearVendorActiceFromv2");
var selectyearVendorActiceTov2 = $("#yearVendorActiceTov2");
var selectmonthVendorActiceFromv2 = $("#monthVendorActiceFromv2");
var selectmonthVendorActiceTov2 = $("#monthVendorActiceTov2");
var selectdayVendorActiceFromv2 = $("#dayVendorActiceFromv2");
var selectdayVendorActiceTov2 = $("#dayVendorActiceTov2");

var selectyearEmployeeActiceFromv2 = $("#yearEmployeeActiceFromv2");
var selectyearEmployeeActiceTov2 = $("#yearEmployeeActiceTov2");
var selectmonthEmployeeActiceFromv2 = $("#monthEmployeeActiceFromv2");
var selectmonthEmployeeActiceTov2 = $("#monthEmployeeActiceTov2");
var selectdayEmployeeActiceFromv2 = $("#dayEmployeeActiceFrom");
var selectdayEmployeeActiceTov2 = $("#dayEmployeeActiceTo");



var selectddlFilterType = $("#ddlFilterType");
var selectddlFilterTypev2 = $("#ddlFilterTypev2");
var selectddlFilterTypev3 = $("#ddlFilterTypev3");

var selectyearEmpActiveFromIntrnl = $("#yearEmpActiveFromIntrnl");
var selectmonthEmpActiveFromIntrnl = $("#monthEmpActiveFromIntrnl");
var selectdayVendorActiceFromIntrnl = $("#dayVendorActiceFromIntrnl");
var selectyearEmpActiveToIntrnl = $("#yearEmpActiveToIntrnl");
var selectmonthEmpActiveToIntrnl = $("#monthEmpActiveToIntrnl");
var selectdayVendorActiceToIntrnl = $("#dayVendorActiceToIntrnl");
var selectyearEmpActiveIntrnl = $("#yearEmpActiveIntrnl");
var selectmonthEmpActiveIntrnl = $("#monthEmpActiveIntrnl");
var selectdayVendorActiceIntrnl = $("#dayVendorActiceIntrnl");

var selectddlFilterTypeIntrnl = $("#ddlFilterTypeIntrnl");
function LoadVisitVendor(year, month, yearFrom, monthFrom, yearTo, monthTo, area, businessarea, purchasingdoctype, FilterType) {
    $('#numofvisitvendor').text(0);
    $('#utilizeVendor').text(0);
    $.getJSON("/POST/GetVisitVendor?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Area=" + area + "&Businessarea=" + businessarea + "&Purchasingdoctype=" + purchasingdoctype + "&Type=" + FilterType + "").done(function (data) {

        $('#numofvisitvendor').text(data.result.NumberOfVisitVendor);
        $('#utilizeVendor').text(data.result.UtilizationVendor);
    });
}
function LoadVisitEmployee(year, month, yearFrom, monthFrom, yearTo, monthTo, areaemployee, businessareaemployee, FilterType) {
    $('#numofvisitemployee').text(0);
    $('#utilizeEmployee').text(0);
   
    $.getJSON("/POST/GetVisitEmployee?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Area=" + areaemployee + "&Businessarea=" + businessareaemployee + "&Type=" + FilterType + "").done(function (data) {
        $('#numofvisitemployee').text(data.result.NumberOfVisitEmployee * 100);
        $('#utilizeEmployee').text(data.result.UtilizationEmployee * 100 );
     
    });

}
function OnChangeApplyFor(value) {
    if (value == "MULTIPLE") {
        document.getElementById("AreaForm").style.display = "block";
    } else {
        document.getElementById("AreaForm").style.display = "none";
    }
}
function OnChangeApplyBusiness(value) {
    if (value == "MULTIPLE") {
        document.getElementById("businessAreaForm").style.display = "block";
    } else {
        document.getElementById("businessAreaForm").style.display = "none";
    }
}
function OnChangeApplypurchasingdoctype(value) {
    if (value == "MULTIPLE") {
        document.getElementById("PurchasingdoctypeForm").style.display = "block";
    } else {
        document.getElementById("PurchasingdoctypeForm").style.display = "none";
    }
}
function InitSelect2AreaEmployeeMultiple() {

    $.getJSON("GetSelectAreaDashboard", function (json) {
        if (json.result.length > 1) {
            json.result.unshift({ 'id': 0, 'name': '--PleaseArea--', 'text': 'All Area' });
            $("#AreaEmployeeSelect").select2({
                placeholder: "Select Area",
                allowClear: true,
                data: json.result,
                width: "100%"
            });
            $('select option:nth-child(1)').attr('selected', true);
        }
    });
  
    $("#AreaEmployeeSelect").val(null).trigger('change');    
    $("#AreaEmployeeSelect").change(function () {
        var areafilter = $("#AreaEmployeeSelect").val()
        if (areafilter == '0') {
            areafilter = '';
        }
        $("#BusinessAreaEmployeeSelect").empty();
        $.getJSON("/POST/GetSelectBusinessAreaVendorDashboard?AreaFilter=" + encodeURIComponent(areafilter), function (json) {        

            $("#BusinessAreaEmployeeSelect").select2({
                placeholder: "Select Business Area",
                allowClear: true,
                data: json.result,
                width: "100%"
            });
        });
    });
   
}
function InitSelect2BusinessAreaMultiple() {

    $('#BusinessAreaSelect').val(null).trigger('change');
    $.getJSON("GetSelectBusinessAreaDashboard", function (json) {
        $("#BusinessAreaSelect").select2({
            placeholder: "Select BusinessArea",
            data: json.result,
            width: "100%"
        });
    });
}

function OnChangeEmployeeApplyFor(value) {
    if (value == "MULTIPLE") {
        document.getElementById("AreaEmployeeForm").style.display = "block";
    } else {
        document.getElementById("AreaEmployeeForm").style.display = "none";
    }
}

function OnChangeEmployeeApplyBusiness(value) {
    if (value == "MULTIPLE") {
        document.getElementById("businessAreaEmployeeForm").style.display = "block";
    } else {
        document.getElementById("businessAreaEmployeeForm").style.display = "none";
    }
}

function InitSelect2AreaMultiple() {  
    $.getJSON("GetSelectAreaDashboard", function (json) {
        if (json.result.length > 1) {
        json.result.unshift({ 'id': 0, 'name': '--PleaseArea--', 'text': 'All Area' });
        $("#AreaDashboard").select2({
            placeholoder: "Select Area",
            allowClear: true,
            data: json.result,
            width: "100%"
            });
            $('select option:nth-child(1)').attr('selected', true);
        }
      
    });
    $("#AreaDashboard").val(null).trigger('change');
    $("#AreaDashboard").change(function () {
        var areafilter = $("#AreaDashboard").val()

        if (areafilter == '0') {
            areafilter = '';
        }

        $("#BusinessAreaSelect").empty();
        $.getJSON("/POST/GetSelectBusinessAreaVendorDashboard?AreaFilter=" + encodeURIComponent(areafilter), function (json) {

            $("#BusinessAreaSelect").select2({
                placeholder: "Select Business Area",
                allowClear: true,
                data: json.result,
                width: "100%"
            });
          
        });

    });
}

function InitSelect2PurchasingDocTypeMultiple() {
    $("#PurchasingdoctypeSelect").empty();
    $.getJSON("/POST/GetSelectPurchasingdoctypeVendorDashboard", function (json) {

        $("#PurchasingdoctypeSelect").select2({
            placeholder: "Select Purchasing Doc Type",
            allowClear: true,
            data: json.result,
            width: "100%"
        });

    });
}


function InitSelect2BusinessAreaEmployeeMultiple() {
    $('#BusinessAreaEmployeeSelect').val(null).trigger('change');
    $.getJSON("GetSelectBusinessAreaDashboard", function (json) {
        $("#BusinessAreaEmployeeSelect").select2({
            placeholder: "Select BusinessArea",
            allowClear: true,
            data: json.result,
            width: "100%"
        });
    });
}

function FilterVendorActice() {
    const monthNames = ["January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];
    var qntYears = 4;
    var selectYear = $("#yearVendorActice");
    var selectMonth = $("#monthVendorActice");
    var selectDay = $("#dayVendorActice");

   

    var selectyearVendorActiceFrom = $("#yearVendorActiceFrom");
    var selectyearVendorActiceTo = $("#yearVendorActiceTo");
    var selectmonthVendorActiceFrom = $("#monthVendorActiceFrom");
    var selectmonthVendorActiceTo = $("#monthVendorActiceTo");
    var selectdayVendorActiceFrom = $("#dayVendorActiceFrom");
    var selectdayVendorActiceTo = $("#dayVendorActiceTo");

  

    var currentYear = new Date().getFullYear();

    for (var y = 0; y < qntYears; y++) {
        var yearElem = document.createElement("option");
        var yearElemFrom = document.createElement("option");
        var yearElemTo = document.createElement("option");

        yearElem.value = currentYear
        yearElem.textContent = currentYear;
        yearElemFrom.value = currentYear
        yearElemFrom.textContent = currentYear;
        yearElemTo.value = currentYear
        yearElemTo.textContent = currentYear;

        selectYear.append(yearElem);
        selectyearVendorActiceTo.append(yearElemFrom);
        selectyearVendorActiceFrom.append(yearElemTo);

       

        currentYear--;
    }

    for (var m = 0; m < 12; m++) {
        let monthNum = new Date(2018, m).getMonth()
        let months = monthNames[monthNum];
        var monthElem = document.createElement("option");
        var monthElemFrom = document.createElement("option");
        var monthElemTo = document.createElement("option");

        monthElem.value = monthNum;
        monthElem.textContent = months;
        monthElemFrom.value = monthNum;
        monthElemFrom.textContent = months;
        monthElemTo.value = monthNum;
        monthElemTo.textContent = months;

        selectMonth.append(monthElem);
        selectmonthVendorActiceFrom.append(monthElemFrom);
        selectmonthVendorActiceTo.append(monthElemTo);

        
    }

    var d = new Date();
    var month = d.getMonth();
    var year = d.getFullYear();
    var day = d.getDate();

    selectYear.val(year);
    selectYear.on("change", AdjustDays);
    selectyearVendorActiceFrom.val(year);
    selectyearVendorActiceTo.val(year);
    selectMonth.val(month);
    selectMonth.on("change", AdjustDays);
    selectmonthVendorActiceFrom.val(month);
    selectmonthVendorActiceTo.val(month);

    AdjustDays();
    selectDay.val(day)

    function AdjustDays() {
        var years = selectYear.val();
        var month = parseInt(selectMonth.val()) + 1;
        selectDay.empty();

        //get the last day, so the number of days in that month
        var days = new Date(years, month, 0).getDate();

        //lets create the days of that month
        for (var ddd = 1; ddd <= days; ddd++) {
            var dayElem = document.createElement("option");
            dayElem.value = ddd;
            dayElem.textContent = ddd;
            selectDay.append(dayElem);
        }
    }

   
}

function FilterVendorActicev2() {
    const monthNames = ["January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];
    var qntYears = 3;
   

    var selectYearv2 = $("#yearVendorActicev2");
    var selectMonthv2 = $("#monthVendorActicev2");
    var selectDayv2 = $("#dayVendorActicev2");

    

    var selectyearVendorActiceFromv2 = $("#yearVendorActiceFromv2");
    var selectyearVendorActiceTov2 = $("#yearVendorActiceTov2");
    var selectmonthVendorActiceFromv2 = $("#monthVendorActiceFromv2");
    var selectmonthVendorActiceTov2 = $("#monthVendorActiceTov2");
    var selectdayVendorActiceFromv2 = $("#dayVendorActiceFromv2");
    var selectdayVendorActiceTov2 = $("#dayVendorActiceTov2");

    var currentYear = new Date().getFullYear();

    for (var y = 0; y < qntYears; y++) {
        var yearElem = document.createElement("option");
        var yearElemFrom = document.createElement("option");
        var yearElemTo = document.createElement("option");

        yearElem.value = currentYear
        yearElem.textContent = currentYear;
        yearElemFrom.value = currentYear
        yearElemFrom.textContent = currentYear;
        yearElemTo.value = currentYear
        yearElemTo.textContent = currentYear;

       

        selectYearv2.append(yearElem);
        selectyearVendorActiceTov2.append(yearElemFrom);
        selectyearVendorActiceFromv2.append(yearElemTo);

        currentYear--;
    }

    for (var m = 0; m < 12; m++) {
        let monthNum = new Date(2018, m).getMonth()
        let months = monthNames[monthNum];
        var monthElem = document.createElement("option");
        var monthElemFrom = document.createElement("option");
        var monthElemTo = document.createElement("option");

        monthElem.value = monthNum;
        monthElem.textContent = months;
        monthElemFrom.value = monthNum;
        monthElemFrom.textContent = months;
        monthElemTo.value = monthNum;
        monthElemTo.textContent = months;

        

        selectMonthv2.append(monthElem);
        selectmonthVendorActiceFromv2.append(monthElemFrom);
        selectmonthVendorActiceTov2.append(monthElemTo);
    }

    var d = new Date();
    var month = d.getMonth();
    var year = d.getFullYear();
    var day = d.getDate();

    

    selectYearv2.val(year);
    selectYearv2.on("change", AdjustDaysv2);
    selectyearVendorActiceFromv2.val(year);
    selectyearVendorActiceTov2.val(year);

    selectMonthv2.val(month);
    selectMonthv2.on("change", AdjustDaysv2);
    selectmonthVendorActiceFromv2.val(month);
    selectmonthVendorActiceTov2.val(month);

    AdjustDaysv2();
    selectDayv2.val(day)

    function AdjustDaysv2() {
        var years = selectYearv2.val();
        var month = parseInt(selectMonthv2.val()) + 1;
        selectDayv2.empty();

        //get the last day, so the number of days in that month
        var days = new Date(years, month, 0).getDate();

        //lets create the days of that month
        for (var ddd = 1; ddd <= days; ddd++) {
            var dayElem = document.createElement("option");
            dayElem.value = ddd;
            dayElem.textContent = ddd;
            selectDayv2.append(dayElem);
        }
    }
}

function FilterEmployeeActicev2() {
    const monthNames = ["January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];
    var qntYears = 3;


    var selectYearv2 = $("#yearEmployeeActicev2");
    var selectMonthv2 = $("#monthEmployeeActicev2");
    var selectDayv2 = $("#dayEmployeeActicev2");



    var selectyearEmployeeActiceFromv2 = $("#yearEmployeeActiceFromv2");
    var selectyearEmployeeActiceTov2 = $("#yearEmployeeActiceTov2");
    var selectmonthEmployeeActiceFromv2 = $("#monthEmployeeActiceFromv2");
    var selectmonthEmployeeActiceTov2 = $("#monthEmployeeActiceTov2");
    var selectdayEmployeeActiceFromv2 = $("#dayEmployeeActiceFromv2");
    var selectdayEmployeeActiceTov2 = $("#dayEmployeeActiceTov2");

    var currentYear = new Date().getFullYear();

    for (var y = 0; y < qntYears; y++) {
        var yearElem = document.createElement("option");
        var yearElemFrom = document.createElement("option");
        var yearElemTo = document.createElement("option");

        yearElem.value = currentYear
        yearElem.textContent = currentYear;
        yearElemFrom.value = currentYear
        yearElemFrom.textContent = currentYear;
        yearElemTo.value = currentYear
        yearElemTo.textContent = currentYear;



        selectYearv2.append(yearElem);
        selectyearEmployeeActiceTov2.append(yearElemFrom);
        selectyearEmployeeActiceFromv2.append(yearElemTo);

        currentYear--;
    }

    for (var m = 0; m < 12; m++) {
        let monthNum = new Date(2018, m).getMonth()
        let months = monthNames[monthNum];
        var monthElem = document.createElement("option");
        var monthElemFrom = document.createElement("option");
        var monthElemTo = document.createElement("option");

        monthElem.value = monthNum;
        monthElem.textContent = months;
        monthElemFrom.value = monthNum;
        monthElemFrom.textContent = months;
        monthElemTo.value = monthNum;
        monthElemTo.textContent = months;



        selectMonthv2.append(monthElem);
        selectmonthEmployeeActiceFromv2.append(monthElemFrom);
        selectmonthEmployeeActiceTov2.append(monthElemTo);
    }

    var d = new Date();
    var month = d.getMonth();
    var year = d.getFullYear();
    var day = d.getDate();



    selectYearv2.val(year);
    selectYearv2.on("change", AdjustDaysv2);
    selectyearEmployeeActiceFromv2.val(year);
    selectyearEmployeeActiceTov2.val(year);

    selectMonthv2.val(month);
    selectMonthv2.on("change", AdjustDaysv2);
    selectmonthEmployeeActiceFromv2.val(month);
    selectmonthEmployeeActiceTov2.val(month);

    AdjustDaysv2();
    selectDayv2.val(day)
    //selectdayVendorActiceFrom.val(day)
    //selectdayVendorActiceTo.val(day)

    function AdjustDaysv2() {
        var years = selectYearv2.val();
        var month = parseInt(selectMonthv2.val()) + 1;
        selectDayv2.empty();

        //get the last day, so the number of days in that month
        var days = new Date(years, month, 0).getDate();

        //lets create the days of that month
        for (var ddd = 1; ddd <= days; ddd++) {
            var dayElem = document.createElement("option");
            dayElem.value = ddd;
            dayElem.textContent = ddd;
            selectDayv2.append(dayElem);
        }
    }
}

function PageLoadActiveVendorV2() {
      InitSelect2BusinessAreaMultiple();
    var filter_type = selectddlFilterTypev2.val();

    if (filter_type === 'period') {
        document.getElementById('yearactv2').style.display = 'none';
        document.getElementById('monthactv2').style.display = 'none';

        document.getElementById('yearseparatev2').style.display = 'block';
        document.getElementById('yearfromv2').style.display = 'block';
        document.getElementById('monthfromv2').style.display = 'block';
        document.getElementById('yeartov2').style.display = 'block';
        document.getElementById('monthtov2').style.display = 'block';
    } else {
        document.getElementById('yearactv2').style.display = 'block';
        document.getElementById('monthactv2').style.display = 'none';

        document.getElementById('yearseparatev2').style.display = 'none';
        document.getElementById('yearfromv2').style.display = 'none';
        document.getElementById('monthfromv2').style.display = 'none';
        document.getElementById('yeartov2').style.display = 'none';
        document.getElementById('monthtov2').style.display = 'none';
    }
}

function PageLoadActiveEmpV2() {
    InitSelect2BusinessAreaEmployeeMultiple();
    var filter_type = selectddlFilterTypev3.val();

    if (filter_type === 'period') {
        document.getElementById('yearactv3').style.display = 'none';
        document.getElementById('monthactv3').style.display = 'none';

        document.getElementById('yearseparatev3').style.display = 'block';
        document.getElementById('yearfromv3').style.display = 'block';
        document.getElementById('monthfromv3').style.display = 'block';
        document.getElementById('yeartov3').style.display = 'block';
        document.getElementById('monthtov3').style.display = 'block';
    } else {
        document.getElementById('yearactv3').style.display = 'block';
        document.getElementById('monthactv3').style.display = 'none';

        document.getElementById('yearseparatev3').style.display = 'none';
        document.getElementById('yearfromv3').style.display = 'none';
        document.getElementById('monthfromv3').style.display = 'none';
        document.getElementById('yeartov3').style.display = 'none';
        document.getElementById('monthtov3').style.display = 'none';
    }
}

function InitChartBasicLineVendorHitrate(){
       

    var year = selectyearVendorActicev2.val() ?? 0;
    var month = parseInt(selectmonthVendorActicev2.val()) + 1 ?? 0;
    var yearFrom = selectyearVendorActiceFromv2.val() ?? 0;
    var monthFrom = parseInt(selectmonthVendorActiceFromv2.val()) + 1 ?? 0;
    var yearTo = selectyearVendorActiceTov2.val() ?? 0;
    var monthTo = parseInt(selectmonthVendorActiceTov2.val()) + 1 ?? 0;
    var area = ''; 
    var businessarea = ''; 
    var purchasingdoctype = ''; 
    var FilterType = selectddlFilterTypev2.val();

    var ApplyForBusiness = $('#ApplyForBusiness').val();
    if (ApplyForBusiness == "MULTIPLE") {
        var dataMapbusinessarea = $("#BusinessAreaSelect").select2('data').map(function (businessarea) {
            return businessarea['id'];
        });
        businessarea = dataMapbusinessarea.join();
    }

    var ApplyForpurchasingdoctype = $('#ApplyForpurchasingdoctype').val();
    if (ApplyForpurchasingdoctype == "MULTIPLE") {
        var datapurchasingdoctype = $("#PurchasingdoctypeSelect").select2('data').map(function (purchasingdoctype) {
            return purchasingdoctype['id'];
        });
        purchasingdoctype = datapurchasingdoctype.join();
    }

    area = $("#AreaDashboard").val();
    if (area == null || area == 0) {
        area = '';
    }

    $('#numofvisitvendor').text(0);
    $('#utilizeVendor').text(0);
    var url = '';
    if ($('#ddlFilterBasedOn').val() == 'VendorId')
    {               
        url = "/POST/GetVisitVendor";
    }
    else
    {      
        url = "/POST/GetVisitVendorByPO";       
    }
    $.ajax({
      
        url: url,
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ year: year, month: month, yearFrom: yearFrom, monthFrom: monthFrom, yearTo: yearTo, monthTo: monthTo, area: area, businessarea: businessarea, purchasingdoctype: purchasingdoctype, type: FilterType }),
        dataType: "json",
        success: function (data) {            
            
            $('#numofvisitvendor').text(data.result.NumberOfVisitVendor);
            $('#utilizeVendor').text(data.result.UtilizationVendor +' %');            
          
        },
        error: function (result) {
            alert(result);
        }
    });
     
   
    var strMonthFrom = selectmonthVendorActiceFromv2.children("option").filter(":selected").text();
    var strMonthTo = selectmonthVendorActiceTov2.children("option").filter(":selected").text();

    var period = year;
    var lblchart = 'VENDOR HITRATE YEAR ';
    if (FilterType === 'period') {
        period = strMonthFrom + ' ' + yearFrom + ' - ' + strMonthTo + ' ' + yearTo;
        lblchart = 'VENDOR HITRATE ';
    }

  
    $("#chartHitrate").mask("Loading...");
    if ($('#ddlFilterBasedOn').val() == 'VendorId') {
        InitChartTopVendorHitrateTbl(year, month, yearFrom, monthFrom, yearTo, monthTo, area, businessarea, purchasingdoctype, FilterType);
        $.getJSON("/POST/GetDashboardVendorHitrateV2?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Area=" + encodeURIComponent(area) + "&Businessarea=" + businessarea + "&purchasingdoctype=" + purchasingdoctype + "&Type=" + FilterType + "")
            .done(function (data) {
                $("#chartHitrate").unmask("Loading...");
                var label = data.result.map(function (e) {
                    return e.name;
                });

                var Total = data.result.map(function (e) {
                    return e.total;
                });

                var Value = data.result.map(function (e) {
                    return 0;
                });


                Highcharts.chart('container6', {
                    chart: {
                        zoomType: 'xy'
                    },
                    title: {
                        text: lblchart + period
                    },
                    xAxis: {
                        categories: label
                    },
                    yAxis: [{ // Primary yAxis
                        labels: {
                            format: '{value}',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        },
                        title: {
                            text: 'Total Hit',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        }
                    }, { // Secondary yAxis
                        labels: {
                            format: '{value}',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        },
                        title: {
                            text: 'Total Hit',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        },
                        opposite: true
                    }],
                    plotOptions: {
                        column: {
                            cursor: 'pointer',
                            dataLabels: {
                                inside: true,
                                enabled: true,
                                formatter: function () {
                                    var qty = this.y;
                                    var res = qty;
                                    return res;
                                }
                            }
                        },

                    },
                    tooltip: {
                        shared: true
                    },
                    labels: {
                        items: [{
                            style: {
                                left: '50px',
                                top: '18px',
                                color: ( // theme
                                    Highcharts.defaultOptions.title.style &&
                                    Highcharts.defaultOptions.title.style.color
                                ) || 'white'
                            }
                        }]
                    },
                    series: [{
                        type: 'column',
                        yAxis: 1,
                        name: 'Vendor',
                        data: Total,
                        color: 'black'
                    }]
                });
            });
    }
    else {
        InitChartTopVendorHitrateTblByPO(year, month, yearFrom, monthFrom, yearTo, monthTo, area, businessarea, purchasingdoctype, FilterType);
        $.getJSON("/POST/GetDashboardVendorHitrateV2ByPO?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Area=" + encodeURIComponent(area) + "&Businessarea=" + businessarea + "&Purchasingdoctype=" + purchasingdoctype + "&Type=" + FilterType + "")
            .done(function (data) {
                $("#chartHitrate").unmask("Loading...");
                var label = data.result.map(function (e) {
                    return e.name;
                });

                var Total = data.result.map(function (e) {
                    return e.total;
                });

                var Value = data.result.map(function (e) {
                    return 0;
                });


                Highcharts.chart('container6', {
                    chart: {
                        zoomType: 'xy'
                    },
                    title: {
                        text: lblchart + period
                    },
                    xAxis: {
                        categories: label
                    },
                    yAxis: [{ // Primary yAxis
                        labels: {
                            format: '{value}',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        },
                        title: {
                            text: 'Total Hit',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        }
                    }, { // Secondary yAxis
                        labels: {
                            format: '{value}',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        },
                        title: {
                            text: 'Total Hit',
                            style: {
                                color: Highcharts.getOptions().colors[1]
                            }
                        },
                        opposite: true
                    }],
                    plotOptions: {
                        column: {
                            cursor: 'pointer',
                            dataLabels: {
                                inside: true,
                                enabled: true,
                                formatter: function () {
                                    var qty = this.y;
                                    var res = qty;
                                    return res;
                                }
                            }
                        },

                    },
                    tooltip: {
                        shared: true
                    },
                    labels: {
                        items: [{
                            style: {
                                left: '50px',
                                top: '18px',
                                color: ( // theme
                                    Highcharts.defaultOptions.title.style &&
                                    Highcharts.defaultOptions.title.style.color
                                ) || 'white'
                            }
                        }]
                    },
                    series: [{
                        type: 'column',
                        yAxis: 1,
                        name: 'Vendor',
                        data: Total,
                        color: 'black'
                    }]
                });
            });
    }
  
       
}
function btnDownload(){   
    $("#myModal").modal('show');
    $.ajax({
        url: "/POST/DownloadExcel",
        type: 'POST',
       
        success: function (guid) {

            window.open('/POST/DownloadToExcel?guid=' + guid, '_blank');

            $("#myModal").modal('hide');
        },
        cache: false
    });
}
function InitChartBasicLineEmployeeHitrate() {

    var year = selectyearEmployeeActicev2.val() ?? 0;
    var month = parseInt(selectmonthEmployeeActicev2.val()) + 1 ?? 0;

    var yearFrom = selectyearEmployeeActiceFromv2.val() ?? 0;
    var monthFrom = parseInt(selectmonthEmployeeActiceFromv2.val()) + 1 ?? 0;
    var yearTo = selectyearEmployeeActiceTov2.val() ?? 0;
    var monthTo = parseInt(selectmonthEmployeeActiceTov2.val()) + 1 ?? 0;
    var areaemployee = '';
    var businessareaemployee = '';
    var FilterType = selectddlFilterTypev3.val();  
    areaemployee = $("#AreaEmployeeSelect").val();
    if (areaemployee == null || areaemployee == 0) {
        areaemployee = '';
    }
    var ApplyForBusinessEmployee = $('#ApplyForBusinessEmployee').val();
    if (ApplyForBusinessEmployee == "MULTIPLE") {
        var dataMapbusinessareaemployee = $("#BusinessAreaEmployeeSelect").select2('data').map(function (businessarea) {
            return businessarea['id'];
        });
        businessareaemployee = dataMapbusinessareaemployee.join();
    }
    $('#numofvisitemployee').text(0);
    $('#utilizeEmployee').text(0);
    $('#UtilizationEmployeeVisitEmployeeWithPO').text(0);
    $('#UtilizationEmployeeVisitEmployeeNoPO').text(0);

    $.ajax({
        url: "/POST/GetVisitEmployee",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ year: year, month: month, yearFrom: yearFrom, monthFrom: monthFrom, yearTo: yearTo, monthTo: monthTo, area: areaemployee, businessarea: businessareaemployee, type: FilterType }),
        dataType: "json",
        success: function (data) {

            $('#numofvisitemployee').text(data.result.NumberOfVisitEmployee );
            $('#utilizeEmployee').text(data.result.UtilizationEmployee + ' %');
            $('#UtilizationEmployeeVisitEmployeeWithPO').text(data.result.UtilizationEmployeeVisitEmployeeWithPO + ' %');
            $('#UtilizationEmployeeVisitEmployeeNoPO').text(data.result.UtilizationEmployeeVisitEmployeeNoPO + ' %');
           
        },
        error: function (result) {
            alert(result);
        }
    });
    var strMonthFrom = selectmonthVendorActiceFromv2.children("option").filter(":selected").text();
    var strMonthTo = selectmonthVendorActiceTov2.children("option").filter(":selected").text();

    var period = year;
    
    var lblChart = 'EMPLOYEE HITRATE YEAR ';
 
    
    if (FilterType === 'period') {
        lblChart = 'EMPLOYEE HITRATE ';
        period = strMonthFrom + ' ' + yearFrom + ' - ' + strMonthTo + ' ' + yearTo;
    }
    InitChartTopEmployeeHitrateTbl(year, month, yearFrom, monthFrom, yearTo, monthTo, areaemployee, businessareaemployee, FilterType);
    $("#chartEmployeeHitrate").mask("Loading...");
    $.getJSON("/POST/GetDashboardEmployeeHitrateV2?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Area=" + encodeURIComponent(areaemployee) + "&Businessarea=" + businessareaemployee + "&Type=" + FilterType + "")
        .done(function (data) {
            $("#chartEmployeeHitrate").unmask("Loading...");
            var label = data.result.map(function (e) {
                return e.name;
            });

            var Total = data.result.map(function (e) {
                return e.total;
            });

            var Value = data.result.map(function (e) {
                return 0;
            });


            Highcharts.chart('container7', {
                chart: {
                    zoomType: 'xy'
                },
                title: {
                    text: lblChart + period 
                },
                xAxis: {
                    categories: label
                },
                yAxis: [{ // Primary yAxis
                    labels: {
                        format: '{value}',
                        style: {
                            color: Highcharts.getOptions().colors[1]
                        }
                    },
                    title: {
                        text: 'Total Hit',
                        style: {
                            color: Highcharts.getOptions().colors[1]
                        }
                    }
                }, { // Secondary yAxis
                    labels: {
                        format: '{value}',
                        style: {
                            color: Highcharts.getOptions().colors[1]
                        }
                    },
                    title: {
                        text: 'Total Hit',
                        style: {
                            color: Highcharts.getOptions().colors[1]
                        }
                    },
                    opposite: true
                }],
                plotOptions: {
                    column: {
                        cursor: 'pointer',
                        dataLabels: {
                            inside: true,
                            enabled: true,
                            formatter: function () {
                                var qty = this.y;
                                var res = qty;
                                return res;
                            }
                        }
                    },

                },
                tooltip: {
                    shared: true
                },
                labels: {
                    items: [{
                        style: {
                            left: '50px',
                            top: '18px',
                            color: ( // theme
                                Highcharts.defaultOptions.title.style &&
                                Highcharts.defaultOptions.title.style.color
                            ) || 'black'
                        }
                    }]
                },
                series: [{
                    type: 'column',
                    yAxis: 1,
                    name: 'Employee',
                    data: Total,
                    color: 'orange'
                }]
            });
        });


   
    //LoadVisitEmployee(year, month, yearFrom, monthFrom, yearTo, monthTo, areaemployee, businessareaemployee, FilterType);
}

function FilterEmployeeInternal() {
    const monthNames = ["January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];
    var qntYears = 4;

    var selectyearEmpActiveIntrnl = $("#yearEmpActiveIntrnl");
    var selectmonthEmpActiveIntrnl = $("#monthEmpActiveIntrnl");
    var selectdayVendorActiceIntrnl = $("#dayVendorActiceIntrnl");

    var selectyearEmpActiveFromIntrnl = $("#yearEmpActiveFromIntrnl");
    var selectmonthEmpActiveFromIntrnl = $("#monthEmpActiveFromIntrnl");
    var selectyearEmpActiveToIntrnl = $("#yearEmpActiveToIntrnl");
    var selectmonthEmpActiveToIntrnl = $("#monthEmpActiveToIntrnl");
    var selectdayVendorActiceFrom = $("#dayVendorActiceFrom");
    var selectdayVendorActiceTo = $("#dayVendorActiceTo");

    var currentYear = new Date().getFullYear();

    for (var y = 0; y < qntYears; y++) {
        var yearElem = document.createElement("option");
        var yearElemFrom = document.createElement("option");
        var yearElemTo = document.createElement("option");

        yearElem.value = currentYear
        yearElem.textContent = currentYear;
        yearElemFrom.value = currentYear
        yearElemFrom.textContent = currentYear;
        yearElemTo.value = currentYear
        yearElemTo.textContent = currentYear;

        selectyearEmpActiveIntrnl.append(yearElem);
        selectyearEmpActiveFromIntrnl.append(yearElemFrom);
        selectyearEmpActiveToIntrnl.append(yearElemTo);

        currentYear--;
    }

    for (var m = 0; m < 12; m++) {
        let monthNum = new Date(2018, m).getMonth()
        let months = monthNames[monthNum];
        var monthElem = document.createElement("option");
        var monthElemFrom = document.createElement("option");
        var monthElemTo = document.createElement("option");

        monthElem.value = monthNum;
        monthElem.textContent = months;
        monthElemFrom.value = monthNum;
        monthElemFrom.textContent = months;
        monthElemTo.value = monthNum;
        monthElemTo.textContent = months;

        selectmonthEmpActiveIntrnl.append(monthElem);
        selectmonthEmpActiveFromIntrnl.append(monthElemFrom);
        selectmonthEmpActiveToIntrnl.append(monthElemTo);
    }

    var d = new Date();
    var month = d.getMonth();
    var year = d.getFullYear();
    var day = d.getDate();

    selectyearEmpActiveIntrnl.val(year);
    //selectyearEmpActiveIntrnl.on("change", AdjustDays);
    selectyearEmpActiveFromIntrnl.val(year);
    selectyearEmpActiveToIntrnl.val(year);

    selectmonthEmpActiveIntrnl.val(month);
    selectmonthEmpActiveFromIntrnl.val(month);
    selectmonthEmpActiveToIntrnl.val(month);

    //AdjustDays();
    //selectDay.val(day)

    //function AdjustDays() {
    //    var years = selectYear.val();
    //    var month = parseInt(selectMonth.val()) + 1;
    //    selectDay.empty();

    //    //get the last day, so the number of days in that month
    //    var days = new Date(years, month, 0).getDate();

    //    //lets create the days of that month
    //    for (var ddd = 1; ddd <= days; ddd++) {
    //        var dayElem = document.createElement("option");
    //        dayElem.value = ddd;
    //        dayElem.textContent = ddd;
    //        selectDay.append(dayElem);
    //    }
    //}
}

function InitChartActiveEmployee() {
    var year = selectyearEmpActiveIntrnl.val() ?? 0;
    var month = parseInt(selectmonthEmpActiveIntrnl.val()) + 1 ?? 0;
    var yearFrom = selectyearEmpActiveFromIntrnl.val() ?? 0;
    var monthFrom = parseInt(selectmonthEmpActiveFromIntrnl.val()) + 1 ?? 0;
    var yearTo = selectyearEmpActiveToIntrnl.val() ?? 0;
    var monthTo = parseInt(selectmonthEmpActiveToIntrnl.val()) + 1 ?? 0;

    var FilterType = selectddlFilterTypeIntrnl.val();


    var title = "Employee";

    $.getJSON("/POST/GetDashboardActiveEmployee?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Type=" + FilterType + "").done(function (data) {
        Highcharts.chart('container5',
            {
                credits: {
                    enabled: false
                },
                title: {
                    text: title,
                    style: {
                        fontFamily: "Muli",
                        color: "#333333",
                        fontSize: "18px",
                        fontWeight: "normal",
                        fontStyle: "normal"
                    }
                },
                tooltip: {
                    pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                },
                plotOptions: {
                    "series": {
                        "allowPointSelect": true,
                        "states": {
                            "select": {
                                "color": "#EFFFEF",
                                "borderColor": "black",
                                "dashStyle": "dot"
                            }
                        },
                        animation: {
                            duration: 2000
                        }
                    },
                    pie: {
                        credits: {
                            enabled: false
                        },
                        allowPointSelect: true,
                        cursor: 'pointer',
                        //"showInLegend": true,
                        //    colors: pieColors,
                        dataLabels: {
                            //enabled: true,
                            format: '<b>{point.name} : {point.y}'
                        }
                    },
                    "line": {
                        //"dataLabels": {
                        //    "enabled": true
                        //},
                        "enableMouseTracking": false
                    }
                },
                "exporting": {},
                "credits": {
                    "text": "cloud.highcharts.com",
                    "href": "https://cloud.highcharts.com"
                },
                "chart": {
                    style: {
                        fontFamily: "Muli"
                    },
                    "options3d": {
                        "enabled": true,
                        "alpha": 45,
                        "beta": 10
                    },
                    "polar": true,
                    "type": "line",
                    "borderColor": "#ec407a",
                    "borderRadius": 1
                },
                "yAxis": {
                    "title": {
                        "text": "Qty"
                    }
                },
                series: [
                    {
                        "turboThreshold": 0,
                        "_colorIndex": 0,
                        "_symbolIndex": 0,
                        "type": "pie",
                        "marker": {
                            "symbol": "circle",
                            "enabled": true
                        },
                        "colorByPoint": true,
                        name: 'Share',
                        data: data.result
                    }
                ],
                "colors": [
                    "#7cb5ec",
                    "#673ab7",
                    "#8bc34a",
                    "#ff80ab",
                    "#ffea00"
                ],
                "legend": {
                    "enabled": false,
                    //align: 'left',
                    //"layout": "horizontal",
                    "itemStyle": {

                        //    layout: 'vertical',
                        //    verticalAlign: 'top',
                        //    x: 40,
                        //    y: 0
                        //}
                        fontFamily: "Muli",
                        "color": "#333333",
                        "fontSize": "10px",
                        "fontWeight": "bold",
                        "fontStyle": "normal",
                        "cursor": "pointer"
                    }
                },
                "stockTools": {
                    "gui": {
                        "buttons": [
                            "simpleShapes",
                            "lines",
                            "crookedLines"
                        ],
                        "enabled": false
                    }
                },
                "navigation": {
                    "events": {
                        "showPopup":
                            "function(e){this.chart.indicatorsPopupContainer||(this.chart.indicatorsPopupContainer=document.getElementsByClassName(\"highcharts-popup-indicators\")[0]),this.chart.annotationsPopupContainer||(this.chart.annotationsPopupContainer=document.getElementsByClassName(\"highcharts-popup-annotations\")[0]),\"indicators\"===e.formType?this.chart.indicatorsPopupContainer.style.display=\"block\":\"annotation-toolbar\"===e.formType&&(this.chart.activeButton||(this.chart.currentAnnotation=e.annotation,this.chart.annotationsPopupContainer.style.display=\"block\")),this.popup&&(c=this.popup)}",
                        "closePopup":
                            "function(){this.chart.annotationsPopupContainer.style.display=\"none\",this.chart.currentAnnotation=null}",
                        "selectButton":
                            "function(e){var t=e.button.className+\" highcharts-active\";e.button.classList.contains(\"highcharts-active\")||(e.button.className=t,this.chart.activeButton=e.button)}",
                        "deselectButton":
                            "function(e){e.button.classList.remove(\"highcharts-active\"),this.chart.activeButton=null}"
                    },
                    "bindingsClassName": "tools-container"
                },
                "pane": {
                    "background": []
                },
                "responsive": {
                    "rules": []
                },
                "lang": {
                    "decimalPoint": "2",
                    "thousandsSep": ",",
                    "downloadJPEG": ""
                },
                "caption": {
                    "text": ""
                },
                "annotations": []
            });
    });

    InitChartTopEmployeeHitrate();
    InitChartTopEmployeeHitrateTbl();
}

function InitChartTopVendorHitrate() {
    var year = selectyearVendorActice.val() ?? 0;
    var month = parseInt(selectmonthVendorActice.val()) + 1 ?? 0;
    var yearFrom = selectyearVendorActiceFrom.val() ?? 0;
    var monthFrom = parseInt(selectmonthVendorActiceFrom.val()) + 1 ?? 0;
    var yearTo = selectyearVendorActiceTo.val() ?? 0;
    var monthTo = parseInt(selectmonthVendorActiceTo.val()) + 1 ?? 0;

    var FilterType = selectddlFilterType.val();
    var strMonth = selectmonthVendorActice.children("option").filter(":selected").text();
    var strMonthFrom = selectmonthVendorActiceFrom.children("option").filter(":selected").text();
    var strMonthTo = selectmonthVendorActiceTo.children("option").filter(":selected").text();

    var period = strMonth + ' ' + year;

    if (FilterType === 'period') {
        period = strMonthFrom + ' ' + yearFrom + ' - ' + strMonthTo + ' ' + yearTo;
    }

    $.getJSON("/POST/GetDashboardVendorHitrate?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Type=" + FilterType + "")
        .done(function (data) {

        var label = data.result.map(function (e) {
            return e.name;
        });

        var Total = data.result.map(function (e) {
            return e.total;
        });

        var Value = data.result.map(function (e) {
            return 0;
        });


            Highcharts.chart('containerMdlHitVendor', {
             
            chart: {
                zoomType: 'xy'
            },
            title: {
                text: 'Top 5 Vendor Hit Rate  (' + period + ')'
            },
            xAxis: {
                categories: label
            },
            yAxis: [{ // Primary yAxis
                labels: {
                    format: '{value}',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                },
                title: {
                    text: 'Total Hit',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                }
            }, { // Secondary yAxis
                labels: {
                    format: '{value}',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                },
                title: {
                    text: 'Total Hit',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                },
                opposite: true
            }],
            plotOptions: {
                column: {
                    cursor: 'pointer',
                    dataLabels: {
                        inside: true,
                      
                        enabled: true,
                        formatter: function () {
                            var qty = this.y;
                            var res = qty;
                            return res;
                        }
                    }
                },

            },
            tooltip: {
                shared: true
            },
            labels: {
                items: [{
                    style: {
                        left: '50px',
                        top: '18px',
                        color: ( // theme
                            Highcharts.defaultOptions.title.style &&
                            Highcharts.defaultOptions.title.style.color
                        ) || 'white'
                    }
                }]
            },
            series: [{
                type: 'column',
                yAxis: 1,
                name: 'Vendor',
                data: Total,
                color: '#BF0B23'

            }, {
                type: 'spline',
                name: 'Total',
                data: Value,
                marker: {
                    lineWidth: 2,
                    lineColor: Highcharts.getOptions().colors[3],
                    fillColor: 'black'
                }
            }]
        });
    });
}

function InitChartTopVendorHitrateTbl(year, month, yearFrom, monthFrom, yearTo, monthTo, area, businessarea, purchasingdoctype, FilterType) {
    $.ajax({
        url: "/POST/GetDashboardVendorHitrateTbl",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ year: year, month: month, yearFrom: yearFrom, monthFrom: monthFrom, yearTo: yearTo, monthTo: monthTo, area: area, businessarea: businessarea, purchasingdoctype: purchasingdoctype, type: FilterType }),
        dataType: "json",
        success: function (data) {
            var row = "";
            $.each(data, function (index, item) {
                row += "<tr><td>" + item.no + "</td><td>" + item.name + "</td><td class='center'>" + item.total + "</td><td class='center'>" + item.totalPO + "</td><td class='center'>" + item.totalAllPO + "</td><td class='center'>" + formatCurrency(item.totalAmount, ".", ",", 2) + "</td><td class='center'>" + item.Contribution + "</td></tr>";
            });
            $("#vendorhitrate").html(row);
        },
        error: function (result) {
            alert(result);
        }
    });

  
}

function InitChartTopVendorHitrateTblByPO(year, month, yearFrom, monthFrom, yearTo, monthTo, area, businessarea, purchasingdoctype, FilterType) {
    $.ajax({
        url: "/POST/GetDashboardVendorHitrateTblByPO",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ year: year, month: month, yearFrom: yearFrom, monthFrom: monthFrom, yearTo: yearTo, monthTo: monthTo, area: area, businessarea: businessarea, purchasingdoctype: purchasingdoctype, type: FilterType }),
        dataType: "json",
        success: function (data) {
            var row = "";
            $.each(data, function (index, item) {
                row += "<tr><td>" + item.no + "</td><td>" + item.name + "</td><td class='center'>" + item.total + "</td><td class='center'>" + item.totalPO + "</td><td class='center'>" + item.totalAllPO + "</td><td class='center'>" + formatCurrency(item.totalAmount, ".", ",", 2) + "</td><td class='center'>" + item.Contribution + "</td></tr>";
            });
            $("#vendorhitrate").html(row);
        },
        error: function (result) {
            alert(result);
        }
    });


}

function InitChartTopEmployeeHitrateTbl(year, month, yearFrom, monthFrom, yearTo, monthTo, areaemployee, businessareaemployee, FilterType) {
    $.ajax({
        url: "/POST/GetDashboardEmployeeHitrateTbl",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ year: year, month: month, yearFrom: yearFrom, monthFrom: monthFrom, yearTo: yearTo, monthTo: monthTo, area: areaemployee, businessarea: businessareaemployee, type: FilterType }),
        dataType: "json",
        success: function (data) {
            var row = "";
            $.each(data, function (index, item) {
                row += "<tr><td>" + item.no + "</td><td>" + item.name + "</td><td class='center'>" + item.total + "</td><td class='center'>" + item.Contribution + "</td></tr>";
            });
            $("#employeehitrate").html(row);
        },
        error: function (result) {
            alert(result);
        }
    });

   
}

function InitChartTopEmployeeHitrate() {
    var year = selectyearEmpActiveIntrnl.val() ?? 0;
    var month = parseInt(selectmonthEmpActiveIntrnl.val()) + 1 ?? 0;
    var yearFrom = selectyearEmpActiveFromIntrnl.val() ?? 0;
    var monthFrom = parseInt(selectmonthEmpActiveFromIntrnl.val()) + 1 ?? 0;
    var yearTo = selectyearEmpActiveToIntrnl.val() ?? 0;
    var monthTo = parseInt(selectmonthEmpActiveToIntrnl.val()) + 1 ?? 0;

    var FilterType = selectddlFilterTypeIntrnl.val();
    var strMonth = selectmonthEmpActiveIntrnl.children("option").filter(":selected").text();
    var strMonthFrom = selectmonthEmpActiveFromIntrnl.children("option").filter(":selected").text();
    var strMonthTo = selectmonthEmpActiveToIntrnl.children("option").filter(":selected").text();

    var period = strMonth + ' ' + year;

    if (FilterType === 'period') {
        period = strMonthFrom + ' ' + yearFrom + ' - ' + strMonthTo + ' ' + yearTo;
    }

    $.getJSON("/POST/GetDashboardEmployeeHitrate?Year=" + year + "&Month=" + month + "&YearFrom=" + yearFrom + "&MonthFrom=" + monthFrom + "&YearTo=" + yearTo + "&MonthTo=" + monthTo + "&Type=" + FilterType + "").done(function (data) {

        var label = data.result.map(function (e) {
            return e.name;
        });

        var Total = data.result.map(function (e) {
            return e.total;
        });

        var Value = data.result.map(function (e) {
            return 0;
        });


        Highcharts.chart('containerMdlHitEmployee', {
            chart: {
                zoomType: 'xy'
            },
            title: {
                text: 'Top 10 Employee Hit Rate  (' + period + ')'
            },
            xAxis: {
                categories: label
            },
            yAxis: [{ // Primary yAxis
                labels: {
                    format: '{value}',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                },
                title: {
                    text: 'Total Hit',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                }
            }, { // Secondary yAxis
                labels: {
                    format: '{value}',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                },
                title: {
                    text: 'Total Hit',
                    style: {
                        color: Highcharts.getOptions().colors[1]
                    }
                },
                opposite: true
            }],
            plotOptions: {
                column: {
                    cursor: 'pointer',
                    dataLabels: {
                        inside: true,
                        enabled: true,
                        formatter: function () {
                            var qty = this.y;
                            var res = qty;
                            return res;
                        }
                    }
                },

            },
            tooltip: {
                shared: true
            },
            labels: {
                items: [{
                    style: {
                        left: '50px',
                        top: '18px',
                        color: ( // theme
                            Highcharts.defaultOptions.title.style &&
                            Highcharts.defaultOptions.title.style.color
                        ) || 'black'
                    }
                }]
            },
            series: [{
                type: 'column',
                yAxis: 1,
                name: 'Name',
                data: Total
            }, {
                type: 'spline',
                name: 'Total',
                data: Value,
                marker: {
                    lineWidth: 2,
                    lineColor: Highcharts.getOptions().colors[3],
                    fillColor: 'white'
                }
            }]
        });
    });
}


