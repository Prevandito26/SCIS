var $tableShipmentDhlForm = $("#tableShipmentDhlForm");
var $tableAddCargo = $("#tableAddCargo");

var $AllowDelete = $("#AllowDelete").val();
var $AllowUpdate = $("#AllowUpdate").val();
var $inpCrudMode = $("#inpCrudMode").val();

var $form = $("#formRequest");
var consignee_list = [],
  notify_list = [],
  ciplno_list = [];

var inpTypeRate = "";

var dataService;

$(".calFlightCl").click(function () {
  $("#inpDateTimePickup").focus();
});
$("#inpDateTimePickup").datepicker({
  format: "dd M yyyy",
});

//lingga
$(function () {
  // #region Table Cargo

  //initForm();

  setForm(AwbId);
  setAccountNumber();
  setReceipentCountry();
  setShipperCountry();
  setRate();

  var tableShipmentDhlForm = [
    [
      {
        field: "",
        title: "NO",
        rowspan: 2,
        align: "center",
        formatter: runningFormatterNoPaging,
      },
      {
        field: "Id",
        title: "ACTION",
        align: "center",
        rowspan: 2,
        events: window.operateEvents,
        formatter: function (data, row, index) {
          if ($inpCrudMode != "R") {
            var divOpen = "<div class='flex gap-x-1.5 items-center'>";
            btnEditGroup = "";
            btnEdit =
              "<button type='button' class='btn-action btn-amber editPackagesItem with-tooltip' type='button' data-toggle='modal' data-target='#ModalUpdatePackages' value='Edit' tooltip-data='Edit'><i class='fa-solid fa-pen-to-square'></i></button>";
            divClose = "</div>";
            htm = [divOpen, btnEditGroup, btnEdit, divClose];
            return htm.join(" ");
          }
      
        },
      },
      {
        field: "IdCipl",
        rowspan: 2,
        visible: false,
      },
      {
        field: "CiplNo",
        title: "CIPL NO",
        rowspan: 2,
        halign: "center",
        align: "left",
        sortable: true,
      },
      {
        field: "CaseNumber",
        title: "CASE NUMBER",
        rowspan: 2,
        align: "center",
        sortable: true,
        formatter: function (data, row, index) {
          if (data !== "") {
            return data;
          }
          return "-";
        },
      },
      {
        field: "Qty",
        title: "Quantity",
        rowspan: 2,
        align: "center",
        sortable: true,
        formatter: function (data, row, index) {
          if (data !== "") {
            return data;
          }
          return "0";
        },
      },
      {
        field: "dimension",
        title: "DIMENTION (In CM)",
        colspan: 3,
        halign: "center",
        align: "right",
        sortable: true,
        formatter: currencyFormatter,
      },
      {
        field: "Volume",
        title: "VOLUME (m3)",
        rowspan: 2,
        halign: "center",
        align: "right",
        sortable: true,
        //formatter: currencyFormatter
      },
      {
        field: "Weight",
        title: "WEIGHT (KGS)",
        rowspan: 2,
        halign: "center",
        align: "right",
        sortable: true,
        formatter: currencyFormatter,
      },
      {
        field: "Insured",
        title: "INSURED",
        rowspan: 2,
        halign: "center",
        align: "right",
        sortable: true,
        formatter: currencyFormatter,
      },
      {
        field: "CustReferences",
        title: "CUSTOMER REFERENCE",
        rowspan: 2,
        halign: "center",
        align: "right",
        sortable: true,
      },
    ],
    [
      {
        field: "Length",
        title: "LENGTH",
        halign: "center",
        align: "right",
        sortable: true,
      },
      {
        field: "Width",
        title: "WIDTH",
        halign: "center",
        align: "right",
        sortable: true,
      },
      {
        field: "Height",
        title: "HEIGHT",
        halign: "center",
        align: "right",
        sortable: true,
      },
    ],
  ];

  $tableShipmentDhlForm.bootstrapTable({
    columns: tableShipmentDhlForm,
    url: "/EMCS/GetCiplDhlListItem",
    cache: false,
    sidePagination: "client",
    pagination: false,
    search: false,
    queryParams: function (params) {
      var AwbId = $("#AwbId").val();
      return { AwbId: AwbId };
    },
    striped: false,
    clickToSelect: true,
    reorderableColumns: true,
    responseHandler: function (resp) {
      var data = {};
      $.map(resp, function (value, key) {
        data[value.Key] = value.Value;
      });
      return data.rows;
    },
    toolbar: ".toolbar",
    toolbarAlign: "left",
    onClickRow: selectRow,
    showColumns: true,
    showRefresh: true,
    smartDisplay: false,
    pageSize: "10",
    loadingFontSize: "16px",
    icons: {
      paginationSwitchDown: "fa-solid fa-circle-arrow-down",
      paginationSwitchUp: "fa-solid fa-circle-arrow-up",
      refresh: "fa-solid fa-arrows-rotate",
      toggleOff: "fa-solid fa-toggle-off",
      toggleOn: "fa-solid fa-toggle-on",
      columns: "fa-solid fa-table-columns",
      fullscreen: "fa-solid fa-maximize",
      detailOpen: "fa-solid fa-plus",
      detailClose: "fa-solid fa-minus",
    },
    paginationPreText: "<i class=\"fa fa-play fa-rotate-180\"></i>",
    paginationNextText: "<i class=\"fa fa-play\"></i>",
    formatNoMatches: function () {
      return '<span class="noMatches">No Item Found</span>';
    },
  });
});
//lingga
function setAccountNumber() {
  $.ajax({
    url: "/emcs/GetAccountNumber",
    success: function (data) {
      var account = new Array();
      $.each(data.data, function (index, element) {
        account.push({ id: element.AccountNumber, text: element.AccountNumber + " - " + element.AccountName });
      });
      $("#inpAccountNumber").select2({
        data: account,
        width: "100%",
        placeholder: "Please Select Account Number",
      });

      if (AwbId == 0) {
        $("#inpAccountNumber").val(null).trigger("change");
      }
    },
  });
}
//lingga
function setReceipentCountry() {
  $.ajax({
    url: "/emcs/GetReceipentCountry",
    success: function (data) {
      var country = new Array();
      $.each(data.data, function (index, element) {
        country.push({ id: element.CountryCode, text: element.CountryCode + " - " + element.Description });
      });
      $("#inpRCountry").select2({
        data: country,
        width: "100%",
        placeholder: "Please Select Country",
      });
      if (AwbId == 0) {
        $("#inpRCountry").val(null).trigger("change");
      }
    },
  });
}


