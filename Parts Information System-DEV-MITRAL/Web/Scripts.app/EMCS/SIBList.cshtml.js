var $tableSIB = $("#tableSIB");
var visibleTools = AllowUpdate === "True" || AllowDelete === "True" ? false : true;

function editRow(target) {
  $tableSIB.datagrid("beginEdit", target, "abc");
}

$(".sidebar-toggle").on("click", function () {
  setTimeout(function () {
    $(".easyui-tabs").tabs("resize");
    $tableSIB.datagrid("resize");
  }, 400);
});

function cancelrow(target) {
  $tableSIB.datagrid("cancelEdit", target);
  $tableSIB.datagrid("reload", target);
}

function getDataByIndex(index) {
  var data = $tableSIB.datagrid("getRows")[index];
  return data;
}

function doDelete(index) {
  var dataRow = getDataByIndex(index);
  $.ajax({
    url: "/Master/DeleteSIB",
    type: "POST",
    data: { ID: dataRow.ID },
    success: function (resp) {
      // var type = resp.status ? "success" : "error";
      // Swal.fire("Action Status", resp.msg, type);
      if (resp.status) {
        swalfire.success2({ title: "DELETED !", body: resp.msg });
      } else {
        swalfire.error({ title: "ERROR !", body: resp.msg });
      }
      $tableSIB.edatagrid("reload");
    },
    error: function (err) {
      swalfire.error({ title: "ERROR !", body: err.msg });
    },
  });
}

function deleteRow(target) {
  swalfire.question({
    title: "DELETE CONFIRMATION",
    body: "Are you sure want to delete this data?",
  }).then(result => {
    if (result.value) {
      return doDelete(target);
    }
  });
}

function ActionFormatter(data, row, index) {
  var htm = "<div class='btn-group'>";
  if (AllowUpdate === "True") {
    htm += "<button class='btn-action btn-red delete with-tooltip' tooltip-data='Delete' onClick='deleteRow(" + index + ");'><i class='fa fa-times'></i></button>&nbsp;";
  }

  if (AllowDelete === "True") {
    htm += "<button class='btn-action btn-amber edit-item with-tooltip' tooltip-data='Edit' onClick='editRow(" + index + ");'><i class='fa fa-edit'></i></button>";
  }

  htm += "</div>";
  return htm;
}

function searchTable() {
  var search = $("#search_field_material").val();
  $tableSIB.datagrid("load", {
    search: $.trim(search),
  });
  $tableSIB.datagrid("resize");
}

// $.extend($.fn.datagrid.defaults.editors, {
//   tools: {
//     init: function (container, options) {
//       var htm = "<div style='width:100%;' class='text-center'>";
//       htm += "<button class='btn btn-default btn-xs remove btn-remove-item'><i class='fa fa-undo-alt'></i></button>&nbsp;";
//       htm += "<button class='btn btn-success btn-xs save btn-save-item'><i class='fa fa-check-circle'></i></button>";
//       htm += "</div>";
//       var input = $(htm).appendTo(container);
//       return input;
//     },
//     destroy: function (target) {
//       $(target).remove();
//     },
//     getValue: function (target) {
//       return $(target).val();
//     },
//     setValue: function (target, value) {
//       $(target).val(value);
//     },
//     resize: function (target, width) {
//       $(target)._outerWidth(width);
//     },
//   },
// });

var $table = $("#tableSIB");
var $searchInput = $("#txtSearchData").val();
var $AllowDelete = $("#AllowDelete").val();
var $AllowUpdate = $("#AllowUpdate").val();

Dropzone.autoDiscover = false;

var myDropzone = new Dropzone("#FormUploadSIB", {
  // Make the bodyFormUpload a dropzone
  url: "/EMCS/UploadSIB", // Set the url
  thumbnailHeight: 100,
  thumbnailWeight: 100,
  timeout: "80000",
  method: "POST",
  dictDefaultMessage: "<h4>Drop the Import File Here or Click this Section for Browse the Import File.</h4>",
  acceptedFiles: ".xlsx",
  filesizeBase: 1024,
  autoProcessQueue: true,
  maxFiles: 1,
  maxFilesize: 100, // MB
  parallelUploads: 1,
  previewTemplate: $("#template-dropzone").html(),
  uploadMultiple: false,
  //previewsContainer: "#FormUploadMaterial", // Define the container to display the previews
  //clickable: ".fileinput-button" // Define the element that should be used as click trigger to select files.
});

myDropzone.on("addedfile", function (file) {
  // Hookup the start button
  $("#actions .start").on("click", function () {
    myDropzone.enqueueFile(file);
  });
  $("#placeholderUpload").hide();
});

myDropzone.on("totaluploadprogress", function (progress) {
  $("#total-progress .progress-bar").css("width", progress + "%");
  $("#progressPercent").html(progress + "%");
});

myDropzone.on("sending", function (file, xhr, formData) {
  // Show the total progress bar when upload starts
  $("#total-progress").css("opacity", 1);
  // And disable the start button
  $("#actions .delete").attr("disabled", "disabled");
  $(".start").attr("disabled", "disabled");
});

