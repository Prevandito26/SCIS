function LoadPRHeader(prNumber) {
    return $.ajax({
        url: '/EPR/GetPRHeader?prNumber=' + prNumber,
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#txtSNEmployee").val(data.Data.GetPRHeaderData[0].SNEmployee);
                $("#txtEmployeeName").val(data.Data.GetPRHeaderData[0].RequestName);
                $("#txtEmail").val(data.Data.GetPRHeaderData[0].Email);
                $("#txtRequestDate").val(formatDate(data.Data.GetPRHeaderData[0].RequestDate));
                $("#txtBusinessArea").val(data.Data.GetPRHeaderData[0].BusinessArea);
                $("#txtDepartemen").val(data.Data.GetPRHeaderData[0].DepartementBranch);
                $("#DeliveryAddress").val(data.Data.GetPRHeaderData[0].DeliveryAddress);
                $("#TotalLine").val(data.Data.GetPRHeaderData[0].TotalLine);
                $("#IFRS16ContractNumber").val(data.Data.GetPRHeaderData[0].IFRS16ContractNumber);
                $("#PRDescription").val(data.Data.GetPRHeaderData[0].PRDescription);
                $("#PRPurpose").val(data.Data.GetPRHeaderData[0].PRPurpose);
                $("#NoteForInternal").val(data.Data.GetPRHeaderData[0].NoteForInternal);
                $("#NoteForVendor").val(data.Data.GetPRHeaderData[0].NoteForVendor);
                $("#dpPRType").val(data.Data.GetPRHeaderData[0].PrType).change();
                $("#dpPlantID").val(data.Data.GetPRHeaderData[0].PlantID).change();
                LoadPRItem(prNumber, data.Data.GetPRHeaderData[0].RequestName);
                let baseUrl = $('#baseUrlData').data('base-url');
                if (data.Data.GetPRHeaderData[0].UploadedFilename) {
                    var attachmentURL = baseUrl + 'Upload/PR/' + data.Data.GetPRHeaderData[0].UploadedFilename;
                    $('.file-attachment').html('<a href="' + attachmentURL + '" target="_blank" id="AttactementLink" class="form-control" style="padding-top:8px">(Click) For Open File</a>');
                }
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadPRItem(prNumber, requestName) {
    return $.ajax({
        url: '/EPR/GetPRItem?prNumber=' + prNumber,
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var items = data.Data.GetPRItemsData;
                var $tbody = $("table tbody"); // Select the table's tbody
                $tbody.empty(); // Clear existing rows

                $.each(items, function (index, item) {
                    var purchasingGroup = items[0].PurchasingGroup;
                    $("#dpPurchasingGroup").val(purchasingGroup).change();

                    var $row = $('<tr>').addClass("itemRow_" + index + " itemRowDataSAP");

                    var myMaterial = item.MaterialNumber && item.MaterialNumber != "null" ? item.MaterialNumber : "";
                    var myService = item.ServiceNumber && item.ServiceNumber != "null" ? item.ServiceNumber : "";
                    var materialOrService = myMaterial ? myMaterial : myService;
                    var myAccountAssignment = item.AccountAssignment && item.AccountAssignment != "null" ? item.AccountAssignment : "";
                    var myItemCategory = item.ItemCategory && item.ItemCategory != "null" ? item.ItemCategory : "";
                    var myCostCenter = item.CostCenterDist && item.CostCenterDist != "null" ? item.CostCenterDist : "";
                    var myGLAccount = item.GLAccountDist && item.GLAccountDist != "null" ? item.GLAccountDist : "";
                    var myShortText = item.ShortText && item.ShortText != "null" ? item.ShortText : "";
                    var myItemText = item.ItemText && item.ItemText != "null" ? item.ItemText : "";
                    var myMaterialNumber = item.MaterialNumber && item.MaterialNumber != "null" ? item.MaterialNumber : "";
                    var myServiceNumber = item.ServiceNumber && item.ServiceNumber != "null" ? item.ServiceNumber : "";
                    var myOrderIO = item.OrderIO && item.OrderIO != "null" ? item.OrderIO : "";
                    var myDescriptionItem = item.DescriptionItem && item.DescriptionItem != "null" ? item.DescriptionItem : "";
                    var myCurrency = item.Currency && item.Currency != "null" ? item.Currency : "";
                    var myUOM = item.UOM && item.UOM != "null" ? item.UOM : "";
                    var myMaterialGroup = item.MaterialGroup && item.MaterialGroup != "null" ? item.MaterialGroup : "";
                    var myPurchasingGroup = item.PurchasingGroup && item.PurchasingGroup != "null" ? item.PurchasingGroup : "";
                    var myPurchasingOrganization = item.PurchasingOrganization && item.PurchasingOrganization != "null" ? item.PurchasingOrganization : "";
                    var mySourceOfSupply = item.SourceOfSupply && item.SourceOfSupply != "null" ? item.SourceOfSupply : "";
                    var myRTN = item.RTN && item.RTN != "null" ? item.RTN : "";
                    var myQuantity = item.Quantity && item.Quantity != "null" ? item.Quantity : "";
                    var myUnitPrice = item.UnitPrice && item.UnitPrice != "null" ? item.UnitPrice : "";
                    var myTotalPrice = item.TotalPrice && item.TotalPrice != "null" ? item.TotalPrice : "";
                    var myItemNote = item.ItemNote && item.ItemNote != "null" ? item.ItemNote : ""; // Tambahan Desfara
                    var myValuationClass = item.ValuationClass && item.ValuationClass != "null" ? item.ValuationClass : "";
                    var myWBS = item.WBS && item.WBS != "null" ? item.WBS : "";
                    var myADDRNUMBER = item.ADDRNUMBER && item.ADDRNUMBER != "null" ? item.ADDRNUMBER : "";

                    $row.append('<td>' + (index + 1) + '</td>');
                    $row.append('<td style="text-align: center; width: 130px;">' +
                        '<div class="btn-group">' +
                        '<button type="button" class="btn btn-success detail" title="Detail">' +
                        '<i class="fa fa-eye"></i>' +
                        '</button>' +
                        '<button type="button" class="btn btn-warning edit" title="Edit" style="display:block;">' +
                        '<i class="fa fa-edit"></i>' +
                        '</button>' +
                        '<button type="button" class="btn btn-danger remove delete-row" title="Delete">' +
                        '<i class="fa fa-trash-o"></i>' +
                        '</button>' +
                        '</div>' +
                        '</td>');

                    $row.append('<td>' + parseInt(materialOrService) + '</td>');
                    $row.append('<td>' + requestName + '</td>');
                    $row.append('<td>' + item.DescriptionItem + '</td>');
                    $row.append('<td> - </td>');
                    $row.append('<td>' + item.Quantity + '</td>');
                    $row.append('<td>' + item.UnitPrice + '</td>');
                    $row.append('<td>' + item.TotalPrice + '</td>');
                    $row.append('<td>' + item.Currency + '</td>');
                    $row.append('<td>' + item.ValuationClass + '</td>');
                    // ... Add other TDs here, based on the data structure of item

                    $row.append('<input type="hidden" name="id[]" value="' + index + '">');
                    $row.append('<input type="hidden" name="idItems[]" value="' + item.Id + '">');
                    $row.append('<input type="hidden" name="accountAssignment[]" value="' + myAccountAssignment + '">');
                    $row.append('<input type="hidden" name="itemCategory[]" value="' + myItemCategory + '">');
                    $row.append('<input type="hidden" name="costCenter[]" value="' + myCostCenter + '">');
                    $row.append('<input type="hidden" name="glAccount[]" value="' + myGLAccount + '">');
                    $row.append('<input type="hidden" name="shortText[]" value="' + myShortText + '">');
                    $row.append('<input type="hidden" name="itemText[]" value="' + myItemText + '">');
                    $row.append('<input type="hidden" name="material[]" value="' + myMaterialNumber + '">');
                    $row.append('<input type="hidden" name="serviceNo[]" value="' + myServiceNumber + '">');
                    $row.append('<input type="hidden" name="order[]" value="' + myOrderIO + '">');
                    $row.append('<input type="hidden" name="descriptionItem[]" value="' + myDescriptionItem + '">');
                    $row.append('<input type="hidden" name="currency[]" value="' + myCurrency + '">');
                    $row.append('<input type="hidden" name="unitOfMeasure[]" value="' + myUOM + '">');
                    $row.append('<input type="hidden" name="materialGroup[]" value="' + myMaterialGroup + '">');
                    $row.append('<input type="hidden" name="purchasingGroup[]" value="' + myPurchasingGroup + '">');
                    $row.append('<input type="hidden" name="purchasingOrganization[]" value="' + myPurchasingOrganization + '">');
                    $row.append('<input type="hidden" name="sourceOfSupply[]" value="' + mySourceOfSupply + '">');
                    $row.append('<input type="hidden" name="trackingNumber[]" value="' + myRTN + '">');
                    $row.append('<input type="hidden" name="quantity[]" value="' + myQuantity + '">');
                    $row.append('<input type="hidden" name="grossPrice[]" value="' + myUnitPrice + '">');
                    $row.append('<input type="hidden" name="totalPrice[]" value="' + myTotalPrice + '">');
                    $row.append('<input type="hidden" name="itemNote[]" value="' + myItemNote + '">'); // Tambahan Desfara
                    $row.append('<input type="hidden" name="valuationClass[]" value="' + myValuationClass + '">');
                    $row.append('<input type="hidden" name="wbsElement[]" value="' + myWBS + '">');
                    $row.append('<input type="hidden" name="addressPoint[]" value="' + myADDRNUMBER + '">');
                    $row.append('<input type="hidden" name="deliveryDate[]" value="' + formatDate(item.DeliveryDate, '') + '">');

                    $tbody.append($row);
                });
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function formatDate(serializedDate) {
    var timestamp = parseInt(serializedDate.match(/\/Date\((\d+)\)\//)[1]);
    var date = new Date(timestamp);
    var formattedDate = date.getFullYear() + '-' +
        ('0' + (date.getMonth() + 1)).slice(-2) + '-' +
        ('0' + date.getDate()).slice(-2);
    return formattedDate;
}

function LoadPRType() {
    return $.ajax({
        url: '/EPR/GetPRType',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListPurchaseRequestType;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].Prefix + "'>" + DataResult[i].Descriptions + " </option>";
                }
                $("#dpPRType").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadAccountAssigment() {
    return $.ajax({
        url: '/EPR/GetAccountAssignment',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListAccountAssignment;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].Prefix + "'>" + DataResult[i].Prefix + " - " + DataResult[i].Descriptions + " </option>";
                }
                $("#dpAccountAssigment").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadPurchasingGroup() {
    return $.ajax({
        url: '/EPR/GetPurchasingGroup',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListPurchasingGroup;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].EKGRP + "'>" + DataResult[i].EKGRP + " - " + DataResult[i].EKNAM + " </option>";
                }
                $("#dpPurchasingGroup").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadPlantID() {
    return $.ajax({
        url: '/EPR/GetPlantID',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListPlantID;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option data-stras='" + DataResult[i].STRAS + " - " + DataResult[i].ORT01 + "' value='" + DataResult[i].WERKS + "'>" + DataResult[i].WERKS + " - " + DataResult[i].NAME1 + "</option>";
                }
                $("#dpPlantID").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadSourceOfSupply() {
    return $.ajax({
        url: '/EPR/GetSourceOfSupply',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListSourceOfSupply;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value='" + DataResult[i].LIFNR + "'>" + DataResult[i].LIFNR + " - " + DataResult[i].NAME1 + "</option>";
                }
                $("#dpSourceOfSupply").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadPurchasingOrganization() {
    return $.ajax({
        url: '/EPR/GetPurchasingOrganization',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListPurchasingOrganization;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].EKORG + "'>" + DataResult[i].EKORG + " - " + DataResult[i].EKOTX + " </option>";
                }
                $("#dpPurchasingOrganization").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadValuationClassForPrefix(prefix) {
    $.ajax({
        url: '/EPR/GetValuationClass',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListValuationClass;
                options = '<option value="">-- Please Select --</option>';
                for (var i = 0; i < DataResult.length; i++) {
                    if (shouldDisplayForPrefix(DataResult[i], prefix)) {
                        options += "<option value = '" + DataResult[i].BKLAS + "'>" + DataResult[i].BKLAS + " - " + DataResult[i].BKBEZ + " </option>";
                    }
                }
                $("#dpValuationClass").html(options);  // Clear and replace options
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function shouldDisplayForPrefix(valuationClass, prefix) {
    if (valuationClass.BKLAS === "Z517") {
        return true;
    }
    if (prefix === "D" && valuationClass.BKLAS.startsWith("Z4")) {
        return true;
    }
    if (prefix === "0" && valuationClass.BKLAS.startsWith("Z5")) {
        return true;
    }
    return false;
}

function LoadtemCategory() {
    return $.ajax({
        url: '/EPR/GetItemCategory',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListItemCategory;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].Prefix + "'>" + DataResult[i].Descriptions + " </option>";
                }
                $("#dpItemCategory").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadGLAccount() {
    return $.ajax({
        url: '/EPR/GetGLAccount',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            console.log(data)
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListGLAccount;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].SAKNR + "'>" + DataResult[i].SAKNR + " - " + DataResult[i].TXT50 + " </option>";
                }
                $("#dpGLAccount").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadCostCenter() {
    return $.ajax({
        url: '/EPR/GetCostCenter',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListCostCenter;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].KOSTL + "'>" + DataResult[i].KOSTL + " - " + DataResult[i].ABTEI + " </option>";
                }
                $("#dpCostCenter").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadUOM() {
    return $.ajax({
        url: '/EPR/GetUOM',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListUOM;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].MSEHI + "'>" + DataResult[i].MSEHI + " - " + DataResult[i].TEXT + " </option>";
                }
                $("#dpUOM").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}
function LoadRTN() {
    return $.ajax({
        url: '/EPR/GetRTN',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListRTN;
                var allowedRTN = ["HO", "BR", "BACK TO UR", "AUTOPO1", "RE"]; //update 09-02-2026
                for (var i = 0; i < DataResult.length; i++) {
                    var rtnValue = DataResult[i].BEDNR;
                    var bsartValue = DataResult[i].BSART; // UPDATE 28 01 2026 GETRTN
                    if (rtnValue && bsartValue && bsartValue.trim().toUpperCase() === "ZRO1" && allowedRTN.indexOf(rtnValue.trim().toUpperCase()) !== -1) { //update 09-02-2026
                        options += "<option value = '" + rtnValue + "'>" + rtnValue + " </option>"; //update 09-02-2026
                    }
                }
                $("#dpRTN").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}
function LoadServiceNumber() {
    return $.ajax({
        url: '/EPR/GetServiceNumber',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListServiceNumber;
                for (var i = 0; i < DataResult.length; i++) {
                    var ASNUMValue = parseInt(DataResult[i].ASNUM, 10).toString();
                    options += "<option data-description='" + DataResult[i].ASKTX + "' data-idmaterialgroup='" + DataResult[i].MATKL + "' data-descmaterialgroup='" + DataResult[i].DESCRIPTION + "' value = '" + ASNUMValue + "'>" + ASNUMValue + " - " + DataResult[i].ASKTX + " </option>";
                }
                $("#dpServiceNumber").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadMaterialNumber() {
    return $.ajax({
        url: '/EPR/GetMaterialNumber',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                var DataResult = data.Data.ListMaterialNumber;
                for (var i = 0; i < DataResult.length; i++) {
                    var matnrStripped = DataResult[i].MATNR.replace('!', ''); // Remove '!' character
                    var matnrValue = parseInt(matnrStripped, 10);
                    options += "<option data-uom='" + DataResult[i].MSEHI + "' data-descriptionformaterial='" + DataResult[i].MAKTX + "' data-idmaterialgroupformaterial='" + DataResult[i].MATKL + "' data-descmaterialgroupformaterial='" + DataResult[i].DESCRIPTION + "' value = '" + matnrValue + "'>" + matnrValue + " - " + DataResult[i].MAKTX + " </option>";
                }
                $("#dpMaterialNumber").append(options);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}


$(document).ready(function () {

    $('#dpServiceNumber').change(function () {
        var selectedDescription = $(this).find('option:selected').data('description');
        if (selectedDescription) {
            $('#DescriptionItem').val(selectedDescription);
        }

        var selectedIdMaterialGroup = $(this).find('option:selected').data('idmaterialgroup');
        var selectedDescmaterialgroup = $(this).find('option:selected').data('descmaterialgroup');
        if (selectedIdMaterialGroup) {
            $('#dpMaterialGroup').val(selectedIdMaterialGroup);
        }

        if (selectedIdMaterialGroup || selectedDescmaterialgroup) {
            $('#dpMaterialGroupLabel').val(selectedIdMaterialGroup + " - " + selectedDescmaterialgroup);
        }
    });

    $('#dpMaterialNumber').change(function () {
        var selectedDescription = $(this).find('option:selected').data('descriptionformaterial');
        if (selectedDescription) {
            $('#DescriptionItem').val(selectedDescription);
            $('#ShortText').val(selectedDescription);
        }

        var selectedUOM = $(this).find('option:selected').data('uom');
        if (selectedUOM) {
            $('#dpUOM').val(selectedUOM).trigger('change');
        }

        var selectedIdMaterialGroup = $(this).find('option:selected').data('idmaterialgroupformaterial');
        var selectedDescmaterialgroup = $(this).find('option:selected').data('descmaterialgroupformaterial');
        if (selectedIdMaterialGroup) {
            $('#dpMaterialGroup').val(selectedIdMaterialGroup);
        }
        if (selectedIdMaterialGroup || selectedDescmaterialgroup) {
            $('#dpMaterialGroupLabel').val(selectedIdMaterialGroup + " - " + selectedDescmaterialgroup);
        }
    });

    //FAIZ FERNANDA
    $('#dpAccountAssigment').on('change', function () {
        var selectedValue = $(this).val();

        if (selectedValue === 'V') {
            $('#dpOrderIO').val('');
            $('#dpWBS').val('');
            $('#orderIOFormGroup').hide();
            $('#WBSFormGroup').hide();
        } else {
            $('#orderIOFormGroup').show();
            $('#WBSFormGroup').show();
        }

        if (selectedValue === 'V') {
            $('#profitCenterFormGroup').show();
            $('#businessAreaDistFormGroup').show();
            $('#coAreaFormGroup').show();
            $('#dpBusinessAreaDist').val($('#txtBusinessArea').val());
            var glAccountValue = '2460200000';
            var glOption = new Option(glAccountValue, glAccountValue, true, true);
            $('#dpGLAccount').append(glOption).trigger('change');
            $('#dpCOArea').val('1000');
        } else {
            $('#dpProfitCenter').val('');
            $('#dpBusinessAreaDist').val('');
            $('#dpCOArea').val('');
            $('#profitCenterFormGroup').hide();
            $('#businessAreaDistFormGroup').hide();
            $('#coAreaFormGroup').hide();
        }
    });

    $('#dpItemCategory').on('change', function () {
        var selectedItem = $(this).val();
        $('#dpServiceNumber').val('').trigger('change');
        $('#dpMaterialNumber').val('').trigger('change');
        $('#DescriptionItem').val('').trigger('change');
        $('#ShortText').val('').trigger('change');
        if (selectedItem === 'D') {
            $('#ActivityUnit').val('AU');
            $('#serviceFormGroup').show();
            $('#materialFormGroup').hide();
            $('#ShortText').show();
            $('#shortTextFormGroup').show();
            $('#QuantityService').val('1');
            $('#quantityServiceFormGroup').show();
        } else {
            $('#ActivityUnit').val('');
            $('#serviceFormGroup').hide();
            $('#materialFormGroup').show();
            $('#ShortText').hide();
            $('#shortTextFormGroup').hide();
            $('#QuantityService').val('');
            $('#quantityServiceFormGroup').hide();
        }
    });

    $("#dpItemCategory").on('change', function () {
        var selectedPrefix = $(this).val();
        if (selectedPrefix) {
            $("#dpValuationClass").val("").trigger('change');
            LoadValuationClassForPrefix(selectedPrefix);
        }
    });

    function formatFilename(filename) {
        const timestamp = new Date().getTime();
        const fileExtension = filename.split('.').pop();
        const nameWithoutExtension = filename.slice(0, filename.lastIndexOf("."));
        const processedName = nameWithoutExtension.replace(/\s+/g, '_').toLowerCase();

        return `${timestamp}_${processedName}.${fileExtension}`;
    }

    Dropzone.autoDiscover = false;

    let uploadedFilenamedb = "";

    let myDropzone = new Dropzone("#fileDropzone", {
        url: '/EPR/UploadFile',
        maxFilesize: 2,
        maxFiles: 1,
        addRemoveLinks: true,
        acceptedFiles: ".jpg,.jpeg,.png,.pdf,.doc,.docx",
        dictFileTooBig: "File is too big ({{filesize}}MiB). Max filesize: {{maxFilesize}}MiB.",
        init: function () {
            this.on("addedfile", function (file) {
                if (!file.type.match(/(jpg|jpeg|png|pdf|doc|docx)$/i)) {
                    Swal.fire('Error', 'Invalid file type! Allowed types are: jpg, jpeg, png, pdf, doc, docx.', 'error');
                    this.removeFile(file);
                    return;
                }

                if (file.size > 2 * 1024 * 1024) {
                    Swal.fire('Error', 'File is too big!', 'error');
                    this.removeFile(file);
                }
            });

            this.on("addedfile", function (file) {
                if (file.size > 2 * 1024 * 1024) {
                    Swal.fire('Error', 'File is too big!', 'error');
                    this.removeFile(file);
                }
            });

            this.on("maxfilesexceeded", function (file) {
                Swal.fire('Error', 'You can only upload one file!', 'error');
                this.removeFile(file);
            });

            this.on("sending", function (file, xhr, formData) {
                const newFilename = formatFilename(file.name);
                uploadedFilenamedb = newFilename;
                formData.append('filename', newFilename);
                file.uploadedFilename = newFilename;
            });

            this.on("success", function (file, response) {
                console.log('File successfully uploaded:', file.name);
                let fileURL = response.url;
                let link = Dropzone.createElement(`<a style="margin-top:5px;" class="dz-remove" href="${fileURL}" target="_blank">Open File</a>`);
                file.previewTemplate.appendChild(link);
            });

            this.on("removedfile", function (file) {
                if (file.uploadedFilename) {
                    $.ajax({
                        url: '/EPR/DeleteFile',
                        type: 'POST',
                        data: {
                            filename: file.uploadedFilename
                        },
                        success: function (response) {
                            if (response.status === 'success') {
                                console.log('File successfully deleted:', file.uploadedFilename);
                            } else {
                                console.error('Error deleting file:', response.message);
                            }
                        },
                        error: function (error) {
                            console.error('Error deleting file:', error);
                        }
                    });
                }
            });
        },
        error: function (file, errorMessage) {
            console.error('Error uploading file:', file.name, errorMessage);
        }
    });


    // This function will be triggered when the Save button is clicked
    $('#myModalPlace #saveItem').on('click', function (e) {
        e.preventDefault(); // Prevent the form from actually submitting
        console.log("Add");
        var modalData = gatherModalData();
        console.log(modalData);
        if (modalData.id == "") {
            addRowToTable(modalData);
        } else {
            updateRowToTable(modalData);
        }

        // Close the modal
        $('#myModalPlace').modal('hide');

        resetModalFormValues();
    });
    // view detail Item
    $(document).on('click', '.detail', function () {
        var row = $(this).closest('tr');
        var details = "";

        // Use the .find() method to locate all hidden input elements within the current row
        row.find('input:hidden').each(function () {
            var inputValue = $(this).val();
            if (inputValue) {
                var inputName = formatName($(this).attr('name').replace('[]', ''));
                details += inputValue + ",";
                if (inputName == "Account Assignment") {
                    $('#dpAccountAssigment[name="AccountAssigment"]').val(inputValue).trigger('change');
                }
                if (inputName == "Item Category") {
                    $('#dpItemCategory[name="ItemCategory"]').val(inputValue).trigger('change');
                }
                if (inputName == "Currency") {
                    $('#Currency[name="Currency"]').val(inputValue).trigger('change');
                }
                if (inputName == "Short Text") {
                    $('#ShortText[name="ShortText"]').val(inputValue);
                }
                if (inputName == "description") {
                    $('#DescriptionItem[name="DescriptionItem"]').val(inputValue);
                }
                if (inputName == "Valuation Class") {
                    console.log(inputValue)
                    $('#dpValuationClass[name="ValuationClass"]').val(inputValue).trigger('change');
                }
                if (inputName == "Material Group") {
                    $('#dpMaterialGroup[name="MaterialGroup"]').val(inputValue);
                }
                if (inputName == "Delivery Date") {
                    var tahun = inputValue.substring(0, 4);
                    var bln = inputValue.substring(4, 6);
                    var tgl = inputValue.substring(6, 8);
                    var ddate = tahun + "-" + bln + "-" + tgl;
                    console.log(inputValue)
                    $('#DeliveryDate[name="DeliveryDate"]').val(inputValue);
                }
                if (inputName == "Gl Account") {
                    if (inputValue != 'null') {
                        $('#dpGLAccount[name="GLAccount"]').val(inputValue).trigger('change');
                    }
                }
                if (inputName == "Cost Center") {
                    $('#dpCostCenter[name="CostCenter"]').val(inputValue).trigger('change');
                }
                if (inputName == "Purchasing Organization") {
                    $('#dpPurchasingOrganization[name="PurchasingOrganization"]').val(inputValue).trigger('change');
                }
                if (inputName == "Source Of Supply") {
                    $('#dpSourceOfSupply[name="SourceOfSupply"]').val(inputValue).trigger('change');
                }
                if (inputName == "Unit Of Measure") {
                    $('#dpUOM[name="UOM"]').val(inputValue).trigger('change');
                }
                if (inputName == "Tracking Number") {
                    $('#dpRTN[name="RTN"]').val(inputValue).trigger('change');
                }
                if (inputName == "Order") {
                    $('#dpOrderIO[name="OrderIO"]').val(inputValue);
                }
                if (inputName == "Gross Price") {
                    $('#UnitPrice[name="UnitPrice"]').val(inputValue);
                }
                if (inputName == "Quantity") {
                    $('#Quantity[name="Quantity"]').val(inputValue);
                }
                if (inputName == "Material") {
                    if (inputValue != 'null') {
                        $('#dpMaterialNumber[name="MaterialNumber"]').val(inputValue).trigger('change');
                    }
                }
                if (inputName == "Wbs Element") {
                    if (inputValue != 'null') {
                        $('#dpWBS').val(inputValue);
                    }
                }
                if (inputName == "Total Price") {
                    $('#TotalPrice[name="TotalPrice"]').val(inputValue);
                }
                if (inputName == "Id") {
                    line = inputValue;
                    $('#id[name="id"]').val(inputValue);
                }
                if (inputName == "Service No") {
                    if (inputValue != 'null') {
                        $('#dpServiceNumber[name="ServiceNumber"]').val(inputValue).trigger('change');
                    }
                }
                if (inputName == "Description Item") {
                    $('#DescriptionItem[name="DescriptionItem"]').val(inputValue);
                }
            }
        });
        $("#myModalPlace .btn-success").prop("disabled", true);
        $("#myModalPlace .btn-success").hide();

        $('#myModalPlace select').prop('disabled', true);
        $('#myModalPlace input').prop('disabled', true);
        // Close the modal
        $('#myModalPlace').modal('show');
    });
    $(document).on('click', '.edit', function () {
        var row = $(this).closest('tr');
        var details = "";
        var line = 0;

        // Use the .find() method to locate all hidden input elements within the current row
        row.find('input:hidden').each(function () {
            var inputValue = $(this).val();
            if (inputValue) {
                var inputName = formatName($(this).attr('name').replace('[]', ''));
                //console.log(inputName);
                //details += inputValue + ",";
                if (inputName == "Id Items") {
                    $('#idItems[name="idItems"]').val(inputValue);
                }
                if (inputName == "Account Assignment") {
                    $('#dpAccountAssigment[name="AccountAssigment"]').val(inputValue).trigger('change');
                }
                if (inputName == "Item Category") {
                    $('#dpItemCategory[name="ItemCategory"]').val(inputValue).trigger('change');
                }
                if (inputName == "Currency") {
                    $('#Currency[name="Currency"]').val(inputValue).trigger('change');
                }
                if (inputName == "Short Text") {
                    if (inputValue != 'null') {
                        $('#ShortText[name="ShortText"]').val(inputValue);
                    }
                }
                if (inputName == "description") {
                    $('#DescriptionItem[name="DescriptionItem"]').val(inputValue);
                }
                if (inputName == "Valuation Class") {
                    if (inputValue != 'null') {
                        $('#dpValuationClass[name="ValuationClass"]').val(inputValue).trigger('change');
                    }
                }
                if (inputName == "Material Group") {
                    $('#dpMaterialGroup[name="MaterialGroup"]').val(inputValue);
                }
                if (inputName == "Delivery Date") {
                    var tahun = inputValue.substring(0, 4);
                    var bln = inputValue.substring(4, 6);
                    var tgl = inputValue.substring(6, 8);
                    var ddate = tahun + "-" + bln + "-" + tgl;
                    $('#DeliveryDate[name="DeliveryDate"]').val(inputValue);
                }
                if (inputName == "Gl Account") {
                    if (inputValue != 'null') {
                        $('#dpGLAccount[name="GLAccount"]').val(inputValue).trigger('change');
                    }
                }
                if (inputName == "Cost Center") {
                    $('#dpCostCenter[name="CostCenter"]').val(inputValue).trigger('change');
                }
                if (inputName == "Purchasing Organization") {
                    $('#dpPurchasingOrganization[name="PurchasingOrganization"]').val(inputValue).trigger('change');
                }
                if (inputName == "Source Of Supply") {
                    $('#dpSourceOfSupply[name="SourceOfSupply"]').val(inputValue).trigger('change');
                }
                if (inputName == "Unit Of Measure") {
                    $('#dpUOM[name="UOM"]').val(inputValue).trigger('change');
                }
                if (inputName == "Tracking Number") {
                    $('#dpRTN[name="RTN"]').val(inputValue).trigger('change');
                }
                if (inputName == "Order") {
                    if (inputValue != 'null') {
                        $('#dpOrderIO[name="OrderIO"]').val(inputValue);
                    }
                }
                if (inputName == "Gross Price") {
                    $('#UnitPrice[name="UnitPrice"]').val(inputValue);
                }
                if (inputName == "Quantity") {
                    if (inputValue != 'null') {
                        $('#Quantity[name="Quantity"]').val(inputValue);
                    }
                }
                if (inputName == "Material") {
                    if (inputValue != 'null') {
                        $('#dpMaterialNumber[name="MaterialNumber"]').val(inputValue).trigger('change');
                    }
                }
                if (inputName == "Wbs Element") {
                    if (inputValue != 'null') {
                        $('#dpWBS').val(inputValue);
                    }
                }
                if (inputName == "Total Price") {
                    $('#TotalPrice[name="TotalPrice"]').val(inputValue);
                }
                if (inputName == "Id") {
                    line = inputValue;
                    $('#id[name="id"]').val(inputValue);
                }
                if (inputName == "Service No") {
                    if (inputValue != 'null') {
                        $('#dpServiceNumber[name="ServiceNumber"]').val(inputValue).trigger('change');
                    }
                }
                if (inputName == "Description Item") {
                    $('#DescriptionItem[name="DescriptionItem"]').val(inputValue);
                }
            }
        });
        $("#myModalPlace #saveItem").attr('id', 'updateItem');
        $("#myModalPlace #updateItem").html('<i class="fa fa-save"></i> Save');

        // Close the modal
        $('#myModalPlace').modal('show');
    });
    $('#tableUser tbody').on('click', '.remove', function () {
        var rowToDelete = $(this).closest('tr');

        Swal.fire({
            title: 'Are you sure?',
            text: "You won't be able to revert this!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Yes, delete it!'
        }).then((result) => {
            if (result.isConfirmed) {
                rowToDelete.remove();
                lineAdded = false;

                if ($('#tableUser tbody tr').length === 0) {
                    var noRecordsRow = '<tr class="no-records-found">' +
                        '<td colspan="10">' +
                        '<span class="noMatches">Data not found ..!</span>' +
                        '</td>' +
                        '</tr>';
                    $('#tableUser tbody').append(noRecordsRow);
                }

                Swal.fire(
                    'Deleted!',
                    'Your line has been deleted.',
                    'success'
                );
                decrementTotalLine();
            }
        });
    });
    $('.clear').on('click', function (e) {
        e.preventDefault(); // Prevent the form from actually submitting

        $('#myModalPlace').modal('hide');

        resetModalFormValues();
        $("#myModalPlace .btn-success").attr('id', 'saveItem');
        // $('.btn-success').text("Save");
        $('#myModalPlace select').prop('disabled', false);
        $('#myModalPlace input').prop('disabled', false);
        $("#myModalPlace .btn-success").prop("disabled", false);
    });
    //get data item
    function gatherModalData() {
        // Use jQuery to easily fetch form values
        var id = $('#id').val();
        var idItems = $('#idItems').val();
        var accountAssignment = $('#dpAccountAssigment').val();
        var itemCategory = $('#dpItemCategory').val();
        var portalSequence = $('#TotalLine').val();
        var material = $('#dpMaterialNumber').val();
        var shortText = $('#ShortText').val();
        var currency = $('#Currency').val();
        var unitOfMeasure = $('#dpUOM').val();
        var deliveryDateRaw = $('#DeliveryDate').val();
        var deliveryDate = deliveryDateRaw.replace(/-/g, '');
        var materialGroup = $('#dpMaterialGroup').val();
        var plant = $('#dpPlantID').val();
        var purchasingGroup = $('#dpPurchasingGroup').val();
        var purchasingOrganization = $('#dpPurchasingOrganization').val();
        var sourceOfSupply = $('#dpSourceOfSupply').val();
        var requestedBy = $('#txtEmployeeName').val();
        var trackingNumber = $('#dpRTN').val();
        var serviceNo = $('#dpServiceNumber').val();
        var quantity = $('#Quantity').val();
        var grossPrice = $('#UnitPrice').val();
        var glAccount = $('#dpGLAccount').val();
        var costCenter = $('#dpCostCenter').val();
        var order = $('#dpOrderIO').val();
        var valuationClass = $('#dpValuationClass').val();
        var activityUnit = $('#ActivityUnit').val();
        var totalPrice = $('#TotalPrice').val();
        var vendorMaterialNumber = "";
        var itemText = "";
        var itemNote = $('#ItemNote').val(); // Tambahan Desfara
        var fixedVendor = "";
        var wbsElement = $('#dpWBS').val();
        var descriptionItem = $('#DescriptionItem').val();
        var deleteIndicator = "";

        // addtional
        var quantityService = $('#QuantityService').val();

        return {
            id: id,
            idItems: idItems,
            accountAssignment: accountAssignment,
            itemCategory: itemCategory,
            portalSequence: portalSequence,
            material: material,
            shortText: shortText,
            descriptionItem: descriptionItem,
            description: descriptionItem,
            currency: currency,
            unitOfMeasure: unitOfMeasure,
            deliveryDate: deliveryDate,
            materialGroup: materialGroup,
            plant: plant,
            purchasingGroup: purchasingGroup,
            purchasingOrganization: purchasingOrganization,
            sourceOfSupply: sourceOfSupply,
            requestedBy: requestedBy,
            trackingNumber: trackingNumber,
            serviceNo: serviceNo,
            quantity: quantity,
            grossPrice: grossPrice,
            glAccount: glAccount,
            costCenter: costCenter,
            order: order,
            vendorMaterialNumber: vendorMaterialNumber,
            itemText: itemText,
            fixedVendor: fixedVendor,
            wbsElement: wbsElement,
            deleteIndicator: deleteIndicator,
            quantityService: quantityService,
            valuationClass: valuationClass,
            activityUnit: activityUnit,
            itemNote: itemNote, // Tambahan Desfara
            totalPrice: totalPrice
        };
    }

    var lineAdded = false;
    function addRowToTable(modalData) {
        var currentValue = $('#TotalLine').val();
        if (currentValue == "") { var line = 0; } else { line = parseInt(currentValue); }

        var isServiceFormGroupVisible = $('#serviceFormGroup').is(':visible');
        var serviceNumberValue = $('#dpServiceNumber').val();
        var materialNumberValue = $('#dpMaterialNumber').val();
        var serviceNumber = (isServiceFormGroupVisible && serviceNumberValue) ? serviceNumberValue : materialNumberValue;
        var requestor = $('#txtEmployeeName[name="RequestName"]').val();
        var description = $('#DescriptionItem[name="DescriptionItem"]').val();
        var quantity = $('#Quantity[name="Quantity"]').val();
        var unitPrice = $('#UnitPrice[name="UnitPrice"]').val();
        var currency = $('#Currency[name="Currency"]').val();
        var valuationClass = $('#dpValuationClass[name="ValuationClass"]').val();
        var totalPrice = $('#TotalPrice[name="TotalPrice"]').val();

        // Constructing a new row
        var newRow = '<tr class="itemRow_' + line + ' itemRowDataSAP">' +
            '<td>' + (line + 1) + '</td>' +
            `<td style="text-align: center; width: 130px; ">
                <div class="btn-group">
                    <button type="button" class="btn btn-success detail" title="Detail">
                        <i class="fa fa-eye"></i>
                    </button>
                    <button type="button" class="btn btn-warning edit" title="Edit" style="display:block;">
                        <i class="fa fa-edit"></i>
                    </button>
                    <button type="button" class="btn btn-danger remove delete-row" title="Delete">
                        <i class="fa fa-trash-o"></i>
                    </button>
                </div>
            </td>` +
            '<td>' + parseInt(serviceNumber) + '</td>' +
            '<td>' + requestor + '</td>' +
            '<td>' + description + '</td>' +
            '<td>' + `-` + '</td>' +
            '<td>' + quantity + '</td>' +
            '<td>' + unitPrice + '</td>' +
            '<td>' + totalPrice + '</td>' +
            '<td>' + currency + '</td>' +
            '<td>' + valuationClass + '</td>';

        newRow += `<input type="hidden" name="id[]" value="${line}">`;
        newRow += `<input type="hidden" name="idItems[]" value="${modalData.idItems}">`;
        newRow += `<input type="hidden" name="accountAssignment[]" value="${modalData.accountAssignment}">`;
        newRow += `<input type="hidden" name="activityUnit[]" value="${modalData.activityUnit}">`;
        newRow += `<input type="hidden" name="itemCategory[]" value="${modalData.itemCategory}">`;
        newRow += `<input type="hidden" name="portalSequence[]" value="${modalData.portalSequence}">`;
        newRow += `<input type="hidden" name="material[]" value="${modalData.material}">`;
        newRow += `<input type="hidden" name="shortText[]" value="${modalData.shortText}">`;
        newRow += `<input type="hidden" name="descriptionItem[]" value="${modalData.descriptionItem}">`;
        newRow += `<input type="hidden" name="currency[]" value="${modalData.currency}">`;
        newRow += `<input type="hidden" name="unitOfMeasure[]" value="${modalData.unitOfMeasure}">`;
        newRow += `<input type="hidden" name="deliveryDate[]" value="${modalData.deliveryDate}">`;
        newRow += `<input type="hidden" name="materialGroup[]" value="${modalData.materialGroup}">`;
        newRow += `<input type="hidden" name="plant[]" value="${modalData.plant}">`;
        newRow += `<input type="hidden" name="purchasingGroup[]" value="${modalData.purchasingGroup}">`;
        newRow += `<input type="hidden" name="purchasingOrganization[]" value="${modalData.purchasingOrganization}">`;
        newRow += `<input type="hidden" name="sourceOfSupply[]" value="${modalData.sourceOfSupply}">`;
        newRow += `<input type="hidden" name="requestedBy[]" value="${modalData.requestedBy}">`;
        newRow += `<input type="hidden" name="trackingNumber[]" value="${modalData.trackingNumber}">`;
        newRow += `<input type="hidden" name="serviceNo[]" value="${modalData.serviceNo}">`;
        newRow += `<input type="hidden" name="quantity[]" value="${modalData.quantity}">`;
        newRow += `<input type="hidden" name="grossPrice[]" value="${modalData.grossPrice}">`;
        newRow += `<input type="hidden" name="glAccount[]" value="${modalData.glAccount}">`;
        newRow += `<input type="hidden" name="costCenter[]" value="${modalData.costCenter}">`;
        newRow += `<input type="hidden" name="order[]" value="${modalData.order}">`;
        newRow += `<input type="hidden" name="vendorMaterialNumber[]" value="${modalData.vendorMaterialNumber}">`;
        newRow += `<input type="hidden" name="itemText[]" value="${modalData.itemText}">`;
        newRow += `<input type="hidden" name="fixedVendor[]" value="${modalData.fixedVendor}">`;
        newRow += `<input type="hidden" name="wbsElement[]" value="${modalData.wbsElement}">`;
        newRow += `<input type="hidden" name="valuationClass[]" value="${modalData.valuationClass}">`;
        newRow += `<input type="hidden" name="totalPrice[]" value="${modalData.totalPrice}">`;
        newRow += `<input type="hidden" name="itemNote[]" value="${modalData.itemNote}">`; // Tambahan Desfara
        newRow += `<input type="hidden" name="description[]" value="${modalData.description}">`;

        // additional
        newRow += `<input type="hidden" name="quantityService[]" value="${modalData.quantityService}">`;
        newRow += `</tr>`;
        $('#tableUser tbody').append(newRow);

        lineAdded = true;

        $('#tableUser tbody').on('click', '.remove', function () {
            var rowToDelete = $(this).closest('tr');

            Swal.fire({
                title: 'Are you sure?',
                text: "You won't be able to revert this!",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#3085d6',
                cancelButtonColor: '#d33',
                confirmButtonText: 'Yes, delete it!'
            }).then((result) => {
                if (result.isConfirmed) {
                    rowToDelete.remove();
                    lineAdded = false;

                    if ($('#tableUser tbody tr').length === 0) {
                        var noRecordsRow = '<tr class="no-records-found">' +
                            '<td colspan="10">' +
                            '<span class="noMatches">Data not found ..!</span>' +
                            '</td>' +
                            '</tr>';
                        $('#tableUser tbody').append(noRecordsRow);
                    }

                    Swal.fire(
                        'Deleted!',
                        'Your line has been deleted.',
                        'success'
                    );
                    decrementTotalLine();
                }
            });
        });

        incrementTotalLine();
        var noRecordsRow = document.querySelector('tr.no-records-found');
        if (noRecordsRow) {
            noRecordsRow.remove();
        }

        function decrementTotalLine() {
            var totalLineInput = document.getElementById("TotalLine");
            var currentValue = parseInt(totalLineInput.value) || 0;
            totalLineInput.value = Math.max(0, currentValue - 1);
        }

    }
    function updateRowToTable(modalData) {
        var isServiceFormGroupVisible = $('#serviceFormGroup').is(':visible');
        var serviceNumberValue = $('#dpServiceNumber').val();
        var materialNumberValue = $('#dpMaterialNumber').val();
        var serviceNumber = (isServiceFormGroupVisible && serviceNumberValue) ? serviceNumberValue : materialNumberValue;
        var requestor = $('#txtEmployeeName[name="RequestName"]').val();
        var description = $('#DescriptionItem[name="DescriptionItem"]').val();
        var quantity = $('#Quantity[name="Quantity"]').val();
        var unitPrice = $('#UnitPrice[name="UnitPrice"]').val();
        var currency = $('#Currency[name="Currency"]').val();
        var valuationClass = $('#dpValuationClass[name="ValuationClass"]').val();
        var totalPrice = $('#TotalPrice[name="TotalPrice"]').val();

        // Constructing a new row
        var newRow = '<tr class="itemRow_' + modalData.id + ' itemRowDataSAP">' +
            '<td>' + (modalData.id + 1) + '</td>' +
            `<td style="text-align: center; width: 130px; ">
                <div class="btn-group">
                    <button type="button" class="btn btn-success detail" title="Detail">
                        <i class="fa fa-eye"></i>
                    </button>
                    <button type="button" class="btn btn-warning edit" title="Edit" style="display:block;">
                        <i class="fa fa-edit"></i>
                    </button>
                    <button type="button" class="btn btn-danger remove delete-row" title="Delete">
                        <i class="fa fa-trash-o"></i>
                    </button>
                </div>
            </td>` +
            '<td>' + parseInt(serviceNumber) + '</td>' +
            '<td>' + requestor + '</td>' +
            '<td>' + description + '</td>' +
            '<td>' + `-` + '</td>' +
            '<td>' + quantity + '</td>' +
            '<td>' + unitPrice + '</td>' +
            '<td>' + totalPrice + '</td>' +
            '<td>' + currency + '</td>' +
            '<td>' + valuationClass + '</td>';

        newRow += `<input type="hidden" name="id[]" value="${modalData.id}">`;
        newRow += `<input type="hidden" name="idItems[]" value="${modalData.idItems}">`;
        newRow += `<input type="hidden" name="accountAssignment[]" value="${modalData.accountAssignment}">`;
        newRow += `<input type="hidden" name="activityUnit[]" value="${modalData.activityUnit}">`;
        newRow += `<input type="hidden" name="itemCategory[]" value="${modalData.itemCategory}">`;
        newRow += `<input type="hidden" name="portalSequence[]" value="${modalData.portalSequence}">`;
        newRow += `<input type="hidden" name="material[]" value="${modalData.material}">`;
        newRow += `<input type="hidden" name="shortText[]" value="${modalData.shortText}">`;
        newRow += `<input type="hidden" name="descriptionItem[]" value="${modalData.descriptionItem}">`;
        newRow += `<input type="hidden" name="currency[]" value="${modalData.currency}">`;
        newRow += `<input type="hidden" name="unitOfMeasure[]" value="${modalData.unitOfMeasure}">`;
        newRow += `<input type="hidden" name="deliveryDate[]" value="${modalData.deliveryDate}">`;
        newRow += `<input type="hidden" name="materialGroup[]" value="${modalData.materialGroup}">`;
        newRow += `<input type="hidden" name="plant[]" value="${modalData.plant}">`;
        newRow += `<input type="hidden" name="purchasingGroup[]" value="${modalData.purchasingGroup}">`;
        newRow += `<input type="hidden" name="purchasingOrganization[]" value="${modalData.purchasingOrganization}">`;
        newRow += `<input type="hidden" name="sourceOfSupply[]" value="${modalData.sourceOfSupply}">`;
        newRow += `<input type="hidden" name="requestedBy[]" value="${modalData.requestedBy}">`;
        newRow += `<input type="hidden" name="trackingNumber[]" value="${modalData.trackingNumber}">`;
        newRow += `<input type="hidden" name="serviceNo[]" value="${modalData.serviceNo}">`;
        newRow += `<input type="hidden" name="quantity[]" value="${modalData.quantity}">`;
        newRow += `<input type="hidden" name="grossPrice[]" value="${modalData.grossPrice}">`;
        newRow += `<input type="hidden" name="glAccount[]" value="${modalData.glAccount}">`;
        newRow += `<input type="hidden" name="costCenter[]" value="${modalData.costCenter}">`;
        newRow += `<input type="hidden" name="order[]" value="${modalData.order}">`;
        newRow += `<input type="hidden" name="vendorMaterialNumber[]" value="${modalData.vendorMaterialNumber}">`;
        newRow += `<input type="hidden" name="itemText[]" value="${modalData.itemText}">`;
        newRow += `<input type="hidden" name="fixedVendor[]" value="${modalData.fixedVendor}">`;
        newRow += `<input type="hidden" name="wbsElement[]" value="${modalData.wbsElement}">`;
        newRow += `<input type="hidden" name="valuationClass[]" value="${modalData.valuationClass}">`;
        newRow += `<input type="hidden" name="totalPrice[]" value="${modalData.totalPrice}">`;
        newRow += `<input type="hidden" name="itemNote[]" value="${modalData.itemNote}">`; // Tambahan Desfara
        newRow += `<input type="hidden" name="description[]" value="${modalData.description}">`;

        // additional
        newRow += `<input type="hidden" name="quantityService[]" value="${modalData.quantityService}">`;
        newRow += `</tr>`;
        //$(".itemRow_" + modalData.id).remove();
        //$('#tableUser tbody').append(newRow);
        $(".itemRow_" + modalData.id).replaceWith(newRow);

    }

    function formatName(name) {
        var result = name.replace(/([A-Z])/g, " $1");
        return result.charAt(0).toUpperCase() + result.slice(1);
    }

    function incrementTotalLine() {
        var totalLineInput = document.getElementById("TotalLine");
        var currentValue = parseInt(totalLineInput.value) || 0;
        totalLineInput.value = currentValue + 1;
    }

    function resetModalFormValues() {

        $('#id[name="id"]').val("");
        $('#dpAccountAssigment[name="AccountAssigment"]').val(null).trigger('change');
        $('#dpItemCategory[name="ItemCategory"]').val(null).trigger('change');
        $('#dpPurchasingOrganization[name="PurchasingOrganization"]').val(null).trigger('change');
        $('#dpSourceOfSupply[name="SourceOfSupply"]').val(null).trigger('change');
        $('#dpMaterialGroup[name="MaterialGroup"]').val("");
        $('#dpCostCenter[name="CostCenter"]').val(null).trigger('change');
        $('#dpGLAccount[name="GLAccount"]').val(null).trigger('change');

        $('#dpServiceNumber[name="ServiceNumber"]').val(null).trigger('change');
        $('#dpMaterialNumber[name="MaterialNumber"]').val(null).trigger('change');
        $('#ShortText[name="ShortText"]').val("");
        $('#QuantityService[name="QuantityService"]').val("");
        $('#ActivityUnit[name="ActivityUnit"]').val("");
        $('#DescriptionItem[name="DescriptionItem"]').val("");
        $('#dpValuationClass[name="ValuationClass"]').val(null).trigger('change');
        $('#DeliveryDate[name="DeliveryDate"]').val("");

        $('#dpUOM[name="UOM"]').val("").val(null).trigger('change');
        $('#dpRTN[name="RTN"]').val("").val(null).trigger('change');
        $('#dpOrderIO[name="OrderIO"]').val("").val(null).trigger('change');
        $('#dpWBS[name="WBS"]').val("").val(null).trigger('change');
        $('#Currency[name="Currency"]').val(null).trigger('change');
        $('#UnitPrice[name="UnitPrice"]').val("");
        $('#Quantity[name="Quantity"]').val("");
        $('#TotalPrice[name="TotalPrice"]').val("");

        // Resetting select dropdowns
        // $('#myModalPlace select').prop('selectedIndex', 0);  // This sets it to the first option, typically the default one

        // If you have checkboxes or radio buttons, you can reset them as well:
        // $('#myModalPlace input[type="checkbox"]').prop('checked', false);
        // $('#myModalPlace input[type="radio"]').prop('checked', false);
    }

    $('#dpPlantID').change(function () {
        var selectedStras = $(this).find('option:selected').data('stras');
        $('#DeliveryAddress').val(selectedStras);
    });

    $('#dpPRType').on('change', function () {
        var selectedValue = $(this).val();

        if (selectedValue === 'ZRO1') {
            $('#CustomerDataActivity').val('Standard');
        } else {
            $('#CustomerDataActivity').val('');
        }
    });

    const now = new Date();
    const offsetInMillis = 7 * 60 * 60 * 1000;
    const indonesianTimestampInSeconds = Math.floor((now.getTime() + offsetInMillis) / 100);
    // const indonesianTimestampInMilliseconds = now.getTime() + offsetInMillis;
    // $('#RequestNumber').val(indonesianTimestampInSeconds);

    $('#btnSubmit').on('click', function (e) {
        e.preventDefault();

        $(this).css({
            'pointer-events': 'none',
            'opacity': '0.6'
        });

        let isMaterialFilled = false;
        $("input[name='material[]']").each(function () {
            if ($(this).val()) {
                isMaterialFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        let isServiceNoFilled = false;
        $("input[name='serviceNo[]']").each(function () {
            if ($(this).val()) {
                isServiceNoFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        if (!isMaterialFilled && !isServiceNoFilled) {
            Swal.fire({
                title: 'Error',
                text: 'At least one material master or service master field must be filled!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyCostCenterRequired = false;
        $("input[name='costCenter[]']").each(function () {
            if (!$(this).val()) {
                isEmptyCostCenterRequired = true;
                return false;
            }
        });

        if (isEmptyCostCenterRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Cost Center field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyGlAccountRequired = false;
        $("input[name='glAccount[]']").each(function () {
            if (!$(this).val()) {
                isEmptyGlAccountRequired = true;
                return false;
            }
        });

        if (isEmptyGlAccountRequired) {
            Swal.fire({
                title: 'Error',
                text: 'GL Account field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyGrossPriceRequired = false;
        $("input[name='grossPrice[]']").each(function () {
            if (!$(this).val()) {
                isEmptyGrossPriceRequired = true;
                return false;
            }
        });

        if (isEmptyGrossPriceRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Unit Price field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyQuantityRequired = false;
        $("input[name='quantity[]']").each(function () {
            if (!$(this).val()) {
                isEmptyQuantityRequired = true;
                return false;
            }
        });

        if (isEmptyQuantityRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Quantity field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyTrackingNumberRequired = false;
        $("input[name='trackingNumber[]']").each(function () {
            if (!$(this).val()) {
                isEmptyTrackingNumberRequired = true;
                return false;
            }
        });

        if (isEmptyTrackingNumberRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Tracking Number field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyRequestByRequired = false;
        $("input[name='requestBy[]']").each(function () {
            if (!$(this).val()) {
                isEmptyRequestByRequired = true;
                return false;
            }
        });

        if (isEmptyRequestByRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Request By field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyPlantRequired = false;
        $("input[name='plant[]']").each(function () {
            if (!$(this).val()) {
                isEmptyPlantRequired = true;
                return false;
            }
        });

        if (isEmptyPlantRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Plant field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyMaterialGroupRequired = false;
        $("input[name='materialGroup[]']").each(function () {
            if (!$(this).val()) {
                isEmptyMaterialGroupRequired = true;
                return false;
            }
        });

        if (isEmptyMaterialGroupRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Material Group field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyDeliveryDateRequired = false;
        $("input[name='deliveryDate[]']").each(function () {
            if (!$(this).val()) {
                isEmptyDeliveryDateRequired = true;
                return false;
            }
        });

        if (isEmptyDeliveryDateRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Delivery Date field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyShortTextRequired = false;
        $("input[name='shortText[]']").each(function () {
            if (!$(this).val()) {
                isEmptyShortTextRequired = true;
                return false;
            }
        });

        if (isEmptyShortTextRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Short Text field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyItemCategoryRequired = false;
        $("input[name='itemCategory[]']").each(function () {
            if (!$(this).val()) {
                isEmptyItemCategoryRequired = true;
                return false;
            }
        });

        if (isEmptyItemCategoryRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Item Category field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isEmptyAccountAssignmentRequired = false;
        $("input[name='accountAssignment[]']").each(function () {
            if (!$(this).val()) {
                isEmptyAccountAssignmentRequired = true;
                return false;
            }
        });

        if (isEmptyAccountAssignmentRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Account Assignment field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let prTypeRequired = $("#dpPRType").val();
        if (!prTypeRequired) {
            Swal.fire({
                title: 'Error',
                text: 'PR Type is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let PRDescriptionRequired = $("#PRDescription").val();
        if (!PRDescriptionRequired.trim()) {
            Swal.fire({
                title: 'Error',
                text: 'PR Description is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let prNumber = $("#RequestNumber").val();
        let headerNote = $("#PRDescription").val();
        let prType = $("#dpPRType").val();
        let CustomerDataActivity = $("#CustomerDataActivity").val();
        let PlantID = $("#dpPlantID").val();
        let IFRS16ContractNumber = $("#IFRS16ContractNumber").val();
        let DeliveryAddress = $("#DeliveryAddress").val();
        let TotalLine = $("#TotalLine").val();
        let PRDescription = $("#PRDescription").val();
        let PRPurpose = $("#PRPurpose").val();
        let RequestDate = $("#txtRequestDate").val();
        let SNEmployee = $("#txtSNEmployee").val();
        let RequestName = $("#txtEmployeeName").val();
        let Email = $("#txtEmail").val();
        let DepartementBranch = $("#txtDepartemen").val();
        let BusinessArea = $("#txtBusinessArea").val();
        let NoteForInternal = $("#NoteForInternal").val();
        let NoteForVendor = $("#NoteForVendor").val();
        let StorageLocation = $("#StorageLocation").val();
        let Attactement = $("#Attactement").val();

        let itemsArray = [];

        $(".itemRowDataSAP").each(function () {
            let item = {
                idItems: $(this).find("input[name='idItems[]']").val(),
                accountAssignment: $(this).find("input[name='accountAssignment[]']").val(),
                itemCategory: $(this).find("input[name='itemCategory[]']").val(),
                portalSequence: $(this).find("input[name='portalSequence[]']").val(),
                material: $(this).find("input[name='material[]']").val(),
                shortText: $(this).find("input[name='shortText[]']").val(),
                descriptionItem: $(this).find("input[name='descriptionItem[]']").val(),
                activityUnit: $(this).find("input[name='activityUnit[]']").val(),
                currency: $(this).find("input[name='currency[]']").val(),
                unitOfMeasure: $(this).find("input[name='unitOfMeasure[]']").val(),
                deliveryDate: $(this).find("input[name='deliveryDate[]']").val(),
                materialGroup: $(this).find("input[name='materialGroup[]']").val(),
                plant: $(this).find("input[name='plant[]']").val(),
                purchasingGroup: $(this).find("input[name='purchasingGroup[]']").val(),
                purchasingOrganization: $(this).find("input[name='purchasingOrganization[]']").val(),
                sourceOfSupply: $(this).find("input[name='sourceOfSupply[]']").val(),
                requestedBy: $(this).find("input[name='requestedBy[]']").val(),
                trackingNumber: $(this).find("input[name='trackingNumber[]']").val(),
                serviceNo: $(this).find("input[name='serviceNo[]']").val(),
                quantity: $(this).find("input[name='quantity[]']").val(),
                grossPrice: $(this).find("input[name='grossPrice[]']").val(),
                glAccount: $(this).find("input[name='glAccount[]']").val(),
                costCenter: $(this).find("input[name='costCenter[]']").val(),
                order: $(this).find("input[name='order[]']").val(),
                vendorMaterialNumber: $(this).find("input[name='vendorMaterialNumber[]']").val(),
                valuationClass: $(this).find("input[name='valuationClass[]']").val(),
                itemText: $(this).find("input[name='itemText[]']").val(),
                fixedVendor: $(this).find("input[name='fixedVendor[]']").val(),
                wbsElement: $(this).find("input[name='wbsElement[]']").val(),
                quantityService: $(this).find("input[name='quantityService[]']").val(),
                itemNote = $(this).find("input[name='itemNote[]']").val(), // Tambahan Desfara
                totalPrice: $(this).find("input[name='totalPrice[]']").val()
            };
            itemsArray.push(item);
        });

        let ObjectData = {
            prNumber: prNumber,
            headerNote: headerNote,
            prType: prType,
            CustomerDataActivity: CustomerDataActivity,
            PlantID: PlantID,
            IFRS16ContractNumber: IFRS16ContractNumber,
            DeliveryAddress: DeliveryAddress,
            TotalLine: TotalLine,
            PRDescription: PRDescription,
            PRPurpose: PRPurpose,
            RequestDate: RequestDate,
            SNEmployee: SNEmployee,
            RequestName: RequestName,
            Email: Email,
            DepartementBranch: DepartementBranch,
            BusinessArea: BusinessArea,
            NoteForInternal: NoteForInternal,
            NoteForVendor: NoteForVendor,
            StorageLocation: StorageLocation,
            Attactement: Attactement,
            UploadedFilename: uploadedFilenamedb,
            items: itemsArray
        };


        console.log(uploadedFilenamedb);
        let combinedData = {
            objectData: ObjectData
        };
        console.log(combinedData);

        let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
        $.ajax({
            async: false,
            url: '/EPR/UpdatePR',
            type: 'POST',
            data: JSON.stringify(combinedData),
            accepts: "application/json",
            contentType: "application/json",
            success: function (response) {
                console.log(response)
                if (response.Code == 200) {
                    Swal.fire({
                        title: 'Success!',
                        text: response.Reason,
                        icon: 'success',
                        confirmButtonText: 'OK'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            window.location.href = purchaseRequestUrl;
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
                alert("There was an error while sending the request.");
            }
        });
    });

    var cleaveUnitPrice = new Cleave('#UnitPrice', {
        numeral: true,
        numeralThousandsGroupStyle: 'thousand'
    });

    var cleaveQuantity = new Cleave('#Quantity', {
        numeral: true,
        numeralThousandsGroupStyle: 'thousand'
    });

});

function getRawValue(formattedValue) {
    return parseFloat(formattedValue.replace(/,/g, ''));
}

document.addEventListener('DOMContentLoaded', function () {

    var quantityInput = document.getElementById('Quantity');
    var unitPriceInput = document.getElementById('UnitPrice');
    var totalPriceInput = document.getElementById('TotalPrice');

    function updateTotalPrice() {
        var quantity = getRawValue(quantityInput.value) || 0;
        var unitPrice = getRawValue(unitPriceInput.value) || 0;

        // Update the raw input value and format using cleave
        totalPriceInput.value = (quantity * unitPrice).toFixed(2);
        var cleaveTotalPrice = new Cleave('#TotalPrice', {
            numeral: true,
            numeralThousandsGroupStyle: 'thousand'
        });
    }

    quantityInput.addEventListener('input', updateTotalPrice);
    unitPriceInput.addEventListener('input', updateTotalPrice);
});
