$table = $('#tableDeliveryRequisition');
$form = $("#formRequest");
var $ActType = '';
var rowSelected;

function statusFormatter(str, index, row) {
    color = '';
    text = '';
    switch (str) {
        case 'approve':
            color = 'info';
            text = 'IN PROGRESS';
            icon = 'fa fa-hourglass-start';
            break;
        case 'reject':
            color = 'danger';
            text = 'REJECTED';
            icon = 'fa fa-times';
            break;
        case 'revise':
            color = 'warning';
            text = 'NEED REVISION';
            icon = 'fa fa-reply';
            break;
        case 'revised':
            color = 'primary';
            text = 'REVISED';
            icon = 'fa fa-edit';
            break;
        case 'submit':
            color = 'primary';
            text = 'NEW';
            icon = 'fa fa-paper-plane';
            break;
        case 'complete':
            color = 'success';
            text = 'COMPLETED';
            icon = 'fa fa-check-circle';
            break;
        case 'booked':
            color = 'warning';
            text = 'BOOKED';
            icon = 'fa fa-hourglass-start';
            break;
        case 'request rerouted':
            color = 'warning';
            text = 'REQUEST REROUTED';
            icon = 'fa fa-hourglass-start';
            break;
        case 'rerouted':
            color = 'warning';
            text = 'REROUTED';
            icon = 'fa fa-hourglass-start';
            break;
        default:
            color = 'default';
            text = 'DRAFT';
            icon = 'fa fa-file';
            break;
    }
    return "<div class='label label-" + color + "' style='width:100px;'>" + "<i class='" + icon + "'></i> " + text + "</div>";
}

function tooltip() {
    $('[data-toggle="tooltip"]').tooltip()
}

function ActionFormatter(data, row, index) {
    var htm = [];
    htm.push('<button class="view btn btn-info btn-xs" data-toggle="tooltip" data-placement="bottom" title="View"><i class="fa fa-eye"></i></button> ');
    if (['reject', 'revise', 'request rerouted'].indexOf(row.Status) <= -1) {
        if (allowUpdate === "True") htm.push('<button class="approve btn btn-primary btn-xs" data-toggle="tooltip" data-placement="bottom" title="Edit"><i class="fa fa-edit"></i></button> ');
    }
    //if (row.Status == "rerouted" && row.RefNoType == "SO" ) {
    //    if (allowUpdate === "True") htm.push('<button class="reroute btn btn-warning btn-xs" data-toggle="tooltip" data-placement="bottom" title="Reroute"><i class="fa fa-route"></i></button> ');
    //}

    return htm.join('');
}

function ActionFormatterUnit(value, row, index) {
    var htm = [];
    htm.push('<button class="show-unit btn btn-info btn-xs" data-toggle="tooltip" data-placement="bottom" title="Show Unit"><i class="fa fa-list-ol"></button>');
    return htm.join('');
}

function operateFormatter(options) {
    var btn = [];
    btn.push('<button onclick = "showHistoryTable()" class="btn btn-xs btn-primary" alt="Edit remarks">');
    btn.push('<i class="fa fa-edit"></i>');
    btn.push('</button>');
    return btn.join('');
}

function showModal(id = 'myModalRequest') {
    $('#' + id).modal("show");
}

function hideModal(id = 'myModalRequest') {
    $('#' + id).modal("hide");
}

