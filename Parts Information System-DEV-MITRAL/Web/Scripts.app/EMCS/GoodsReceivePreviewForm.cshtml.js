var $tableGr = $("#TblGoodReceive");

window.operateEventRight = {
  "click .download": function (e, value, row) {
    e.preventDefault();
    location.href = myApp.fullPath + "/EMCS/DownloadGrItem/" + row.Id;
    loadingAnimationHide();
  },
  "click .showDocument": function (e, value, row) {
    e.preventDefault();

    /*const url = `/Upload/EMCS/GoodsReceive/`+value;*/
    document.getElementById("framePreview").src = myApp.fullPath + "Upload/EMCS/GoodsReceive/" + row.Id + "/" + value;
    // ReSharper disable once UseOfImplicitGlobalInFunctionScope
    /*showPreviewDocument(url);*/
  },
  "click .downloadarmadadoc": function (e, value, row) {
    location.href = "/EMCS/DownloadArmadaDocument/" + row.Id;
    loadingAnimationHide();
  },
  "click .showDocumentarmadadoc": function (e, value, row) {
    $.ajax({
      url: "/EMCS/GetListArmada?IdGr=0&Id=" + row.Id + "",
      success: function (data) {
        document.getElementById("framePreview").src = myApp.fullPath + "Upload/EMCS/GoodsReceive/" + data[0].FileName;
      },
    });
  },
  "click .downloadarmadaHistory": function (e, value, row) {
    location.href = "/EMCS/DownloadArmadaDocumentHistory?FileName=" + row.FileName;
    loadingAnimationHide();
  },
  "click .showDocumentarmadaHistory": function (e, value, row) {
    $.ajax({
      url: "/EMCS/GetDocumentListOfArmada?Id=" + row.Id + "&IdShippingFleet=0",
      success: function (data) {
        document.getElementById("framePreview").src = myApp.fullPath + "Upload/EMCS/GoodsReceive/" + data[0].FileName;
      },
    });
  },
  "click .ViewDocumentList": function (e, value, row) {
    tableDocumentList(row.IdShippingFleet);
  },
};

var columns = [
  {
    field: "Id",
    visible: true,
    align: "center",
    width: "20",
    title: "No",
    formatter: runningFormatter,
  },
  {
    field: "Category",
    visible: true,
    title: "Category",
    halign: "center",
    formatter: function (data, row) {
      return data + " - " + row.CategoriItem;
    },
  },
  {
    field: "DoNo",
    visible: true,
    title: "EDI Number",
    halign: "center",
  },
  {
    field: "DaNo",
    title: "DO Reference",
    align: "left",
    halign: "center",
    valign: "center",
    sortable: true,
    class: "text-nowrap",
  },
  {
    field: "FileName",
    title: "Attachment",
    align: "center",
    valign: "center",
    halign: "center",
    sortable: true,
    events: operateEventRight,
    formatter: function (data, row) {
      if (row.FileName !== "") {
        const divOpen = "<div class='btn-group'>";
        const btnDownload = "<button class='btn-action btn-blue download with-tooltip' tooltip-data='Download' type='button'><i class='fa fa-download'></i></button>";
        const btnPreview = "<button class='btn-action btn-amber ShowDocument with-tooltip' tooltip-data='Preview' type='button'><i class='fa fa-file-pdf-o'></i></button>";
        const divClose = "</div>";
        return [divOpen, btnDownload, btnPreview, divClose].join(" ");
      } else {
        return "-";
      }
    },
    class: "text-nowrap",
  },
];

function operateFormatter(options) {
  var btn = [];
  btn.push('<div class="btn-group">');
  if (options.Add === true)
    btn.push('<button type="button" class="btn-action btn-blue new with-tooltip" tooltip-data="Add"><i class="fa-solid fa-plus"></i></button>');
  if (options.Edit === true)
    btn.push('<button type="button" class="btn-action btn-amber edit with-tooltip" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square"></i></button>');
  if (options.Upload === true)
    btn.push('<button type="button" class="btn-action btn-green upload with-tooltip" tooltip-data="Upload"><i class="fa-solid fa-upload"></i></button>');
  if (options.Delete === true)
    btn.push('<button type="button" class="btn-action btn-red remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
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
  Preview: false,
  Upload: false,
};

window.operateEvents = {
  "click .edit": function (e, value, row) {
    $(".editRecord")
      .attr("href", "/EMCS/BannerEdit/" + row.ID)
      .trigger("click");
  },
  "click .preview": function (e, value, row) {
    $(".previewImages")
      .attr("href", "/EMCS/PreviewImage/" + row.ID)
      .trigger("click");
  },
  "click .upload": function (e, value, row) {
    $(".uploadRecord")
      .attr("href", "/EMCS/BannerUpload/" + row.ID)
      .trigger("click");
  },
  "click .remove": function (e, value, row) {
    swalfire.question({
      title: "DELETE CONFIRMATION",
      body: "Are you sure want to delete this data?",
    }).then(result => {
        if (result.value) {
          return deleteThis(row.ID);
        }
    });
  },
  "click .viewarmada": function (e, value, row) {
    ViewItemTable(row.Id);
  },
};

$(function () {
  $(".js-states").select2({ width: "resolve", dropdownAutoWidth: "false" });

  //Date picker
  $("#datePicker").daterangepicker();
  $(".date").datepicker({
    container: "#boxdate",
  });

  var width = $(".select2-container--default").width() - 5;
  $(".select2-container--default").css("width", width + "px");

  $tableGr.bootstrapTable({
    url: myApp.fullPath + "EMCS/GetItemGr",
    cache: false,
    pagination: true,
    search: false,
    striped: false,
    showRefresh: true,
    queryParams: function () {
      return { Id: $("#IdGr").val() };
    },
    clickToSelect: false,
    sidePagination: "server",
    responseHandler: function (resp) {
      console.log(resp);
      var data = {};
      $.map(resp.data, function (value) {
        data[value.Key] = value.Value;
      });
      return data;
    },
    showColumns: false,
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
      return '<span class="noMatches">No data found</span>';
    },
    columns: columns,
  });

  $("#mySearch").insertBefore($("[name=refresh]"));
});

