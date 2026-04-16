$table = $("#containertableCl");

var columnList = [
  {
    field: "CiplNo",
    title: "No.",
    sortable: true,
  },
  {
    field: "Category",
    title: "Container",
    sortable: true,
  },
  {
    field: "ShippingMethod",
    title: "Incoterms",
    sortable: true,
  },
  {
    field: "Forwader",
    title: "Case Number",
    sortable: true,
  },
  {
    field: "ConsigneeName",
    title: "Reference",
    sortable: true,
    class: "text-nowrap",
  },
  {
    field: "consignee",
    title: "Cargo Description",
    sortable: true,
    class: "text-nowrap",
  },
  {
    field: "branch",
    title: "Volume",
    sortable: true,
    class: "text-nowrap",
  },
  {
    field: "Status",
    title: "Net Weight",
    sortable: true,
    filterControl: true,
    class: "text-nowrap",
  },
  {
    field: "Status",
    title: "Gross Weight",
    sortable: true,
    filterControl: true,
    class: "text-nowrap",
    formatter: currencyFormatter,
  },
];

$(function () {
  $table.bootstrapTable({
    cache: false,
    pagination: true,
    search: false,
    striped: true,
    clickToSelect: false,
    sidePagination: "server",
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
      return '<span class="noMatches">No Data Found</span>';
    },
    columns: columnList,
  });
});
