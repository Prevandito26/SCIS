var $tableFormDocuments1 = $("#tableCiplFormDocuments1");

function load_data_tabledoc() {
  var columnDocument = [
    {
      field: "",
      title: "Action",
      halign: "center",
      align: "center",
      class: "text-nowrap",
      sortable: true,
    },
    {
      field: "ID",
      title: "No",
      halign: "center",
      align: "center",
      class: "text-nowrap",
      sortable: true,
      visible: false,
    },
    {
      field: "DocumentDate",
      title: "Date",
      halign: "center",
      align: "left",
      class: "text-nowrap",
      sortable: true,
      formatter: function (data, row, index) {
        return moment(data).format("DD MMM YYYY");
      },
    },
    {
      field: "DocumentName",
      title: "Document Name",
      halign: "center",
      align: "left",
      class: "text-nowrap",
      sortable: true,
    },
    {
      field: "Filename",
      title: "Attachment",
      align: "center",
      valign: "center",
      halign: "center",
      class: "text-nowrap",
      sortable: true,
      events: operateEventRight,
      formatter: function (data, row) {
        if (row.Filename !== "") {
          var btnDownload = "<button class='btn-action btn-green download with-tooltip' tooltip-data='Download' type='button'><i class='fa-solid fa-download'></i></button>";
          var btnPreview =
            "<button class='btn-action btn-blue showDocument with-tooltip' tooltip-data='Preview' type='button' data-toggle='modal' data-target='#myModalUploadPreview'><i class='fa-solid fa-eye'></i></button>";
          return ["<div class='btn-group'>", btnDownload, btnPreview, "</div>"].join(" ");
        } else {
          return "-";
        }
      },
      class: "text-nowrap",
    },
  ];

  function operateFormatter() {
    var btn = [];
    btn.push('<div class="btn-group">');
    btn.push(
      '<button type="button" class="btn-action btn-amber edit with-tooltip" data-toggle="modal" data-target="#myModalDocument" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square"></i></button>\
            <button type="button" class="btn-action btn-amber upload with-tooltip" data-toggle="modal" data-target="#myModalUploadPlace" tooltip-data="Upload"><i class="fa-solid fa-upload"></i></button>'
    );
    btn.push('<button type="button" class="btn-action btn-amber remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can-alt"></i></button>');
    btn.push("</div>");
    return btn.join("");
  }

  $tableFormDocuments1.bootstrapTable({
    columns: columnDocument,
    cache: false,
    search: false,
    striped: false,
    clickToSelect: true,
    reorderableColumns: true,
    toolbar: ".toolbarDocument",
    toolbarAlign: "left",
    onClickRow: selectRow,
    showColumns: true,
    showRefresh: false,
    smartDisplay: false,
    pagination: true,
    sidePagination: "client",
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
      return '<span class="noMatches">No data found</span>';
    },
  });
}
function get_ciplviewdocument_by_id() {
  $.ajax({
    url: "/EMCS/GetCiplDocumentList",
    type: "POST",
    data: {
      IdCipl: $("#idCipl").val(),
    },
    cache: false,
    async: false,
    success: function (data, response) {
      var convert = CiplDocumentConvert(data);
      if (convert.length > 0) {
        $tableFormDocuments1.bootstrapTable("removeAll");
        $tableFormDocuments1.bootstrapTable("load", convert);
      } else {
        $tableFormDocuments1.bootstrapTable("removeAll");
      }
    },
    error: function (e) {
      swalfire.error({ title: "ERROR !", body: "Something went wrong! Fail Get Data" });
    },
  });
}
