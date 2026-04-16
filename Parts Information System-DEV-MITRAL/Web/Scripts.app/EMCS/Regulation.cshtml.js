var $table = $("#tableRegulation");

$(function () {
  $(".js-states").select2({ width: "resolve", dropdownAutoWidth: "false" });

  //Date picker
  $("#datePicker").daterangepicker();
  $(".date").datepicker({
    container: "#boxdate",
  });

  var width = $(".select2-container--default").width() - 5;
  $(".select2-container--default").css("width", width + "px");

  $table.bootstrapTable({
    cache: false,
    pagination: true,
    search: false,
    striped: true,
    clickToSelect: false,
    reorderableColumns: true,
    toolbar: ".toolbar",
    toolbarAlign: "left",
    sidePagination: "server",
    showColumns: false,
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
    //fixedColumns: true,
    //fixedNumber: '5',
    formatNoMatches: function () {
      return '<span class="noMatches">No Data Found</span>';
    },
    columns: [
      {
        field: "Id",
        title: "Action",
        align: "center",
        formatter: operateFormatter,
        events: operateEvents,
      },
      {
        class: "text-nowrap",
        title: "Instansi / Kementrian / Lembaga",
        field: "Instansi",
        width: 250,
        halign: "center",
      },
      {
        class: "text-nowrap",
        title: "Nomor",
        field: "Nomor",
        width: 100,
        halign: "center",
      },
      {
        class: "text-nowrap",
        title: "Jenis Regulasi",
        field: "RegulationType",
        width: 100,
        halign: "center",
      },
      {
        class: "text-nowrap",
        title: "Kategori",
        field: "Category",
        width: 100,
        halign: "center",
      },
      {
        class: "text-nowrap",
        title: "Referensi",
        field: "Reference",
        width: 100,
        halign: "center",
      },
      {
        class: "text-nowrap",
        title: "Deskripsi",
        field: "Description",
        width: 100,
        halign: "center",
      },
      {
        class: "text-nowrap",
        title: "Nomor Regulasi",
        field: "RegulationNo",
        width: 100,
        align: "left",
        halign: "center",
      },
      {
        title: "Tanggal Penetapan",
        align: "center",
        formatter: function (data, row) {
          return dateFormatterCAT(row.TanggalPenetapan);
        },
      },
      {
        title: "Tanggal Diundangkan",
        align: "center",
        formatter: function (data, row) {
          return dateFormatterCAT(row.TanggalDiUndangkan);
        },
      },
      {
        title: "Tanggal Berlaku",
        align: "center",
        formatter: function (data, row) {
          return dateFormatterCAT(row.TanggalBerlaku);
        },
      },
      {
        title: "Tanggal Berakhir",
        align: "center",
        formatter: function (data, row) {
          return dateFormatterCAT(row.TanggalBerakhir);
        },
      },
      {
        class: "text-nowrap",
        title: "Keterangan",
        field: "Keterangan",
        width: 100,
        halign: "center",
      },
      {
        class: "text-nowrap",
        title: "File Name",
        field: "Files",
        width: 100,
        halign: "center",
      },
    ],
  });

  window.pis.table({
    objTable: $table,
    urlSearch: "/emcs/RegulationPage",
    urlPaging: "/emcs/RegulationPageXt",
    autoLoad: true,
  });
  //$("#mySearch").insertBefore($("[name=refresh]"));
  $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
});

function operateFormatter(e, value, row) {
  console.log(row);
  var btn = [];
  btn.push('<div class="flex gap-x-1.5 items-center">');
  btn.push('<button type="button" class="btn-action btn-amber edit with-tooltip" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square"></i></button>');
  btn.push('<button type="button" class="btn-action btn-blue preview with-tooltip" tooltip-data="Preview"><i class="fa-solid fa-eye"></i></button>');
  if (row.Files !== "") {
    btn.push('<button type="button" class="btn-action btn-green download with-tooltip" tooltip-data="Download"><i class="fa-solid fa-download"></i></button>');
  }
  btn.push('<button type="button" class="btn-action btn-blue upload with-tooltip" tooltip-data="Upload"><i class="fa-solid fa-upload"></i></button>');
  btn.push('<button type="button" class="btn-action btn-red remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
  btn.push("</div>");
  return btn.join(" ");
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
      .attr("href", "/EMCS/RegulationEdit/" + row.Id)
      .trigger("click");
  },
  "click .preview": function (e, value, row) {
    e.preventDefault();
    var url = "/Upload/EMCS/Regulation/" + row.Files;
    // ReSharper disable once UseOfImplicitGlobalInFunctionScope
    showPreviewDocument(url);
  },
  "click .upload": function (e, value, row) {
    $(".uploadRecord")
      .attr("href", "/EMCS/RegulationUpload/" + row.Id)
      .trigger("click");
  },
  "click .remove": function (e, value, row) {
    swalfire.question({
      title: "DELETE CONFIRMATION",
      body: "Are you sure want to delete this data?",
    }).then(result => {
        if (result.value) {
          return deleteThis(row.Id);
        }
    });
  },
  "click .download": function (e, value, row) {
    location.href = myApp.fullPath + "/EMCS/DownloadRegulation/" + row.Id;
  },
};

function deleteThis(id) {
  $.ajax({
    type: "POST",
    url: myApp.root + "EMCS/RegulationDelete",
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
    error: function (jqXhr) {
      swalfire.error({ title: "ERROR !", body: jqXhr.status + " " + jqXhr.statusText });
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

function bindForm(dialog) {
  $("form", dialog).submit(function () {
    var isValid = $(this).valid();
    if (isValid) {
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
    } else {
      swalfire.error({ title: "ERROR !", body: "Please complete the form" });
    }
    return false;
  });
}
