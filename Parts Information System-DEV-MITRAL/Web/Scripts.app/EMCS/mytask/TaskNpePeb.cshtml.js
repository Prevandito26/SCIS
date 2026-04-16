$(function () {
  window.operateEvents = {
    "click .btn-create-npe": function (e, data, row, index) {
      location.href = "/EMCS/CreatePebNpe?Id=" + parseInt(row.IdCl) + "&Type=New";
    },
    "click .btn-approve-npe": function (e, data, row, index) {
      location.href = "/EMCS/PebNpeApproval?Id=" + parseInt(row.IdCl);
    },
    "click .btn-revise-npe": function (e, data, row, index) {
      location.href = "/EMCS/RevisePebNpe?Id=" + parseInt(row.IdCl) + "&Type=Revise";
    },
    "click .btn-view-npe": function (e, data, row, index) {
      location.href = "/EMCS/ViewPebNpe?Id=" + parseInt(row.IdCl) + "&IdNpePeb=" + row.IdNpePeb;
    },
    "click .btn-new-npe": function (e, data, row, index) {
      $.ajax({
        url: "/EMCS/GetDataByIdForList?Id=" + parseInt(row.IdCl),
        type: "Post",
        success: function (data) {
          if (data.length == 0) {
            location.href = "/EMCS/CreateNewPebNpe?Id=" + parseInt(row.IdCl);
          } else {
            swalfire.error({ title: "ERROR !", body: "Data Is Already Exist" });
          }
        },
      });
    },
    "click .btn-saveapprove-npe": function (e, data, row, index) {
      location.href = "/EMCS/CreatePebNpe?Id=" + parseInt(row.IdCl);
    },
  };

  var columns_peb = [
    {
      //    field: "id",
      //    title: "No",
      //    formatter: runningFormatter,
      //    align: 'center'
      //},{
      field: "IdCl",
      title: "IdCl",
      visible: false,
      align: "center",
    },
    {
      field: "",
      title: "Action",
      align: "left",
      sortable: false,
      class: "text-nowrap",
      width: "160",
      events: window.operateEvents,
      formatter: function (data, row, index) {
        var btn = [];
        btn.push('<div class="btn-group">');
        if (
          row.StatusViewByUser === "Waiting approval NPE" ||
          row.StatusViewByUser === "Waiting approval draft PEB" ||
          row.StatusViewByUser === "Waiting NPE & PEB approval"
        ) {
          btn.push(
            "<button class='btn-action btn-amber btn-saveapprove-npe with-tooltip' tooltip-data='Edit'><i class='fa-solid fa-pen-to-square'></i></button>"
          );
        }
        if (
          row.StatusViewByUser === "Waiting NPE & PEB approval" ||
          row.StatusViewByUser === "Waiting approval draft PEB" ||
          row.StatusViewByUser === "Waiting approval NPE"
        ) {
          btn.push(
            "<button class='btn-action btn-green btn-approve-npe with-tooltip' tooltip-data='Approve & Reject'><i class='fa-solid fa-check'></i></button>"
          );
          btn.push(
            "<button class='btn-action btn-blue btn-view-npe with-tooltip' tooltip-data='View'><i class='fa-solid fa-eye'></i></button>"
          );
          //btn.push("<button class='btn btn-xs btn-warning btn-revise-npe' data-toggle='tooltip' data-placement='top' title='Revise Npe Peb'><i class='fa-solid fa-pen-to-square'></i></button>")
        } else if (
          row.StatusViewByUser === "Waiting for NPE & PEB" ||
          row.StatusViewByUser === "Need revision review by imex" ||
          row.StatusViewByUser === "Waiting NPE document"
        ) {
          btn.push(
            "<button class='btn-action btn-amber btn-create-npe with-tooltip' tooltip-data='Create Npe Peb'><i class='fa-solid fa-pen-to-square'></i></button>"
          );
        } else if (row.IsCancelled == 2) {
          btn.push(
            "<button class='btn-action btn-red btn-new-npe with-tooltip' tooltip-data='Create Npe Peb'><i class='fa fa-undo'></i></button>"
          );
        } else {
          btn.push(
            "<button class='btn-action btn-blue btn-view-npe with-tooltip' tooltip-data='View'><i class='fa-solid fa-eye'></i></button>"
          );
        }

        btn.push("</div>");
        return btn.join(" ");
      },
    },
    {
      field: "SlNo",
      title: "SI Number",
      sortable: true,
    },
    {
      field: "ClNo",
      title: "Cargo Number",
      class: "text-nowrap",
      halign: "center",
      sortable: true,
    },
    {
      field: "CreateDate",
      title: "Date",
      align: "center",
      halign: "center",
      sortable: true,
      class: "text-nowrap",
      formatter: function (data, row, index) {
        if (data) {
          return moment(data).format("DD MMM YYYY");
        } else {
          return "-";
        }
      },
    },
    {
      field: "PreparedBy",
      halign: "center",
      title: "Prepared By",
      class: "text-nowrap",
      sortable: true,
    },
    {
      field: "Consignee",
      align: "left",
      title: "Consignee Name",
      halign: "center",
      class: "text-nowrap",
      sortable: true,
    },
    {
      field: "StuffingDateStarted",
      title: "Stuffing Date (Start)",
      halign: "center",
      class: "text-nowrap",
      sortable: true,
      align: "center",
      formatter: function (data, row, index) {
        if (data) {
          return moment(data).format("DD MMM YYYY");
        } else {
          return "-";
        }
      },
    },
    {
      field: "StuffingDateFinished",
      title: "Stuffing Date (Finished)",
      halign: "center",
      class: "text-nowrap",
      align: "center",
      sortable: true,
      formatter: function (data, row, index) {
        if (data) {
          return moment(data).format("DD MMM YYYY");
        } else {
          return "-";
        }
      },
    },
    {
      field: "Etd",
      title: "ETD",
      class: "text-nowrap",
      align: "center",
      halign: "center",
      sortable: true,
      filterControl: true,
      formatter: function (data, row, index) {
        if (data) {
          return moment(data).format("DD MMM YYYY");
        } else {
          return "-";
        }
      },
    },
    {
      field: "Eta",
      title: "ETA",
      class: "text-nowrap",
      align: "center",
      halign: "center",
      sortable: true,
      filterControl: true,
      formatter: function (data, row, index) {
        if (data) {
          return moment(data).format("DD MMM YYYY");
        } else {
          return "-";
        }
      },
    },
    {
      field: "StatusViewByUser",
      title: "Status",
      class: "text-nowrap",
      align: "center",
      halign: "center",
      sortable: true,
      filterControl: true,
    },
  ];

  $("#tbl-task-peb").bootstrapTable({
    url: "/EMCS/GetTaskNpePebData",
    columns: columns_peb,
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
      return '<span class="noMatches">No data found.</span>';
    },
    onLoadSuccess: function (data) {
        ajaxRequests++;
        if (ajaxRequests == totalAjaxRequests)
            hideLoading();
    },
  });
});
