var $table = $("#tableNpePeb");
var $AllowDelete = $("#AllowDelete").val();
var $AllowUpdate = $("#AllowUpdate").val();

$(function () {
  var columns = [
    {
      field: "Id",
      title: "Action",
      align: "center",
      class: "text-nowrap",
      sortable: true,
      width: "125",
      formatter: function (data, row, index) {
        return operateFormatter({ Edit: Boolean($AllowUpdate), Delete: Boolean($AllowDelete), Data: row });
      },
      events: operateEvents,
    },
    {
      field: "RegistrationNumber",
      title: "No Pen.",
      sortable: true,
    },
    {
      field: "AjuNumber",
      title: "Aju Number.",
      sortable: true,
    },
    {
      field: "ClNo",
      title: "CL No.",
      sortable: true,
    },
    {
      field: "AjuDate",
      title: "AjuDate",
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
      field: "NpeNumber",
      title: "NpeNumber",
      sortable: true,
    },
    {
      field: "NpeDate",
      title: "NpeDate.",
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
    //{
    //    field: "PebNumber",
    //    title: "PebNumber.",
    //    sortable: true
    //},
    {
      field: "PassPabeanOffice",
      title: "PassPabeanOffice.",
      sortable: true,
    },
    {
      field: "Valuta",
      title: "Type Of Currency(Valuta).",
      sortable: true,
    },
    {
      field: "StatusViewByUser",
      title: "Status",
      sortable: true,
    },
  ];
        

  $table.bootstrapTable({
    url: "/EMCS/GetNpePebList",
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
    RegistrationNumber = $("#RegistrationNumber").val() === null || $("#RegistrationNumber").val() === "" ? "" : $("#RegistrationNumber").val().toString();
    AjuNumber = $("#AjuNumber").val() === null || $("#AjuNumber").val() === "" ? "" : $("#AjuNumber").val().toString();
    ClNo = $("#ClNo").val() === null || $("#ClNo").val() === "" ? "" : $("#ClNo").val().toString();
    AjuDate = $("#AjuDate").val() === null || $("#AjuDate").val() === "" ? "" : moment($("#AjuDate").val()).format("YYYY-MM-DD");
    NpeNumber = $("#NpeNumber").val() === null || $("#NpeNumber").val() === "" ? "" : $("#NpeNumber").val().toString();
    NpeDate = $("#NpeDate").val() === null || $("#NpeDate").val() === "" ? "" : moment($("#NpeDate").val()).format("YYYY-MM-DD");
    PassPabeanOffice = $("#PassPabeanOffice").val() === null || $("#PassPabeanOffice").val() === "" ? "" : $("#PassPabeanOffice").val().toString();
    Valuta = $("#Valuta").val() === null || $("#Valuta").val() === "" ? "" : $("#Valuta").val().toString();
    StatusViewByUser = $("#StatusViewByUser").val() === null || $("#StatusViewByUser").val() === "" ? "" : $("#StatusViewByUser").val().toString();

    $('#modalFilterIndex').modal('toggle');

    $table.bootstrapTable('refresh', { url: "/EMCS/GetNpePebList?RegistrationNumber=" + RegistrationNumber + "&AjuNumber=" + AjuNumber + "&ClNo=" + ClNo + "&AjuDate=" + AjuDate + "&NpeNumber=" + NpeNumber + "&NpeDate=" + NpeDate + "&PassPabeanOffice=" + PassPabeanOffice + "&Valuta=" + Valuta + "&StatusViewByUser=" + StatusViewByUser, });
}

function operateFormatter(options) {
  var btnEdit = "";
  var btnPreview = "";
  //btn.push('<div class="btn-group">');
  if (options.Data.StatusViewByUser != null && options.Data.StatusViewByUser != "") {
    if (
      options.Edit == true &&
      options.Data.PendingRFC == 0 &&
      (options.Data.StatusViewByUser.replace(/\s/g, "") == "WaitingforNPE&PEB" ||
        options.Data.StatusViewByUser.replace(/\s/g, "") == "WaitingNPE&PEBapproval" ||
        options.Data.StatusViewByUser.replace(/\s/g, "") == "WaitingapprovaldraftPEB" ||
        options.Data.StatusViewByUser.replace(/\s/g, "") == "Finish" ||
        options.Data.StatusViewByUser.replace(/\s/g, "") == "WaitingforBLorAWB" ||
        options.Data.StatusViewByUser.replace(/\s/g, "") == "BLorAWBneedrevision")
    )
      if (Boolean($("#IsImexUser").val()) == true) {
        btnEdit = '<button type="button" class="btn-action btn-amber edit with-tooltip" tooltip-data="RFC"><i class="fa fa-exchange"></i></button>';
      }
  }
  btnPreview = '<button type="button" class="btn-action btn-blue info with-tooltip" tooltip-data="View"><i class="fa-solid fa-eye""></i></button>';
  //btn.push('</div>');
  return ['<div class="btn-group">', btnEdit, btnPreview, "</div>"].join(" ");
  //return btn.join('');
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
  "click .info": function (e, data, row, index) {
    //var page = "cargo";
    //location.href = "/EMCS/ShowNpePeb?page=" + page + "&Id=" + row.IdCl;
    location.href = "/EMCS/ViewPebNpe?Id=" + parseInt(row.IdCl) + "&IdNpePeb=" + row.Id;
  },
  "click .edit": function (e, value, row, index) {
    location.href = "/EMCS/CreatePebNpe?Id=" + row.IdCl + "&rfc=true";
  },
};

$.ajax({
    url: "/emcs/GetLastestCurrency",
    success: function (data) {
        console.log(data);
        var array = new Array();

        array.push({ id: "IDR", text: "IDR" });
        $.each(data.data, function (index, element) {
            array.push({ id: element.Id, text: element.Text });
        });

        $("#Valuta").select2({
            data: array,
            placeholder: "Type Of Currency",
            minimumResultsForSearch: Infinity,
            allowClear: true,
        });
        $(".select2-selection--single").css("height", "100%");
        $(".select2-selection__rendered").css("word-wrap", "break-word");
        $(".select2-selection__rendered").css("text-overflow", "ellipsis");
        $(".select2-selection__rendered").css("white-space", "normal");
        $(".select2-selection__rendered").css("font-size", "14px");
    },
});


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