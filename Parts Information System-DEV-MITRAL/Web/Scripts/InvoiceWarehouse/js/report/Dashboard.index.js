const mapReportStatus = [
    {
        label: "Need Verification",
        value: 1
    },
    {
        label: "Need Approval",
        value: 2
    },
    {
        label: "Action Needed - Revision Required",
        value: 3
    },
    {
        label: "Action Needed - Waiting For Hard Copy",
        value: 4
    },
    {
        label: "Submitted To Finance",
        value: 5
    },
    {
        label: "Completed",
        value: 6
    },
    {
        label: "Rejected",
        value: 7
    }
]
$(function () {
    var date = new Date();
    var firstDay = new Date(date.getFullYear(), date.getMonth(), 1);
    var lastDay = new Date(date.getFullYear(), date.getMonth() + 1, 0);
    const paramInput = {
        InvoiceDateFrom : formatDate(firstDay),
        InvoiceDateTo : formatDate(lastDay),
    }

    getDataDasboardThenRender(paramInput)

    flatpickr("#from", {
        dateFormat: "j M Y",
        defaultDate: [
            firstDay,
            lastDay,
        ],
        disableMobile: "true",
        mode: "range",
        locale: {
            rangeSeparator: '               ',
            firstDayOfWeek: 1,
            weekdays: {
                shorthand: ['Su', 'Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa'],
                longhand: ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'],
            },
        },
        onChange: function (selectedDates, dateStr, instance) {

            const formattedDate = selectedDates.map(date => formatDate(date));
            if (formattedDate?.length > 1) {
                const paramInput = {
                    InvoiceDateFrom : formattedDate[0],
                    InvoiceDateTo : formattedDate[1],
                }
                getDataDasboardThenRender(paramInput)
            }
        },
        prevArrow: `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none">
      <path d="M12.5 15L7.5 10L12.5 5" stroke="#667085" stroke-width="1.67" stroke-linecap="round" stroke-linejoin="round"/>
    </svg>`,
        nextArrow: `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none" class="rotate-180">
      <path d="M12.5 15L7.5 10L12.5 5" stroke="#667085" stroke-width="1.67" stroke-linecap="round" stroke-linejoin="round"/>
    </svg>`,
    });
})

const getDataDasboardThenRender = (param) => {
    $.ajax({
        url: 'GetDataDashboard',
        type: 'POST',
        dataType: 'json',
        data:param,
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (dataResponse) {
            const data = dataResponse?.data;
            console.log(data)
            pieChart(data);
            lineDataChart(data, param)
            generateBarChart(data)
        },
        error: function (xhr, status, error) {
            console.log(xhr);
            console.log(status);
            console.log(error);
            //your code here to handle any errors
        }
    });
}

const pieChart = (data) => {
    const labels = (data?.PieInvoiceCompleted ?? []).map(x => x.Label)
    const values = (data?.PieInvoiceCompleted ?? []).map(x => x.Value)
    const shortValues = (data?.PieInvoiceCompleted ?? []).map(x => x.ShortValue)
    doughnutData["labels"] = labels;
    doughnutData["datasets"][0]["data"] = values;
    doughnutData["datasets"][0]["shortdata"] = shortValues;
    createChart('invoice_doughnut_chart', 'doughnut', doughnutData, doughnutOptions, [ChartDataLabels], doughnutLegendCallback, 'invoice_doughnut_legend');
}