//lingga

function setRate() {
  $.ajax({
    type: "POST",
    url: "/EMCS/GetRateList",
    data: {
      AwbId: $("#AwbId").val(),
    },
    success: function (data) {
      var text = "";
      var textRow = "";
      var totalAmount = 0;
      if (data.length > 0) {
        var a = 1;
        text = text + "<div class='form-group'>";
        for (i = 0; i < data.length; i++) {
          totalAmount = totalAmount + data[i].ChargeAmount;
        }
        for (i = 0; i < data.length; i++) {
          textRow = textRow + "<tr>";
          textRow = textRow + "<td style='text-align:center;'>";
          textRow = textRow + data[i].ChargeType;
          textRow = textRow + "</td>";
          textRow = textRow + "<td style='text-align:center;'>";
          textRow = textRow + currencyFormatter(data[i].ChargeAmount);
          textRow = textRow + "</td>";
          textRow = textRow + "</tr>";
        }
        text = text + "<hr style='width:90%'>";
        text = text + "<center>";
        text = text + "<label class='control-label'>Service type : " + data[0].ServiceType + "</label> <br>";
        //text = text + "<label class='control-label col-lg-12 col-xs-12'>Service type : " + data[i].Type + "</label> <br>";
        text =
          text + "<label class='control-label col-lg-12 col-xs-12'>Total Nett : " + currencyFormatter(totalAmount) + " IDR</label> <br>";
        text = text + "<table class='table table-bordered' style='width:60%'>";
        text = text + "<thead>";
        text = text + "<tr>";
        text = text + "<th style='text-align:center;'>";
        text = text + "Charge Type";
        text = text + "</th>";
        text = text + "<th style='text-align:center;'>";
        text = text + "Charge Amount";
        text = text + "</th>";
        text = text + "</tr>";
        text = text + "</thead>";
        text = text + "<tbody>";
        text = text + textRow;
        text = text + "</tbody>";
        text = text + "</table>";
        text = text + "</center >";
        text = text + "<hr style='width:90%'>";
        text = text + "</div>";
        $("#RequestRate").append(text);
      }
    },
  });
}

//lingga
function setShipperCountry() {
  $.ajax({
    url: "/emcs/GetReceipentCountry",
    success: function (data) {
      var country = new Array();
      $.each(data.data, function (index, element) {
        country.push({ id: element.CountryCode, text: element.CountryCode + " - " + element.Description });
      });
      $("#inpSCountry").select2({
        data: country,
        width: "100%",
        placeholder: "Please Select Country",
      });
      if (AwbId == 0) {
        $("#inpSCountry").val(null).trigger("change");
      }
    },
  });
}
//lingga
function SumColliesItem() {
  var SumCollies = 0;
  //var table = $tableShipmentDhlForm.bootstrapTable('getData');
  var data = selectedCiplCategory($tableShipmentDhlForm);
  $.map(data, function (elm, idx) {
    SumCollies = SumCollies + parseInt(elm.Qty);
  });

  $("#inpTotalPackage").val(SumCollies);
}
//lingga
function GetPackagesItem() {
  var table;
  $.ajax({
    url: "/emcs/GetDhlPackagesItem",
    type: "POST",
    data: {
      AwbId: $("#AwbId").val(),
    },
    async: false,
    cache: false,
    success: function (data) {
      if (data.length > 0) {
        table = data;
      }
    },
  });

  return table;
}

//lingga
function GetTotalHeader() {
  $.ajax({
    url: "/emcs/GetTotalHeader",
    type: "POST",
    data: {
      AwbId: $("#AwbId").val(),
    },
    async: false,
    cache: false,
    success: function (data) {
      if (data.length > 0) {
        $("#inpTotalUnitPrice").val(data[0].TotalUnitPrice);
        $("#inpTotalQuantity").val(data[0].TotalQuantity);
        $("#inpCurrency").val(data[0].Currency);
        $("#inpPaymentInfo").val(data[0].IncoTerm);
        $("#inpDescription").val(data[0].Category + " - " + data[0].CategoriItem);
      }
    },
  });
}
//lingga
function selectedCiplCategory(table) {
  return $.map(table.bootstrapTable("getData"), function (row) {
    return row;
  });
}
//lingga
$("#div-radio-pic span").on("click", function () {
  var a = "A";
  var sel = $(this).data("value");
  var tog = $(this).data("toggle");
  var active = $(this).data("active");
  var classes = "btn-default btn-primary btn-success btn-info btn-warning btn-danger btn-link";
  var notactive = $(this).data("notactive-notify");
  $("#" + tog).val(sel);

  if (sel === "L") {
    $('span[data-toggle="' + tog + '"]')
      .not('[data-value="' + sel + '"]')
      .removeClass("active " + classes)
      .addClass("notactive-pic " + notactive);
    $('span[data-toggle="' + tog + '"][data-value="' + sel + '"]')
      .removeClass("notactive-pic " + classes)
      .addClass("active-notify " + active);
    $("#inpPickupPICName").val($("#inpSPersonName").val());
    $("#inpPickupAddress").val($("#inpSAddress").val());
    $("#inpPhoneNumberPIC").val($("#inpSPhoneNumber").val());
    $("#inpEmailPIC").val($("#inpSEmail").val());
  } else if (sel === "D") {
    $('span[data-toggle="' + tog + '"]')
      .not('[data-value="' + sel + '"]')
      .removeClass("active " + classes)
      .addClass("notactive-pic " + notactive);
    $('span[data-toggle="' + tog + '"][data-value="' + sel + '"]')
      .removeClass("notactive-pic " + classes)
      .addClass("active-pic " + active);
    $("#inpPickupPICName").val(null);
    $("#inpPickupAddress").val(null);
    $("#inpPhoneNumberPIC").val(null);
    $("#inpEmailPIC").val(null);
  }
});

