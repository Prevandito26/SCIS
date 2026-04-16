$(function () {
  var columnsCargo = [
    {
      //    field: "Id",
      //    title: "No",
      //    align: 'center',
      //    formatter: runningFormatter
      //}, {
      field: "IdCl",
      title: "IdCl",
      visible: false,
      align: "center",
    },
    {
      field: "Id",
      title: "Action",
      align: "left",
      sortable: false,
      width: "170",
      events: events,
      formatter: function (data, row) {
        //console.log(row);
        var btn = [];
        btn.push('<div class="btn-group">');

        if (row.Status === "Revise") {
          btn.push(
            '<a href="/EMCS/UpdateCargo?CargoID=' +
              row.IdCl +
              '" class="btn-action btn-amber with-tooltip" tooltip-data="Revise"><i class="fa-solid fa-pen-to-square" alt="Show GR"></i></a>'
          );
        } else {
          if (Boolean($("#IsEditAllowed").val())) {
            btn.push(
              '<a href="/EMCS/UpdateCargo?CargoID=' +
                row.IdCl +
                '&rfc=false" class="btn-action btn-amber with-tooltip" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square" alt="Edit Cargo"></i></a>'
            );
          }
          btn.push(
            '<a href="/EMCS/CargoApproval/?Id=' +
              parseInt(row.IdCl) +
              '" class="btn-action btn-green with-tooltip" tooltip-data="Approve & Reject"><i class="fa-solid fa-check" alt="Approve Cargo"></i></a>'
          );
        }

        btn.push("</div>");
        return btn.join("");
      },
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
      formatter: function (data) {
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
      formatter: function (data) {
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
      formatter: function (data) {
        if (data) {
          return moment(data).format("DD MMM YYYY");
        } else {
          return "-";
        }
      },
    },
    {
      field: "SailingSchedule",
      title: "ETD",
      class: "text-nowrap",
      align: "center",
      halign: "center",
      sortable: true,
      filterControl: true,
      formatter: function (data) {
        if (data) {
          return moment(data).format("DD MMM YYYY");
        } else {
          return "-";
        }
      },
    },
    {
      field: "ArrivalDestination",
      title: "ETA",
      class: "text-nowrap",
      align: "center",
      halign: "center",
      sortable: true,
      filterControl: true,
      formatter: function (data) {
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

  $("#tbl-task-cargo").bootstrapTable({
    url: "/EMCS/GetTaskClData",
    columns: columnsCargo,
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
      return '<span class="noMatches">No task available</span>';
    },
    onLoadSuccess: function (data) {
        ajaxRequests++;
        if (ajaxRequests == totalAjaxRequests)
            hideLoading();
    },
  });
});
