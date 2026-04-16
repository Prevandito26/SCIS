let ListMaterialNumber = [];
let ListServiceNumber = [];
let ListCostCenter = [];
let ListGLAccountByValuation, ListValuationClass, ListSourceOfSupply, ListAddressPoint = [];
let ItemDist = [];
function LoadPRHeader(prNumber) {
    return $.ajax({
        url: '/EPR/GetPRHeader?prNumber=' + prNumber,
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#typeApprove").attr("data-type-approve", data.Data.GetPRHeaderData[0].ApprovalStatus);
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
                LoadEndUser(1, 20, data.Data.GetPRHeaderData[0].EURequestName);
                var $option = $("<option selected></option>").val(data.Data.GetPRHeaderData[0].EUSNEmployee).text(data.Data.GetPRHeaderData[0].EUSNEmployee + " - " + data.Data.GetPRHeaderData[0].EURequestName);
                $option.data('employee_name', data.Data.GetPRHeaderData[0].EURequestName); // Set the data attribute here
                $option.data('email', data.Data.GetPRHeaderData[0].EUEmail); // Set the data attribute here
                $option.data('departement_branch', data.Data.GetPRHeaderData[0].EUDepartementBranch); // Set the data attribute here
                $option.data('bussiness_area', data.Data.GetPRHeaderData[0].EUBusinessArea); // Set the data attribute here
                $('#dpEndUser').append($option).trigger('change');
                LoadGLAccountHeader(1, 20, data.Data.GetPRHeaderData[0].GLAccount).then(function () {
                    $('#dpGLAccountHeader').val(data.Data.GetPRHeaderData[0].GLAccount).trigger('change');
                });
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
                var items = data.Data.GetPRItemData;
                var $tbody = $("#tableUser tbody");
                $tbody.empty();
                $("#TotalLine").val(items.length);
                $.each(items, function (index, item) {
                    // Call the loadItemData function and handle the result using a Promise
                    ItemDist = [];

                    var purchasingGroup = items[0].PurchasingGroup;

                    $("#dpPurchasingGroup").val(purchasingGroup).change();

                    var $row = $('<tr>').addClass("itemRow_" + index + " itemRowDataSAP");

                    var myMaterial = item.MaterialNumber && item.MaterialNumber != "null" ? item.MaterialNumber : "";
                    var myService = item.ServiceNumber && item.ServiceNumber != "null" ? item.ServiceNumber : "";
                    var materialOrService = myMaterial ? myMaterial : myService;
                    var myAccountAssignment = item.AccountAssignment && item.AccountAssignment != "null" ? item.AccountAssignment : "";
                    var myItemCategory = item.ItemCategory && item.ItemCategory != "null" ? item.ItemCategory : "";
                    var myCostCenter = item.CostCenterDist && item.CostCenterDist != "null" ? item.CostCenterDist : "";
                    var myGLAccount = item.GLAccountDist && item.GLAccount != "null" ? item.GLAccountDist : "";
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
                    var myPIR = item.PIR && item.PIR != "null" ? item.PIR : "";
                    var mySCTenderCode = item.SCTenderCode && item.SCTenderCode != "null" ? item.SCTenderCode : ""; //Tambah Tender Code
                    var myIsDeleted = item.IsDeleted && item.IsDeleted != "null" ? item.IsDeleted : "";
                    var itmDist = JSON.parse(item.PRItemDistData);
                    if (itmDist != null) {
                        $.each(itmDist, function (key, val) {
                            ItemDist.push({
                                'id': val.Id,
                                'prItemId': val.PRItemId,
                                'line': (parseInt(val.ItemSerialNo) - 1),
                                'costCenter': val.CostCenterDist,
                                'glAccount': val.GLAccountDist,
                                'orderIO': val.OrderDist,
                                'wbs': val.WBSDist,
                                'quantityDiv': val.QtyDist
                            });
                        });
                    }

                    $row.append('<td>' + (index + 1) + '</td>');
                    if (myIsDeleted.toLowerCase() === "true") {
                        $row.append('<td style="text-align: center; color:red; width: 130px;">This Item Deleted</td>');
                    } else {
                        $row.append('<td style="text-align: center; width: 130px;">'
                            + '<div class="btn-group">'
                            + '   <button type = "button" class= "btn btn-success detail" title = "Detail">'
                            + '       <i class="fa fa-eye"></i>'
                            + '   </button >'
                            + '</div> '
                            + '</td>');
                    }
                   

                    $row.append('<td>' + parseInt(materialOrService) + '</td>');
                    $row.append('<td>' + requestName + '</td>');
                    $row.append('<td>' + item.DescriptionItem + '</td>');
                    $row.append('<td>' + myMaterialGroup + '</td>');
                    $row.append('<td>' + item.Quantity + '</td>');
                    $row.append('<td>' + item.UnitPrice + '</td>');
                    $row.append('<td>' + item.TotalPrice + '</td>');
                    $row.append('<td>' + item.Currency + '</td>');
                    $row.append('<td>' + myGLAccount + '</td>');
                    $row.append('<td>' + myCostCenter + '</td>');                   
                    $row.append('<td>' + item.ValuationClass + '</td>');
                    // ... Add other TDs here, based on the data structure of item

                    $row.append('<input type="hidden" name="index[]" value="' + index + '">');
                    $row.append('<input type="hidden" name="id[]" value="' + item.Id + '">');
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
                    $row.append('<input type="hidden" name="pir[]" value="' + myPIR + '">');
                    $row.append('<input type="hidden" name="scTenderCode[]" value="' + mySCTenderCode + '">'); //Tambah Tender Code
                    $row.append(`<input type="hidden" name="itemDist[]" value='${JSON.stringify(ItemDist)}'>`);
                    $row.append('<input type="hidden" name="deliveryDate[]" value="' + formatDate(item.DeliveryDate, '') + '">');

                    // ... Add other hidden inputs here, based on the data structure of item

                    $tbody.append($row);
                });
                ItemDist = [];
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadItemDistData(prItemId) {
    return new Promise(function (resolve, reject) {
        $.ajax({
            url: '/EPR/GetPRItemDist?prItemId=' + prItemId,
            type: 'GET',
            dataType: 'json',
            success: function (data) {
                if (data.Data.Error == false) {
                    // Resolve the Promise with the retrieved items
                    resolve(data.Data.ListDataItemDistPR);
                } else {
                    // Reject the Promise with an error message
                    reject("Error Pada Service " + data.Data.Message);
                }
            },
            error: function (error) {
                // Reject the Promise with the AJAX error
                reject(error);
            }
        });
    });
}

function formatDate(serializedDate) {
    var timestamp = parseInt(serializedDate.match(/\/Date\((\d+)\)\//)[1]);
    var date = new Date(timestamp);
    var formattedDate = date.getFullYear() + '/' + 
                       ('0' + (date.getMonth() + 1)).slice(-2) + '/' + 
                       ('0' + date.getDate()).slice(-2);
    return formattedDate;
}

function LoadEmployee() {
    return $.ajax({
        url: '/EPR/GetDetailEmployePR',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            console.log(data.Data.Employee.length);
            if (data.Data.Employee.length > 0) {
                $("#txtSNEmployee").val(data.Data.Employee[0].SAP_User_ID);
                $("#txtEmployeeName").val(data.Data.Employee[0].Employee_Name);
                $("#txtEmail").val(data.Data.Employee[0].Email);
                $("#txtBusinessArea").val(data.Data.Employee[0].Business_Area + "-" + data.Data.Employee[0].Business_Area_Desc);
                $("#txtDepartemen").val(data.Data.Employee[0].Department_Id + "-" + data.Data.Employee[0].Department_Name);
                $("#txtAssignTo").val(data.Data.Employee[0].Superior_ID + "-" + data.Data.Employee[0].SuperiorName);
            }
            else {
                let prUrl = $('#purchaseRequestData').data('purchase-request-url');
                Swal.fire({
                    title: 'Email Not Registered',
                    text: 'Email has not been registered on the application, please contact Administration SCIS!',
                    icon: 'error',
                    confirmButtonText: 'OK',
                    allowOutsideClick: false,
                    allowEscapeKey: false
                }).then((result) => {
                    if (result.isConfirmed) {
                        window.location.href = prUrl;
                    }
                });
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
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

function LoadSourceOfSupply(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetSourceOfSupply',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpSourceOfSupply option:gt(0)").remove();
                var options = "";
                ListSourceOfSupply = data.Data.ListSourceOfSupply;
                //for (var i = 0; i < DataResult.length; i++) {
                //    options += "<option value='" + DataResult[i].LIFNR + "'>" + DataResult[i].LIFNR + " - " + DataResult[i].NAME1 + "</option>";
                //}
                //$("#dpSourceOfSupply").append(options);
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
                //for (var i = 0; i < DataResult.length; i++) {
                //    if (shouldDisplayForPrefix(DataResult[i], prefix)) {
                //        options += "<option value = '" + DataResult[i].BKLAS + "'>" + DataResult[i].BKLAS + " - " + DataResult[i].BKBEZ + " </option>";
                //    }
                //}
                //$("#dpValuationClass").html(options);  // Clear and replace options
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadValuationClass() {
    return $.ajax({
        url: '/EPR/GetValuationClass',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                var options = "";
                ListValuationClass = data.Data.ListValuationClass;
                //for (var i = 0; i < DataResult.length; i++) {
                //    if (selectedPrefixEdit != '') {
                //        if (shouldDisplayForPrefix(DataResult[i], selectedPrefixEdit)) {
                //            options += "<option value = '" + DataResult[i].BKLAS + "'>" + DataResult[i].BKLAS + " - " + DataResult[i].BKBEZ + " </option>";
                //        }
                //    } else {
                //        options += "<option value = '" + DataResult[i].BKLAS + "'>" + DataResult[i].BKLAS + " - " + DataResult[i].BKBEZ + " </option>";
                //    }
                //}
                //$("#dpValuationClass").append(options);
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

function LoadGLAccountByValuation(pageNumber, pageSize, search, valuation) {
    return $.ajax({
        url: '/EPR/GetGLAccountByValuation',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search, valuation: valuation },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpGLAccount option:gt(0)").remove();
                var options = "";
                ListGLAccountByValuation = data.Data.ListSelectOption;

                //for (var i = 0; i < DataResult.length; i++) {
                //    options += "<option value = '" + DataResult[i].SAKNR+ "'>" + DataResult[i].SAKNR + " - " + DataResult[i].TXT50 + " </option>";
                //}
                //$("#dpGLAccount").append(options);
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadCostCenter(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetCostCenter',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpCostCenter option:gt(0)").remove();
                var options = "";
                ListCostCenter = data.Data.ListCostCenter;
                //for (var i = 0; i < DataResult.length; i++) {
                //    options += "<option value = '" + DataResult[i].KOSTL+ "'>" + DataResult[i].KOSTL + " - " +  DataResult[i].ABTEI +" </option>";
                //}
                //$("#dpCostCenter").append(options);
            } else {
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

function LoadServiceNumber(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetServiceNumber',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpServiceNumber option:gt(0)").remove();
                var options = "";
                var DataResult = data.Data.ListServiceNumber;
                ListServiceNumber = data.Data.ListServiceNumber;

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

function LoadMaterialNumber(pageNumber, pageSize, search, plant) {
    return $.ajax({
        url: '/EPR/GetMaterialNumberSelectOption', //20260303
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search, plant: plant },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpMaterialNumber option:gt(0)").remove();
                var options = "";
                var DataResult = data.Data.ListMaterialNumber;
                ListMaterialNumber = data.Data.ListMaterialNumber;
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadEndUser(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetAllEmployeePR',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            console.log(data);
            if (data.Data.Error == false) {
                $("#dpEndUser option:gt(0)").remove();
                var options = "";
                var DataResult = data.Data.Employee;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option data-employee_name='" + DataResult[i].Employee_Name + "' data-email='" + DataResult[i].Email + "' data-departement_branch='" + DataResult[i].Department_Id + '-' + DataResult[i].Department_Name + "' data-bussiness_area='" + DataResult[i].Business_Area + '-' + DataResult[i].Business_Area_Desc + "' value = '" + DataResult[i].Employee_Id + "'>" + DataResult[i].Employee_Id + " - " + DataResult[i].Employee_Name + " </option>";
                }
                $("#dpEndUser").append(options);
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadGLAccountHeader(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetGLAccount',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpGLAccountHeader option:gt(0)").remove();
                var options = "";
                var DataResult = data.Data.ListGLAccount;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].SAKNR + "'>" + DataResult[i].SAKNR + " - " + DataResult[i].TXT50 + " </option>";
                }
                $("#dpGLAccountHeader").append(options);
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadAddressPoint(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetAddressPoint',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpAddressPoint option:gt(0)").remove();
                var options = "";
                ListAddressPoint = data.Data.ListAddressPoint;
                //for (var i = 0; i < DataResult.length; i++) {
                //    options += "<option data-delivery_ap='" + DataResult[i].MC_NAME1 + " - " + DataResult[i].MC_CITY1 + " - " + DataResult[i].MC_STREET + "' value = '" + DataResult[i].ADDRNUMBER + "'>" + DataResult[i].ADDRNUMBER + " - " + DataResult[i].MC_NAME1 + " </option>";
                //}
                //$("#dpAddressPoint").append(options);
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

function LoadGLAccount(pageNumber, pageSize, search) {
    return $.ajax({
        url: '/EPR/GetGLAccount',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search },
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#dpGLAccount option:gt(0)").remove();
                var options = "";
                var DataResult = data.Data.ListGLAccount;
                for (var i = 0; i < DataResult.length; i++) {
                    options += "<option value = '" + DataResult[i].SAKNR + "'>" + DataResult[i].SAKNR + " - " + DataResult[i].TXT50 + " </option>";
                }
                $("#dpGLAccount").append(options);
            } else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        }
    });
}

//20260303
function LoadPIR(pageNumber, pageSize, pirValue, materialNumber, materialGroup, purchasingOrganization, sourceOfSupply) {
    var matNum = materialNumber || "";
    var matGroup = materialGroup || "";
    var purchOrg = purchasingOrganization || "";

    if (matNum && matGroup && purchOrg) {
        $('#dpPIR').prop('disabled', false);

        return $.ajax({
            url: '/EPR/GetPIRSelectOption',
            type: 'GET',
            data: {
                pageNumber: pageNumber,
                pageSize: pageSize,
                search: "",
                materialNumber: materialNumber || "",
                materialGroup: materialGroup || "",
                purchasingOrganization: purchasingOrganization || "",
                sourceOfSupply: sourceOfSupply || ""
            },
            dataType: 'json',
            success: function (data) {
                if (data.Data.Error === false) {
                    $("#dpPIR option:gt(0)").remove();
                    var list = data.Data.ListSelectOption || [];
                    var options = "";
                    for (var i = 0; i < list.length; i++) {
                        options += "<option value='" + list[i].id + "'>" + list[i].text + "</option>";
                    }
                    $("#dpPIR").append(options);
                    if (pirValue) {
                        if ($("#dpPIR option[value='" + pirValue + "']").length === 0) {
                            $("#dpPIR").append($("<option>", { value: pirValue, text: pirValue }));
                        }
                        $("#dpPIR").val(pirValue).trigger('change');
                    } else if (list.length > 0) {
                        $("#dpPIR").val(list[0].id).trigger('change');
                    }
                } else {
                    alert("Error Pada Service: " + data.Data.Message);
                }
            },
            error: function (error) {
                console.log(error);
            }
        });
    } else {
        $('#dpPIR').prop('disabled', true);
    }
}

function LoadSCTenderCode(pageNumber, pageSize, scTenderCodeValue, serviceNumber, purchasingOrganization, plant, sourceOfSupply) {
    var plt = plant || "";
    var serNum = serviceNumber || "";
    var purchOrg = purchasingOrganization || "";

    if (serNum && purchOrg) {
        $('#dpSCTenderCode').prop('disabled', false);

        return $.ajax({
            url: '/EPR/GetSCTenderCodeSelectOption',
            type: 'GET',
            data: {
                pageNumber: pageNumber,
                pageSize: pageSize,
                search: scTenderCodeValue || "",
                serviceNumber: serNum,
                purchasingOrganization: purchOrg,
                plant: plt,
                sourceOfSupply: sourceOfSupply || ""
            },
            dataType: 'json',
            success: function (data) {
                if (data.Data.Error === false) {
                    $("#dpSCTenderCode option:gt(0)").remove();
                    var list = data.Data.ListSelectOption || [];
                    var options = "";
                    for (var i = 0; i < list.length; i++) {
                        options += "<option value='" + list[i].id + "'>" + list[i].text + "</option>";
                    }
                    $("#dpSCTenderCode").append(options);
                    if (scTenderCodeValue) {
                        if ($("#dpSCTenderCode option[value='" + scTenderCodeValue + "']").length === 0) {
                            $("#dpSCTenderCode").append($("<option>", { value: scTenderCodeValue, text: scTenderCodeValue }));
                        }
                        $("#dpSCTenderCode").val(scTenderCodeValue).trigger('change');
                    } else if (list.length > 0) {
                        $("#dpSCTenderCode").val(list[0].id).trigger('change');
                    }
                } else {
                    alert("Error Pada Service: " + data.Data.Message);
                }
            },
            error: function (error) {
                console.log(error);
            }
        });
    } else {
        $('#dpSCTenderCode').prop('disabled', true);
        return $.when();
    }
}
//End 20260303

function findObjectByKey(array, key, value) {
    return array.find(function (obj) {
        return obj[key] === value;
    });
}

$(document).ready(function() {

    //ajax serverside end user
    $("#dpEndUser").select2({
        minimumInputLength: 3,
        placeholder: 'Select an Option',
        ajax: {
            url: "/EPR/GetAllEmployeeSelectOptionPR?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                var data = data.Data.Employee;
                let modifiedData = data.map(obj => {
                    return {
                        ...obj,
                        id: `${obj.Employee_Id}`,
                        text: `${obj.Employee_Id} - ${obj.Employee_Name}`,
                        employee_name: `${obj.Employee_Name}`,
                        email: `${obj.Email}`,
                        departement_branch: `${obj.Department_Id} - ${obj.Department_Name}`,
                        bussiness_area: `${obj.Business_Area} - ${obj.Business_Area_Desc}`
                    };
                });
                console.log(modifiedData);
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
        templateSelection: function (container) {
            $(container.element).attr("data-employee_name", container.employee_name);
            $(container.element).attr("data-email", container.email);
            $(container.element).attr("data-departement_branch", container.departement_branch);
            $(container.element).attr("data-bussiness_area", container.bussiness_area);
            return container.text;
        }
    });
    //end

    //ajax serverside end user
    $("#dpGLAccount").select2({
        minimumInputLength: 3,
        placeholder: 'Select an Option',
        ajax: {
            url: "/EPR/GetGLAccountByValuation?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                var valuation = $("#dpValuationClass").val();
                return {
                    search: params.term, // search term
                    valuation: valuation
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                var data = data.Data.ListSelectOption;
                let modifiedData = data.map(obj => {
                    const idWithoutZeros = parseInt(obj.id, 10).toString(); // Removing leading zeros from id
                    return {
                        ...obj,
                        text: `${idWithoutZeros} - ${obj.text.split(' - ')[1]}` // Concatenating id and text
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
    });
    //end

    //ajax serverside end user
    $("#dpGLAccountHeader").select2({
        minimumInputLength: 3,
        placeholder: 'Select an Option',
        ajax: {
            url: "/EPR/GetGLAccountSelectOption?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                var data = data.Data.ListSelectOption;
                let modifiedData = data.map(obj => {
                    const idWithoutZeros = parseInt(obj.id, 10).toString(); // Removing leading zeros from id
                    return {
                        ...obj,
                        text: `${idWithoutZeros} - ${obj.text.split(' - ')[1]}` // Concatenating id and text
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
    });
    //end

    //ajax serverside CostCenter
    $("#dpCostCenter").select2({
        minimumInputLength: 3,
        placeholder: 'Select an Option',
        ajax: {
            url: "/EPR/GetCostCenterSelectOption?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                var data = data.Data.ListSelectOption;
                let modifiedData = data.map(obj => {
                    // Removing leading zeros from id
                    return {
                        ...obj,
                        text: `${obj.id} - ${obj.text}` // Concatenating id and text
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
    });
    //end

    //20260303
    $("#dpSourceOfSupply").select2({
        placeholder: 'Select an Option',
        allowClear: true,
        ajax: {
            url: "/EPR/GetSourceOfSupplySelectOption?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    plant: $("#dpPlantID").val(),
                    materialNumber: $("#dpMaterialNumber").val(),
                    serviceNumber: $("#dpServiceNumber").val(), //20260226
                    purchasingOrganization: $("#dpPurchasingOrganization").val()
                };

            },
            processResults: function (data) {
                var data = data.Data.ListSelectOption;
                let modifiedData = data.map(obj => {
                    if (!obj.id) {
                        return {
                            id: "NULL",
                            text: obj.text
                        };
                    }
                    const idWithoutZeros = parseInt(obj.id, 10).toString();
                    return {
                        id: obj.id,
                        text: `${idWithoutZeros} - ${obj.text}`
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
    }).on('select2:select', function (e) {
        var materialNumber = $("#dpMaterialNumber").val();
        var materialGroup = $("#dpMaterialGroup").val();
        var purchasingOrganization = $("#dpPurchasingOrganization").val();
        var sourceOfSupply = $("#dpSourceOfSupply").val().trim();
        var rawSource = $("#dpSourceOfSupply").val().trim();
        var sourceOfSupply = rawSource === "NULL" ? null : rawSource;

        if (materialNumber && materialGroup && purchasingOrganization) {
            $('#dpPIR').prop('disabled', false);
            LoadPIR(1, 50, null, materialNumber, materialGroup, purchasingOrganization, sourceOfSupply);
        } else {
            $('#dpPIR').prop('disabled', true);
        }
        var serviceNumber = $("#dpServiceNumber").val();
        var plant = $("#dpPlantID").val();
        if (serviceNumber && purchasingOrganization) {
            LoadSCTenderCode(1, 50, null, serviceNumber, purchasingOrganization, plant, sourceOfSupply);
        } else {
            $('#dpSCTenderCode').prop('disabled', true);
        }
    });

    $("#dpPIR").select2({
        placeholder: 'Select an Option',
        minimumInputLength: 0,
        ajax: {
            url: function () {
                return "/EPR/GetPIRSelectOption?pageNumber=1&pageSize=50"
                    + "&materialNumber=" + encodeURIComponent($("#dpMaterialNumber").val() || "")
                    + "&materialGroup=" + encodeURIComponent($("#dpMaterialGroup").val() || "")
                    + "&purchasingOrganization=" + encodeURIComponent($("#dpPurchasingOrganization").val() || "")
                    + "&sourceOfSupply=" + encodeURIComponent($("#dpSourceOfSupply").val() || "");
            },
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return { search: params.term };
            },
            processResults: function (data) {
                var list = data.Data.ListSelectOption || [];
                let modifiedData = list.map(obj => ({
                    id: obj.id,
                    text: obj.text
                }));
                return { results: modifiedData };
            },
            cache: true
        }
    }).prop('disabled', true);

    $("#dpSCTenderCode").select2({
        placeholder: 'Select Tender Code',
        minimumInputLength: 0,
        ajax: {
            url: function () {
                return {
                    plant: $("#dpPlantID").val() || "",
                    serviceNumber: $("#dpServiceNumber").val() || "",
                    purchasingOrganization: $("#dpPurchasingOrganization").val() || "",
                    sourceOfSupply: $("#dpSourceOfSupply").val() || "",
                    search: params.term || ""
                };
            },
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return { search: params.term };
            },
            processResults: function (data) {
                var list = data.Data.ListSelectOption || [];
                let modifiedData = list.map(obj => ({
                    id: obj.id,
                    text: obj.text
                }));
                return { results: modifiedData };
            },
            cache: true
        }
    }).prop('disabled', true);
    //End 20260303

    //ajax serverside AddressPoint
    $("#dpAddressPoint").select2({
        minimumInputLength: 3,
        placeholder: 'Select an Option',
        ajax: {
            url: "/EPR/GetAddressPoint?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                return {
                    search: params.term, // search term
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                var data = data.Data.ListAddressPoint;
                let modifiedData = data.map(obj => {
                    // Removing leading zeros from id
                    const idWithoutZeros = parseInt(obj.ADDRNUMBER, 10).toString();
                    return {
                        ...obj,
                        id: `${obj.ADDRNUMBER}`,
                        text: `${idWithoutZeros} - ${obj.MC_NAME1}`, // Concatenating id and text
                        delivery_ap: `${obj.MC_NAME1} - ${obj.MC_CITY1} - ${obj.MC_STREET}`
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },

        templateSelection: function (container) {
            $(container.element).attr("data-delivery_ap", container.delivery_ap);
            return container.text;
        }
    }).on('select2:select', function (e) {
        // This event fires when an option is selected
        var dt = e.params.data;

        var selectedAP = dt.delivery_ap;
        $('#DeliveryAddressPoint').val(selectedAP);
    });
    //end

    // Tambahan Desfara
    const autoRTNMaterials = new Set([
        157, 166, 169, 170, 172, 173, 174, 183, 185, 188, 191, 193, 195, 196, 197, 198, 199, 200,
        201, 203, 204, 211, 214, 217, 218, 222, 223, 224, 226, 228, 229, 230, 233, 235, 237, 238,
        239, 243, 247, 249, 250, 251, 252, 253, 254, 256, 258, 259, 260, 261, 262, 263, 299,
        1473, 4136, 4418, 4883, 6065, 7424, 7917, 9576, 10838, 11141, 11244, 11798, 11799, 12000,
        14155, 17102, 17847, 19826, 20056, 20057, 22964, 22995, 25430, 25481, 25483, 25484,
        25485, 25486, 25488, 25489, 25494
    ]);

    function handleRTN(materialNumber) {
        if (autoRTNMaterials.has(materialNumber)) {
            $('#dpRTN')
                .val('AUTOPO1')
                .prop('disabled', true)
                .trigger('change.select2');
        } else {
            $('#dpRTN')
                .val('')
                .prop('disabled', false)
                .trigger('change.select2');
        }
    }
    // Tambahan Desfara end


    //ajax serverside MaterialNumber
    $("#dpMaterialNumber").select2({
        minimumInputLength: 3,
        placeholder: 'Select an Option',
        ajax: {
            url: "/EPR/GetMaterialNumberSelectOption?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                let plantId = $("#dpPlantID").val();
                return {
                    search: params.term, 
                    plant: plantId
                };
            },
            processResults: function (data) {
                var data = data.Data.ListMaterialNumber;
                console.log(data);
                let modifiedData = data.map(obj => {
                    const idWithoutZeros = parseInt(obj.MATNR, 10).toString();
                    return {
                        ...obj,
                        id: `${obj.MATNR}`,
                        text: `${idWithoutZeros} - ${obj.MAKTX}`, 
                        uom: `${obj.MSEHI}`,
                        descriptionformaterial: `${obj.MAKTX}`,
                        idmaterialgroupformaterial: `${obj.MATKL}`,
                        descmaterialgroupformaterial: `${obj.DESCRIPTION}`
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
        templateSelection: function (container) {
            $(container.element).attr("data-source", container.source);
            $(container.element).attr('data-uom', container.uom);
            $(container.element).attr('data-descriptionformaterial', container.descriptionformaterial);
            $(container.element).attr('data-idmaterialgroupformaterial', container.idmaterialgroupformaterial);
            $(container.element).attr('data-descmaterialgroupformaterial', container.descmaterialgroupformaterial);
            return container.text;
        }
    }).on('select2:select', function (e) {
        var dt = e.params.data;
        var selectedUOM = dt.uom;
        var selectedDescription = dt.descriptionformaterial;
        var selectedIdMaterialGroup = dt.idmaterialgroupformaterial;
        var selectedDescmaterialgroup = dt.descmaterialgroupformaterial;

        var normalizedMaterialNumber = parseInt(dt.id, 10); // Tambahan Desfara

        $('#DescriptionItem').val(selectedDescription);
        $('#ShortText').val(selectedDescription);

        $('#dpUOM').val(selectedUOM).trigger('change');

        $('#dpMaterialGroup').val(selectedIdMaterialGroup);
        if (selectedIdMaterialGroup || selectedDescmaterialgroup) {
            $('#dpMaterialGroupLabel').val(selectedIdMaterialGroup + " - " + selectedDescmaterialgroup);
        }
        if (dt != null) {
            $("#dpValuationClassLabel").val(dt.BKLAS + " - " + dt.BKBEZ);
            $("#dpValuationClass").val(dt.BKLAS);
        }

        handleRTN(normalizedMaterialNumber); // Tambahan Desfara
        //20260303
        var materialNumber = $("#dpMaterialNumber").val();
        var materialGroup = $("#dpMaterialGroup").val();
        var purchasingOrganization = $("#dpPurchasingOrganization").val();
        var sourceOfSupply = $("#dpSourceOfSupply").val().trim();
        if (materialNumber && materialGroup && purchasingOrganization) {
            $('#dpPIR').prop('disabled', false);
            LoadPIR(1, 50, null, materialNumber, materialGroup, purchasingOrganization, sourceOfSupply);
        } else {
            $('#dpPIR').prop('disabled', true);
        }
        //End 20260303

    })
    //end

    //ajax serverside ServiceNumber
    $("#dpServiceNumber").select2({
        minimumInputLength: 3,
        placeholder: 'Select an Option',
        ajax: {
            url: "/EPR/GetServiceNumberSelectOption?pageNumber=1&pageSize=50",
            dataType: 'json',
            delay: 1000,
            data: function (params) {
                let plantId = $("#dpPlantID").val();
                return {
                    search: params.term, 
                };
            },
            processResults: function (data) {
                var data = data.Data.ListServiceNumber;
                console.log(data);
                let modifiedData = data.map(obj => {
                    const idWithoutZeros = parseInt(obj.ASNUM, 10).toString();
                    return {
                        ...obj,
                        id: `${obj.ASNUM}`,
                        text: `${idWithoutZeros} - ${obj.ASKTX}`, 
                        description: `${obj.ASKTX}`,
                        idmaterialgroup: `${obj.MATKL}`,
                        descmaterialgroup: `${obj.DESCRIPTION}`,
                        descmaterialgroupformaterial: `${obj.DESCRIPTION}`
                    };
                });
                return {
                    results: modifiedData
                };
            },
            cache: true
        },
        templateSelection: function (container) {
            $(container.element).attr("data-description", container.description);
            $(container.element).attr('data-idmaterialgroup', container.idmaterialgroup);
            $(container.element).attr('data-descmaterialgroup', container.descmaterialgroup);
            return container.text;
        }
    }).on('select2:select', function (e) {
        var dt = e.params.data;
        var selectedDescription = dt.description;
        var selectedIdMaterialGroup = dt.idmaterialgroup;
        var selectedDescmaterialgroup = dt.descmaterialgroup;

        $('#DescriptionItem').val(selectedDescription);

        $('#dpMaterialGroup').val(selectedIdMaterialGroup);
        if (selectedIdMaterialGroup || selectedDescmaterialgroup) {
            $('#dpMaterialGroupLabel').val(selectedIdMaterialGroup + " - " + selectedDescmaterialgroup);
        }
        if (dt != null) {
            $("#dpValuationClassLabel").val(dt.BKLAS + " - " + dt.BKBEZ);
            $("#dpValuationClass").val(dt.BKLAS);
        }
        //Addel 20260303
        var serviceNumber = $("#dpServiceNumber").val();
        var purchasingOrganization = $("#dpPurchasingOrganization").val();
        var plant = $("#dpPlantID").val();
        var rawSource = $("#dpSourceOfSupply").val().trim();
        var sourceOfSupply = rawSource === "NULL" ? null : rawSource;

        if (serviceNumber && purchasingOrganization) {
            LoadSCTenderCode(1, 50, null, serviceNumber, purchasingOrganization, plant, sourceOfSupply);
        } else {
            $('#dpSCTenderCode').prop('disabled', true);
        }
        //End Addel 20260303
    })
    //end

    $("#dpItemCategory").on('change', function () {
        var selectedPrefix = $(this).val();
        $("#dpValuationClass").val("").trigger('change');
        LoadValuationClassForPrefix(selectedPrefix);
    });

    $('#dpValuationClass').on('change', function () {
        var selectedText = $(this).find('option:selected').val();
        //LoadGLAccountByValuation(1, 50, '', selectedText);
    });

    $("#btnAddLineItem").click(function () {
        let plantId = $("#dpPlantID").val();
        if (plantId != '') {
            $("#myModalPlace #saveItem").html('<i class="fa fa-save"></i> Save').show();
            $("#myModalPlace .btn-success").prop("disabled", false);
            $("#myModalPlace").modal('show');
        } else {
            Swal.fire('Error', 'Plant Id is required', 'error');
        }
        $('#TotalItemDist').val(0);
    })

    // This function will be triggered when the Save button is clicked
    $('#myModalPlace #saveItem').on('click', function(e) {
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
        $.LoadingOverlay("show");
        var row = $(this).closest('tr');
        var details = "";

        var valuation = '';
        var gl = '';
        // Use the .find() method to locate all hidden input elements within the current row
        var dt = {};
        var valuation = '';
        var gl = '';
        row.find('input:hidden').each(function () {
            var inputValue = $(this).val();
            if (inputValue) {
                var inputName = formatName($(this).attr('name').replace('[]', ''));
                //console.log(inputName);
                //details += inputValue + ",";
                if (inputName == "Account Assignment") {
                    dt.AccountAssigment = inputValue;
                }
                if (inputName == "Item Category") {
                    dt.ItemCategory = inputValue;
                }
                if (inputName == "Currency") {
                    dt.Currency = inputValue;
                }
                if (inputName == "Short Text") {
                    dt.ShortText = inputValue;
                }
                if (inputName == "Item Text") {
                    dt.ItemText = inputValue;
                }
                if (inputName == "description") {
                    dt.DescriptionItem = inputValue;
                }
                if (inputName == "Valuation Class") {
                    dt.ValuationClass = inputValue;
                    valuation = inputValue;
                }
                if (inputName == "Material Group") {
                    dt.MaterialGroup = inputValue;
                }
                if (inputName == "Delivery Date") {
                    if (inputValue.includes('/')) {
                        var date = inputValue.replaceAll("/", "-");
                    } else {
                        var tahun = inputValue.substring(0, 4);
                        var bln = inputValue.substring(4, 6);
                        var tgl = inputValue.substring(6, 8);
                        var date = tahun + "-" + bln + "-" + tgl;
                    }
                    dt.DeliveryDate = date;
                }
                if (inputName == "Gl Account") {
                    if (inputValue != 'null') {
                        gl = inputValue;
                        dt.GLAccount = inputValue;
                    }
                }
                if (inputName == "Cost Center") {
                    dt.CostCenter = inputValue;
                }
                if (inputName == "Purchasing Organization") {
                    dt.PurchasingOrganization = inputValue;
                }
                if (inputName == "Source Of Supply") {
                    dt.SourceOfSupply = inputValue;
                }
                if (inputName == "Address Point") {
                    dt.AddressPoint = inputValue;
                }
                if (inputName == "Unit Of Measure") {
                    dt.UOM = inputValue;
                }
                if (inputName == "Tracking Number") {
                    dt.RTN = inputValue;
                }
                if (inputName == "Order") {
                    dt.OrderIO = inputValue;
                }
                if (inputName == "Gross Price") {
                    dt.UnitPrice = inputValue;
                }
                if (inputName == "Quantity") {
                    dt.Quantity = inputValue;
                }
                if (inputName == "Material") {
                    if (inputValue != 'null') {
                        dt.MaterialNumber = inputValue;
                    }
                }
                if (inputName == "Wbs Element") {
                    dt.WBS = inputValue;
                }
                if (inputName == "Total Price") {
                }
                if (inputName == "Id") {
                    line = inputValue;
                    dt.Id = inputValue;
                }
                if (inputName == "Service No") {
                    if (inputValue != 'null') {
                        dt.ServiceNumber = inputValue;
                    }
                }
                if (inputName == "Description Item") {
                    dt.DescriptionItem = inputValue;
                }
                if (inputName == "Total Price") {
                    dt.TotalPrice = inputValue;
                }
                if (inputName == "Item Dist") {
                    dt.ItemDist = inputValue;
                }
            }
        });
        $('#dpAccountAssigment[name="AccountAssigment"]').val(dt.AccountAssigment).trigger('change');
        $('#dpItemCategory[name="ItemCategory"]').val(dt.ItemCategory).trigger('change');
        $('#dpPurchasingOrganization[name="PurchasingOrganization"]').val(dt.PurchasingOrganization).trigger('change');
        $('#ItemText[name="ItemText"]').val(dt.ItemText);
        $('#Currency[name="Currency"]').val(dt.Currency).trigger('change');
        $('#ShortText[name="ShortText"]').val(dt.ShortText);
        $('#dpMaterialGroup[name="MaterialGroup"]').val(dt.MaterialGroup);
        $('#DeliveryDate[name="DeliveryDate"]').val(dt.DeliveryDate);
        $('#dpRTN[name="RTN"]').val(dt.RTN).trigger('change');
        //$('#dpOrderIO[name="OrderIO"]').val(dt.OrderIO);
        $('#UnitPrice[name="UnitPrice"]').val(dt.UnitPrice);
        $('#Quantity[name="Quantity"]').val(dt.Quantity);
        //$('#dpWBS').val(dt.WBS);
        $('#TotalPrice[name="TotalPrice"]').val(dt.TotalPrice);
        $('#id[name="id"]').val(dt.Id);
        $('#index[name="index"]').val(dt.Index);
        LoadValuationClass().then(function () {
            if (dt.GLAccount != '' && dt.ValuationClass != '') {
                LoadGLAccountByValuation(1, 50, dt.GLAccount, dt.ValuationClass).then(function () {
                    //20260303
                    var sourceOfSupplySearch = (dt.SourceOfSupply === "NULL" || dt.SourceOfSupply == null || (dt.SourceOfSupply && dt.SourceOfSupply.trim() === "")) ? null : dt.SourceOfSupply;
                    LoadSourceOfSupply(1, 50, sourceOfSupplySearch).then(function () {
                        LoadAddressPoint(1, 50, dt.AddressPoint).then(function () {
                            if (dt.ItemCategory === "0") {
                                let plantId = $("#dpPlantID").val();
                                LoadMaterialNumber(1, 50, dt.MaterialNumber, plantId).then(function () {
                                    if (dt.MaterialNumber) {
                                        var matNumDisplay = parseInt(dt.MaterialNumber, 10).toString();
                                        var $newOption = $("<option selected='selected'></option>")
                                            .val(dt.MaterialNumber)
                                            .text(matNumDisplay + " - " + dt.ShortText);
                                        $("#dpMaterialNumber").append($newOption).trigger('change.select2');
                                        $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(dt.MaterialGroup + " - " + dt.MaterialGroup);
                                        $('#dpMaterialGroup[name="MaterialGroup"]').val(dt.MaterialGroup);
                                    }
                                    LoadPIR(1, 50, dt.PIR, dt.MaterialNumber, dt.MaterialGroup, dt.PurchasingOrganization, dt.SourceOfSupply).then(function () {
                                        if (dt.PIR) {
                                            if ($("#dpPIR option[value='" + dt.PIR + "']").length === 0) {
                                                $("#dpPIR").append($("<option>", { value: dt.PIR, text: dt.PIR }));
                                            }
                                            $("#dpPIR").val(dt.PIR).trigger("change");
                                        }
                                        //End 20260303

                                        if (ListValuationClass.length > 0) {
                                            var vc = findObjectByKey(ListValuationClass, 'BKLAS', valuation);
                                            if (vc != undefined) {
                                                $("#dpValuationClassLabel").val(vc.BKLAS + " - " + vc.BKBEZ);
                                                $("#dpValuationClass").val(vc.BKLAS);
                                            } else {
                                                $("#dpValuationClassLabel").val(valuation);
                                                $("#dpValuationClass").val(valuation);
                                            }
                                        }

                                        if (ListMaterialNumber.length > 0) {
                                            var $newOption = $("<option selected='selected'></option>").val(ListMaterialNumber[0].MATNR).text(parseInt(ListMaterialNumber[0].MATNR, 10).toString() + " - " + ListMaterialNumber[0].MAKTX)
                                            $("#dpMaterialNumber").append($newOption).trigger('change');
                                            $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(ListMaterialNumber[0].MATKL + " - " + ListMaterialNumber[0].DESCRIPTION);
                                        }

                                        if (dt.DescriptionItem != null) {
                                            $('#DescriptionItem[name="DescriptionItem"]').val(dt.DescriptionItem);
                                        }

                                        //20260303
                                        if (dt.SourceOfSupply === "NULL") {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val("NULL")
                                                .text("TIDAK MEMILIH VENDOR");
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        } else if (dt.SourceOfSupply != null && ListSourceOfSupply.length > 0) {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val(ListSourceOfSupply[0].LIFNR)
                                                .text(parseInt(ListSourceOfSupply[0].LIFNR, 10).toString() + " - " + ListSourceOfSupply[0].NAME1);
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        }
                                        //End 20260303

                                        if (dt.AddressPoint != null && ListAddressPoint.length > 0) {
                                            var $dpAddressPoint = $("<option selected='selected'></option>").val(ListAddressPoint[0].ADDRNUMBER).text(parseInt(ListAddressPoint[0].ADDRNUMBER, 10).toString() + " - " + ListAddressPoint[0].MC_NAME1)
                                            $("#dpAddressPoint").append($dpAddressPoint).trigger('change');
                                            var selectedAP = `${ListAddressPoint[0].MC_NAME1} - ${ListAddressPoint[0].MC_CITY1} - ${ListAddressPoint[0].MC_STREET}`
                                            $('#DeliveryAddressPoint').val(selectedAP);
                                        }


                                        $('#dpUOM[name="UOM"]').val(dt.UOM).trigger('change');
                                        $("#myModalPlace #saveItem").attr('id', 'updateItem');
                                        $("#myModalPlace #updateItem").html('<i class="fa fa-save"></i> Save').hide();
                                        $("#myModalPlace .btn-success").prop("disabled", true);
                                        $('#myModalPlace select').prop('disabled', true);
                                        $('#myModalPlace input').prop('disabled', true);
                                        $('#myModalPlace').modal('show');
                                        $.LoadingOverlay("hide");
                                    });
                                });
                            } else if (dt.ItemCategory === "D") {
                                LoadServiceNumber(1, 50, dt.ServiceNumber).then(function () {
                                    //20260304
                                    let plantId = $("#dpPlantID").val();
                                    LoadSCTenderCode(1, 50, dt.SCTenderCode, dt.ServiceNumber, dt.PurchasingOrganization, plantId, dt.SourceOfSupply).then(function () {
                                        if (dt.SCTenderCode) {
                                            if ($("#dpSCTenderCode option[value='" + dt.SCTenderCode + "']").length === 0) {
                                                var option = new Option(dt.SCTenderCode, dt.SCTenderCode, true, true);
                                                $('#dpSCTenderCode').append(option);
                                            }
                                            $('#dpSCTenderCode').val(dt.SCTenderCode).trigger('change');
                                        }
                                        //End 20260304
                                        if (ListValuationClass.length > 0) {
                                            var vc = findObjectByKey(ListValuationClass, 'BKLAS', valuation);
                                            if (vc != undefined) {
                                                $("#dpValuationClassLabel").val(vc.BKLAS + " - " + vc.BKBEZ);
                                                $("#dpValuationClass").val(vc.BKLAS);
                                            } else {
                                                $("#dpValuationClassLabel").val(valuation);
                                                $("#dpValuationClass").val(valuation);
                                            }
                                        }

                                        if (ListServiceNumber.length > 0) {
                                            var $dpServiceNumber = $("<option selected='selected'></option>").val(ListServiceNumber[0].ASNUM).text(parseInt(ListServiceNumber[0].ASNUM, 10).toString() + " - " + ListServiceNumber[0].ASKTX)
                                            $("#dpServiceNumber").append($dpServiceNumber).trigger('change');
                                            $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(ListServiceNumber[0].MATKL + " - " + ListServiceNumber[0].DESCRIPTION);
                                        }

                                        if (dt.DescriptionItem != null) {
                                            $('#DescriptionItem[name="DescriptionItem"]').val(dt.DescriptionItem);
                                        }

                                        //20260303
                                        if (dt.SourceOfSupply === "NULL") {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val("NULL")
                                                .text("TIDAK MEMILIH VENDOR");
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        } else if (dt.SourceOfSupply != null && ListSourceOfSupply.length > 0) {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val(ListSourceOfSupply[0].LIFNR)
                                                .text(parseInt(ListSourceOfSupply[0].LIFNR, 10).toString() + " - " + ListSourceOfSupply[0].NAME1);
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        }
                                        //End 20260303

                                        if (dt.AddressPoint != null && ListAddressPoint.length > 0) {
                                            var $dpAddressPoint = $("<option selected='selected'></option>").val(ListAddressPoint[0].ADDRNUMBER).text(parseInt(ListAddressPoint[0].ADDRNUMBER, 10).toString() + " - " + ListAddressPoint[0].MC_NAME1)
                                            $("#dpAddressPoint").append($dpAddressPoint).trigger('change');
                                            var selectedAP = `${ListAddressPoint[0].MC_NAME1} - ${ListAddressPoint[0].MC_CITY1} - ${ListAddressPoint[0].MC_STREET}`
                                            $('#DeliveryAddressPoint').val(selectedAP);
                                        }

                                        $('#dpUOM[name="UOM"]').val(dt.UOM).trigger('change');
                                        $("#myModalPlace #saveItem").attr('id', 'updateItem');
                                        $("#myModalPlace #updateItem").html('<i class="fa fa-save"></i> Save').hide();
                                        $("#myModalPlace .btn-success").prop("disabled", true);
                                        $('#myModalPlace select').prop('disabled', true);
                                        $('#myModalPlace input').prop('disabled', true);
                                        $('#myModalPlace').modal('show');
                                        $.LoadingOverlay("hide");
                                    });
                                });
                            }
                        })
                    })
                });
            }
        });

        ItemDist = JSON.parse(dt.ItemDist);
        $('#tableItemDist tbody').empty();
        $("#saveItemDist").hide();
        $('#TotalItemDist').val(0);
        $.each(ItemDist, function (key, val) {

            var newRow = '<tr class="itemRowDist_' + val.line + ' itemRowDistDataSAP">' +
                '<td>' + (val.line + 1) + '</td>' +
                `<td style="text-align: center; width: 130px; "></td>` +
                '<td>' + val.costCenter + '</td>' +
                '<td>' + val.glAccount + '</td>' +
                '<td>' + (val.wbs ?? "") + '</td>' +
                '<td>' + (val.orderIO ?? "") + '</td>' +
                '<td>' + val.quantityDiv + '</td>';

            newRow += `<input type="hidden" name="idDist[]" value="${val.id}">`;
            newRow += `<input type="hidden" name="lineDist[]" value="${val.line}">`;
            newRow += `<input type="hidden" name="costCenterDist[]" value="${val.costCenter}">`;
            newRow += `<input type="hidden" name="glAccountDist[]" value="${val.glAccount}">`;
            newRow += `<input type="hidden" name="orderIODist[]" value="${val.orderIO}">`;
            newRow += `<input type="hidden" name="wbsDist[]" value="${val.wbs}">`;
            newRow += `<input type="hidden" name="quantityDivDist[]" value="${val.quantityDiv}">`;

            newRow += `</tr>`;

            $('#tableItemDist tbody').append(newRow);

            var totalLineInput = document.getElementById("TotalItemDist");
            var currentValue = parseInt(totalLineInput.value) || 0;
            currentValue = currentValue + 1;
            totalLineInput.value = currentValue;

            var noRecordsRow = document.querySelector('tr#noRecordsItemDist');
            if (currentValue > 0 && noRecordsRow) {
                noRecordsRow.remove();
            }
        })
    });

    $(document).on('click', '.edit', function () {
        $.LoadingOverlay("show");
        var row = $(this).closest('tr');
        var details = "";
        var line = 0;

        var valuation = '';
        var gl = '';
        // Use the .find() method to locate all hidden input elements within the current row
        var dt = {};
        var valuation = '';
        var gl = '';
        row.find('input:hidden').each(function () {
            var inputValue = $(this).val();
            if (inputValue) {
                var inputName = formatName($(this).attr('name').replace('[]', ''));
                //console.log(inputName);
                //details += inputValue + ",";
                if (inputName == "Account Assignment") {
                    dt.AccountAssigment = inputValue;
                }
                if (inputName == "Item Category") {
                    dt.ItemCategory = inputValue;
                }
                if (inputName == "Currency") {
                    dt.Currency = inputValue;
                }
                if (inputName == "Short Text") {
                    dt.ShortText = inputValue;
                }
                if (inputName == "Item Text") {
                    dt.ItemText = inputValue;
                }
                if (inputName == "description") {
                    dt.DescriptionItem = inputValue;
                }
                if (inputName == "Valuation Class") {
                    dt.ValuationClass = inputValue;
                    valuation = inputValue;
                }
                if (inputName == "Material Group") {
                    dt.MaterialGroup = inputValue;
                }
                if (inputName == "Delivery Date") {
                    if (inputValue.includes('/')) {
                        var date = inputValue.replaceAll("/", "-");
                    } else {
                        var tahun = inputValue.substring(0, 4);
                        var bln = inputValue.substring(4, 6);
                        var tgl = inputValue.substring(6, 8);
                        var date = tahun + "-" + bln + "-" + tgl;
                    }
                    dt.DeliveryDate = date;
                }
                if (inputName == "Gl Account") {
                    if (inputValue != 'null') {
                        gl = inputValue;
                        dt.GLAccount = inputValue;
                    }
                }
                if (inputName == "Cost Center") {
                    dt.CostCenter = inputValue;
                }
                if (inputName == "Purchasing Organization") {
                    dt.PurchasingOrganization = inputValue;
                }
                if (inputName == "Source Of Supply") {
                    dt.SourceOfSupply = inputValue;
                }
                if (inputName == "Address Point") {
                    dt.AddressPoint = inputValue;
                }
                if (inputName == "Unit Of Measure") {
                    dt.UOM = inputValue;
                }
                if (inputName == "Tracking Number") {
                    dt.RTN = inputValue;
                }
                if (inputName == "Order") {
                    dt.OrderIO = inputValue;
                }
                if (inputName == "Gross Price") {
                    dt.UnitPrice = inputValue;
                }
                if (inputName == "Quantity") {
                    dt.Quantity = inputValue;
                }
                if (inputName == "Material") {
                    if (inputValue != 'null') {
                        dt.MaterialNumber = inputValue;
                    }
                }
                if (inputName == "Wbs Element") {
                    dt.WBS = inputValue;
                }
                if (inputName == "Total Price") {
                }
                if (inputName == "Id") {
                    line = inputValue;
                    dt.Id = inputValue;
                }
                if (inputName == "Service No") {
                    if (inputValue != 'null') {
                        dt.ServiceNumber = inputValue;
                    }
                }
                if (inputName == "Description Item") {
                    dt.DescriptionItem = inputValue;
                }
                if (inputName == "Total Price") {
                    dt.TotalPrice = inputValue;
                }
            }
        });
        $('#dpAccountAssigment[name="AccountAssigment"]').val(dt.AccountAssigment).trigger('change');
        $('#dpItemCategory[name="ItemCategory"]').val(dt.ItemCategory).trigger('change');
        $('#dpPurchasingOrganization[name="PurchasingOrganization"]').val(dt.PurchasingOrganization).trigger('change');
        $('#ItemText[name="ItemText"]').val(dt.ItemText);
        $('#Currency[name="Currency"]').val(dt.Currency).trigger('change');
        $('#ShortText[name="ShortText"]').val(dt.ShortText);
        $('#dpMaterialGroup[name="MaterialGroup"]').val(dt.MaterialGroup);
        $('#DeliveryDate[name="DeliveryDate"]').val(dt.DeliveryDate);
        $('#dpRTN[name="RTN"]').val(dt.RTN).trigger('change');
        $('#dpOrderIO[name="OrderIO"]').val(dt.OrderIO);
        $('#UnitPrice[name="UnitPrice"]').val(dt.UnitPrice);
        $('#Quantity[name="Quantity"]').val(dt.Quantity);
        $('#dpWBS').val(dt.WBS);
        $('#TotalPrice[name="TotalPrice"]').val(dt.TotalPrice);
        $('#id[name="id"]').val(dt.Id);
        $('#index[name="index"]').val(dt.Index);
        LoadValuationClass().then(function () {
            if (dt.GLAccount != '' && dt.ValuationClass != '') {
                LoadGLAccountByValuation(1, 50, dt.GLAccount, dt.ValuationClass).then(function () {
                    //20260303
                    var sourceOfSupplySearch = (dt.SourceOfSupply === "NULL" || dt.SourceOfSupply == null || (dt.SourceOfSupply && dt.SourceOfSupply.trim() === "")) ? null : dt.SourceOfSupply;
                    LoadSourceOfSupply(1, 50, sourceOfSupplySearch).then(function () {
                        LoadAddressPoint(1, 50, dt.AddressPoint).then(function () {
                            if (dt.ItemCategory === "0") {
                                let plantId = $("#dpPlantID").val();
                                LoadMaterialNumber(1, 50, dt.MaterialNumber, plantId).then(function () {
                                    if (dt.MaterialNumber) {
                                        var matNumDisplay = parseInt(dt.MaterialNumber, 10).toString();
                                        var $newOption = $("<option selected='selected'></option>")
                                            .val(dt.MaterialNumber)
                                            .text(matNumDisplay + " - " + dt.ShortText);
                                        $("#dpMaterialNumber").append($newOption).trigger('change.select2');
                                        $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(dt.MaterialGroup + " - " + dt.MaterialGroup);
                                        $('#dpMaterialGroup[name="MaterialGroup"]').val(dt.MaterialGroup);
                                    }
                                    LoadPIR(1, 50, dt.PIR, dt.MaterialNumber, dt.MaterialGroup, dt.PurchasingOrganization, dt.SourceOfSupply).then(function () {
                                        if (dt.PIR) {
                                            if ($("#dpPIR option[value='" + dt.PIR + "']").length === 0) {
                                                $("#dpPIR").append($("<option>", { value: dt.PIR, text: dt.PIR }));
                                            }
                                            $("#dpPIR").val(dt.PIR).trigger("change");
                                        }
                                        //End 20260303

                                        if (ListValuationClass.length > 0) {
                                            var vc = findObjectByKey(ListValuationClass, 'BKLAS', valuation);
                                            if (vc != undefined) {
                                                $("#dpValuationClassLabel").val(vc.BKLAS + " - " + vc.BKBEZ);
                                                $("#dpValuationClass").val(vc.BKLAS);
                                            } else {
                                                $("#dpValuationClassLabel").val(valuation);
                                                $("#dpValuationClass").val(valuation);
                                            }
                                        }

                                        if (ListMaterialNumber.length > 0) {
                                            var $newOption = $("<option selected='selected'></option>").val(ListMaterialNumber[0].MATNR).text(parseInt(ListMaterialNumber[0].MATNR, 10).toString() + " - " + ListMaterialNumber[0].MAKTX)
                                            $("#dpMaterialNumber").append($newOption).trigger('change');
                                            $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(ListMaterialNumber[0].MATKL + " - " + ListMaterialNumber[0].DESCRIPTION);
                                        }

                                        if (dt.DescriptionItem != null) {
                                            $('#DescriptionItem[name="DescriptionItem"]').val(dt.DescriptionItem);
                                        }

                                        //20260303
                                        if (dt.SourceOfSupply === "NULL") {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val("NULL")
                                                .text("TIDAK MEMILIH VENDOR");
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        } else if (dt.SourceOfSupply != null && ListSourceOfSupply.length > 0) {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val(ListSourceOfSupply[0].LIFNR)
                                                .text(parseInt(ListSourceOfSupply[0].LIFNR, 10).toString() + " - " + ListSourceOfSupply[0].NAME1);
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        }
                                        //End 20260303

                                        if (dt.AddressPoint != null && ListAddressPoint.length > 0) {
                                            var $dpAddressPoint = $("<option selected='selected'></option>").val(ListAddressPoint[0].ADDRNUMBER).text(parseInt(ListAddressPoint[0].ADDRNUMBER, 10).toString() + " - " + ListAddressPoint[0].MC_NAME1)
                                            $("#dpAddressPoint").append($dpAddressPoint).trigger('change');
                                            var selectedAP = `${ListAddressPoint[0].MC_NAME1} - ${ListAddressPoint[0].MC_CITY1} - ${ListAddressPoint[0].MC_STREET}`
                                            $('#DeliveryAddressPoint').val(selectedAP);
                                        }

                                        $('#dpUOM[name="UOM"]').val(dt.UOM).trigger('change');
                                        $("#myModalPlace #saveItem").attr('id', 'updateItem');
                                        $("#myModalPlace #updateItem").html('<i class="fa fa-save"></i> Save').show();
                                        $('#myModalPlace').modal('show');
                                        $.LoadingOverlay("hide");
                                    });
                                });
                            } else if (dt.ItemCategory === "D") {
                                LoadServiceNumber(1, 50, dt.ServiceNumber).then(function () {
                                    //20260304
                                    let plantId = $("#dpPlantID").val();
                                    LoadSCTenderCode(1, 50, dt.SCTenderCode, dt.ServiceNumber, dt.PurchasingOrganization, plantId, dt.SourceOfSupply).then(function () {
                                        if (dt.SCTenderCode) {
                                            if ($("#dpSCTenderCode option[value='" + dt.SCTenderCode + "']").length === 0) {
                                                var option = new Option(dt.SCTenderCode, dt.SCTenderCode, true, true);
                                                $('#dpSCTenderCode').append(option);
                                            }
                                            $('#dpSCTenderCode').val(dt.SCTenderCode).trigger('change');
                                        }
                                        //End 20260304

                                        if (ListValuationClass.length > 0) {
                                            var vc = findObjectByKey(ListValuationClass, 'BKLAS', valuation);
                                            if (vc != undefined) {
                                                $("#dpValuationClassLabel").val(vc.BKLAS + " - " + vc.BKBEZ);
                                                $("#dpValuationClass").val(vc.BKLAS);
                                            } else {
                                                $("#dpValuationClassLabel").val(valuation);
                                                $("#dpValuationClass").val(valuation);
                                            }
                                        }

                                        if (ListServiceNumber.length > 0) {
                                            var $dpServiceNumber = $("<option selected='selected'></option>").val(ListServiceNumber[0].ASNUM).text(parseInt(ListServiceNumber[0].ASNUM, 10).toString() + " - " + ListServiceNumber[0].ASKTX)
                                            $("#dpServiceNumber").append($dpServiceNumber).trigger('change');
                                            $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(ListServiceNumber[0].MATKL + " - " + ListServiceNumber[0].DESCRIPTION);
                                        }

                                        if (dt.DescriptionItem != null) {
                                            $('#DescriptionItem[name="DescriptionItem"]').val(dt.DescriptionItem);
                                        }

                                        //20260303
                                        if (dt.SourceOfSupply === "NULL") {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val("NULL")
                                                .text("TIDAK MEMILIH VENDOR");
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        } else if (dt.SourceOfSupply != null && ListSourceOfSupply.length > 0) {
                                            var $dpSourceOfSupply = $("<option selected='selected'></option>")
                                                .val(ListSourceOfSupply[0].LIFNR)
                                                .text(parseInt(ListSourceOfSupply[0].LIFNR, 10).toString() + " - " + ListSourceOfSupply[0].NAME1);
                                            $("#dpSourceOfSupply").append($dpSourceOfSupply).trigger('change.select2');
                                        }
                                        //End 20260303

                                        if (dt.AddressPoint != null && ListAddressPoint.length > 0) {
                                            var $dpAddressPoint = $("<option selected='selected'></option>").val(ListAddressPoint[0].ADDRNUMBER).text(parseInt(ListAddressPoint[0].ADDRNUMBER, 10).toString() + " - " + ListAddressPoint[0].MC_NAME1)
                                            $("#dpAddressPoint").append($dpAddressPoint).trigger('change');
                                            var selectedAP = `${ListAddressPoint[0].MC_NAME1} - ${ListAddressPoint[0].MC_CITY1} - ${ListAddressPoint[0].MC_STREET}`
                                            $('#DeliveryAddressPoint').val(selectedAP);
                                        }

                                        $("#myModalPlace #saveItem").attr('id', 'updateItem');
                                        $("#myModalPlace #updateItem").html('<i class="fa fa-save"></i> Save').show();
                                        $('#myModalPlace').modal('show');
                                        $.LoadingOverlay("hide");
                                    });
                                });
                            }
                        })
                    })
                });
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
        var itemText = $('#ShortText').val();
        var fixedVendor = "";
        var wbsElement = $('#dpWBS').val();
        var descriptionItem = $('#DescriptionItem').val();
        var deleteIndicator = "";
        var addressPoint = $('#dpAddressPoint').val();

        // addtional
        var quantityService = $('#QuantityService').val();
    
        return {
            id: id,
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
            totalPrice: totalPrice,
            addressPoint: addressPoint
        };
    }

    var lineAdded = false;
    function addRowToTable(modalData) {
        // Extracting values from the modal

        //if (lineAdded) {
        //    Swal.fire({
        //        icon: 'error',
        //        title: 'Oops...',
        //        text: 'Please delete the existing line before adding a new one!'
        //    });
        //    return;
        //}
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
        newRow += `<input type="hidden" name="description[]" value="${modalData.description}">`;
        newRow += `<input type="hidden" name="addressPoint[]" value="${modalData.addressPoint}">`;
        
        // additional
        newRow += `<input type="hidden" name="quantityService[]" value="${modalData.quantityService}">`;
        newRow += `</tr>`;
        $('#tableUser tbody').append(newRow);

        lineAdded = true;

        $('#tableUser tbody').on('click', '.remove', function() {
            var rowToDelete = $(this).closest('tr');
    
            Swal.fire({
                title: 'Are you sure reject this Purchase Request?',
                text: "You won't be able to revert this!",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#f56954',
                cancelButtonColor: '#d33',
                confirmButtonText: 'Yes!'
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
        newRow += `<input type="hidden" name="description[]" value="${modalData.description}">`;
        newRow += `<input type="hidden" name="addressPoint[]" value="${modalData.addressPoint}">`;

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
        $('#dpOrderIO[name="OrderIO"]').val("");
        $('#dpWBS[name="WBS"]').val("");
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

    $('#dpPlantID').change(function() {
        var selectedStras = $(this).find('option:selected').data('stras');
        $('#DeliveryAddress').val(selectedStras);
    });

    $('#dpPRType').on('change', function() {
        var selectedValue = $(this).val();

        if (selectedValue === 'ZRO1') {
            $('#CustomerDataActivity').val('Standard');
        } else {
            $('#CustomerDataActivity').val('');
        }
    });

    $('#dpServiceNumber').change(function () {
        let dt = ListServiceNumber.find(item => parseInt(item.ASNUM.replace('!', ''), 10) == $(this).val());
        var selectedDescription = $(this).find('option:selected').data('description');
        $('#DescriptionItem').val(selectedDescription);

        var selectedIdMaterialGroup = $(this).find('option:selected').data('idmaterialgroup');
        var selectedDescmaterialgroup = $(this).find('option:selected').data('descmaterialgroup');
        $('#dpMaterialGroup').val(selectedIdMaterialGroup);
        if (selectedIdMaterialGroup || selectedDescmaterialgroup) {
            $('#dpMaterialGroupLabel').val(selectedIdMaterialGroup + " - " + selectedDescmaterialgroup);
        }
        if (dt != null) {
            $("#dpValuationClassLabel").val(dt.BKLAS + " - " + dt.BKBEZ);
            $("#dpValuationClass").val(dt.BKLAS);
        }
    });

    $('#dpMaterialNumber').change(function () {
        let dt = ListMaterialNumber.find(item => parseInt(item.MATNR.replace('!', ''), 10) == $(this).val());
        var selectedDescription = $(this).find('option:selected').data('descriptionformaterial');
        $('#DescriptionItem').val(selectedDescription);
        $('#ShortText').val(selectedDescription);

        var selectedUOM = $(this).find('option:selected').data('uom');
        $('#dpUOM').val(selectedUOM).trigger('change');

        var selectedIdMaterialGroup = $(this).find('option:selected').data('idmaterialgroupformaterial');
        var selectedDescmaterialgroup = $(this).find('option:selected').data('descmaterialgroupformaterial');
        $('#dpMaterialGroup').val(selectedIdMaterialGroup);
        if (selectedIdMaterialGroup || selectedDescmaterialgroup) {
            $('#dpMaterialGroupLabel').val(selectedIdMaterialGroup + " - " + selectedDescmaterialgroup);
        }
        if (dt != null) {
            $("#dpValuationClassLabel").val(dt.BKLAS + " - " + dt.BKBEZ);
            $("#dpValuationClass").val(dt.BKLAS);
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

    $('#dpAddressPoint').change(function () {
        var selectedAP = $(this).find('option:selected').data('delivery_ap');
        $('#DeliveryAddressPoint').val(selectedAP);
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
            $('#activityUnitFormGroup').show();
        } else {
            $('#ActivityUnit').val('');
            $('#serviceFormGroup').hide();
            $('#materialFormGroup').show();
            $('#ShortText').hide();
            $('#shortTextFormGroup').hide();
            $('#QuantityService').val('');
            $('#quantityServiceFormGroup').hide();
            $('#activityUnitFormGroup').hide();
        }
    });

    $('#btnSubmit').on('click', function(e) {
        e.preventDefault();

        let isMaterialFilled = false;
        $("input[name='material[]']").each(function() {
            if ($(this).val()) {
                isMaterialFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        let isServiceNoFilled = false;
        $("input[name='serviceNo[]']").each(function() {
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
            return; // Exit the function
        }

        let isEmptyCostCenterRequired = false;
        $("input[name='costCenter[]']").each(function() {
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
            return;
        }

        let isEmptyGlAccountRequired = false;
        $("input[name='glAccount[]']").each(function() {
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
            return;
        }

        let isEmptyGrossPriceRequired = false;
        $("input[name='grossPrice[]']").each(function() {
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
            return;
        }

        let isEmptyQuantityRequired = false;
        $("input[name='quantity[]']").each(function() {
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
            return;
        }

        let isEmptyTrackingNumberRequired = false;
        $("input[name='trackingNumber[]']").each(function() {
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
            return;
        }

        let isEmptyRequestByRequired = false;
        $("input[name='requestBy[]']").each(function() {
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
            return;
        }

        let isEmptyPlantRequired = false;
        $("input[name='plant[]']").each(function() {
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
            return;
        }

        let isEmptyMaterialGroupRequired = false;
        $("input[name='materialGroup[]']").each(function() {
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
            return;
        }

        let isEmptyDeliveryDateRequired = false;
        $("input[name='deliveryDate[]']").each(function() {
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
            return;
        }

        let isEmptyShortTextRequired = false;
        $("input[name='shortText[]']").each(function() {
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
            return;
        }

        let isEmptyItemCategoryRequired = false;
        $("input[name='itemCategory[]']").each(function() {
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
            return;
        }

        let isEmptyAccountAssignmentRequired = false;
        $("input[name='accountAssignment[]']").each(function() {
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

        $(".itemRowDataSAP").each(function() {
            let item = {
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
            items: itemsArray
        };

        // let formData = $('#formpr').serialize();

        let combinedData = {
            // formData: formData,
            objectData: ObjectData
        };

        let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
        $.ajax({
            async: false,
            url: '/EPR/CreatePR',
            type: 'POST',
            data: JSON.stringify(combinedData),
            accepts: "application/json",
            contentType: "application/json",
            success: function(response) {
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
            error: function(error) {
                console.log(error);
                alert("There was an error while sending the request.");
            }
        });
    });
    
    $('#btnSave').on('click', function(e) {
        e.preventDefault();

        let isMaterialFilled = false;
        $("input[name='material[]']").each(function() {
            if ($(this).val()) {
                isMaterialFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        let isServiceNoFilled = false;
        $("input[name='serviceNo[]']").each(function() {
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
            return; // Exit the function
        }

        let isEmptyCostCenterRequired = false;
        $("input[name='costCenter[]']").each(function() {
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
            return;
        }

        let isEmptyGlAccountRequired = false;
        $("input[name='glAccount[]']").each(function() {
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
            return;
        }

        let isEmptyGrossPriceRequired = false;
        $("input[name='grossPrice[]']").each(function() {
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
            return;
        }

        let isEmptyQuantityRequired = false;
        $("input[name='quantity[]']").each(function() {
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
            return;
        }

        let isEmptyTrackingNumberRequired = false;
        $("input[name='trackingNumber[]']").each(function() {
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
            return;
        }

        let isEmptyRequestByRequired = false;
        $("input[name='requestBy[]']").each(function() {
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
            return;
        }

        let isEmptyPlantRequired = false;
        $("input[name='plant[]']").each(function() {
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
            return;
        }

        let isEmptyMaterialGroupRequired = false;
        $("input[name='materialGroup[]']").each(function() {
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
            return;
        }

        let isEmptyDeliveryDateRequired = false;
        $("input[name='deliveryDate[]']").each(function() {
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
            return;
        }

        let isEmptyShortTextRequired = false;
        $("input[name='shortText[]']").each(function() {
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
            return;
        }

        let isEmptyItemCategoryRequired = false;
        $("input[name='itemCategory[]']").each(function() {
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
            return;
        }

        let isEmptyAccountAssignmentRequired = false;
        $("input[name='accountAssignment[]']").each(function() {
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

        $(".itemRowDataSAP").each(function() {
            let item = {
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
            items: itemsArray
        };

        // let formData = $('#formpr').serialize();

        let combinedData = {
            // formData: formData,
            objectData: ObjectData
        };

        let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
        $.ajax({
            async: false,
            url: '/EPR/SaveAsDraftPR',
            type: 'POST',
            data: JSON.stringify(combinedData),
            accepts: "application/json",
            contentType: "application/json",
            success: function(response) {
                if (response.Code==200) {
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
                    Swal.fire('Error', message, 'error');
                }
            },
            error: function(error) {
                console.log(error);
                alert("There was an error while sending the request.");
            }
        });
    });

    $('#btnReject').on('click', function(e) {
        e.preventDefault();
    
        Swal.fire({
            title: 'Are you sure?',
            text: "Do you want to reject this request?",
            icon: 'warning',
            input: 'textarea',
            inputPlaceholder: 'Reject Note',
            showCancelButton: true,
            confirmButtonText: 'Yes',
            confirmButtonColor: '#f56954',
            cancelButtonText: 'No',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                let prNumber = $("#RequestNumber").val();
                let ObjectData = {
                    prNumber: prNumber,
                    rejectNote: result.value
                };
    
                let combinedData = {
                    objectData: ObjectData
                };
    
                let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
                let typeApprove = $('#typeApprove').data('type-approve');

                if(typeApprove == 'Waiting For Deletion') {
                    $.ajax({
                        async: false,
                        url: '/EPR/RejectDeletePR',
                        type: 'POST',
                        data: JSON.stringify(combinedData),
                        accepts: "application/json",
                        contentType: "application/json",
                        success: function(response) {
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
                                console.log(response);
                                let message = (response.DataAPI && response.DataAPI.messageText) ? response.DataAPI.messageText : "An error occurred!";
                                Swal.fire('Error', message, 'error');
                            }
                        },
                        error: function(error) {
                            console.log(error);
                            alert("There was an error while sending the request.");
                        }
                    });
                } else {
                    $.ajax({
                        async: false,
                        url: '/EPR/RejectPR',
                        type: 'POST',
                        data: JSON.stringify(combinedData),
                        accepts: "application/json",
                        contentType: "application/json",
                        success: function(response) {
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
                                console.log(response);
                                let message = (response.DataAPI && response.DataAPI.messageText) ? response.DataAPI.messageText : "An error occurred!";
                                Swal.fire('Error', message, 'error');
                            }
                        },
                        error: function(error) {
                            console.log(error);
                            alert("There was an error while sending the request.");
                        }
                    });
                }                

            }
        });
    });

    $('#btnApprove').on('click', function(e) {
    $("#btnUpdateSubmit").prop('disabled', true);
        e.preventDefault();
    
        // Add the SweetAlert confirmation
        Swal.fire({
            title: 'Do you want to approve this request?',
            text: "",
            icon: 'question', // Use 'question' for a neutral tone
            showCancelButton: true,
            confirmButtonText: 'Yes',
            confirmButtonColor: '#00a65a',
            cancelButtonText: 'No',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                let prNumber = $("#RequestNumber").val();
                let ObjectData = {
                    prNumber: prNumber
                };
    
                let combinedData = {
                    objectData: ObjectData
                };
    
                let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
                let typeApprove = $('#typeApprove').data('type-approve');
                
                if(typeApprove == 'Waiting For Deletion') {
                    $.ajax({
                        async: false,
                        url: '/EPR/DeletePR',
                        type: 'POST',
                        data: JSON.stringify(combinedData),
                        accepts: "application/json",
                        contentType: "application/json",
                        success: function(response) {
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
                                console.log(response);
                                let message = (response.DataAPI && response.DataAPI.messageText) ? response.DataAPI.messageText : "An error occurred!";
                                Swal.fire('Error', message, 'error');
                            }
                        },
                        error: function(error) {
                            console.log(error);
                            alert("There was an error while sending the request.");
                        }
                    });
                } else {
                    $.ajax({
                        async: false,
                        url: '/EPR/ApprovePR',
                        type: 'POST',
                        data: JSON.stringify(combinedData),
                        accepts: "application/json",
                        contentType: "application/json",
                        success: function(response) {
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
                                console.log(response);
                                let message = (response.DataAPI && response.DataAPI.messageText) ? response.DataAPI.messageText : "An error occurred!";
                                Swal.fire('Error', message, 'error');
                            }
                        },
                        error: function(error) {
                            console.log(error);
                            alert("There was an error while sending the request.");
                        }
                    });
                }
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

    var cleaveQuantityDiv = new Cleave('#QuantityDiv', {
        numeral: true,
        numeralThousandsGroupStyle: 'thousand'
    });

    $('#myModalPlace').on('hidden.bs.modal', function (e) {
        // do something...
        ItemDist = [];
        $('#TotalItemDist').val(0);
    })
});

function getRawValue(formattedValue) {
    return parseFloat(formattedValue.replace(/,/g, ''));
}

document.addEventListener('DOMContentLoaded', function() {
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
