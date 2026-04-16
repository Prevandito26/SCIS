
function LoadMaterialTypeTrading() {
    $.ajax({
        url: '/EMM/GetMaterialTypeTrading', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        success: function (data) {
            // Handle the response from the controller here

            console.log(data);
            if (data.Data.Error == false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListMaterial;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].MaterialTypeID + " '>" + DataMaterial[i].Descriptions + " </option>";
                }
                $("#dpMMType").append(RoleData1);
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

function LoadMMTypeNonTrading() {
    let RoleData1 = "";
    RoleData1 = "<option value =4>Non-Trading</option>";

    $("#dpMMType").append(RoleData1);
}
function LoadMaterialTypeNonTrading() {
    $.ajax({
        url: '/EMM/GetMaterialTypeNonTrading', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        success: function (data) {
            // Handle the response from the controller here

            console.log(data);
            if (data.Data.Error == false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListMaterial;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].MaterialTypeID + " '>" + DataMaterial[i].Descriptions + " </option>";
                }
                $("#dpMMType").append(RoleData1);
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


function LoadMaterialCategory() {
    $.ajax({
        url: '/EMM/GetMaterialCategory', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error == false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListMaterialCategory;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = 'SERV'>Purchasing </option>";
                }
                $("#dpMaterialCategory").append(RoleData1);
            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}


function LoadAcct() {
    $.ajax({
        url: '/EMM/GetAcct', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error == false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListAcct;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].Descriptions + " '>" + DataMaterial[i].Descriptions + " </option>";
                }
                $("#dpAcct").append(RoleData1);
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


function LoadEmployee() {
    $.ajax({
        url: '/ESM/GetEmployeeLogon', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error == false) {
                $("#txtSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
                $("#txtReqName").val(data.Data.EmployeeDetail.Employee_Name);
                $("#txtEmail").val(data.Data.EmployeeDetail.Email);
                $("#txtBusinessArea").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#txtDepartemen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);
                $("#txtWorkflowRole").val(data.Data.EmployeeDetail.WorkflowRole);

            }
            else {
                alert("Error Pada Service " + data.Data.Message);
            }
        },
        error: function (error) {
            console.log(error);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}

function LoadMMNo() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMara',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbMMNo').DataTable({
                    "bDestroy": true,

                    paging: false,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMARA,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        { data: 'Id' },
                        {
                            data: 'MATNR'

                        },
                        {
                            data: 'MFRPN'
                        },
                        { data: 'XCHPF' },
                        { data: 'MEINS' }


                    ]


                });
                $('#tbMMNo tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MATNR = Data.MATNR;

                    $("#txtMMNumber").val(MATNR);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function SearchManuf() {
    let Query = $("#txtSearchManuf").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SearchMARA?&Query=' + Query,
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbManuf').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMARA,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        { title: 'Id', data: 'Id' },
                        {
                            title: 'MATNR', data: 'MATNR'

                        },
                        {
                            title: 'MFRPN', data: 'MFRPN'
                        },
                        { title: 'XCHPF', data: 'XCHPF' },
                        { title: 'MEINS', data: 'MEINS' }


                    ]


                });
                $('#tbManuf tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MFRPN = Data.MFRPN;

                    $("#txtManuf").val(MFRPN + "-" + Data.MEINS);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadManuf() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMARA',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbManuf').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMARA,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        { title: 'Id', data: 'Id' },
                        {
                            title: 'MATNR', data: 'MATNR'

                        },
                        {
                            title: 'MFRPN', data: 'MFRPN'
                        },
                        { title: 'XCHPF', data: 'XCHPF' },
                        { title: 'MEINS', data: 'MEINS' }


                    ]


                });
                $('#tbManuf tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MFRPN = Data.MFRPN;

                    $("#txtManuf").val(MFRPN + "-" + Data.MEINS);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadBatchNonTrading() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT023NonTrading',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbBatch').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,

                    data: data.Data.ListT023,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'MATKL'

                        },
                        {
                            title: 'Description', data: 'Description'
                        },
                        { title: 'Category', data: 'Category' }


                    ]


                });
                $('#tbBatch tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MATKL = Data.MATKL;
                    let Desc = Data.Description;

                    $("#txtMaterialGroup").val(MATKL + ' - ' + Desc);
                    $("#txtMaterialGroupHdn").val(MATKL);
                    var Batchmodal = document.getElementById('BatchModal');
                    Batchmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadBatchTrading() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT023Trading',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbBatch').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    data: data.Data.ListT023,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        { title: 'Id', data: 'Id' },
                        {
                            title: 'MATKL', data: 'MATKL'

                        },
                        {
                            title: 'Description', data: 'Description'
                        },
                        { title: 'Category', data: 'Category' }


                    ]


                });
                $('#tbBatch tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MATKL = Data.MATKL;
                    let Desc = Data.Description;

                    $("#txtMaterialGroup").val(MATKL + ' - ' + Desc);
                    $("#txtMaterialGroupHdn").val(MATKL);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}


function CheckSAP() {
    let Descriptions = $("#txtSAPSearchMM").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/CheckAvailabilityMMNew?&Descriptions=' + Descriptions,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error == false) {
                var CheckModal = document.getElementById('CheckModal');
                //CheckModal.style.display = 'block';
                $('#CheckModal').modal('show');
                let x = $('#tbMMAvailability').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListAvailabilityMMDTO,
                    columns: [

                        { title: 'SAP MM Number', data: 'MATNR' },
                        {
                            title: 'Descriptions', data: 'MAKTG'

                        },
                        {
                            title: 'UOM', data: 'MEINS'
                        }

                    ]

                });
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });
}



function LoadT025T() {
    let x = "";
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT025T',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbT025T').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListT025T,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'BKLAS'

                        },
                        {
                            title: 'Description', data: 'BKBEZ'
                        }

                    ]

                });
                $('#tbT025T tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let BKLAS = Data.BKLAS;

                    $("#txtValuation").val(BKLAS);
                    $("#txtValuationClass").val(BKLAS);
                    var Valuationmodal = document.getElementById('Valuationmodal');
                    Valuationmodal.style.display = 'none';

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function SearchSKA1() {
    let Query = $("#txtSearchGL").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SearchSKA1?&Query=' + Query,
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbSKA1').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: true,
                    searching: false,
                    data: data.Data.ViewListSKA1,
                    columns: [
                        {

                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'KTOPL', data: 'KTOPL'

                        },
                        {
                            title: 'SAKNR', data: 'SAKNR'
                        },
                        { title: 'XBILK', data: 'XBILK' },
                        { title: 'SAKAN', data: 'SAKAN' },
                        { title: 'KTOKS', data: 'KTOKS' }
                    ]

                });
                $('#tbSKA1 tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let SAKNR = Data.SAKNR;
                    let DESC = Data.KTOPL + "-" + SAKNR;
                    $("#txtGL").val(SAKNR);
                    $("#txtGLDesc").val(Data.KTOPL);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function SearchPlantCode() {
    let query = $("#txtSearchPlant").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SearchT001W?&Query=' + query,
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbPlantCode').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: false,
                    data: data.Data.ListT001W,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'WERKS', data: 'WERKS'

                        },
                        {
                            title: 'NAME1', data: 'NAME1'
                        },
                        { title: 'STRAS', data: 'STRAS' },
                        { title: 'ORT01', data: 'ORT01' }


                    ]


                });
                $('#tbPlantCode tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    $("#txtPlantCode").val(Data.WERKS + "-" + Data.NAME1);
                    $("#txtStoreLocation").val(Data.STRAS + " " + Data.ORT01);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}