function getTotalData() {
  var IdCargo = $("#CargoID").val();
  $.get(myApp.fullPath + "EMCS/GetTotalDataCargo/" + IdCargo, function (resp) {
    var data = {};
    $.map(resp, function (value, key) {
      data[value.Key] = value.Value;
    });
    $("#inpTotalPackageCl").val(formatCurrency(data.totalPackage, ".", ",", 2));
    $("#inpTotalGrossWeightCl").val(formatCurrency(data.totalGrossWeight, ".", ",", 2));
    $("#inpTotalNetWeightCl").val(formatCurrency(data.totalNetWeight, ".", ",", 2));
    $("#inpTotalVolumeCl").val(data.totalVolume);
  });
}

// #region Btn Action
//Lingga
$(".btnAddCIPL").on("click", function () {
  var AwbId = $("#AwbId").val() ? $("#AwbId").val() : "0";
  AwbId = post_insert_dhl_normal("Draft", AwbId);
  //$(".linkCreateCipl").attr("href", "/EMCS/CreateDhlCiplItem/?Id=" + AwbId).trigger("click");

  $tableShipmentDhlForm.bootstrapTable("refresh");
  $tableShipmentDhlForm.on("load-success.bs.table", function () {
    SumColliesItem();
    GetTotalHeader();
    $(".btnCheckRate").prop("disabled", false);
    $(".btnSaveShipment").prop("disabled", false);
    $(".btnSubmitShipment").prop("disabled", false);
  });
  //SumColliesItem();
});
// #endregion

//lingga
$(".btnCheckRate").on("click", function () {
  //var AwbId = $("#AwbId").val();

  $("#myModalLoader").modal("show");

  var requestedPackages = GetPackagesItem();
  //var requestedPackages = "";
  var data = {
    ClientDetails: "",
    DropOffType: "REGULAR_PICKUP",
    ShipTimestamp: dateTimeFormatterDHL($("#inpDateTimePickup").val()),
    UnitOfMeasurement: "SI",
    Content: "NON_DOCUMENTS",
    PaymentInfo: $("#inpPaymentInfo").val(),
    NextBusinessDay: "Y",
    Account: $("#inpAccountNumber").val(),
    ShipperPersonName: $("#inpSPersonName").val(),
    ShipperCompanyName: $("#inpSCompanyName").val(),
    ShipperPhoneNumber: $("#inpSPhoneNumber").val(),
    ShipperEmailAddress: $("#inpSEmail").val(),
    ShipperStreetLines: $("#inpSAddress").val(),
    ShipperCountryCode: $("#inpSCountry").val(),
    ShipperCity: $("#inpSCity").val(),
    //ShipperCity: "Jakarta",
    ShipperPostalCode: $("#inpSPostalCode").val(),
    //ShipperPostalCode: "12780",
    RecipientPersonName: $("#inpRPersonName").val(),
    RecipientCompanyName: $("#inpRCompanyName").val(),
    RecipientPhoneNumber: $("#inpRPhoneNumber").val(),
    RecipientEmailAddress: $("#inpREmail").val(),
    RecipientStreetLines: $("#inpRAddress").val(),
    RecipientCountryCode: $("#inpRCountry").val(),
    RecipientCity: $("#inpRCity").val(),
    //RecipientCity: "Canberra",
    RecipientPostalCode: $("#inpRPostalCode").val(),
    //RecipientPostalCode: "2601",
    PICPersonName: $("#inpPickupPICName").val(),
    PICStreetLines: $("#inpPickupAddress").val(),
    PICPhoneNumber: $("#inpPhoneNumberPIC").val(),
    PICEmailAddress: $("#inpEmailPIC").val(),
    RequestedPackages: requestedPackages,
    ServiceType: "",
    Currency: $("#inpCurrency").val(),
    PackagesCount: $("#inpTotalPackage").val(),
    PackagesQty: $("#inpTotalQuantity").val(),
    PackagesPrice: $("#inpTotalUnitPrice").val(),
    LabelType: "",
    LabelTemplate: "",
    PickupLocationCloseTime: $("#inpPickupLocationCloseTime").val(),
    SpecialPickupInstruction: $("#inpSpecialPickupInstruction").val(),
    PickupLocation: $("#inpPickupLocation").val(),
    CommoditiesDescription: $("#inpDescription").val(),
    CommoditiesContent: "",
    DHLShipmentID: $("#AwbId").val(),
    LevelOfDetails: "",
    PiecesEnabled: "",
    MessageReference: "",
    MessageTime: "",
    AWBNumber: $("#inpAwbNo").val(),
    Referrence: $("#inpCipl").val(),
    DHLTrackingShipmentID: "",
  };

  $.ajax({
    type: "POST",
    url: "/EMCS/RateRequest",
    data: data,
    success: function (dtResponse) {
      var dataNotif = dtResponse.RateResponse.Provider[0].Notification;
      var msgError = dataNotif[0].Message;
      //console.log(msgError);

      if (msgError != null) {
        $("#RequestRate").html("");
        $("#myModalLoader").modal("hide");

        swalfire.error({ title: "ERROR !", body: msgError });
      } else {
        var data = dtResponse.RateResponse.Provider[0].Service;
        var dataLength = data.length;

        dataService = data;
        $("#RequestRate").html(""); //--Clear Content div sebelumnya agar tidak berulang;

        var text = "";
        var textRow = "";
        if (dataLength > 0) {
          var a = 1;
          text = text + "<div class='form-group'>";
          for (i = 0; i < dataLength; i++) {
            var dataCharge = data[i].Charges.Charge;
            var dataChargeLength = dataCharge.length;
            for (j = 0; j < dataChargeLength; j++) {
              textRow = textRow + "<tr>";
              textRow = textRow + "<td style='text-align:center;'>";
              textRow = textRow + dataCharge[j].ChargeType;
              textRow = textRow + "</td>";
              textRow = textRow + "<td style='text-align:center;'>";
              textRow = textRow + currencyFormatter(dataCharge[j].ChargeAmount);
              textRow = textRow + "</td>";
              textRow = textRow + "</tr>";
            }
            text = text + "<hr style='width:90%'>";
            text = text + "<center>";
            text =
              text +
              "<input type='radio' id='typeRate" +
              i +
              "' name='typeRate' value='" +
              data[i].Type +
              "'>" +
              "<label class='control-label'>Service type : " +
              data[i].Type +
              "</label> <br>";
            //text = text + "<label class='control-label col-lg-12 col-xs-12'>Service type : " + data[i].Type + "</label> <br>";
            text =
              text +
              "<label class='control-label col-lg-12 col-xs-12'>Total Nett : " +
              currencyFormatter(data[i].TotalNet.Amount) +
              " " +
              data[i].TotalNet.Currency +
              "</label> <br>";
            text = text + "<table class='table table-bordered' style='width:60%'>";
            text = text + "<thead>";
            text = text + "<tr>";
            text = text + "<th style='text-align:center;'>";
            text = text + "Charge Type";
            text = text + "</th>";
            text = text + "<th style='text-align:center;'>";
            text = text + "Charge Amount";
            text = text + "</th>";
            text = text + "</tr>";
            text = text + "</thead>";
            text = text + "<tbody>";
            text = text + textRow;
            text = text + "</tbody>";
            text = text + "</table>";
            text = text + "</center >";

            textRow = "";
          }
          text = text + "<hr style='width:90%'>";
          text = text + "</div>";
          $("#RequestRate").append(text);

          $("#myModalLoader").modal("hide");
        } else {
          $("#myModalLoader").modal("hide");
          swalfire.error({ title: "ERROR !", body: "Something went wrong! Fail Check Rate" });
        }
      }
    },
  });
});

