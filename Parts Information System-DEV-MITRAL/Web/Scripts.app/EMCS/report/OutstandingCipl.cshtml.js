var $table = $("#tbl-outstandingcipl");

$(function () {
  getOriginList();
  getDestinationList();
   $("[name=refresh]").attr("name", "refresh1");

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

  var columns = [
    //{
    //    field: "DestinationCountry",
    //    title: "Cycle",
    //    sortable: true,
    //    rownspan: 2,
    //    align: "left",
    //    halign: "center",
    //    class: "text-nowrap"
    //},
    {
      field: "PicName",
      title: "PIC Name",
      sortable: true,
      rownspan: 2,
      align: "left",
      halign: "center",
      class: "text-nowrap",
    },
    {
      field: "Department",
      title: "Department",
      sortable: true,
      rownspan: 2,
      align: "left",
      halign: "center",
      class: "text-nowrap",
    },
    {
      field: "Branch",
      title: "Branch",
      sortable: true,
      rownspan: 2,
      align: "left",
      halign: "center",
      class: "text-nowrap",
    },
    {
      field: "CiplNo",
      title: "CIPL No",
      sortable: true,
      align: "left",
      halign: "center",
      class: "text-nowrap",
    },
    {
      field: "Status",
      title: "Status",
      sortable: true,
      align: "left",
      halign: "center",
      class: "text-nowrap",
    },
    {
      field: "SubmitDate",
      title: "Submit Date",
      sortable: true,
      align: "left",
      halign: "center",
      class: "text-nowrap",
      formatter: function (data, row, index) {
        return moment(data).format("DD MMM YYYY");
      },
    },
  ];

  $table.bootstrapTable({
    //url: "/EMCS/GetOutstandingCiplList",
    columns: columns,
    cache: false,
    pagination: true,
    search: false,
    striped: true,
    clickToSelect: true,
    reorderableColumns: true,
    toolbar: ".toolbar",
    toolbarAlign: "left",
    onClickRow: selectRow,
    sidePagination: "server",
    showColumns: true,
    showRefresh: true,
    smartDisplay: false,
    pageSize: "10",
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
    formatNoMatches: function () {
      return '<span class="noMatches">No Data Found</span>';
    },
    onBeforeLoad: function (row, param) {
      param.Origin = "";
      param.Destination = "";
      return param;
    },
  });

  var StartDate = $("#inp-start-date").val();
  var EndDate = $("#inp-end-date").val();

  reportOutstandingCipl(StartDate, EndDate);
});

function reportOutstandingCipl(StartDate, EndDate) {
  window.pis.table({
    objTable: $table,
    urlSearch: "/EMCS/ROutstandingCiplListPage?StartDate=" + StartDate + "&EndDate=" + EndDate,
    urlPaging: "/EMCS/ROutstandingCiplPageXt",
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

    var count = 0;

    if (count == 0) {
        var observer1 = new MutationObserver(function (mutations) {
            mutations.forEach(function (mutationRecord) {
                console.log($(".fixed-table-loading").css("display") + " obs 1");
                if ($(".fixed-table-loading").css("display") == 'none') {
                    $("#autoRefreshForEMCS").trigger("click");
                    observer1.disconnect();
                    count++;
                }
            });
        });

        var target = document.querySelector('.fixed-table-loading');
        observer1.observe(target, { attributes: true, attributeFilter: ["style"] });
        $("[name=refresh]").attr("name", "refresh1");
    }

    $("[name=refresh1]").click(function () {
        var observer2 = new MutationObserver(function (mutations) {
            mutations.forEach(function (mutationRecord) {
                console.log($(".fixed-table-loading").css("display"));
                if ($(".fixed-table-loading").css("display") == 'none') {
                    $("#autoRefreshForEMCS").trigger("click");
                    observer2.disconnect();
                }
            });
        });

        var target = document.querySelector('[name=refresh1]');
        observer2.observe(target, { attributes: true, attributeFilter: ["disabled"] });
    });
}

function getOriginList() {
  $.ajax({
    url: "/emcs/GetAreaList",
    success: function (data) {
      $("#origin").select2({
        data: data,
        width: "100%",
        placeholder: "All",
      });
      $("#origin").val(null).trigger("change");
    },
  });
}

function getDestinationList() {
  $.ajax({
    url: "/emcs/GetCountryList",
    success: function (data) {
      $("#destination").select2({
        data: data,
        width: "100%",
        placeholder: "All",
      });
      $("#destination").val(null).trigger("change");
    },
  });
}

function searchDataReport() {
  StartDate =
    $("#inp-start-date").val() === null || $("#inp-start-date").val() === "" ? "" : moment($("#inp-start-date").val()).format("YYYY-MM-DD");
  EndDate =
    $("#inp-end-date").val() === null || $("#inp-end-date").val() === "" ? "" : moment($("#inp-end-date").val()).format("YYYY-MM-DD");

    reportOutstandingCipl(StartDate, EndDate);

    var observer3 = new MutationObserver(function (mutations) {
        mutations.forEach(function (mutationRecord) {
            console.log($(".fixed-table-loading").css("display"));
            if ($(".fixed-table-loading").css("display") == 'none') {
                $("#autoRefreshForEMCS").trigger("click");
                observer3.disconnect();
            }
        });
    });

    var target = document.querySelector('[name=refresh1]');
    observer3.observe(target, { attributes: true, attributeFilter: ["disabled"] });
}

function exportDataReport() {
  var startDate =
    $("#inp-start-date").val() === null || $("#inp-start-date").val() === "" ? "" : moment($("#inp-start-date").val()).format("YYYY-MM-DD");
  var endDate =
    $("#inp-end-date").val() === null || $("#inp-end-date").val() === "" ? "" : moment($("#inp-end-date").val()).format("YYYY-MM-DD");
  window.open("/EMCS/DownloadOutstandingCipl?StartDate=" + startDate + "&EndDate=" + endDate, "_blank");
}