function SearchPurchasing() {
    let query = $("#txtSearchPurchasing").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SearchT024?&Query=' + query,
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbPurchasing').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: false,
                    data: data.Data.ListT024,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'EKGRP', data: 'EKGRP'

                        },
                        {
                            title: 'EKNAM', data: 'EKNAM'
                        }


                    ]


                });
                $('#tbPurchasing tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    $("#txtPurchasingGroup").val(Data.EKGRP + "-" + Data.EKNAM);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadPlantCode() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT001W',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbPlantCode').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,
                    data: data.Data.ListT001W,
                    columns: [
                        {

                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'WERKS'

                        },
                        {
                            title: 'Name', data: 'NAME1'
                        },
                        { title: 'Address', data: 'STRAS' },
                        { title: 'City', data: 'ORT01' }


                    ]


                });
                $('#tbPlantCode tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    console.log(Data);
                    $("#txtPlantCode").val(Data.WERKS + "-" + Data.NAME1);
                    $("#txtStoreLocation").val(Data.STRAS);
                    let Plantmodal = document.getElementById('PlantModal');
                    Plantmodal.style.display = 'none';

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}
function LoadPurchasing() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT024',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbPurchasing').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    bAutoWidth: false,
                    //scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListT024,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Code', data: 'EKGRP'

                        },
                        {
                            title: 'Name', data: 'EKNAM'
                        }

                    ]

                });
                $('#tbPurchasing tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    //let EKGRP = Data.EKGRP;

                    $("#txtPurchasingGroup").val(Data.EKGRP + "-" + Data.EKNAM);
                    var Purchasingmodal = document.getElementById('PurchasingModal');
                    Purchasingmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}

function LoadRequestNumber() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/ESM/GetRequestNumber',
        data: null,

        success: function (data) {
            $("#txtReqNumber").val(data.Data.RequestNumber);
        },
        error: function (data) {

        }
    });
}


function CreateDraftMMTrading() {
    let txtRequestNumber = $("#txtReqNumber").val();
    let txtRequestorName = $("#txtReqName").val();
    let txtRequestorEmail = $("#txtEmail").val();
    let txtPlantCode = $("#txtPlantCode").val();
    let txtPurchasing = $("#txtPurchasingGroup").val();
    let dpItemCategoryGroup = $("#dpItemCategoryGroup").val() + "-" + $("#dpItemCategoryGroup option:selected").text();
    let dpMMType = $("#dpMMType").val() + "-" + $("#dpMMType option:selected").text();
    let txtAuthorization = $("#txtAuthorization").val();
    let txtDistrChanel = $("#txtDistrChanel").val();
    let txtTaxData = $("#txtTaxData").val();
    let txtUOM = $("#txtUOM").val();
    let dpMaterialCategory = $("#dpMaterialCategory").val() + "-" + $("#dpMaterialCategory option:selected").text();
    let txtManuf = $("#txtManuf").val();
    let txtMaterialGroup = $("#txtMaterialGroupHdn").val();
    let txtSerialNoProfile = $("#txtSerialNoProfile").val();
    let txtBatch = $("#dpBatch").val() + "-" + $("#dpBatch option:selected").text();
    let txtAvailability = $("#txtAvailability").val();
    let txtLoadingGrp = $("#txtLoadingGrp").val();
    let txtTransGrp = $("#txtTransGrp").val();
    let txtMRPType = $("#txtMRP").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let AcctAssmtGrpMat = $("#dpAcct").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let StoreLocation = $("#txtStoreLocation").val();
    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
    fileData.append("StoreLocation", StoreLocation);
    fileData.append("RequestNumber", txtRequestNumber);
    fileData.append("MaterialCategory", MaterialCategory);
    fileData.append("PurchasingGroup", PurchasingGroup);
    fileData.append("ItemCategoryGroup", ItemCategoryGroup);
    fileData.append("RequestorName", RequestorName);
    fileData.append("RequestorEmail", RequestorEmail);
    fileData.append("PlantCode", PlantCode);
    fileData.append("Purchasing", Purchasing);
    fileData.append("MMType", MMType);
    fileData.append("Authorization", Authorization);
    fileData.append("DistrChanel", DistrChanel);
    fileData.append("TaxData", TaxData);
    fileData.append("UOM", UOM);
    fileData.append("Batch", Batch);
    fileData.append("Manufacturer", Manufacturer);
    fileData.append("MaterialGroups", MaterialGroups);
    fileData.append("Availability", Availability);
    fileData.append("LoadingGrp", LoadingGrp);
    fileData.append("TransGrp", TransGrp);
    fileData.append("MRPType", MRPType);
    fileData.append("SerialNumber", SerialNumber);
    fileData.append("SalesOrg", SalesOrg);
    fileData.append("ProfitCentre", ProfitCentre);
    fileData.append("WarehouseNumber", WarehouseNumber);
    fileData.append("Purpose", Purpose);
    fileData.append("ExternalManufacturer", ExternalManufacturer);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("AccAssmtGrpMat", AccAssmtGrpMat);
    fileData.append("IndustrySector", IndustrySector);

    let ObjectData =
    {
        StoreLocation: StoreLocation,
        RequestNumber: txtRequestNumber,
        MaterialCategory: dpMaterialCategory,
        PurchasingGroup: txtPurchasing,
        ItemCategoryGroup: dpItemCategoryGroup,
        RequestorName: txtRequestorName,
        RequestorEmail: txtRequestorEmail,
        PlantCode: txtPlantCode,
        Purchasing: txtPurchasing,
        MMType: dpMMType,
        Authorization: txtAuthorization,
        DistrChanel: txtDistrChanel,
        TaxData: txtTaxData,
        UOM: txtUOM,
        Batch: txtBatch,
        Manufacturer: txtManuf,
        MaterialGroups: txtMaterialGroup,
        Availability: txtAvailability,
        LoadingGrp: txtLoadingGrp,
        TransGrp: txtTransGrp,
        MRPType: txtMRPType,
        SerialNumber: txtSerialNoProfile,

        SalesOrg: SalesOrg,
        ProfitCentre: ProfitCentre,
        WarehouseNumber: WarehouseNumber,
        Purpose: Purpose,
        ExternalManufacturer: ExternalManufacturer,
        MaterialDescription: MaterialDescription,
        AccAssmtGrpMat: AcctAssmtGrpMat,
        IndustrySector: IndustrySector
    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/CreateDraftMMTrading',
        data: fileData,
        /*accepts: "application/json",*/
        processData: false,
        contentType: false,
        success: function (data) {
            if (data.Data.Error == false) {
                alert("MM Request Has Been Saved As Draft");
                open("/EMM/MMRequestTrading", "_self");
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        }
    });

}

function CreateDraftMMNonTrading() {
    let txtRequestNumber = $("#txtReqNumber").val();
    let txtRequestorName = $("#txtReqName").val();
    let txtRequestorEmail = $("#txtEmail").val();
    let txtPlantCode = $("#txtPlantCode").val();
    let txtPurchasing = $("#txtPurchasingGroup").val();
    let dpMMType = $("#dpMMType").val() + "-" + $("#dpMMType option:selected").text();
    let txtUOM = $("#txtUOM").val();
    let dpMaterialCategory = $("#dpMaterialCategory").val() + "-" + $("#dpMaterialCategory option:selected").text();
    let txtMaterialGroup = $("#txtMaterialGroup").val();
    let txtGLDesc = $("#txtGLDesc").val();
    let txtGL = $("#txtGL").val();
    let Purpose = $("#txtPurpose").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();
    let WorkflowRole = $("#txtWorkflowRole").val();
    let IndustrySector = $("#txtIndustrySector").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(filesUploads);

    console.log(fileupload[0]);
    let fileData = new FormData();


    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }



    fileData.append("IndustrySector", IndustrySector);

    fileData.append("WorkflowRole", WorkflowRole);
    fileData.append("RequestNumber", txtRequestNumber);
    fileData.append("MaterialCategory", dpMaterialCategory);
    fileData.append("PurchasingGroup", txtPurchasing);
    fileData.append("RequestorName", txtRequestorName);
    fileData.append("RequestorEmail", txtRequestorEmail);
    fileData.append("PlantCode", txtPlantCode);
    fileData.append("Purchasing", txtPurchasing);
    fileData.append("MMType", dpMMType);
    fileData.append("MaterialGroups", txtMaterialGroup);
    fileData.append("UOM", txtUOM);
    fileData.append("GL", txtGL);
    fileData.append("GLDesc", txtGLDesc);
    fileData.append("Purpose", Purpose);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("ValuationClass", ValuationClass);


    let ObjectData =
    {
        WorkflowRole: WorkflowRole,
        RequestNumber: txtRequestNumber,
        MaterialCategory: dpMaterialCategory,
        PurchasingGroup: txtPurchasing,
        RequestorName: txtRequestorName,
        RequestorEmail: txtRequestorEmail,
        PlantCode: txtPlantCode,
        Purchasing: txtPurchasing,
        MMType: dpMMType,
        MaterialGroups: txtMaterialGroup,
        UOM: txtUOM,
        GL: txtGL,
        GLDesc: txtGLDesc,
        Purpose: Purpose,
        MaterialDescription: MaterialDescription,
        ValuationClass: ValuationClass
    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/CreateDraftMMNonTrading',
        data: fileData,
        /*accepts: "application/json",*/
        processData: false,
        contentType: false,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error == false) {
                alert("MM Request Has Been Saved As A Draft");
                open("/EMM/MMRequestNonTrading", "_self");
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}