//lingga
$("#btnSaveShipment").on("click", function () {
  event.preventDefault();
  var AwbId = $("#AwbId").val() ? $("#AwbId").val() : "0";
  AwbId = post_savedraft_dhl_normal("Draft", AwbId);

  swal
    .fire({
      title: "Saved!",
      text: "Data Successfully Saved",
      type: "success",
    })
    .then(function () {
      window.location = "/EMCS/ShipmentDhlList";
    });
});

$("#btnDownLoadLabel").on("click", function () {
  window.location.href = window.location.origin + "/EMCS/DownLoadLabel/" + $("#AwbId").val();
});

$("#btnDownLoadPdf").on("click", function () {
  window.location.href = window.location.origin + "/download/DownloadShipmentReceipt/" + $("#AwbId").val();
});

//lingga
$("#btnSubmitShipment").on("click", function () {
  event.preventDefault();

  var AwbId = $("#AwbId").val() ? $("#AwbId").val() : "0";
  post_submit_dhl_normal("Draft", AwbId);

  //AwbId = post_submit_dhl_normal("Draft", AwbId);
  //swal.fire("Saved", 'Data Successfully Saved', "success");

  //location.href = "/EMCS/ShipmentDhlList";
});

function setData(type) {
  var vShipmentTimpStamp = "";
  if ($("#inpDateTimePickup").val() != "") {
    vShipmentTimpStamp = dateTimeFormatterDHL($("#inpDateTimePickup").val());
  }

  var requestedPackages = GetPackagesItem();
  var dataCharge;
  var getIndex;
  if (type === "Submit") {
    getIndex = dataService.findIndex((x) => x.Type === $("[name=typeRate]:checked").val());
    dataCharge = dataService[getIndex].Charges.Charge;
  }
  //var SeviceCharges = dataService;
  //var cdSC = $('[name=typeRate]:checked').val();
  //var requestedPackages = "";
  var data = {
    ClientDetails: "",
    DropOffType: "REGULAR_PICKUP",
    //ShipTimestamp: dateTimeFormatterDHL($('#inpDateTimePickup').val()),
    ShipTimestamp: vShipmentTimpStamp,
    UnitOfMeasurement: "SI",
    Content: "NON_DOCUMENTS",
    PaymentInfo: $("#inpPaymentInfo").val(),
    NextBusinessDay: "Y",
    Account: $("#inpAccountNumber").val(),
    ShipperPersonName: $("#inpSPersonName").val(),
    ShipperCompanyName: $("#inpSCompanyName").val(),
    ShipperPhoneNumber: $("#inpSPhoneNumber").val(),
    ShipperEmailAddress: $("#inpSEmail").val(),
    ShipperStreetLines: $("#inpSAddress").val(),
    ShipperCountryCode: $("#inpSCountry").val(),
    RegistrationNumberCode: "VAT",
    RegistrationNumber: "020258737091000",
    RegistrationNumberCountryCode: "ID",
    ShipperCity: $("#inpSCity").val(),
    ShipperPostalCode: $("#inpSPostalCode").val(),
    RecipientPersonName: $("#inpRPersonName").val(),
    RecipientCompanyName: $("#inpRCompanyName").val(),
    RecipientPhoneNumber: $("#inpRPhoneNumber").val(),
    RecipientEmailAddress: $("#inpREmail").val(),
    RecipientStreetLines: $("#inpRAddress").val(),
    RecipientCountryCode: $("#inpRCountry").val(),
    RecipientCity: $("#inpRCity").val(),
    //RecipientCity: "Canberra",
    RecipientPostalCode: $("#inpRPostalCode").val(),
    //RecipientPostalCode: "2601",
    PICPersonName: $("#inpPickupPICName").val(),
    PICStreetLines: $("#inpPickupAddress").val(),
    PICPhoneNumber: $("#inpPhoneNumberPIC").val(),
    PICEmailAddress: $("#inpEmailPIC").val(),
    RequestedPackages: requestedPackages,
    ServiceType: $("[name=typeRate]:checked").val(),
    //Currency: $('#inpCurrency').val(),
    Currency: "IDR",
    PackagesCount: $("#inpTotalPackage").val(),
    PackagesQty: $("#inpTotalQuantity").val(),
    PackagesPrice: $("#inpTotalUnitPrice").val(),
    LabelType: "PDF",
    LabelTemplate: "ECOM26_84_001",
    PickupLocationCloseTime: $("#inpPickupLocationCloseTime").val(),
    SpecialPickupInstruction: $("#inpSpecialPickupInstruction").val(),
    PickupLocation: $("#inpPickupLocation").val(),
    CommoditiesDescription: $("#inpDescription").val(),
    CommoditiesContent: "",
    DHLShipmentID: $("#AwbId").val(),
    LevelOfDetails: "",
    PiecesEnabled: "",
    MessageReference: "",
    MessageTime: "",
    AWBNumber: $("#inpAwbNo").val(),
    Referrence: $("#inpCipl").val(),
    DHLTrackingShipmentID: "",
    ServiceCharges: dataCharge,
  };

  return data;
}

