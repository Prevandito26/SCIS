var $tableShipmentDhlTrackingForm = $("#tableShipmentDhlTrackingForm");

var $AllowDelete = $("#AllowDelete").val();
var $AllowUpdate = $("#AllowUpdate").val();

var $form = $("#formRequest");

$(function () {
  var tableShipmentDhlTrackingForm = [
    [
      {
        field: "",
        title: "NO",
        align: "center",
        formatter: runningFormatterNoPaging,
      },
      {
        field: "EventDate",
        title: "Date",
        halign: "center",
        align: "left",
        sortable: true,
      },
      {
        field: "EventTime",
        title: "Time",
        halign: "center",
        align: "left",
        sortable: true,
      },
      {
        field: "EventDesc",
        title: "Description",
        halign: "center",
        align: "left",
        sortable: true,
      },
      {
        field: "SvcAreaDesc",
        title: "Service Area",
        halign: "center",
        align: "left",
        sortable: true,
      },
    ],
  ];
  //setForm(AwbId, function () {
  //    TrackingRequest();
  //});

  //setForm(AwbId, TrackingRequest);
  setForm(AwbId);
  //TrackingRequest();

  $tableShipmentDhlTrackingForm.bootstrapTable({
    columns: tableShipmentDhlTrackingForm,
    url: "/EMCS/GetCiplDhlTrackingEvent",
    cache: false,
    sidePagination: "client",
    pagination: true,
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

function setForm(AwbId) {
  $("#AwbId").val(AwbId);
  if (AwbId > 0) {
    $.ajax({
      url: "/emcs/GetShipmentDhlTrackingData?AwbId=" + AwbId,
      success: function (data) {
        $("#inpAwbNo").val(data.header.IdentifyNumber);
        $("#inpConfirmationNumber").val(data.header.ConfirmationNumber);
        $("#inpBookingDate").val(moment(data.header.ShipTimestamp).format("DD MMM YYYY"));

        TrackingRequest(AwbId, data.header.IdentifyNumber);
        $tableShipmentDhlTrackingForm.bootstrapTable("refresh");
      },
    });
  }
}

function TrackingRequest(DHLShipmentID, AwbNo) {
  //console.log(DHLShipmentID);

  var today = new Date();
  var dd = String(today.getDate()).padStart(2, "0");
  var mm = String(today.getMonth() + 1).padStart(2, "0"); //January is 0!
  var yyyy = today.getFullYear();
  var strToday = yyyy + "-" + mm + "-" + dd;

  var data = {
    LevelOfDetails: "ALL_CHECKPOINTS",
    PiecesEnabled: "B",
    MessageTime: strToday + "T08:00:00Z",
    MessageReference: "Tracking Live awb - " + AwbNo,
    AWBNumber: $("#inpAwbNo").val(),
    DHLShipmentID: DHLShipmentID,
  };

  $.ajax({
    type: "POST",
    url: "/EMCS/TrackingRequest",
    data: data,
    success: function (e) {
      //console.log(e);
      var msgError =
        e.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.Status.Condition.ArrayOfConditionItem
          .ConditionData;
      // console.log(msgError);

      if (msgError != null) {
        swalfire.error({ title: "ERROR !", body: msgError });
      }
    },
  });
}