function CreateMMTrading() {
    let txtRequestNumber = $("#txtReqNumber").val();
    let txtRequestorName = $("#txtReqName").val();
    let txtRequestorEmail = $("#txtEmail").val();
    let txtPlantCode = $("#txtPlantCode").val();
    let txtPurchasing = $("#txtPurchasingGroup").val();
    let dpItemCategoryGroup = $("#dpItemCategoryGroup").val() + "-" + $("#dpItemCategoryGroup option:selected").text();
    let dpMMType = $("#dpMMType").val() + "-" + $("#dpMMType option:selected").text();
    let txtAuthorization = $("#txtAuthorization").val();
    let txtDistrChanel = $("#txtDistrChanel").val();
    let txtTaxData = $("#txtTaxData").val();
    let txtUOM = $("#txtUOM").val();
    let dpMaterialCategory = $("#dpMaterialCategory").val() + "-" + $("#dpMaterialCategory option:selected").text();
    let txtManuf = $("#txtManuf").val();
    let txtMaterialGroup = $("#txtMaterialGroup").val();
    let txtSerialNoProfile = $("#txtSerialNoProfile").val();
    let txtBatch = $("#dpBatch").val() + "-" + $("#dpBatch option:selected").text();
    let txtAvailability = $("#txtAvailability").val();
    let txtLoadingGrp = $("#txtLoadingGrp").val();
    let txtTransGrp = $("#txtTransGrp").val();
    let txtMRPType = $("#txtMRP").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let AcctAssmtGrpMat = $("#dpAcct").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let StoreLocation = $("#txtStoreLocation").val();

    let ObjectData =
    {
        RequestNumber: txtRequestNumber,
        MaterialCategory: dpMaterialCategory,
        PurchasingGroup: txtPurchasing,
        ItemCategoryGroup: dpItemCategoryGroup,
        RequestorName: txtRequestorName,
        RequestorEmail: txtRequestorEmail,
        PlantCode: txtPlantCode,
        Purchasing: txtPurchasing,
        MMType: dpMMType,
        Authorization: txtAuthorization,
        DistrChanel: txtDistrChanel,
        TaxData: txtTaxData,
        UOM: txtUOM,
        Batch: txtBatch,
        Manufacturer: txtManuf,
        MaterialGroups: txtMaterialGroup,
        Availability: txtAvailability,
        LoadingGrp: txtLoadingGrp,
        TransGrp: txtTransGrp,
        MRPType: txtMRPType,
        SerialNumber: txtSerialNoProfile,

        SalesOrg: SalesOrg,
        ProfitCentre: ProfitCentre,
        WarehouseNumber: WarehouseNumber,
        Purpose: Purpose,
        ExternalManufacturer: ExternalManufacturer,
        MaterialDescription: MaterialDescription,
        AcctAssmtGrpMat: AcctAssmtGrpMat,
        IndustrySector: IndustrySector,
        StoredLocation: StoreLocation
    };

    if (dpMaterialCategory == null || txtPlantCode == null || txtPurchasing == null || dpMMType == null || txtAuthorization == null || txtDistrChanel == null ||
        txtTaxData == null || txtUOM == null || txtBatch == null || txtManuf == null || txtMaterialGroup == null || txtAvailability == null ||
        txtLoadingGrp == null || txtTransGrp == null || txtMRPType == null || txtSerialNoProfile == null || SalesOrg == null || ProfitCentre == null ||
        WarehouseNumber == null || Purpose == null || ExternalManufacturer == null || MaterialDescription == null || AcctAssmtGrpMat == null ||
        IndustrySector == null) {
        alert("Untuk Pengajuan Approval Data Tidak Boleh Kosong, Periksa Field Mandatory");
    }
    else {
        $.ajax({
            async: false,
            type: "POST",
            url: '/EMM/CreateMMTrading',
            data: JSON.stringify(ObjectData),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error == false) {
                    alert("Submit MM Trading Berhasil");
                    open("/EMM/MMRequestTrading", "_self");


                }
                else {
                    alert(data.Data.Message);
                }
            },
            error: function (data) {

            }
        });
    }
}



function GetMMDetail(RequestNumber, Email) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDetail?&RequestNumber=' + RequestNumber,
        data: null,
        success: function (data) {
            if (data.Data.Error == false) {
                $("#txtReqDated").val(RequestDated);
                $("#txtReqNumber").val(RequestNumber);
                $("#txtItemCategoryGroup").val(data.Data.MMDetail.ItemCategoryGroup);
                $("#txtPlantCode").val(data.Data.MMDetail.PlantCode);
                $("#txtPurchasingGroup").val(data.Data.MMDetail.PurchasingGroup);
                $("#txtMM").val(data.Data.MMDetail.MMType);
                $("#txtAuthorization").val(data.Data.MMDetail.AuthorizationGroup);
                $("#txtMaterialCategory").val(data.Data.MMDetail.MaterialCategory);
                $("#txtDistrChanel").val(data.Data.MMDetail.DistrChanel);
                $("#txtUOM").val(data.Data.MMDetail.UOM);
                $("#txtTaxData").val(data.Data.MMDetail.TaxData);
                $("#txtExtend").val(data.Data.MMDetail.Extend);

                $("#txtSerialNumber").val(data.Data.MMDetail.SerialNumber);
                $("#txtManufacturer").val(data.Data.MMDetail.Manufacturer);
                $("#txtLoadingGrp").val(data.Data.MMDetail.LoadingGroup);
                $("#txtTransGrp").val(data.Data.MMDetail.TransGrp);
                $("#txtBatch").val(data.Data.MMDetail.Batch);
                $("#txtAvailability").val(data.Data.MMDetail.Availabilitys);
                $("#txtMaterialGrp").val(data.Data.MMDetail.MaterialGroup);
                $("#txtMRP").val(data.Data.MMDetail.MRPType);
                $("#txtGL").val(data.Data.MMDetail.GL);
                $("#txtGLDesc").val(data.Data.MMDetail.GLDesc);

            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        }
    });

}


function GetMMDetailView(RequestNumber, RequestDated) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDetail?&RequestNumber=' + RequestNumber,
        data: null,
        success: function (data) {
            if (data.Data.Error == false) {
                $("#txtReqDated").val(RequestDated);
                $("#txtReqNumber").val(RequestNumber);
                $("#txtItemCategoryGroup").val(data.Data.MMDetail.ItemCategoryGroup);
                $("#txtPlantCode").val(data.Data.MMDetail.PlantCode);
                $("#txtPurchasingGroup").val(data.Data.MMDetail.PurchasingGroup);
                $("#txtMM").val(data.Data.MMDetail.MMType);
                $("#txtAuthorization").val(data.Data.MMDetail.AuthorizationGroup);
                $("#txtMaterialCategory").val(data.Data.MMDetail.MaterialCategory);
                $("#txtDistrChanel").val(data.Data.MMDetail.DistrChanel);
                $("#txtUOM").val(data.Data.MMDetail.UOM);
                $("#txtTaxData").val(data.Data.MMDetail.TaxData);
                $("#txtExtend").val(data.Data.MMDetail.Extend);

                $("#txtSerialNumber").val(data.Data.MMDetail.SerialNumber);
                $("#txtManufacturer").val(data.Data.MMDetail.Manufacturer);
                $("#txtLoadingGrp").val(data.Data.MMDetail.LoadingGroup);
                $("#txtTransGrp").val(data.Data.MMDetail.TransGrp);
                $("#txtBatch").val(data.Data.MMDetail.Batch);
                $("#txtAvailability").val(data.Data.MMDetail.Availabilitys);
                $("#txtMaterialGrp").val(data.Data.MMDetail.MaterialGroup);
                $("#txtMRP").val(data.Data.MMDetail.MRPType);
                $("#txtGL").val(data.Data.MMDetail.GL);
                $("#txtGLDesc").val(data.Data.MMDetail.GLDesc);

                $("#txtSalesOrg").val(data.Data.MMDetail.SalesOrg);
                $("#txtProfitCentre").val(data.Data.MMDetail.ProfitCentre);
                $("#txtWarehouseNumber").val(data.Data.MMDetail.WarehouseNumber);
                $("#txtPurpose").val(data.Data.MMDetail.Purpose);
                $("#txtExternalManufacturer").val(data.Data.MMDetail.ExternalManufacturer);
                $("#txtMaterialDescription").val(data.Data.MMDetail.MaterialDescription);
                $("#txtValuationClass").val(data.Data.MMDetail.ValuationClass);
                $("#txtAcct").val(data.Data.MMDetail.Acct);

            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        }
    });

}


