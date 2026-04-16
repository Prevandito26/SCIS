var GroupStatus = [
    { Status: 'DR Submit', Count: 0 },
    { Status: 'DR Approved', Count: 0 },
    { Status: 'DR Revise', Count: 0 },
    { Status: 'DR Rejected', Count: 0 },
];
function GeDRtGroupByStatus() {
    paramSearch = {
        isSPChain: true
    }
    $.ajax({
        type: "POST",
        url: myApp.root + 'DTS/GetDRGroupByStatus',
        data: paramSearch,
        beforeSend: function () {
            ShowLoading();
        },
        complete: function () {
            HideLoading();
        },
        dataType: "json",
        success: function (d) {
            if (d.message !== undefined) {
                sAlert('Error', d.message, 'error');
            } else {
                for (var ix in d.result) {
                    if (['submit'].indexOf(d.result[ix].Status) > -1) {                      
                        $("#drsubmit").text(parseInt(d.result[ix].Count_Id));
                    }
                    if (d.result[ix].Status == 'approve') {                      
                        $("#drapprove").text(parseInt(d.result[ix].Count_Id));
                    }
                    if (d.result[ix].Status == 'revise') {                      
                        $("#drrevise").text(parseInt(d.result[ix].Count_Id));
                    }
                    if (d.result[ix].Status == 'reject') {                      
                        $("#drreject").text(parseInt(d.result[ix].Count_Id));
                    }
                }
                
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        }
    });
}
function GetDRCount() {
    paramSearch = {
        isSPChain: true
    }
    $.ajax({
        type: "POST",
        url: myApp.root + 'DTS/GetDRGroupByStatus',
        data: paramSearch,
        beforeSend: function () {
            ShowLoading();
        },
        complete: function () {
            HideLoading();
        },
        dataType: "json",
        success: function (d) {
            var countDR = 0;
            if (d.message !== undefined) {
                sAlert('Error', d.message, 'error');
            } else {
                for (var ix in d.result) {
                    if (['submit'].indexOf(d.result[ix].Status) > -1) {
                        countDR = parseInt(countDR|| 0) + parseInt(d.result[ix].Count_Id || 0);
                    }
                    if (d.result[ix].Status == 'approve') {
                        countDR = parseInt(countDR || 0) + parseInt(d.result[ix].Count_Id || 0);
                    }
                    if (d.result[ix].Status == 'revise') {
                        countDR = parseInt(countDR|| 0) + parseInt(d.result[ix].Count_Id || 0);
                    }
                    if (d.result[ix].Status == 'reject') {
                        countDR = parseInt(countDR || 0) + parseInt(d.result[ix].Count_Id || 0);
                    }
                }
                $("#countnotif").text(countDR);               
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        }
    });
}
function GetDRCountToday() {
    paramSearch = {
        isSPChain: true
    }
    $.ajax({
        type: "POST",
       
        url: myApp.root + 'DTS/GetDRGroupByStatusToday',
        data: paramSearch,
        beforeSend: function () {
            ShowLoading();
        },
        complete: function () {
            HideLoading();
        },
        dataType: "json",
        success: function (d) {
            var countDR = 0;
            if (d.message !== undefined) {
                sAlert('Error', d.message, 'error');
            } else {               
                countDR = d.result;               
                $("#countnotifTodaySPChain").text(countDR);
                $("#countnotifTodaySPChainClick").text(countDR);
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        }
    });
}
function GetChartDR() {
    paramSearch = {
        isSPChain: true
    }
    $.ajax({
        method: 'POST',
        url: myApp.fullPath + 'DTS/ChartDR',
        data: paramSearch,
        success: function (result) {
            
            var result = result;           
           
            DataDR = [];
            // Chart Categories DR
            var categoriesDR = [];
            Array.from(result).forEach(function (item) {
                var temp1 = [];
                var seriesPhase = [];
              
                Array.from(item.ListDate).forEach(function (ele) {

                    var temp2 = [];
                    temp2 = [ele.MonthName, ele.Count];
                    categoriesDR.push(ele.MonthName);                   
                    seriesPhase.push(temp2);
                   
                });
                temp1 = { name: item.status, data: seriesPhase, /*stack: item.location,*/ };

                DataDR.push(temp1);
            });
           
            ChartDR(DataDR, categoriesDR)
        }
    })
}
function ChartDR(DataDR, categoriesDR) {    
    Highcharts.chart('ChartDR', {
            exporting: { enabled: false },
            chart: {
                type: 'column'
            },
            title: {
                text: 'DELIVERY REQUEST',
                style: {
                    color: "#333333",
                    cursor: "default",
                    fontSize: "16px",
                    whiteSpace: "nowrap"
                }
            },
          
            xAxis: {
                categories: categoriesDR
            },
            yAxis: {
                min: 1,
                title: {
                    text: ''
                },
                stackLabels: {
                    enabled: false,
                    style: {
                        fontWeight: 'bold',
                        color: (Highcharts.theme && Highcharts.theme.textColor) || 'black'
                    }
                }
            },
            tooltip: {
                headerFormat: '<b>{point.x}</b><br/>',
                pointFormat: '{series.name}: {point.y}'
            },
            plotOptions: {
                column: {
                    dataLabels: {
                        enabled: true,
                        color: (Highcharts.theme && Highcharts.theme.dataLabelsColor) || 'black',
                        formatter: function () {
                            if (this.y != 0) {
                                return this.y;
                            }
                        }
                    }
                }
            },
            series: DataDR,
            
            column: {
                dataLabels: {
                    enabled: true
                },
                showInLegend: true,
                stacking: 'normal'
            },

            colors: ['#13C9F5', '#F5B813','#13F54D']
        });
    
}
$(function () {
    GetDRCountToday();
    GetDRCount();
    GeDRtGroupByStatus();  
    GetChartDR();
    $('#imageHome').click(function () {
        window.location = myApp.fullPath + 'DTS/Home';
    });
    $('#imageDeliveryTracking').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/Outbound');       
    });
    $('#imageInboundTracking').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/Inbound');
    });
    $('#imageDailyReportInbound').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/DailyReportInbound');
    });
    $('#imageDailyReportOutbound').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/ReportDeliveryRequisition');
    });
    $('#imageDailyReport').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/ReportDeliveryRequisition');       
    });
    $('#freight').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/Freight');
    });
    //$('#userguide').click(function () {
    //    window.location.replace(myApp.fullPath + 'Content/DTS/UserManual.pptx', '_blank');
    //});
    $('#docPreview').click(function () {
        window.open(myApp.fullPath + 'Content/DTS/UserManual.pdf', '_blank');
    });

    $('#videoPreview').click(function () {
        window.open(
            'https://tmtgroup.sharepoint.com/sites/portal_trakindo/Documents_Portal/_layouts/15/stream.aspx?id=%2fsites%2fportal_trakindo%2fDocuments_Portal%2fDocuments%2fInternal+Documents+Portal%2fD%26IT%2f05.+Internal+Information%2fGuide+video+apps%2fDTrackS_VIDEO_Apps.large720p.mp4&nav=eyJyZWZlcnJhbEluZm8iOnsicmVmZXJyYWxBcHAiOiJTdHJlYW1XZWJBcHAiLCJyZWZlcnJhbFZpZXciOiJTaGFyZURpYWxvZy1MaW5rIiwicmVmZXJyYWxBcHBQbGF0Zm9ybSI6IldlYiIsInJlZmVycmFsTW9kZSI6InZpZXcifX0%3d&referrer=StreamWebApp.Web&referrer=Outlook.Web&referrerScenario=AddressBarCopied.view.4ea4191e-d069-419e-b761-da21b5524885&referrerScenario=email-linkwithembed&xsdata=MDV8MDJ8c2hlbHZpLm1hcmxpeWF3YXRpQG1zdC5jby5pZHxiOTIzMTBhODI4YzI0NWU1M2Y0YTA4ZGQzZjZmNzA2ZHxiN2NmM2Q3ODZjYmQ0YWMyOTk1NmY2OGFiNjA5NjBiZnwwfDB8NjM4NzM2NDcwMDQyMjE3NDIzfFVua25vd258VFdGcGJHWnNiM2Q4ZXlKRmJYQjBlVTFoY0draU9uUnlkV1VzSWxZaU9pSXdMakF1TURBd01DSXNJbEFpT2lKWGFXNHpNaUlzSWtGT0lqb2lUV0ZwYkNJc0lsZFVJam95ZlE9PXwwfHx8&sdata=REd4L2sweGdBeTl0WjAyM2pybDdSUGZPMG5kZ3RhL3laazkralV0UDB3az0%3d'
            , '_blank');
    });
    $('#InboundEviz').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/InboundEviz');
    });
    $('#shipmentinbound').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/InboundNonCKB');
    });
    $('#shipmentoutbound').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/OutboundNonCKB');
    });
 
    $('#createDRnew').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');
    });
     
    $('#DRApprove').click(function () {
        var today = ''
        localStorage.setItem("today", today);
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionListAcc');
    });

    $('#createDInew').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/DeliveryInstructionList');
    });
    $('#DIApprove').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/DeliveryInstructionListAcc');
    });

    $('#imageDR').click(function () {
        $('#DRView').show()
    });
    $('#drsubmit').click(function () {
        var status = 'submit';
        var homenotif = 'notif';
        var today = ''
        localStorage.setItem("homenotif", homenotif);
        localStorage.setItem("status", status);
        localStorage.setItem("today", today);
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');   
    });
    $('#countTodaySPChainClick').click(function () {
        var status = 'submit';
        var homenotif = 'notif';
        var today ='today'
        localStorage.setItem("homenotif", homenotif);
        localStorage.setItem("status", status);
        localStorage.setItem("today", today);
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionListAcc');
    });
    $('#drapprove').click(function () {
        var status = 'approve';
        var homenotif = 'notif';
        var today = ''
        localStorage.setItem("homenotif", homenotif);
        localStorage.setItem("status", status);      
        localStorage.setItem("today", today);
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');
    });
    $('#drrevise').click(function () {
        var status = 'revise';
        var homenotif = 'notif';
        var today = ''
        localStorage.setItem("homenotif", homenotif);
        localStorage.setItem("status", status);      
        localStorage.setItem("today", today);
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');
    });
    $('#drreject').click(function () {
        var status = 'reject';
        var homenotif = 'notif';
        var today = ''
        localStorage.setItem("homenotif", homenotif);
        localStorage.setItem("status", status);
        localStorage.setItem("today", today);
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');
    });
    $('#DRList').click(function () {
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');
    });
});



