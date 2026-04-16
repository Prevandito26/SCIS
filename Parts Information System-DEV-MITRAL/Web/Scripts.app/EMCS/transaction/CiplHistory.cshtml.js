$(function () {
  const columnHistory = [
    {
      field: "IdCipl",
      title: "No",
      halign: "center",
      align: "center",
      class: "text-nowrap",
      sortable: true,
      formatter: runningFormatterNoPaging,
    },
    {
      field: "CreateDate",
      title: "Date",
      halign: "center",
      align: "left",
      class: "text-nowrap",
      sortable: true,
      formatter: function (data, row, index) {
        return moment(data).format("DD MMM YYYY hh:mm:ss");
      },
    },
    //{
    //    field: 'Flow',
    //    title: 'Flow',
    //    halign: 'center',
    //    align: 'left',
    //    class: 'text-nowrap',
    //    sortable: true
    //},
    {
      field: "Step",
      title: "Step",
      halign: "center",
      align: "left",
      class: "text-nowrap",
      sortable: true,
    },
    {
      field: "Status",
      title: "Status",
      halign: "center",
      align: "left",
      class: "text-nowrap",
      sortable: true,
    },
    {
      field: "ViewByUser",
      title: "View By User",
      halign: "center",
      align: "left",
      class: "text-nowrap",
      sortable: true,
    },
    {
      field: "Notes",
      title: "Notes",
      halign: "center",
      align: "left",
      class: "",
      sortable: true,
    },
    {
      field: "CreateBy",
      title: "PIC",
      halign: "center",
      align: "left",
      class: "text-nowrap",
      sortable: true,
    },
  ];

  $("#tableCiplHistory").bootstrapTable({
    cache: false,
    url: "/Emcs/GetHistoryList",
    columns: columnHistory,
    pagination: true,
    search: false,
    striped: false,
    clickToSelect: false,
    sidePagination: "server",
    showColumns: false,
    queryParams: function (params) {
      return {
        limit: params.limit,
        offset: params.offset,
        IdTerm: $("#idCipl").val(),
        sort: params.sort,
        order: params.order,
      };
    },
    searchOnEnterKey: true,
    showRefresh: true,
    smartDisplay: true,
    pageList: [10, 25, 50, 100],
    pageSize: "10",
    loadingFontSize: "16px",
    classes: "",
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
      return '<span class="noMatches">Data Not Found</span>';
    },
    responseHandler: function (resp) {
      var data = {};
      $.map(resp, function (value, key) {
        data[value.Key] = value.Value;
      });
      var url = window.location.href;
      if (url.indexOf("CiplApprove")) {
        $.each(data.rows, function (index, element) {
          if (element.Status === "SUBMIT" || element.Status === "Submit") {
            $("#SubmitDate").val(moment(element.CreateDate).format("DD MMM YYYY hh:mm:ss"));
          }
        });

        var SubmitDate = new Date($("#SubmitDate").val());
        var DateTimeNow = new Date();
        var DifferenceTime = diff_hours(DateTimeNow, SubmitDate);
        if (DifferenceTime > 24) {
          swalfire.error({ title: "WARNING !", body: "This Data Has Been Delayed Approve / Overdue Approve." });
        }
      }

      return data;
    },
  });
});