function GetMMDetailViewApprover(RequestNumber, RequestDated) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDetail?&RequestNumber=' + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error == false) {
                $("#txtReqDated").val(RequestDated);
                $("#txtReqNumber").val(RequestNumber);
                $("#txtItemCategoryGroup").val(data.Data.MMDetail.ItemCategoryGroup);
                $("#txtPlantCode").val(data.Data.MMDetail.PlantCode);
                $("#txtPurchasingGroup").val(data.Data.MMDetail.PurchasingGroup);
                $("#txtMM").val(data.Data.MMDetail.MMType);
                $("#txtAuthorization").val(data.Data.MMDetail.AuthorizationGroup);
                $("#txtMaterialCategory").val(data.Data.MMDetail.MaterialCategory);
                $("#txtDistrChanel").val(data.Data.MMDetail.DistrChanel);
                $("#txtUOM").val(data.Data.MMDetail.UOM);
                $("#txtTaxData").val(data.Data.MMDetail.TaxData);
                $("#txtExtend").val(data.Data.MMDetail.Extend);

                $("#txtSerialNumber").val(data.Data.MMDetail.SerialNumber);
                $("#txtManufacturer").val(data.Data.MMDetail.Manufacturer);
                $("#txtLoadingGrp").val(data.Data.MMDetail.LoadingGroup);
                $("#txtTransGrp").val(data.Data.MMDetail.TransGrp);
                $("#txtBatch").val(data.Data.MMDetail.Batch);
                $("#txtAvailability").val(data.Data.MMDetail.Availabilitys);
                $("#txtMaterialGrp").val(data.Data.MMDetail.MaterialGroup);
                $("#txtMRP").val(data.Data.MMDetail.MRPType);
                $("#txtGL").val(data.Data.MMDetail.GL);
                $("#txtGLDesc").val(data.Data.MMDetail.GLDesc);

                $("#txtSalesOrg").val(data.Data.MMDetail.SalesOrg);
                $("#txtProfitCentre").val(data.Data.MMDetail.ProfitCentre);
                $("#txtWarehouseNumber").val(data.Data.MMDetail.WarehouseNumber);
                $("#txtPurpose").val(data.Data.MMDetail.Purpose);
                $("#txtExternalManufacturer").val(data.Data.MMDetail.ExternalManufacturer);
                $("#txtMaterialDescription").val(data.Data.MMDetail.MaterialDescription);
                $("#txtValuationClass").val(data.Data.MMDetail.ValuationClass);
                $("#txtAcct").val(data.Data.MMDetail.Acct);

                $("#txtReqDated").val(data.Data.DataMMHeaderView.RequestDate);
                $("#txtReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);
                $("#txtReqEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#lbRole").text(data.Data.WorkflowRole);

                var btnReject = document.getElementById('btnReject');
                var btnApprove = document.getElementById('btnUpdateSubmit');
                var btnDisposisi = document.getElementById('btnDisposisi');
                var btnSourcing = document.getElementById('btnSourcing');
                var dpDisposisi = document.getElementById('dpDisposisi');
                var dpSourcing = document.getElementById('dpSourcing');
                var lbDisposisiTitle = document.getElementById('lbDisposisiTitle');
                var lbSourcingTitle = document.getElementById('lbSourcingTitle');
                var lbCKplant = document.getElementById('lbCKPlant');
                var ckPlant = document.getElementById('ckPlant');

                if (data.Data.WorkflowRole == "SCCP") {
                    btnReject.style.display = 'none';
                    btnApprove.style.display = 'none';
                    lbCKplant.style.display = 'none';
                    ckPlant.style.display = 'none';
                    btnSourcing.style.display = 'block';
                    btnDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    dpSourcing.style.display = 'block';
                    $("#lbDisposisiTitle").text("Disposisi Sourcing Lead");

                }
                if (data.Data.WorkflowRole == "Sourcing") {
                    btnReject.style.display = 'block';
                    btnApprove.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    btnDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'none';
                    btnSourcing.style.display = 'none';
                    lbCKplant.style.display = 'none';
                    ckPlant.style.display = 'none';

                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("Disposisi Sourcing Verifikator PIC");

                }
                if (data.Data.WorkflowRole == "CEG") {
                    btnReject.style.display = 'block';
                    btnApprove.style.display = 'block';
                    dpDisposisi.style.display = 'none';
                    btnSourcing.style.display = 'none';
                    btnDisposisi.style.display = 'none';
                    lbSourcingTitle.style.display = 'none';
                    lbCKplant.style.display = 'none';
                    ckPlant.style.display = 'none';
                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("");

                }
                if (data.Data.WorkflowRole == "Buyer SCCP") {
                    btnReject.style.display = 'none';
                    btnApprove.style.display = 'block';
                    btnSourcing.style.display = 'none';
                    btnDisposisi.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'none';
                    lbCKplant.style.display = 'block';
                    ckPlant.style.display = 'block';
                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("Disposisi Buyer SCCP");

                }


                var RoleData1 = "";
                var DataMaterial = data.Data.ListDisposisi;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].DisposisiSourcingLead + " '>" + DataMaterial[i].DisposisiSourcingLead + " </option>";

                }
                $("#dpDisposisi").append(RoleData1);



                var RoleData2 = "";
                var DataMaterial2 = data.Data.ListSourcing;
                for (var i = 0; i < DataMaterial2.length; i++) {
                    RoleData2 += "<option value = '" + DataMaterial2[i].EmailSourcings + " '>" + DataMaterial2[i].EmailSourcings + " </option>";
                }
                $("#dpSourcing").append(RoleData2);

            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}