//$('[name=typeRate]:checked').val()

// #region Validation Form
$("#formRequest").validate({
  onkeyup: false,
  errorClass: "input-validation-error",
  //put error message behind each form element
  errorPlacement: function (error, element) {
    if (element.hasClass("select2") && element.hasClass("input-validation-error")) {
      element.next("span").addClass("input-validation-error");
    } else if (element.hasClass("select2-hidden-accessible")) {
      error.insertAfter(element.parent("span.select2"));
    }
  },
  highlight: function (element, errorClass, validClass) {
    $(element).addClass(errorClass); //.removeClass(errorClass);
    $(element).closest(".form-group").removeClass("has-success").addClass("has-error");
  },
  //When removing make the same adjustments as when adding
  unhighlight: function (element, errorClass, validClass) {
    $(element).removeClass(errorClass); //.addClass(validClass);
    $(element).closest(".form-group").removeClass("has-error").addClass("has-success");
    $(element).next("span").removeClass("input-validation-error");
  },
});

$(".select2, .date").on("change", function (e) {
  var id = $(this).attr("id");
  $("#" + id).valid();
});
// #endregion

//lingga
$("#inpCipl").on("change", function () {
  var inpRef = $("#inpCipl").val();
  //console.log(inpRef);
  if (inpRef === null) {
    $("#inpRPersonName").val(null).trigger("change");
    $("#inpRCompanyName").val(null).trigger("change");
    $("#inpRPhoneNumber").val(null).trigger("change");
    $("#inpREmail").val(null).trigger("change");
    $("#inpRAddress").val(null).trigger("change");
    $("#inpRCountry").val(null).trigger("change");
  }
  //removeItem();
});

//lingga
$("#inpCipl").select2({
  //minimumInputLength: 3,
  placeholder: "Search for cipl",
  maximumInputLength: 20,
  tags: false, //prevent free text entry
  width: "100%",
  ajax: {
    url: "/emcs/GetCiplDhlAvailable",
    type: "get",
    data: function (params) {
      var IdCipl = $("#inpCipl").val();
      var IdAwb = $("#AwbId").val();

      if (IdCipl) {
        IdCipl = IdCipl.join(",");
      }

      return {
        Search: params.term,
        ciplno: params.term,
        awbid: IdAwb,
        ConsigneeName: $("#inpRCompanyName").val(),
        ConsigneeAddress: $("#inpRAddress").val(),
        ConsigneeCountry: $("#inpRCountry").val(),
        ConsigneeTelephone: $("#inpRPhoneNumber").val(),
        ConsigneePic: $("#inpRPersonName").val(),
        ConsigneeEmail: $("#inpREmail").val(),
      };

      //return query;
    },
    processResults: function (data) {
      // Transforms the top-level key of the response object from 'items' to 'results'
      //console.log(data.data);
      var options = [];
      $.map(data.data, function (obj) {
        var item = {};
        item.id = obj.Id;
        item.text = obj.CiplNo;
        item.ConsigneeName = obj.ConsigneeName;
        item.ConsigneeAddress = obj.ConsigneeAddress;
        item.ConsigneeCountry = obj.ConsigneeCountry;
        item.ConsigneeTelephone = obj.ConsigneeTelephone;
        item.ConsigneePic = obj.ConsigneePic;
        item.ConsigneeEmail = obj.ConsigneeEmail;
        options.push(item);
      });

      return {
        results: options,
      };
    },
  },
});

//lingga
$("#inpCipl").on("select2:select", function (e) {
  var data = e.params.data;
  $("#inpRPersonName").val(data.ConsigneePic);
  $("#inpRCompanyName").val(data.ConsigneeName);
  $("#inpRPhoneNumber").val(data.ConsigneeTelephone);
  $("#inpREmail").val(data.ConsigneeEmail);
  $("#inpRAddress").val(data.ConsigneeAddress.substring(0, 45));
  $("#inpRCountry").val(data.ConsigneeCountry);
  $(".btnAddCIPL").prop("disabled", false);
});

