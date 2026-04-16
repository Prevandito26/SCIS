var $table = $('#table-potential-vendors-details');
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
                

            }
        },
        dataType: "json",
        processing: true,
        serverSide: false,
    })

});