const lineDataChart = (data,param) => {
    const datesRange = dateRange(param?.InvoiceDateFrom, param?.InvoiceDateTo)
    const linesInvoiceSubmitToFinance = data?.LinesInvoiceSubmitToFinance;
    let valuedateUnpaid = [];
    lineData['labels'] = (datesRange ?? []).map(x => x.label);
    (datesRange ?? []).forEach((item) => {
        var selectecData = linesInvoiceSubmitToFinance?.filter(x => x?.Month == item?.month && x.Year == item?.year)?.pop();
        if (selectecData) {
            valuedateUnpaid.push(selectecData?.Value)
        } else {
            valuedateUnpaid.push(0)
        }
    })
    lineData['datasets'][1]['data'] = valuedateUnpaid;

    const linesInvoiceCompleted = data?.LinesInvoiceCompleted;
    let valuedateCompleted = [];
    (datesRange ?? []).forEach((item) => {
        var selectecData = linesInvoiceCompleted?.filter(x => x?.Month == item?.month && x.Year == item?.year)?.pop();
        if (selectecData) {
            valuedateCompleted.push(selectecData?.Value)
        } else {
            valuedateCompleted.push(0)
        }
    })
    lineData['datasets'][0]['data'] = valuedateCompleted;

    // Create a line chart
    createChart('invoice_line_daily_chart', 'line', lineData, lineOptions, []);
}

const generateBarChart = (data) => {
    let labelData1 = [];
    let labelData2 = [];
    let valueData1 = [];
    let valueData2 = [];

    const dataNumberofInvoice = data?.NumberOfInvoice;
    dataNumberofInvoice?.forEach((item) => {
        labelData1 = [...labelData1, item?.Label]
        valueData1 = [...valueData1, item?.Value]
    })
    const dataNumberofInvoiceThousand = data?.NumberOfInvoiceThousands;
    dataNumberofInvoiceThousand?.forEach((item) => {
        labelData2 = [...labelData2, item?.Label]
        valueData2 = [...valueData2, item?.Value]
    })

    const totalNumberofInvoiceThousand = data?.TotalNumberOfInvoiceThousands;
    const totalNumberofInvoice = data?.TotalNumberOfInvoice;
    $("#chartTotalInvoice").text(totalNumberofInvoice ?? 0)
    $("#chartTotalAmountInvoice").text(totalNumberofInvoiceThousand ? parseIntToIdr(totalNumberofInvoiceThousand) : 0)


    barData['labels'] = labelData1;
    barData['datasets'][0]['data'] = valueData1;
    barData2['labels'] = labelData2;
    barData2['datasets'][0]['data'] = valueData2;

    // Create a bar chart
    var chart1 = createChart('invoice_bar_status_chart', 'bar', barData, barOptions, [])
    var chart2 = createChart('invoice_bar_status_chart2', 'bar', barData2, barOptions2, [])

    const canvas1 = document.getElementById('invoice_bar_status_chart');
    const canvas2 = document.getElementById('invoice_bar_status_chart2');

    canvas1.onclick = (evt) => {
        barClick(evt,chart1)
    };

    canvas2.onclick = (evt) => {
        barClick(evt,chart2)
    };
}

const barClick = (evt,chart) => {
    const res = chart.getElementsAtEventForMode(
        evt,
        'nearest',
        { intersect: true },
        true
    );
    if (res.length === 0) {
        return;
    }
    const selected = mapReportStatus.filter(x => x.label == chart.data.labels[res[0].index]).pop();
    window.location.href = `/InvoiceWarehouse/ReportInvoiceList?status=${selected?.value}`
}

function dateRange(startDate, endDate) {
    var start = startDate.split('/');
    var end = endDate.split('/');
    var startYear = parseInt(start[2]);
    var endYear = parseInt(end[2]);
    var dates = [];

    for (var i = startYear; i <= endYear; i++) {
        var endMonth = i != endYear ? 11 : parseInt(end[1]) - 1;
        var startMon = i === startYear ? parseInt(start[1]) - 1 : 0;
        for (var j = startMon; j <= endMonth; j = j > 12 ? j % 12 || 11 : j + 1) {
            var month = j + 1;
            var displayMonth = month < 10 ? '0' + month : month;
            const newDate = new Date([i, displayMonth, '01'].join('-'));
            dates.push({
                label: newDate.toLocaleString('default', { month: 'short' }) + ' ' + newDate.getFullYear(),
                month: newDate.getMonth() + 1,
                year: newDate.getFullYear()
            });
        }
    }
    return dates;
}