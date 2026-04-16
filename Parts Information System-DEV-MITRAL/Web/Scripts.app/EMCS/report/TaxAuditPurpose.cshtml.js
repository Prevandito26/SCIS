$(function () {
  //$(".datepickr").datepicker({
  //    format: "yyyy",
  //    viewMode: "years",
  //    minViewMode: "years",
  //    autoClose: true
  //});
  $table = $("#tbl-tax-audit");

  $(".cal-start-date").click(function () {
    $("#inp-start-date").focus();
  });
  $("#inp-start-date").datepicker({
    format: "dd M yyyy",
  });
  $(".cal-end-date").click(function () {
    $("#inp-end-date").focus();
  });
  $("#inp-end-date").datepicker({
    format: "dd M yyyy",
  });

  var columns = [
    [
      {
        field: "no",
        title: "No",
        align: "center",
        rowspan: 2,
        valign: "middle",
      },
      {
        field: "Name",
        title: "Buyers of Export Goods",
        sortable: true,
        align: "center",
        colspan: 2,
      },
      {
        field: "",
        title: "PEB",
        sortable: true,
        align: "center",
        colspan: 8,
      },
      {
        field: "",
        title: "PPJK",
        sortable: true,
        align: "center",
        colspan: 3,
      },
      {
        field: "",
        title: "Shipping from site",
        sortable: true,
        align: "center",
        colspan: 2,
      },
      {
        field: "",
        title: "Receipt at The Pile",
        sortable: true,
        align: "center",
        colspan: 2,
      },
      {
        field: "",
        title: "Loading of Goods",
        sortable: true,
        align: "center",
        colspan: 3,
      },
      {
        field: "",
        title: "Invoice",
        sortable: true,
        align: "center",
        colspan: 2,
      },
      {
        field: "",
        title: "Bill of Lading",
        sortable: true,
        align: "center",
        colspan: 3,
      },
      {
        field: "LoadingPort",
        title: "Port of Loading ",
        sortable: true,
        align: "center",
        class: "text-nowrap",
        rowspan: 2,
        valign: "middle",
      },
      {
        field: "",
        title: "Proof of Transfer Payment",
        sortable: true,
        align: "center",
        colspan: 3,
      },
      {
        field: "Remarks",
        title: "Information",
        sortable: true,
        align: "left",
        rowspan: 2,
        class: "text-nowrap",
        valign: "middle",
        halign: "center",
      },
    ],
    [
      {
        field: "Name",
        title: "Buyer's Name",
        sortable: true,
        align: "left",
        class: "text-nowrap",
        valign: "middle",
        halign: "center",
      },
      {
        field: "Address",
        title: "ADDRESS",
        sortable: true,
        align: "left",
        class: "text-nowrap",
        valign: "middle",
        halign: "center",
      },
      {
        field: "PebNo",
        title: "PEB NUMBER",
        sortable: true,
        align: "center",
        class: "text-nowrap",
        valign: "middle",
      },
      {
        field: "PebDate",
        title: "PEB DATE",
        sortable: true,
        class: "text-nowrap",
        align: "center",
        valign: "middle",
      },
      {
        field: "CurrInvoice",
        title: "CURRENCY INVOICE",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "CurrValue",
        title: "INVOICE VALUE",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "Rate",
        title: "TAX RATE",
        sortable: true,
        align: "right",
        valign: "middle",
      },
      {
        field: "DppExport",
        title: "DPP Export",
        sortable: true,
        align: "right",
        valign: "middle",
        halign: "center",
      },
      {
        field: "FilePeb",
        title: "FILE PEB",
        align: "center",
        valign: "center",
        halign: "center",
        class: "text-nowrap",
        sortable: true,
        events: operateEventPeb,
        formatter: function (data, row) {
          if (row.FilePeb !== "") {
            var btnDownload =
              "<button class='btn-action btn-green with-tooltip btn-link download' tooltip-data='Download' type='button'><i class='fa-solid fa-cloud-arrow-down'></i></button>";
            var btnPreview =
              "<button class='btn-action btn-link btn-blue with-tooltip showDocument' type='button' tooltip-data='Preview' data-toggle='modal' data-target='#myModalUploadPreview'><i class='fa-solid fa-file'></i></button>";
            return [btnDownload, btnPreview].join(" ");
          } else {
            return "-";
          }
        },
        class: "text-nowrap",
      },
      {
        field: "FileBlAwb",
        title: "FILE BLAWB",
        align: "center",
        valign: "center",
        halign: "center",
        class: "text-nowrap",
        sortable: true,
        events: operateEventBlAwb,
        formatter: function (data, row) {
          if (row.FileBlAwb !== "") {
            var btnDownload =
              "<button class='btn-action btn-link btn-green with-tooltip download' tooltip-data='Download' type='button'><i class='fa-solid fa-cloud-arrow-down'></i></button>";
            var btnPreview =
              "<button class='btn-action btn-link btn-blue with-tooltip showDocument' tooltip-data='Preview' type='button' data-toggle='modal' data-target='#myModalUploadPreview'><i class='fa-solid fa-file'></i></button>";
            return [btnDownload, btnPreview].join(" ");
          } else {
            return "-";
          }
        },
        class: "text-nowrap",
      },
      {
        field: "PpjkName",
        title: "PPJK NAME",
        sortable: true,
        align: "left",
        class: "text-nowrap",
        valign: "middle",
        halign: "center",
      },
      {
        field: "PPJKAddress",
        title: "PPJK ADDRESS",
        sortable: true,
        align: "left",
        class: "text-nowrap",
        valign: "middle",
        halign: "center",
      },
      {
        field: "DANo",
        title: "DA",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "DoNo",
        title: "DO NUMBER",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "DoDate",
        title: "DATE",
        sortable: true,
        class: "text-nowrap",
        align: "center",
        valign: "middle",
      },
      {
        field: "WarehouseLoc",
        title: "Pile Place",
        sortable: true,
        align: "center",
        class: "text-nowrap",
      },
      {
        field: "NpeNo",
        title: "Receipt",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "LoadingPort",
        title: "Loading Port",
        sortable: true,
        align: "center",
        valign: "middle",
        class: "text-nowrap",
      },
      {
        field: "NpeNo",
        title: "Export Approval",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "NpeDate",
        title: "Date",
        sortable: true,
        class: "text-nowrap",
        align: "center",
        valign: "middle",
      },
      {
        field: "InvoiceNo",
        title: "Invoice Number",
        sortable: true,
        align: "left",
        class: "text-nowrap",
        valign: "middle",
        halign: "center",
      },
      {
        field: "InvoiceDate",
        title: "Date",
        sortable: true,
        class: "text-nowrap",
        align: "center",
        valign: "middle",
      },
      {
        field: "Publisher",
        title: "Publisher",
        sortable: true,
        align: "center",
        class: "text-nowrap",
        valign: "middle",
      },
      {
        field: "BlAwbNo",
        title: "Number",
        sortable: true,
        align: "center",
        class: "text-nowrap",
        valign: "middle",
      },
      {
        field: "BlAwbDate",
        title: "Date",
        sortable: true,
        class: "text-nowrap",
        align: "center",
        valign: "middle",
      },
      {
        field: "pelabuhan_bongkar",
        title: "Bank",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "no_voucher",
        title: "Voucher Number",
        sortable: true,
        align: "center",
        valign: "middle",
      },
      {
        field: "tanggal_transfer",
        title: "Date",
        sortable: true,
        class: "text-nowrap",
        align: "center",
        valign: "middle",
      },
    ],
  ];

  $table.bootstrapTable({
    //url: "/EMCS/GetTaxAuditList",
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
    formatNoMatches: function () {
      return '<span class="noMatches">No Data Found</span>';
    },
  });

  var StartDate = $("#inp-start-date").val();
  var EndDate = $("#inp-end-date").val();

  reportTaxAudit(StartDate, EndDate);
});

