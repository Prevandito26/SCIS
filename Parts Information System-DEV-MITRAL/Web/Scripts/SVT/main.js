$(function () {
    $(".layout-menu-toggle").on('click', function (event) {
        event.stopPropagation();
        event.stopImmediatePropagation();
        if ($('html').hasClass('layout-menu-collapsed')) {
            $('html').removeClass("layout-menu-collapsed");
            $('.brand').removeClass("d-none");
            $('.brand-small').addClass("d-none");
        } else {
            $('html').addClass("layout-menu-collapsed");
            $('.brand').addClass("d-none");
            $('.brand-small').removeClass("d-none");
        }
    });
})
function sAlert(title, text, type) {
    swal({
        title: title,
        text: text,
        type: type,
        html: true
    });
};

function enableLink(value) {
    if (value == true) {
        $('html, body').removeClass('wait');
        $('button').prop('disabled', false)
        $('.btn').removeClass('disabled');
        //$('.fixed-table-loading').hide();
        //$('.fixed-table-body-columns').removeClass('didi');
    }
    else {
        $('button').prop('disabled', true)
        $('.btn').addClass('disabled');

        //if ($('.loadingImg', '.fixed-table-loading').length == 0) {
        //    $('.fixed-table-loading').prepend('<img class="loadingImg" src="/Content/images/ajax-loading.gif"/>&nbsp;')
        //    $('.fixed-table-body-columns').addClass('didi');
        //}
        //$('.fixed-table-loading').css('color', 'red');
        //$('.fixed-table-loading').show();
    }
};

function showMainScrollbar(v) {
    if (v) {
        $('html').css('overflow', '');
        $('body').css('overflow', '');
        $(".modal-dialog").css('width', '').css('top', '');
        $(".modal-dialog").removeClass("width").removeClass("top");
    }
    else {
        $('html').css('overflow', 'hidden');
        $('body').css('overflow', 'hidden');
        $('#myModalPlace').css('overflow', 'auto');
    }
};

function loadModal(url) {
    enableLink(false);
    $('#myModalContent').load(url, function () {
        $('html').css('overflow', 'hidden');
        $('body').css('overflow', 'hidden');

        $('#myModalPlace').modal({ keyboard: true }, 'show');
        bindForm(this);
        enableLink(true);
    });

    $('#myModalPlace').on('shown.bs.modal', function (e) {
        showMainScrollbar(false);
        $.fn.modal.Constructor.prototype.enforceFocus = function () { };
    });
    $('#myModalPlace').on('hidden.bs.modal', function (e) {
        showMainScrollbar(true);
    });
};

function dateToString(data) {
    const timestamp = parseInt(data.match(/-?\d+/)[0], 10);
    var date = new Date(timestamp);
    var dd = String(date.getDate()).padStart(2, '0');
    var mm = String(date.getMonth() + 1).padStart(2, '0');
    var yyyy = date.getFullYear();

    return dd + '-' + mm + '-' + yyyy;
}