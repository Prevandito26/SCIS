var $table = $("#tableKurs");
var $searchInput = $("#txtSearchData").val();

var columnList = [
    {
        title: "Start Date",
        halign: "center",
        align: "center",
        class: "text-nowrap",
        sortable: true,
        formatter: function (data, row) {
            return dateFormatterCAT(row.StartDate);
        }
    }, {
        title: "End Date",
        halign: "center",
        align: "center",
        class: "text-nowrap",
        sortable: true,
        formatter: function (data, row) {
            return dateFormatterCAT(row.EndDate);
        }
    }, {
        field: "Curr",
        title: "Currency",
        halign: "center",
        align: "center",
        class: "text-nowrap",
        sortable: true
    }, {
        field: "Rate",
        title: "Rate",
        halign: "center",
        align: "right",
        class: "text-nowrap",
        sortable: true
    }, {
        field: "CreateBy",
        title: "Created By",
        halign: "center",
        align: "center",
        class: "text-nowrap",
        sortable: true
    }, {
        field: "CreateDate",
        title: "Created Date",
        halign: "center",
        align: "center",
        class: "text-nowrap",
        sortable: true,
        formatter: function (data) {
            return moment(data).format("DD MMM YYYY");
        }
    }
];

function bindForm(dialog) {
    $('form', dialog).submit(function () {
        $('#progress').show();
        $.ajax({
            url: this.action,
            type: this.method,
            data: $(this).serialize(),
            success: function (result) {
                if (result.Status === 0) {
                    if (result.Msg != undefined) swalfire.success({ title: "SUCCESS !", body: result.Msg });
                    $('#myModalPlace').modal('hide');
                    $('#progress').hide();
                    $("[name=refresh]").trigger('click');
                }
                else {
                    if (result.Msg != undefined) swalfire.error({ title: "FAILED !", body: result.Msg });
                    $('#progress').hide();
                }
            }
        });
        return false;
    });
};

$(function () {
    $table.bootstrapTable({
        cache: false,
        pagination: true,
        search: false,
        striped: true,
        clickToSelect: false,
        sidePagination: 'server',
        showColumns: false,
        toolbar: '.toolbar',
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
        formatNoMatches: function () {
            return '<span class="noMatches">No Data Found</span>';
        },
        columns: columnList
    });

    window.pis.table({
        objTable: $table,
        urlSearch: '/EMCS/KursPage',
        urlPaging: '/EMCS/KursPageXt',
        autoLoad: true
    });
    $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
});