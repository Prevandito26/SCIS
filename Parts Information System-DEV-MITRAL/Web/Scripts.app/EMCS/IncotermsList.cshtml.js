var $table = $("#tableIncoterms");
var $searchInput = $("#txtSearchData").val();
var $AllowDelete = $("#AllowDelete").val();
var $AllowUpdate = $("#AllowUpdate").val();

function operateFormatter(options) {
  var btn = [];

  btn.push("<div class='flex gap-x-2 items-center'>");
  if (options.Edit === true)
    btn.push(
      '<button type="button" class="btn-action btn-sm btn-link btn-amber btn-xs edit with-tooltip" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square"></i></button>'
    );
  if (options.Delete === true)
    btn.push(
      '<button type="button" class="btn-action btn-sm btn-link btn-red btn-xs remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>'
    );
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
      .attr("href", "/emcs/IncotermsEdit/" + row.Id)
      .trigger("click");
    //$(".editRecord").attr('href', '/master/MenuEdit/' + row.ID).trigger('click');
  },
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
  {
    field: "ID",
    title: "Actions",
    halign: "center",
    align: "center",
    class: "text-nowrap",
    formatter: operateFormatter({ Edit: Boolean($AllowUpdate), Delete: Boolean($AllowDelete) }),
    events: operateEvents,
    sortable: true,
  },
  {
    field: "Number",
    title: "Name",
    halign: "center",
    align: "center",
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
    //}, {
    //    field: 'IsDeleted',
    //    title: 'Status',
    //    halign: 'center',
    //    align: 'center',
    //    class: 'text-nowrap',
    //    sortable: true,
    //    formatter: function (data, row, index) {
    //        if (data === true) {
    //            return "<span class='label label-danger'>No</span>";
    //        } else {
    //            return "<span class='label label-success'>Yes</span>";
    //        }
    //    }
  },
  {
    field: "CreateBy",
    title: "Created By",
    halign: "center",
    align: "left",
    class: "text-nowrap",
    sortable: true,
  },
  {
    field: "CreateDate",
    title: "Created Date",
    halign: "center",
    align: "center",
    class: "text-nowrap",
    sortable: true,
    formatter: function (data, row, index) {
      return moment(data).format("DD MMM YYYY");
    },
  },
];

function bindForm(dialog) {
  $("form", dialog).submit(function () {
    console.log($(this).serialize());
    //debugger;
    $("#progress").show();
    $.ajax({
      url: this.action,
      type: this.method,
      data: $(this).serialize(),
      success: function (result) {
        if (result.Status == 0) {
          if (result.Msg != undefined) swalfire.success({ title: "SUCCESS !", body: result.Msg });
          $("#myModalPlace").modal("hide");
          $("#progress").hide();
          $("[name=refresh]").trigger("click");
        } else {
          if (result.Msg != undefined) swalfire.error({ title: "FAILED !", body: result.Msg });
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
    search: false,
    striped: true,
    clickToSelect: false,
    sidePagination: "server",
    showColumns: false,
    toolbar: ".toolbar",
    searchOnEnterKey: true,
    showRefresh: true,
    smartDisplay: false,
    pageSize: "10",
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

  window.pis.table({
    objTable: $table,
    urlSearch: "/EMCS/IncotermsPage",
    urlPaging: "/EMCS/IncotermsPageXt",
    autoLoad: true,
  });
  $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
});
