$table = $('#tableOutboundNonCkb');

var columnList = [
    {
        field: 'orderNumber',
        title: 'Sales Order Name / MSO',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true
       
    },
    {
        field: 'dealerOrderNumber',
        title: 'Dealer Order Number / PO No.',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'serialNumber',
        title: 'Product Serial Number (SN)',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'orderNumber',
        title: 'Ordering Dealer Name',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'POL',
        title: 'Ship Source Account Name (Origin)',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'salesModel',
        title: 'Sales Model',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'POD',
        title: 'Delivery Location  (Port Of Entry)',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'vesselName',
        title: 'Vessel Name',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'voyageNumber',
        title: 'Voyage Number',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'voyageNumber',
        title: 'Voyage Number',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'readyToShipDate',
        title: 'Ready To Ship Date',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true,
        formatter: dateFormatter
    },
    {
        field: 'vesselEstimatedTimeOfDepartureDate',
        title: 'Vessel Estimated Time Of Departure Date',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true,
        formatter: dateFormatter
    },
    {
        field: 'vesselEstimatedTimeOfArrivalDate',
        title: 'Vessel Estimated Time Of Arrival Date',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true,
        formatter: dateFormatter
    },
    {
        field: 'statuseViz',
        title: 'Status eViz',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'oceanCarrier',
        title: 'Carrier / Shipping Lines',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    },
    {
        field: 'serialNumber',
        title: 'BL Number / Booking Number',
        halign: 'center',
        align: 'left',
        class: 'text-nowrap',
        sortable: true

    }];

function showList() {    


    var SalesModel = $('#searchSalesModel').val();
    var SerialNumber = $('#searchSerialNumber').val();

    var ShipSourceName = $('#searchShipSource').val();
    var StartDate = $('#StartDate').val()
    var EndDate = $('#EndDate').val()
    var ETAStartDate = $('#ETAStartDate').val()
    var ETAEndDate = $('#ETAEndDate').val()

        window.pis.table({
            objTable: $table,
            urlSearch: '/DTS/InboundEvizPage',
            urlPaging: '/DTS/InboundEvizPageXt',

            searchParams: {
                SalesModel: SalesModel,
                SerialNumber: SerialNumber,
                ShipSourceName: ShipSourceName,
                StartDate: StartDate,
                EndDate: EndDate,
                ETAStartDate: ETAStartDate,
                ETAEndDate: ETAEndDate
            },
            

            autoLoad: true

        })
    

    $table.bootstrapTable({
        cache: false,
        pagination: true,
        search: false,
        striped: false,
        clickToSelect: false,
        sidePagination: 'server',
        showColumns: false,        
        smartDisplay: false,
        pageSize: '10',
        //formatNoMatches: function () {
        //    return 'Please contact Distribution for estimate freight cost';
        //},
        responseHandler: function (resp) {
            var data = {};
            $.map(resp, function (value, key) {
                data[value.Key] = value.Value;
            });
            return data;
        },
        filterControl: true,
        columns: columnList
       
    });
   
}

function dateFormatter(value, row, index) {
    if (value) {
        return moment(value).format("DD-MM-YYYY");
    } else {
        return "-";
    }
}
$(document).ready(function () {
    showList()
    
    $("#searchSalesModel").select2({
        placeholder: "Select a Sales Model",
        minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetSalesModel",
            type: "POST",
            data: function (params) {
                return {
                    type: 'SalesModel',
                    key: params.term
                };
            },
            dataType: 'json',
            processResults: function (data) {
                // Tranforms the top-level key of the response object from 'items' to 'results'
                console.log(data);
                var list = [];
                for (var i = 0; i < data.length; i++) {
                    list.push(data[i]);
                }

                return {
                    results: $.map(data, function (list) {
                        return {
                            text: list.SalesModel,
                            id: list.SalesModel
                        };
                    })
                };
            }
        }
    })
    $("#searchShipSource").select2({
        placeholder: "Select a Ship Source",
        minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetShipSource",
            type: "POST",
            data: function (params) {
                return {
                    type: 'ShipSource',
                    key: params.term
                };
            },
            dataType: 'json',
            processResults: function (data) {
                // Tranforms the top-level key of the response object from 'items' to 'results'
                console.log(data);
                var list = [];
                for (var i = 0; i < data.length; i++) {
                    list.push(data[i]);
                }

                return {
                    results: $.map(data, function (list) {
                        return {
                            text: list.ShipSourceName,
                            id: list.ShipSourceName
                        };
                    })
                };
            }
        }
    })
    $("#searchSerialNumber").select2({
        placeholder: "Select a Serial Number",
        minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetSerialNumber",
            type: "POST",
            data: function (params) {
                return {
                    type: 'SerialNumber',
                    key: params.term
                };
            },
            dataType: 'json',
            processResults: function (data) {
                // Tranforms the top-level key of the response object from 'items' to 'results'
                console.log(data);
                var list = [];
                for (var i = 0; i < data.length; i++) {
                    list.push(data[i]);
                }

                return {
                    results: $.map(data, function (list) {
                        return {
                            text: list.SerialNumber,
                            id: list.SerialNumber
                        };
                    })
                };
            }
        }
    })
 
});


