var $table = $('#table-email-logs');

function bindForm(dialog) {
    $("form", dialog).submit(function () {
        console.log($(this).serialize());
        debugger;
        $("#progress").show();
        $(this).find(':input[type=submit]').prop('disabled', true);
        $(this).find(':input[type=submit]').addClass('loading');
        $.ajax({
            url: this.action,
            type: this.method,
            data: $(this).serialize(),
            success: function (result) {
                if (result.Status === 0) {
                    if (result.Msg != undefined) Swal.fire({ title: "Success", icon: "success", text: d.Msg })
                    $("#myModalPlace").modal("hide");
                    $("#progress").hide();
                    $("[name=refresh]").trigger("click");
                    $table.DataTable().ajax.reload();
                } else {
                    if (result.Msg != undefined) Swal.fire({ title: "Failed", icon: "error", text: d.Msg })
                    $("#progress").hide();
                }
                $(this).find(':input[type=submit]').prop('disabled', false);
                $(this).find(':input[type=submit]').removeClass('loading');
            },
        });
        return false;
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
$(function () {
    $table.DataTable({
        ajax: {
            url: '/SVT/EMailLogsDatatable',
            type: "POST",
            dataType: "json",
        },
        language: {
            "lengthMenu": "Show _MENU_",
            "search": "",
        },
        layout: {
            topEnd: {
                features: [
                    {
                        search: {
                            placeholder: 'Search'
                        },

                    },
                    //{
                    //    extend: 'excel',
                    //    customize: function (xlsx) {
                    //        var sheet = xlsx.xl.worksheets['sheet1.xml'];
                    //        $('c[r=A1] t', sheet).text('E-Mail Logs');
                    //        $('row:first c', sheet).attr('s', '2'); // first row is bold
                    //        $('row c', sheet).attr('s', '25');
                    //    },
                    //    exportOptions: {
                    //        columns: [1, 2, 3, 4]
                    //    },
                    //    className: 'btn-outline',
                    //    text: '<span style="vertical-align: middle;"<i class="fa fa-file-excel-o"></i> Export To Excel</span>'

                    //}
                ]

            }
        },
        processing: true,
        serverSide: true,
        columns: [
            {
                "data": "Id",
                "title": "Action",
                "width": "10%",
                "render": function (data, type, full) {
                    var btnView = "<button type='button' class='btn btn-xs view btn-default' id='" + data + "'><i class='fa fa-eye'></i> View</button>";
                    var elm = ["<div>", btnView, "</div>"];
                    return elm.join(" ");
                }
            },
            {
                "data": "CreatedDate",
                "title": "Date Time",
                "render": null
            },
            {
                "data": "SendTo",
                "title": "Mail To",
                "render": null
            },
            {
                "data": "Subject",
                "title": "Subject",
                "render": null
            },
            {
                "data": "Status",
                "title": "Status",
                "render": null
            }
        ],
    })

    // View record
    $table.on('click', 'td button.view', function (e) {
        e.stopPropagation();
        let Id = e.target.id;
        $(".viewMailLogsRecord").attr("href", `/SVT/EMailLogsView/${Id}`).trigger("click");
    });

});