window.operateEventPeb = {
  "click .download": function (e, value, row) {
    location.href = "/EMCS/DownloadPebDocument?filename=" + row.FilePeb;
    //value.attr("href", "/Upload/EMCS/BLAWB/" + row.FilePeb);
  },
  "click .showDocument": function (e, value, row) {
    document.getElementById("framePreview").src = myApp.fullPath + "Upload/EMCS/NPEPEB/" + row.FilePeb;
  },
};

window.operateEventBlAwb = {
  "click .download": function (e, value, row) {
    location.href = "/EMCS/DownloadBlAwbDocument?filename=" + row.FileBlAwb;
    //value.attr("href", "/Upload/EMCS/BLAWB/" + row.FileBlAwb);
  },
  "click .showDocument": function (e, value, row) {
    document.getElementById("framePreview").src = myApp.fullPath + "Upload/EMCS/BLAWB/" + row.FileBlAwb;
  },
};

function reportTaxAudit(StartDate, EndDate) {
  window.pis.table({
    objTable: $table,
    urlSearch: "/EMCS/RTaxAuditListPage?StartDate=" + StartDate + "&EndDate=" + EndDate,
    urlPaging: "/EMCS/RTaxAuditPageXt",
    autoLoad: true,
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
  });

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

function searchDataReport() {
  StartDate =
    $("#inp-start-date").val() === null || $("#inp-start-date").val() === "" ? "" : moment($("#inp-start-date").val()).format("YYYY-MM-DD");
  EndDate =
    $("#inp-end-date").val() === null || $("#inp-end-date").val() === "" ? "" : moment($("#inp-end-date").val()).format("YYYY-MM-DD");

  reportTaxAudit(StartDate, EndDate);

    var observer3 = new MutationObserver(function (mutations) {
        mutations.forEach(function (mutationRecord) {
            console.log($(".fixed-table-loading").css("display") + " obs 3");
            if ($(".fixed-table-loading").css("display") == 'none') {
                $("#autoRefreshForEMCS").trigger("click");
                observer3.disconnect();
            }
        });
    });

    var target = document.querySelector('[name=refresh1]');
    observer3.observe(target, { attributes: true, attributeFilter: ["disabled"] });
}

function exportDataReport() {
  var startDate =
    $("#inp-start-date").val() === null || $("#inp-start-date").val() === "" ? "" : moment($("#inp-start-date").val()).format("YYYY-MM-DD");
  var endDate =
    $("#inp-end-date").val() === null || $("#inp-end-date").val() === "" ? "" : moment($("#inp-end-date").val()).format("YYYY-MM-DD");
  window.open("/EMCS/DownloadTaxAudit?StartDate=" + startDate + "&EndDate=" + endDate, "_blank");
}
