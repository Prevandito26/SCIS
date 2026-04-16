let ItemDist = [];
function LoadPRHeader(prNumber) {
    return $.ajax({
        url: '/EPR/GetPRHeader?prNumber=' + prNumber,
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data.Data.Error == false) {
                $("#txtSNEmployee").val(data.Data.GetPRHeaderData[0].SNEmployee);
                $("#txtEmployeeName").val(data.Data.GetPRHeaderData[0].RequestName);
                $("#RequestNumberSAP").val(data.Data.GetPRHeaderData[0].PrNumberSAP);
                $("#txtApprovalStatus").val(data.Data.GetPRHeaderData[0].ApprovalStatus);
                $("#txtEmail").val(data.Data.GetPRHeaderData[0].Email);
                $("#txtRequestDate").val(formatDate(data.Data.GetPRHeaderData[0].RequestDate, '/'));
                $("#txtBusinessArea").val(data.Data.GetPRHeaderData[0].BusinessArea);
            
                var businessAreaValue = data.Data.GetPRHeaderData[0].BusinessArea;
          
                if (businessAreaValue) {
                  
                    var businessAreaOption = new Option(businessAreaValue, businessAreaValue, true, true);
                   
                    $("#dpBusinessAreaDist").append(businessAreaOption).trigger('change');
                } else {
                   
                    $("#dpBusinessAreaDist").val(null).trigger('change');
                }
                $("#dpBusinessAreaDist").val(data.Data.GetPRHeaderData[0].BusinessArea);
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
                LoadEndUser(1, 50, data.Data.GetPRHeaderData[0].EURequestName).then(function () {
                    $('#dpEndUser').val(data.Data.GetPRHeaderData[0].EUSNEmployee).trigger('change');
                });
                var $option = $("<option selected></option>").val(data.Data.GetPRHeaderData[0].EUSNEmployee).text(data.Data.GetPRHeaderData[0].EUSNEmployee + " - " + data.Data.GetPRHeaderData[0].EURequestName);
                $option.data('employee_name', data.Data.GetPRHeaderData[0].EURequestName); // Set the data attribute here
                $option.data('email', data.Data.GetPRHeaderData[0].EUEmail); // Set the data attribute here
                $option.data('departement_branch', data.Data.GetPRHeaderData[0].EUDepartementBranch); // Set the data attribute here
                $option.data('bussiness_area', data.Data.GetPRHeaderData[0].EUBusinessArea); // Set the data attribute here
                $('#dpEndUser').append($option).trigger('change');
                LoadGLAccountHeader(1, 50, data.Data.GetPRHeaderData[0].GLAccount).then(function () {
                    $('#dpGLAccountHeader').val(data.Data.GetPRHeaderData[0].GLAccount).trigger('change');
                });
                LoadPRItem(prNumber, data.Data.GetPRHeaderData[0].RequestName).then(function () {
                    window.updateIfrs16RequiredMark(); //20260401
                });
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
                    ItemDist = [];
                    var purchasingGroup = items[0].PurchasingGroup;
                    $("#dpPurchasingGroup").val(purchasingGroup).change();
                    var $row = $('<tr>').addClass("itemRow_" + index + " itemRowDataSAP");
                    var myIsDeleted = item.IsDeleted && item.IsDeleted != "null" ? item.IsDeleted : "";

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
                                'profitCenter': val.ProfitCenter,
                                'businessArea': val.BusinessArea,
                                'coArea': val.COArea,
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
                            + '   <button type="button" class="btn btn-warning edit" title="Edit" style="display:block;">'
                            + '       <i class="fa fa-edit"></i>'
                            + '   </button>'
                            + '   <button type="button" class="btn btn-danger remove delete-row" title="Delete">'
                            + '       <i class="fa fa-trash-o"></i>'
                            + '   </button>'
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
                    $row.append('<input type="hidden" name="originalGrossPrice[]" value="' + myUnitPrice + '">'); //UPDATE 25 01 2026
                    $row.append('<input type="hidden" name="totalPrice[]" value="' + myTotalPrice + '">');
                    $row.append('<input type="hidden" name="originalTotalPrice[]" value="' + myTotalPrice + '">'); //UPDATE 25 01 2026
                    $row.append('<input type="hidden" name="itemNote[]" value="' + myItemNote + '">'); // Tambahan Desfara
                    $row.append('<input type="hidden" name="valuationClass[]" value="' + myValuationClass + '">');
                    $row.append('<input type="hidden" name="wbsElement[]" value="' + myWBS + '">');
                    $row.append('<input type="hidden" name="addressPoint[]" value="' + myADDRNUMBER + '">');
                    $row.append('<input type="hidden" name="pir[]" value="' + myPIR + '">');
                    $row.append('<input type="hidden" name="scTenderCode[]" value="' + mySCTenderCode + '">'); //Tambah Tender Code
                    $row.append('<input type="hidden" name="isDeleted[]" value="' + myIsDeleted + '">');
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

let ListMaterialNumber = [];
let ListServiceNumber = [];
let ListCostCenter = [];
let ListGLAccountByValuation, ListValuationClass, ListSourceOfSupply, ListAddressPoint = [];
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

function LoadGLAccountByValuation(pageNumber, pageSize, search, valuation, materialGroup) {
    return $.ajax({
        url: '/EPR/GetGLAccountByValuation',
        type: 'GET',
        data: { pageNumber: pageNumber, pageSize: pageSize, search: search, valuation: valuation, materialGroup: materialGroup },
        dataType: 'json',
        success: function (response) {

            if (!response || response.Error) {
                alert(response ? response.Message : 'Unknown error');
                return;
            }

            let list = response.Data?.ListSelectOption || [];
            let $ddl = $('#dpGLAccount');
            if ($ddl.length === 0) return;
            $ddl.empty();

            $.each(list, function (i, item) {
                $ddl.append(
                    `<option value="${item.id}">
                        ${item.id} - ${item.text}
                    </option>`
                );
            });

            //Perbaikan AUTO_GL 20260314
            if (response.Data?.Message === 'AUTO_GL' && list.length === 1) {
                var selectedAssignment = $('#dpAccountAssigment').val();
                if (selectedAssignment === 'F') {
                    $ddl.val(list[0].id);
                    if ($ddl.hasClass('select2-hidden-accessible')) {
                        $ddl.trigger('change');
                    }
                    $ddl.prop('disabled', true);
                }
            }
            //End 20260314

            //for (var i = 0; i < DataResult.length; i++) {
            //    options += "<option value = '" + DataResult[i].SAKNR+ "'>" + DataResult[i].SAKNR + " - " + DataResult[i].TXT50 + " </option>";
            //}
            //$("#dpGLAccount").append(options);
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
                //FAIZ FERNANDA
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
//20260303

function formatDate(serializedDate, prefix) {
    var timestamp = parseInt(serializedDate.match(/\/Date\((\d+)\)\//)[1]);
    var date = new Date(timestamp);
    var formattedDate = date.getFullYear() + prefix +
        ('0' + (date.getMonth() + 1)).slice(-2) + prefix +
        ('0' + date.getDate()).slice(-2);
    return formattedDate;
}

function findObjectByKey(array, key, value) {
    return array.find(function (obj) {
        return obj[key] === value;
    });
}

let selectedPrefixEdit = '';

Dropzone.autoDiscover = false;
$(document).ready(function () {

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

    //Addel 20260212 ajax Order IO
    $('#dpOrderIO').select2({
        placeholder: 'Select an Option',
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: '/EPR/GetOrderIO',
            dataType: 'json',
            delay: 250,
            data: function (params) {
                var selectedAssignment = $('#dpAccountAssigment').val(); //20260316
                return {
                    searchQuery: params.term,
                    pageNumber: params.page || 1,
                    pageSize: 10,
                    materialGroup: selectedAssignment === 'F' ? ($('#dpMaterialGroup').val() || null) : null  //20260316
                };
            },
            processResults: function (response) {
                var data = response.Data.ListSelectOption || [];
                var formatted = data.map(function (obj) {
                    return {
                        id: obj.id || obj.text,
                        text: obj.text
                    };
                });
                return {
                    results: formatted
                };
            },
            cache: true
        }
    });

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
     //update 22-02-2025
    function initDistSelect2() {
        var $businessArea = $("#dpBusinessAreaDist");
        if ($businessArea.length && !$businessArea.data('select2')) {
            $businessArea.select2({
                minimumInputLength: 2,
                placeholder: 'Select an Option',
                width: '100%',
                //dropdownParent: $('#myModalPlace'), //20260401
                ajax: {
                    url: "/EPR/GetBusinessAreaSelectOption?pageNumber=1&pageSize=50",
                    dataType: 'json',
                    delay: 1000,
                    data: function (params) {
                        return {
                            search: params.term,
                        };
                    },
                    processResults: function (data) {
                        var data = data.Data.ListSelectOption;
                        return {
                            results: data
                        };
                    },
                    cache: true
                },
            });
        }

        var $profitCenter = $("#dpProfitCenter");
        if ($profitCenter.length && !$profitCenter.data('select2')) {
            $profitCenter.select2({
                minimumInputLength: 2,
                placeholder: 'Select an Option',
                width: '100%',
                //UPDATE 22 02 2026
                dropdownParent: $('#myModalPlace'),
                ajax: {
                    url: "/EPR/GetProfitCenterSelectOption?pageNumber=1&pageSize=50",
                    dataType: 'json',
                    delay: 1000,
                    data: function (params) {
                        return {
                            search: params.term,
                        };
                    },
                    processResults: function (data) {
                        var data = data.Data.ListSelectOption;
                        return {
                            results: data
                        };
                    },
                    cache: true
                },
            });
        }
    }
    initDistSelect2();
    $('#myModalPlace').on('shown.bs.modal', initDistSelect2);

    //20260303
    $("#dpPurchasingOrganization").on("change", function () {
        var materialNumber = $("#dpMaterialNumber").val();
        var materialGroup = $("#dpMaterialGroup").val();
        var purchasingOrganization = $(this).val();
        var plant = $("#dpPlantID").val();  
        var sourceOfSupply = $("#dpSourceOfSupply").val().trim();

        if (materialNumber && materialGroup && purchasingOrganization) {
            $('#dpPIR').prop('disabled', false); //20260311
        } else {
            $('#dpPIR').prop('disabled', true);
        }

        var serviceNumber = $("#dpServiceNumber").val();
        if (serviceNumber && purchasingOrganization) {
            $('#dpSCTenderCode').prop('disabled', false); //20260311
        } else {
            $('#dpSCTenderCode').prop('disabled', true);
        }
    });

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
                    serviceNumber: $("#dpServiceNumber").val(), 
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

        $('#dpPIR').val(null).trigger('change');
        if (materialNumber && materialGroup && purchasingOrganization) {
            $('#dpPIR').prop('disabled', false);
            LoadPIR(1, 50, null, materialNumber, materialGroup, purchasingOrganization, sourceOfSupply);
        } else {
            $('#dpPIR').prop('disabled', true);
        }

        var serviceNumber = $("#dpServiceNumber").val();
        var plant = $("#dpPlantID").val();

        $('#dpSCTenderCode').val(null).trigger('change');
        if (serviceNumber && purchasingOrganization) {
            LoadSCTenderCode(1, 50, null, serviceNumber, purchasingOrganization, plant, sourceOfSupply);
        } else {
            $('#dpSCTenderCode').prop('disabled', true);
        }
    });
    //end

    $("#dpPIR").select2({
        placeholder: 'Select an Option',
        minimumInputLength: 0,
        //20260311
        ajax: {
            url: "/EPR/GetPIRSelectOption",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    pageNumber: 1,
                    pageSize: 50,
                    materialNumber: $("#dpMaterialNumber").val() || "",
                    materialGroup: $("#dpMaterialGroup").val() || "",
                    purchasingOrganization: $("#dpPurchasingOrganization").val() || "",
                    sourceOfSupply: $("#dpSourceOfSupply").val() || "",
                    search: params.term || ""
                };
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
    //End 20260311

    $("#dpSCTenderCode").select2({
        placeholder: 'Select Tender Code',
        allowClear: true, //20260310
        minimumInputLength: 0,
        //20260311
        ajax: {
            url: "/EPR/GetSCTenderCodeSelectOption",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    pageNumber: 1,
                    pageSize: 50,
                    plant: $("#dpPlantID").val() || "",
                    serviceNumber: $("#dpServiceNumber").val() || "",
                    purchasingOrganization: $("#dpPurchasingOrganization").val() || "",
                    sourceOfSupply: $("#dpSourceOfSupply").val() || "",
                    search: params.term || ""
                };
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
//End 20260311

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
                    search: params.term, // search term
                    plant: plantId
                };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                var data = data.Data.ListMaterialNumber;
                console.log(data);
                let modifiedData = data.map(obj => {
                    // Removing leading zeros from id
                    const idWithoutZeros = parseInt(obj.MATNR, 10).toString();
                    return {
                        ...obj,
                        id: `${obj.MATNR}`,
                        text: `${idWithoutZeros} - ${obj.MAKTX}`, // Concatenating id and text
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
            $('#dpPIR').prop('disabled', false); //20260311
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
        }//Addel 20260211 GL Account & Order IO
        if (dt.BKLAS && dt.idmaterialgroup) {
            LoadGLAccountByValuation(1, 50, "", dt.BKLAS, dt.idmaterialgroup);
        }
        $('#dpOrderIO').val(null).trigger('change'); //Tambah Order Io

        //20260303
        var serviceNumber = $("#dpServiceNumber").val();
        var purchasingOrganization = $("#dpPurchasingOrganization").val();
        var plant = $("#dpPlantID").val();
        var sourceOfSupply = $("#dpSourceOfSupply").val().trim();

        if (serviceNumber && purchasingOrganization) {
            $('#dpSCTenderCode').prop('disabled', false); //20260311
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
    })

    function formatFilename(filename) {
        const timestamp = new Date().getTime();
        const fileExtension = filename.split('.').pop();
        const nameWithoutExtension = filename.slice(0, filename.lastIndexOf("."));
        const processedName = nameWithoutExtension.replace(/\s+/g, '_').toLowerCase();

        return `${timestamp}_${processedName}.${fileExtension}`;
    }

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

    $("#btnAddLineItem").click(function () {
        $("#saveItemDist").show();
        let plantId = $("#dpPlantID").val();
        if (plantId != '') {
            $("#myModalPlace #saveItem").html('<i class="fa fa-save"></i> Save').show();
            $("#myModalPlace .btn-success").prop("disabled", false);
            $("#myModalPlace").modal('show');
        } else {
            Swal.fire('Error', 'Plant Id is required', 'error');
        }
        $('#TotalItemDist').val(0);
    });

    $('#saveItemDist').on('click', function (e) {
        e.preventDefault(); // Prevent the form from actually submitting
        addRowDist();
        $('#dpAccountAssigment').trigger('change'); //20260310
    });

    function addRowDist() {
        //FAIZ FERNANDA
        var accountAssignment = $.trim($("#dpAccountAssigment").val() || "");
        var costCenter = $("#dpCostCenter").val();
        var costCenterLabel = $("#dpCostCenter").select2("data")[0]["text"];
        var glAccount = $("#dpGLAccount").val();
        var glAccountLabel = $("#dpGLAccount").select2("data")[0]["text"];
         //FAIZ FERNANDA update 22-02-2025
        var profitCenter = $("#dpProfitCenter").val();
        //20260306
        var businessArea = $("#dpBusinessAreaDist").val();
        var businessAreaLabel = $("#dpBusinessAreaDist").find("option:selected").text();
        if (!businessArea) {
            businessAreaLabel = "";
        }
        //End 20260306
        var coArea = $("#dpCOArea").val();
        var orderIO = $("#dpOrderIO").val();
        var wbs = $("#dpWBS").val();
        var quantityDiv = getRawValue($("#QuantityDiv").val());
        var quantityItem = isNaN(getRawValue($("#Quantity").val())) ? 0 : getRawValue($("#Quantity").val());

        if (accountAssignment === "V") {
            if (profitCenter == null || profitCenter === "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Profit Center field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                return;
            }
            if (businessArea == null || businessArea === "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Business Area field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                return;
            }
            if (coArea == null || coArea === "") {
                Swal.fire({
                    title: 'Error',
                    text: 'CO Area field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                return;
            }
        }

        if (costCenter == null || costCenter == "") {
            Swal.fire({
                title: 'Error',
                text: 'Cost Center field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            return;
        }
        if (glAccount == null || glAccount == "") {
            Swal.fire({
                title: 'Error',
                text: 'G/L Account field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            return;
        }
        if (quantityDiv == null || quantityDiv == "") {
            Swal.fire({
                title: 'Error',
                text: 'Quantity Div field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            return;
        }

        var values = $('input[name="quantityDivDist[]"]').map(function () {
            return parseInt($(this).val());
        }).get();

        var totalQuantity = values.reduce(function (sum, value) {
            return sum + value;
        }, 0);

        var sumQuantity = totalQuantity + quantityDiv;

        if (sumQuantity <= quantityItem) {
            var currentValue = $('#TotalItemDist').val();
            if (currentValue == "") { var lineDist = 0; } else { lineDist = parseInt(currentValue); }
            var idDist = 0;
            //FAIZ FERNANDA
            var newRow = '<tr class="itemRowDist_' + lineDist + ' itemRowDistDataSAP">' +
                '<td>' + (lineDist + 1) + '</td>' +
                `<td style="text-align: center; width: 130px; ">
                    <div class="btn-group">
                        <button type="button" class="btn btn-danger remove delete-row" title="Delete">
                            <i class="fa fa-trash-o"></i>
                        </button>
                    </div>
                </td>` +
                '<td>' + costCenterLabel + '</td>' +
                '<td>' + glAccountLabel + '</td>' +
                '<td>' + profitCenter + '</td>' +
                '<td>' + businessArea + '</td>' +
                '<td>' + coArea + '</td>' +
                '<td>' + wbs + '</td>' +
                '<td>' + orderIO + '</td>' +
                '<td>' + quantityDiv + '</td>';

            newRow += `<input type="hidden" name="idDist[]" value="${idDist}">`;
            newRow += `<input type="hidden" name="lineDist[]" value="${lineDist}">`;
            newRow += `<input type="hidden" name="costCenterDist[]" value="${costCenter}">`;
            newRow += `<input type="hidden" name="glAccountDist[]" value="${glAccount}">`;
            newRow += `<input type="hidden" name="orderIODist[]" value="${orderIO}">`;
            newRow += `<input type="hidden" name="wbsDist[]" value="${wbs}">`;
            newRow += `<input type="hidden" name="quantityDivDist[]" value="${quantityDiv}">`;
            newRow += `<input type="hidden" name="profitCenterDist[]" value="${profitCenter}">`;
            newRow += `<input type="hidden" name="businessAreaDist[]" value="${businessArea}">`;
            newRow += `<input type="hidden" name="coAreaDist[]" value="${coArea}">`;

            newRow += `</tr>`;

            $('#tableItemDist tbody').append(newRow);

            ItemDist.push({
                'idDist': idDist,
                "line": lineDist,
                'costCenter': costCenter,
                'glAccount': glAccount,
                'profitCenter': profitCenter,
                'businessArea': businessArea,
                'coArea': coArea,
                'orderIO': orderIO,
                'wbs': wbs,
                'quantityDiv': quantityDiv
            });

            var totalLineInput = document.getElementById("TotalItemDist");
            var currentValue = parseInt(totalLineInput.value) || 0;
            currentValue = currentValue + 1;
            totalLineInput.value = currentValue;

            var noRecordsRow = document.querySelector('tr#noRecordsItemDist');
            if (currentValue > 0 && noRecordsRow) {
                noRecordsRow.remove();
            }

            $("#dpCostCenter").val(null).trigger('change');
            $("#dpGLAccount").val(null).trigger('change');
            $("#dpOrderIO").val(null).trigger('change'); //20260313
            $("#dpWBS").val("");
            //update faiz 22-02-2025
            $("#dpProfitCenter").val(null).trigger('change');
            $("#dpBusinessAreaDist").val(null).trigger('change');
            $("#dpCOArea").val("");
            $("#QuantityDiv").val("");
            $('#dpAccountAssigment').prop('disabled', true).trigger('change'); //20260317
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "The Total Quantity div cannot be greater than the Quantity",
                //footer: '<a href="#">Why do I have this issue?</a>'
            });
        }

    }

    function deleteItemDistByLine(array, line) {
        for (var i = 0; i < array.length; i++) {
            if (array[i].line === line) {
                array.splice(i, 1);
                break; // Exit the loop once the object is deleted
            }
        }
        for (var i = 0; i < array.length; i++) {
            if (array[i].line !== i) {
                array[i].line = i;
            }
        }
    }

    $('#tableItemDist tbody').on('click', '.remove', function () {
        var rowToDelete = $(this).closest('tr');
        var line = parseInt(rowToDelete.find('input[name="lineDist[]"]').val());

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
                 deleteItemDistByLine(ItemDist, line);
                 rowToDelete.remove();
                 lineAdded = false;

                 if ($('#tableItemDist tbody tr').length === 0) {
                     var noRecordsRow = '<tr id="noRecordsItemDist" class="no-records-found">' +
                         '<td colspan="10">' +
                         '<span class="noMatches">Data not found ..!</span>' +
                         '</td>' +
                         '</tr>';
                     $('#tableItemDist tbody').append(noRecordsRow);
                     $('#dpAccountAssigment').prop('disabled', false).trigger('change'); //20260317
                 }

                 Swal.fire(
                     'Deleted!',
                     'Your line has been deleted.',
                     'success'
                 );
                 $("#TotalItemDist").val(ItemDist.length);
                 if (ItemDist.length >= 1) {
                     updateIds();
                 }
             }

            /*if (result.isConfirmed) {
                if (rowToDelete.find('input[name="isDeleted[]"]').length > 0) {
                    rowToDelete.find('.btn-group').replaceWith('<span style="color:red;">This Item Deleted</span>');
                    rowToDelete.find('input[name="isDeleted[]"]').val('true');
                } else {
                    deleteItemDistByLine(ItemDist, line);
                    rowToDelete.remove();
                    decrementTotalLine();
                    lineAdded = false;
                }
                Swal.fire(
                    'Deleted!',
                    'Your line item has been deleted.',
                    'success'
                );
                $("#TotalItemDist").val(ItemDist.length);
                if (ItemDist.length >= 1) {
                    updateIds();
                }
            }*/
        });
    });

    function updateIds() {
        var table = document.getElementById("tableItemDist");
        var rows = table.rows;

        // Start updating IDs from 1
        var id = 1;

        for (var i = 1; i < rows.length; i++) {
            var cells = rows[i].cells;
            rows[i].className = 'itemRowDist_' + (id - 1) + ' itemRowDistDataSAP';
            // Update hidden input values
            var hiddenInputs = rows[i].querySelectorAll('input[type="hidden"]');
            hiddenInputs.forEach(function (input) {
                //var inputValue = 'new value'; // Set your desired new value here
                //input.setAttribute('value', inputValue);
                var inputName = formatName(input.name.replace('[]', ''));
                if (inputName == "Line Dist") {
                    var inputValue = (id - 1); // Set your desired new value here
                    input.setAttribute('value', inputValue);
                }
            });
            cells[0].innerText = id++; // Update the ID in the first cell
        }
    }

    // This function will be triggered when the Save button is clicked
    $('#myModalPlace #saveItem').on('click', function (e) {
        e.preventDefault(); // Prevent the form from actually submitting
        //console.log("Add");
        var modalData = gatherModalData();
        console.log(modalData);
        var values = $('input[name="quantityDivDist[]"]').map(function () {
            return getRawValue($(this).val());
        }).get();

        var totalQuantityDiv = values.reduce(function (sum, value) {
            return sum + value;
        }, 0);
        totalQuantityDiv = Math.round(totalQuantityDiv * 100) / 100;
        let totalQuantity = getRawValue($('#Quantity').val());
        totalQuantity = Math.round(totalQuantity * 100) / 100;
        if (totalQuantityDiv != totalQuantity) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "The Total Quantity Dist and Total Quantity must be equal!",
                //footer: '<a href="#">Why do I have this issue?</a>'
            })
        } else {
            if (modalData.id == "") {
                addRowToTable(modalData);
            } else {
                updateRowToTable(modalData);
            }

            $('#TotalItemDist').val(0);

            // Close the modal
            $('#myModalPlace').modal('hide');

            resetModalFormValues();
        }
    });
    // view detail Item
    $(document).on('click', '.detail', function () {
        $.LoadingOverlay("show");
        var row = $(this).closest('tr');
        var details = "";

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
                // Tambahan Desfara
                if (inputName == "Item Note") {
                    dt.ItemNote = inputValue;
                }
                // Tambahan Desfara end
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
                if (inputName == "Pir") {
                    dt.PIR = inputValue;
                }//Tambah Tender Code
                if (inputName == "SCTenderCode") {
                    dt.SCTenderCode = inputValue;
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
        $('#ItemNote[name="ItemNote"]').val(dt.ItemNote); // Tambahan Desfara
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
                                LoadMaterialNumber(1, 50, parseInt(dt.MaterialNumber, 10).toString(), plantId).then(function () {
                                    if (dt.MaterialNumber) {
                                        var matNumDisplay = parseInt(dt.MaterialNumber, 10).toString();
                                        var $newOption = $("<option selected='selected'></option>")
                                            .val(dt.MaterialNumber)
                                            .text(matNumDisplay + " - " + dt.ShortText);
                                        $("#dpMaterialNumber").append($newOption).trigger('change');
                                        if (ListMaterialNumber.length > 0) {
                                            var mat = ListMaterialNumber[0];
                                            $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(mat.MATKL + " - " + mat.DESCRIPTION);
                                            $('#dpMaterialGroup[name="MaterialGroup"]').val(mat.MATKL);
                                            $("#dpValuationClassLabel").val(mat.BKLAS + " - " + mat.BKBEZ);
                                            $("#dpValuationClass").val(mat.BKLAS);
                                        }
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
                                        $('#dpMaterialGroup[name="MaterialGroup"]').val(ListMaterialNumber[0].MATKL);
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

                                    if (dt.PIR != null || dt.PIR != "") {
                                        var $dpPIR = $("<option selected='selected'></option>").val(dt.PIR).text(parseInt(dt.PIR, 10).toString() + " - " + dt.PIR)
                                        $("#dpPIR").append($dpPIR).trigger('change');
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
                                            $('#dpMaterialGroup[name="MaterialGroup"]').val(ListServiceNumber[0].MATKL);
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

            //FAIZ FERNANDA
            var newRow = '<tr class="itemRowDist_' + val.line + ' itemRowDistDataSAP">' +
                '<td>' + (val.line + 1) + '</td>' +
                `<td style="text-align: center; width: 130px; "></td>` +
                '<td>' + val.costCenter + '</td>' +
                '<td>' + val.glAccount + '</td>' +
                '<td>' + (val.profitCenter || '') + '</td>' +
                '<td>' + (val.businessArea || '') + '</td>' +
                '<td>' + (val.coArea || '') + '</td>' +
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
            newRow += `<input type="hidden" name="profitCenterDist[]" value="${val.profitCenter || ''}">`;
            newRow += `<input type="hidden" name="businessAreaDist[]" value="${val.businessArea || ''}">`;
            newRow += `<input type="hidden" name="coAreaDist[]" value="${val.coArea || ''}">`;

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
        $("#saveItemDist").show();
        var row = $(this).closest('tr');
        // Assuming 'myTableRow' is the reference to your <tr> element
        const trClass = row.attr('class');
        console.log(trClass); // This will log the class of the <tr> element

        var details = "";
        var line = 0;

        // Use the .find() method to locate all hidden input elements within the current row
        var dt = {};
        var valuation = '';
        var gl = '';
        dt.Index = trClass.replace("itemRow_", "").replace(" itemRowDataSAP", "");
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
                // Tambahan Desfara
                if (inputName == "Item Note") {
                    dt.ItemNote = inputValue;
                }
                // Tambahan Desfara end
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
                if (inputName == "Pir") {
                    dt.PIR = inputValue;
                }//Tambah Tender Code
                if (inputName == "SCTenderCode") {
                    dt.SCTenderCode = inputValue;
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
        $('#ItemNote[name="ItemNote"]').val(dt.ItemNote); // Tambahan Desfara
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
                                LoadMaterialNumber(1, 50, parseInt(dt.MaterialNumber, 10).toString(), plantId).then(function () {
                                    if (dt.MaterialNumber) {
                                        var matNumDisplay = parseInt(dt.MaterialNumber, 10).toString();
                                        var $newOption = $("<option selected='selected'></option>")
                                            .val(dt.MaterialNumber)
                                            .text(matNumDisplay + " - " + dt.ShortText);
                                        $("#dpMaterialNumber").append($newOption).trigger('change');
                                        if (ListMaterialNumber.length > 0) {
                                            var mat = ListMaterialNumber[0];
                                            $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val(mat.MATKL + " - " + mat.DESCRIPTION);
                                            $('#dpMaterialGroup[name="MaterialGroup"]').val(mat.MATKL);
                                            $("#dpValuationClassLabel").val(mat.BKLAS + " - " + mat.BKBEZ);
                                            $("#dpValuationClass").val(mat.BKLAS);
                                        }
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
                                            $('#dpMaterialGroup[name="MaterialGroup"]').val(ListMaterialNumber[0].MATKL);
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

                                        if (dt.AddressPoint != null) {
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
                                            $('#dpMaterialGroup[name="MaterialGroup"]').val(ListServiceNumber[0].MATKL);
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
                                        if (dt.AddressPoint != null) {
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
                            }
                        })
                    })
                });
            }
        });

        ItemDist = JSON.parse(dt.ItemDist);
        $('#tableItemDist tbody').empty();
        $("#saveItemDist").show();
        $('#TotalItemDist').val(0);
        if (ItemDist.length > 0) {
            $.each(ItemDist, function (key, val) {

                //FAIZ FERNANDA
                var newRow = '<tr class="itemRowDist_' + val.line + ' itemRowDistDataSAP">' +
                    '<td>' + (val.line + 1) + '</td>' +
                    `<td style="text-align: center; width: 130px; ">
                        <div class="btn-group">
                            <button type="button" class="btn btn-danger remove delete-row" title="Delete">
                                <i class="fa fa-trash-o"></i>
                            </button>
                        </div>
                    </td>` +
                    '<td>' + val.costCenter + '</td>' +
                    '<td>' + val.glAccount + '</td>' +
                    '<td>' + (val.profitCenter || '') + '</td>' +
                    '<td>' + (val.businessArea || '') + '</td>' +
                    '<td>' + (val.coArea || '') + '</td>' +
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
                newRow += `<input type="hidden" name="profitCenterDist[]" value="${val.profitCenter || ''}">`;
                newRow += `<input type="hidden" name="businessAreaDist[]" value="${val.businessArea || ''}">`;
                newRow += `<input type="hidden" name="coAreaDist[]" value="${val.coArea || ''}">`;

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
            });
            $('#dpAccountAssigment').prop('disabled', true).trigger('change'); //20260401
        } else {
            $('#tableItemDist tbody').append(''
                + '<tr id="noRecordsItemDist" class="no-records-found">'
                + '    <td colspan="10">'
                + '        <span class="noMatches">Data not found ..!</span>'
                + '    </td>'
                + '</tr>');
        }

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
        var index = $('#index').val();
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
        var itemText = $('#ItemText').val();
        var itemNote = $('#ItemNote').val(); // Tambahan Desfara
        var fixedVendor = "";
        var wbsElement = $('#dpWBS').val();
        var descriptionItem = $('#DescriptionItem').val();
        var deleteIndicator = "";
        var addressPoint = $('#dpAddressPoint').val();
        var pir = $('#dpPIR').val();
        var SCTenderCode = $('#dpSCTenderCode').val(); //Tembah Tender Code

        // addtional
        var quantityService = $('#QuantityService').val();

        if (accountAssignment == null || accountAssignment == "") {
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

        if (itemCategory == null && itemCategory == '') {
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

        if (valuationClass == null || valuationClass == "") {
            Swal.fire({
                title: 'Error',
                text: 'Valuation Class field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        if (purchasingOrganization == null || purchasingOrganization == "") {
            Swal.fire({
                title: 'Error',
                text: 'Purchasing Organization field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        if ((material == null || material == "") && itemCategory == "0") {
            Swal.fire({
                title: 'Error',
                text: 'Material Master field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        if ((serviceNo == null || serviceNo == "") && itemCategory == "D") {
            Swal.fire({
                title: 'Error',
                text: 'Service Master field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        if (materialGroup == null || materialGroup == "") {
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

        if (unitOfMeasure == null || unitOfMeasure == "") {
            Swal.fire({
                title: 'Error',
                text: 'UOM field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        if (trackingNumber == null || trackingNumber == "") {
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

        if (currency == null || currency == "") {
            Swal.fire({
                title: 'Error',
                text: 'Currency field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        if (grossPrice == null || grossPrice == "") {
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

        if (quantity == null || quantity == "") {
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

        if (deliveryDate == null || deliveryDate == "") {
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

        if ((shortText == null || shortText == "") && itemCategory == "D") {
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

        if (itemText == null || itemText == "") {
            Swal.fire({
                title: 'Error',
                text: 'Item Text field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }


        return {
            id: id,
            index:index,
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
            fixedVendor: fixedVendor,
            wbsElement: wbsElement,
            deleteIndicator: deleteIndicator,
            quantityService: quantityService,
            valuationClass: valuationClass,
            activityUnit: activityUnit,
            totalPrice: totalPrice,
            addressPoint: addressPoint,
            itemText: itemText,
            itemNote: itemNote, // Tambahan Desfara
            pir: pir,
            SCTenderCode: SCTenderCode //Tembah Tender Code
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
        var glAccount = ItemDist.length > 0 ? ItemDist[0].glAccount : ''; //20260303
        var costCenter = ItemDist.length > 0 ? ItemDist[0].costCenter : ''; //20260303
        var valuationClass = $('#dpValuationClass[name="ValuationClass"]').val();
        var totalPrice = $('#TotalPrice[name="TotalPrice"]').val();
        var materialGroup = $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val();

        // Constructing a new row
        var currentRow = $(".itemRow_" + modalData.index); //UPDATE 25 01 2026
        var originalGrossPrice = currentRow.find("input[name='originalGrossPrice[]']").val() || modalData.grossPrice; //UPDATE 25 01 2026
        var originalTotalPrice = currentRow.find("input[name='originalTotalPrice[]']").val() || modalData.totalPrice; //UPDATE 25 01 2026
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
            '<td>' + materialGroup + '</td>' +
            '<td>' + quantity + '</td>' +
            '<td>' + unitPrice + '</td>' +
            '<td>' + totalPrice + '</td>' +
            '<td>' + currency + '</td>' +
            '<td>' + glAccount + '</td>' + //20260303
            '<td>' + costCenter + '</td>' + //20260303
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
        newRow += `<input type="hidden" name="originalGrossPrice[]" value="${originalGrossPrice}">`; //UPDATE 25 01 2026
        newRow += `<input type="hidden" name="glAccount[]" value="${modalData.glAccount}">`;
        newRow += `<input type="hidden" name="costCenter[]" value="${modalData.costCenter}">`;
        newRow += `<input type="hidden" name="order[]" value="${modalData.order}">`;
        newRow += `<input type="hidden" name="vendorMaterialNumber[]" value="${modalData.vendorMaterialNumber}">`;
        newRow += `<input type="hidden" name="itemText[]" value="${modalData.itemText}">`;
        newRow += `<input type="hidden" name="fixedVendor[]" value="${modalData.fixedVendor}">`;
        newRow += `<input type="hidden" name="wbsElement[]" value="${modalData.wbsElement}">`;
        newRow += `<input type="hidden" name="valuationClass[]" value="${modalData.valuationClass}">`;
        newRow += `<input type="hidden" name="totalPrice[]" value="${modalData.totalPrice}">`;
        newRow += `<input type="hidden" name="originalTotalPrice[]" value="${originalTotalPrice}">`; //UPDATE 25 01 2026
        newRow += `<input type="hidden" name="itemNote[]" value="${modalData.itemNote}">`; // Tambahan Desfara
        newRow += `<input type="hidden" name="description[]" value="${modalData.description}">`;
        newRow += `<input type="hidden" name="addressPoint[]" value="${modalData.addressPoint}">`;

        // additional
        newRow += `<input type="hidden" name="quantityService[]" value="${modalData.quantityService}">`;
        newRow += `<input type="hidden" name="itemDist[]" value='${JSON.stringify(ItemDist)}'>`;
        newRow += `<input type="hidden" name="pir[]" value="${modalData.pir}">`;
        newRow += `<input type="hidden" name="SCTenderCode[]" value="${modalData.SCTenderCode}">`; //Tambah Tender Code
        newRow += `</tr>`;
        $('#tableUser tbody').append(newRow);
        ItemDist = [];
        lineAdded = true;


        incrementTotalLine();
        var noRecordsRow = document.querySelector('tr.no-records-found');
        if (noRecordsRow) {
            noRecordsRow.remove();
        }

    }
    function decrementTotalLine() {
        var totalLineInput = document.getElementById("TotalLine");
        var currentValue = parseInt(totalLineInput.value) || 0;
        totalLineInput.value = Math.max(0, currentValue - 1);
    }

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
                if (rowToDelete.find('input[name="isDeleted[]"]').length > 0) {
                    rowToDelete.find('.btn-group').replaceWith('<span style="color:red;">This Item Deleted</span>');
                    rowToDelete.find('input[name="isDeleted[]"]').val('true');
                } else {
                    rowToDelete.remove();
                    decrementTotalLine();
                }
    
                Swal.fire(
                    'Deleted!',
                    'Your line item has been deleted.',
                    'success'
                );
            }
        });
    });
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
        var glAccount = ItemDist.length > 0 ? ItemDist[0].glAccount : ''; //20260303
        var costCenter = ItemDist.length > 0 ? ItemDist[0].costCenter : ''; //20260303
        var valuationClass = $('#dpValuationClass[name="ValuationClass"]').val();
        var totalPrice = $('#TotalPrice[name="TotalPrice"]').val();
        var materialGroup = $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val();

        // Constructing a new row
        var currentRow = $(".itemRow_" + modalData.index);
        var originalGrossPrice = currentRow.find("input[name='originalGrossPrice[]']").val() || modalData.grossPrice; //UPDATE 25 01 2026
        var originalTotalPrice = currentRow.find("input[name='originalTotalPrice[]']").val() || modalData.totalPrice; //UPDATE 25 01 2026
        var newRow = '<tr class="itemRow_' + parseInt(modalData.index) + ' itemRowDataSAP">' +
            '<td>' + (parseInt(modalData.index) + 1) + '</td>' +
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
            '<td>' + materialGroup + '</td>' +
            '<td>' + quantity + '</td>' +
            '<td>' + unitPrice + '</td>' +
            '<td>' + totalPrice + '</td>' +
            '<td>' + currency + '</td>' +
            '<td>' + glAccount + '</td>' + //20260303
            '<td>' + costCenter + '</td>' + //20260303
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
        newRow += `<input type="hidden" name="originalGrossPrice[]" value="${originalGrossPrice}">`; //UPDATE 25 01 2026
        newRow += `<input type="hidden" name="originalGrossPrice[]" value="0">`; //UPDATE 25 01 2026
        newRow += `<input type="hidden" name="glAccount[]" value="${modalData.glAccount}">`;
        newRow += `<input type="hidden" name="costCenter[]" value="${modalData.costCenter}">`;
        newRow += `<input type="hidden" name="order[]" value="${modalData.order}">`;
        newRow += `<input type="hidden" name="vendorMaterialNumber[]" value="${modalData.vendorMaterialNumber}">`;
        newRow += `<input type="hidden" name="itemText[]" value="${modalData.itemText}">`;
        newRow += `<input type="hidden" name="fixedVendor[]" value="${modalData.fixedVendor}">`;
        newRow += `<input type="hidden" name="wbsElement[]" value="${modalData.wbsElement}">`;
        newRow += `<input type="hidden" name="valuationClass[]" value="${modalData.valuationClass}">`;
        newRow += `<input type="hidden" name="totalPrice[]" value="${modalData.totalPrice}">`;
        newRow += `<input type="hidden" name="originalTotalPrice[]" value="${originalTotalPrice}">`; //UPDATE 25 01 2026
        newRow += `<input type="hidden" name="originalTotalPrice[]" value="0">`; //UPDATE 25 01 2026
        newRow += `<input type="hidden" name="itemNote[]" value="${modalData.itemNote}">`; // Tambahan Desfara
        newRow += `<input type="hidden" name="description[]" value="${modalData.description}">`;
        newRow += `<input type="hidden" name="addressPoint[]" value="${modalData.addressPoint}">`;

        // additional
        newRow += `<input type="hidden" name="quantityService[]" value="${modalData.quantityService}">`;
        newRow += `<input type="hidden" name="itemDist[]" value='${JSON.stringify(ItemDist)}'>`;
        newRow += `<input type="hidden" name="pir[]" value="${modalData.pir}">`;
        newRow += `<input type="hidden" name="SCTenderCode[]" value="${modalData.SCTenderCode}">`; //Tambah Tender Code
        newRow += `<input type="hidden" name="isDeleted[]" value="${modalData.isDeleted}">`;
        newRow += `</tr>`;
        //$(".itemRow_" + modalData.id).remove();
        //$('#tableUser tbody').append(newRow);
        $(".itemRow_" + modalData.index).replaceWith(newRow);
        ItemDist = [];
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
        $('#dpPIR[name="PIR"]').val(null).trigger('change');

        $('#dpServiceNumber[name="ServiceNumber"]').val(null).trigger('change');
        $('#dpMaterialNumber[name="MaterialNumber"]').val(null).trigger('change');
        $('#ShortText[name="ShortText"]').val("");
        $('#dpSCTenderCode[name="SCTenderCode"]').val(null).trigger('change'); //Tambah Tender Code
        $('#QuantityService[name="QuantityService"]').val("");
        $('#ActivityUnit[name="ActivityUnit"]').val("");
        $('#DescriptionItem[name="DescriptionItem"]').val("");
        $('#dpValuationClass[name="ValuationClass"]').val(null).trigger('change');
        $('#dpValuationClassLabel[name="ValuationClassLabel"]').val("");
        $('#DeliveryDate[name="DeliveryDate"]').val("");
        $('#ItemText[name="ItemText"]').val("");
        $('#dpMaterialGroupLabel[name="MaterialGroupLabel"]').val("");
        $('#DeliveryAddressPoint[name="DeliveryAddressPoint"]').val("");
        $('#dpAddressPoint[name="AddressPoint"]').val(null).trigger('change');

        $('#dpUOM[name="UOM"]').val("").val(null).trigger('change');
        $('#dpRTN[name="RTN"]').val("").val(null).trigger('change');
        $('#dpOrderIO[name="OrderIO"]').val("").val(null).trigger('change');
        $('#dpWBS[name="WBS"]').val("").val(null).trigger('change');
        $('#Currency[name="Currency"]').val(null).trigger('change');
        $('#UnitPrice[name="UnitPrice"]').val("");
        $('#Quantity[name="Quantity"]').val("");
        $('#TotalPrice[name="TotalPrice"]').val("");
        $('#ItemNote[name="ItemNote"]').val(""); // Tambahan Desfara

        $('#tableItemDist tbody').empty();
        var noRecordsRow = '<tr id="noRecordsItemDist" class="no-records-found">' +
            '<td colspan="10">' +
            '<span class="noMatches">Data not found ..!</span>' +
            '</td>' +
            '</tr>';
        $('#tableItemDist tbody').append(noRecordsRow);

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

    //$('#dpAddressPoint').change(function () {
    //    var selectedAP = $(this).find('option:selected').data('delivery_ap');
    //    console.log(selectedAP);
    //    $('#DeliveryAddressPoint').val(selectedAP);
    //});

    $('#dpPRType').on('change', function () {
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

    //$('#dpMaterialNumber').change(function () {
    //    let dt = ListMaterialNumber.find(item => parseInt(item.MATNR.replace('!', ''), 10) == $(this).val());
    //    var selectedDescription = $(this).find('option:selected').data('descriptionformaterial');
    //    $('#DescriptionItem').val(selectedDescription);
    //    $('#ShortText').val(selectedDescription);

    //    var selectedUOM = $(this).find('option:selected').data('uom');
    //    $('#dpUOM').val(selectedUOM).trigger('change');

    //    var selectedIdMaterialGroup = $(this).find('option:selected').data('idmaterialgroupformaterial');
    //    var selectedDescmaterialgroup = $(this).find('option:selected').data('descmaterialgroupformaterial');
    //    $('#dpMaterialGroup').val(selectedIdMaterialGroup);
    //    if(selectedIdMaterialGroup || selectedDescmaterialgroup){
    //        $('#dpMaterialGroupLabel').val(selectedIdMaterialGroup + " - " + selectedDescmaterialgroup);
    //    }
    //    if (dt != null) {
    //        $("#dpValuationClassLabel").val(dt.BKLAS + " - " + dt.BKBEZ);
    //        $("#dpValuationClass").val(dt.BKLAS);
    //    }
    //});

    //FAIZ FERNANDA
    window.updateIfrs16RequiredMark = function () {
        var headerAssignment = $.trim($('#dpAccountAssigment').val() || '');
        var hasVItem = $("input[name='accountAssignment[]'][value='V']").length > 0;
        if (headerAssignment === 'V' || hasVItem) {
            $('#ifrs16RequiredMark').show();
        } else {
            $('#ifrs16RequiredMark').hide();
        }
    };
    //FAIZ UPDATE 22 02 2026
    //function refreshDistSelect2Width() {
    //    $('#dpBusinessAreaDist, #dpProfitCenter').each(function () {
    //        var $select = $(this);
    //        if ($select.data('select2')) {
    //            $select.next('.select2').css('width', '100%');
    //        }
    //    });
    //}

    //FAIZ FERNANDA
    function applyAccountAssignmentUI() {
        var selectedValue = $.trim($('#dpAccountAssigment').val() || '');

        $('#dpGLAccount').prop('disabled', false); //20260316
        if (selectedValue === 'V') {
            $('#dpOrderIO').val('');
            $('#dpWBS').val('');
            $('#orderIOFormGroup').hide();
            $('#WBSFormGroup').hide();
        } //20260317
        else if (selectedValue === 'P' || selectedValue === 'O') { 
            $('#dpOrderIO').val('');
            $('#orderIOFormGroup').hide();
            $('#WBSFormGroup').show();
        } else if (selectedValue === 'K' || selectedValue === 'A') { 
            $('#dpOrderIO').val('');
            $('#dpWBS').val('');
            $('#orderIOFormGroup').hide();
            $('#WBSFormGroup').hide();
        } else if (selectedValue === 'F') { 
            $('#dpWBS').val('');
            $('#orderIOFormGroup').show();
            $('#WBSFormGroup').hide();
            //End 20260317
        } else {
            $('#orderIOFormGroup').show();
            $('#WBSFormGroup').show();
        }

        if (selectedValue === 'V') {
            $('#profitCenterFormGroup').show();
            $('#businessAreaDistFormGroup').show();
            $('#coAreaFormGroup').show();
            //FAIZ UPDATE 22 02 2026
            //refreshDistSelect2Width();
            //var businessAreaValue = $('#txtBusinessArea').val();
            //if (businessAreaValue) {
            //    var businessAreaOption = new Option(businessAreaValue, businessAreaValue, true, true);
            //    $('#dpBusinessAreaDist').append(businessAreaOption).trigger('change');
            //} else {
            //    $('#dpBusinessAreaDist').val(null).trigger('change');
            //}
            $('#dpProfitCenter').val(null).trigger('change'); //20260310
            $('#dpBusinessAreaDist').val(null).trigger('change'); //20260310

            var glAccountValue = '2460200000';
            var glOption = new Option(glAccountValue, glAccountValue, true, true);
            $('#dpGLAccount').append(glOption).trigger('change');
            $('#dpCOArea').val('1000');
        } else {
            //20260317
            $('#dpCostCenter').val(null).trigger('change'); 
            $('#dpProfitCenter').val(null).trigger('change');
            $('#dpBusinessAreaDist').val(null).trigger('change');
            $('#dpGLAccount').val(null).trigger('change'); 
            $('#dpOrderIO').val(null).trigger('change'); 
            $('#dpWBS').val(''); 
            $('#QuantityDiv').val(''); 
            //20260317
            $('#profitCenterFormGroup').hide();
            $('#businessAreaDistFormGroup').hide();
            $('#coAreaFormGroup').hide();
        }

        window.updateIfrs16RequiredMark();
    }

    $('#dpAccountAssigment').on('change select2:select select2:clear', applyAccountAssignmentUI);
    //UPDATE FAIZ 22 02 2026
    applyAccountAssignmentUI();
    //UPDATE FAIZ 22 02 2026
    $('#myModalPlace').on('shown.bs.modal', applyAccountAssignmentUI);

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
            $('#dpPIRForm').hide();
            $('#dpSCTenderCodeForm').show(); // Tambah Tender Code buat menampilkan
        } else {
            $('#ActivityUnit').val('');
            $('#serviceFormGroup').hide();
            $('#materialFormGroup').show();
            $('#ShortText').hide();
            $('#shortTextFormGroup').hide();
            $('#QuantityService').val('');
            $('#quantityServiceFormGroup').hide();
            $('#activityUnitFormGroup').hide();
            $('#dpPIRForm').show();
            $('#dpSCTenderCodeForm').hide(); // Tambah Tender Code buat menyembunyikan
        }
    });

    $('#btnSubmit').on('click', function (e) {
        e.preventDefault();

        $(this).css({
            'pointer-events': 'none',
            'opacity': '0.6'
        });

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

        let plantRequired = $("#dpPlantID").val();

        if (!plantRequired) {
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
        let EndUserRequired = $("#dpEndUser").val();

        if (!EndUserRequired) {
            Swal.fire({
                title: 'Error',
                text: 'End User is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }
        let purchasingGroupRequired = $("#dpPurchasingGroup").val();

        if (!purchasingGroupRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Purchasing Group field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isMaterialFilled = false;
        $("input[name='material[]']").each(function () {
            if ($(this).val()) {
                isMaterialFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        let isServiceFilled = false;
        $("input[name='serviceNo[]']").each(function () {
            if ($(this).val()) {
                isServiceFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        if (!isMaterialFilled && !isServiceFilled) {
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

        let GLAccountHeaderRequired = $("#dpGLAccountHeader").val();

        //if (!GLAccountHeaderRequired) {
        //    Swal.fire({
        //        title: 'Error',
        //        text: 'GL Account Header field is required!',
        //        icon: 'error',
        //        confirmButtonText: 'OK'
        //    });

        //    $('#btnSubmit').css({
        //        'pointer-events': 'all',
        //        'opacity': '1'
        //    });

        //    return;
        //}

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
            $.LoadingOverlay("hide"); //Biar loadingnya nggak muncul 20260401
            return;
        }
        //Warning Ifrs16Require harus diisi 20260401
        var accountAssignmentRequired = $("#dpAccountAssigment").val();
        var hasVItemRequired = $("input[name='accountAssignment[]'][value='V']").length > 0;
        var ifrs16ContractNumberRequired = $("#IFRS16ContractNumber").val();
        if ((accountAssignmentRequired === 'V' || hasVItemRequired) && (!ifrs16ContractNumberRequired || !ifrs16ContractNumberRequired.trim())) {
            Swal.fire({
                title: 'Error',
                text: 'IFRS16 Contract Number field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });
            $.LoadingOverlay("hide"); //Biar loadingnya nggak muncul
            return;
        }
        //Disamaiin kaya Draft buat validasi end user 
        let endUserRequired = $("#dpEndUser").val();
        if (!endUserRequired) {
            Swal.fire({
                title: 'Error',
                text: 'End User is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });
            $.LoadingOverlay("hide");
            return;
        }
        //update 05 02 2025
        let selectedEndUser = $("#dpEndUser").select2('data')[0];
        let endUserName = selectedEndUser?.employee_name
            || selectedEndUser?.Employee_Name
            || $("#dpEndUser option:selected").data('employee_name')
            || (selectedEndUser?.text ? selectedEndUser.text.split(' - ').slice(1).join(' - ').trim() : '');
        let endUserAllowed = false;
        $.ajax({
            async: false,
            url: '/EPR/ValidateEndUserAccess',
            type: 'GET',
            data: { fullName: endUserName },
            dataType: 'json',
            success: function (response) {
                if (response && response.Error === false && response.Exists === true) {
                    endUserAllowed = true;
                }
            },
            error: function () {
                endUserAllowed = false;
            }
        });
        if (!endUserAllowed) {
            Swal.fire({
                title: 'Warning',
                html: 'End User tidak terdaftar di UserAccess.<br>Silakan melakukan registrasi akun melalui ORF.',
                icon: 'warning',
                confirmButtonText: 'OK'
            });
            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });
            $.LoadingOverlay("hide");
            return;
        } //end
        //END 20260401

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
        //Menyesuaikan sama editdraft buat rule end user validasi usser access 20260401
        let EUSNEmployee = $("#dpEndUser").val();
        let EURequestName = selectedEndUser?.employee_name
            || selectedEndUser?.Employee_Name
            || $("#dpEndUser option:selected").data('employee_name')
            || (selectedEndUser?.text ? selectedEndUser.text.split(' - ').slice(1).join(' - ').trim() : '');
        let EUEmail = selectedEndUser?.email
            || selectedEndUser?.Email
            || $("#dpEndUser option:selected").data('email');
        let EUDepartementBranch = selectedEndUser?.departement_branch
            || selectedEndUser?.Department_Name
            || $("#dpEndUser option:selected").data('departement_branch');
        let EUBusinessArea = selectedEndUser?.bussiness_area
            || selectedEndUser?.Business_Area
            || $("#dpEndUser option:selected").data('bussiness_area');
        //End User Validation tambahan buat validasi user access 20260401
        let GLAccount = $("#dpGLAccountHeader").val();
        let purchasingGroup = $("#dpPurchasingGroup").val();

        let itemsArray = [];

        $(".itemRowDataSAP").each(function (k, v) {

            if ($(this).find("input[name='accountAssignment[]']").val() == null || $(this).find("input[name='accountAssignment[]']").val() == "") {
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

            if ($(this).find("input[name='itemCategory[]']").val() == null && $(this).find("input[name='itemCategory[]']").val() == '') {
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

            if ($(this).find("input[name='valuationClass[]']").val() == null || $(this).find("input[name='valuationClass[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Valuation Class field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='purchasingOrganization[]']").val() == null || $(this).find("input[name='purchasingOrganization[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Purchasing Organization field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if (($(this).find("input[name='material[]']").val() == null || $(this).find("input[name='material[]']").val() == "") && $(this).find("input[name='itemCategory[]']").val() == "0") {
                Swal.fire({
                    title: 'Error',
                    text: 'Material Master field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if (($(this).find("input[name='serviceNo[]']").val() == null || $(this).find("input[name='serviceNo[]']").val() == "") && $(this).find("input[name='itemCategory[]']").val() == "D") {
                Swal.fire({
                    title: 'Error',
                    text: 'Service Master field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='materialGroup[]']").val() == null || $(this).find("input[name='materialGroup[]']").val() == "") {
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

            if ($(this).find("input[name='unitOfMeasure[]']").val() == null || $(this).find("input[name='unitOfMeasure[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'UOM field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='trackingNumber[]']").val() == null || $(this).find("input[name='trackingNumber[]']").val() == "") {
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

            if ($(this).find("input[name='currency[]']").val() == null || $(this).find("input[name='currency[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Currency field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='grossPrice[]']").val() == null || $(this).find("input[name='grossPrice[]']").val() == "") {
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

            if ($(this).find("input[name='quantity[]']").val() == null || $(this).find("input[name='quantity[]']").val() == "") {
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

            if ($(this).find("input[name='deliveryDate[]']").val() == null || $(this).find("input[name='deliveryDate[]']").val() == "") {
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

            if (($(this).find("input[name='shortText[]']").val() == null || $(this).find("input[name='shortText[]']").val() == "") && $(this).find("input[name='itemCategory[]']").val() == "D") {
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

            if ($(this).find("input[name='itemText[]']").val() == null || $(this).find("input[name='itemText[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Item Text field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='itemDist[]']").val() == null || $(this).find("input[name='itemDist[]']").val() == "" || $(this).find("input[name='itemDist[]']").val() == '[]') {
                Swal.fire({
                    title: 'Error',
                    text: 'Item Dist field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            let id = $(this).find("input[name='id[]']").val();
            let accountAssignment = $(this).find("input[name='accountAssignment[]']").val();
            let itemCategory = $(this).find("input[name='itemCategory[]']").val();
            let portalSequence = $(this).find("input[name='portalSequence[]']").val();
            let material = $(this).find("input[name='material[]']").val();
            let shortText = $(this).find("input[name='shortText[]']").val();
            let descriptionItem = $(this).find("input[name='descriptionItem[]']").val();
            let activityUnit = $(this).find("input[name='activityUnit[]']").val();
            let currency = $(this).find("input[name='currency[]']").val();
            let unitOfMeasure = $(this).find("input[name='unitOfMeasure[]']").val();
            let deliveryDate = $(this).find("input[name='deliveryDate[]']").val();
            let materialGroup = $(this).find("input[name='materialGroup[]']").val();
            let plant = $(this).find("input[name='plant[]']").val();
            let purchasingOrganization = $(this).find("input[name='purchasingOrganization[]']").val();
            let sourceOfSupply = $(this).find("input[name='sourceOfSupply[]']").val();
            let requestedBy = $(this).find("input[name='requestedBy[]']").val();
            let trackingNumber = $(this).find("input[name='trackingNumber[]']").val();
            let serviceNo = $(this).find("input[name='serviceNo[]']").val();
            let quantity = $(this).find("input[name='quantity[]']").val();
            let grossPrice = $(this).find("input[name='grossPrice[]']").val();
            let glAccount = ($(this).find("input[name='glAccount[]']").val() == "" ? GLAccount : $(this).find("input[name='glAccount[]']").val());
            let costCenter = $(this).find("input[name='costCenter[]']").val();
            let order = $(this).find("input[name='order[]']").val();
            let vendorMaterialNumber = $(this).find("input[name='vendorMaterialNumber[]']").val();
            let valuationClass = $(this).find("input[name='valuationClass[]']").val();
            let itemText = $(this).find("input[name='itemText[]']").val();
            let fixedVendor = $(this).find("input[name='fixedVendor[]']").val();
            let wbsElement = $(this).find("input[name='wbsElement[]']").val();
            let quantityService = $(this).find("input[name='quantityService[]']").val();
            let totalPrice = $(this).find("input[name='totalPrice[]']").val();
            let itemNote = $(this).find("input[name='itemNote[]']").val(); // Tambahan Desfara
            let ADDRNUMBER = $(this).find("input[name='addressPoint[]']").val();
            let pir = $(this).find("input[name='pir[]']").val();
            let SCTenderCode = $(this).find("input[name='SCTenderCode[]']").val(); //Tambah Tender Code
            let isDeleted = $(this).find("input[name='isDeleted[]']").val();

            let itemDst = JSON.parse($(this).find("input[name='itemDist[]']").val());
            let arrayItemDst = [];
            if (itemDst.length < 1) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "Item Distribution in item line " + (k + 1) + " is mandatory!",
                    //footer: '<a href="#">Why do I have this issue?</a>'
                })

                return;
            } else {
                $.each(itemDst, function (key, val) {
                    let obj = {
                        Id: 0,
                        PrItemId: 0,
                        ItemNo: (k + 1).toString().padStart(2, '0'),
                        ItemLine: (k + 1).toString().padStart(2, '0'),
                        ItemSerialNo: (val.line + 1).toString().padStart(2, '0'),
                        GLAccountDist: val.glAccount,
                        CostCenterDist: val.costCenter,
                        ProfitCenter: val.profitCenter, //update 09-02-2026
                        BusinessArea: val.businessArea, 
                        COArea: val.coArea, 
                        OrderDist: val.orderIO,
                        WBSDist: val.wbs,
                        QtyDist: val.quantityDiv,
                    };
                    if (itemCategory == "0") {
                        obj.FlagType = "material";
                    } else if (itemCategory == "D") {
                        obj.FlagType = "service";
                    }
                    arrayItemDst.push(obj);
                })
            }
            let item = {
                idItems: 0,
                accountAssignment: accountAssignment,
                itemCategory: itemCategory,
                portalSequence: portalSequence,
                material: material,
                shortText: shortText,
                descriptionItem: descriptionItem,
                activityUnit: activityUnit,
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
                valuationClass: valuationClass,
                itemText: itemText,
                fixedVendor: fixedVendor,
                wbsElement: wbsElement,
                quantityService: quantityService,
                totalPrice: totalPrice,
                itemNote: itemNote, // Tambahan Desfara
                ADDRNUMBER: ADDRNUMBER,
                PIR: pir,
                SCTenderCode: SCTenderCode, //Tambah Tender Code
                IsDeleted: isDeleted,
                ItemDist: arrayItemDst
            };
            itemsArray.push(item);
        });
        //UPDATE 25 01 2026: route CreatePR on increase/deletion, UpdatePRDB otherwise
        let hasIncrease = hasPriceIncrease();
        let hasDeletion = hasDeletedItem();
        let needsApproval = hasIncrease || hasDeletion;
        console.log('hasPriceIncrease:', hasIncrease);
        console.log('hasDeletedItem:', hasDeletion);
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
            items: itemsArray,
            EUSNEmployee: EUSNEmployee,
            EURequestName: EURequestName,
            EUEmail: EUEmail,
            EUDepartementBranch: EUDepartementBranch,
            EUBusinessArea: EUBusinessArea,
            GLAccount: GLAccount
        };


        console.log(uploadedFilenamedb);
        let combinedData = {
            objectData: ObjectData
        };
        console.log(combinedData);

        let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
        let endpointUrl = needsApproval ? '/EPR/CreatePR' : '/EPR/UpdatePRDB';
        $.ajax({
            async: false,
            url: endpointUrl,
            type: 'POST',
            data: JSON.stringify(combinedData),
            accepts: "application/json",
            contentType: "application/json",
            success: function (response) {
                console.log(response)
                if (response.Code == 200) {
                    //UPDATE 25 01 2026: resend to SAP disabled (commented out)
                    if (!needsApproval) {
                        $.ajax({
                            async: false,
                            url: '/EPR/ResendPRtoSAP',
                            type: 'POST',
                            data: JSON.stringify(combinedData),
                            accepts: "application/json",
                            contentType: "application/json",
                            success: function (resendResponse) {
                                console.log(resendResponse);
                                if (resendResponse.Code == 200) {
                                    Swal.fire({
                                        title: 'Success!',
                                        text: resendResponse.Reason,
                                        icon: 'success',
                                        confirmButtonText: 'OK',
                                        allowOutsideClick: false,
                                        allowEscapeKey: false
                                    }).then((result) => {
                                        if (result.isConfirmed) {
                                            window.location.href = purchaseRequestUrl;
                                        }
                                    });
                                } else {
                                    let message = (resendResponse.DataAPI && resendResponse.DataAPI.messageText) ? resendResponse.DataAPI.messageText : "An error occurred!";
                                    Swal.fire('Error', message, 'error');
                                }
                            },
                            error: function (error) {
                                console.log(error);
                                alert("There was an error while sending the request.");
                            }
                        });
                        return;
                    }
                    Swal.fire({
                        title: 'Success!',
                        text: response.Reason,
                        icon: 'success',
                        confirmButtonText: 'OK',
                        allowOutsideClick: false,
                        allowEscapeKey: false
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

    $('#btnSave').on('click', function (e) {
        e.preventDefault();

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

        let plantRequired = $("#dpPlantID").val();

        if (!plantRequired) {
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

        let purchasingGroupRequired = $("#dpPurchasingGroup").val();

        if (!purchasingGroupRequired) {
            Swal.fire({
                title: 'Error',
                text: 'Purchasing Group field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });

            return;
        }

        let isMaterialFilled = false;
        $("input[name='material[]']").each(function () {
            if ($(this).val()) {
                isMaterialFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        let isServiceFilled = false;
        $("input[name='serviceNo[]']").each(function () {
            if ($(this).val()) {
                isServiceFilled = true;
                return false; // breaks out of the .each loop
            }
        });

        if (!isMaterialFilled && !isServiceFilled) {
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

        let GLAccountHeaderRequired = $("#dpGLAccountHeader").val();

        if (!GLAccountHeaderRequired) {
            Swal.fire({
                title: 'Error',
                text: 'GL Account Header field is required!',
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
            $.LoadingOverlay("hide"); //Biar loadingnya nggak muncul 20260401
            return;
        }
        //Disamaiin kaya Draft buat validasi end user 20260401
        let endUserRequired = $("#dpEndUser").val();
        if (!endUserRequired) {
            Swal.fire({
                title: 'Error',
                text: 'End User is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });
            $.LoadingOverlay("hide"); //Biar loadingnya nggak muncul 20260401
            return;
        }
        //End 20260401
        //FAIZ FERNANDA
        var accountAssignmentRequired = $("#dpAccountAssigment").val();
        var hasVItemRequired = $("input[name='accountAssignment[]'][value='V']").length > 0;
        var ifrs16ContractNumberRequired = $("#IFRS16ContractNumber").val();
        if ((accountAssignmentRequired === 'V' || hasVItemRequired) && (!ifrs16ContractNumberRequired || !ifrs16ContractNumberRequired.trim())) {
            Swal.fire({
                title: 'Error',
                text: 'IFRS16 Contract Number field is required!',
                icon: 'error',
                confirmButtonText: 'OK'
            });

            $('#btnSubmit').css({
                'pointer-events': 'all',
                'opacity': '1'
            });
            $.LoadingOverlay("hide"); //Biar loadingnya nggak muncul 20260401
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
        let EUSNEmployee = $("#dpEndUser").val();
        let EURequestName = $("#dpEndUser").select2().find(":selected").data('employee_name');
        let EUEmail = $("#dpEndUser").select2().find(":selected").data("email");;
        let EUDepartementBranch = $("#dpEndUser").select2().find(":selected").data('departement_branch');
        let EUBusinessArea = $("#dpEndUser").select2().find(":selected").data('bussiness_area');
        let GLAccount = $("#dpGLAccountHeader").val();
        let purchasingGroup = $("#dpPurchasingGroup").val();

        let itemsArray = [];

        $(".itemRowDataSAP").each(function (k, v) {

            if ($(this).find("input[name='accountAssignment[]']").val() == null || $(this).find("input[name='accountAssignment[]']").val() == "") {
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

            if ($(this).find("input[name='itemCategory[]']").val() == null && $(this).find("input[name='itemCategory[]']").val() == '') {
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

            if ($(this).find("input[name='valuationClass[]']").val() == null || $(this).find("input[name='valuationClass[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Valuation Class field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='purchasingOrganization[]']").val() == null || $(this).find("input[name='purchasingOrganization[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Purchasing Organization field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if (($(this).find("input[name='material[]']").val() == null || $(this).find("input[name='material[]']").val() == "") && $(this).find("input[name='itemCategory[]']").val() == "0") {
                Swal.fire({
                    title: 'Error',
                    text: 'Material Master field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if (($(this).find("input[name='serviceNo[]']").val() == null || $(this).find("input[name='serviceNo[]']").val() == "") && $(this).find("input[name='itemCategory[]']").val() == "D") {
                Swal.fire({
                    title: 'Error',
                    text: 'Service Master field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='materialGroup[]']").val() == null || $(this).find("input[name='materialGroup[]']").val() == "") {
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

            if ($(this).find("input[name='unitOfMeasure[]']").val() == null || $(this).find("input[name='unitOfMeasure[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'UOM field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='trackingNumber[]']").val() == null || $(this).find("input[name='trackingNumber[]']").val() == "") {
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

            if ($(this).find("input[name='currency[]']").val() == null || $(this).find("input[name='currency[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Currency field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='grossPrice[]']").val() == null || $(this).find("input[name='grossPrice[]']").val() == "") {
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

            if ($(this).find("input[name='quantity[]']").val() == null || $(this).find("input[name='quantity[]']").val() == "") {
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

            if ($(this).find("input[name='deliveryDate[]']").val() == null || $(this).find("input[name='deliveryDate[]']").val() == "") {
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

            if (($(this).find("input[name='shortText[]']").val() == null || $(this).find("input[name='shortText[]']").val() == "") && $(this).find("input[name='itemCategory[]']").val() == "D") {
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

            if ($(this).find("input[name='itemText[]']").val() == null || $(this).find("input[name='itemText[]']").val() == "") {
                Swal.fire({
                    title: 'Error',
                    text: 'Item Text field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            if ($(this).find("input[name='itemDist[]']").val() == null || $(this).find("input[name='itemDist[]']").val() == "" || $(this).find("input[name='itemDist[]']").val() == '[]') {
                Swal.fire({
                    title: 'Error',
                    text: 'Item Dist field is required!',
                    icon: 'error',
                    confirmButtonText: 'OK'
                });

                $('#btnSubmit').css({
                    'pointer-events': 'all',
                    'opacity': '1'
                });

                return;
            }

            let id = $(this).find("input[name='id[]']").val();
            let accountAssignment = $(this).find("input[name='accountAssignment[]']").val();
            let itemCategory = $(this).find("input[name='itemCategory[]']").val();
            let portalSequence = $(this).find("input[name='portalSequence[]']").val();
            let material = $(this).find("input[name='material[]']").val();
            let shortText = $(this).find("input[name='shortText[]']").val();
            let descriptionItem = $(this).find("input[name='descriptionItem[]']").val();
            let activityUnit = $(this).find("input[name='activityUnit[]']").val();
            let currency = $(this).find("input[name='currency[]']").val();
            let unitOfMeasure = $(this).find("input[name='unitOfMeasure[]']").val();
            let deliveryDate = $(this).find("input[name='deliveryDate[]']").val();
            let materialGroup = $(this).find("input[name='materialGroup[]']").val();
            let plant = $(this).find("input[name='plant[]']").val();
            let purchasingOrganization = $(this).find("input[name='purchasingOrganization[]']").val();
            let sourceOfSupply = $(this).find("input[name='sourceOfSupply[]']").val();
            let requestedBy = $(this).find("input[name='requestedBy[]']").val();
            let trackingNumber = $(this).find("input[name='trackingNumber[]']").val();
            let serviceNo = $(this).find("input[name='serviceNo[]']").val();
            let quantity = $(this).find("input[name='quantity[]']").val();
            let grossPrice = $(this).find("input[name='grossPrice[]']").val();
            let glAccount = ($(this).find("input[name='glAccount[]']").val() == "" ? GLAccount : $(this).find("input[name='glAccount[]']").val());
            let costCenter = $(this).find("input[name='costCenter[]']").val();
            let order = $(this).find("input[name='order[]']").val();
            let vendorMaterialNumber = $(this).find("input[name='vendorMaterialNumber[]']").val();
            let valuationClass = $(this).find("input[name='valuationClass[]']").val();
            let itemText = $(this).find("input[name='itemText[]']").val();
            let fixedVendor = $(this).find("input[name='fixedVendor[]']").val();
            let wbsElement = $(this).find("input[name='wbsElement[]']").val();
            let quantityService = $(this).find("input[name='quantityService[]']").val();
            let totalPrice = $(this).find("input[name='totalPrice[]']").val();
            let itemNote = $(this).find("input[name='itemNote[]']").val(); // Tambahan Desfara
            let ADDRNUMBER = $(this).find("input[name='addressPoint[]']").val();
            let pir = $(this).find("input[name='pir[]']").val();
            let SCTenderCode = $(this).find("input[name='SCTenderCode[]']").val(); //Tambah Tender Code
            let isDeleted = $(this).find("input[name='isDeleted[]']").val();

            let itemDst = JSON.parse($(this).find("input[name='itemDist[]']").val());
            let arrayItemDst = [];
            if (itemDst.length < 1) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: "Item Distribution in item line " + (k + 1) + " is mandatory!",
                    //footer: '<a href="#">Why do I have this issue?</a>'
                })

                return;
            } else {
                $.each(itemDst, function (key, val) {
                    let obj = {
                        Id: 0,
                        PrItemId: 0,
                        ItemNo: (k + 1).toString().padStart(2, '0'),
                        ItemLine: (k + 1).toString().padStart(2, '0'),
                        ItemSerialNo: (val.line + 1).toString().padStart(2, '0'),
                        GLAccountDist: val.glAccount,
                        CostCenterDist: val.costCenter,
                        ProfitCenter: val.profitCenter, //update 09-02-2026
                        BusinessArea: val.businessArea, 
                        COArea: val.coArea, 
                        OrderDist: val.orderIO,
                        WBSDist: val.wbs,
                        QtyDist: val.quantityDiv,
                    };
                    if (itemCategory == "0") {
                        obj.FlagType = "material";
                    } else if (itemCategory == "D") {
                        obj.FlagType = "service";
                    }
                    arrayItemDst.push(obj);
                })
            }
            let item = {
                idItems: 0,
                accountAssignment: accountAssignment,
                itemCategory: itemCategory,
                portalSequence: portalSequence,
                material: material,
                shortText: shortText,
                descriptionItem: descriptionItem,
                activityUnit: activityUnit,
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
                valuationClass: valuationClass,
                itemText: itemText,
                fixedVendor: fixedVendor,
                wbsElement: wbsElement,
                quantityService: quantityService,
                totalPrice: totalPrice,
                itemNote: itemNote, // Tambahan Desfara
                ADDRNUMBER: ADDRNUMBER,
                PIR: pir,
                SCTenderCode: SCTenderCode, //Tambah Tender Code
                IsDeleted: isDeleted,
                ItemDist: arrayItemDst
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
            TotalLine: itemsArray.length,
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
            items: itemsArray,
            EUSNEmployee: EUSNEmployee,
            EURequestName: EURequestName,
            EUEmail: EUEmail,
            EUDepartementBranch: EUDepartementBranch,
            EUBusinessArea: EUBusinessArea,
            GLAccount: GLAccount
        };

        let combinedData = {
            objectData: ObjectData
        };
        console.log(combinedData);

        let purchaseRequestUrl = $('#purchaseRequestData').data('purchase-request-url');
        $.ajax({
            async: false,
            url: '/EPR/UpdatePRSAP',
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
                        confirmButtonText: 'OK',
                        allowOutsideClick: false,
                        allowEscapeKey: false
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

    var cleaveQuantityDiv = new Cleave('#QuantityDiv', {
        numeral: true,
        numeralThousandsGroupStyle: 'thousand'
    });

    $('#myModalPlace').on('hidden.bs.modal', function (e) {
        // do something...
        ItemDist = [];
        $('#TotalItemDist').val(0);
    });
});

function getRawValue(formattedValue) {
    return parseFloat(formattedValue.replace(/,/g, ''));
}

function hasPriceIncrease() {
    //UPDATE 25 01 2026: detect price increase and log comparison values
    var hasIncrease = false;
    $(".itemRowDataSAP").each(function () {
        var $row = $(this);
        var isDeleted = ($row.find("input[name='isDeleted[]']").val() || "").toLowerCase() === "true";
        if (isDeleted) {
            console.log('price check skip (deleted)', {
                grossPrice: $row.find("input[name='grossPrice[]']").val() || "",
                originalGrossPrice: $row.find("input[name='originalGrossPrice[]']").val() || "",
                totalPrice: $row.find("input[name='totalPrice[]']").val() || "",
                originalTotalPrice: $row.find("input[name='originalTotalPrice[]']").val() || ""
            });
            return;
        }

        var grossPrice = getRawValue($row.find("input[name='grossPrice[]']").val() || "0") || 0;
        var originalGrossPrice = getRawValue($row.find("input[name='originalGrossPrice[]']").val() || $row.find("input[name='grossPrice[]']").val() || "0") || 0;
        var totalPrice = getRawValue($row.find("input[name='totalPrice[]']").val() || "0") || 0;
        var originalTotalPrice = getRawValue($row.find("input[name='originalTotalPrice[]']").val() || $row.find("input[name='totalPrice[]']").val() || "0") || 0;

        console.log('price check row', {
            grossPrice: grossPrice,
            originalGrossPrice: originalGrossPrice,
            totalPrice: totalPrice,
            originalTotalPrice: originalTotalPrice
        });

        if (grossPrice > originalGrossPrice || totalPrice > originalTotalPrice) {
            hasIncrease = true;
            return false;
        }
    });

    return hasIncrease;
}

function hasDeletedItem() {
    //UPDATE 25 01 2026: detect deleted items
    var hasDeletion = false;
    $(".itemRowDataSAP").each(function () {
        var $row = $(this);
        var isDeleted = ($row.find("input[name='isDeleted[]']").val() || "").toLowerCase() === "true";
        if (isDeleted) {
            hasDeletion = true;
            return false;
        }
    });

    return hasDeletion;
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