function UpdateMMRequestSubmitTrading() {

    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let ItemCategoryGrp = $("#txtItemCategoryGrp").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let Authorization = $("#txtAuthorization").val();
    let MaterialCategory = $("#txtMaterialCategory").val();
    let DistrChanel = $("#txtDistrChanel").val();
    let UOM = $("#txtUOM").val();
    let TaxData = $("#txtTaxData").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Manufacturer = $("#txtManuf").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let Batch = $("#txtBatch").val();
    let Availability = $("#txtAvailability").val();
    let MaterialGrp = $("#txtMaterialGroup").val();
    let MRP = $("#txtMRP").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let AcctAssmtGrpMat = $("#txtAcct").val();
    let ProdHierarchy = $("#txtProd").val();
    let StoreLocation = $("#txtStoreLocation").val();
    let MM = $("#txtMM").val();
    let IndustrySector = $("#txtIndustrySector").val();


    let DataObject =
    {
        MMType: MM,
        StoreLocation: StoreLocation,
        ProdHierarchy: ProdHierarchy,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        ItemCategoryGroup: ItemCategoryGrp,
        PlantCode: PlantCode,
        Purchasing: Purchasing,
        Authorization: Authorization,
        MaterialCategory: MaterialCategory,
        DistrChanel: DistrChanel,
        UOM: UOM,
        TaxData: TaxData,
        SerialNumber: SerialNoProfile,
        Manufacturer: Manufacturer,
        LoadingGrp: LoadingGrp,
        TransGrp: TransGrp,
        Batch: Batch,
        Availability: Availability,
        MaterialGroups: MaterialGrp,
        MRPType: MRP,

        SalesOrg: SalesOrg,
        ProfitCentre: ProfitCentre,
        WarehouseNumber: WarehouseNumber,
        Purpose: Purpose,
        ExternalManufacturer: ExternalManufacturer,
        MaterialDescription: MaterialDescription,
        AcctAssmtGrpMat: AcctAssmtGrpMat,
        IndustrySector: IndustrySector
    };
    if (MaterialCategory == null || PlantCode == null || Purchasing == null || MM == null || Authorization == null || DistrChanel == null ||
        TaxData == null || UOM == null || Batch == null || Manufacturer == null || MaterialGrp == null || MaterialGrp == "" || Availability == null ||
        LoadingGrp == null || TransGrp == null || MRP == null || SerialNoProfile == null || SalesOrg == null || ProfitCentre == null ||
        WarehouseNumber == null || Purpose == null || ExternalManufacturer == null || MaterialDescription == null || AcctAssmtGrpMat == null ||
        IndustrySector == null) {
        alert("Untuk Pengajuan Approval Data Tidak Boleh Kosong, Periksa Field Mandatory");
    }
    else {
        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/UpdateMMReqSubmitTrading",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error == true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Data Telah Diajukan Untuk Proses Approval ");
                    open("/EMM/MMRequestTrading", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}


function UpdateMMRequestSubmitTradingApproval() {

    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let ItemCategoryGrp = $("#txtItemCategoryGrp").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let Authorization = $("#txtAuthorization").val();
    let MaterialCategory = $("#txtMaterialCategory").val();
    let DistrChanel = $("#txtDistrChanel").val();
    let UOM = $("#txtUOM").val();
    let TaxData = $("#txtTaxData").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Manufacturer = $("#txtManuf").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let Batch = $("#txtBatch").val();
    let Availability = $("#txtAvailability").val();
    let MaterialGrp = $("#txtMaterialGroup").val();
    let MRP = $("#txtMRP").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let AcctAssmtGrpMat = $("#txtAcct").val();
    let ProdHierarchy = $("#txtProd").val();
    let StoreLocation = $("#txtStoreLocation").val();
    let MM = $("#txtMM").val();
    let IndustrySector = $("#txtIndustrySector").val();


    let DataObject =
    {
        MMType: MM,
        StoreLocation: StoreLocation,
        ProdHierarchy: ProdHierarchy,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqName,
        RequestorSNEmployee: SNEmployee,
        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        ItemCategoryGroup: ItemCategoryGrp,
        PlantCode: PlantCode,
        Purchasing: Purchasing,
        Authorization: Authorization,
        MaterialCategory: MaterialCategory,
        DistrChanel: DistrChanel,
        UOM: UOM,
        TaxData: TaxData,
        SerialNumber: SerialNoProfile,
        Manufacturer: Manufacturer,
        LoadingGrp: LoadingGrp,
        TransGrp: TransGrp,
        Batch: Batch,
        Availability: Availability,
        MaterialGroups: MaterialGrp,
        MRPType: MRP,

        SalesOrg: SalesOrg,
        ProfitCentre: ProfitCentre,
        WarehouseNumber: WarehouseNumber,
        Purpose: Purpose,
        ExternalManufacturer: ExternalManufacturer,
        MaterialDescription: MaterialDescription,
        AcctAssmtGrpMat: AcctAssmtGrpMat,
        IndustrySector: IndustrySector
    };
    if (MaterialCategory == null || PlantCode == null || Purchasing == null || MM == null || Authorization == null || DistrChanel == null ||
        TaxData == null || UOM == null || Batch == null || Manufacturer == null || MaterialGrp == null || MaterialGrp == "" || Availability == null ||
        LoadingGrp == null || TransGrp == null || MRP == null || SerialNoProfile == null || SalesOrg == null || ProfitCentre == null ||
        WarehouseNumber == null || Purpose == null || ExternalManufacturer == null || MaterialDescription == null || AcctAssmtGrpMat == null ||
        IndustrySector == null) {
        alert("Untuk Pengajuan Approval Data Tidak Boleh Kosong, Periksa Field Mandatory");
    }
    else {
        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/UpdateMMReqSubmitTradingApproval",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error == true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Data Telah Diajukan Untuk Proses Approval ");
                    open("/EMM/MMApprovalRequestViewTrading", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}

function CekPlantAll() {

    let valPlantCode = "";
    if ($('#ckPlants').is(':checked')) {
        console.log('check');

    }
    else {
        console.log('not check');


    }
    //console.log(valPlantCode);
}

function UpdateMMRequestSubmitNonTradingApproval() {

    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtReqEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let PurchasingGrp = $("#txtPurchasingGroup").val();
    let MaterialCategory = $("#txtMaterialCategory").val();

    let MaterialGrp = $("#txtMaterialGroup").val();
    let GL = $("#txtGL").val();
    let GLDesc = $("#txtGLDesc").val();


    let Purpose = $("#txtPurpose").val();

    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let IndustrySector = $("#txtIndustrySector").val();
    //let MaterialType = $("#txtMM").val();
    let UOM = $("#txtUOM").val();
    let Reason = $("#txtReason").val();
    let EmailSourcings = "";
    if ($("#lbRole").val() == "SCCP") {
        EmailSourcings = $("dpSourcing").val();

    }
    else {
        EmailSourcings = $("dpSourcing").val("");

    }

    let valPlantCode = "";
    if ($('#ckPlant').is(':checked')) {
        valPlantCode = "All";
    }
    else {
        valPlantCode = $("#txtPlantCode").val();

    }
    let DataObject =
    {
        EmailSourcing: EmailSourcings,
        Reason: Reason,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        PlantCode: valPlantCode,
        PurchasingGroup: PurchasingGrp,
        MaterialCategory: MaterialCategory,
        UOM: UOM,
        MaterialGroups: MaterialGrp,
        GL: GL,
        GLDesc: GLDesc,
        Purpose: Purpose,
        MaterialDescription: MaterialDescription,
        ValuationClass: ValuationClass,
        IndustrySector: IndustrySector
        // MaterialType: MaterialType
    };
    if (PurchasingGrp == null || valPlantCode == null || UOM == null
        || GL == null || GLDesc == null || Purpose == null || MaterialDescription == null || ValuationClass == null) {
        alert("Value Must Be Inputted");
    }
    else {

        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/UpdateMMReqSubmitNonTradingApproval",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error == true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Data Have Been Updated See The OutComing Status ");
                    open("/EMM/MMApprovalRequestViewNonTrading", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}




function UpdateMMRequestSubmitNonTrading() {

    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let PlantCode = $("#txtPlantCode").val();
    let PurchasingGrp = $("#txtPurchasingGroup").val();
    let MaterialCategory = $("#txtMaterialCategory").val();

    let MaterialGrp = $("#txtMaterialGroup").val();
    let GL = $("#txtGL").val();
    let GLDesc = $("#txtGLDesc").val();


    let Purpose = $("#txtPurpose").val();

    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let MaterialType = $("#dpMMType").val();
    let UOM = $("#txtUOM").val();
    let WorkflowRole = $("#txtWorkflowRole").val();

    // let filesUploads = $('#MMDoc').get(0);
    //let fileupload = filesUploads.files;
    //console.log(fileupload);
    //console.log(fileupload[0]);
    let fileData = new FormData();
    //let fileLength = fileupload.length;

    //    for (let i = 0; i < fileupload.length; i++) {
    //        fileData.append("Files", fileupload[i]);
    //    }

    fileData.append("IndustrySector", IndustrySector);
    fileData.append("WorkflowRole", WorkflowRole);
    fileData.append("RequestNumber", ReqNumber);
    fileData.append("MaterialCategory", MaterialCategory);
    fileData.append("PurchasingGroup", PurchasingGrp);
    fileData.append("RequestorName", ReqName);
    fileData.append("RequestorEmail", ReqEmail);
    fileData.append("PlantCode", PlantCode);
    fileData.append("Purchasing", PurchasingGrp);
    fileData.append("MMType", MaterialType);
    fileData.append("MaterialGroups", MaterialGrp);
    fileData.append("UOM", UOM);
    fileData.append("GL", GL);
    fileData.append("GLDesc", GLDesc);
    fileData.append("Purpose", Purpose);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("ValuationClass", ValuationClass);

    let DataObject =
    {
        WorkflowRole: WorkflowRole,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,

        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        PlantCode: PlantCode,
        PurchasingGroup: PurchasingGrp,
        MaterialCategory: MaterialCategory,
        UOM: UOM,

        MaterialGroups: MaterialGrp,

        GL: GL,
        GLDesc: GLDesc,

        Purpose: Purpose,

        MaterialDescription: MaterialDescription,
        ValuationClass: ValuationClass,
        IndustrySector: IndustrySector,
        MaterialType: MaterialType
    };
    if (PurchasingGrp == null || PurchasingGrp == "" || PlantCode == "" || PlantCode == null || MaterialType == null || MaterialGrp == null || MaterialGrp == "" || UOM == null
        || UOM == "" || GL == "" || GL == null || GLDesc == "" || GLDesc == null || Purpose == "" || Purpose == null || MaterialDescription == "" || MaterialDescription == null || ValuationClass == "" || ValuationClass == null) {
        alert("Untuk Proses Pengajuan Approval Data Harus Diisi, Tidak Boleh Kosong");
    }
    else {

        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/UpdateMMReqSubmitNonTrading",
            data: fileData,
            /*accepts: "application/json",*/
            processData: false,
            contentType: false,

            success: function (data) {
                if (data.Data.Error == true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Data Telah Diupdate dan Diajukan Untuk Proses Approval");
                    open("/EMM/MMRequestNonTrading", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}

function UpdateMMRequestDraftTrading() {
    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let ItemCategoryGrp = $("#txtItemCategoryGrp").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let Authorization = $("#txtAuthorization").val();
    let MaterialCategory = $("#txtMaterialCategory").val();
    let DistrChanel = $("#txtDistrChanel").val();
    let UOM = $("#txtUOM").val();
    let TaxData = $("#txtTaxData").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Manufacturer = $("#txtManuf").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let Batch = $("#txtBatch").val();
    let Availability = $("#txtAvailability").val();
    let MaterialGrp = $("#txtMaterialGroup").val();
    let MRP = $("#txtMRP").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let AcctAssmtGrpMat = $("#txtAcct").val();
    let ProdHierarchy = $("#txtProd").val();
    let StoreLocation = $("#txtStoreLocation").val();
    let MM = $("#txtMM").val();
    let IndustrySector = $("#txtIndustrySector").val();


    let DataObject =
    {
        IndustrySector: IndustrySector,
        MMType: MM,
        ProdHierarchy: ProdHierarchy,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        ItemCategoryGroup: ItemCategoryGrp,
        PlantCode: PlantCode,
        Purchasing: Purchasing,
        StoreLocation: StoreLocation,

        Authorization: Authorization,
        MaterialCategory: MaterialCategory,
        DistrChanel: DistrChanel,
        UOM: UOM,
        TaxData: TaxData,
        SerialNumber: SerialNoProfile,
        Manufacturer: Manufacturer,
        LoadingGrp: LoadingGrp,
        TransGrp: TransGrp,
        Batch: Batch,
        Availability: Availability,
        MaterialGroups: MaterialGrp,
        MRPType: MRP,
        SalesOrg: SalesOrg,
        ProfitCentre: ProfitCentre,
        WarehouseNumber: WarehouseNumber,
        Purpose: Purpose,
        ExternalManufacturer: ExternalManufacturer,
        MaterialDescription: MaterialDescription,
        AccAssmtGrpMat: AcctAssmtGrpMat
    };
    if (MaterialCategory == null || PlantCode == null || Purchasing == null || MM == null || Authorization == null || DistrChanel == null ||
        TaxData == null || UOM == null || Batch == null || Manufacturer == null || MaterialGrp == null || Availability == null ||
        LoadingGrp == null || TransGrp == null || MRP == null || SerialNoProfile == null || SalesOrg == null || ProfitCentre == null ||
        WarehouseNumber == null || Purpose == null || ExternalManufacturer == null || MaterialDescription == null || AcctAssmtGrpMat == null ||
        IndustrySector == null) {
        alert("Untuk Pengajuan Approval Data Tidak Boleh Kosong, Periksa Field Mandatory");
    }
    else {
        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/UpdateMMReqDraftTrading",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error == true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Data Telah Terupdate");
                    open("/EMM/MMRequestTrading", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
}

function UpdateMMRequestDraftNonTrading() {
    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let PlantCode = $("#txtPlantCode").val();
    let PurchasingGrp = $("#txtPurchasingGroup").val();
    let MaterialCategory = $("#txtMaterialCategory").val();

    let MaterialGrp = $("#txtMaterialGroup").val();
    let GL = $("#txtGL").val();
    let GLDesc = $("#txtGLDesc").val();


    let Purpose = $("#txtPurpose").val();

    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let MaterialType = $("#dpMMType").val();
    let UOM = $("#txtUOM").val();
    let WorkflowRole = $("#txtWorkflowRole").val();

    let DataObject =
    {
        WorkflowRole: WorkflowRole,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,

        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        PlantCode: PlantCode,
        PurchasingGroup: PurchasingGrp,
        MaterialCategory: MaterialCategory,
        UOM: UOM,

        MaterialGroups: MaterialGrp,

        GL: GL,
        GLDesc: GLDesc,

        Purpose: Purpose,

        MaterialDescription: MaterialDescription,
        ValuationClass: ValuationClass,
        IndustrySector: IndustrySector,
        MaterialType: MaterialType
    };

    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/UpdateMMReqDraftNonTrading",
        data: JSON.stringify(DataObject),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error == true) {
                alert("Service Error " + data.Data.Message);
            }
            else {
                alert("Data Telah Terupdate");
                open("/EMM/MMRequestNonTrading", "_self");

            }
        },
        error: function (data) {

        }
    });

}


function GetMMDetailForView(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/GetMMDetailForEdit?&RequestNumber=" + RequestNumber,
        data: null,
        success: function (data) {
            if (data.Data.Error == false) {
                if (data.Data.DataMMHeaderView.SAPMMNumber == "null") {
                    $("#lbSAPMMNumber").text(data.Data.DataMMHeaderView.SAPMMNumber);

                }
                else {
                    $("#lbSAPMMNumber").text("-");

                }
                $("#lbReqDated").val(data.Data.DataMMHeaderView.RequestDate);
                $("#lbReqNumber").text(RequestNumber);
                $("#lbReqEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#lbSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
                // $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);

                $("#lbReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#lbReqBusiness").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#lbReqDepartmen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);

                $("#txtItemCategoryGrp").text(data.Data.DataMMRequestDetail.ItemCategoryGroup);

                $("#lbPlant").text(data.Data.DataMMRequestDetail.PlantCode);
                $("#lbPurchasing").text(data.Data.DataMMRequestDetail.PurchasingGroup);
                $("#lbMMType").text(data.Data.DataMMRequestDetail.MMType);
                //$("#txtAuthorization").val(data.Data.DataMMRequestDetail.AuthorizationGroup);
                $("#lbMaterialCategory").text(data.Data.DataMMRequestDetail.MaterialCategory);

                //$("#txtDistrChanel").val(data.Data.DataMMRequestDetail.DistrChanel);
                $("#lbUOM").text(data.Data.DataMMRequestDetail.UOM);
                // $("#txtTaxData").val(data.Data.DataMMRequestDetail.TaxData);
                // $("#txtExtend").val(data.Data.DataMMRequestDetail.Extend);

                // $("#txtSerialNoProfile").val(data.Data.DataMMRequestDetail.SerialNumber);
                $("#txtManuf").text(data.Data.DataMMRequestDetail.Manufacturer);
                $("#txtLoadingGrp").text(data.Data.DataMMRequestDetail.LoadingGroup);
                $("#txtTransGrp").text(data.Data.DataMMRequestDetail.TransGrp);
                $("#txtBatch").text(data.Data.DataMMRequestDetail.Batch);
                $("#txtAvailability").text(data.Data.DataMMRequestDetail.Availabilitys);
                $("#lbMaterialGroup").text(data.Data.DataMMRequestDetail.MaterialGroup);
                $("#txtMRP").text(data.Data.DataMMRequestDetail.MRPType);
                $("#lbGL").text(data.Data.DataMMRequestDetail.GL);
                $("#lbGLDesc").text(data.Data.DataMMRequestDetail.GLDesc);

                $("#lbValuation").text(data.Data.DataMMRequestDetail.ValuationClass);
                $("#lbPurpose").text(data.Data.DataMMRequestDetail.Purpose);
                $("#txtWarehouseNumber").text(data.Data.DataMMRequestDetail.WarehouseNumber);
                $("#txtExternalManufacturer").text(data.Data.DataMMRequestDetail.ExternalManufacturer);
                $("#lbMaterialDescription").text(data.Data.DataMMRequestDetail.MaterialDescription);
                $("#txtProfit").text(data.Data.DataMMRequestDetail.ProfitCentre);
                $("#txtSalesOrg").text(data.Data.DataMMRequestDetail.SalesOrg);
                $("#lbIndustrySector").text(data.Data.DataMMRequestDetail.IndustrySector);
                $("#txtProd").text(data.Data.DataMMRequestDetail.ProdHierarchy);
                $("#txtStoreLocation").text(data.Data.DataMMRequestDetail.StoredLocation);
                $("#txtMM").text(data.Data.DataMMRequestDetail.MMType);
                $("#txtAcct").text(data.Data.DataMMRequestDetail.AcctAssmtGrpMat);
                //$("#txtWorkflowRole").text(data.Data.EmployeeDetail.WorkflowRole);
                $("#btnDoc").html(data.Data.DataMMRequestDetail.FileNames);
                $("#btnDoc").attr("href", data.Data.DataMMRequestDetail.FileUrl)

            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        }
    });

}


function GetMMDetailForEdit(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/GetMMDetailForEdit?&RequestNumber=" + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error == false) {
                $("#txtReqDate").val(data.Data.DataMMHeaderView.RequestDate);
                $("#txtReqNumber").val(RequestNumber);

                $("#txtEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#txtSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
                $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);

                $("#txtReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#txtBusinessArea").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#txtDepartemen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);

                $("#txtItemCategoryGrp").val(data.Data.DataMMRequestDetail.ItemCategoryGroup);

                $("#txtPlantCode").val(data.Data.DataMMRequestDetail.PlantCode);
                $("#txtPurchasingGroup").val(data.Data.DataMMRequestDetail.PurchasingGroup);
                // $("#txtMMNumber").val(data.Data.DataMMRequestDetail.MMType);
                $("#txtAuthorization").val(data.Data.DataMMRequestDetail.AuthorizationGroup);
                $("#txtMaterialCategory").val(data.Data.DataMMRequestDetail.MaterialCategory);

                $("#txtDistrChanel").val(data.Data.DataMMRequestDetail.DistrChanel);
                $("#txtUOM").val(data.Data.DataMMRequestDetail.UOM);
                $("#txtTaxData").val(data.Data.DataMMRequestDetail.TaxData);
                $("#txtExtend").val(data.Data.DataMMRequestDetail.Extend);

                $("#txtSerialNoProfile").val(data.Data.DataMMRequestDetail.SerialNumber);
                $("#txtManuf").val(data.Data.DataMMRequestDetail.Manufacturer);
                $("#txtLoadingGrp").val(data.Data.DataMMRequestDetail.LoadingGroup);
                $("#txtTransGrp").val(data.Data.DataMMRequestDetail.TransGrp);
                $("#txtBatch").val(data.Data.DataMMRequestDetail.Batch);
                $("#txtAvailability").val(data.Data.DataMMRequestDetail.Availabilitys);
                $("#txtMaterialGroup").val(data.Data.DataMMRequestDetail.MaterialGroup);
                $("#txtMRP").val(data.Data.DataMMRequestDetail.MRPType);
                $("#txtGL").val(data.Data.DataMMRequestDetail.GL);
                $("#txtGLDesc").val(data.Data.DataMMRequestDetail.GLDesc);

                $("#txtValuation").val(data.Data.DataMMRequestDetail.ValuationClass);
                $("#txtPurpose").val(data.Data.DataMMRequestDetail.Purpose);
                $("#txtWarehouseNumber").val(data.Data.DataMMRequestDetail.WarehouseNumber);
                $("#txtExternalManufacturer").val(data.Data.DataMMRequestDetail.ExternalManufacturer);
                $("#txtMaterialDescription").val(data.Data.DataMMRequestDetail.MaterialDescription);
                $("#txtProfit").val(data.Data.DataMMRequestDetail.ProfitCentre);
                $("#txtSalesOrg").val(data.Data.DataMMRequestDetail.SalesOrg);
                $("#txtIndustrySector").val(data.Data.DataMMRequestDetail.IndustrySector);
                $("#txtProd").val(data.Data.DataMMRequestDetail.ProdHierarchy);
                $("#txtStoreLocation").val(data.Data.DataMMRequestDetail.StoredLocation);
                $("#txtMM").val(data.Data.DataMMRequestDetail.MMType);
                $("#txtAcct").val(data.Data.DataMMRequestDetail.AcctAssmtGrpMat);
                $("#txtWorkflowRole").val(data.Data.EmployeeDetail.WorkflowRole);
                $("#lbDoc").html(data.Data.DataMMRequestDetail.FileNames);
                $("#lbDoc").attr("href", data.Data.DataMMRequestDetail.FileUrl)
            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}

function Approve(RequestNumber) {
    let Reason = $("#txtReason").val();

    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/Approve?&RequestNumber=" + RequestNumber + "&Reason=" + Reason,
        data: null,

        success: function (data) {
            if (data.Data.Error == true) {
                alert("Service Error " + data.Data.Message);
            }
            else {
                alert("Request Have Been Approved");
                location.reload();

            }
        },
        error: function (data) {

        }
    });
}


function LoadUOM() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT006',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbUOM').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    data: data.Data.ListT006,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Satuan', data: 'MSEHI'

                        },
                        {
                            title: 'Description', data: 'TEXT'
                        }

                    ]

                });
                $('#tbUOM tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MSEHI = Data.MSEHI;

                    $("#txtUOM").val(MSEHI + "-" + Data.TEXT);
                    var UOMmodal = document.getElementById('UOMModal');
                    UOMmodal.style.display = 'none';
                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}
