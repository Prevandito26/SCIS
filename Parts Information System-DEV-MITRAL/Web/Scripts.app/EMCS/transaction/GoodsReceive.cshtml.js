$table = $("#TblGoodReceive");
$searchInput = $("#txtSearchData").val();

window.operateEvents = {
  //'click .edit': function (e, value, row, index) {
  //    location.href = "/emcs/EditGRForm/" + row.Id;
  //},
  "click .edit": function (e, value, row, index) {
    if (this.value == "rfc") location.href = "/emcs/EditGRForm?id=" + row.Id + "&rfc=true";
    else location.href = "/emcs/EditGRForm?id=" + row.Id;
  },
  "click .preview": function (e, value, row, index) {
    location.href = "/emcs/PreviewGR/" + row.Id;
  },
  "click .remove": function (e, value, row, index) {
    swalfire.question({
      title: "DELETE CONFIRMATION",
      body: "Are you sure want to delete this data?",
    }).then(result => {
      if (result.value) {
        return deleteThis(row.Id);
      }
      return false;
    });
  },
  // "click .remove": function (e, value, row, index) {
  //   swal(
  //     {
  //       title: "Are you sure want to delete this data?",
  //       type: "warning",
  //       showCancelButton: true,
  //       confirmButtonColor: "#F56954",
  //       confirmButtonText: "Yes",
  //       cancelButtonText: "No",
  //       closeOnConfirm: false,
  //       closeOnCancel: true,
  //     },
  //     function (isConfirm) {
  //       if (isConfirm) {
  //         sweetAlert.close();
  //         return deleteThis(row.Id);
  //       }
  //     }
  //   );
  // },
};

function deleteThis(id) {
  $.ajax({
    type: "POST",
    url: myApp.root + "EMCS/RemoveGR",
    beforeSend: function () {
      $(".fixed-table-toolbar").hide();
      $(".fixed-table-loading").show();
    },
    complete: function () {
      $(".fixed-table-toolbar").show();
      $(".fixed-table-loading").hide();
    },
    data: { Id: id },
    dataType: "json",
    success: function (d) {
      const __message = "Data Has Been Deleted"; //d.Msg || 
      swalfire.success2({ title: "DELETED !", body: __message });
      $("[name=refresh]").trigger("click");
    },
    error: function (jqXHR, textStatus, errorThrown) {
      swalfire.error({ title: "ERROR !", body: jqXHR.status + " " + jqXHR.statusText });
    },
  });
}

function formatterGR(data, row, index) {
  var btnEdit = "";
  var btnDelete = "";
  var btnPreview = "";
  if (row.Status === "Draft" || row.Status === "Revise") {
    btnEdit = "<button class='btn-action btn-amber edit with-tooltip' tooltip-data='Edit'><i class='fa-solid fa-pen-to-square'></i></button>";
    btnDelete = "<button class='btn-action btn-red remove delete with-tooltip' tooltip-data='Delete'><i class='fa-solid fa-trash-can'></i></button>";
  } else if (row.Status === "Approve" && row.PendingRFC == 0) {
    if (row.RoleID == 26 || row.RoleID == 15) {
      btnEdit = "";
    } else {
      if (Boolean($("#IsImexUser").val()) == true) {
        btnEdit =
          "<button class='btn-action btn-amber edit with-tooltip' value='rfc' tooltip-data='RFC'><i class='fa-solid fa-pen-to-square'></i></button>";
      }
    }

    btnPreview = "<button class='btn-action btn-blue preview with-tooltip' tooltip-data='Preview'><i class='fa-solid fa-eye'></i></button>";
  } else {
    btnPreview = "<button class='btn-action btn-blue preview with-tooltip' tooltip-data='Preview'><i class='fa-solid fa-eye'></i></button>";
  }
  return ["<div class='btn-group'>", btnEdit, btnDelete, btnPreview, "</div>"].join(" ");
}

