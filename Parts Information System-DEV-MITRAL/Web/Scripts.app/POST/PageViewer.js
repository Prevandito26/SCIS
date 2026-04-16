var check = `<span class="fa fa-check-circle text-primary"></span>`;
var uncheck = `<span class="fa fa-minus-circle text-disabled"></span>`;
var uploadInProgress = `<span class="fa fa-check-circle text-warning"></span>`;
var uploadInDone = `<span class="fa fa-check-circle text-primary"></span>`;
var current = `<span class="fa fa-map-marker-alt text-danger fa-spinner fa-pulse"></span>`;
var attachmentBast = `<a href='#' onClick="InitModalUploadBast()"><span class="fa fa-paperclip"></span></a>`;
var attachmentInvoice = `<a href='#' onClick="InitModalUploadInvoice()"><span class="fa fa-paperclip"></span></a>`
InitDateRange();
var selected = "PO Number";
$("#SearchInput").show();
$("#SearchInputDate").hide();
function setValueTitle(name) {
    $("#search-by-text").html(name);
    $("#SearchInput").show();
    $("#SearchInputDate").hide();
    $("#SearchInput").val('')
    $("#SearchInputDate").val('')
    selected = name;
    if (name === "PR Number" || name === "PO Number" || name === "Vendor Name" || name === "Requestor By") {
        $("#SearchInput").show();
        $("#SearchInputDate").hide();
    } else if (name === "PO Date") {
        $("#SearchInput").hide();
        $("#SearchInputDate").show();
    } else {
        $("#SearchInput").show();
        $("#SearchInputDate").show();
    }
}
function InitDateRange() {
    $('#SearchInputDate').datepicker({
        format: 'yyyy-mm-dd',
        autoclose: true,
        clearBtn: true,
        orientation: "bottom"
    });
}
function SubmitSearch() {   
    var name = selected;
    GetPObyPONumber(name,0,10);
}
function LoadMore() {
    var name = selected;
    var offset = $('#offset').text();
    var fetch = $('#fetch').text();

    GetPObyPONumber(name, Number(offset) , Number(fetch) + 10);
}
function GetPObyPONumber(name,offset,fetch) {
    var txtinput = ''
    if (name === "PR Number" || name === "PO Number" || name === "Vendor Name" || name === "Requestor By") {
        txtinput = $('#SearchInput').val();
    }
    else if (name === "PO Date") {
        txtinput = $('#SearchInputDate').val();
    }
  
    $("#tblViewer table").remove();  
    $('#offset').text(offset);
    $('#fetch').text(fetch);
    var viewdatahtml = '';
            var parent = document.getElementById('tblViewer');
            $.ajax({
                type: 'GET',
                url: "/POST/GetPOByPRNoPageViewer",
                data: { search: txtinput, typename: name,offset: offset, fetch: fetch },
                datatype: 'json'
            })
                .done(function (res) {
                    $('#countdata').text(res.total.Total);
                    if (res.length == 0) {
                        $('#result-none').show();
                        $('#showdata').hide();
                    }
                    else {
                        $('#result-none').hide();
                        $('#showdata').show();
                    }
                   
                    for (var i = 0; i < res.rows.length; i++) {
                        viewdatahtml += "<table  id ='tbl" + res.rows[i].PO_No + "' class='table table-bordered'>";
                        viewdatahtml += "<tr>";
                        viewdatahtml += "<th rowspan='2' style='width: 40px;background-color:#000000b0; color:white'> <div style='text-align: center;'></th>";
                        viewdatahtml += "<th rowspan='2' style='vertical-align: middle; text-align:center; background-color:#000000b0; color:white'>PO No</th>";
                        viewdatahtml += "<th rowspan='2' style='vertical-align: middle; text-align:center; background-color:#000000b0; color:white'>PR No</th>";
                        viewdatahtml += "<th rowspan='2' style='vertical-align: middle; text-align:center; background-color:#000000b0; color:white'>Vendor Name</th>";
                        viewdatahtml += "<th rowspan='2' style='vertical-align: middle; text-align:center; background-color:#000000b0; color:white'>PO Date</th>";
                        viewdatahtml += "<th rowspan='2' style='vertical-align: middle; text-align:center; background-color:#000000b0; color:white'>Delivery Date</th>";
                        viewdatahtml += "<th rowspan='2' style='vertical-align: middle; text-align:center; background-color:#000000b0; color:white'>Shipment</th>";
                        viewdatahtml += "<th colspan='8' style='background-color:#000000b0; color:white'> <div style='text-align: center;'>PO Status</div></th>";
                        viewdatahtml += "</tr>";

                        viewdatahtml += "<tr>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white'>Confirmation</th>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white''>Processing</th>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white''>Delivering</th>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white''>BAST</th>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white''>GR/SA</th>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white''>Invoice Submit</th>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white''>Invoice Posted</th>";
                        viewdatahtml += "<th style='text-align: center;background-color:#000000b0; color:white''>Invoice Paid</th>";
                        viewdatahtml += "</tr>";
                                       
                        viewdatahtml += "<tr onclick =\"ViewDetail('" + res.rows[i].PO_No + "','" + i + "','" + name + "','tbl" + res.rows[i].PO_No + "','" + res.rows[i].Shipment + "')\">";  
                        viewdatahtml += "<td class ='fas fa-sort' style ='margin: 15px;' ></td>";
                        viewdatahtml += "<td id ='valPO' class ='text-wrap'>" + nl2br(res.rows[i].PO_No,'') + "</td>";
                        viewdatahtml += "<td class ='text-wrap'>" + nl2br(res.rows[i].PR_Number, '') + "</td>";
                        viewdatahtml += "<td class ='text-wrap'>" + nl2br(res.rows[i].VendorName, '') + "</td>";
                        viewdatahtml += "<td class ='text-wrap'>" + nl2br(res.rows[i].PO_Date, '') + "</td>";
                        viewdatahtml += "<td class ='text-wrap'>" + nl2br(res.rows[i].Delivery_Date, '') + "</td>";
                        viewdatahtml += "<td class ='text-wrap'>" + nl2br(res.rows[i].Shipment, '') + "</td>";

                        var checklistConfirmation = GetProcessFlowChecklistConfirmation(res.rows[i].Confirmation);
                        var checklistProcessing = GetProcessFlowChecklistProcessing(res.rows[i].Processing);
                        var checklistDelivering = GetDeliveryFlowChecklist(res.rows[i].Delivering, res.rows[i].POType, res.rows[i].TotalNotComplete, res.rows[i].TotalComplete, res.rows[i].TotalPOD, res.rows[i].TotalNotPOD);
                        var checklistBAST = GetProcessFlowChecklistBast(res.rows[i].POType, res.rows[i].CountHasUploadedBAST, res.rows[i].CountNotUploadedBAST);
                        var checklistGRSA = GetProcessFlowChecklistGRSA(res.rows[i].TotalHasGR, res.rows[i].TotalNotGR);
                        var checklistInvoice = GetProcessFlowChecklistInvoice(res.rows[i].CountHasUploadedInvoice, res.rows[i].CountNotUploadedInvoice);
                        var checklistInvoiceSAP = GetProcessFlowChecklistInvoiceSAP(res.rows[i].CountPOSTINGSAP);
                        var checklistInvoicePAID = GetProcessFlowChecklistPaidPO(res.rows[i].PAID);

                        viewdatahtml += "<td style='text-align: center;'>" + checklistConfirmation + "</td>";
                        viewdatahtml += "<td style='text-align: center;'>" + checklistProcessing + "</td>";                       
                        viewdatahtml += "<td style='text-align: center;'>" + checklistDelivering + "</td>";
                        viewdatahtml += "<td style='text-align: center;'>" + checklistBAST + "</td>";
                        viewdatahtml += "<td style='text-align: center;'>" + checklistGRSA + "</td>";
                        viewdatahtml += "<td style='text-align: center;'>" + checklistInvoice + "</td>";
                        viewdatahtml += "<td style='text-align: center;'>" + checklistInvoiceSAP + "</td>";
                        viewdatahtml += "<td style='text-align: center;'>" + checklistInvoicePAID + "</td>";
                        viewdatahtml += "</tr>";
                        
                      
                        viewdatahtml += "</table>";                       
                        viewdatahtml += "<table class='table table-bordered'>";
                    }

                    viewdatahtml += "</table>";
                    parent.insertAdjacentHTML('beforeend', viewdatahtml);
                })
            
}
function ViewDetail(Po_No, target, typename,idtr,shipment) {  
 
    if ($("#child" + idtr +" td ").length > 0) {
        $("#child" + idtr +" td").remove()
        return;
    }
    var viewdatahtml = '';
    
    $.ajax({
        type: 'GET',
        url: "/POST/GetPOByPRNoPageViewerDetail",
        data: { search: Po_No, typename: typename },
        datatype: 'json',

    })
        .done(function (data) {
            if (data.result.length > 0) {
                var parent = document.getElementById(idtr);             
                viewdatahtml += "<tr id = 'child" + idtr +"' >";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da'>No</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da' colspan='3'>Item</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da'>Qty</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da'>Status Delivery PO by Vendor</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da'>ATA By Vendor</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da'>Delivery Point</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da' colspan='4'>End Destination</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da'>Shipment No</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da'>Tracking By CKB</td>";
                viewdatahtml += "<td style='text-align: center;font-weight: bold;background-color:#ced4da' colspan='2'>Delivery Cost</td>";
                viewdatahtml += "</tr>";
              
                for (var i = 0; i < data.result.length; i++) {         
                    viewdatahtml += "<tr id ='child" + idtr +"' >";
                    viewdatahtml += "<td style='text-align: center;'>" + (i + 1) + "</td>";
                    viewdatahtml += "<td style='text-align: center;' colspan='3' class ='text-wrap'>" + nl2br(data.result[i].item, '') + "</td>";
                    viewdatahtml += "<td style='text-align: center;' class ='text-wrap'>" + nl2br(data.result[i].qty, '') + "</td>";
                    viewdatahtml += "<td style='text-align: center;' class ='text-wrap'>" + nl2br(data.result[i].status, '') + "</td>";
                    viewdatahtml += "<td style='text-align: center;' class ='text-wrap'>" + nl2br(data.result[i].ATA, '') + "</td>";
                    viewdatahtml += "<td style='text-align: center;' class ='text-wrap'>" + nl2br(data.result[i].deliverypoint, '') + "</td>";                  
                    viewdatahtml += "<td style='text-align: center;' colspan='4' class ='text-wrap'>" + nl2br(data.result[i].destination, '') + "</td>";
                    viewdatahtml += "<td style='text-align: center;' class ='text-wrap'></td>";
                    if (shipment == 'CKB') {
                        viewdatahtml += "<td style='text-align: center;' class ='text-wrap'><a href='https://webbooking.ckb.co.id/' target='_blank'>Web Booking CKB</a></td>";
                    }
                    else {
                        viewdatahtml += "<td style='text-align: center;' colspan='2' class ='text-wrap'></td>";
                    }
                   
                    viewdatahtml += "<td style='text-align: center;' colspan='2' class ='text-wrap'>" + nl2br(data.result[i].deliverycost, '') + "</td>";
                    viewdatahtml += "</tr>";
                  
                    
                }
              
                parent.insertAdjacentHTML('beforeend', viewdatahtml);
                
            }
                  
        });
}