window.EventsFormatter = {
    'click .approve': function (e, value, row, index) {
        if (!["request rerouted", "rerouted"].includes(row.Status)) {
            let formType = ['submit', 'revised'].includes(row.Status) ? 'AA' : 'AS'
            return window.location.href = myApp.root + 'DTS/CreateDeliveryRequisition?ID=' + row.ID + '&formType=' + formType;
        }

        $form.find("input[name=formType]").val("U");
        $("#myModalRequest .modal-title").html('APPROVAL - #' + row.KeyCustom);
        $("button[name=ReRoute]").hide();
        if (row.Status === 'complete') {
            $("button[name=Reject]").hide();
            $("button[name=Complete]").show();
            $("button[name=ForceComplete]").hide();
            $("button[name=Approve]").hide();
            $("button[name=Revise]").hide();
            $("button[name=Cancel]").show();
        } else if (row.Status === "submit") {
            $("button[name=Complete]").hide();
            $("button[name=Reject]").show();
            $("button[name=Approve]").show();
            $("button[name=Cancel]").show();
            $("button[name=Revise]").show();
            $("button[name=ForceComplete]").hide();
        } else if (row.Status === "revised") {
            $("button[name=Complete]").hide();
            $("button[name=Reject]").show();
            $("button[name=Approve]").show();
            $("button[name=Cancel]").show();
            $("button[name=Revise]").show();
            $("button[name=ForceComplete]").hide();
        } else if (row.Status === "approve" || row.Status === "booked") {
            $("button[name=Reject]").show();
            $("button[name=Cancel]").show();
            $("button[name=Complete]").show();
            $("button[name=ForceComplete]").show();
            $("button[name=Approve]").hide();
            $("button[name=Revise]").hide();
        } else if (row.Status === "rerouted") {
            $("button[name=Reject]").show();
            $("button[name=Cancel]").show();
            $("button[name=Complete]").show();
            $("button[name=ForceComplete]").hide();
            $("button[name=Approve]").hide();
            $("button[name=Revise]").show();
        }

        $.ajax({
            type: "GET",
            url: myApp.root + 'DTS/GetDRDetails?number=' + row.ID,
            beforeSend: function () {
                ShowLoading()
            },
            complete: function () {
                HideLoading()
            },
            dataType: "json",
            success: function (d) {
                if (d) {
                    rowSelected = d;
                    showModal();
                    $('.btn-refnotype').removeClass('active');
                    if (d.header.RefNoType == 'SO') {
                        $("#refSONo").parent().addClass('active')
                    } else if (d.header.RefNoType == 'STR') {
                        $("#refSTRNo").parent().addClass('active')
                    } else if (d.header.RefNoType == 'PO') {
                        $("#refPONo").parent().addClass('active')
                    } else if (d.header.RefNoType == 'DI') {
                        $("#refDINo").parent().addClass('active')
                    }
                    referenceEvent.fillFromSo(d, "U");
                } else {
                    invalidRef();
                    sAlert('Error', "Data not found!", "error");
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                invalidRef();
                sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
                // sAlert('Error', "SO NO: " + refNo + " IS NOT VALID!", "error");
            }
        });
    },
    'click .view': function (e, value, row, index) {
        if (!["request rerouted", "rerouted"].includes(row.Status)) {
            return window.location.href = myApp.root + 'DTS/CreateDeliveryRequisition?ID=' + row.ID + '&formType=AV';
        }

        $("#myModalRequest .modal-title").html('VIEW - #' + row.KeyCustom);
        $form.find("input[name=formType]").val("V");
        //$("myModalRequest .modal-title").html('VIEW DR');
        $("button[name=Reject]").hide();
        $("button[name=Complete]").hide();
        $("button[name=ForceComplete]").hide();
        $("button[name=Approve]").hide();
        $("button[name=Revise]").hide();
        $("button[name=ReRoute]").hide();
        $("button[name=Cancel]").show();
        $.ajax({
            type: "GET",
            url: myApp.root + 'DTS/GetDRDetails?number=' + row.ID,
            beforeSend: function () {
                ShowLoading()
            },
            complete: function () {
                HideLoading()
            },
            dataType: "json",
            success: function (d) {
                if (d) {
                    rowSelected = d;
                    showModal();
                    $('.btn-refnotype').removeClass('active');
                    if (d.header.RefNoType == 'SO') {
                        $("#refSONo").parent().addClass('active')
                    } else if (d.header.RefNoType == 'STR') {
                        $("#refSTRNo").parent().addClass('active')
                    } else if (d.header.RefNoType == 'PO') {
                        $("#refPONo").parent().addClass('active')
                    } else if (d.header.RefNoType == 'DI') {
                        $("#refDINo").parent().addClass('active')
                    }
                    referenceEvent.fillFromSo(d, "V");
                } else {
                    invalidRef();
                    sAlert('Error', "Data not found!", "error");
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                invalidRef();
                sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
                // sAlert('Error', "SO NO: " + refNo + " IS NOT VALID!", "error");
            }
        });
    },
    'click .show-unit': function (e, value, row, index) {
        $(".modal-title").html('Show Unit - #' + row.KeyCustom);
        $.ajax({
            type: "GET",
            url: myApp.root + 'DTS/GetDRUnits?number=' + row.ID,
            beforeSend: function () {
                ShowLoading()
            },
            complete: function () {
                HideLoading()
            },
            dataType: "json",
            success: function (d) {
                if (d) {
                    requestingFormModalUnit.initTableUnitInfo(d);
                    $("#myModalUnitOnly").modal("show");
                } else {
                    invalidRef();
                    sAlert('Error', "Data not found!", "error");
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                invalidRef();
                sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
            }
        });
    }

    ,
    'click .reroute':

        function (e, value, row, index) {
            $form.find("input[name=formType]").val("R");
            $("#myModalRequest .modal-title").html('REROUTE - #' + row.KeyCustom);
            $("button[name=Reject]").hide();
            $("button[name=Complete]").hide();
            $("button[name=ForceComplete]").hide();
            $("button[name=Approve]").hide();
            $("button[name=Revise]").hide();
            $("button[name=ReRoute]").show();
            $("button[name=Cancel]").show();

            $.ajax({
                type: "GET",
                url: myApp.root + 'DTS/GetDRDetails?number=' + row.ID,
                beforeSend: function () {
                    ShowLoading()
                },
                complete: function () {
                    HideLoading()
                },
                dataType: "json",
                success: function (d) {
                    if (d) {
                        rowSelected = d;
                        showModal();
                        $('.btn-refnotype').removeClass('active');
                        if (d.header.RefNoType == 'SO') {
                            $("#refSONo").parent().addClass('active')
                        } else if (d.header.RefNoType == 'STR') {
                            $("#refSTRNo").parent().addClass('active')
                        } else if (d.header.RefNoType == 'PO') {
                            $("#refPONo").parent().addClass('active')
                        } else if (d.header.RefNoType == 'DI') {
                            $("#refDINo").parent().addClass('active')
                        }
                        referenceEvent.formType = "R";
                        referenceEvent.fillFromSo(d, "R");
                    } else {
                        invalidRef();
                        sAlert('Error', "Data not found!", "error");
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    invalidRef();
                    sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
                }
            });
        }

    ,
    'click .removeaccesories':

        function (e, value, row, index) {


            var AccesoriesId = row.ID;
            swal({
                title: "Are you sure want to delete this data?",
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#F56954",
                confirmButtonText: "Yes",
                cancelButtonText: "No",
                closeOnConfirm: false,
                closeOnCancel: true
            }, function (isConfirm) {
                if (isConfirm) {
                    sweetAlert.close();
                    deleteAccesories(AccesoriesId);
                    //$("#table-hardcopyinvoice").bootstrapTable('destroy')
                    //return InitTablehardcopyInvoice();

                }
            });

        }

    ,
};

function deleteAccesories(ID) {
    $.ajax({
        cache: false,
        async: false,
        url: 'AccesoriesDelete',
        method: 'POST',
        data: {Id: ID},
        success: function (res) {
            if (res.status == "SUCCESS") {
                sAlert('Success', 'Success Remove!', 'success');
                $('#tableAccessories').bootstrapTable('destroy');
                GetAccessoriesUnit();
            } else {
                sAlert('Error', 'Failed Remove!', 'error');
            }
        },
        error: function (err) {
            sAlert('Error', 'Failed Remove!', 'error');
        }
    })
}

function sendReRoute() {
    var dataForm = $form.serializeArray().reduce(function (obj, item) {
        obj[item.name] = item.value;
        return obj;
    }, {});
    var formData = new FormData();
    formData.append("ID", $('#ID').val());
    formData.append("KeyCustom", $('#KeyCustom').val());
    formData.append("formType", "U");
    formData.append("CustID", $('#CustID').val());
    formData.append("CustName", $('#CustName').val());
    formData.append("CustAddress", $('#CustAddress').val());
    formData.append("PicName", $('#PicName').val());
    formData.append("PicHP", $('#PicHP').val());
    formData.append("Kecamatan", $('#Kecamatan').val());
    formData.append("Kabupaten", $('#Kabupaten').val());
    formData.append("Province", $('#Province').val());
    formData.append("RefNo", $('#refNo').val());

    if ($("#refSONo").parent().hasClass('active')) {
        formData.append("RefNoType", "SO");
        formData.append("SoNo", $('#SoNo').val());
        formData.append("SoDate", $('#SoDate').val());
    } else if ($("#refSTRNo").parent().hasClass('active')) {
        formData.append("RefNoType", "STR");
        formData.append("STRNo", $('#STRNo').val());
        formData.append("STRDate", $('#STRDate').val());
    } else if ($("#refPONo").parent().hasClass('active')) {
        formData.append("RefNoType", "PO");
        //formData.append("STRNo", $('#STRNo').val());
        //formData.append("STRDate", $('#STRDate').val());
    } else if ($("#refDINo").parent().hasClass('active')) {
        formData.append("RefNoType", "DI");
        formData.append("DINo", $('#DINo').val());
        formData.append("DIDate", $('#DIDate').val());
    }
    formData.append("Status", 'complete');
    formData.append("SDOC", $('#SDOC')[0].files[0]);
    formData.append("SDOC1", $('#SDOC1')[0].files[0]);
    formData.append("SDOC2", $('#SDOC2')[0].files[0]);

    $.ajax({
        type: "POST",
        url: myApp.root + 'DTS/DeliveryRequisitionReRouteForm',
        beforeSend: function () {
            ShowLoading();
            $("button[name=ReRoute]").attr("disabled", "disabled");
            $("button[name=Cancel]").attr("disabled", "disabled");
        },
        complete: function () {
            HideLoading();
        },
        data: formData,
        dataType: "json",
        contentType: false,
        processData: false,
        success: function (d) {
            HideLoading();
            if (d.Status == 0) {
                var message = '';
                var DRNo = dataForm['KeyCustom'];
                if (d.result != null) {
                    DRNo = d.result.KeyCustom;
                }
                sAlert('Success', 'Reroute NO ' + DRNo + ' Success', 'success');
                resetForm();
                hideModal();
            } else {
                $("button[name=ReRoute]").removeAttr("disabled");
                $("button[name=Cancel]").removeAttr("disabled");
                sAlert('Error', d.Msg, 'error');
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
            HideLoading();
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
            $("button[name=ReRoute]").removeAttr("disabled");
            $("button[name=Cancel]").removeAttr("disabled");
        }
    });
}

function htmlEncode(str) {
    return String(str).replace(/[^a-zA-Z 0-9'.<>]+/g, '').replace(/^\s+|\s+$/g, '')
}

function sendResponse(dataForm) {
    for (var i = 0; i < dataForm.length; i++) {
        htmlEncode(dataForm[i]);
    }

    console.log(dataForm)
    /*$.ajax({
        type: "POST",
        url: myApp.root + 'DTS/DeliveryValidateProccess',
        beforeSend: function () {
            ShowLoading();
            $("button[name=Reject]").attr("disabled", "disabled");
            $("button[name=Approve]").attr("disabled", "disabled");
            $("button[name=Complete]").attr("disabled", "disabled");
        },
        complete: function () {
            HideLoading();
        },
        data: dataForm,
        dataType: "json",
        success: function (d) {
            if (d.Status == 0) {
                if (d.result && d.result.Status == 'booked') {
                    sAlert('Warning', rowSelected.header.RefNoType + " status is still booking", 'warning');
                } else {
                    var message = (d.Msg !== undefined) ? d.Msg : '';
                    sAlert('Success', message, 'success');
                }
            } else {
                sAlert('Error', d.Msg, 'error');
            }
            $("[name=refresh]").trigger('click');
            hideModal();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        }
    });*/
}

function submitForm(ActType) {
    var dataForm = $form.serializeArray();

    if (ActType === "Reject" || ActType === "Revise") {
        dataForm.push({name: 'type', value: ActType});
        swal({
            title: ActType === "Revise" ? "Please Input Revise Note" : "Please Input Reject Note",
            type: "input",
            showCancelButton: true,
            closeOnConfirm: false,
            animation: "slide-from-top",
            inputPlaceholder: "Type a description"
        }, function (inputValue) {
            if (inputValue === false) return false;

            if (inputValue === "") {
                swal.showInputError("You must type something!");
                return false;
            }
            dataForm.push({name: 'RejectNote', value: inputValue});
            sendResponse(dataForm);
        });
    } else if (ActType === "Complete") {
        if (rowSelected.header.RefNoStatus == "PENDING") {
            if (rowSelected.header.Status == 'approve') {
                dataForm.push({name: 'type', value: 'Booked'});
                sendResponse(dataForm);

            } else {
                sAlert('Warning', rowSelected.header.RefNoType + " status is still booking", 'warning');

            }
        } else {
            dataForm.push({name: 'type', value: ActType});


            if ($('#formRequest input[name=SendEmailToTUService]').is(":checked") == false) {
                sAlert('Warning', " Please Choose Region ", 'warning');
                return;
            }

            if ($('#formRequest input[id=SendEmailToTUServiceEastIndonesia]').is(":checked") == true) {
                if ($('#SendEmailToServiceEastIndonesiaregion label input').is(':checked') == false) {
                    sAlert('Warning', " Please Choose MAIL TO SERVICE ", 'warning');
                    return;
                }
            } else if ($('#formRequest input[id=SendEmailToTUServiceEastJava]').is(":checked") == true) {
                if ($('#SendEmailToServiceEastJavaregion label input').is(':checked') == false) {
                    sAlert('Warning', " Please Choose MAIL TO SERVICE  ", 'warning');
                    return;
                }
            } else if ($('#formRequest input[id=SendEmailToTUServiceNorthKalimantan]').is(":checked") == true) {
                if ($('#SendEmailToServiceNorthKalimantanregion label input').is(':checked') == false) {
                    sAlert('Warning', " Please Choose MAIL TO SERVICE  ", 'warning');
                    return;
                }
            } else if ($('#formRequest input[id=SendEmailToTUServiceNorthSumatera]').is(":checked") == true) {
                if ($('#SendEmailToServiceNorthSumateraregion label input').is(':checked') == false) {
                    sAlert('Warning', " Please Choose MAIL TO SERVICE  ", 'warning');
                    return;
                }
            } else if ($('#formRequest input[id=SendEmailToTUServiceSouthKalimantan]').is(":checked") == true) {
                if ($('#SendEmailToServiceSouthKalimantanregion label input').is(':checked') == false) {
                    sAlert('Warning', " Please Choose MAIL TO SERVICE  ", 'warning');
                    return;
                }
            } else if ($('#formRequest input[id=SendEmailToTUServiceSouthSumatera]').is(":checked") == true) {
                if ($('#SendEmailToServiceSouthSumateraregion label input').is(':checked') == false) {
                    sAlert('Warning', " Please Choose MAIL TO SERVICE  ", 'warning');
                    return;
                }
            } else if ($('#formRequest input[id=SendEmailToTUServiceWestJava]').is(":checked") == true) {
                if ($('#SendEmailToServiceWestJavaregion label input').is(':checked') == false) {
                    sAlert('Warning', " Please Choose MAIL TO SERVICE  ", 'warning');
                    return;
                }
            }
            requestingFormModalComplete.initShow(rowSelected.header, rowSelected.details, rowSelected.header.Status);
            //Set Trigger SendEmail
            //SEND TO TU WAREHOUSE
            setInitValCheckSendEmail('SendEmailToCakung');
            setInitValCheckSendEmail('SendEmailToBalikPapan');
            setInitValCheckSendEmail('SendEmailToMakasar');
            setInitValCheckSendEmail('SendEmailToSurabaya');
            setInitValCheckSendEmail('SendEmailToBanjarMasin');
            setInitValCheckSendEmail('SendEmailToCileungsi');
            //Send TO TU Service
            setInitValCheckSendEmail('SendEmailToServiceTUAmbon');
            setInitValCheckSendEmail('SendEmailToServiceTUGorontalo');
            setInitValCheckSendEmail('SendEmailToServiceTUGosowong');
            setInitValCheckSendEmail('SendEmailToServiceTUMerauke');
            setInitValCheckSendEmail('SendEmailToServiceTUSorong');
            setInitValCheckSendEmail('SendEmailToServiceTUSurabaya');
            setInitValCheckSendEmail('SendEmailToServiceTUJayapura');
            setInitValCheckSendEmail('SendEmailToServiceTUKendari');
            setInitValCheckSendEmail('SendEmailToServiceTUKualaKencana');
            setInitValCheckSendEmail('SendEmailToServiceTUMakassar');
            setInitValCheckSendEmail('SendEmailToServiceTUManokwari');
            setInitValCheckSendEmail('SendEmailToServiceTUManado');
            setInitValCheckSendEmail('SendEmailToServiceTUNabire');
            setInitValCheckSendEmail('SendEmailToServiceTUPalu');
            setInitValCheckSendEmail('SendEmailToServiceTUSoroako');
            setInitValCheckSendEmail('SendEmailToServiceTUTernate');
            setInitValCheckSendEmail('SendEmailToServiceTUTimika');

            setInitValCheckSendEmail('SendEmailToServiceTUBatuhijau');
            setInitValCheckSendEmail('SendEmailToServiceTUDenpasar');
            setInitValCheckSendEmail('SendEmailToServiceTUKupang');
            setInitValCheckSendEmail('SendEmailToServiceTUMataram');
            setInitValCheckSendEmail('SendEmailToServiceTUSemarang');
            setInitValCheckSendEmail('SendEmailToServiceTUSurabaya');

            setInitValCheckSendEmail('SendEmailToServiceTUBalikpapan');
            setInitValCheckSendEmail('SendEmailToServiceTUBengalon');
            setInitValCheckSendEmail('SendEmailToServiceTUBontang');
            setInitValCheckSendEmail('SendEmailToServiceTULati');
            setInitValCheckSendEmail('SendEmailToServiceTUMelak');
            setInitValCheckSendEmail('SendEmailToServiceTUSamarinda');
            setInitValCheckSendEmail('SendEmailToServiceTUSangatta');
            setInitValCheckSendEmail('SendEmailToServiceTUSepari');
            setInitValCheckSendEmail('SendEmailToServiceTUTarakan');
            setInitValCheckSendEmail('SendEmailToServiceTJRedeb');


            setInitValCheckSendEmail('SendEmailToServiceTUPadang');
            setInitValCheckSendEmail('SendEmailToServiceTUPekanBaru');
            setInitValCheckSendEmail('SendEmailToServiceTUBandaAceh');
            setInitValCheckSendEmail('SendEmailToServiceTUMedan');
            setInitValCheckSendEmail('SendEmailToServiceTUMeulaboh');

            setInitValCheckSendEmail('SendEmailToServiceTUBanjarmasin');
            setInitValCheckSendEmail('SendEmailToServiceTUBatuKajang');
            setInitValCheckSendEmail('SendEmailToServiceTUBatulicin');
            setInitValCheckSendEmail('SendEmailToServiceTUMuaraTeweh');
            setInitValCheckSendEmail('SendEmailToServiceTUPangkalanBun');
            setInitValCheckSendEmail('SendEmailToServiceTUPontianak');
            setInitValCheckSendEmail('SendEmailToServiceTURantau');
            setInitValCheckSendEmail('SendEmailToServiceTUSatui');
            setInitValCheckSendEmail('SendEmailToServiceTUTanjung');
            setInitValCheckSendEmail('SendEmailToServiceTUSatui');

            setInitValCheckSendEmail('SendEmailToServiceTUBandung');
            setInitValCheckSendEmail('SendEmailToServiceTUBatam');
            setInitValCheckSendEmail('SendEmailToServiceTUBSD');
            setInitValCheckSendEmail('SendEmailToServiceTUCilegon');
            setInitValCheckSendEmail('SendEmailToServiceTUCirebon');
            setInitValCheckSendEmail('SendEmailToServiceTUKarimun');

            setInitValCheckSendEmail('SendEmailToServiceTUBandarLampung');
            setInitValCheckSendEmail('SendEmailToServiceTUBangkaBelitung');
            setInitValCheckSendEmail('SendEmailToServiceTUBengkulu');
            setInitValCheckSendEmail('SendEmailToServiceTUJambi');
            setInitValCheckSendEmail('SendEmailToServiceTUPalembang');
            setInitValCheckSendEmail('SendEmailToServiceTUTanjungEnim');
            setInitValCheckSendEmail('SendEmailToServiceTULubukLinggau');
            setInitValCheckSendEmail('SendEmailToServiceTUPrabumulih');


            setInitValCheckSendEmail('SendEmailToServiceTUSamarinda');
            setInitValCheckSendEmail('SendEmailToServiceTUBalikpapan');
            setInitValCheckSendEmail('SendEmailToServiceTUMakassar');
            setInitValCheckSendEmail('SendEmailToServiceTUSemarang');
            setInitValCheckSendEmail('SendEmailToServiceTUPontianak');
            setInitValCheckSendEmail('SendEmailToServiceTUBatuLicin');
            setInitValCheckSendEmail('SendEmailToServiceTUSangatta');
            setInitValCheckSendEmail('SendEmailToServiceTUBatuLicin');
            setInitValCheckSendEmail('SendEmailToServiceTUSangatta');
            setInitValCheckSendEmail('SendEmailToServiceTUKendari');
            setInitValCheckSendEmail('SendEmailToServiceTUMeulaboh');

            $("#myModalRequestComplete").modal("show");
        }
    } else if (ActType === "ForceComplete") {
        dataForm.push({name: 'type', value: ActType});
        requestingFormModalComplete.initShow(rowSelected.header, rowSelected.details);
        //SEND TO WAREHOUSER
        setInitValCheckSendEmail('SendEmailToCakung');
        setInitValCheckSendEmail('SendEmailToBalikPapan');
        setInitValCheckSendEmail('SendEmailToMakasar');
        setInitValCheckSendEmail('SendEmailToSurabaya');
        setInitValCheckSendEmail('SendEmailToBanjarMasin');
        //setInitValCheckSendEmail('SendEmailToPalembang');
        //setInitValCheckSendEmail('SendEmailToPekanBaru');
        setInitValCheckSendEmail('SendEmailToCileungsi');
        // SEND TO TU SERVICE
        setInitValCheckSendEmail('SendEmailToServiceTUAmbon');
        setInitValCheckSendEmail('SendEmailToServiceTUGorontalo');
        setInitValCheckSendEmail('SendEmailToServiceTUGosowong');
        setInitValCheckSendEmail('SendEmailToServiceTUMerauke');
        setInitValCheckSendEmail('SendEmailToServiceTUSorong');
        setInitValCheckSendEmail('SendEmailToServiceTUSurabaya');
        setInitValCheckSendEmail('SendEmailToServiceTUJayapura');
        setInitValCheckSendEmail('SendEmailToServiceTUKendari');
        setInitValCheckSendEmail('SendEmailToServiceTUKualaKencana');
        setInitValCheckSendEmail('SendEmailToServiceTUMakassar');
        setInitValCheckSendEmail('SendEmailToServiceTUManokwari');
        setInitValCheckSendEmail('SendEmailToServiceTUManado');
        setInitValCheckSendEmail('SendEmailToServiceTUNabire');
        setInitValCheckSendEmail('SendEmailToServiceTUPalu');
        setInitValCheckSendEmail('SendEmailToServiceTUSoroako');
        setInitValCheckSendEmail('SendEmailToServiceTUTernate');
        setInitValCheckSendEmail('SendEmailToServiceTUTimika');

        setInitValCheckSendEmail('SendEmailToServiceTUBatuhijau');
        setInitValCheckSendEmail('SendEmailToServiceTUDenpasar');
        setInitValCheckSendEmail('SendEmailToServiceTUKupang');
        setInitValCheckSendEmail('SendEmailToServiceTUMataram');
        setInitValCheckSendEmail('SendEmailToServiceTUSemarang');
        setInitValCheckSendEmail('SendEmailToServiceTUSurabaya');

        setInitValCheckSendEmail('SendEmailToServiceTUBalikpapan');
        setInitValCheckSendEmail('SendEmailToServiceTUBengalon');
        setInitValCheckSendEmail('SendEmailToServiceTUBontang');
        setInitValCheckSendEmail('SendEmailToServiceTULati');
        setInitValCheckSendEmail('SendEmailToServiceTUMelak');
        setInitValCheckSendEmail('SendEmailToServiceTUSamarinda');
        setInitValCheckSendEmail('SendEmailToServiceTUSangatta');
        setInitValCheckSendEmail('SendEmailToServiceTUSepari');
        setInitValCheckSendEmail('SendEmailToServiceTUTarakan');
        setInitValCheckSendEmail('SendEmailToServiceTJRedeb');


        setInitValCheckSendEmail('SendEmailToServiceTUPadang');
        setInitValCheckSendEmail('SendEmailToServiceTUPekanBaru');
        setInitValCheckSendEmail('SendEmailToServiceTUBandaAceh');
        setInitValCheckSendEmail('SendEmailToServiceTUMedan');
        setInitValCheckSendEmail('SendEmailToServiceTUMeulaboh');

        setInitValCheckSendEmail('SendEmailToServiceTUBanjarmasin');
        setInitValCheckSendEmail('SendEmailToServiceTUBatuKajang');
        setInitValCheckSendEmail('SendEmailToServiceTUBatulicin');
        setInitValCheckSendEmail('SendEmailToServiceTUMuaraTeweh');
        setInitValCheckSendEmail('SendEmailToServiceTUPangkalanBun');
        setInitValCheckSendEmail('SendEmailToServiceTUPontianak');
        setInitValCheckSendEmail('SendEmailToServiceTURantau');
        setInitValCheckSendEmail('SendEmailToServiceTUSatui');
        setInitValCheckSendEmail('SendEmailToServiceTUTanjung');
        setInitValCheckSendEmail('SendEmailToServiceTUSatui');

        setInitValCheckSendEmail('SendEmailToServiceTUBandung');
        setInitValCheckSendEmail('SendEmailToServiceTUBatam');
        setInitValCheckSendEmail('SendEmailToServiceTUBSD');
        setInitValCheckSendEmail('SendEmailToServiceTUCilegon');
        setInitValCheckSendEmail('SendEmailToServiceTUCirebon');
        setInitValCheckSendEmail('SendEmailToServiceTUKarimun');


        setInitValCheckSendEmail('SendEmailToServiceTUSamarinda');
        setInitValCheckSendEmail('SendEmailToServiceTUBalikpapan');
        setInitValCheckSendEmail('SendEmailToServiceTUMakassar');
        setInitValCheckSendEmail('SendEmailToServiceTUSemarang');
        setInitValCheckSendEmail('SendEmailToServiceTUPontianak');
        setInitValCheckSendEmail('SendEmailToServiceTUBatuLicin');
        setInitValCheckSendEmail('SendEmailToServiceTUSangatta');
        setInitValCheckSendEmail('SendEmailToServiceTUBatuLicin');
        setInitValCheckSendEmail('SendEmailToServiceTUSangatta');
        setInitValCheckSendEmail('SendEmailToServiceTUKendari');
        setInitValCheckSendEmail('SendEmailToServiceTUMeulaboh');

        $("#myModalRequestComplete").modal("show");
    } else if (ActType === "Approve") {
        dataForm.push({name: 'type', value: ActType});

        $('#myModalCkb').modal("show");
        $('#myModalCkb input[name="SendEmailToCkbSurabaya"]').prop("checked", $('#formRequest input[name="SendEmailToCkbSurabaya"]').is(":checked"));
        $('#myModalCkb input[name="SendEmailToCkbMakassar"]').prop("checked", $('#formRequest input[name="SendEmailToCkbMakassar"]').is(":checked"));
        $('#myModalCkb input[name="SendEmailToCkbCakungStandartKit"]').prop("checked", $('#formRequest input[name="SendEmailToCkbCakungStandartKit"]').is(":checked"));
        $('#myModalCkb input[name="SendEmailToCkbBalikpapan"]').prop("checked", $('#formRequest input[name="SendEmailToCkbBalikpapan"]').is(":checked"));
        $('#myModalCkb input[name="SendEmailToCkbBanjarmasin"]').prop("checked", $('#formRequest input[name="SendEmailToCkbBanjarmasin"]').is(":checked"));
        $('#CkbNotes').val('');
    } else if (ActType === "ReRoute") {
        sendReRoute();
    }
}

var requestingFormModalComplete = {
    $formEl: null,
    data: null,
    initShow: function (header, units, status) {
        $('.freight').addClass('hidden');
        var SELF = requestingFormModalComplete;
        SELF.data = {
            header: header,
            details: units.filter(function (item) {
                return item.Checked == 1;
            })
        };
        var modaTransport = $('#formRequest input[name="ModaTransport"]:checked').val();
        if (modaTransport == "SEA") {
            SELF.$formEl = $('#form-sea-freight');
            $('#myModalRequestComplete .modal-title').html('COMPLETE E-DELIVERY (SEA FREIGHT)');
            $('#sea-freight').removeClass('hidden');
        } else if (modaTransport == "LAND") {
            SELF.$formEl = $('#form-land-freight');
            $('#myModalRequestComplete .modal-title').html('COMPLETE E-DELIVERY (INLAND FREIGHT)');
            $('#land-freight').removeClass('hidden');
            SELF.initTableUnitInfo(SELF.data.details, status);
        } else if (modaTransport == "AIR") {
            SELF.$formEl = $('#form-air-freight');
            $('#myModalRequestComplete .modal-title').html('COMPLETE E-DELIVERY (AIR FREIGHT)');
            $('#air-freight').removeClass('hidden');
        } else if (modaTransport == "DRIVE") {
            SELF.$formEl = $('#form-drive-freight');
            $('#myModalRequestComplete .modal-title').html('COMPLETE E-DELIVERY (DRIVEN FREIGHT)');
            $('#drive-freight').removeClass('hidden');
            SELF.initTableFreightUnitInfo(SELF.data.details, status);
        }

    },
    initTableUnitInfo: function (units, status) {
        var $tableCUnit = $('#tableDRAccComplteUnit');

        if (status = 'rerouted') {
            for (var x in units) {
                units[x].VeselNoPolice = units[0].VeselNoPolice;
                units[x].DriverName = units[0].DriverName;
                units[x].DriverHp = units[0].DriverHp;
                units[x].PickUpPlan = dateFormatterV2(units[0].PickUpPlan);
                units[x].EstTimeArrival = dateFormatterV2(units[0].EstTimeArrival);
                units[x].EstTimeDeparture = dateFormatterV2(units[0].EstTimeDeparture);
            }
        } else {
            for (var x in units) {
                units[x].VeselNoPolice = '-';
                units[x].DriverName = '-';
                units[x].DriverHp = '-';
            }
        }

        $tableCUnit.bootstrapTable('destroy');
        $tableCUnit.bootstrapTable({
            cache: false,
            pagination: true,
            search: false,
            striped: true,
            clickToSelect: true,
            showColumns: false,
            showRefresh: false,
            smartDisplay: false,
            pageSize: '10',
            formatNoMatches: function () {
                return '<span class="noMatches">Set</span>';
            },
            data: units,
            editable: true,
        });
    },
    initTableFreightUnitInfo: function (units, status) {
        var $tableCUnit = $('#tableDriveFreightUnit');

        if (status = 'rerouted') {
            for (var x in units) {
                units[x].SIONumber = units[0].SIONumber;
                units[x].SIODate = dateFormatterV2(units[0].SIODate);
                units[x].OperatorName = units[0].OperatorName;
                units[x].OperatorHp = units[0].OperatorHp;
            }
        } else {
            for (var x in units) {
                units[x].SIONumber = '-';
                units[x].OperatorName = '-';
                units[x].OperatorHp = '-';
            }
        }

        $tableCUnit.bootstrapTable('destroy');
        $tableCUnit.bootstrapTable({
            cache: false,
            pagination: true,
            search: false,
            striped: true,
            clickToSelect: true,
            showColumns: false,
            showRefresh: false,
            smartDisplay: false,
            pageSize: '10',
            formatNoMatches: function () {
                return '<span class="noMatches">Set</span>';
            },
            data: units,
            editable: true,
        });
    },
}

function submitFormComplete() {
    var _FM = requestingFormModalComplete;
    var formData = new FormData();
    var detailUnits = [];
    var modaTransport = $('#formRequest input[name="ModaTransport"]:checked').val();
    if (modaTransport == "SEA") {
        detailUnits = _FM.data.details;
        for (var x in detailUnits) {
            detailUnits[x].VeselName = _FM.$formEl.find('input[name=VeselName]').val();
            detailUnits[x].PICName = _FM.$formEl.find('input[name=PICName]').val();
            detailUnits[x].PICHp = _FM.$formEl.find('input[name=PICHp]').val();
            detailUnits[x].PickUpPlan = _FM.$formEl.find('input[name=PickUpPlan]').val();
            detailUnits[x].EstTimeDeparture = _FM.$formEl.find('input[name=EstTimeDeparture]').val();
            detailUnits[x].EstTimeArrival = _FM.$formEl.find('input[name=EstTimeArrival]').val();
        }
        formData.append("Attachment1", $('#Attachment1-sea')[0].files[0]);
        formData.append("Attachment2", $('#Attachment2-sea')[0].files[0]);
    } else if (modaTransport == "LAND") {
        formData.append("Attachment1", $('#Attachment1-land')[0].files[0]);
        formData.append("Attachment2", $('#Attachment2-land')[0].files[0]);
        detailUnits = _FM.data.details;
        if (_FM.$formEl.find('input[Name="ApplyToAll"]').is(":checked")) {
            if (_FM.$formEl.find('input[name=VeselNoPolice]').val() == '') {
                sAlert('warning', "Please Fill textbox No.Polisi", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=DriverName]').val() == '') {
                sAlert('warning', "Please Fill textbox Driver Name", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=DriverHp]').val() == '') {
                sAlert('warning', "Please Fill textbox Driver HP", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=PickUpPlan]').val() == '') {
                sAlert('warning', "Please Fill textbox PickUp Plan", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=EstTimeDeparture]').val() == '') {
                sAlert('warning', "Please Fill textbox EstTimeDeparture ", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=EstTimeArrival]').val() == '') {
                sAlert('warning', "Please Fill textbox EstTimeArrival ", 'warning')
                return;
            }
            for (var x in detailUnits) {
                detailUnits[x].VeselNoPolice = _FM.$formEl.find('input[name=VeselNoPolice]').val();
                detailUnits[x].DriverName = _FM.$formEl.find('input[name=DriverName]').val();
                detailUnits[x].DriverHp = _FM.$formEl.find('input[name=DriverHp]').val();
                detailUnits[x].PickUpPlan = _FM.$formEl.find('input[name=PickUpPlan]').val();
                detailUnits[x].EstTimeDeparture = _FM.$formEl.find('input[name=EstTimeDeparture]').val();
                detailUnits[x].EstTimeArrival = _FM.$formEl.find('input[name=EstTimeArrival]').val();
            }
        } else {
            detailUnits = $('#tableDRAccComplteUnit').bootstrapTable('getData');
        }


    } else if (modaTransport == "AIR") {
        detailUnits = _FM.data.details;
        for (var x in detailUnits) {
            detailUnits[x].DANo = _FM.$formEl.find('input[name=DANo]').val();
            detailUnits[x].EstTimeDeparture = _FM.$formEl.find('input[name=EstTimeDeparture]').val();
            detailUnits[x].EstTimeArrival = _FM.$formEl.find('input[name=EstTimeArrival]').val();
        }
        formData.append("Attachment1", $('#Attachment1-air')[0].files[0]);
        formData.append("Attachment2", $('#Attachment2-air')[0].files[0]);
    } else if (modaTransport == "DRIVE") {
        detailUnits = _FM.data.details;
        if (_FM.$formEl.find('input[Name="ApplyToAll"]').is(":checked")) {
            if (_FM.$formEl.find('input[name=SIONumber]').val() == '') {
                sAlert('warning', "Please Fill textbox SIO Number", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=SIODate]').val() == '') {
                sAlert('warning', "Please Fill textbox SIO Date", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=OperatorName]').val() == '') {
                sAlert('warning', "Please Fill textbox Operator Name", 'warning')
                return;
            }
            if (_FM.$formEl.find('input[name=OperatorHp]').val() == '') {
                sAlert('warning', "Please Fill textbox Operator Hp", 'warning')
                return;
            }

            for (var x in detailUnits) {
                detailUnits[x].SIONumber = _FM.$formEl.find('input[name=SIONumber]').val();
                detailUnits[x].SIODate = _FM.$formEl.find('input[name=SIODate]').val();
                //detailUnits[x].OperatorID = _FM.$formEl.find('input[name=OperatorID]').val();
                detailUnits[x].OperatorName = _FM.$formEl.find('input[name=OperatorName]').val();
                detailUnits[x].OperatorHp = _FM.$formEl.find('input[name=OperatorHp]').val();
            }
        } else {
            detailUnits = $('#tableDriveFreightUnit').bootstrapTable('getData');
        }
        formData.append("Attachment1", $('#Attachment1-drive')[0].files[0]);
        formData.append("Attachment2", $('#Attachment2-drive')[0].files[0]);
    }
    _FM.data.header.ModaTransport = $('#formRequest input[name="ModaTransport"]:checked').val();
    _FM.data.header['SendEmailNotes'] = $('textarea[name="SendEmailNotes"]').val();
    if (_FM.data.header.Status = 'rerouted') {
        formData.append("SDOC", $('#SDOC')[0].files[0]);
        formData.append("SDOC1", $('#SDOC1')[0].files[0]);
        formData.append("SDOC2", $('#SDOC2')[0].files[0]);

    }
    _FM.data.header['SalesEmailAdditional'] = $("#SalesEmailAdditional").val();
    _FM.data.header['ExpectedTimeArrival'] = $('#formRequest input[name="ExpectedTimeArrival"]').val()
    _FM.data.header['ExpectedTimeLoading'] = $('#formRequest input[name="ExpectedTimeLoading"]').val()
    // TU WAREHOUSE
    _FM.data.header.SendEmailToCakung = $('#formRequest input[name="SendEmailToCakung"]').is(":checked");
    _FM.data.header.SendEmailToBalikPapan = $('#formRequest input[name="SendEmailToBalikPapan"]').is(":checked");
    _FM.data.header.SendEmailToMakasar = $('#formRequest input[name="SendEmailToMakasar"]').is(":checked");
    _FM.data.header.SendEmailToSurabaya = $('#formRequest input[name="SendEmailToSurabaya"]').is(":checked");
    _FM.data.header.SendEmailToBanjarMasin = $('#formRequest input[name="SendEmailToBanjarMasin"]').is(":checked");
    _FM.data.header.SendEmailToCileungsi = $('#formRequest input[name="SendEmailToCileungsi"]').is(":checked");
    // TU SERVICE
    _FM.data.header.SendEmailToServiceTUAmbon = $('#formRequest input[name="SendEmailToServiceTUAmbon"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUGorontalo = $('#formRequest input[name="SendEmailToServiceTUGorontalo"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUGosowong = $('#formRequest input[name="SendEmailToServiceTUGosowong"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMerauke = $('#formRequest input[name="SendEmailToServiceTUMerauke"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSorong = $('#formRequest input[name="SendEmailToServiceTUSorong"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSurabaya = $('#formRequest input[name="SendEmailToServiceTUSurabaya"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUJayapura = $('#formRequest input[name="SendEmailToServiceTUJayapura"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUKendari = $('#formRequest input[name="SendEmailToServiceTUKendari"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUKualaKencana = $('#formRequest input[name="SendEmailToServiceTUKualaKencana"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMakassar = $('#formRequest input[name="SendEmailToServiceTUMakassar"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUManokwari = $('#formRequest input[name="SendEmailToServiceTUManokwari"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUManado = $('#formRequest input[name="SendEmailToServiceTUManado"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUNabire = $('#formRequest input[name="SendEmailToServiceTUNabire"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPalu = $('#formRequest input[name="SendEmailToServiceTUPalu"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSoroako = $('#formRequest input[name="SendEmailToServiceTUSoroako"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUTernate = $('#formRequest input[name="SendEmailToServiceTUTernate"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUTimika = $('#formRequest input[name="SendEmailToServiceTUTimika"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBatuhijau = $('#formRequest input[name="SendEmailToServiceTUBatuhijau"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUDenpasar = $('#formRequest input[name="SendEmailToServiceTUDenpasar"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUKupang = $('#formRequest input[name="SendEmailToServiceTUKupang"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMataram = $('#formRequest input[name="SendEmailToServiceTUMataram"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSemarang = $('#formRequest input[name="SendEmailToServiceTUSemarang"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSurabaya = $('#formRequest input[name="SendEmailToServiceTUSurabaya"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBalikpapan = $('#formRequest input[name="SendEmailToServiceTUBalikpapan"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBengalon = $('#formRequest input[name="SendEmailToServiceTUBengalon"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBontang = $('#formRequest input[name="SendEmailToServiceTUBontang"]').is(":checked");
    _FM.data.header.SendEmailToServiceTULati = $('#formRequest input[name="SendEmailToServiceTULati"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMelak = $('#formRequest input[name="SendEmailToServiceTUMelak"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSamarinda = $('#formRequest input[name="SendEmailToServiceTUSamarinda"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSangatta = $('#formRequest input[name="SendEmailToServiceTUSangatta"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSepari = $('#formRequest input[name="SendEmailToServiceTUSepari"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUTarakan = $('#formRequest input[name="SendEmailToServiceTUTarakan"]').is(":checked");
    _FM.data.header.SendEmailToServiceTJRedeb = $('#formRequest input[name="SendEmailToServiceTJRedeb"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMedan = $('#formRequest input[name="SendEmailToServiceTUMedan"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPadang = $('#formRequest input[name="SendEmailToServiceTUPadang"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPekanBaru = $('#formRequest input[name="SendEmailToServiceTUPekanBaru"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBandaAceh = $('#formRequest input[name="SendEmailToServiceTUBandaAceh"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMedan = $('#formRequest input[name="SendEmailToServiceTUMedan"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMeulaboh = $('#formRequest input[name="SendEmailToServiceTUMeulaboh"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBanjarmasin = $('#formRequest input[name="SendEmailToServiceTUBanjarmasin"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBatuKajang = $('#formRequest input[name="SendEmailToServiceTUBatuKajang"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBatulicin = $('#formRequest input[name="SendEmailToServiceTUBatulicin"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMuaraTeweh = $('#formRequest input[name="SendEmailToServiceTUMuaraTeweh"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPangkalanBun = $('#formRequest input[name="SendEmailToServiceTUPangkalanBun"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPontianak = $('#formRequest input[name="SendEmailToServiceTUPontianak"]').is(":checked");
    _FM.data.header.SendEmailToServiceTURantau = $('#formRequest input[name="SendEmailToServiceTURantau"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSatui = $('#formRequest input[name="SendEmailToServiceTUSatui"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUTanjung = $('#formRequest input[name="SendEmailToServiceTUTanjung"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBandarLampung = $('#formRequest input[name="SendEmailToServiceTUBandarLampung"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBangkaBelitung = $('#formRequest input[name="SendEmailToServiceTUBangkaBelitung"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBengkulu = $('#formRequest input[name="SendEmailToServiceTUBengkulu"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUJambi = $('#formRequest input[name="SendEmailToServiceTUJambi"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPalembang = $('#formRequest input[name="SendEmailToServiceTUPalembang"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUTanjungEnim = $('#formRequest input[name="SendEmailToServiceTUTanjungEnim"]').is(":checked");
    _FM.data.header.SendEmailToServiceTULubukLinggau = $('#formRequest input[name="SendEmailToServiceTULubukLinggau"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPrabumulih = $('#formRequest input[name="SendEmailToServiceTUPrabumulih"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBandung = $('#formRequest input[name="SendEmailToServiceTUBandung"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBatam = $('#formRequest input[name="SendEmailToServiceTUBatam"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBSD = $('#formRequest input[name="SendEmailToServiceTUBSD"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUCilegon = $('#formRequest input[name="SendEmailToServiceTUCilegon"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUCirebon = $('#formRequest input[name="SendEmailToServiceTUCirebon"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUKarimun = $('#formRequest input[name="SendEmailToServiceTUKarimun"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSamarinda = $('#formRequest input[name="SendEmailToServiceTUSamarinda"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBalikpapan = $('#formRequest input[name="SendEmailToServiceTUBalikpapan"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMakassar = $('#formRequest input[name="SendEmailToServiceTUMakassar"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSemarang = $('#formRequest input[name="SendEmailToServiceTUSemarang"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUPontianak = $('#formRequest input[name="SendEmailToServiceTUPontianak"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUBatuLicin = $('#formRequest input[name="SendEmailToServiceTUBatuLicin"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUSangatta = $('#formRequest input[name="SendEmailToServiceTUSangatta"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUKendari = $('#formRequest input[name="SendEmailToServiceTUKendari"]').is(":checked");
    _FM.data.header.SendEmailToServiceTUMeulaboh = $('#formRequest input[name="SendEmailToServiceTUMeulaboh"]').is(":checked");
    // TU CKB
    _FM.data.header.SendEmailToCkbSurabaya = $('#formRequest input[name="SendEmailToCkbSurabaya"]').is(":checked");
    _FM.data.header.SendEmailToCkbMakassar = $('#formRequest input[name="SendEmailToCkbMakassar"]').is(":checked");
    _FM.data.header.SendEmailToCkbCakungStandartKit = $('#formRequest input[name="SendEmailToCkbCakungStandartKit"]').is(":checked");
    _FM.data.header.SendEmailToCkbBalikpapan = $('#formRequest input[name="SendEmailToCkbBalikpapan"]').is(":checked");
    _FM.data.header.SendEmailToCkbBanjarmasin = $('#formRequest input[name="SendEmailToCkbBanjarmasin"]').is(":checked");


    _FM.data.header.ForceComplete = ($ActType == 'ForceComplete') ? true : false;
    for (var name in _FM.data.header) {
        var val = _FM.data.header[name];
        if (val != null && val != "null") {
            formData.append(name, val);
        }
    }
    if (modaTransport == "LAND") {
        for (var nameunit in detailUnits) {
            if (_FM.$formEl.find('input[Name="ApplyToAll"]').is(":checked") == false) {
                var val = detailUnits[nameunit];
                if (val.VeselNoPolice == "-" || val.VeselNoPolice == null) {
                    sAlert('warning', "Please Fill No.Polisi", 'warning')
                    return;
                }
                if (val.DriverName == "-" || val.DriverName == null) {
                    sAlert('warning', "Please Fill Driver Name", 'warning')
                    return;
                }
                if (val.DriverHp == "-" || val.DriverHp == null) {
                    sAlert('warning', "Please Fill Driver HP", 'warning')
                    return;
                }
            }
        }
    }
    if (modaTransport == "DRIVE") {
        for (var nameunit in detailUnits) {
            if (_FM.$formEl.find('input[Name="ApplyToAll"]').is(":checked") == false) {
                var val = detailUnits[nameunit];
                if (val.SIONumber == "-" || val.SIONumber == null) {
                    sAlert('warning', "Please Fill SIO Number", 'warning')
                    return;
                }
                if (val.SIODate == "-" || val.SIODate == null) {
                    sAlert('warning', "Please Fill SIO Date", 'warning')
                    return;
                }
                if (val.OperatorName == "-" || val.OperatorName == null) {
                    sAlert('warning', "Please Fill Operator Name", 'warning')
                    return;
                }
                if (val.OperatorHp == "-" || val.OperatorHp == null) {
                    sAlert('warning', "Please Fill Operator Hp", 'warning')
                    return;
                }
            }
        }
    }

    console.log(detailUnits)
    formData.append('detailUnits', JSON.stringify(detailUnits));
    formData.append('ExpectedTimeDeparture', $('#ExpectedTimeDeparture').val())

    $.ajax({
        type: "POST",
        url: myApp.root + 'DTS/DeliveryCompleteProccess',
        beforeSend: function () {
            ShowLoading();
            $("button[name=SaveComplete]").attr("disabled", "disabled");
        },
        complete: function () {
            HideLoading();
            $("button[name=SaveComplete]").removeAttr("disabled");
        },
        data: formData,
        dataType: "json",
        contentType: false,
        processData: false,
        success: function (d) {
            HideLoading();
            if (d.status == 0) {
                sAlert('Success', 'Modify data DR Success And SAP Status ' + d.Msg, 'success');
                resetForm();
                hideModal('myModalRequestComplete');
                hideModal();
            } else {
                sAlert('Error', d.Msg, 'error');
                $("button[name=Save]").removeAttr("disabled");
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        }
    });
}

function setActionCheckSendEmail(mailName) {
    $('input[name="' + mailName + '"]').change(function (e) {
        var value = $(this).is(":checked");
        $('input[name="' + mailName + '"]').each(function () {
            $(this).prop("checked", value);
        });
    });
}

function setInitValCheckSendEmail(mailName) {
    $('#myModalRequestComplete input[name="' + mailName + '"]')
        .prop("checked", $('#formRequest input[name="' + mailName + '"]').is(":checked"));
}


var filterStatus = {
    "submit": "NEW",
    "revise": "NEED REVISION",
    "revised": "REVISED",
    "approve": "IN PROGRESS",
    "booked": "BOOKED",
    "complete": "COMPLETED",
    "rerouted": "REROUTED",
    "reject": "REJECTED"
};
var columnList = [
    [
        {
            field: 'ID',
            title: 'ACTION',
            halign: 'center',
            valign: 'middle',
            align: 'left',
            rowspan: 2,
            formatter: ActionFormatter,
            events: EventsFormatter,
            class: 'text-nowrap'
            //filterControl: "input",
            //sortable: true
        },

        {
            field: 'KeyCustom',
            title: 'DR NO.',
            halign: 'center',
            align: 'center',
            rowspan: 2,
            class: 'text-nowrap',
            filterControl: "input",
            //filterData: 'KeyCustom',
            sortable: true
        },
        {
            field: 'CreateDate',
            title: 'CREATE DATE',
            halign: 'center',
            align: 'center',
            rowspan: 2,
            class: 'text-nowrap',
            filterControl: "input",
            formatter: dateFormatter,
            sortable: true
        },
        {
            field: 'Status',
            title: 'STATUS',
            halign: 'center',
            align: 'left',
            formatter: statusFormatter,
            rowspan: 2,
            class: 'text-nowrap',
            filterControl: "select",
            filterData: 'var:filterStatus',
            sortable: true
        },
        {
            field: '',
            title: 'REQUESTER',
            halign: 'center',
            colspan: 2,
            align: 'left',
            class: 'text-nowrap'
        },
        {
            field: 'Unit',
            title: 'TYPE',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            rowspan: 2,
            filterControl: "select",
            sortable: true
        },
        {
            field: 'DetailUnit',
            title: 'UNIT',
            halign: 'center',
            valign: 'middle',
            align: 'center',
            rowspan: 2,
            formatter: ActionFormatterUnit,
            events: EventsFormatter,
            class: 'text-nowrap'
            //sortable: true   
        },
        {
            field: 'Origin',
            title: 'FROM (ORIGIN)',
            halign: 'center',
            align: 'left',
            class: 'text-nowrap',
            rowspan: 2,
            filterControl: "input",
            formatter: formatUpperCase,
            sortable: true
        },
        {
            field: '',
            title: 'DESTINATION',
            halign: 'center',
            colspan: 2,
            align: 'left',
            class: 'text-nowrap'
        },
        {
            field: '',
            title: 'RECEIVER',
            halign: 'center',
            colspan: 2,
            align: 'left',
            class: 'text-nowrap'
        },
        {
            field: 'ExpectedTimeLoading',
            title: 'ETD',
            halign: 'center',
            align: 'left',
            class: 'text-nowrap',
            rowspan: 2,
            sortable: true,
            filterControl: "datepicker",
            formatter: formatDateBT,
        },
    ],
    [

        {
            field: 'ReqName',
            title: 'NAME',
            halign: 'center',
            class: 'text-nowrap',
            align: 'left',
            filterControl: "input",
            formatter: formatUpperCase,
            sortable: true
        },
        {
            field: 'ReqHp',
            title: 'PHONE NO',
            class: 'text-nowrap',
            halign: 'center',
            align: 'left',
            filterControl: "input",
            sortable: true
        },
        {
            field: 'CustName',
            title: 'CUSTOMER NAME',
            halign: 'center',
            class: 'text-nowrap',
            align: 'left',
            filterControl: "input",
            formatter: formatUpperCase,
            sortable: true
        },
        {
            field: 'Kabupaten',
            title: 'KABUPATEN',
            halign: 'center',
            align: 'left',
            class: 'text-nowrap',
            filterControl: "input",
            formatter: formatUpperCase,
            sortable: true,
        },
        {
            field: 'PicName',
            title: 'NAME',
            halign: 'center',
            class: 'text-nowrap',
            align: 'left',
            filterControl: "input",
            formatter: formatUpperCase,
            sortable: true
        },
        {
            field: 'PicHP',
            title: 'CONTACT',
            halign: 'center',
            align: 'left',
            class: 'text-nowrap',
            filterControl: "input",
            sortable: true
        },
    ]
];

function GetAccessoriesUnit() {
    var HeaderId = $('#myModalAccesories').find('input[Id="HeaderID"]').val();
    $('#tableAccessories').bootstrapTable({
        url: myApp.root + 'DTS/GetAccessoriesUnitByHeaderId',
        queryParams: function (params) {
            var query = {
                HeaderId: HeaderId,
            }
            return query;
        },
        responseHandler: function (res) {
            return res.result;
        },
        columns: [{
            field: 'ID',
            title: 'Action',
            align: 'center',
            class: 'clickable-row',
            events: EventsFormatter,
            width: '10',
            formatter: function (row, data, index) {

                var btnViewNote6 = `<a class="removeaccesories btn btn-light btn-xs" onclick ="removeaccesories()" title="Remove"><i class="fa fa-trash" title="Remove"></i></a>`;
                var ActionItem6 = [btnViewNote6].join('&nbsp;');
                return ActionItem6
            }
        },

            {
                title: 'SerialNumber',
                field: 'SerialNumber',
                align: 'center',
                width: '120'
            },
            {
                title: 'AccesoriesName',
                field: 'AccesoriesName',
                align: 'center',
                width: '120'
            },
            {
                title: 'Qty',
                field: 'Qty',
                align: 'center',
                width: '120'
            }]
    })
}

function GetAccessoriesName() {
    $("#accessories").select2({
        placeholder: 'Accessories',
        dropdownParent: $('#myModalAccesories'),
        ajax: {
            url: myApp.root + 'DTS/GetAccessories',
            async: false,
            dataType: 'json',

            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.Id;
                    obj.text = obj.AccessoriesName;
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}

function GetSerialNumber(HeaderID) {
    $("#SerialNumber").select2({
        placeholder: 'Serial Number',
        dropdownParent: $('#myModalAccesories'),
        ajax: {
            url: myApp.root + 'DTS/GetSerialNumber',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    HeaderID: HeaderID
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.SerialNumber;
                    obj.text = obj.SerialNumber;
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
}

$(function () {
    $(".processForm").click(function () {
        var act = $(this).attr('name');
        $ActType = act;
        if (act == 'Reject' || act == 'Revise') {
            submitForm(act);
        } else {
            var isValid = $form.valid();
            if (isValid) {
                submitForm(act);
            }
        }
    });
    $("#btnAccesories").click(function () {

        $('#myModalAccesories input[name=Accessories]').is(":checked") == false;
        $("#AccessoriesOthers").attr('readonly', true);
        var dataform = $form.serializeArray();
        var HeaderID = dataform[0].value;
        $("#myModalAccesories").modal("show");
        $("#SerialNumber").val('');
        $("#accessories").val('');
        $("#qty").val('');
        $("#AccessoriesOthers").val('');
        $('#tableAccessories').bootstrapTable('destroy');
        $('#myModalAccesories').find('input[Id="HeaderID"]').val(HeaderID);
        $("#accessories").attr("disabled", false);
        GetSerialNumber(HeaderID);
        GetAccessoriesName();
        GetAccessoriesUnit();
    });

    $table.bootstrapTable({
        cache: false,
        pagination: true,
        search: false,
        striped: true,
        clickToSelect: true,
        toolbar: '.toolbar',
        toolbarAlign: 'left',
        sidePagination: 'server',
        showColumns: false,
        showRefresh: true,
        smartDisplay: false,
        ageSize: '10',
        fixedNumber: '3',
        filterControl: true,
        searchOnEnterKey: false,
        formatNoMatches: function () {
            return '<span class="noMatches">-</span>';
        },
        rowStyle: function rowStyle(row, index) {
            var css = '';
            if (row.Status == 'submit' || row.Status == 'approve') {
                var a = moment(row.UpdateDate);
                var b = moment();
                if (b.diff(a, 'days') > 1) {
                    css = {
                        css: {
                            background: 'rgba(245, 105, 84, 0.4)',
                            border: '#f4543c',
                        }
                    };
                }
            }
            return css;
        },
        columns: columnList
    });
    var today = localStorage.getItem("today")
    if (today == 'today') {
        window.pis.table({
            objTable: $table,
            urlSearch: '/DTS/DeliveryRequisitionIncomingPage',
            urlPaging: '/DTS/DeliveryRequisitionIncomingPageXt',
            searchParams: {
                typesearch: 'incoming',
                requestor: false,
                today: today
                //custName:'',
                //origin:'',
            },
            autoLoad: true
        });

    } else {
        window.pis.table({
            objTable: $table,
            urlSearch: '/DTS/DeliveryRequisitionPage',
            urlPaging: '/DTS/DeliveryRequisitionPageXt',
            searchParams: {
                typeData: 'validation',
                requestor: false,
                //custName:'',
                //origin:'',
            },
            autoLoad: true
        });
    }

    $("#mySearch").insertBefore($("[name=refresh]"));

    $("#btnExportDR").click(function () {
        var options = $table.bootstrapTable('getOptions');
        enableLink(false);
        $.ajax({
            url: "/DTS/DownloadDeliveryRequisition",
            type: 'POST',
            dataType: "json",
            data: {
                requestor: false,
                filterColumns: options.valuesFilterControl,
            },
            success: function (guid) {
                enableLink(true);
                window.open('/DTS/DownloadToExcelDeliveryRequisition?guid=' + guid, '_blank');
            },
            cache: false
        });
    });


    $('input[name="SendEmailToCkbSurabaya"]').change(function (e) {
        var value = $(this).is(":checked");
        $('input[name="SendEmailToCkbSurabaya"]').each(function () {
            $(this).prop("checked", value);
        });
    });
    $('input[name="SendEmailToCkbMakassar"]').change(function (e) {
        var value = $(this).is(":checked");
        $('input[name="SendEmailToCkbMakassar"]').each(function () {
            $(this).prop("checked", value);
        });
    });
    $('input[name="SendEmailToCkbCakungStandartKit"]').change(function (e) {
        var value = $(this).is(":checked");
        $('input[name="SendEmailToCkbCakungStandartKit"]').each(function () {
            $(this).prop("checked", value);
        });
    });
    $('input[name="SendEmailToCkbBalikpapan"]').change(function (e) {
        var value = $(this).is(":checked");
        $('input[name="SendEmailToCkbBalikpapan"]').each(function () {
            $(this).prop("checked", value);
        });
    });
    $('input[name="SendEmailToCkbBanjarmasin"]').change(function (e) {
        var value = $(this).is(":checked");
        $('input[name="SendEmailToCkbBanjarmasin"]').each(function () {
            $(this).prop("checked", value);
        });
    });

    setActionCheckSendEmail('SendEmailToCakung');
    setActionCheckSendEmail('SendEmailToBalikPapan');
    setActionCheckSendEmail('SendEmailToMakasar');
    setActionCheckSendEmail('SendEmailToSurabaya');
    setActionCheckSendEmail('SendEmailToBanjarMasin');
    setActionCheckSendEmail('SendEmailToServiceTUAmbon');
    setActionCheckSendEmail('SendEmailToServiceTUGorontalo');
    setActionCheckSendEmail('SendEmailToServiceTUGosowong');
    setActionCheckSendEmail('SendEmailToServiceTUMerauke');
    setActionCheckSendEmail('SendEmailToServiceTUSorong');
    setActionCheckSendEmail('SendEmailToServiceTUSurabaya');
    setActionCheckSendEmail('SendEmailToServiceTUJayapura');
    setActionCheckSendEmail('SendEmailToServiceTUKendari');
    setActionCheckSendEmail('SendEmailToServiceTUKualaKencana');
    setActionCheckSendEmail('SendEmailToServiceTUMakassar');
    setActionCheckSendEmail('SendEmailToServiceTUManokwari');
    setActionCheckSendEmail('SendEmailToServiceTUManado');
    setActionCheckSendEmail('SendEmailToServiceTUNabire');
    setActionCheckSendEmail('SendEmailToServiceTUPalu');
    setActionCheckSendEmail('SendEmailToServiceTUSoroako');
    setActionCheckSendEmail('SendEmailToServiceTUTernate');
    setActionCheckSendEmail('SendEmailToServiceTUTimika');
    setActionCheckSendEmail('SendEmailToServiceTUBatuhijau');
    setActionCheckSendEmail('SendEmailToServiceTUDenpasar');
    setActionCheckSendEmail('SendEmailToServiceTUKupang');
    setActionCheckSendEmail('SendEmailToServiceTUMataram');
    setActionCheckSendEmail('SendEmailToServiceTUSemarang');
    setActionCheckSendEmail('SendEmailToServiceTUSurabaya');
    setActionCheckSendEmail('SendEmailToServiceTUBalikpapan');
    setActionCheckSendEmail('SendEmailToServiceTUBengalon');
    setActionCheckSendEmail('SendEmailToServiceTUBontang');
    setActionCheckSendEmail('SendEmailToServiceTULati');
    setActionCheckSendEmail('SendEmailToServiceTUMelak');
    setActionCheckSendEmail('SendEmailToServiceTUSamarinda');
    setActionCheckSendEmail('SendEmailToServiceTUSangatta');
    setActionCheckSendEmail('SendEmailToServiceTUSepari');
    setActionCheckSendEmail('SendEmailToServiceTUTarakan');
    setActionCheckSendEmail('SendEmailToServiceTJRedeb');
    setActionCheckSendEmail('SendEmailToServiceTUMedan');
    setActionCheckSendEmail('SendEmailToServiceTUPadang');
    setActionCheckSendEmail('SendEmailToServiceTUPekanBaru');
    setActionCheckSendEmail('SendEmailToServiceTUBandaAceh');

    setActionCheckSendEmail('SendEmailToServiceTUMeulaboh');
    setActionCheckSendEmail('SendEmailToServiceTUBanjarmasin');
    setActionCheckSendEmail('SendEmailToServiceTUBatuKajang');
    setActionCheckSendEmail('SendEmailToServiceTUBatulicin');
    setActionCheckSendEmail('SendEmailToServiceTUMuaraTeweh');
    setActionCheckSendEmail('SendEmailToServiceTUPangkalanBun');
    setActionCheckSendEmail('SendEmailToServiceTUPontianak');
    setActionCheckSendEmail('SendEmailToServiceTURantau');
    setActionCheckSendEmail('SendEmailToServiceTUSatui');
    setActionCheckSendEmail('SendEmailToServiceTUTanjung');
    setActionCheckSendEmail('SendEmailToServiceTUSatui');
    setActionCheckSendEmail('SendEmailToServiceTUBandung');
    setActionCheckSendEmail('SendEmailToServiceTUBatam');
    setActionCheckSendEmail('SendEmailToServiceTUBSD');
    setActionCheckSendEmail('SendEmailToServiceTUCilegon');
    setActionCheckSendEmail('SendEmailToServiceTUCirebon');
    setActionCheckSendEmail('SendEmailToServiceTUKarimun');
    setActionCheckSendEmail('SendEmailToServiceTUSamarinda');
    setActionCheckSendEmail('SendEmailToServiceTUBalikpapan');
    setActionCheckSendEmail('SendEmailToServiceTUMakassar');
    setActionCheckSendEmail('SendEmailToServiceTUSemarang');
    setActionCheckSendEmail('SendEmailToServiceTUPontianak');
    setActionCheckSendEmail('SendEmailToServiceTUBatuLicin');
    setActionCheckSendEmail('SendEmailToServiceTUSangatta');
    setActionCheckSendEmail('SendEmailToServiceTUBatuLicin');
    setActionCheckSendEmail('SendEmailToServiceTUSangatta');
    setActionCheckSendEmail('SendEmailToServiceTUKendari');
    setActionCheckSendEmail('SendEmailToServiceTUMeulaboh');

    $('input[name="SendEmailCheckAll"]').change(function (e) {
        var value = $(this).is(":checked");
        $('div.checkbox.sendmail').find('input[type="checkbox"]').prop("checked", value);
        $('div.checkbox.sendmail').find('input[type="checkbox"]').trigger('change');
    });

    $('#ApproveOk').click(function () {
        var dataForm = $form.serializeArray();
        dataForm.push({name: 'type', value: "Approve"});
        dataForm.push({name: 'RejectNote', value: $('#CkbNotes').val()});
        console.log(dataForm)
        // sendResponse(dataForm);
        hideModal('myModalCkb');
    });

    //$("button[name=NewDriveFreight]").on('click', function () {
    //    $(this).attr("disabled", "disabled");
    //    var index = $("table tbody tr:last-child").index();
    //    var row =
    //        "<tr>" +
    //        '<td><input type="text" class="form-control" name="name" id="name"></td>' +
    //        '<td><input type="text" class="form-control" name="department" id="department"></td>' +
    //        '<td><input type="text" class="form-control" name="phone" id="phone"></td>' +
    //        '<td><input type="text" class="form-control" name="phone" id="phone"></td>' +
    //        "</tr>";
    //    $("tableDriveFreightUnit").append(row);
    //    $("table tbody tr")
    //        .eq(index + 1)
    //        .find(".add, .edit")
    //        .toggle();
    //});

    $("button[name=SaveComplete]").on('click', function () {
        var _FM = requestingFormModalComplete;
        var validator = _FM.$formEl.validate({
            ignore: ":hidden",
            highlight: function (element, errorClass, validClass) {
                _FM.$formEl.find("div[for=" + element.name + "]").show();
            },
            unhighlight: function (element, errorClass, validClass) {
                $(element).removeClass(errorClass).addClass(validClass);
                if (element.name && element.name != "") {
                    _FM.$formEl.find("div[for=" + element.name + "]").hide();
                }
            }
        });
        var isValid = _FM.$formEl.valid();
        if (isValid) {
            submitFormComplete();
        } else {
            $.each(validator.errorMap, function (index, value) {
                console.log('Id: ' + index + ' Message: ' + value);
            });
        }
    });

    $("#OperatorID").select2({
        placeholder: 'Nama operator',
        dropdownParent: $('#myModalRequestComplete'),
        minimumInputLength: 3,
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployee',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.UserID;
                    obj.text = obj.FullName;
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
    $('#OperatorID').on('select2:select', function (e) {
        var data = e.params.data;
        $("div[for=OperatorID]").hide();
        $("input[name=OperatorName]").val(data.FullName);
        $("input[name=OperatorHp]").val(data.Phone);
    });
});

$("#myModalAccesories").on('show.bs.modal', function () {

    $('input[type=radio][name=Accessories]').change(function () {
        $("#AccessoriesOthers").val('');
        if ($('#myModalAccesories input[name=Accessories]').is(":checked") == true) {
            $("#AccessoriesOthers").removeAttr('readonly');
        } else {
            $("#AccessoriesOthers").attr('readonly', true);
        }
    });


});

function SubmitAccesories() {
    var HeaderId = $('#myModalAccesories').find('input[Id="HeaderID"]').val();

    var acc = "";
    var SN = '';

    SN = $('#SerialNumber').select2('data')[0].text;
    if ($('#myModalAccesories input[name=Accessories]').is(":checked") == true) {
        acc = $('#AccessoriesOthers').val();
    } else {
        acc = $('#accessories').select2('data')[0].text
    }

    var data = {
        "AccessoriesData": {
            "HeaderId": HeaderId,
            "serialNumber": SN,
            "AccessoriesName": acc,
            "Qty": $('#qty').val()
        },

    }

    $.ajax({
        cache: false,
        async: false,
        url: 'SaveAccesories',
        method: 'POST',
        data: data,
        success: function (res) {
            if (res.status == "SUCCESS") {
                sAlert('Success', 'Accessories Data Successfully Saved!', 'success');
                $('#tableAccessories').bootstrapTable('destroy');
                GetAccessoriesUnit();
            } else {
                sAlert('Error', 'Accessories Data Successfully Failed!', 'error');
            }
        },
        error: function (err) {
            sAlert('Error', 'Accessories Data Successfully Failed!', 'error');
        }
    })
}

function CheckboxA() {

    $("#AccessoriesOthers").val('');
    if ($('#myModalAccesories input[name=Accessories]').is(":checked") == true) {
        $("#AccessoriesOthers").attr('readonly', false);
        $("#accessories").attr("disabled", true);
    } else {
        $("#AccessoriesOthers").attr('readonly', true);
        $("#accessories").attr("disabled", false);
        s
    }

}