function deleteThis(id) {
  $.ajax({
    type: "POST",
    url: myApp.root + "EMCS/BannerDelete",
    beforeSend: function () {
      $(".fixed-table-toolbar").hide();
      $(".fixed-table-loading").show();
    },
    complete: function () {
      $(".fixed-table-toolbar").show();
      $(".fixed-table-loading").hide();
    },
    data: { ID: id },
    dataType: "json",
    success: function (d) {
      if (d.Msg !== undefined) {
        swalfire.success2({ title: "DELETED !", body: d.Msg });
      }

      $("[name=refresh]").trigger("click");
    },
    error: function (jqXhr) {
      swalfire.error({
        title: "ERROR !",
        body: jqXhr.status + " " + jqXhr.statusText
      });
    },
  });
}

$(function () {
  $.ajaxSetup({ cache: false });
  $("a[data-modal]").on("click", function () {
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

function ApproveGR(obj) {
  var id = $("#IdGr").val();
  $.ajax({
    url: "/EMCS/GRApprove",
    type: "POST",
    data: {
      data: {
        Id: id,
        Status: obj.Status,
        Notes: obj.Notes,
      },
      Detail: {
        ReqType: "GR",
        IdRequest: id,
        Category: obj.Category,
        Case: obj.Case,
        Causes: obj.Causes,
        Impact: obj.Impact,
        CaseDate: "20 Jan 2019",
      },
    },
    success: function () {
      swalfire.success({ 
        title: "SUCCESS !", body: "Data Has Been Confirmed" 
      }).then((result) => {
        if (result.value) {
          location.href = "/EMCS/GrList";
        }
      });
    },
  });
}

//#region Button Action
$("#BtnApprove").on("click", function () {
  swalfire.question({}).then(result => {
    if (result.value) {
      // Swal.fire({
      //   input: "textarea",
      //   allowEscapeKey: false,
      //   allowOutsideClick: false,
      //   inputPlaceholder: "Type your notes here...",
      //   inputAttributes: {
      //     "aria-label": "Type your notes here",
      //   },
      //   showCancelButton: false,
      // })
      swalfire.textarea({
        body: "Type your notes here"
      }).then((result) => {
        var notes = result.value;
        var status = "Approve";
        var idGr = $("#IdGr").val();
        var data = { Notes: notes, Status: status, IdGR: idGr };
  
        ApproveGR(data);
      });
    }
    return false;
  });
});
//#endregion

function SubmitData() {
  $.ajax({
    url: "/emcs/creategr",
    type: "POST",
    data: $("#FormGR").serialize(),
    success: function (result) {
      if (result.Status === 0) {
        if (result.Msg !== undefined) swalfire.success({ title: "SUCCESS !", body: result.Msg });
        var data = result.result;
        console.log(data);
        $("#GrNo").val(data.GrNo);
        $("#IdGr").val(data.Id);
        $("#progress").hide();
        $("[name=refresh]").trigger("click");

        var stat = $("#Status").val();
        if (stat.toLowerCase() === "submit") {
          location.href = "/emcs/grlist";
        }
      } else {
        if (result.Msg !== undefined) swalfire.error({ title: "FAILED !", body: result.Msg });
        $("#progress").hide();
      }
      return false;
    },
  });
}

function bindForm(dialog) {
  $("form", dialog).submit(function () {
    $("#progress").show();
    $.ajax({
      url: this.action,
      type: this.method,
      data: $(this).serialize(),
      success: function (result) {
        if (result.Status === 0) {
          if (result.Msg !== undefined) swalfire.success({ title: "SUCCESS !", body: result.Msg });
          $("#myModalPlace").modal("hide");
          $("#progress").hide();
          $("[name=refresh]").trigger("click");
        } else {
          if (result.Msg !== undefined) swalfire.error({ title: "FAILED !", body: result.Msg });
          $("#progress").hide();
        }
      },
    });
    return false;
  });
}

function ShowModal() {
  $("#myModal").modal("show");
}

$(document).ready(function () {
  $(".date").datepicker({
    autoclose: true,
    format: "dd M yyyy",
  });
  $("form").removeData("validator");
  $("form").removeData("unobtrusiveValidation");
  $.validator.unobtrusive.parse("form");
});
