$tableChangeHistory = $('#tableChangeHistory');

var columnChangeHistory = [
    {
        field: 'FieldName',
        title: 'FieldName',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'BeforeValue',
        title: 'Before',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'AfterValue',
        title: 'After',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'CreateBy',
        title: 'Change by',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'CreateDate',
        title: 'Date of modification',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (data, row, index) {
            return moment(data).format("DD MMM YYYY hh:mm:ss");
        }
    },
    {
        field: 'Status',
        title: 'Status',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (data) {
            if (data == 1) {
                return "Approved";
            } else if (data == 2) {
                return "Rejected";
            } else if (data == 0) {
                return "Waiting for Approval";
            }
        },
    },
];

$(function () {
    $tableChangeHistory.bootstrapTable({
        cache: false,
        url: "/Emcs/GetListSpRequestForChangeByFormType",
        pagination: true,
        search: false,
        striped: true,
        clickToSelect: false,
        sidePagination: 'server',
        showColumns: false,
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
            return {
                limit: params.limit,
                offset: params.offset,
                IdTerm: $("#IdTerm").val(),
                formType: $("#formType").val(),
                sort: params.sort,
                order: params.order
            };
        },
        searchOnEnterKey: true,
        showRefresh: true,
        smartDisplay: false,
        pageSize: '10',
        formatNoMatches: function () {
            return '<span class="noMatches">Data Not Found</span>';
        },
        responseHandler: function (resp) {
            var data = {};
            $.map(resp, function (value, key) {
                data[value.Key] = value.Value;
            });
            return data;
        },
        columns: columnChangeHistory
    });
});