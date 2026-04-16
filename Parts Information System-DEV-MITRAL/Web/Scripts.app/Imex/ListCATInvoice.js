$(function () {
    enableLink(false);

    $("form#submitExcel").submit(function () {
        enableLink(false);
        $('#uploadResult').empty();

        var formData = new FormData($(this)[0]);

        $.ajax({
            url: $(this).attr("action"),
            type: 'POST',
            data: formData,
            success: function (guid) {
                enableLink(true);
                window.open('DownloadToExcel?guid=' + guid, '_blank');
                location.reload();
                //if (result.Status == 0) {
                //    swal({
                //        title: "Success",
                //        text: result.Msg,
                //        type: "success"
                //    }, function () {
                //        location.reload();
                //    });
                //}
                //else {
                //    if (result.Msg != undefined) sAlert('Failed', result.Msg, 'error');
                //    if (result.Data != undefined) {
                //        $('#uploadResult').html(result.Data);
                //        $('#uploadResult').show();
                //        $('#divResult').show();
                //    }
                //}
            },
            cache: false,
            contentType: false,
            processData: false
        });

        return false;
    });

    enableLink(true);
});