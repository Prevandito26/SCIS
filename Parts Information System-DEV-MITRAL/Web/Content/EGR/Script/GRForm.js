var SMNumberChecked = [];
let filteredArray = []
$(document).ready(function () {
    $(document).ajaxStart(function () {
        $.LoadingOverlay("show", {
            image: "",
            fontawesome: "fa fa-circle-o-notch fa-spin",
            fontawesomeAutoResize: true,
            fontawesomeResizeFactor: 0.5,
        });
    });
    $(document).ajaxStop(function () {
        $.LoadingOverlay("hide");
    });

    // Get the reference to the div
    var divGR = document.getElementById("divGR");

    // Check if the array length is less than 6
    if (dataArray.length < 6) {
        // Set the height to "auto"
        divGR.style.height = "auto";
    } else {
        divGR.style.height = "400px";
    }
    LoadPOItem(IdItems);

    $(document).on('click', '#btnCheck', function (e) {
        if (SMNumberChecked.length > 0) {
            $("#serviceModal").modal('hide');
            
            filteredArray = ListDataPOItem.filter(obj =>
                SMNumberChecked.some(filterObj =>
                    Object.entries(filterObj).every(([filterKey, filterValue]) => {
                        // Map filter keys to object keys
                        let objKey;
                        switch (filterKey) {
                            case 'poNumber':
                                objKey = 'PO_Number';
                                break;
                            case 'line':
                                objKey = 'LineItem';
                                break;
                            default:
                                objKey = filterKey;
                        }
                        return obj[objKey] === filterValue || obj['POType'] === '';
                    })
                )
            );

            console.log(filteredArray);
            var newdataArray = [];

            $.each(filteredArray, function (key, val) {
                if (!dataExists(newdataArray, 'IdItem', val.IdItem)) {
                    newdataArray.push({
                        "IdItem": val.IdItem,
                        "IdPO": val.IdPO,
                        "IdPR": val.IdPR,
                        "IdRequest": val.IdRequest,
                        "poNumber": val.PO_Number,
                        "PO_Item": val.POItem,
                        "POType": val.POType,
                        "InboundItem": val.InboundItem,
                        "InboundNumber": val.InboundNumber,
                        "Qty": 0,
                        "SerialNumber": null,
                        "Uom": val.UoM,
                        "MaterialNumber": val.MATNR,
                        "Quality": 0, "Delivery": 0, "PriceCompetitiveness": 0, "VendorResponseTime": 0, "SafetyCompliance": 0, "SHE": 0,
                        "Item": val.POType != 'D' ? [] : [{
                            "LineItem": val.LineItem,
                            "ServiceNumber": val.SRVPOS,
                            "InboundItem": val.InboundItem,
                            "InboundNumber": val.InboundNumber,
                            "Qty": 0,
                            "SerialNumber": null,
                            "Uom": val.UoM,
                            "Quality": 0, "Delivery": 0, "PriceCompetitiveness": 0, "VendorResponseTime": 0, "SafetyCompliance": 0, "SHE": 0,
                        }]
                    })
                } else {
                    if (val.POType == 'D') {
                        var i = newdataArray.map(i => i.IdItem).indexOf(val.IdItem);
                        newdataArray[i]["Item"].push({
                            "LineItem": val.LineItem,
                            "ServiceNumber": val.SRVPOS,
                            "InboundItem": val.InboundItem,
                            "InboundNumber": val.InboundNumber,
                            "Qty": 0,
                            "SerialNumber": null,
                            "Uom": val.UoM,
                        })
                    }
                }

                var html = `<tr>
                                    <td>` + val.POItem + `</td>
                                    <td>` + val.LineItem + `</td>
                                    <td>` + (val.POType != '' ? val.SRVPOS : val.MATNR) + `</td>
                                    <td>` + val.ItemDescription + `</td>
                                    <td>` + val.Qty + `</td>
                                    <td>` + val.ACT_Qty + `</td>
                                    <td><input type="number" class="form-control qtyGR" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.POItem + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `" data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `" name="qtyGR[]" placeholder="Qty GR" min="0" max="` + (val.Qty - val.ACT_Qty) + `" step="0.1" /></td>
                                    <td>`;
                html += `<input type="text" class="form-control sn" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.POItem + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `"  data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `"  name="sn[]" placeholder="Serial Number" />`;

                html += `        </td>
                                </tr>`;
                $('#bodyGR').append(html);
                if (val.PurchasingDocType != 'ZOP4') {
                    $('.sn').hide();
                }
            })

            dataArray = newdataArray;
        }
    })

    $(document).on('click', '#btnNext', function (e) {
        e.preventDefault();
        var docDate = $("#DocumentDate").val();
        var shortText = $("#ShortText").val();
        var qtyIsNotFilled = false;
        var qtyNotFilled = [];
        var qtyIsGreater = false;
        var qtyGreater = [];
        $('.qtyGR').each(function (index) {
            var val = $(this).val();
            var actqty = $(this).data('actqty');
            var qty = $(this).data('qty');
            var poitem = $(this).data('poitem');
            var line = $(this).data('line');
           console.log(val + " " + qty);
            if (parseFloat(val) > parseFloat(qty)) {
                qtyIsGreater = true;
                qtyGreater.push("POItem " + poitem + " line " + line);
            } else if (val == '' || val == 0) {
                qtyIsNotFilled = true;
                qtyNotFilled.push(poitem);
            }

        });
        if (docDate == null || docDate == '') {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Document Date is required!",
            });
            return;
        } else if (shortText == '') {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Delivery Note / Short Text is required!",
            });
            return;
        } else if (qtyIsNotFilled) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Qty GR in line (" + qtyNotFilled.join(', ') + ") " + (qtyNotFilled.length > 1 ? 'are' : 'is') + " required!",
            });
            return;
        } else if (qtyIsGreater) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Qty GR in " + qtyGreater.join(', ') + "  greater than Qty On Hand!",
            });
            return;
        } else {
            $('.qtyGR').each(function (index) {
                var val = parseFloat($(this).val());
                var IdItem = $(this).data('iditem');
                var PO_Item = $(this).data('poitem');
                var LineItem = $(this).data('line');
                var InboundItem = $(this).data('inbounditem');
                var InboundNumber = $(this).data('inboundnumber');
                var POType = $(this).data('potype');
                var MATNR = $(this).data('matnr');
                var SRVPOS = $(this).data('srvpos');
                var uom = $(this).data('uom');

                if (POType == '') {
                    pushDataById(dataArray, 'IdItem', IdItem, { PO_Item: PO_Item, POType: POType, MaterialNumber: MATNR, ServiceNumber: SRVPOS, Uom: uom, Qty: val, InboundItem: (InboundItem ?? ''), InboundNumber: (InboundNumber ?? '') })
                } else {
                    var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                    pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { PO_Item: PO_Item, POType: POType, MaterialNumber: MATNR, ServiceNumber: SRVPOS, Uom: uom, Qty: val, InboundItem: (InboundItem ?? ''), InboundNumber: (InboundNumber ?? '') })
                }
            })

            $('.sn').each(function (index) {
                var val = $(this).val();
                var IdItem = $(this).data('iditem');
                var POType = $(this).data('potype');
                var LineItem = $(this).data('line');
                if (POType == '') {
                    pushDataById(dataArray, 'IdItem', IdItem, { SerialNumber: (val ?? '') })
                } else {
                    var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                    pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { SerialNumber: (val ?? '') })
                }
            })
            $("#confirmationModal").modal("show");
        }
    });

    $(document).on('click', '#continue', function (e) {
        e.preventDefault();
        performanceToAllItems = ($('input[name="allItems"]:checked').val() === '1');
        $("#confirmationModal").modal("hide");
        var html = '';
        if (performanceToAllItems) {
            html = `
                    <div id="divPerformance" class="" style="height: 400px !important; overflow: scroll;">
                        <div class="fixed-table-loading" style="top: 42px; color: rgb(255, 0, 0); display: none;"><img class="loadingImg" src="/Content/images/ajax-loading.gif">&nbsp;Loading, please wait...</div>
                        <table id="tablePerformance" class="bootstrap-table table table-bordered table-hover table-striped compact" style="width:100%!important;">
                            <thead style="position: -webkit-sticky; position: sticky; top: 0; z-index: 9;">
                                <tr>
                                    <th style="text-align: center !important;">SHE (Safety)</th>
                                    <th style="text-align: center !important;">Quality</th>
                                    <th style="text-align: center !important;">Delivery</th>
                                    <th style="text-align: center !important;">Price Competitiveness</th>
                                    <th style="text-align: center !important;">Vendor Response Time</th>
                                    <th style="text-align: center !important;">Safety Compliance</th>
                                </tr>
                            </thead>
                            <tbody id="bodyPerformance">
                                <tr>
                                    <td>
                                        <label class="toggle-btn">
                                            <input type="checkbox" class="toggle-checkbox">
                                            <span class="toggle-slider"></span>
                                        </label>
                                    </td>
                                    <td>
                                        <select class="form-control selectImage quality" data-placeholder="Choose Evaluation" name="quality[]" style="width: 0%; height:0;">
                                            <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                            <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                            <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                            <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                        </select>
                                    </td>
                                    <td>
                                        <select class="form-control selectImage delivery" data-placeholder="Choose Evaluation" name="delivery[]" style="width: 0%; height:0;">
                                            <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                            <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                            <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                            <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                        </select>
                                    </td>
                                    <td>
                                        <select class="form-control selectImage priceCompetitiveness" data-placeholder="Choose Evaluation" name="priceCompetitiveness[]" style="width: 0%; height:0;">
                                            <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                            <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                            <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                            <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                        </select>
                                    </td>
                                    <td>
                                        <select class="form-control selectImage vendorResponseTime" data-placeholder="Choose Evaluation" name="vendorResponseTime[]" style="width: 0%; height:0;">
                                            <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                            <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                            <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                            <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                        </select>
                                    </td>
                                    <td>
                                        <select class="form-control selectImage safetyCompliance" data-placeholder="Choose Evaluation" name="safetyCompliance[]" style="width: 0%; height:0;">
                                            <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                            <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                            <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                            <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                        </select>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>`;
            $("#performanceWrapper").html(html);
        } else {
            html = `
                <div id="divPerformance" class="" style="height: 400px !important; overflow: scroll;">
                    <div class="fixed-table-loading" style="top: 42px; color: rgb(255, 0, 0); display: none;"><img class="loadingImg" src="/Content/images/ajax-loading.gif">&nbsp;Loading, please wait...</div>
                    <table id="tablePerformance" class="bootstrap-table table table-bordered table-hover table-striped compact" style="width:100%!important;">
                        <thead style="position: -webkit-sticky; position: sticky; top: 0; z-index: 9;">
                            <tr>
                                <th style="text-align: center !important;">POItem</th>
                                <th style="text-align: center !important;">Line</th>
                                <th style="text-align: center !important;">Item</th>
                                <th style="text-align: center !important;">SHE (Safety)</th>
                                <th style="text-align: center !important;">Quality</th>
                                <th style="text-align: center !important;">Delivery</th>
                                <th style="text-align: center !important;">Price Competitiveness</th>
                                <th style="text-align: center !important;">Vendor Response Time</th>
                                <th style="text-align: center !important;">Safety Compliance</th>
                            </tr>
                        </thead>
                        <tbody id="bodyPerformance">
                        </tbody>
                    </table>
                </div>`;
            $("#performanceWrapper").html(html);
            $.each(filteredArray, function (key, val) {
                console.log(val);
                $("#bodyPerformance").append(`
                        <tr>
                            <td>` + val.POItem + `</td>
                            <td>` + (val.LineItem ?? '') + `</td>
                            <td>` + val.ItemDescription + `</td>
                            <td>
                                <label class="toggle-btn">
                                    <input type="checkbox" class="toggle-checkbox">
                                    <span class="toggle-slider"></span>
                                </label>
                            </td>
                            <td>
                                <select class="form-control selectImage quality" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.PO_Item + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `" data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `"  data-placeholder="Choose Evaluation" name="quality[]" style="width: 0%; height:0;">
                                    <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                    <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                    <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                    <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                </select>
                            </td>
                            <td>
                                <select class="form-control selectImage delivery" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.PO_Item + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `" data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `" data-placeholder="Choose Evaluation" name="delivery[]" style="width: 0%; height:0;">
                                    <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                    <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                    <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                    <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                </select>
                            </td>
                            <td>
                                <select class="form-control selectImage priceCompetitiveness" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.PO_Item + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `" data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `" data-placeholder="Choose Evaluation" name="priceCompetitiveness[]" style="width: 0%; height:0;">
                                    <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                    <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                    <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                    <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                </select>
                            </td>
                            <td>
                                <select class="form-control selectImage vendorResponseTime" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.PO_Item + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `" data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `" data-placeholder="Choose Evaluation" name="vendorResponseTime[]" style="width: 0%; height:0;">
                                    <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                    <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                    <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                    <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                </select>
                            </td>
                            <td>
                                <select class="form-control selectImage safetyCompliance" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.PO_Item + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `" data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `" data-placeholder="Choose Evaluation" name="safetyCompliance[]" style="width: 0%; height:0;">
                                    <option value="4" data-img-src="` + Emoji + `">Very Satisfied</option>
                                    <option value="3" data-img-src="` + Emoji1 + `">Satisfied</option>
                                    <option value="2" data-img-src="` + Emoji2 + `">Unsatisfied</option>
                                    <option value="1" data-img-src="` + Emoji3 + `">Poor</option>
                                </select>
                            </td>
                        </tr>
                    `);
            })
        }
        var divPerformance = document.getElementById("divPerformance");

        // Check if the array length is less than 6
        if (dataArray.length < 6 || performanceToAllItems) {
            // Set the height to "auto"
            divGR.style.height = "auto";
            divPerformance.style.height = "auto";
        } else {
            divGR.style.height = "400px";
            divPerformance.style.height = "400px";
        }
        $("#performanceModal").modal("show");
        LoadSelect2Image();
    });

    $(document).on('change', '.toggle-checkbox', function () {
        const tr = $(this).closest('tr');
        const selectImage = tr.find('.safetyCompliance');
        toggleSelectVisibility($(this), selectImage);
    });

    $(document).on('click', '#btnSubmit', function () {
    $("#btnSubmit").prop('disabled', true);
        $.LoadingOverlay("show", {
            image: "",
            fontawesome: "fa fa-circle-o-notch fa-spin",
            fontawesomeAutoResize: true,
            fontawesomeResizeFactor: 0.5,
        });
        if (performanceToAllItems) {
            var quality = parseInt($('.quality').val());
            var delivery = parseInt($('.delivery').val());
            var priceCompetitiveness = parseInt($('.priceCompetitiveness').val());
            var vendorResponseTime = parseInt($('.vendorResponseTime').val());
            var safetyCompliance = '';
            var she = false;
            if ($('.toggle-checkbox').is(":checked")) {
                she = true;
                safetyCompliance = parseInt($('.safetyCompliance').val());
            }

            var data = { Quality: quality, Delivery: delivery, PriceCompetitiveness: priceCompetitiveness, VendorResponseTime: vendorResponseTime, SafetyCompliance: safetyCompliance, SHE: she };
            // Loop through the array and update each object with data
            for (var i = 0; i < dataArray.length; i++) {
                // Update each object with data properties
                for (var key in data) {
                    if (data.hasOwnProperty(key)) {
                        if (dataArray[i]['POType'] == '') {
                            dataArray[i][key] = data[key];
                        } else {
                            for (var n = 0; n < dataArray[i]["Item"].length; n++) {
                                dataArray[i]["Item"][n][key] = data[key];
                            }
                        }
                    }
                }
            }
        } else {
            $('.quality').each(function (index) {
                var val = parseInt($(this).val());
                var IdItem = $(this).data('iditem');
                var POType = $(this).data('potype');
                var LineItem = $(this).data('line');
                if (POType == '') {
                    pushDataById(dataArray, 'IdItem', IdItem, { Quality: val })
                
                } else {
                    var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                    pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { Quality: val })
                }
            });

            $('.delivery').each(function (index) {
                var val = parseInt($(this).val());
                var IdItem = $(this).data('iditem');
                var POType = $(this).data('potype');
                var LineItem = $(this).data('line');
                if (POType == '') {
                    pushDataById(dataArray, 'IdItem', IdItem, { Delivery: val })

                } else {
                    var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                    pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { Delivery: val })
                }
            });

            $('.priceCompetitiveness').each(function (index) {
                var val = parseInt($(this).val());
                var IdItem = $(this).data('iditem');
                var POType = $(this).data('potype');
                var LineItem = $(this).data('line');
                if (POType == '') {
                    pushDataById(dataArray, 'IdItem', IdItem, { PriceCompetitiveness: val })

                } else {
                    var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                    pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { PriceCompetitiveness: val })
                }
            });

            $('.vendorResponseTime').each(function (index) {
                var val = parseInt($(this).val());
                var IdItem = $(this).data('iditem');
                var POType = $(this).data('potype');
                var LineItem = $(this).data('line');
                if (POType == '') {
                    pushDataById(dataArray, 'IdItem', IdItem, { VendorResponseTime: val })

                } else {
                    var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                    pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { VendorResponseTime: val })
                }
            });

            $('.toggle-checkbox').each(function (index) {
                var val = $(this).val();
                if ($(this).is(":checked")) {
                    const tr = $(this).closest('tr');
                    const selectImage = tr.find('.safetyCompliance');
                    var val = parseInt(selectImage.val());
                    var IdItem = selectImage.data('iditem');
                    var POType = $(this).data('potype');
                    var LineItem = $(this).data('line');
                    console.log(LineItem)
                    if (POType == '') {
                        pushDataById(dataArray, 'IdItem', IdItem, { SafetyCompliance: val, SHE: true })
                    } else {
                        var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                        pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { SafetyCompliance: val, SHE: true })
                    }
                } else {
                    const tr = $(this).closest('tr');
                    const selectImage = tr.find('.safetyCompliance');
                    var IdItem = selectImage.data('iditem');
                    var POType = $(this).data('potype');
                    var LineItem = $(this).data('line');
                    console.log(LineItem)
                    if (POType == '') {
                        pushDataById(dataArray, 'IdItem', IdItem, { SafetyCompliance: "", SHE: false })
                    } else {
                        var i = dataArray.map(i => i.IdItem).indexOf(IdItem);
                        pushDataById(dataArray[i]["Item"], 'LineItem', LineItem, { SafetyCompliance: "", SHE: false })
                    }
                }
            })
        }
        let DeliveryNote = $("#ShortText").val();
        let DocDate = $("#DocumentDate").val();
        let sendData = {
            objectData: {
                DeliveryNote: DeliveryNote,
                DocDate: DocDate,
                Items: dataArray
            }
        }
        console.log(sendData)
        $.ajax({
            async: true,
            url: '/EGR/CreateGR',
            type: 'POST',
            data: JSON.stringify(sendData),
            accepts: "application/json",
            contentType: "application/json",
            //beforeSend: function () {
            //    setTimeout(function () {
            //        $.LoadingOverlay("show");
            //    }, 2000); // Adjust the timeout duration as needed (e.g., 500 milliseconds)
            //},
            complete: function () {
                $.LoadingOverlay("hide");
            },
            success: function (response) {
                console.log(response)
                $.LoadingOverlay("hide");
                if (response.Code == 200) {
                    Swal.fire({
                        title: 'Success!',
                        text: response.Reason,
                        icon: 'success',
                        confirmButtonText: 'OK',
                        allowOutsideClick: false,
                        allowEscapeKey: false
                    }).then((result) => {
                        if (result.isConfirmed) {
                            window.location.href = '/EGR/GoodReceipt';
                        }
                    });
                } else {
                    console.log(response)
                    let message = (response.DataAPI && response.DataAPI.messageText) ? response.DataAPI.messageText : "An error occurred!";
                    Swal.fire('Error', response.Reason, 'error');
                }
            },
            error: function (error) {
                console.log(error);
                $.LoadingOverlay("hide");
                alert("There was an error while sending the request.");
            }
        });
    });
})

function toggleSelectVisibility(checkbox, selectImage) {
    if (checkbox.is(":checked")) {
        selectImage.next(".select2-container").show();
    } else {
        selectImage.next(".select2-container").hide();
    }
}

// Custom function to format the appearance of each option
function formatState(state) {
    if (!state.id) {
        return state.text;
    }

    var $state = $(
        '<span><img src="' + state.element.getAttribute('data-img-src') + '" class="img-flag" style="max-width: 24px; max-height: 24px;" /> ' + state.text + '</span>'
    );
    return $state;
}

// Function to push data into a specific object based on its id
function pushDataById(data, idx, value, newData) {
    // Find the index of the object with the matching id
    const index = data.findIndex(item => item[idx] === value);

    // If the object with the id is found, update its properties or push new data
    if (index !== -1) {
        data[index] = { ...data[index], ...newData };
        // Alternatively, you can update specific properties:
        // data[index].propertyToUpdate = newData.value;
    } else {
        // Handle the case where the id is not found
        console.log("Object key " + idx + " with value " + value + " not found.");
    }
}

function LoadPOItem(IdItem) {
    return $.ajax({
        url: '/EGR/GetListPOItemById?IdItems=' + JSON.stringify(IdItem),
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var items = data.Data.ListItemToReviewDTO;
                ListDataPOItem = items;
                console.log(items);
                console.log(filteredArray);

                if (SMNumberChecked.length > 0) {
                    filteredArray = ListDataPOItem.filter(obj =>
                        SMNumberChecked.some(filterObj =>
                            Object.entries(filterObj).every(([filterKey, filterValue]) => {
                                // Map filter keys to object keys
                                let objKey;
                                switch (filterKey) {
                                    case 'poNumber':
                                        objKey = 'PO_Number';
                                        break;
                                    case 'line':
                                        objKey = 'LineItem';
                                        break;
                                    default:
                                        objKey = filterKey;
                                }
                                return obj[objKey] === filterValue || obj['POType'] === '';
                            })
                        )
                    );
                } else {
                    filteredArray = ListDataPOItem;
                }

                var newdataArray = [];
                $.each(items, function (key, val) {
                    if (!dataExists(newdataArray, 'IdItem', val.IdItem)) {
                        newdataArray.push({
                            "IdItem": val.IdItem,
                            "IdPO": val.IdPO,
                            "IdPR": val.IdPR,
                            "IdRequest": val.IdRequest,
                            "poNumber": val.PO_Number,
                            "PO_Item": val.POItem,
                            "POType": val.POType,
                            "InboundItem": val.InboundItem,
                            "InboundNumber": val.InboundNumber,
                            "Qty": 0,
                            "SerialNumber": null,
                            "Uom": val.UoM,
                            "MaterialNumber": val.MATNR,
                            "Quality": 0, "Delivery": 0, "PriceCompetitiveness": 0, "VendorResponseTime": 0, "SafetyCompliance": 0, "SHE": 0,
                            "Item": val.POType != 'D' ? [] : [{
                                "LineItem": val.LineItem,
                                "ServiceNumber": val.SRVPOS,
                                "InboundItem": val.InboundItem,
                                "InboundNumber": val.InboundNumber,
                                "Qty": 0,
                                "SerialNumber": null,
                                "Uom": val.UoM,
                                "Quality": 0, "Delivery": 0, "PriceCompetitiveness": 0, "VendorResponseTime": 0, "SafetyCompliance": 0, "SHE": 0,
                            }]
                        })
                    } else {
                        if (val.POType == 'D') {
                            var i = newdataArray.map(i => i.IdItem).indexOf(val.IdItem);
                            newdataArray[i]["Item"].push({
                                "LineItem": val.LineItem,
                                "ServiceNumber": val.SRVPOS,
                                "InboundItem": val.InboundItem,
                                "InboundNumber": val.InboundNumber,
                                "Qty": 0,
                                "SerialNumber": null,
                                "Uom": val.UoM,
                            })
                        }
                    }
                });
                dataArray = newdataArray;

                var IsServiceExists = dataExists(items, 'POType', 'D');
                console.log(IsServiceExists);

                var arrayToDatatable = items.filter(function (el) {
                    return el.POType == 'D';
                });

                console.log(arrayToDatatable);

                SMNumberChecked = [];

                x = $("#grListSMTable").DataTable({
                    paging: false,
                    destroy: true,
                    searching: true,
                    data : arrayToDatatable,
                    columns: [
                        {
                            data: "IdItem",
                            name: "IdItem",
                            className: "text-center",
                            render: function (data, type, row, meta) {
                                return '<input type="checkbox" class="select_approve">';
                            }
                        },
                        {
                            data: "POItem",
                            name: "POItem"
                        },
                        {
                            data: "LineItem",
                            name: "LineItem"
                        },
                        {
                            data: "SRVPOS",
                            name: "SRVPOS"
                        },
                        {
                            data: "ItemDescription",
                            name: "ItemDescription"
                        },
                        {
                            data: "Qty",
                            name: "Qty",
                            render: function (data, type, row, meta) {
                                return numberWithCommas(data);
                            }
                        },
                        {
                            data: "UoM",
                            name: "Uom"
                        },
                        {
                            data: "GrossPrice",
                            name: "GrossPrice",
                            render: function (data, type, row, meta) {
                                return numberWithCommas(data);
                            }
                        },
                        {
                            data: "Currency",
                            name: "Currency"
                        }
                    ],
                    columnDefs: [{
                        orderable: false,
                        className: 'select-checkbox',
                        targets: 0
                    }],
                    select: {
                        style: 'os',
                        selector: 'td:first-child'
                    },
                    order: [
                        [6, 'asc']
                    ]
                });

                $('#grListSMTable').on('click', 'input[class="select_approve"]', function () {
                    if (this.checked) {
                        var row = $(this).closest('tr');
                        var rowData = x.row(row).data();
                        console.log('Checked row data:', rowData);
                        SMNumberChecked.push({
                            poNumber: rowData.PO_Number,
                            IdPO: rowData.IdPO,
                            IdRequest: rowData.IdRequest,
                            IdItem: rowData.IdItem,
                            IdPR: rowData.IdPR,
                            line: rowData.LineItem
                        });
                        console.log('Checked : ', SMNumberChecked);
                        if (SMNumberChecked.length > 0) {
                            $("#mass_approval").show();
                        } else {
                            $("#mass_approval").hide();
                        }
                    } else {
                        var row = $(this).closest('tr');
                        var rowData = x.row(row).data();
                        console.log('Unchecked row data:', rowData);
                        $("#selectAll").prop('checked', false);
                        const index = SMNumberChecked.findIndex(x => x.poNumber === rowData.PO_Number && x.IdPO === rowData.IdPO && x.IdRequest == rowData.IdRequest && x.IdItem == rowData.IdItem && x.line == rowData.LineItem);
                        if (index > -1) { // only splice array when item is found
                            SMNumberChecked.splice(index, 1); // 2nd parameter means remove one item only
                        }
                        console.log('Checked after delete : ', SMNumberChecked);
                        if (SMNumberChecked.length > 0) {
                            $("#mass_approval").show();
                        } else {
                            $("#mass_approval").hide();
                        }
                    }
                });

                if (IsServiceExists) {
                    $("#serviceModal").modal('show');
                } else {
                    $.each(items, function (key, val) {
                        var html = `<tr>
                                    <td>` + val.POItem + `</td>
                                    <td>` + (val.LineItem ?? '') + `</td>
                                    <td>` + (val.POType != '' ? val.SRVPOS : val.MATNR) + `</td>
                                    <td>` + val.ItemDescription + `</td>
                                    <td>` + val.Qty + `</td>
                                    <td>` + val.ACT_Qty + `</td>
                                    <td><input type="number" class="form-control qtyGR" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.POItem + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `" data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `" name="qtyGR[]" placeholder="Qty GR" min="0" max="` + (val.Qty - val.ACT_Qty) + `" step="0.1" /></td>
                                    <td>`;
                        html += `<input type="text" class="form-control sn" data-line="` + val.LineItem + `" data-actqty="` + val.ACT_Qty + `" data-qty="` + val.Qty + `" data-poitem="` + val.POItem + `" data-iditem="` + val.IdItem + `" data-inboundnumber="` + val.InboundNumber + `" data-inbounditem="` + val.InboundItem + `"  data-matnr="` + val.MATNR + `" data-potype="` + val.POType + `" data-srvpos="` + val.SRVPOS + `" data-uom="` + val.UoM + `"  name="sn[]" placeholder="Serial Number" />`;

                        html += `        </td>
                                </tr>`;
                        $('#bodyGR').append(html);
                        if (val.PurchasingDocType != 'ZOP4') {
                            $('.sn').hide();
                        }
                    })
                }

            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadSelect2Image() {
    $('.selectImage').each(function () {
        $(this).select2({
            templateResult: formatState, // Use your custom formatState function if needed
            templateSelection: formatState,
            minimumResultsForSearch: Infinity // Hide the search box
        });
    });
    $('.safetyCompliance').each(function () {
        $(this).next(".select2-container").hide();
    });

}

function dataExists(arr, key, value) {
    return arr.some(function (el) {
        return el[key] === value;
    });
}

function numberWithCommas(number, decimalPlaces) {
    // Ensure the number is a valid number
    if (isNaN(number) || number === null) {
        return "Invalid Number";
    }

    number = parseFloat(number);

    // Convert the number to a string
    const numString = number.toFixed(decimalPlaces);

    // Split the string into integer and decimal parts
    const [integerPart, decimalPart] = numString.split(".");

    // Add commas for thousands separators to the integer part
    const formattedIntegerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    // Combine the formatted integer and decimal parts
    const formattedNumber = decimalPart
        ? `${formattedIntegerPart}.${decimalPart}`
        : formattedIntegerPart;

    return formattedNumber;
}
