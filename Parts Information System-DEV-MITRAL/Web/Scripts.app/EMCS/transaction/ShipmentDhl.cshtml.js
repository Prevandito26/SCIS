// CIPL LIST
var $tableShimpentDhl = $("#tableShimpentDhl");
var $AllowDelete = true;
var $AllowUpdate = true;

$(function () {
  var columns = [
    {
      field: "Id",
      title: "No",
      align: "center",
      formatter: runningFormatter,
    },
    {
      field: "",
      title: "Action",
      align: "center",
      halign: "center",
      sortable: true,
      width: "130",
      formatter: function (data, row, index) {
        return operateFormatter({ Edit: Boolean($AllowUpdate), Delete: Boolean($AllowDelete), Data: row });
      },
      events: operateEventsCipl,
    },
    {
      field: "AwbNo",
      title: "AWB No",
      halign: "center",
      align: "left",
      sortable: true,
    },
    {
      field: "BookingDate",
      title: "BookingDate",
      halign: "center",
      align: "left",
      sortable: true,
      formatter: function (data, row, index) {
        if (data) {
          if (data) {
            if (moment(data).format("DD MM YYYY") === "01 01 1900") {
              return "-";
            } else {
              return moment(data).format("DD MMM YYYY");
            }
          } else {
            return "-";
          }
        } else {
          return "-";
        }
      },
    },
    {
      field: "ConsigneeName",
      title: "Consignee",
      align: "left",
      halign: "center",
      sortable: true,
      class: "text-nowrap",
    },
    {
      field: "StatusViewByUser",
      title: "Status",
      align: "center",
      halign: "center",
      sortable: true,
      filterControl: true,
      class: "text-nowrap",
    },
  ];

  $tableShimpentDhl.bootstrapTable({
    columns: columns,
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
    queryParams: function (params) {
      params.SearchName = $("#mySearch input[name=searchText]").val();
      return params;
    },
    formatNoMatches: function () {
      return '<span class="noMatches">No task available</span>';
    },
  });

  window.pis.table({
    objTable: $tableShimpentDhl,
    urlSearch: "/EMCS/ShipmentDhlListPage",
    urlPaging: "/EMCS/ShipmentDhlListPageXt",
    autoLoad: true,
  });

  $("#mySearch").insertAfter($(".fixed-table-toolbar .columns-right"));
});

function runningFormatter(value, row, index) {
  var tableOptions = $tableShimpentDhl.bootstrapTable("getOptions");
  return (tableOptions.pageNumber - 1) * tableOptions.pageSize + (1 + index);
}

