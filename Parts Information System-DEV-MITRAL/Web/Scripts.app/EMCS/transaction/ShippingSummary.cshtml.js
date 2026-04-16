var $table = $("#tableSS");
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
    //{
    //    field: "IdCargo",
    //    title: "IdCargo",
    //    sortable: true,
    //    visiable : false
    //},
    {
      field: "SsNo",
      title: "Ss No.",
      sortable: true,
    },
    {
      field: "ClNo",
      title: "CL No.",
      sortable: true,
    },
    {
      field: "CreateDate",
      title: "Date",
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
      field: "CreateBy",
      title: "PreparedBy",
      sortable: true,
    },
    {
      field: "CiplNo",
      title: "Referrence",
      sortable: true,
    },
    {
      field: "ConsigneeName",
      title: "Consignee Name.",
      sortable: true,
    },
    {
      field: "ConsigneeAddress",
      title: "Consignee Address.",
      sortable: true,
    },
    {
      field: "SoldToName",
      title: "Sold To Name.",
      sortable: true,
    },
    {
      field: "SoldToAddress",
      title: "Sold To Address.",
      sortable: true,
    },
    {
      field: "TotalPackage",
      title: "Total Package.",
      sortable: true,
    },
    {
      field: "TotalVolume",
      title: "Total Amount.",
      sortable: true,
    },
    //{
    //    field: "Category",
    //    title: "Category",
    //    sortable: true,
    //    class: "text-nowrap"
    //}, {
    //    field: "ConsingeeName",
    //    title: "ConsingeeName",
    //    sortable: true,
    //    class: "text-nowrap"
    //},
  ];
        

  $table.bootstrapTable({
    url: "/EMCS/GetShippingSummary",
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

  //window.pis.table({
  //    objTable: $table,
  //    //urlSearch: '/Json/Transaction/Table.json',
  //    //urlPaging: '/Json/Transaction/Table.json',
  //    autoLoad: true
  //});
  //$("#mySearch").insertBefore($("[name=refresh]"));
    $("#dropdownMenuLink").insertAfter($("div[title=Columns]"));
    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
});

function searchData() {
    SsNo = $("#SsNo").val() === null || $("#SsNo").val() === "" ? "" : $("#SsNo").val().toString();
    ClNo = $("#ClNo").val() === null || $("#ClNo").val() === "" ? "" : $("#ClNo").val().toString();
    CreateDate = $("#CreateDate").val() === null || $("#CreateDate").val() === "" ? "" : moment($("#CreateDate").val()).format("YYYY-MM-DD");
    CreateBy = $("#CreateBy").val() === null || $("#CreateBy").val() === "" ? "" : $("#CreateBy").val().toString();
    CiplNo = $("#CiplNo").val() === null || $("#CiplNo").val() === "" ? "" : $("#CiplNo").val().toString();
    ConsigneeName = $("#ConsigneeName").val() === null || $("#ConsigneeName").val() === "" ? "" : $("#ConsigneeName").val().toString();
    ConsigneeAddress = $("#ConsigneeAddress").val() === null || $("#ConsigneeAddress").val() === "" ? "" : $("#ConsigneeAddress").val().toString();
    SoldToName = $("#SoldToName").val() === null || $("#SoldToName").val() === "" ? "" : $("#SoldToName").val().toString();
    SoldToAddress = $("#SoldToAddress").val() === null || $("#SoldToAddress").val() === "" ? "" : $("#SoldToAddress").val().toString();
    TotalPackage = $("#TotalPackage").val() === null || $("#TotalPackage").val() === "" ? "" : $("#TotalPackage").val().toString();
    TotalVolume = $("#TotalVolume").val() === null || $("#TotalVolume").val() === "" ? "" : $("#TotalVolume").val().toString();

    $('#modalFilterIndex').modal('toggle');

    $table.bootstrapTable('refresh', { url: "/EMCS/GetShippingSummary?SsNo=" + SsNo + "&ClNo=" + ClNo + "&CreateDate=" + CreateDate + "&CreateBy=" + CreateBy + "&CiplNo=" + CiplNo + "&ConsigneeName=" + ConsigneeName + "&ConsigneeAddress=" + ConsigneeAddress + "&SoldToName=" + SoldToName + "&SoldToAddress=" + SoldToAddress + "&TotalPackage=" + TotalPackage + "&TotalVolume=" + TotalVolume, });
}

//function get_SIdocumentlist() {

//    $.ajax({
//        url: '/EMCS/GetSIList',
//        type: 'Get',
//        cache: false,
//        async: false,
//        success: function (data, response) {
//            return data;
//        },

//        error: function (e) {
//            Swal.fire({
//                type: 'error',
//                title: 'Oops...',
//                text: 'Something went wrong! Fail Get Data',
//            })
//        }

//    })

//}

function operateFormatter(options) {
  var btn = [];
  btn.push('<div class="flex gap-x-1.5 items-center">');
  //if (options.Add == true)
  //    btn.push('<button type="button" class="btn btn-success new" title="Add"><i class="fa-solid fa-circle-plus"></i></button>')
  //if (options.Edit == true && options.Data.status === 'Draft')
  //    btn.push('<button type="button" class="btn btn-primary edit" title="Edit"><i class="fa-solid fa-pen-to-square"></i></button>');
  //if (options.Delete == true && options.Data.status === 'Draft')
  //    btn.push('<button type="button" class="btn btn-danger remove" title="Delete"><i class="fa-solid fa-trash-can"></i></button>');
  ////if (options.Info == true)
  btn.push('<button type="button"  class="btn-action btn-blue info with-tooltip" tooltip-data="Info"><i class="fa-solid fa-eye"></i></button>');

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
};

window.operateEvents = {
  "click .info": function (e, value, row, index) {
    var string = "si";
    var cargoid = row.Id;
    window.location.href = "/EMCS/ShippingSummaryView?cargoid=" + cargoid;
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
