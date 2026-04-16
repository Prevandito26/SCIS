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
                    if (result.Msg != undefined) Swal.fire({ title: "Success", icon: "success", text: result.Msg }).then(e => {
                        window.location.href = "/SVT/StrategicVendors"
                    })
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
                                className: 'btn btn-danger btn-revise',
                                text: '<span style="vertical-align: middle;"><i class="ti ti-rotate-2"></i> Revise</span>',
                                //action: function (e, dt, node, config) {
                                //    SubmitData("revise");
                                //}
                            },
                            {
                                className: 'btn btn-success btn-approve',
                                text: '<span style="vertical-align: middle;"><i class="ti ti-check"></i> Approve</span>',
                                //action: function (e, dt, node, config) {
                                    
                                //    SubmitData("approve");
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

    $(".btn-revise").on("click", function (e) {
        e.stopPropagation();
        var id = $("#Id").val();
        var url = '/SVT/StrategicVendorDetailsReviseConfirm/' + id;
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            $("#progress").show();
            bindForm(this);
        });
    });

    $(".btn-approve").on("click", function (e) {
        e.stopPropagation();
        var id = $("#Id").val();
        var url = '/SVT/StrategicVendorDetailsApprConfirm/'+id;
        $("#myModalContent").load(url, function () {
            $('#myModalPlace').modal('show');
            $("#progress").show();
            bindForm(this);
        });
    });
});