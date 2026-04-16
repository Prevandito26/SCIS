var $table = $("#tableBlAeb");
var $AllowDelete = $("#AllowDelete").val();
var $AllowUpdate = $("#AllowUpdate").val();

$(function () {
  var columns = [
    {
      field: "Id",
      title: "Action",
      align: "center",
      sortable: true,
      width: "125",
      formatter: function (data, row, index) {
        return operateFormatter({ Edit: Boolean($AllowUpdate), Delete: Boolean($AllowDelete), Data: row });
      },
      events: operateEvents,
    },
    {
      field: "Number",
      title: " Master Number.",
      sortable: true,
      visiable: false,
    },
    {
      field: "ClNo",
      title: "CL No.",
      sortable: true,
    },
    {
      field: "AjuNumber",
      title: "No Aju PEB.",
      sortable: true,
    },
    {
      field: "MasterBlDate",
      title: "MasterBlDate.",
      sortable: true,
      formatter: function (data, row, index) {
        if (data) {
          if (data) {
            return moment(data).format("DD MMM YYYY");
          } else {
            return "-";
          }
        } else {
          return "-";
        }
      },
    },

    {
      field: "HouseBlNumber",
      title: "HouseBlNumber.",
      sortable: true,
    },
    {
      field: "HouseBlDate",
      title: "HouseBlDate",
      sortable: true,
      formatter: function (data, row, index) {
        if (data) {
          if (data) {
            return moment(data).format("DD MMM YYYY");
          } else {
            return "-";
          }
        } else {
          return "-";
        }
      },
    },
    {
      field: "Publisher",
      title: "Publisher",
      sortable: true,
    },
    {
      field: "StatusViewByUser",
      title: "Status",
      sortable: true,
    },
    //{
    //    field: "ConsigneeName",
    //    title: "Consignee Name.",
    //    sortable: true
    //},
    //{
    //    field: "ConsigneeAddress",
    //    title: "Consignee Address.",
    //    sortable: true
    //},
    //{
    //    field: "SoldToName",
    //    title: "Sold To Name.",
    //    sortable: true
    //},
    //{
    //    field: "SoldToAddress",
    //    title: "Sold To Address.",
    //    sortable: true
    //},
    //{
    //    field: "TotalPackage",
    //    title: "Total Package.",
    //    sortable: true
    //}, {
    //    field: "TotalVolume",
    //    title: "Total Amount.",
    //    sortable: true
    //}
  ];

  $table.bootstrapTable({
    url: "/EMCS/GetBLAWBList",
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
    queryParams: function (params) {
      params.term = $("#mySearch input[name=searchText]").val();
      return params;
    },
    responseHandler: function (resp) {
      var data = {};
      $.map(resp, function (value, key) {
        data[value.Key] = value.Value;
      });
      return data;
    },
    formatNoMatches: function () {
      return '<span class="noMatches">No Data Found</span>';
    },
  });

  //$("#mySearch").insertBefore($("[name=refresh]"));
    $("#dropdownMenuLink").insertAfter($("div[title=Columns]"));
    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
});

function searchData() {
    _Number = $("#Number").val() === null || $("#Number").val() === "" ? "" : $("#Number").val().toString();
    ClNo = $("#ClNo").val() === null || $("#ClNo").val() === "" ? "" : $("#ClNo").val().toString();
    AjuNumber = $("#AjuNumber").val() === null || $("#AjuNumber").val() === "" ? "" : $("#AjuNumber").val().toString();
    MasterBlDate = $("#MasterBlDate").val() === null || $("#MasterBlDate").val() === "" ? "" : moment($("#MasterBlDate").val()).format("YYYY-MM-DD");
    HouseBlNumber = $("#HouseBlNumber").val() === null || $("#HouseBlNumber").val() === "" ? "" : $("#HouseBlNumber").val().toString();
    HouseBlDate = $("#HouseBlDate").val() === null || $("#HouseBlDate").val() === "" ? "" : moment($("#HouseBlDate").val()).format("YYYY-MM-DD");
    Publisher = $("#Publisher").val() === null || $("#Publisher").val() === "" ? "" : $("#Publisher").val().toString();
    StatusViewByUser = $("#StatusViewByUser").val() === null || $("#StatusViewByUser").val() === "" ? "" : $("#StatusViewByUser").val().toString();

    $('#modalFilterIndex').modal('toggle');

    $table.bootstrapTable('refresh', { url: "/EMCS/GetBLAWBList?_Number=" + _Number + "&ClNo=" + ClNo + "&AjuNumber=" + AjuNumber + "&MasterBlDate=" + MasterBlDate + "&HouseBlNumber=" + HouseBlNumber + "&HouseBlDate=" + HouseBlDate + "&Publisher=" + Publisher + "&StatusViewByUser=" + StatusViewByUser, });
}

