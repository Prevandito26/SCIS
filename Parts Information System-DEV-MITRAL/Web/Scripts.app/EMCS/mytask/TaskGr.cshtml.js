$(function () {
  var columns_gr = [
    {
      //    field: "id",
      //    title: "No",
      //    halign: "center",
      //    align: 'center',
      //    formatter: runningFormatter
      //}, {
      field: "",
      title: "Action",
      align: "left",
      class: "text-nowrap",
      sortable: false,
      width: "150",
      events: events,
      formatter: function (data, row, index) {
        var btn = [];
          btn.push('<div class="flex gap-x-1.5 items-center">');
          if (row.Status === "Revise") {
              btn.push(
                  '<a href="/EMCS/EditGRForm/' +
                  row.Id +
                  '" class="btn-action btn-red edit with-tooltip" tooltip-data="Revise"><i class="fa-solid fa-pen-to-square"></i></a>'
              );
          }
          else {
              btn.push(
                  '<a href="/EMCS/EditGRForm/' +
                  row.Id +
                  '" class="btn-action btn-amber with-tooltip" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square"></i></a>'
              );
          }
        
        if (row.Status === "Waiting Approval") {
          btn.push(
            '<a href="/EMCS/ApprovalGR/' +
              row.Id +
              '" class="btn-action btn-green with-tooltip" tooltip-data="Approve & Reject"><i class="fa-solid fa-check"></i></a>'
          );
        }
        btn.push("</div>");
        return btn.join("");
      },
    },
    {
      field: "GrNo",
      title: "GR Number",
      halign: "center",
      sortable: true,
    },
    {
      field: "PicName",
      halign: "center",
      title: "Pic Name",
      sortable: true,
    },
    {
      field: "PhoneNumber",
      halign: "center",
      title: "Phone Number",
      sortable: true,
    },
    {
      field: "EstimationTimePickup",
      title: "ETP",
      visible: true,
      align: "center",
      halign: "center",
      sortable: true,
      formatter: function (data, row, index) {
        return moment(data).format("DD MMM YYYY");
      },
    },
    {
      field: "NopolNumber",
      title: "Police Number",
      halign: "center",
      sortable: true,
    },
    {
      field: "Status",
      title: "Status",
      halign: "center",
      sortable: true,
      filterControl: true,
    },
  ];

  $("#tbl-task-gr").bootstrapTable({
    url: "/EMCS/GetTaskGrData",
    columns: columns_gr,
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
    pageSize: "5",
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
      return '<span class="noMatches">No Data Found</span>';
    },
    onLoadSuccess: function (data) {
        ajaxRequests++;
        if (ajaxRequests == totalAjaxRequests)
            hideLoading();
    },
  });
});
