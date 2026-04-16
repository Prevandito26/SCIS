var $table = $('#tableArea');
var $searchInput = $("#txtSearchData").val();

var columnList = [
    {
        field: "BAreaCode",
        title: "Area Code",
        halign: "center",
        align: "center",
        class: "text-nowrap",
        sortable: true
    }, {
        field: "BAreaName",
        title: "Area Name",
        halign: "center",
        align: "left",
        class: "text-nowrap",
        sortable: true
    },
    {
        field: "BLatitude",
        title: "Latitude",
        halign: "center",
        align: "left",
        class: "text-nowrap",
        sortable: true
    },
    {
        field: "BLongitude",
        title: "Longitude",
        halign: "center",
        align: "left",
        class: "text-nowrap",
        sortable: true
    }];

$(function () {
    $table.bootstrapTable({
        cache: false,
        pagination: true,
        search: false,
        striped: true,
        clickToSelect: false,
        sidePagination: "server",
        showColumns: false,
        searchOnEnterKey: true,
        showRefresh: true,
        smartDisplay: false,
        pageSize: "10",
        paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
        paginationNextText: "<i class=\"fa fa-play\"></i>",
        queryParams: function(params) {
            params.SearchName = $("#mySearch input[name=searchText]").val();
            return params;
        },
        formatNoMatches: function () {
            return '<span class="noMatches">No Data Found</span>';
        },
        columns: columnList
    });

    window.pis.table({
        objTable: $table,
        urlSearch: "/EMCS/AreaEmcsPage",
        urlPaging: "/EMCS/AreaEmcsPageXt",
        autoLoad: true
    });

    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));

});