function LoadCEPC() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetCEPC',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbCEPC').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: false,
                    searching: true,
                    data: data.Data.ListCEPC,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        { title: 'Id', data: 'Id' },
                        {
                            title: 'PRCTR', data: 'PRCTR'

                        },
                        {
                            title: 'MCTXT', data: 'MCTXT'
                        }

                    ]

                });
                $('#tbCEPC tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();

                    $("#txtProfit").val(Data.PRCTR + "-" + Data.MCTXT);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}


function LoadESKN() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetESKN',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbESKN').DataTable({
                    "bDestroy": true,

                    paging: false,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListESKN,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        { data: 'Id' },
                        {
                            data: 'SAKTO'

                        }


                    ]

                });
                $('#tbESKN tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let SAKTO = Data.SAKTO;

                    $("#txtGL").val(SAKTO);
                    $("#txtGLDesc").val(SAKTO);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}


function LoadShowExtend() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMPlant',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbExtend').DataTable({
                    "bDestroy": true,

                    paging: false,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMPlant,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        { data: 'PlantCode' },
                        {
                            data: 'Name1'

                        },
                        {
                            data: 'Name2'
                        },
                        { data: 'HouseNumberandStreet' },
                        { data: 'PostCode' },
                        { data: 'City' },
                        { data: 'CTR' },
                        { data: 'CTRName' },
                        { data: 'RG' },
                        { data: 'Descriptions' },
                        { data: 'Addresss' },

                    ]


                });
                $('#tbExtend tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let PlantCode = Data.PlantCode;

                    $("#txtExtend").val(PlantCode);

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });
}

