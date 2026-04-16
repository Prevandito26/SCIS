$(document).ready(function () {
    //showCommentForm();
    InitSelect2ShipTrac();
    InitSelect2DeliveryPoint();
    InitSelect2Destination();
    InitSelect2UOM();
    InitSelect2ServiceType();
    $('#table-shipRate').bootstrapTable({
        pagination: false,
        columns: [
            {
                title: 'Estimate Cost',
                field: 'EstimateCost',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: currencyFormatterCkb,
            },
            {
                title: 'Lead Time',
                field: 'LeadTime',
                halign: 'center',
                class: 'text-nowrap',
                align: 'center',
                width: '350',
                formatter: leadTimeFormatter,
            }
        ]
    });
})

$('#shipment-tab a').on('click', function (e) {
    e.preventDefault();
    $(this).tab('show');
})

//function showCommentForm() {
//    //$('#shipmentTracking').hide();
//    document.getElementById("commentForm").style.display = "block";
//    document.getElementById("attachmentForm").style.display = "none";

//    document.getElementById("commentTab").classList.add("active");
//    document.getElementById("attachmentTab").classList.remove("active");
//}

//function showAttachmentForm() {
//    document.getElementById("commentForm").style.display = "none";
//    document.getElementById("attachmentForm").style.display = "block";

//    document.getElementById("commentTab").classList.remove("active");
//    document.getElementById("attachmentTab").classList.add("active");
//}

function InitSelect2ShipTrac() {
    var datas = [
        {
            id: 1,
            text: 'PO Number'
        },
        {
            id: 2,
            text: 'Shipment Number'
        }
    ];

    $('#select2ShipTrac').select2({
        placeholder: "Tracking Based On",
        allowClear: false,
        data: datas,
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2ShipTrac + span").addClass("border border-warning rounded");
}

function ShowShipmentTracking() {
    $('#shipmentTracking').hide();
    $("#loading-spin").show();
    $("#btn-trac").prop("disabled", true);

    var shipTracNo = $("#shipTracNo").val();

    if (shipTracNo != null && shipTracNo != '') {

        InitShipmentTracking();
    } else {
        $("#loading-spin").hide();
        $("#btn-trac").prop("disabled", false);
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "You must fill in the Tracking number"
        });
    }
}

function InitShipmentTracking() {

    var basedOn = $("#select2ShipTrac").val();
    var shipTracNo = $("#shipTracNo").val();

    var actionUrlChart = '/Post/GetDataTrackingShipmentCkb';

    var param = {
        "BasedOn": basedOn ?? "",
        "TrackingNo": shipTracNo ?? "",
    };

    $.getJSON(actionUrlChart, param, function (response) {
        if (response != null) {

            if (response.result.length > 0) {
                var manNo = response.result[0].ManifestNo;
                var origin = response.result[0].OriginMod;
                var shipNo = response.result[0].ShipmentNo;
                var destination = response.result[0].Destination;
                var daNo = response.result[0].DaNo;
                var cust = response.result[0].Customer;
                var service = response.result[0].ServiceMod;
                var moda = response.result[0].Moda;

                $('#manNo').text(manNo);
                $('#origin').text(origin);
                $('#shipNo').text(shipNo);
                $('#dest').text(destination);
                $('#daNo').text(daNo);
                $('#cust').text(cust);
                $('#service').text(service);
                $('#moda').text(moda);

                var data = response.result;
                var $ul = $('#timeline-ul');
                var $clearDiv = $ul.find('div[style="clear: both;"]');

                $ul.find('li').remove();

                data.forEach(function (item) {
                    var trackingStatus = item.TrackingStatusDesc + " (" + item.TrackingStatusId + ")";
                    var $li = $('<li></li>');
                    var $contentDiv = $('<div class="content"></div>');
                    var $h3 = $('<h3></h3>').text(trackingStatus);
                    var $p = $('<p></p>').text("AT " + item.TrackingStationDesc);
                    $contentDiv.append($h3).append($p);

                    var $timeDiv = $('<div class="time"></div>');
                    var $h4 = $('<h4></h4>').text(item.ConvertTrackingDate);
                    $timeDiv.append($h4);

                    $li.append($contentDiv).append($timeDiv);

                    $clearDiv.before($li);
                });


                $("#loading-spin").hide();
                $("#btn-trac").prop("disabled", false);
                $('#shipmentTracking').show();
            } else {
                $("#loading-spin").hide();
                $("#btn-trac").prop("disabled", false);
                $('#shipmentTracking').hide();

                Swal.fire({
                    icon: "error",
                    title: "Data Not Found!",
                    text: "There is no data with that tracking number"
                });


            }

        } else {
            console.log("kosong");
        }
    });
}