function nl2br(str, isXhtml) {
    var breakTag = (isXhtml || typeof isXhtml === 'undefined') ? '<br />' : '<br>';
    return (str + '').replace(/([^>\r\n]?)(\r\n|\n\r|\r|\n)/g, '$1' + breakTag + '$2');
}

function GetProcessFlowChecklistConfirmation(row) {
    var checks = `<span class="fa fa-check-circle text-primary"></span>`;
    if (row == 'current') {
        return current;
    }
    else if (row == 'check') {
        return checks;
    }
    else if (row == 'uncheck') {
        return uncheck;
    }
    else {
        return uncheck;
    }
}

function GetProcessFlowChecklistProcessing(row) {   
    var check = `<span class="fa fa-check-circle text-primary"></span>`;

    if (row == 'current') {
        return current;
    }
    else if (row == 'check') {
        return check;
    }
    else if (row == 'uncheck') {
        return uncheck;
    }
    else {
        return uncheck;
    }
}

function GetDeliveryFlowChecklist(row, POType, TotalNotComplete, TotalComplete, TotalPOD, TotalNotPOD) {
    var check = `<span data-toggle="tooltip" data-placement="right" title="-" class="fa fa-check-circle text-primary"></span>`;

    var PartialInProgress = `<span class="fa fa-check-circle text-warning"></span>`;
    var CurrentProgress = `<span class="fa fa-minus-circle text-disabled"></span>`;
    var Running = `<span class="fa fa-map-marker-alt text-success fa-spinner fa-pulse"></span>`;

    if (POType == "D") {
        if (row == 'running') {
            if (TotalComplete > 0 && TotalNotComplete > 0)
                return PartialInProgress
            else if (TotalComplete > 0 && TotalNotComplete == 0) {
                return '<span>' + check + '</span>';
            }
            else
                return Running
        }
        else if (row == 'check') {
            return '<span>' + check + '</span>';
        }
        else
            return CurrentProgress;  
    } else {
        if (row == 'running') {
            if (TotalNotPOD > 0 && TotalPOD == 0)
                return Running
            else if (TotalNotPOD == 0 && TotalPOD > 0) {
                return '<span>' + check + '</span>';
            }
            else
                return PartialInProgress
        }
        else if (row == 'check') {
            return '<span>' + check + '</span>';
        }
        else
            return CurrentProgress;
    }
}