// #endregion

//lingga
window.operateEvents = {
  "click .editPackagesItem": function (e, value, row, index) {
    $("#IdPackages").val(row.Id);
    $("#PackagesInsured").val(row.Insured);
    $("#CustReferences").val(row.CustReferences);
  },
};
//lingga
$("#btnUpdatePackages").on("click", function () {
  UpdatePackages();
  $tableShipmentDhlForm.bootstrapTable("refresh");
});
//lingga
function UpdatePackages() {
  var json = new Array();
  json.push({
    Id: $("#IdPackages").val(),
    PackagesInsured: removeformatCurrency($("#PackagesInsured").val()),
    CustReferences: $("#CustReferences").val(),
  });
  $.ajax({
    url: "/EMCS/PackagesItemUpdate",
    type: "POST",
    data: {
      data: json,
    },
    cache: false,
    async: false,
    success: function (data, response) {
      swalfire.success({ title: "SUCCESS !", body: "Data Has Been Saved" });
    },
    error: function (e) {
      swalfire.error({ title: "ERROR !", body: "Something went wrong! Fail Update Data" });
    },
  });
}

// #endregion

// #region SetForm Value
function initForm() {
  $(".calStuffStart").click(function () {
    $("#inpStartStuffDateCl").focus().datepicker({
      format: "mm/DD/YYYY",
      autoclose: true,
    });
  });
  $(".calStuffFinish").click(function () {
    $("#inpFinishStuffDateCl").focus().datepicker({
      format: "mm/DD/YYYY",
      autoclose: true,
    });
  });
  $(".calFlightCl").click(function () {
    $("#inpFlightCl").focus().datepicker({
      format: "mm/DD/YYYY",
      autoclose: true,
    });
  });
  $(".calArrivalCl").click(function () {
    $("#inpArrivalCl").focus().datepicker({
      format: "mm/DD/YYYY",
      autoclose: true,
    });
  });

  $(".calBookDateCl").click(function () {
    $("#inpBookDateCl").focus().datepicker({
      format: "mm/DD/YYYY",
    });
  });
}

function setForm(AwbId) {
  $("#AwbId").val(AwbId);
  if (AwbId > 0) {
    $.ajax({
      url: "/emcs/GetShipmentDhlData?AwbId=" + AwbId,
      success: function (data) {
        $(".btnAddCIPL").removeAttr("disabled");
        $("#inpRPersonName").val(data.picRecipient.PersonName);
        $("#inpRCompanyName").val(data.picRecipient.CompanyName);
        $("#inpRPhoneNumber").val(data.picRecipient.PhoneNumber);
        $("#inpREmail").val(data.picRecipient.EmailAddress);
        $("#inpRAddress").val(data.picRecipient.StreetLines);
        $("#inpRCountry").val(data.picRecipient.CountryCode);
        $("#inpRCity").val(data.picRecipient.City);
        $("#inpRPostalCode").val(data.picRecipient.PostalCode);
        $("#inpAwbNo").val(data.header.IdentifyNumber);
        $("#inpSPersonName").val(data.picShipper.PersonName);
        $("#inpSCompanyName").val(data.picShipper.CompanyName);
        $("#inpSPhoneNumber").val(data.picShipper.PhoneNumber);
        $("#inpSEmail").val(data.picShipper.EmailAddress);
        $("#inpSAddress").val(data.picShipper.StreetLines);
        $("#inpSCountry").val(data.picShipper.CountryCode);
        $("#inpSCity").val(data.picShipper.City);
        $("#inpSPostalCode").val(data.picShipper.PostalCode);
        $("#inpPaymentInfo").val(data.header.PaymentInfo);
        $("#inpCurrency").val(data.header.Currency);
        $("#inpDescription").val(data.header.CommoditiesDesc);
        $("#inpTotalQuantity").val(data.header.PackagesQty);
        $("#inpTotalUnitPrice").val(data.header.PackagesPrice);
        $("#inpTotalPackage").val(data.header.PackagesCount);
        $("#inpPickupPICName").val(data.picPic.PersonName);
        $("#inpPickupAddress").val(data.picPic.StreetLines);
        $("#inpPhoneNumberPIC").val(data.picPic.PhoneNumber);
        $("#inpEmailPIC").val(data.picPic.EmailAddress);
        $("#inpSpecialPickupInstruction").val(data.header.SpcPickupInstruction);
        //$('#inpDateTimePickup').val(moment(data.header.ShipTimestamp).format('DD MMM YYYY'));
        $("#inpPickupLocationCloseTime").val(data.header.PickupLocTime);
        $("#inpPickupLocation").val(data.header.PickupLocation);

        $("#inpRCountry").append(new Option(data.picRecipient.CountryText, data.picRecipient.CountryCode, true, true)).trigger("change");
        $("#inpSCountry").append(new Option(data.picShipper.CountryText, data.picShipper.CountryCode, true, true)).trigger("change");
        $("#inpAccountNumber").append(new Option(data.header.AccountText, data.header.Account, true, true)).trigger("change");

        var vShipTime = "";
        if (moment(data.header.ShipTimestamp).format("DD MMM YYYY") != "01 Jan 1900") {
          vShipTime = moment(data.header.ShipTimestamp).format("DD MMM YYYY");
        }
        $("#inpDateTimePickup").val(vShipTime);

        if (data.cipllist) {
          if (data.cipllist.length > 0) {
            jQuery.each(data.cipllist, function (index, value) {
              $("#inpCipl").append(new Option(value.CiplNo, value.Id, false, true)).trigger("change");
            });
          }
        }
      },
    });
  }
  var editable = window.location.pathname.split("/")[2] !== "ShipmentDhlView";
  setViewForm(editable);
}