myDropzone.on("complete", function (resp) {
  if (resp.status === "success") {
    var respText = resp.xhr.response;
    var respData = JSON.parse(respText);
    console.log(respData);

    $("#actions .delete").prop("disabled", false);
    // var type = respData.status ? "success" : "error";
    // Swal.fire("Upload Status", respData.msg, type);
    if (respData.status) {
      swalfire.success({ title: "SUCCESS !", body: respData.msg });
    } else {
      swalfire.error({ title: "ERROR !", body: respData.msg });
    }
    // debugger;
    $("[name=refresh]").trigger("click");
    //location.reload();
  }
});

myDropzone.on("queuecomplete", function (progress) {
  $("#total-progress").css("opacity", "0");
  setTimeout(function () {
    myDropzone.removeAllFiles(true);
  }, 400);
});

$("#actions .start").on("click", function () {
  myDropzone.enqueueFiles(myDropzone.getFilesWithStatus(Dropzone.QUEUED));
});

$("#actions .cancel").on("click", function () {
  myDropzone.removeAllFiles(true);
  $("#placeholderUpload").hide();
});

//--------------------------//

function operateFormatter(options) {
  var btn = [];

  btn.push('<div class="btn-group">');
  if (options.Edit === true)
    btn.push('<button type="button" class="btn-action btn-amber edit with-tooltip" tooltip-data="Edit"><i class="fa fa-edit"></i></button>');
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
};

function deleteThis(id) {
  $.ajax({
    type: "POST",
    url: myApp.root + "EMCS/MenuDeleteById",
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
      if (d.Msg != undefined) {
        swalfire.success2({ title: "DELETED !", body: d.Msg });
      }

      $("[name=refresh]").trigger("click");
    },
    error: function (jqXHR, textStatus, errorThrown) {
      swalfire.error({ title: "ERROR !", body: jqXHR.status + " " + jqXHR.statusText });
    },
  });
}

