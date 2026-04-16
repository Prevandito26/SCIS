var $table = $("#tableProblemCategory");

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
    pageSize: "5",
    paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
    paginationNextText: "<i class=\"fa fa-play\"></i>",
    //fixedColumns: true,
    //fixedNumber: '5',
    formatNoMatches: function () {
      return '<span class="noMatches">No Data Found</span>';
    },
    columns: [
      {
        field: "ID",
        title: "Action",
        width: "180px",
        align: "center",
        formatter: operateFormatter({ Edit: true, Delete: true, Preview: true }),
        events: operateEvents,
      },
      {
        field: "Category",
        title: "Category",
        halign: "center",
        align: "left",
        sortable: true,
      },
      {
        field: "Case",
        title: "Case",
        halign: "center",
        align: "left",
        sortable: true,
      },
    ],
  });

  window.pis.table({
    objTable: $table,
    urlSearch: "/emcs/ProblemCategoryPage",
    urlPaging: "/emcs/ProblemCategoryPageXt",
    autoLoad: true,
  });
  $("#mySearch").insertAfter($("div.columns-right:has(button[name=refresh])"));
  // ReSharper disable once StatementTermination
});

function operateFormatter(options) {
  var btn = [];
  btn.push("<div class='flex gap-x-2 items-center'>");
  if (options.Add === true)
    btn.push('<button type="button" class="btn-action btn-primary btn-link new with-tooltip" tooltip-data="Add"><i class="tim-icons icon-simple-add"></i></button>');
  if (options.Edit === true)
    btn.push('<button type="button" class="btn-action btn-amber btn-link edit with-tooltip" tooltip-data="Edit"><i class="fa-solid fa-pen-to-square"></i></button>');
  //if (options.Preview === true)
  //    btn.push('<button type="button" class="btn btn-default info" title="Info"><i class="fa fa-eye"></i></button>');
  if (options.Upload === true)
    btn.push(
      '<button type="button" class="btn-action btn-blue upload with-tooltip" tooltip-data="Upload"><i class="fa fa-upload"></i></button>'
    );
  if (options.Delete === true)
    btn.push('<button type="button" class="btn-action btn-red btn-link remove with-tooltip" tooltip-data="Delete"><i class="fa-solid fa-trash-can"></i></button>');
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
  Preview: false,
  Upload: false,
};

window.operateEvents = {
  "click .edit": function (e, value, row) {
    $(".editRecord")
      .attr("href", "/EMCS/ProblemCategoryEdit/" + row.Id)
      .trigger("click");
  },
  "click .remove": function (e, value, row) {
    swalfire.question({
      title: "DELETE CONFIRMATION",
      body: "Are you sure want to delete this data?",
    }).then(result => {
        if (result.value) {
          return deleteThis(row.Id, row.Category);
        }
    });
  },
};

function deleteThis(id, category) {
  $.ajax({
    type: "POST",
    url: myApp.root + "EMCS/ProblemCategoryDelete",
    beforeSend: function () {
      $(".fixed-table-toolbar").hide();
      $(".fixed-table-loading").show();
    },
    complete: function () {
      $(".fixed-table-toolbar").show();
      $(".fixed-table-loading").hide();
    },
    data: { ID: id, Category: category },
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
    return false;
  });
}