function operateFormatter(options) {
  var btn = [];
  btn.push('<div class="btn-group">');
  if (options.Add === true)
    btn.push('<button type="button" class="btn-action btn-blue new with-tooltip" tooltip-data="Add"><i class="fa-solid fa-plus"></i></button>');
  if ((options.Edit === true && options.Data.StatusViewByUser === "Draft") || options.Data.StatusViewByUser === "Revise")
    // (options.Data.Status === "Revise" && options.Data.StatusViewByUser !== "Pickup Goods")
    btn.push('<button type="button" class="btn-action btn-amber edit with-tooltip" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square"></i></button>');
  if (options.Delete === true && options.Data.Status === "Draft")
    btn.push('<button type="button" class="btn-action btn-red remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
  if (options.Data.StatusViewByUser === "Waiting for pickup goods")
    btn.push('<button type="button" class="btn-action btn-red cancel with-tooltip" tooltip-data="Cancel"><i class="fa-solid fa-ban"></i></button>');
  //if (options.Info == true)
  if (options.Edit === false || options.Data.Status !== "Revise") {
    btn.push('<button type="button" class="btn-action btn-blue info with-tooltip" tooltip-data="View"><i class="fa-solid fa-eye"></i></button>');
    btn.push('<button type="button" class="btn-action btn-red remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
    btn.push('<button type="button" class="btn-action btn-green track with-tooltip" tooltip-data="Tracking"><i class="fa-solid fa-location-dot"></i></button>');
  } else if (options.Data.StatusViewByUser === "Pickup Goods") {
    btn.push('<button type="button" class="btn-action btn-blue info with-tooltip" tooltip-data="View"><i class="fa-solid fa-eye"></i></button>');
  }

  btn.push("</div>");
  return btn.join("");
}

operateFormatter.DEFAULTS = {
  Add: false,
  Edit: false,
  Delete: false,
  Info: false,
  View: false,
  History: false,
  Cancel: false,
};

window.operateEventsCipl = {
  "click .edit": function (e, value, row, index) {
    //location.href = "/EMCS/ShipmentDhlEdit/" + row.Id;
    window.location.href = "/emcs/ShipmentDhlEdit?dhlShipmentId=" + row.Id;
  },
  "click .track": function (e, value, row, index) {
    //location.href = "/EMCS/ShipmentDhlEdit/" + row.Id;
    window.location.href = "/emcs/ShipmentDhlTrack?dhlShipmentId=" + row.Id;
  },
  "click .remove": function (e, value, row, index) {
    swalfire.question({
      title: "DELETE CONFIRMATION",
      body: "Are you sure want to delete this data?",
    }).then(result => {
      if (result.value) {
        return deleteThis(row.Id);
      }
    });
  },
  "click .info": function (e, value, row, index) {
    location.href = "/EMCS/ShipmentDhlView?dhlShipmentId=" + row.Id;
  },
  "click .cancel": function (e, value, row, index) {
    location.href = "/EMCS/CiplCancel/" + row.Id;
  },
};

function deleteThis(id) {
  $.ajax({
    type: "POST",
    url: myApp.root + "EMCS/DeleteDhlShipment",
    beforeSend: function () {
      $(".fixed-table-toolbar").hide();
      $(".fixed-table-loading").show();
    },
    complete: function () {
      $(".fixed-table-toolbar").show();
      $(".fixed-table-loading").hide();
    },
    data: { id: id },
    dataType: "json",
    success: function (d) {
      if (d == 1) {
        swalfire.success2({ title: "DELETED !", body: "Data Has Been Deleted" });
      } else {
        swalfire.error({ title: "FAILED !", body: "Unauthorized to delete this document !" });
      }

      $("[name=refresh]").trigger("click");
    },
    error: function (jqXHR, textStatus, errorThrown) {
      swalfire.error({ title: "ERROR !", body: jqXHR.status + " " + jqXHR.statusText });
    },
  });
}

$(function () {
  $.ajaxSetup({ cache: false });
  $("a[data-modal]").on("click", function (e) {
    $("#myModalContent").load(this.href, function () {
      $("#myModalPlace").modal(
        {
          keyboard: true,
        },
        "show"
      );

      bindForm(this);
    });
    return false;
  });
});

function bindForm(dialog) {
  $("form", dialog).submit(function () {
    $("#progress").show();
    $.ajax({
      url: this.action,
      type: this.method,
      data: $(this).serialize(),
      success: function (result) {
        if (result.Status == 0) {
          if (result.Msg != undefined) swalfire.success({ title: "SUCCESS !", body: result.Msg });
          $("#myModalPlace").modal("hide");
          $("#progress").hide();
          $("[name=refresh]").trigger("click");
        } else {
          if (result.Msg != undefined) swalfire.error({ title: "FAILED !", body: result.Msg });
          $("#progress").hide();
        }
      },
    });
    return false;
  });
}

function addEmail(tableId) {
  console.log(tableId);
  var i = parseInt($("#" + tableId + " tr:last").data("row")) + 1;
  console.log(i);

  var strTr = "<tr data-row=" + i + ">";
  strTr +=
    '<td><input type="email" name="email" id="email_' +
    i +
    '" ' +
    'required="required" class="form-control required" ' +
    'style="width: 250px;"></td>';
  strTr +=
    '<td><button type="button" value="Delete" class="btn-danger btn-md" onClick=\'removeTr(this)\' style="margin-left: 10px;">Delete</button></td>';
  strTr += "</tr>";
  $("#" + tableId + " tr:last").after(strTr);
}

function removeTr(obj) {
  event.preventDefault();
  $(obj).parent().parent().remove();
}

// =====================================================================================
