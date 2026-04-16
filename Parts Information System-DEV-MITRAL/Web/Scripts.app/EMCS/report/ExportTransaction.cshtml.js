$(function () {
  $(".yearpicker").datepicker({
    format: "yyyy",
    viewMode: "years",
    minViewMode: "years",
    startDate: new Date("2009"),
    endDate: new Date(),
    autoClose: true,
  });

  $("#i-total-export-monthly").on("click", function (e) {
    $("#open-total-export-monthly").toggle("show");
  });

  $("#i-total-export-port").on("click", function (e) {
    $("#open-total-export-port").toggle("show");
  });
  
  $('.cal-start-date').on('click', (e)=>{$(e.currentTarget).siblings('input').focus();});
});

$(document).ready(function () {
  getExportValueMonthly();
  getExportValuePort();
});

$("#form-total-export-monthly").submit(function (e) {
  e.preventDefault();
  getExportValueMonthly($("#date1-total-export-monthly").val());
});
$("#form-total-export-port").submit(function (e) {
  e.preventDefault();
  getExportValuePort($("#date1-total-export-port").val());
});
$("#btn-total-export-monthly-download").on("click", function () {
  var year = $("#date1-total-export-monthly").val() || (new Date()).getFullYear();
  window.open("/EMCS/DownloadExportTransactionMonthly?searchCode=" + year, "_blank");
});
$("#btn-total-export-port-download").on("click", function () {
  var year = $("#date1-total-export-port").val() || (new Date()).getFullYear();
  window.open("/EMCS/DownloadExportTransactionPort?searchCode=" + year, "_blank");
});

function getExportValueMonthly(date1 = "") {
  $.ajax({
    url: "/emcs/TotalExportMonthly",
    data: {
      searchCode: date1,
    },
    async: false,
    success: function (data) {
      var categories_monthly = [];
      var series_monthly = [];
      var filter = ["January","February","March","April","May","June","July","August","September","October","November","December","Total"];

      data = Object.keys(data).
      filter((key) => filter.indexOf(key) > -1).
      reduce((cur, key) => { return Object.assign(cur, { [key]: data[key] })}, {});

      $.each(data, function (i, e, n) {
        n++;
        categories_monthly.push(i);
        series_monthly.push(e);
      });

      var monthly = Highcharts.chart("container", {
        chart: {
          type: "bar",
          backgroundColor: "transparent",
        },
        title: {
          text: "Total Export Value (Monthly)",
        },
        subtitle: {
          text: "Periode " + $("#date1-total-export-monthly").val(),
          useHTML: true,
        },
        xAxis: {
          categories: categories_monthly,
          title: {
            text: null,
            useHTML: true,
          },
          labels: {
            useHTML: true
          }
        },
        yAxis: {
          title: {
            text: "Values",
            useHTML: true,
          },
          labels: {
            useHTML: true
          }
        },
        tooltip: {
          valueSuffix: " case",
        },
        plotOptions: {
          bar: {
            dataLabels: {
              enabled: true,
            },
          },
        },
        legend: {
          layout: "vertical",
          align: "right",
          verticalAlign: "top",
          x: -40,
          y: 80,
          floating: true,
          borderWidth: 1,
          backgroundColor: "transparent", //(Highcharts.theme && Highcharts.theme.legendBackgroundColor) || "#FFFFFF",
          shadow: true,
          useHTML: true,
        },
        credits: {
          enabled: false,
        },
        series: [
          {
            data: series_monthly,
            dataLabels: {
              useHTML: true
            }
          },
        ],
      });
      monthly.reflow();
    },
  });
}

function getExportValuePort(date1 = "") {
  $.ajax({
    url: "/emcs/TotalExportPort",
    data: {
      searchCode: date1,
    },
    async: false,
    success: function (data) {
      if (data.length === 0) {
        var title2 = "No Data Available";
      } else {
        var title2 = "TOTAL EXPORT VALUE (LOADING PORT)";
      }

      var categories_port = [];
      var series_port = [];

      $.each(data, function (i, e) {
        categories_port.push(e.PortOfLoading);
        series_port.push(e.Total);
      });

      var loadingPort = Highcharts.chart("container2", {
        chart: {
          type: "bar",
          backgroundColor: "transparent",
        },
        title: {
          text: title2,
          useHTML: true
        },
        subtitle: {
          text: "Periode " + $("#date1-total-export-port").val(),
          useHTML: true
        },
        xAxis: {
          categories: categories_port,
          title: {
            text: null,
            useHTML: true,
          },
          labels: {
            useHTML: true
          }
        },
        yAxis: {
          labels: {
            useHTML: true
          }, 
          title: {
            useHTML: true,
          }
        },
        tooltip: {
          valueSuffix: " case",
        },
        plotOptions: {
          bar: {
            dataLabels: {
              enabled: true,
            },
          },
        },
        legend: {
          layout: "vertical",
          align: "right",
          verticalAlign: "top",
          x: -40,
          y: 80,
          floating: true,
          borderWidth: 1,
          backgroundColor: "transparent", // (Highcharts.theme && Highcharts.theme.legendBackgroundColor) || "#FFFFFF",
          shadow: true,
          useHTML: true,
        },
        credits: {
          enabled: false,
        },
        series: [
          {
            data: series_port,
            dataLabels: {
              useHTML: true
            }
          },
        ],
      });
      loadingPort.reflow();
    },
  });
}