var columnList = [
  // {
  //   field: "",
  //   title: "No",
  //   halign: "center",
  //   align: "center",
  //   class: "text-nowrap",
  //   formatter: runningFormatter,
  //   sortable: true,
  // },
  {
    field: "Id",
    title: "Action",
    halign: "center",
    align: "center",
    class: "text-nowrap",
    events: operateEvents,
    formatter: formatterGR,
    sortable: true,
  },
  {
    field: "GrNo",
    title: "GR No",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "PicName",
    title: "PIC Name",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "PhoneNumber",
    title: "Phone Number",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "NopolNumber",
    title: "Nopol Number",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "KtpNumber",
    title: "KTP Number",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "SimNumber",
    title: "SIM Number",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  /*{
    field: "SimNumber",
    title: "SIM Number",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },*/
  {
    field: "EstimationTimePickup",
    title: "ETP",
    halign: "center",
    align: "center",
    class: "text-nowrap",
    formatter: function (data, row, index) {
      if (data == null) {
        data = "/Date(1661884200000)/";
      }
      return moment(data).format("DD MMM YYYY");
    },
    sortable: true,
  },
  {
    field: "Status",
    title: "Status",
    halign: "center",
    align: "center",
    class: "text-nowrap",
    sortable: true,
    formatter: function (data, row, index) {
      return row.StatusViewByUser;
    },
  },
  {
    field: "PickupDate",
    title: "ATP",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    visible: false,
    sortable: true,
  },
];

$(function () {
  $table.bootstrapTable({
    cache: false,
    url: "/Emcs/GetGrList",
    pagination: true,
    search: false,
    striped: true,
    clickToSelect: false,
    sidePagination: "server",
    showColumns: false,
    searchOnEnterKey: true,
    sortOrder: "DESC",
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
      //return res.messages
    },
    formatNoMatches: function () {
      return '<span class="noMatches"> No data Match! </span>';
    },
    columns: columnList,
  });

    $("#dropdownMenuLink").insertAfter($("button[name=refresh]"));
    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
});

function searchData() {
    GrNo = $("#GrNo").val() === null || $("#GrNo").val() === "" ? "" : $("#GrNo").val().toString();
    PicName = $("#PicName").val() === null || $("#PicName").val() === "" ? "" : $("#PicName").val().toString();
    PhoneNumber = $("#PhoneNumber").val() === null || $("#PhoneNumber").val() === "" ? "" : $("#PhoneNumber").val().toString();
    NopolNumber = $("#NopolNumber").val() === null || $("#NopolNumber").val() === "" ? "" : $("#NopolNumber").val().toString();
    KtpNumber = $("#KtpNumber").val() === null || $("#KtpNumber").val() === "" ? "" : $("#KtpNumber").val().toString();
    SimNumber = $("#SimNumber").val() === null || $("#SimNumber").val() === "" ? "" : $("#SimNumber").val().toString();
    EstimationTimePickup = $("#EstimationTimePickup").val() === null || $("#EstimationTimePickup").val() === "" ? "" : moment($("#EstimationTimePickup").val()).format("YYYY-MM-DD");
    Status = $("#Status").val() === null || $("#Status").val() === "" ? "" : $("#Status").val().toString();

    $('#modalFilterIndex').modal('toggle');

    $table.bootstrapTable('refresh', { url: "/EMCS/GetGrList?GrNo=" + GrNo + "&PicName=" + PicName + "&PhoneNumber=" + PhoneNumber + "&NopolNumber=" + NopolNumber + "&KtpNumber=" + KtpNumber + "&SimNumber=" + SimNumber + "&EstimationTimePickup=" + EstimationTimePickup + "&Status=" + Status });
}

$("#Status").select2({
    placeholder: "Status",
    minimumResultsForSearch: Infinity,
    allowClear: true,
});
$(".select2-selection--single").css("height", "100%");
$(".select2-selection__rendered").css("word-wrap", "break-word");
$(".select2-selection__rendered").css("text-overflow", "ellipsis");
$(".select2-selection__rendered").css("white-space", "normal");
$(".select2-selection__rendered").css("font-size", "14px");