window.operateEvents = {
  "click .edit": function (e, value, row, index) {
    $(".editRecord")
      .attr("href", "/emcs/IncotermsEdit/" + row.ID)
      .trigger("click");
    //$(".editRecord").attr('href', '/master/MenuEdit/' + row.ID).trigger('click');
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
  //         return deleteThis(row.ID);
  //       }
  //     }
  //   );
  // },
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
};

var columnList = [
  //{
  //    field: 'ID',
  //    title: 'Actions',
  //    halign: 'center',
  //    align: 'center',
  //    class: 'text-nowrap',
  //    formatter: operateFormatter({ Edit: Boolean($AllowUpdate), Delete: Boolean($AllowDelete) }),
  //    events: operateEvents,
  //    sortable: true
  //},
  {
    field: "ReqNumber",
    title: "Req Number",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "DlrWO",
    title: "DlrWO",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "DlrClm",
    title: "DlrClm",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "SvcClm",
    title: "SvcClm",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "PartNo",
    title: "Part No",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "SerialNumber",
    title: "Serial Number",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "Description",
    title: "Description",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "DlrCode",
    title: "DlrCode",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "UnitPrice",
    title: "Unit Price",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "Currency",
    title: "Currency",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "Qty",
    title: "Quantity",
    halign: "center",
    align: "center",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "CreateBy",
    title: "Create By",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "CreateDate",
    title: "Create Date",
    halign: "center",
    align: "left",
    class: "text-nowrap",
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
];

function bindForm(dialog) {
  $("form", dialog).submit(function () {
    console.log($(this).serialize());
    $("#progress").show();
    $.ajax({
      url: this.action,
      type: this.method,
      data: $(this).serialize(),
      success: function (result) {
        if (result.Status == 0) {
          if (result.Msg != undefined) swalfire.success({ title: "SUCCESS !", body: result.msg });
          $("#myModalPlace").modal("hide");
          $("#progress").hide();
          $("[name=refresh]").trigger("click");
        } else {
          if (result.Msg != undefined) swalfire.error({ title: "FAILED !", body: result.msg });
          $("#progress").hide();
        }
      },
    });
    return false;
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

$(function () {
  $table.bootstrapTable({
    cache: false,
    pagination: true,
    search: true,
    striped: true,
    clickToSelect: false,
    sidePagination: "server",
    showColumns: false,
    toolbar: ".toolbar",
    searchOnEnterKey: true,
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
      return '<span class="noMatches">No Data Found</span>';
    },
    columns: columnList,
  });

  
    $("#dropdownMenuLink").insertAfter($("button[name=refresh]"));
    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));

    var ReqNumber = "";
    var DlrWO = "";
    var DlrClm = "";
    var SvcClm = "";
    var PartNo = "";
    var SerialNumber = "";
    var Description = "";
    var DlrCode = "";
    var UnitPrice = "";
    var Currency = "";
    var Qty = "";
    var CreateBy = "";
    var CreateDate = "";

    reportList(ReqNumber, DlrWO, DlrClm, SvcClm, PartNo, SerialNumber, Description, DlrCode, UnitPrice, Currency, Qty, CreateBy, CreateDate)
});

function reportList(ReqNumber, DlrWO, DlrClm, SvcClm, PartNo, SerialNumber, Description, DlrCode, UnitPrice, Currency, Qty, CreateBy, CreateDate) {
    window.pis.table({
        objTable: $table,
        urlSearch: "/EMCS/MasterSIBPage?ReqNumber=" + ReqNumber + "&DlrWO=" + DlrWO + "&DlrClm=" + DlrClm + "&SvcClm=" + SvcClm + "&PartNo=" + PartNo + "&SerialNumber=" + SerialNumber + "&Description=" + Description + "&DlrCode=" + DlrCode + "&UnitPrice=" + UnitPrice + "&Currency=" + Currency + "&Qty=" + Qty + "&CreateBy=" + CreateBy + "&CreateDate=" + CreateDate,
        urlPaging: "/EMCS/MasterSIBPageXt",
        autoLoad: true,
    });
    /*window.pis.table({
        objTable: $table,
        urlSearch: "/emcs/VendorPage?Name=" + Name + "&Address=" + Address + "&Telephone=" + Telephone + "&CreateBy=" + CreateBy + "&CreateDate=" + CreateDate + "&IsManualEntry=" + IsManualEntry,
        urlPaging: "/emcs/VendorPageXt",
        autoLoad: true
    });*/

    var count = 0;

    if (count == 0) {
        var observer1 = new MutationObserver(function (mutations) {
            mutations.forEach(function (mutationRecord) {
                console.log($(".fixed-table-loading").css("display") + " obs 1");
                if ($(".fixed-table-loading").css("display") == 'none') {
                    $("#autoRefreshForEMCS").trigger("click");
                    observer1.disconnect();
                    count++;
                }
            });
        });

        var target = document.querySelector('.fixed-table-loading');
        observer1.observe(target, { attributes: true, attributeFilter: ["style"] });
        $("[name=refresh]").attr("name", "refresh1");
    }

    $("[name=refresh1]").click(function () {

        var observer2 = new MutationObserver(function (mutations) {
            mutations.forEach(function (mutationRecord) {
                console.log($(".fixed-table-loading").css("display") + " obs 2");
                if ($(".fixed-table-loading").css("display") == 'none') {
                    $("#autoRefreshForEMCS").trigger("click");
                    observer2.disconnect();
                    count++;
                }
            });
        });

        var target = document.querySelector('.fixed-table-loading');
        observer1.observe(target, { attributes: true, attributeFilter: ["style"] });

    });
}

function searchData() {
    ReqNumber = $("#ReqNumber").val() === null || $("#ReqNumber").val() === "" ? "" : $("#ReqNumber").val().toString();
    DlrWO = $("#DlrWO").val() === null || $("#DlrWO").val() === "" ? "" : $("#DlrWO").val().toString();
    DlrClm = $("#DlrClm").val() === null || $("#DlrClm").val() === "" ? "" : $("#DlrClm").val().toString();
    SvcClm = $("#SvcClm").val() === null || $("#SvcClm").val() === "" ? "" : $("#SvcClm").val().toString();
    PartNo = $("#PartNo").val() === null || $("#PartNo").val() === "" ? "" : $("#PartNo").val().toString();
    SerialNumber = $("#SerialNumber").val() === null || $("#SerialNumber").val() === "" ? "" : $("#SerialNumber").val().toString();
    Description = $("#Description").val() === null || $("#Description").val() === "" ? "" : $("#Description").val().toString();
    DlrCode = $("#DlrCode").val() === null || $("#DlrCode").val() === "" ? "" : $("#DlrCode").val().toString();
    UnitPrice = $("#UnitPrice").val() === null || $("#UnitPrice").val() === "" ? "" : $("#UnitPrice").val().toString();
    Currency = $("#Currency").val() === null || $("#Currency").val() === "" ? "" : $("#Currency").val().toString();
    Qty = $("#Qty").val() === null || $("#Qty").val() === "" ? "" : $("#Qty").val().toString();
    CreateBy = $("#CreateBy").val() === null || $("#CreateBy").val() === "" ? "" : $("#CreateBy").val().toString();
    CreateDate = $("#CreateDate").val() === null || $("#CreateDate").val() === "" ? "" : moment($("#CreateDate").val()).format("M/D/YYYY");

    $('#modalFilterIndex').modal('toggle');
    reportList(ReqNumber, DlrWO, DlrClm, SvcClm, PartNo, SerialNumber, Description, DlrCode, UnitPrice, Currency, Qty, CreateBy, CreateDate);
}

$.ajax({
    url: "/emcs/GetLastestCurrency",
    success: function (data) {
        console.log(data);
        var array = new Array();

        array.push({ id: "IDR", text: "IDR" });
        $.each(data.data, function (index, element) {
            array.push({ id: element.Id, text: element.Text });
        });

        $("#Currency").select2({
            data: array,
            placeholder: "Currency",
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