var $table = $('#tableDeliveryRequisition');
var $searchInput = $("#txtSearchData").val();

var columnList = [
    {
        field: 'CustNr',
        title: 'Customer Number',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'CustName',
        title: 'Customer Name',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Country',
        title: 'Country',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'City',
        title: 'City',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Street',
        title: 'Street',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Region',
        title: 'Region',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Telp',
        title: 'Telp',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Fax',
        title: 'Fax',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    }];

$(function () {
    $table.bootstrapTable({
        cache: false,
        pagination: true,
        search: false,
        striped: true,
        clickToSelect: false,
        sidePagination: 'server',
        showColumns: false,
        searchOnEnterKey: true,
        showRefresh: true,
        smartDisplay: false,
        pageSize: '10',
        paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
        paginationNextText: "<i class=\"fa fa-play\"></i>",
        queryParams: function (params) {
            params.SearchName = $("#mySearch input[name=searchText]").val();
            return params;
        },
        LoadingMessage: '<i>Loading...</i>',
        formatNoMatches: function () {
            return '<span class="noMatches">No Data Found</span>';
        },
        columns: columnList
    });

    window.pis.table({
        objTable: $table,
        urlSearch: '/EMCS/CustomerEmcsPage',
        urlPaging: '/EMCS/CustomerEmcsPageXt',
        LoadingMessage: '<i>Loading...</i>',
        autoLoad: true
    });

    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
});