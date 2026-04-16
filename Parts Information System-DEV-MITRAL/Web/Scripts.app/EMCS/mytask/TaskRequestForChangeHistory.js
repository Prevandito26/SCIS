$tableChangeHistory = $("#tbl-task-rfc");

var columnChangeHistory = [
  {
    field: "",
    title: "Action",
    align: "left",
    class: "text-nowrap",
    sortable: true,
    width: "150",
    formatter: function (data, row) {
      const div1 = '<div class="flex gap-x-1.5 items-center">';

        var btnApprove = `<a href='/EMCS/RequestForChangeDetail?formtype=${row.FormType}&id=${row.Id}&FormNumber=${row.FormNo}&formid=${row.FormId}' class='btn-action btn-amber with-tooltip' tooltip-data="View"><i class='fa-solid fa-eye'></i></a>`;
      const div2 = "</div>";
      const btn = [div1, btnApprove, div2];
      return btn.join(" ");
    },
  },
  {
    field: "FormType",
    title: "Request for change on",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "RFCNumber",
    title: "RFCNumber",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "FormNo",
    title: "FormNo",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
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
  {
    field: "Status",
    title: "Status",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
    formatter: function (data, row, index) {
      if (data == 1) return "Approved";
      else if (data == 2) return "Rejected";
      else return "Waiting for approval";
    },
  },
  //{
  //    field: 'BeforeValue',
  //    title: 'Old Value',
  //    halign: 'center',
  //    align: 'left',
  //    class: 'text-nowrap',
  //    sortable: true
  //},
  //{
  //    field: 'AfterValue',
  //    title: 'New Value',
  //    halign: 'center',
  //    align: 'left',
  //    class: 'text-nowrap',
  //    sortable: true
  //},
    {
        field: 'Status',
        title: 'Status',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (data, row, index) {
            if (data == 1)
                return 'Approved';
            else if (data == 2)
                return 'Rejected';
            else
                return 'Waiting for approval';
        }
    },
    //{
    //    field: 'BeforeValue',
    //    title: 'Old Value',
    //    halign: 'center',
    //    align: 'left',
    //    class: 'text-nowrap',
    //    sortable: true
    //},
    //{
    //    field: 'AfterValue',
    //    title: 'New Value',
    //    halign: 'center',
    //    align: 'left',
    //    class: 'text-nowrap',
    //    sortable: true
    //},
];
$("#btnApproveChangeHistory").on("click", function () {
  paramSearch = {
    idTerm: $("#idCipl").val(),
    formId: $("#formId").val(),
    formtype: "CIPL",
  };
  $.ajax({
    url: "/EMCS/ApproveChangeHistory",
    type: "POST",
    data: paramSearch,
    success: function (guid) {},
    cache: false,
  });
});

$(function () {
  $tableChangeHistory.bootstrapTable({
    url: "/EMCS/GetRequestForChangeList",
    columns: columnChangeHistory,
    cache: false,
    pagination: true,
    search: false,
    striped: false,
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
      return '<span class="noMatches">Data Not Found</span>';
    },
    onLoadSuccess: function (data) {
        ajaxRequests++;
        if (ajaxRequests == totalAjaxRequests)
            hideLoading();
    },
  });
});
