var $table = $('#table-email-template');

function deleteThis(id) {
    $.ajax({
        type: "POST",
        url: "/SVT/EMailTemplateDelete",
        beforeSend: function () {
            $(".fixed-table-toolbar").hide();
            $(".fixed-table-loading").show();
        },
        complete: function () {
            $(".fixed-table-toolbar").show();
            $(".fixed-table-loading").hide();
        },
        data: { Id: id },
        dataType: "json",
        success: function (d) {
            if (d.Msg !== undefined) {
                Swal.fire({ title: "Success", icon: "success", text: d.Msg })
            }
            $("[name=refresh]").trigger("click");
            $table.DataTable().ajax.reload();
        },
        error: function (jqXhr) {
            sAlert("Error", jqXhr.status + " " + jqXhr.statusText, "error");
        },
    });
}

function bindForm(dialog) {
    $("form", dialog).submit(function () {
        //$("#progress").show();

        //tinyMCE.get("Message").setContent(tinyMCE.activeEditor.getContent({ format: "text" }));
        let editorVal = tinyMCE.activeEditor.getContent({ format: 'html' });
        document.getElementById("Message").value = editorVal;
        $('.modals').removeClass('hidden');
        $.ajax({
            url: this.action,
            type: this.method,
            data: $(this).serialize(),
            success: function (result) {
                $('.modals').addClass('hidden');
                if (result.Status === 0) {
                    if (result.Msg != undefined) Swal.fire({ title: "Success", icon: "success", text: result.Msg })
                    //if (result.Msg != undefined)
                    //    swal({
                    //    title: "Success",
                    //    icon: "success",
                    //    message: result.Msg,
                    //    showCancelButton: false
                    //});
                    $("#myModalPlace").modal("hide");
                    $("#progress").hide();
                    $("[name=refresh]").trigger("click");
                    $table.DataTable().ajax.reload();
                } else {
                    $('#myModalContent').html(result);
                    bindForm(dialog);
                }
            },
        });
        return false;
    });
}

$(function () {
    $.ajaxSetup({ cache: false });

    $table.DataTable({
        ajax: {
            url: '/SVT/EMailTemplateDatatable',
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
                    {
                        //buttons: [
                        //    {
                        //        className: 'btn btn-warning add-new',
                        //        text: '<span style="vertical-align: middle;"><i class="fa fa-plus"></i> Add Template</span>',
                        //    }
                        //]
                    }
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
                "className": "text-center",
                "render": function (data, type, full) {
                    var btnEdit = "<button class='edit btn-outline' title='Edit' id='" + data + "'><i class='ti ti-pencil me-1'></i></button>";
                    var elm = ["<div class='d-flex justify-content-center gap-2'>", btnEdit, "</div>"];
                    return elm.join(" ");
                }
            },
            {
                "data": "Name",
                "title": "Template Name",
                "width": "60%",
                "render": null
            },
            {
                "data": "Subject",
                "title": "Subject",
                "width": "20%",
                "render": null
            },
            //{
            //    "data": "Message",
            //    "title": "Message",
            //    "render": null
            //},
            {
                "data": "UpdatedDate",
                "title": "Last Update",
                className: "text-center",
                "width": "20%",
                render: function (data, row) {
                    if (data == null) return "-";
                    var date = eval(data.replace(/\/Date\((\d+)\)\//gi, "new Date($1)"));
                    return new Date(date).toLocaleDateString("en-US", {
                        year: 'numeric',
                        month: 'short',
                        day: '2-digit',
                        hour: '2-digit',
                        minute: '2-digit'
                    });
                    var dd = String(date.getDate()).padStart(2, '0');
                    var mm = String(date.getMonth() + 1).padStart(2, '0');
                    var yyyy = date.getFullYear();

                    var formattedDate = dd + '-' + mm + '-' + yyyy;
                    return formattedDate;
                }
            }
        ],
    })

    // Edit record
    $table.on('click', 'td button.edit', function (e) {
        e.stopPropagation();
        let Id = e.currentTarget.id;
        var url = '/SVT/EMailTemplateEdit/' + Id;
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            bindForm(this);
        });
    });

    // Delete a record
    //$table.on('click', 'td a.remove', function (e) {
    //    e.stopPropagation();
    //    let Id = e.currentTarget.id;
    //    swal(
    //        {
    //            title: "Are you sure want to delete this data?",
    //            type: "warning",
    //            showCancelButton: true,
    //            confirmButtonColor: "#F56954",
    //            confirmButtonText: "Yes",
    //            cancelButtonText: "No",
    //            closeOnConfirm: false,
    //            closeOnCancel: true,
    //        },
    //        function (isConfirm) {
    //            if (isConfirm) {
    //                sweetAlert.close();
    //                return deleteThis(Id);
    //            }
    //        }
    //    );
    //});

    // Add
    //$(".add-new").on("click", function (e) {
    //    e.stopPropagation();
    //    var url = '/SVT/EMailTemplateCreate';
    //    $("#myModalContent").load(url, function () {
    //        $('#myModalPlace').modal('show');
    //        bindForm(this);
    //    });
    //});
});