function setViewForm(editable) {
  $("#inpCipl").prop("disabled", !editable);
  $("#inpAccountNumber").prop("disabled", !editable);
  $("#inpRAddress").prop("disabled", !editable);
  $("#inpRCountry").prop("disabled", !editable);
  $("#inpRCity").prop("disabled", !editable);
  $("#inpRPostalCode").prop("disabled", !editable);

  $("#inpSPersonName").prop("disabled", !editable);
  $("#inpSCompanyName").prop("disabled", !editable);
  $("#inpSPhoneNumber").prop("readonly", !editable);
  $("#inpSEmail").prop("readonly", !editable);
  $("#inpSAddress").prop("readonly", !editable);
  $("#inpSCountry").prop("disabled", !editable);
  $("#inpSCity").prop("readonly", !editable);
  $("#inpSPostalCode").prop("readonly", !editable);
  $("#inpPickupPICName").prop("disabled", !editable);
  $("#inpPickupAddress").prop("disabled", !editable);
  $("#inpPhoneNumberPIC").prop("disabled", !editable);
  $("#inpEmailPIC").prop("disabled", !editable);
  $("#inpPickupLocationCloseTime").prop("disabled", !editable);
  $("#inpSpecialPickupInstruction").prop("disabled", !editable);
  $("#inpPickupLocation").prop("disabled", !editable);

  if (editable) {
    $("#btnCheckRate").show();
    $("#btnAddCIPL").show();
    $("#btnSaveShipment").show();
    $("#btnSubmitShipment").show();
    $("#inpDateTimePickup").prop("disabled", false);
    $("#btnDownLoadLabel").hide();
    //$("#btnDownLoadPdf").hide();
    document.getElementById("aDownloadPdf").style.display = "none";
  } else {
    $("#btnCheckRate").hide();
    $("#btnAddCIPL").hide();
    $("#btnSaveShipment").hide();
    $("#btnSubmitShipment").hide();
    $("#div-radio-pic").hide();
    $(".editPackagesItem").hide();
    $("#btnDownLoadLabel").show();
    //$("#btnDownLoadPdf").show();
    document.getElementById("aDownloadPdf").style.display = "";
  }
}
// #endregion

function refreshCIPLNo() {
  var consignee = $("#Consignee :selected").text().trim();
  var notify = $("#NotifyParty :selected").text().trim();
  var exporttype = $("#ExportType").val();
  var category = $("#Category").val();
  var incoterms = $("#Incoterms").val();
  if (consignee !== "" && notify !== "" && exporttype !== null && category != null && incoterms != null) {
    $.ajax({
      url:
        "/emcs/GetCIPLNoList?consignee=" +
        consignee +
        "&notify=" +
        notify +
        "&exporttype=" +
        exporttype +
        "&category=" +
        category +
        "&incoterms=" +
        incoterms,
      success: function (data) {
        $("#CIPLNo")
          .select2({
            data: data,
            width: "100%",
            placeholder: "Please Select CIPL No",
          })
          .on("change", function () {
            $tableAddCargo.bootstrapTable("removeAll");
            if ($("#CIPLNo").val() != null) {
              $.ajax({
                url: "/emcs/GetCIPLforCargo?ciplno=" + $("#CIPLNo").val().join(",") + "&cargoid=" + $("#CargoID").val(),
                success: function (data) {
                  $tableAddCargo.bootstrapTable("load", data);
                },
              });
            }
          });
        $("#CIPLNo")
          .val(ciplno_list.length > 0 ? ciplno_list : null)
          .trigger("change");
      },
    });
  }
}

//lingga
function post_insert_dhl_normal(status, AwbId) {
  var data = {
    DHLShipmentID: AwbId,
    Referrence: $("#inpCipl").val(),
    Account: $("#inpAccountNumber").val(),
    RecipientPersonName: $("#inpRPersonName").val(),
    RecipientCompanyName: $("#inpRCompanyName").val(),
    RecipientPhoneNumber: $("#inpRPhoneNumber").val(),
    RecipientEmailAddress: $("#inpREmail").val(),
    RecipientStreetLines: $("#inpRAddress").val(),
    RecipientCountryCode: $("#inpRCountry").val(),
    RecipientCity: $("#inpRCity").val(),
    RecipientPostalCode: $("#inpRPostalCode").val(),
    AWBNumber: $("#inpAwbNo").val(),
    ShipperPersonName: $("#inpSPersonName").val(),
    ShipperCompanyName: $("#inpSCompanyName").val(),
    ShipperPhoneNumber: $("#inpSPhoneNumber").val(),
    ShipperEmailAddress: $("#inpSEmail").val(),
    ShipperStreetLines: $("#inpSAddress").val(),
    ShipperCountryCode: $("#inpSCountry").val(),
    ShipperCity: $("#inpSCity").val(),
    ShipperPostalCode: $("#inpSPostalCode").val(),
    PaymentInfo: $("#inpPaymentInfo").val(),
    Currency: $("#inpCurrency").val(),
    CommoditiesDescription: $("#inpDescription").val(),
    PackagesQty: $("#inpTotalQuantity").val(),
    PackagesPrice: $("#inpTotalUnitPrice").val(),
    PackagesCount: $("#inpTotalPackage").val(),
    PICPersonName: $("#inpPickupPICName").val(),
    PICStreetLines: $("#inpPickupAddress").val(),
    PICPhoneNumber: $("#inpPhoneNumberPIC").val(),
    PICEmailAddress: $("#inpEmailPIC").val(),
    //SpecialPickupInstruction: $('#inpSpecialPickupInstruction').val(),
    ////ShipTimestamp: $('#inpDateTimePickup').val(),
    //ShipTimestamp: dateTimeFormatterDHL($('#inpDateTimePickup').val()),
    //PickupLocationCloseTime: $('#inpPickupLocationCloseTime').val(),
    //PickupLocation: $('#inpPickupLocation').val(),
    ////InsuredValue: $('#inpInsuranceValue').val(), --ditaro didetail?
    ////CustomerReferences: $('#inpCustomerReference').val(), --ditaro didetail?
    Status: status,
  };
  var AwbId = 0;
  $.ajax({
    url: "/EMCS/InsertDhlShipment",
    type: "POST",
    data: data,
    async: false,
    cache: false,
    success: function (data, response) {
      if (data.Status === 0) {
        $("#btnAddCIPL").removeAttr("disabled");
        var detail = data.result.DhlShipmentSvc;
        $("#AwbId").val(detail.DHLShipmentID);
        return (AwbId = detail.DHLShipmentID);
      }
      return AwbId;
    },
    error: function (e) {
      swalfire.error({ title: "ERROR !", body: e.statusText });
    },
  });
  return AwbId;
}