function LoadItemCategoryGroup() {
    $.ajax({
        url: '/EMM/GetMMItemCategoryGroup', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error == false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListItemCategoryGroup;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].ID + " '>" + DataMaterial[i].Prefix + "-" + DataMaterial[i].Descriptions + " </option>";
                }
                $("#dpItemCategoryGroup").append(RoleData1);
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

function RemoveMM(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SoftDeleteMMRequest?&RequestNumber=' + RequestNumber,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                alert("Data MM Request dengan Request Number " + RequestNumber + " Berhasil Di Delete");
                location.reload();
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (data) {
            alert("Service Error");
        }
    });
}

function ValidasiEditRemove(RequestNumber) {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/ValidasiEditDelete?&RequestNumber=' + RequestNumber,
        data: null,

        success: function (data) {

            if (data.Data.Error == true) {
                alert(data.Data.Message);
            }
            else {
                open("/EMM/MMEditRequestFormNonTrading?&RequestNumber=" + RequestNumber, "_Self");

            }

        },
        error: function (data) {

        }
    });
}

function ValidasiRemove(RequestNumber) {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/ValidasiEditDelete?&RequestNumber=' + RequestNumber,
        data: null,

        success: function (data) {

            if (data.Data.Error == true) {
                alert(data.Data.Message);
            }
            else {
                RemoveMM(RequestNumber);

            }

        },
        error: function (data) {

        }
    });
}


function LoadMMRequestNonTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMRequestNonTrading',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbMMRequestNonTrading').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListMMHeaderView,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnView" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button> <button title="Edit MM Request" type="button" id="btnEdit"  class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil"></i></button> <button title="Remove MM Request" type="button" id="btnRemove"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i></button>';
                            }
                        },

                        {
                            "bSortable": true, title: 'Request Number', data: 'RequestNumber',
                            render: function (data, type, row) {
                                return '<button type="button" title="View Detail MM Request" id="btnReq" class="btn btn-link">' + data + '</button>'
                            }
                        },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approver (CEG|Sourcing Lead|Buyer SCCP)', data: 'Approver'
                        },
                        {
                            title: 'PIC Sourcing', data: 'PICSourcing'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus',
                            render: function (data, type, row) {
                                if (data == "Draft") {
                                    return '<Label  class="customDraft">' + data + '</Label>'
                                }
                                if (data == "Waiting For CEG/BPO Review") {
                                    return '<Label class="customCEG">' + data + '</Label>'
                                }
                                if (data == "Completed") {
                                    return '<Label class="customCompleted">' + data + '</Label>'
                                }
                                if (data == "Buyer SCCP Review") {
                                    return '<Label class="customBuyer">' + data + '</Label>'
                                }
                                if (data == "Waiting For Sourcing Review") {
                                    return '<Label class="customSourcing">' + data + '</Label>'
                                }
                                if (data == "Rejected By CEG/BPO") {
                                    return '<Label class="customRejected">' + data + '</Label>'
                                }
                                else {
                                    return '<Label class="customOther">' + data + '</Label>'

                                }
                            }
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnReq', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    open("/EMM/MMRequestViewNonTrading?&RequestNumber=" + RN, "_self");

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    var ViewModal = document.getElementById('ViewModal');

                    ViewModal.style.display = 'block';
                    //GetMMDetailView(RN, RD);
                    GetWorkflowLog(RN);

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    ValidasiEditRemove(Data.RequestNumber);

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    ValidasiRemove(Data.RequestNumber);



                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }
    });

}

function LoadMMRequestTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMRequestTrading',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbMMRequest').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListMMHeaderView,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {

                                return '<button type="button" id="btnView"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button > <button type="button" id="btnEdit"  class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil"></i></button ><button type="button" id="btnRemove"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i></button>';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'RequestNumber' },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approver', data: 'Approver'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbMMRequest tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    var ViewModal = document.getElementById('ViewModal');

                    ViewModal.style.display = 'block';
                    //GetMMDetailView(RN, RD);
                    GetWorkflowLog(RN);

                });

                $('#tbMMRequest tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus == "Waiting For Approval" || Data.ApprovalStatus == "Approved") {
                        alert("Data Tidak bisa Di Edit");
                    }
                    else {
                        open("/EMM/MMEditRequestFormTrading?&RequestNumber=" + Data.RequestNumber, "_Self");
                    }

                });

                $('#tbMMRequest tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    if (Data.ApprovalStatus == "Waiting For Approval" || Data.ApprovalStatus == "Approved" || Data.ApprovalStatus == "Revised") {
                        alert("Data Tidak bisa Di Hapus");
                    }
                    else {
                        let RN = Data.RequestNumber;
                        RemoveMM(RN);
                    }

                });
            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}


function LoadIndustry() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT137',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbIndustry').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListIndustrySector,
                    columns: [


                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnSelect"  class="btn btn-info detail">' +
                                    'Select </button> ';
                            }
                        },


                        {
                            title: 'Id', data: 'Id'
                        },
                        {
                            title: 'MBRSH', data: 'MBRSH'
                        }

                    ]

                });
                $('#tbIndustry tbody').on('click', '#btnSelect', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();

                    let MBRSH = Data.MBRSH;
                    $("#txtIndustrySector").val(MBRSH);

                });

            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}
function Disposisi() {
    let RequestNumber = $("#txtReqNumber").val();
    let EmailDispo = $("#dpDisposisi").val();
    let Reason = $("#txtReason").val();
    if (Reason == "" || Reason == null) {
        alert("Untuk Penggantian Approval Harus Disertai Reason");
    }
    else {
        $.ajax({
            async: false,
            type: "GET",
            url: '/EMM/Disposisi?&EmailDispo=' + EmailDispo + "&RequestNumber=" + RequestNumber + "&Reason=" + Reason,
            data: null,

            success: function (data) {

                if (data.Data.Error == false) {
                    alert("You Are No Longer Authorized To View The Request");
                    open("/EMM/MMApprovalRequestViewNonTrading", "_self");
                }
                else {
                    alert("Service Error " + data.Data.Message);
                }

            },
            error: function (data) {

            }
        });

    }
}

function AssignSourcingPIC() {
    let RequestNumber = $("#txtReqNumber").val();
    let EmailSourcing = $("#dpSourcing").val();
    let ReqDate = $("#txtReqDate").val();
    let ReqNumber = $("#txtReqNumber").val();
    let ReqEmail = $("#txtReqEmail").val();
    let SNEmployee = $("#txtSNEmployee").val();
    let ReqName = $("#txtReqName").val();
    let BusinessArea = $("#txtBusinessArea").val();
    let Departemen = $("#txtDepartemen").val();
    let PlantCode = $("#txtPlantCode").val();
    let PurchasingGrp = $("#txtPurchasingGroup").val();
    let MaterialCategory = $("#txtMaterialCategory").val();

    let MaterialGrp = $("#txtMaterialGroup").val();
    let GL = $("#txtGL").val();
    let GLDesc = $("#txtGLDesc").val();


    let Purpose = $("#txtPurpose").val();

    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let MaterialType = $("#txtMM").val();
    let UOM = $("#txtUOM").val();
    let Reason = $("#txtReason").val();
    let DataObject =
    {
        EmailSourcing: EmailSourcing,
        RequestNumber: RequestNumber,
        Reason: Reason,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        RequestorName: ReqName,
        BusinessArea: BusinessArea,
        Departemen: Departemen,
        PlantCode: PlantCode,
        PurchasingGroup: PurchasingGrp,
        MaterialCategory: MaterialCategory,
        UOM: UOM,
        MaterialGroups: MaterialGrp,
        GL: GL,
        GLDesc: GLDesc,
        Purpose: Purpose,
        MaterialDescription: MaterialDescription,
        ValuationClass: ValuationClass,
        IndustrySector: IndustrySector,
        MaterialType: MaterialType
    }
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/UpdateMMReqSubmitNonTradingApproval',
        data: JSON.stringify(DataObject),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error == false) {
                alert("The Request Have Been Proceed To Next Phase");
                open("/EMM/MMApprovalRequestViewNonTrading", "_self");

            }
            else {
                alert("Error : " + data.Data.Message);

            }
        },
        error: function (data) {

        }
    });
}


function CheckSAPConnection() {
    let S = "";
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/CheckSAPConnection',
        data: null,

        success: function (data) {
            alert(data.Data.Message);
        },
        error: function (data) {

        }
    });
}

function LoadMMRequestForApproverNonTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMRequestForApproverNonTrading',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbApprovalRequestNonTrading').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMHeaderView,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnView" class="btn btn-warning">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'RequestNumber' },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approval Status', data: 'StatusWorkflowDesc'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbApprovalRequestNonTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;


                    open("/EMM/MMApprovalViewNonTrading?&RequestNumber=" + RN, "_self");
                    //GetMMDetailView(RN, RD);

                });



            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}
function LoadMMRequestForApproverTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMRequestForApproverTrading',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbApprovalRequestTrading').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMHeaderView,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnView" class="btn btn-warning">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'RequestNumber' },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approval Status', data: 'StatusWorkflowDesc'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbApprovalRequestTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = x.row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;


                    open("/EMM/MMApprovalViewTrading?&RequestNumber=" + RN, "_self");
                    //GetMMDetailView(RN, RD);

                });



            }
            else {
                alert("Service Error " + data.Data.Message);
            }
        },
        error: function (e) {
            alert("Service Error : " + e.responseJSON.message);
            console.log(e);
        }
    });

}