function InitSelect2DeliveryPoint() {
    $('#select2DeliveryPoint').select2({
        allowClear: false,
        placeholder: "Delivery Point",
        id: "id",
        ajax: {
            url: '/Post/GetSelectDeliveryPoint',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2DeliveryPoint + span").addClass("border border-warning rounded");
}

function InitSelect2Destination() {
    $('#select2Destination').select2({
        allowClear: false,
        placeholder: "Destination",
        id: "id",
        ajax: {
            url: '/Post/GetSelectDestinationCkb',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2Destination + span").addClass("border border-warning rounded");
}

function InitSelect2ServiceType() {
    $('#select2ServiceType').select2({
        allowClear: false,
        placeholder: "Service Type",
        id: "id",
        ajax: {
            url: '/Post/GetSelectServiceTypeCkb',
            data: function (params) {
                var query = {
                    search: params.term,
                    type: 'public'
                }
                return query;
            },
            dataType: 'json',
            delay: 250,
            processResults: function (data) {
                var newData = $.map(data.result, function (obj) {
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2ServiceType + span").addClass("border border-warning rounded");
}

function InitSelect2UOM() {
    var datas = [
        {
            id: 1,
            text: 'Kg'
        },
    ];

    $('#select2UOM').select2({
        placeholder: "Tracking Based On",
        allowClear: false,
        data: datas,
    }).on("select2:select", function (obj) {
        return;
    });

    $("#select2UOM + span").addClass("border border-warning rounded");

    $('#select2UOM').prop('disabled', true);
}

function ShowResultCalculateTable(response) {
    console.log(response);

    if ($('#table-shipRate').bootstrapTable('getData').length > 0) {
        // Jika sudah diinisialisasi, hapus data lama
        $('#table-shipRate').bootstrapTable('removeAll');
    }

    // Tambahkan data baru ke tabel
    $('#table-shipRate').bootstrapTable('load', response.result);

    $('#table-shipRate').show();
}

function currencyFormatterCkb(value, row, index) {
    if (value) {
        return "Rp. " + value.toLocaleString('en-US');;
    } else {
        return "-";
    }
}

function leadTimeFormatter(value, row, index) {
    if (value) {
        return value + " Days(s)";
    } else {
        return "-";
    }
}

function DisableAllComponent() {
    $("#select2DeliveryPoint").prop('disabled', true);
    $("#select2Destination").prop('disabled', true);
    $("#select2ServiceType").prop('disabled', true);
    $("#weight").prop('disabled', true);
    $("#btn-calculate").prop('disabled', true);
}

function EnableAllComponent() {
    $("#select2DeliveryPoint").prop('disabled', false);
    $("#select2Destination").prop('disabled', false);
    $("#select2ServiceType").prop('disabled', false);
    $("#weight").prop('disabled', false);
    $("#btn-calculate").prop('disabled', false);
}

function ValidateForm() {
    //console.log("Hasil: " + $('#select2DeliveryPoint').val());

    var isValid = true;
    var negatifPopUp = true

    // Check Delivery Point
    if ($('#select2DeliveryPoint').val() === null) {
        isValid = false;
    }

    // Check Destination
    if ($('#select2Destination').val() === null) {
        isValid = false;
    }

    // Check Weight
    if ($('#weight').val() === '') {
        isValid = false;
    }

    if ($('#weight').val() < 1) {
        isValid = false;
        negatifPopUp = false;
    }

    // Check Service Type
    if ($('#select2ServiceType').val() === null) {
        isValid = false;
    }

    if (isValid) {
        CalculateShipmentRate();
    } else {

        if (negatifPopUp) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Please fill in all required fields."
            });
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Weight must be greater than 0"
            });
        }


    }
}

function CalculateShipmentRate() {

    DisableAllComponent();
    $("#loading-spin-rate").show();

    var devPo = $("#select2DeliveryPoint").val();
    var dest = $("#select2Destination").val();
    var serTy = $("#select2ServiceType").val();
    var weight = $("#weight").val();

    var actionUrlChart = '/Post/GetDataCalculateShipmentRateCkb';

    var param = {
        "DeliveryPoint": devPo ?? "",
        "Destination": dest ?? "",
        "Weight": weight ?? 0,
        "ServiceType": serTy ?? "",
    };



    $.getJSON(actionUrlChart, param, function (response) {
        if (response != null) {

            if (response.result.length > 0) {
                ShowResultCalculateTable(response);
                $("#loading-spin-rate").hide();
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Data Not Found!",
                    text: "There is no data exists."
                });
            }

        } else {
            console.log("kosong");
        }
    });
}

function ReCalculate() {
    $('#table-shipRate').hide();
    $('#table-shipRate').bootstrapTable('removeAll');
    EnableAllComponent();

    $('#commentForm select').not(':disabled').val('').trigger('change');

    // Reset semua input text dan number
    $('#commentForm input[type="text"], #commentForm input[type="number"]').val('');
}