//lingga
function post_savedraft_dhl_normal(status, AwbId) {
  var data = setData("Draft");
  $.ajax({
    url: "/EMCS/SaveDhlShipment",
    type: "POST",
    data: data,
    async: false,
    cache: false,
    success: function (data, response) {
      if (data.Status === 0) {
        $("#btnAddCIPL").removeAttr("disabled");
        var detail = data.result.DhlShipmentSvc;
        $("#AwbId").val(detail.DHLShipmentID);
        return (AwbId = detail.DHLShipmentID);
      }
      return AwbId;
    },
    error: function (e) {
      swalfire.error({ title: "ERROR !", body: e.statusText });
    },
  });
  return AwbId;
}

function post_submit_dhl_normal(status, AwbId) {
  var data = setData("Submit");
  $("#myModalLoader").modal("show");

  $.ajax({
    url: "/EMCS/ShipmentRequest",
    type: "POST",
    data: data,
    async: false,
    cache: false,
    success: function (dtSccss) {
      var msgError = dtSccss.ShipmentResponse.Notification[0].Message;
      //var msgError = dataNotif[0].Message;

      if (msgError != null) {
        $("#myModalLoader").modal("hide");

        swalfire.error({ title: "ERROR !", body: msgError });
      } else {
        $("#myModalLoader").modal("hide");

        if (data.Status === 0) {
          $("#btnAddCIPL").removeAttr("disabled");
          var detail = data.result.DhlShipmentSvc;
          $("#AwbId").val(detail.DHLShipmentID);

          return (AwbId = detail.DHLShipmentID);
          //swal.fire("Saved", 'Data Successfully Saved', "success");
        }
        //return AwbId;
        swalfire.success({ 
          title: "SUCCESS !", body: "Data Has Been Saved" 
        }).then(function () {
            window.location = "/EMCS/ShipmentDhlList";
          });
        //location.href = "/EMCS/ShipmentDhlList";
      }
    },
    error: function (e) {
      $("#myModalLoader").modal("hide");
      swalfire.error({ title: "ERROR !", body: e.statusText });
    },
  });
  //return AwbId;
    
}

function bindForm(dialog) {
  $("form", dialog).submit(function () {
    var formName = $(this).prop("name") ? $(this).prop("name") : "";
    var CargoID = $("#CargoID").val();
    var input = $(this).serializeArray();
    var category = $("#Category").val();
    var cargoType = $("#CargoType").val();
    var validationStat = true;
    var ids = [];
    var Url = this.action;

    //selection = $tableContainer.bootstrapTable("getData");
    //var selection = $tableContainer.bootstrapTable('getSelections');
    var selection = $tableContainer.bootstrapTable("getSelections");

    if (cargoType === "LCL" && formName === "FormUpdateItemCargo") {
      Url = "EditCargoItem";
    } else {
      if (cargoType !== "FCL") {
        selection = $tableContainer.bootstrapTable("getAllSelections");
        var IdCargoItem = $(this).find("#IdCargoItem").val();

        Url = "InsertNoContainerItems";
        input.push({ name: "Id", value: IdCargoItem });
      } else {
        validationStat = $(this).valid();
      }
    }

    jQuery.each(selection, function (index, value) {
      ids.push(value.Id);
    });

    if (validationStat) {
      if (formName !== "FormUpdateItemCargo") {
        var Description = $("#Description") ? $("#Description").val() : "";
        var ContainerNumber = $("#ContainerNumber") ? $("#ContainerNumber").val() : "";
        var ContainerType = $("#ContainerType") ? $("#ContainerType").val() : "";
        var ContainerSealNumber = $("#ContainerSealNumber") ? $("#ContainerSealNumber").val() : "";

        input.push({ name: "Category", value: category });
        input.push({ name: "Description", value: Description });
        input.push({ name: "ContainerNumber", value: ContainerNumber });
        input.push({ name: "ContainerType", value: ContainerType });
        input.push({ name: "ContainerSealNumber", value: ContainerSealNumber });
      }

      input.push({ name: "Items", value: ids.join(",") });
      input.push({ name: "CargoId", value: CargoID });
      $("#progress").show();
      $.ajax({
        url: Url,
        type: this.method,
        data: input,
        success: function (result) {
          if (result.Status === 0) {
            if (result.Msg !== undefined) swalfire.success({ title: "SUCCESS !", body: result.Msg });
            $("#myModalPlace").modal("hide");
            $("#progress").hide();
            $("[name=refresh]").trigger("click");
          } else {
            if (result.Msg !== undefined) swalfire.error({ title: "ERROR !", body: result.Msg });
            $("#progress").hide();
          }

          getTotalData();
          $("#progress").hide();
        },
      });
    } else {
      swalfire.error({ title: "ERROR !", body: "Please complete the form." });
    }
    return false;
  });
}