function GetProcessFlowChecklistBast(POType, CountHasUploadedBAST, CountNotUploadedBAST) {
    if (POType == "D") {
        if (CountHasUploadedBAST == 0) {
            return uncheck;
        }
        else if (CountNotUploadedBAST == 0) {
            return '<span class="showUploadedBAST">' + uploadInDone + '</span>';//attachmentInvoice;
        }
        else {
            return '<span class="showUploadedBAST">' + uploadInProgress + '</span>';
        }


    }
    else {
        if (CountHasUploadedBAST == 0) {
            return uncheck;
        }
        else if (CountNotUploadedBAST == 0) {
            return '<span class="showUploadedBAST">' + uploadInDone + '</span>';//attachmentInvoice;
        }
        else {
            return '<span class="showUploadedBAST">' + uploadInProgress + '</span>';
        }
    }
}

function GetProcessFlowChecklistGRSA(TotalHasGR, TotalNotGR) {
   
    if (TotalHasGR == 0) {
        return uncheck;
    }
    else if (TotalNotGR <= 0) {
        return '<span class="">' + uploadInDone + '</span>';//attachmentInvoice;
    }
    else {
        return '<span class="">' + uploadInProgress + '</span>';
    }
}

function GetProcessFlowChecklistInvoice(CountHasUploadedInvoice, CountNotUploadedInvoice) {
    
    if (CountHasUploadedInvoice == 0) {
        return uncheck;
    }
    else if (CountNotUploadedInvoice == 0) {
        return '<span>' + uploadInDone + '</span>';//attachmentInvoice;
    }
    else {
        return '<span>' + uploadInProgress + '</span>';
    }
}

function GetProcessFlowChecklistInvoiceSAP(CountPOSTINGSAP) {
  
    if (CountPOSTINGSAP == 0) {
        return uncheck;
    }
    else if (CountPOSTINGSAP > 0) {
        return '<span class="showUploadedInvoice">' + uploadInDone + '</span>';
    }
}

function GetProcessFlowChecklistPaidPO(PAID) {

    if (PAID == 'current') {
        return uploadInProgress;
    }
    else if (PAID == 'check') {
        return uploadInDone;
    }
    else if (PAID == 'uncheck') {
        return uncheck;
    }
    else {
        return uncheck;
    }
}