function operateFormatter(options) {
  var btnEdit = "";
  var btnPreview = "";

  //if (options.Add == true)
  //    btn.push('<button type="button" class="btn btn-success new" title="Add"><i class="fa fa-plus"></i></button>')
  if (options.Data.StatusViewByUser != null && options.Data.StatusViewByUser != "") {
    if (
      options.Data.PendingRFC == 0 &&
      (options.Data.StatusViewByUser.replace(/\s/g, "") == "Finish" ||
        options.Data.StatusViewByUser.replace(/\s/g, "") == "Approval" ||
        options.Data.StatusViewByUser.replace(/\s/g, "") == "WaitingforBLorAWB") &&
      options.Data.RoleName.replace(/\s/g, "") != "EMCSPPJK"
    )
      if (Boolean($("#IsImexUser").val()) == true) {
        btnEdit = '<button type="button" class="btn-action btn-amber edit with-tooltip" tooltip-data="RFC"><i class="fa fa-exchange"></i></button>';
      }
  }

  //if (options.Delete == true && options.Data.status === 'Draft')
  //    btn.push('<button type="button" class="btn btn-danger remove" title="Delete"><i class="fa fa-trash-o"></i></button>');
  ////if (options.Info == true)
  btnPreview = '<button type="button"  class="btn-action btn-blue info with-tooltip" tooltip-data="View"><i class="fa-solid fa-eye"></i></button>';

  /*btn.push('</div>');*/

  return ['<div class="btn-group">', btnEdit, btnPreview, "</div>"].join(" ");
  /*return btn.join('');*/
}

operateFormatter.DEFAULTS = {
  Add: false,
  Edit: false,
  Delete: false,
  Info: false,
  View: false,
  History: false,
};

window.operateEvents = {
  "click .info": function (e, value, row, index) {
    location.href = "/EMCS/BlAwbView?Id=" + parseInt(row.IdCl);
  },
  "click .edit": function (e, value, row, index) {
    location.href = "/EMCS/RFCBlAwb?Id=" + row.IdCl + "&rfc=true";
  },
};

//function deleteThis(id) {
//    $.ajax({
//        type: "POST",
//        url: myApp.root + 'Master/EmailRecipientManagementDeleteById',
//        beforeSend: function () { $('.fixed-table-toolbar').hide(); $('.fixed-table-loading').show(); },
//        complete: function () { $('.fixed-table-toolbar').show(); $('.fixed-table-loading').hide(); },
//        data: { EmailRecipientId: id },
//        dataType: "json",
//        success: function (d) {
//            if (d.Msg != undefined) {
//                sAlert('Success', d.Msg, 'success');
//            }

//            $("[name=refresh]").trigger('click');
//        },
//        error: function (jqXHR, textStatus, errorThrown) {
//            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
//        }
//    });

//};

//$(function () {
//    $.ajaxSetup({ cache: false });
//    $("a[data-modal]").on("click", function (e) {
//        $('#myModalContent').load(this.href, function () {
//            $('#myModalPlace').modal({
//                keyboard: true
//            }, 'show');

//            bindForm(this);
//        });
//        return false;
//    });

//});

//function bindForm(dialog) {
//    $('form', dialog).submit(function () {
//        $('#progress').show();
//        $.ajax({
//            url: this.action,
//            type: this.method,
//            data: $(this).serialize(),
//            success: function (result) {

//                if (result.Status == 0) {
//                    if (result.Msg != undefined) sAlert('Success', result.Msg, 'success');
//                    $('#myModalPlace').modal('hide');
//                    $('#progress').hide();
//                    $("[name=refresh]").trigger('click');
//                }
//                else {
//                    if (result.Msg != undefined) sAlert('Failed', result.Msg, 'error');
//                    $('#progress').hide();
//                }
//            }
//        });
//        return false;
//    });
//};

//function addEmail(tableId) {
//    console.log(tableId);
//    var i = parseInt($('#' + tableId + ' tr:last').data('row')) + 1;
//    console.log(i);

//    var strTr = "<tr data-row=" + i + ">";
//    strTr += "<td><input type=\"email\" name=\"email\" id=\"email_" + i + "\" " +
//        "required=\"required\" class=\"form-control required\" " +
//        "style=\"width: 250px;\"></td>";
//    strTr += "<td><button type=\"button\" value=\"Delete\" class=\"btn-danger btn-md\" onClick='removeTr(this)' style=\"margin-left: 10px;\">Delete</button></td>";
//    strTr += "</tr>";
//    $('#' + tableId + ' tr:last').after(strTr);
//}

//function removeTr(obj) {
//    event.preventDefault();
//    $(obj).parent().parent().remove();

//}

// *********************************************************************************************************

$("#StatusViewByUser").select2({
    placeholder: "Status",
    minimumResultsForSearch: Infinity,
    allowClear: true,
});
$(".select2-selection--single").css("height", "100%");
$(".select2-selection__rendered").css("word-wrap", "break-word");
$(".select2-selection__rendered").css("text-overflow", "ellipsis");
$(".select2-selection__rendered").css("white-space", "normal");
$(".select2-selection__rendered").css("font-size", "14px");
