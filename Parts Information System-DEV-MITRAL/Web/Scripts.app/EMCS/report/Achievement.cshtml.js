var $table = $("#tbl-achievement");
var chartSpeed;
var Cycle = "";

window.operateEvents = {
  "click .link": function (e, value, row, index) {
    e.preventDefault();
    ChartAchievement(value, row.Achievement);
    //alert(value);
    //window.location.href = "/emcs/UpdateCargo?CargoID=" + row.Id;
  },
};

$(function () {
  $(".cal-start-date").click(function () {
    $("#inp-start-date").focus();
  });
  $("#inp-start-date").datepicker({
    format: "dd M yyyy",
  });
  $(".cal-end-date").click(function () {
    $("#inp-end-date").focus();
  });
  $("#inp-end-date").datepicker({
    format: "dd M yyyy",
  });

  search();
});

function search() {
  var columns = [
    {
      field: "Cycle",
      title: "Cycle",
      sortable: true,
      rownspan: 2,
      align: "left",
      class: "text-nowrap",
      events: operateEvents,
      formatter: function (data, row, index) {
        var btn = [];
        btn.push('<a href="#" class="link">' + data + "</a>");
        return btn.join(" ");
      },
    },
    {
      field: "Target",
      title: "Target",
      sortable: true,
      rownspan: 2,
      align: "left",
      class: "text-nowrap",
    },
    {
      field: "Actual",
      title: "Actual (avg)",
      sortable: true,
      rownspan: 2,
      align: "left",
      class: "text-nowrap",
    },
    {
      field: "Achievement",
      title: "Achievement (%)",
      sortable: true,
      rownspan: 2,
      align: "left",
      class: "text-nowrap",
    },
  ];

  $table.bootstrapTable({
    columns: columns,
    cache: false,
    pagination: false,
    search: false,
    striped: false,
    clickToSelect: true,
    reorderableColumns: true,
    toolbar: false,
    toolbarAlign: "right",
    onClickRow: selectRow,
    sidePagination: "server",
    showColumns: false,
    showRefresh: false,
    smartDisplay: false,
    pageSize: "5",
    loadingFontSize: "16px",
    icons: {
      paginationSwitchDown: "fa-solid fa-circle-arrow-down",
      paginationSwitchUp: "fa-solid fa-circle-arrow-up",
      refresh: "fa-solid fa-arrows-rotate",
      toggleOff: "fa-solid fa-toggle-off",
      toggleOn: "fa-solid fa-toggle-on",
      columns: "fa-solid fa-table-columns",
      fullscreen: "fa-solid fa-maximize",
      detailOpen: "fa-solid fa-plus",
      detailClose: "fa-solid fa-minus",
    },
    formatNoMatches: function () {
      return '<span class="noMatches">No Data Found</span>';
    },
  });

  window.pis.table({
    objTable: $table,
    urlSearch:
      "/EMCS/RAchievementListPage?StartDate=" +
      moment($("#inp-start-date").val()).format("YYYY-MM-DD") +
      "&EndDate=" +
      moment($("#inp-end-date").val()).format("YYYY-MM-DD"),
    urlPaging: 
      "/EMCS/RAchievementPageXt?StartDate=" +
      moment($("#inp-start-date").val()).format("YYYY-MM-DD") +
      "&EndDate=" +
      moment($("#inp-end-date").val()).format("YYYY-MM-DD"),
    autoLoad: true,
    loadingFontSize: "16px",
    icons: {
      paginationSwitchDown: "fa-solid fa-circle-arrow-down",
      paginationSwitchUp: "fa-solid fa-circle-arrow-up",
      refresh: "fa-solid fa-arrows-rotate",
      toggleOff: "fa-solid fa-toggle-off",
      toggleOn: "fa-solid fa-toggle-on",
      columns: "fa-solid fa-table-columns",
      fullscreen: "fa-solid fa-maximize",
      detailOpen: "fa-solid fa-plus",
      detailClose: "fa-solid fa-minus",
      },
      paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
      paginationNextText: "<i class=\"fa fa-play\"></i>",
  });

  ChartAchievement();
}

