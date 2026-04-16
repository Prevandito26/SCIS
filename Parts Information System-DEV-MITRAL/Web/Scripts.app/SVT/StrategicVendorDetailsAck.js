var $table = $('#table-potential-vendors-details');
function bindForm(dialog) {
    $("form", dialog).submit(function () {
        $('.modals').removeClass('hidden');
        $.ajax({
            url: this.action,
            type: this.method,
            data: $(this).serialize(),
            success: function (result) {
                $('.modals').addClass('hidden');
                if (result.Status === 0) {
                    if (result.Msg != undefined) {
                        Swal.fire({ title: "Success", icon: "success", text: result.Msg }).then(e => {
                            window.location.href = "/SVT/StrategicVendors"
                        })
                    }
                    $("#myModalPlace").modal("hide");
                    $("#progress").hide();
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
    $table.DataTable({
        "bPaginate": false,
        "bLengthMenu": false,
        "bInfo": false,   
        fixedHeader: {
            header: false,
            footer: false
        },
        layout: {
            topEnd: {
                features: [
                    {
                        buttons: [
                            {
                                className: 'btn btn-success btn-acknowledge',
                                text: '<span style="vertical-align: middle;"><i class="ti ti-check"></i> Acknowledge</span>',
                                //action: function (e, dt, node, config) {
                                    
                                //    SubmitData("acknowledge");
                                //}
                            }
                        ]
                    }
                ]

            }
        },
        dataType: "json",
        processing: true,
        serverSide: false,
        paging: false,
        responsive: true,
        autoWidth: true,
        paging: true,
        fixedColumns: {
            leftColumns: 4
        },
    })

    $(".btn-acknowledge").on("click", function (e) {
        e.stopPropagation();
        var id = $("#Id").val();
        var url = '/SVT/StrategicVendorDetailsAckConfirm/' + id;
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            bindForm(this);
        });
    });

});