function ChartAchievement(Cycle, value) {
  if (typeof(value) == 'undefined') {

    $.ajax({
      url: "/emcs/getPercentageAchievement",
      data:
        "StartDate=" +
        moment($("#inp-start-date").val()).format("YYYY-MM-DD") +
        "&EndDate=" +
        moment($("#inp-end-date").val()).format("YYYY-MM-DD") +
        "&Cycle=" +
        Cycle,
      async: false,
      success: function (data) {
        var totalAchievement = [];
  
        const _value = data[0].TotAchievement;
        totalAchievement.push(_value);
  
        var gaugeColor;
        if (_value <= 25) {
          gaugeColor = '#E83E8C';
        } else if (_value <= 50) {
          gaugeColor = '#dddf0D';
        } else if (_value <= 75) {
          gaugeColor = '#a3fa16';
        } else{
          gaugeColor = '#009CE8';
        }

        var gaugeOptions = {
          chart: {
            type: 'solidgauge',
            margin: [0, 0, 0, 0],
            spacing: [0, 0, 0, 0],
            backgroundColor: 'transparent',
            rounded: true,
          },
          title: null,
          yAxis: {
              min: 0,
              max: 100,
              // minColor: '#009CE8',
              // maxColor: '#009CE8',
              lineWidth: 0,
              tickWidth: 0,
              minorTickLength: 0,
              minTickInterval: 500,
              labels: {
                  enabled: false
              }
          },
          pane: {
            size: '100%',
            center: ['50%', '50%'],
            startAngle: -130,
            endAngle: 130,
            background: {
              borderWidth: 20,
              backgroundColor: '#DBDBDB',
              shape: 'arc',
              borderColor: '#DBDBDB',
              outerRadius: '90%',
              innerRadius: '90%',
              rounded: true,
            },
            rounded: true,
          },
          tooltip: {
              enabled: false
          },
          plotOptions: {
              solidgauge: {
                  borderColor: gaugeColor,
                  borderWidth: 20,
                  radius: 90,
                  innerRadius: '90%',
                  dataLabels: {
                      y: 5,
                      borderWidth: 0,
                      useHTML: true
                  },
                  rounded: true,
              }
          },
    
          credits: {
            enabled: false
          },
        };
  
        // The speed gauge
        chartSpeed = Highcharts.chart(
          "container-speed",
          Highcharts.merge(gaugeOptions, {
            // yAxis: {
            //   min: 0,
            //   max: 100,
  
            //   /* title: {
            //               text: 'Speed'
            //           } */
            // },
  
            // credits: {
            //   enabled: false,
            // },
  
            series: [
              {
                name: "Achievement",
                data: totalAchievement,
                dataLabels: {
                  format: '<div style="text-align:center"><span style="font-size:50px">{y}</span><span style="font-size: 25px"> %</span><div style="text-align:center; font-weight:900; font-size: 15px; margin-top:10px">Achievement</div></div>',
                },
                tooltip: {
                  valueSuffix: "%",
                },
              },
            ],
          })
        );
        _makeItRounded();
      },
    });
  } else {
    var totalAchievement = [];
    var _value = parseFloat(value);
    totalAchievement.push(_value);

    var gaugeColor;
    if (_value <= 25) {
      gaugeColor = '#E83E8C';
    } else if (_value <= 50) {
      gaugeColor = '#dddf0D';
    } else if (_value <= 75) {
      gaugeColor = '#a3fa16';
    } else{
      gaugeColor = '#009CE8';
    }

    var gaugeOptions = {
      chart: {
        type: 'solidgauge',
        margin: [0, 0, 0, 0],
        spacing: [0, 0, 0, 0],
        backgroundColor: 'transparent'
      },
      title: null,
      yAxis: {
          min: 0,
          max: 100,
          // minColor: '#009CE8',
          // maxColor: '#009CE8',
          stops: [
            [0.1, "#55BF3B"], // green
            [0.5, "#DDDF0D"], // yellow
            [0.9, "#DDDF0D"], // red
          ],
          lineWidth: 0,
          tickWidth: 0,
          minorTickLength: 0,
          minTickInterval: 500,
          labels: {
              enabled: false
          }
      },
      pane: {
          size: '100%',
          center: ['50%', '50%'],
          startAngle: -130,
          endAngle: 130,
          background: {
            borderWidth: 20,
            backgroundColor: '#DBDBDB',
            shape: 'arc',
            borderColor: '#DBDBDB',
            outerRadius: '90%',
            innerRadius: '90%',
            rounded: true,
          },
          rounded: true,
      },
      tooltip: {
          enabled: false
      },
      plotOptions: {
          solidgauge: {
              borderColor: gaugeColor,
              borderWidth: 20,
              radius: 90,
              innerRadius: '90%',
              dataLabels: {
                  y: 5,
                  borderWidth: 0,
                  useHTML: true
              }
          }
      },

      credits: {
        enabled: false
      },
    };

    // The speed gauge
    chartSpeed = Highcharts.chart(
      "container-speed",
      Highcharts.merge(gaugeOptions, {
        yAxis: {
          min: 0,
          max: 100,
          labels: {
            useHTML: true
          }
        },

        credits: {
          enabled: false,
        },

        series: [
          {
            name: "Achievement",
            data: totalAchievement,
            dataLabels: {
              format: `<div style="text-align:center"><span style="font-size:50px">{y}</span><span style="font-size: 25px"> %</span><div style="text-align:center; font-weight: 900; font-size: 15px; margin-top:10px">${Cycle}</div></div>`,
            },
            tooltip: {
              valueSuffix: "%",
            },
          },
        ],
      })
    );
    _makeItRounded();
  }
}

function AchievementSearch() {
  var startdate = $("#inp-start-date").val();
  var enddate = $("#inp-end_date").val();
  if (startdate !== null && startdate !== "" && enddate !== null && enddate !== "") {
    search();
  }
}

function exportDataReport() {
  var startDate =
    $("#inp-start-date").val() === null || $("#inp-start-date").val() === "" ? "" : moment($("#inp-start-date").val()).format("YYYY-MM-DD");
  var endDate =
    $("#inp-end-date").val() === null || $("#inp-end-date").val() === "" ? "" : moment($("#inp-end-date").val()).format("YYYY-MM-DD");
  window.open("/EMCS/DownloadExportAchievement?StartDate=" + startDate + "&EndDate=" + endDate, "_blank");
}

function _makeItRounded() {
  var svg;
  var _chart = document.getElementById('container-speed');
  svg = _chart.getElementsByTagName('svg');
  if (svg.length > 0) {
    var path = svg[0].getElementsByTagName('path');
    var pane = $('.highcharts-pane-group path');
      if (path.length > 1) {
          // First path is gauge background
          path[0].setAttributeNS(null, 'stroke-linejoin', 'round');
          // Second path is gauge value
          path[1].setAttributeNS(null, 'stroke-linejoin', 'round');
  
          pane[0].setAttributeNS(null, 'stroke-linejoin', 'round');
      }
  }
}