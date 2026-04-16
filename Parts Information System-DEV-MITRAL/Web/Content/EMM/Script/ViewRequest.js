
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
                    RoleData1 += "<option value = '" + DataMaterial[i].MaterialTypeID+ " '>" + DataMaterial[i].Descriptions + " </option>";
                }
                $("#dpMMType").append(RoleData1);
            }
        else
            {
                alert("Error Pada Service " + data.Data.Message);
        }
        },
        error: function (error) {
            console.log(error);
        }
    });

}

function LoadDPUOM() {
    $.ajax({
        url: '/EMM/GetT006', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT006;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].MSEHI + "-" + DataMaterial[i].TEXT + " '>" + DataMaterial[i].MSEHI + " </option>";
                }
                let text = "<input type='text' id='txtcari'/>";
                $("#dpUOM").append(RoleData1);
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

function LoadDPGL() {
    $.ajax({
        url: '/EMM/GetSKAT', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListSKAT;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].SAKNR + " '>" + DataMaterial[i].SAKNR + "-"+ DataMaterial[i].MCOD1 + "</option>";
                }
                let text = "<input type='text' id='txtcari'/>";
                $("#dpGL").append(RoleData1);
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

function LoadMaterialGroup() {
    $.ajax({
        url: '/EMM/GetMaterialGroup', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            // Handle the response from the controller here
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListMaterialDTO;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].MaterialGroupID + " '>" + DataMaterial[i].MaterialGroupID +"-" + DataMaterial[i].MaterialDesc + " </option>";
                }
                let text = "<input type='text' id='txtcari'/>";
                $("#dpMaterial").add(text);
                $("#dpMaterial").append(RoleData1);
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
                    RoleData1 += "<option value = '" + DataMaterial[i].Descriptions + " '>" + DataMaterial[i].Descriptions + " </option>";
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

function LoadDPMaterialCategory() {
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
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListMaterialCategory;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].MaterialCategoryID +" "+ "-" + DataMaterial[i].Descriptions + " '>" + DataMaterial[i].MaterialCategoryID + "-" + DataMaterial[i].Descriptions + " </option>";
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

function CheckPermissionCreateMM() {
    $.ajax({
        url: '/EMM/CheckPermissionCreateMM', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === true) {
                alert(data.Message);
            }
            else {
                open("/EMM/MMRequestFormNonTrading", "_self");
            }
        },
        error: function () {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }

    });
}

function CheckPermissionCreateMMTrading() {
    $.ajax({
        url: '/EMM/CheckPermissionCreateMM', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === true) {
                alert(data.Message);
            }
            else {
                open("/EMM/MMRequestFormTrading", "_self");
            }
        },
        error: function () {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }

    });
}

function LoadEmployee() {
    $.ajax({
        url: '/EMM/GetEmployeeLogon', // Replace with your controller and action names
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



function LoadMaterialList2(ValuationClass) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMatGroupNonTrading?&ValuationClass=' + ValuationClass,
        data: null,

        success: function (data) {

            if (data.Data.Error === false) {
                $('#tbMatGroup').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ViewListMatGroup,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnGetMatGroup" class="btn btn-primary">Select</button>';
                            }
                        },
                        { title: 'Material Group', data: 'MaterialGroup' },
                        { title: 'Descriptions', data: 'Descriptions' },

                        {
                            title: 'CEG', data: 'CEG'

                        },
                        {
                            title: 'Sourcing Lead', data: 'SourcingLead'
                        },
                       /* { title: 'Sourcing', data: 'EmailSourcing' },*/
                        { title: 'Buyer SCCP', data: 'BuyerSCCP' }


                    ]


                });
                $('#tbMatGroup tbody').on('click', '#btnGetMatGroup', function () {
                    // Get the DataTable API
                    var MaterialGroupModal = document.getElementById('MaterialGroupModal');
                    let Data = $('#tbMatGroup').DataTable().row($(this).parents('tr')).data();
                    let MFRPN = Data.MaterialGroup;
                    $("#txtMaterialGroup").val(MFRPN);
                    $("#txtDescMat").val(Data.Descriptions);

                    MaterialGroupModal.style.display = 'none';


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


function LoadMaterialList() {
    let Code = $("#txtMaterialGroup").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMaterialList?&ExistingCode=' + Code,
        data: null,

        success: function (data) {

            if (data.Data.Error === false) {
               $('#tbMatGroup').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMGroup,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnGetMatGroup" class="btn btn-primary">Select</button>';
                            }
                        },
                        { title: 'Material Group', data: 'MaterialGroup' },
                        { title: 'Descriptions', data: 'Descriptions' },

                        {
                            title: 'CEG', data: 'CEG'

                        },
                        {
                            title: 'Sourcing Lead', data: 'SourcingLead'
                        },
                        { title: 'Sourcing', data: 'EmailSourcing' },
                        { title: 'Buyer SCCP', data: 'BuyerSCCP' }


                    ]


                });
                $('#tbMatGroup tbody').on('click', '#btnGetMatGroup', function () {
                    // Get the DataTable API
                    var MaterialGroupModal = document.getElementById('MaterialGroupModal');
                    let Data = $('#tbMatGroup').DataTable().row($(this).parents('tr')).data();
                    let MFRPN = Data.MaterialGroup;
                    $("#txtMaterialGroup").val(MFRPN);
                    $("#txtDescMat").val(Data.Descriptions);

                    MaterialGroupModal.style.display = 'none';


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
                        { title:'Id',data: 'Id' },
                        {
                            title: 'MATNR',  data: 'MATNR'

                        },
                        {
                            title: 'MFRPN', data: 'MFRPN'
                        },
                        { title: 'XCHPF', data: 'XCHPF' },
                        { title:'MEINS',data: 'MEINS' }


                    ]


                });
                $('#tbManuf tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();
                    let MFRPN = Data.MFRPN;

                    $("#txtManuf").val(MFRPN+"-"+Data.MEINS);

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


function LoadHierarkiMM() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetHierarkiMM',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbMMHirarki').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,

                    data: data.Data.ListHierarkiMM,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button title="Edit MM Hirarki" type="button" id="btnEdit"  class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },
                        {
                            title: 'Id', data: 'Id'

                        },
                        {
                            title: 'Material Group', data: 'MaterialGroup'
                        },
                        { title: 'CEG', data: 'CEG' },
                        {
                            title: 'SCCP', data: 'SourcingLead'

                        },
                        {
                            title: 'Disposisi SCCP', data: 'DisposisiSourcingLead'
                        },
                        { title: 'Sourcing', data: 'EmailSourcing' },
                        {
                            title: 'Disposisi Sourcing', data: 'DisposisiEmailSourcing'

                        },
                        {
                            title: 'Buyer SCCP', data: 'BuyerSCCP'
                        },
                        { title: 'Disposisi Buyer SCCP', data: 'DisposisiBuyerSCCP' }


                    ]


                });
                $('#tbMMHirarki tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = x.row($(this).parents('tr')).data();

                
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

function LoadBatchNonTradingByValuationClass(ValuationClass) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMatGroupNonTrading?&ValuationClass=' + ValuationClass,
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                $('#tbBatch').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,

                    data: data.Data.ViewListMatGroup,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title: 'Material Group', data: 'MaterialGroup'

                        },
                        {
                            title: 'Description', data: 'Descriptions'
                        },
                        { title: 'CEG', data: 'CEG' },
                        { title: 'Sourcing Lead', data: 'SourcingLead' },
                        { title: 'Buyer SCCP', data: 'BuyerSCCP' }


                    ]


                });
                $('#tbBatch tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = $('#tbBatch').DataTable().row($(this).parents('tr')).data();
                    let MATKL = Data.MaterialGroup;

                    $("#txtMaterialGroup").val(MATKL);
                    $("#txtMatDesc").val(Data.Descriptions);
                    $("#txtPICApproval").val(Data.CEG+","+Data.SourcingLead+","+Data.BuyerSCCP);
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

function LoadBatchNonTrading() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT023NonTrading',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                $('#tbBatch').DataTable({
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

                    let Data = $('#tbBatch').DataTable().row($(this).parents('tr')).data();
                    let MATKL = Data.MATKL;

                    $("#txtMaterialGroup").val(MATKL);
                    $("#txtMatDesc").val(Data.Description);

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
                 $('#tbBatch').DataTable({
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

                    let Data = $('#tbBatch').DataTable().row($(this).parents('tr')).data();
                    let MATKL = Data.MATKL;

                    $("#txtMaterialGroup").val(MATKL);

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


function MMReport(WorkflowStatus) {
    let StartDated = $("#txtParamStartDated").val();
    let EndDated = $("#txtParamEndDated").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let MMStatus = $("#dpMMStatus").val();
    let MaterialDescription = $("#txtSearchMaterialDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let MaterialGroup = $("#dpMaterial").val();
    let Plant = $("#dpPlant").val();
    let MMCategory = $("#dpMaterialCategory").val();

    let DataObject =
    {
        CodeWorkflowStatus: StatusWorkflow,
        StartDate: StartDated,
        PlantCode: Plant,
        MaterialCategory: MMCategory,
        EndDate: EndDated,
        StatusWorkflow: StatusWorkflow,
        MMStatus: "",
        Purchasing: Purchasing,
        MaterialDescription: MaterialDescription,
        Valuation: Valuation,
        UOM: UOM,
        MaterialGroup: MaterialGroup

    };
    $.ajax({
        async: false,
        type: "POST",
        //url: '/EMM/GetNewMMReport',
        url: '/EMM/GetMMRequestsForReport',
        accepts: "application/json",
        contentType:"application/json",
        data: JSON.stringify(DataObject),
        //beforeSend: function () {
        //    $.LoadingOverlay("show");
        //},
        success: function (data) {
            if (data.Data.Error === false) {

                $('#tbMMReport').DataTable({
                    "bDestroy": true,
                    //"bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    scrollX: true,
                    //ordering: true,
                    searching: false,
                    data: data.Data.ListMMSPReport,
                    columns: [
                        {
                            title: 'E-MM REQUEST #', data: 'RequestNumber',

                        },
                        {
                            title: 'CREATED BY', data: 'RequestorName',

                        },
                        {
                            title: 'E-MM CREATED ON', data: 'RequestDate',

                        },
                        {
                            title: 'E-MM STATUS', data: 'ApprovalStatus',

                        },
                        {
                            title: 'PURCHASING GROUP',
                            data: 'PurchasingGroup',
                            render: function (data, type, row) {
                                let PurchasingGroup = '';
                                if (data != null) {
                                    PurchasingGroup = data;
                                }
                                return PurchasingGroup;
                            }

                        },
                        {
                            title: 'AREA', data: 'PlantCode',
                            render: function (data, type, row) {
                                let PlantCode = '';
                                if (data != null) {
                                    PlantCode = data;
                                }
                                return PlantCode;
                            }

                        },
                        {
                            title: 'DEPT/BRANCH', data: 'Dept'
                        },
                        {
                            title: 'MATERIAL GROUP', data: 'MaterialGroup',
                            render: function (data, type, row) {
                                return data + '-' + row.MaterialGroupDescription
                            }

                        },
                        {
                            title: 'Material  DESCRIPTION', data: 'MaterialDescription',

                        },
                        {
                            title: 'UOM', data: 'UOM',
                        },
                        {
                            title: 'VALUATION CLASS NO & DESCRIPTION', data: 'ValuationClass',

                        },
                        {
                            title: 'GL NO & DESCRIPTION', data: 'GL',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data + "-" + row.GLDesc;
                                }
                            }

                        },
                        {
                            title: 'E-MM FINAL APPROVAL DATE', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return "-"
                            }

                        },
                        {
                            title: 'SAP STATUS', data: 'SAPStatus',

                        },
                        {
                            title: 'SAP MM#', data: 'MMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            name: 'CEG', data: 'CEG'
                        },
                        {
                            name: 'DateCEG', data: 'DateCEG', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeCEG', data: 'LeadTimeCEG',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'SourcingLead', data: 'SourcingLead'
                        },
                        {
                            name: 'DateSL', data: 'DateSL', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSL', data: 'LeadTimeSL',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Sourcing', data: 'Sourcing'
                        },
                        {
                            name: 'DateSourcing', data: 'DateSourcing', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSourcing', data: 'LeadTimeSourcing',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Buyer', data: 'Buyer'
                        },
                        {
                            name: 'DateBuyer', data: 'DateBuyer', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeBuyer', data: 'LeadTimeBuyer',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                      
                    ],

                });

              
            }
            else {
                alert(data.Message);
            }
        },
        error: function (data) {

        }
        //complete: function () {
        //    setTimeout(function () {
        //        $.LoadingOverlay("hide");
        //    }, 1000);
        //}
    });
}

function MMReportParam() {
    let StartDated = $("#txtParamStartDated").val();
    let EndDated = $("#txtParamEndDated").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let MMStatus = $("#dpMMStatus").val();
    let MaterialDescription = $("#txtSearchMaterialDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let MaterialGroup = $("#dpMaterial").val();
    let Plant = $("#dpPlant").val();
    let MMCategory = $("#dpMaterialCategory").val();

    let DataObject =
    {
        StartDate: StartDated,
        PlantCode: Plant,
        MaterialCategory: MMCategory,
        EndDate: EndDated,
        StatusWorkflow: StatusWorkflow,
        MMStatus: "",
        Purchasing: Purchasing,
        MaterialDescription: MaterialDescription,
        Valuation: Valuation,
        UOM: UOM,
        MaterialGroup: MaterialGroup

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/GetMMReport',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        //beforeSend: function () {
        //    $.LoadingOverlay("show");
        //},
        success: function (data) {
            if (data.Data.Error === false) {
              
                $('#tbMMReport').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    scrollX: true,
                    //ordering: true,
                    searching: false,
                    data: data.Data.ListMMSPReport,
                    columns: [
                        //{
                        //    data: null,
                        //    render: function (data, type, row) {
                        //        return
                        //        '<button type="button" id="btnDeletion" title="Deletion"  class="btn btn-danger detail">' +
                        //            '<i class="fa fa-remove"></i></button> <button title="Extend" type="button" id="btnEdit"  class="btn btn-warning detail">' +
                        //            '<i class="fa fa-pencil"></i></button>'

                        //    }
                        //},
                        {
                            title: 'E-MM REQUEST #', data: 'RequestNumber',

                        },
                        {
                            title: 'CREATED BY', data: 'RequestorName',

                        },
                        {
                            title: 'E-MM CREATED ON', data: 'RequestDate',

                        },
                        {
                            title: 'E-MM STATUS', data: 'ApprovalStatus',

                        },
                        {
                            title: 'PURCHASING GROUP',
                            data: 'PurchasingGroup',
                            render: function (data, type, row) {
                                let PurchasingGroup = '';
                                if (data != null) {
                                    PurchasingGroup = data;
                                }
                                return PurchasingGroup;
                            }

                        },
                        {
                            title: 'AREA', data: 'PlantCode',
                            render: function (data, type, row) {
                                let PlantCode = '';
                                if (data != null) {
                                    PlantCode = data;
                                }
                                return PlantCode;
                            }

                        },
                        {
                            title: 'DEPT/BRANCH', data: 'Dept'
                        },
                        {
                            title: 'MATERIAL GROUP', data: 'MaterialGroup',
                            render: function (data, type, row) {
                                return data + '-' + row.MaterialGroupDescription
                            }

                        },
                        {
                            title: 'Material  DESCRIPTION', data: 'MaterialDescription',

                        },
                        {
                            title: 'UOM', data: 'UOM',
                        },
                        {
                            title: 'VALUATION CLASS NO & DESCRIPTION', data: 'ValuationClass',

                        },
                        {
                            title: 'GL NO & DESCRIPTION', data: 'GL',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data + "-" + row.GLDesc;
                                }
                            }

                        },
                        {
                            title: 'E-MM FINAL APPROVAL DATE', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return "-"
                            }

                        },
                        {
                            title: 'SAP STATUS', data: 'SAPStatus',

                        },
                        {
                            title: 'SAP MM#', data: 'MMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            name: 'CEG', data: 'CEG'
                        },
                        {
                            name: 'DateCEG', data: 'DateCEG', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeCEG', data: 'LeadTimeCEG',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'SourcingLead', data: 'SourcingLead'
                        },
                        {
                            name: 'DateSL', data: 'DateSL', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSL', data: 'LeadTimeSL',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Sourcing', data: 'Sourcing'
                        },
                        {
                            name: 'DateSourcing', data: 'DateSourcing', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSourcing', data: 'LeadTimeSourcing',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Buyer', data: 'Buyer'
                        },
                        {
                            name: 'DateBuyer', data: 'DateBuyer', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeBuyer', data: 'LeadTimeBuyer',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        //{
                        //    data: 'ModifyApprover'
                        //},
                        //{
                        //    data: 'ModifyDated'
                        //},
                        //{
                        //    data: 'DeletionApprover'
                        //}

                    ],




                });

                $('#tbMMReport tbody').on('click', '#btnDeletion', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMReport').DataTable().row($(this).parents('tr')).data();
                    //var Data = $('#tbMMAvailability').DataTable().row(this).data();
                    //console.log(s);
                    console.log(Data);

                    ValidatioNDeletionSAP(Data.Id, Data.MATNR, Data.MAKTG, Data.WERKS, Data.MEINS, Data.LVORM);
                });

            }
            else {
                alert(data.Message);
            }
        },
        error: function (data) {

        }
        //complete: function () {
        //    setTimeout(function () {
        //        $.LoadingOverlay("hide");
        //    }, 1000);
        //}
    });
}


function NewMMReportParam(Code) {
    let StartDated = $("#txtParamStartDated").val();
    let EndDated = $("#txtParamEndDated").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let MMStatus = $("#dpMMStatus").val();
    let MaterialDescription = $("#txtSearchMaterialDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let MaterialGroup = $("#dpMaterial").val();
    let Plant = $("#dpPlant").val();
    let MMCategory = $("#dpMaterialCategory").val();

    let DataObject =
    {
        CodeWorkflowStatus: Code,
        StartDate: StartDated,
        //PlantCode: Plant,
        MaterialCategory: MMCategory,
       EndDate: EndDated,
        StatusWorkflow: StatusWorkflow,
        MMStatus: "",
        PurchasingGroup: Purchasing,
        MaterialDescription: MaterialDescription,
        ValuationClass: Valuation,
        UOM: UOM,
        MaterialGroup: MaterialGroup

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/SearchingMMReports',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        //beforeSend: function () {
        //    $.LoadingOverlay("show");
        //},
        success: function (data) {
            if (data.Data.Error === false) {

                $('#tbMMReport').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    scrollX: true,
                    //ordering: true,
                    searching: false,
                    data: data.Data.ListMMSPReport,
                    columns: [
                       
                        {
                            title: 'E-MM REQUEST #', data: 'RequestNumber',

                        },
                        {
                            title: 'CREATED BY', data: 'RequestorName',

                        },
                        {
                            title: 'E-MM CREATED ON', data: 'RequestDate',

                        },
                        {
                            title: 'E-MM STATUS', data: 'ApprovalStatus',

                        },
                        {
                            title: 'PURCHASING GROUP',
                            data: 'PurchasingGroup',
                            render: function (data, type, row) {
                                let PurchasingGroup = '';
                                if (data != null) {
                                    PurchasingGroup = data;
                                }
                                return PurchasingGroup;
                            }

                        },
                        {
                            title: 'AREA', data: 'PlantCode',
                            render: function (data, type, row) {
                                let PlantCode = '';
                                if (data != null) {
                                    PlantCode = data;
                                }
                                return PlantCode;
                            }

                        },
                        {
                            title: 'DEPT/BRANCH', data: 'Dept'
                        },
                        {
                            title: 'MATERIAL GROUP', data: 'MaterialGroup',
                            render: function (data, type, row) {
                                return data + '-' + row.MaterialGroupDescription
                            }

                        },
                        {
                            title: 'Material  DESCRIPTION', data: 'MaterialDescription',

                        },
                        {
                            title: 'UOM', data: 'UOM',
                        },
                        {
                            title: 'VALUATION CLASS NO & DESCRIPTION', data: 'ValuationClass',

                        },
                        {
                            title: 'GL NO & DESCRIPTION', data: 'GL',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data + "-" + row.GLDesc;
                                }
                            }

                        },
                        {
                            title: 'E-MM FINAL APPROVAL DATE', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return "-"
                            }

                        },
                        {
                            title: 'SAP STATUS', data: 'SAPStatus',

                        },
                        {
                            title: 'SAP MM#', data: 'MMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return parseInt(data);
                                }
                            }
                        },
                        {
                            name: 'CEG', data: 'CEG'
                        },
                        {
                            name: 'DateCEG', data: 'DateCEG', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeCEG', data: 'LeadTimeCEG',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'SourcingLead', data: 'SourcingLead'
                        },
                        {
                            name: 'DateSL', data: 'DateSL', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSL', data: 'LeadTimeSL',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Sourcing', data: 'Sourcing'
                        },
                        {
                            name: 'DateSourcing', data: 'DateSourcing', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSourcing', data: 'LeadTimeSourcing',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Buyer', data: 'Buyer'
                        },
                        {
                            name: 'DateBuyer', data: 'DateBuyer', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeBuyer', data: 'LeadTimeBuyer',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                      

                    ],




                });

              

            }
            else {
                alert(data.Message);
            }
        },
        error: function (data) {

        }
        //complete: function () {
        //    setTimeout(function () {
        //        $.LoadingOverlay("hide");
        //    }, 1000);
        //}
    });
}


function SAPSubmitDraftReq(ID, MATNR, BWKEY, UOM, Valuation, MaterialGroup, Description) {
   

    let DataObject =
    {
        MATNR: MATNR,
        MarcId: ID,
        Plant: BWKEY,
        UOM: UOM,
        ValuationClass: Valuation,
        MaterialGroup: MaterialGroup,
        MaterialDescription: Description,
        ModifyReason:"Modify SAP Non Request"
     

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/SAPSubmitDraftReq',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                alert("Modify Request as Draft")
                location.reload();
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


function ViewSLASAP(MATNR,BWKEY) {


    let DataObject =
    {
        MATNR: MATNR,
        BWKEY: BWKEY
       
    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/SLASAPDeletionView',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {

                //SLAEXTEND
                $('#tbSLAExtend').DataTable({
                    "bDestroy": true,
                    //retrieve: true,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    bAutoWidth: false,
                    searching: false,
                    data: data.Data.ListViewSLASAPExtend,
                    columns: [
                      
                        { title: 'Id', data: 'SLASAPId' },
                        { title: 'Material Number', data: 'RequestNumber' },
                        {
                            title: 'Request Dated', data: 'RequestedDated'

                        },
                        {
                            title: 'Approved Dated', data: 'LastApprovedDated'
                        },
                        {
                            title: 'Progress', data: 'ProgressDated'
                        },
                        {
                            title: 'MM Status', data: 'StatusApproval'
                        }
                     
                      

                    ],
                });


                //DELETION
                $('#tbSLASAPDeletion').DataTable({
                    "bDestroy": true,
                    //retrieve: true,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    bAutoWidth: false,
                    searching: false,
                    data: data.Data.ListViewSLASAPDeletion,
                    columns: [

                        { title: 'Id', data: 'SLASAPId' },
                        { title: 'Material Number', data: 'RequestNumber' },
                        {
                            title: 'Request Dated', data: 'RequestedDated'

                        },
                        {
                            title: 'Approved Dated', data: 'LastApprovedDated'
                        },
                        {
                            title: 'Progress', data: 'ProgressDated'
                        },
                        {
                            title: 'MM Status', data: 'StatusApproval'
                        }


                    ],




                });

                //UNDELETION               
                $('#tbSLASAPUnDeletion').DataTable({
                    "bDestroy": true,
                    //retrieve: true,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    bAutoWidth: false,
                    searching: false,
                    data: data.Data.ListViewSLASAPUndeletion,
                    columns: [

                        { title: 'Id', data: 'SLASAPId' },
                        { title: 'Material Number', data: 'RequestNumber' },
                        {
                            title: 'Request Dated', data: 'RequestedDated'

                        },
                        {
                            title: 'Approved Dated', data: 'LastApprovedDated'
                        },
                        {
                            title: 'Progress', data: 'ProgressDated'
                        },
                        {
                            title: 'MM Status', data: 'StatusApproval'
                        }



                    ],




                });

                //MODIFY
                $('#tbSLASAPModify').DataTable({
                    "bDestroy": true,
                    //retrieve: true,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    bAutoWidth: false,
                    searching: false,
                    data: data.Data.ListViewSLASAPModify,
                    columns: [

                        { title:'Id', data: 'SLASAPId' },
                        { title: 'Material Number', data: 'RequestNumber' },
                        {
                            title: 'Request Dated',   data: 'RequestedDated'

                        },
                        {
                            title: 'Approved Dated', data: 'LastApprovedDated'
                        },
                        {
                            title: 'Progress', data: 'ProgressDated'
                        },
                        {
                            title: 'MM Status', data: 'StatusApproval'
                        }



                    ],




                });

            }
            else {
                alert(data.Data.Message);
            }
        },
    
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000);
        }

    });
}

function SAPRemoveValidation(RequestNumber,BWKEY) {
   

    let DataObject =
    {
        MATNR: RequestNumber,
        Plant: BWKEY
    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/SAPModifyValidation',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                RemoveDraftSAPModify(RequestNumber, BWKEY);

            }
            else {
                if (data.Data.Message === "Proceed") {
                    alert("The Request Cannot Be Remove, Because It Already Proceed To Active Workflow");

                }
                else {
                    alert(data.Data.Message);

                }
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
function SAPModifyValidation(RequestNumber, BWKEY) {


    let DataObject =
    {
        MATNR: RequestNumber,
        Plant: BWKEY
    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/SAPModifyValidation',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                open("/EMM/MMModify?&RequestNumber=" + RequestNumber + "&BWKEY=" + BWKEY + "&ReqType=Modify Request", "_self");
            }
            else {
                if (data.Data.Message === "Proceed") {
                    alert("The Request Cannot Be Edited, Because It Already Proceed To Active Workflow");

                }
                else {
                    alert(data.Data.Message);

                }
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
function MMReportConvertToExcelParam() {
    let StartDated = $("#txtParamStartDated").val();
    let EndDated = $("#txtParamEndDated").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let MMStatus = $("#dpMMStatus").val();
    let MaterialDescription = $("#txtSearchMaterialDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let MaterialGroup = $("#dpMaterial").val();
    let Plant = $("#dpPlant").val();
    let MMCategory = $("#dpMaterialCategory").val();

    let DataObject =
    {
        StartDate: StartDated,
        PlantCode: Plant,
        MaterialCategory: MMCategory,
        EndDate: EndDated,
        StatusWorkflow: StatusWorkflow,
        MMStatus: "",
        Purchasing: Purchasing,
        MaterialDescription: MaterialDescription,
        Valuation: Valuation,
        UOM: UOM,
        MaterialGroup: MaterialGroup

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/GetMMReportConvertToExcel',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                open(data.Data.File, "_self");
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



function NewMReportConvertToExcelParam(Code) {
    let StartDated = $("#txtParamStartDated").val();
    let EndDated = $("#txtParamEndDated").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let MMStatus = $("#dpMMStatus").val();
    let MaterialDescription = $("#txtSearchMaterialDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let MaterialGroup = $("#dpMaterial").val();
    let Plant = $("#dpPlant").val();
    let MMCategory = $("#dpMaterialCategory").val();

    let DataObject =
    {
        CodeWorkflowStatus: Code,
        StartDate: StartDated,
        PlantCode: Plant,
        MaterialCategory: MMCategory,
        EndDate: EndDated,
        StatusWorkflow: StatusWorkflow,
        MMStatus: "",
        Purchasing: Purchasing,
        MaterialDescription: MaterialDescription,
        Valuation: Valuation,
        UOM: UOM,
        MaterialGroup: MaterialGroup

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/GetNewExcelMMReport',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
       

        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                open(data.Data.File, "_self");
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

function GetPathGuidance() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetGuidancePath',
        // accepts: "application/json",
        //contentType: "application/json",
        //data: JSON.stringify(DataObject),
        data: null,

     
        success: function (data) {
            console.log(data);
            if (data.Error === false) {
                open(data.Data.GuidanceDoc, "_self");
            }
            else {
                alert(data.Message);
            }
        },
        error: function (data) {

        }      
    });
}

function RemoveDraftSAPModify(ID,BWKEY) {
  
    let DataObject =
    {
        MATNR: ID,
        BWKEY: BWKEY
      

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/SAPModifyRemoveDraft',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                alert("Draft Request Already Deleted");
                location.reload();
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

function ViewSAPModify() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/ViewSAPModify',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                var CheckModal = document.getElementById('CheckModal');
                //CheckModal.style.display = 'block';
                //$('#CheckModal').modal('show');
                //openTab('tabx1');

                $('#tbSAPModify').DataTable({
                    "bDestroy": true,
                    //retrieve: true,
                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: false,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ViewSAPModify,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnRemove" title="Remove Request"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i>' +
                                    '<button type="button" id="btnSLALog" title="View SLA"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-remove"></i>' +
                                    '<button title="Edit Modify Request" type="button" id="btnEdit" class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil" aria-hidden="true"></i></button>'+
                                    '<button title="Workflow Log" type="button" id="btnLog" class="btn btn-warning detail">' +
                                    '<i class="fa fa-list" aria-hidden="true"></i></button>'

                            }
                        },
                        { title: 'Request Number', data: 'MarcId' },
                        { title: 'SAP MM Number', data: 'MATNR' },
                        {
                            title: 'Material Descriptions', data: 'MaterialDescription'

                        },
                        {
                            title: 'Material Group', data: 'MaterialGroup'
                        },
                        {
                            title: 'Request Dated', data: 'RequestedDated'
                        },
                        {
                            title: 'Valuation Class', data: 'ValuationClass'
                        },
                        {
                            title: 'Plant Code', data: 'BWKEY'
                        },
                        {
                            title: 'UOM', data: 'UOM'
                        },
                        {
                            title: 'Approver', data: 'ModifyApprover'
                        },
                        {
                            title: 'MM Status', data: 'WorkflowStatus'
                        }

                    ],


                });


                $('#tbSAPModify tbody').on('click', '#btnSLALog', function () {
                    // Get the DataTable API
                    let Data = $('#tbSAPModify').DataTable().row($(this).parents('tr')).data();
                

                    var ViewModal = document.getElementById('SAPSLAModal');
                    ViewModal.style.display = 'block';
                    ViewSLASAP(Data.MATNR, Data.BWKEY);
                });
                $('#tbSAPModify tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = $('#tbSAPModify').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.MATNR;
                    let BWKEY = Data.BWKEY;

                    //var Data = $('#tbMMAvailability').DataTable().row(this).data();
                    //console.log(s);
                    console.log(Data);
                    SAPRemoveValidation(ID, BWKEY)
                    //RemoveDraftSAPModify(ID, BWKEY);
                  //  GetWorkflowLogSAP(ID);
                });
            
                $('#tbSAPModify tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = $('#tbSAPModify').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.Id;
                    let MATNR = Data.MATNR;
                    let BWKEY = Data.BWKEY;
                    SAPModifyValidation(MATNR, BWKEY)

                    //open("/EMM/MMModify?&RequestNumber=" + MATNR + "&BWKEY=" + BWKEY +"&ReqType=Modify Request" , "_self");
                    console.log(Data);

                   // SubmitExtendNonReq(ID, MATNR, BWKEY);
                });
            }
            else {
                alert(data.Message);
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

function CheckSAP() {
    let Descriptions = $("#txtSAPSearchMM").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/CheckAvailabilityMMNew?&Descriptions=' + Descriptions,
        data: null,
        beforeSend: function() {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error ===false) {
                var CheckModal = document.getElementById('CheckModal');
                //CheckModal.style.display = 'block';
                $('#CheckModal').modal('show');
                //openTab('tabx1');
                   
                    $('#tbMMAvailability').DataTable({
                         "bDestroy": true,
                        //retrieve: true,
                        paging: true,
                        scrollCollapse: true,
                        //scrollY: '500em',
                        ordering: false,
                        bAutoWidth: false,
                        searching: true,
                        data: data.Data.NewListAvailabilityMMDTO,
                        columns: [
                            {
                                data: null,
                                render: function (data, type, row) {
                                    return '<button type="button" id="btnDeletion" title="Deletion"  class="btn btn-danger detail">' +
                                        '<i class="fa fa-remove"></i></button> <button title="Extend" type="button" id="btnExtend"  class="btn btn-warning detail">' +
                                        '<i class="fa fa-pencil"></i></button>' +
                                        '<button title="Modify" type="button" id="btnModify" class="btn btn-warning detail">' +
                                        '<i class="fa fa-eyedropper" aria-hidden="true"></i></button>'+
                                        '<button title="Workflow Log" type="button" id="btnLog" class="btn btn-warning detail">' +
                                            '<i class="fa fa-list" aria-hidden="true"></i></button>'

                                }
                            },
                            {  title:'SCIS_ID', data: 'Id' },
                            { title: 'SAP MM Number', data: 'SAPMMNumber' },
                            {
                                title: 'Material Descriptions', data: 'HeaderDescriptions'

                            },
                            {
                                title: 'Material Group', data: 'MaterialGroup'
                            },
                            {
                                title: 'Tipe Material', data: 'Deskripsi'
                            },
                            {
                                title: 'Tipe MM', data: 'JenisRequest'
                            },
                            {
                                title: 'Valuation Class', data: 'ValuationClass'
                            },
                            {
                                title: 'Plant Code', data: 'PlantCode'
                            },
                            {
                                title: 'UOM', data: 'UOM'
                            },
                            {
                                title: 'Detail Descriptions', data: 'DetailDescriptions'
                            },
                            {
                                title: 'MM Status', data: 'LVORM'
                            }

                        ],


                    });
               
                    $('#tbMMAvailability tbody').on('click', '#btnDeletion', function () {
                        // Get the DataTable API
                        let Data = $('#tbMMAvailability').DataTable().row($(this).parents('tr')).data();
                        //var Data = $('#tbMMAvailability').DataTable().row(this).data();
                        //console.log(s);
                        console.log(Data);

                        ValidatioNDeletionSAP(Data.Id, Data.SAPMMNumber, Data.HeaderDescriptions, Data.PlantCode, Data.UOM, Data.LVORM);
                    });
                $('#tbMMAvailability tbody').on('click', '#btnLog', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMAvailability').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.SAPMMNumber;
                    let Plant = Data.PlantCode;

                    //var Data = $('#tbMMAvailability').DataTable().row(this).data();
                    //console.log(s);
                    console.log(Data);
                    var ViewModal = document.getElementById('ViewModal');
                    ViewModal.style.display = 'block';
                    GetWorkflowLogSAP(ID,Plant);
                });
                $('#tbMMAvailability tbody').on('click', '#btnModify', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMAvailability').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.Id;
                    let MATNR = Data.SAPMMNumber;
                    let BWKEY = Data.PlantCode;
                    let UOM = Data.UOM;
                    let Valuation = Data.ValuationClass;
                    let MaterialGroup = Data.MaterialGroup;
                    let Description = Data.HeaderDescriptions;
                    //var Data = $('#tbMMAvailability').DataTable().row(this).data();
                    //console.log(s);
                    if (Data.LVORM == "INACTIVE") {
                        alert("Modify Only For Active Material");
                    }
                    else {
                        SAPSubmitDraftReq(ID, MATNR, BWKEY, UOM, Valuation, MaterialGroup, Description);
                    }

                });
                $('#tbMMAvailability tbody').on('click', '#btnExtend', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMAvailability').DataTable().row($(this).parents('tr')).data();
                    let ID = Data.Id;
                    let MATNR = Data.SAPMMNumber;
                    let BWKEY = Data.PlantCode;

                    //var Data = $('#tbMMAvailability').DataTable().row(this).data();
                    //console.log(s);
                    console.log(Data);
                    if (Data.LVORM == "INACTIVE") {
                        alert("Extend Only For Active Material");
                    }
                    else {
                        SubmitExtendNonReq(ID, MATNR, BWKEY);
                    }
                });
            }
            else {
                alert(data.Message);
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

function LoadSKA1() {
    let x = $("#txtValuation").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetGLFromValuation?&BKLAS=' + x,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error == false) {
                 $('#tbSKA1').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    //scrollY: '500em',
                    ordering: true,
                    bAutoWidth:false,
                    searching: true,
                    data: data.Data.ViewListVCGL,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        {
                            title:'Number', data: 'SAKNR'

                        },
                        {
                            title: 'Description', data: 'Descriptions'
                        }
                      
                    ]

                });
                $('#tbSKA1 tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = $('#tbSKA1').DataTable().row($(this).parents('tr')).data();
                    let SAKNR = Data.SAKNR;
                    let DESC = Data.Descriptions;
                    $("#txtGL").val(SAKNR);
                    $("#txtGLDesc").val(DESC);
                    var GLmodal = document.getElementById('GLmodal');
                    GLmodal.style.display = 'none';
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
                    let DESC = Data.KTOPL + "-" +SAKNR;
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
                    $("#txtPlantCode").val(Data.WERKS+"-"+Data.NAME1);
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

function LoadProfitCentre() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetProfitCentre',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                $('#tbCEPC').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,
                    data: data.Data.ListProfitCentre,
                    columns: [
                        {

                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        //{
                        //    title: 'Id', data: 'Id'

                        //},
                        {
                            title: 'PRCTR', data: 'PRCTR'

                        }
                      


                    ]


                });
                $('#tbCEPC tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = $('#tbCEPC').DataTable().row($(this).parents('tr')).data();
                    console.log(Data);
                    $("#txtProfit").val(Data.PRCTR);
                    $("#txtProfitCentre").val(Data.PRCTR);

                    let ProfitCentremodal = document.getElementById('ProfitCentremodal');
                    ProfitCentremodal.style.display = 'none';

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

function LoadItemCategoryGroups() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetItemCategory',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                $('#tbTPTMT').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,
                    data: data.Data.ListTPTMT,
                    columns: [
                        {

                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        //{
                        //    title: 'Id', data: 'Id'

                        //},
                        {
                            title: 'MTPOS', data: 'MTPOS'

                        },
                          {
                              title: 'BEZEI', data: 'BEZEI'

                        }


                    ]


                });
                $('#tbTPTMT tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = $('#tbTPTMT').DataTable().row($(this).parents('tr')).data();
                    console.log(Data);
                    $("#txtItemCategoryGroup").val(Data.MTPOS);
                    $("#txtItemCategory").val(Data.MTPOS);
                    let MTPOSmodal  = document.getElementById('MTPOSmodal');
                    MTPOSmodal.style.display = 'none';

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


function GetManuf() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetExManuf',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {

                $("#txtExternalManufacturer").val(data.Data.ManufPartNumber);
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
function LoadProdHierarki() {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetProdHirarki',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                $('#tbT179').DataTable({
                    "bDestroy": true,

                    paging: true,
                    scrollCollapse: true,
                    // scrollY: '500em',
                    ordering: false,
                    searching: true,
                    bAutoWidth: false,
                    data: data.Data.ListProdHirarki,
                    columns: [
                        {

                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnCheckout" class="btn btn-primary">Select</button>';
                            }
                        },
                        //{
                        //    title: 'Id', data: 'Id'

                        //},
                        {
                            title: 'PRODH', data: 'PRODH'

                        }
                      


                    ]


                });
                $('#tbT179 tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = $('#tbT179').DataTable().row($(this).parents('tr')).data();
                    console.log(Data);
                    $("#txtProdh").val(Data.PRODH);
                    $("#txtProd").val(Data.PRODH);
                    let ProdHierarkimodal = document.getElementById('ProdHierarkimodal');
                    ProdHierarkimodal.style.display = 'none';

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
                $('#tbPlantCode').DataTable({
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
                        //{
                        //    title: 'Id', data: 'Id'

                        //},
                        {
                            title: 'Code',  data: 'WERKS'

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

                    let Data = $('#tbPlantCode').DataTable().row($(this).parents('tr')).data();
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


function LoadDPPlantCode() {
    $.ajax({
        url: '/EMM/GetT001W', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        success: function (data) {
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT001W;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].WERKS  + "-" + DataMaterial[i].NAME1 + " '>" + DataMaterial[i].WERKS + "-" + DataMaterial[i].NAME1 + " </option>";
                }
                $("#dpPlant").append(RoleData1);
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

function LoadDPValuation() {
    $.ajax({
        url: '/EMM/GetT025T', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        success: function (data) {
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT025T;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].BKLAS.trim() + " '>" + DataMaterial[i].BKLAS + "-" + DataMaterial[i].BKBEZ + " </option>";
                }
                $("#dpValuation").append(RoleData1);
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

//$(function () {
//    $("#txtSearchPurchasing").autocomplete({
//        source: function (request, response) {



//            $.ajax({
//                url: '/EMM/GetT024',
//                data: null,
//                type: "GET",
//                contentType: "application/json; charset=utf-8",
//                dataFilter: function (data) { return data; },
//                success: function (data) {
//                    response($.map(data.d, function (item) {
//                        //item here is a string value coming from server.
//                        return {
//                            label: item,
//                            value: item
//                        }
//                    }))
//                }
//            });





//        }
//    });
//});


function LoadDPPurchasing(){
    $.ajax({
        url: '/EMM/GetT024', // Replace with your controller and action names
        type: 'GET', // or 'POST' if your action requires POST
        dataType: 'json', // or 'html' if you expect different data type
        success: function (data) {
            console.log(data);
            if (data.Data.Error === false) {
                var RoleData1 = "";
                var DataMaterial = data.Data.ListT024;
                for (var i = 0; i < DataMaterial.length; i++) {
                    RoleData1 += "<option value = '" + DataMaterial[i].EKGRP+ "-" + DataMaterial[i].EKNAM +"'>" + DataMaterial[i].EKGRP + "-" + DataMaterial[i].EKNAM+" </option>";
                }
                $("#dpPurchasing").append(RoleData1);
             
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




function LoadPurchasing(){

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT024',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                $('#tbPurchasing').DataTable({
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
                        //{
                        //    title: 'Id', data: 'Id'

                        //},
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

                    let Data = $('#tbPurchasing').DataTable().row($(this).parents('tr')).data();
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
        url: '/EMM/GetRequestNumber',
        data: null,

        success: function (data) {
            $("#txtReqNumber").val(data.Data.RequestNumber);
        },
        error: function (data) {

        }
    });
}


function CreateDraftMMTrading() {
    let RequestNumber = $("#txtReqNumber").val();
    let RequestorName = $("#txtReqName").val();
    let RequestorEmail = $("#txtEmail").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let dpItemCategoryGroup = $("#txtItemCategoryGroup").val();
    let dpMMType = $("#dpMMType").val();
    let DistrChanel = $("#txtDistrChanel").val();
    let TaxData = $("#txtTaxData").val();
    let UOM = $("#txtUOM").val();
    let dpMaterialCategory =  $("#dpMaterialCategory option:selected").text();
    let Manuf = $("#txtManuf").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Availability = $("#txtAvailability").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let MRPType = $("#txtMRP").val();
    let MaterialGroup = $("#txtMaterialGroup").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass= $("#txtValuation").val();

    let AcctAssmtGrpMat = $("#dpAcct").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let ProdHierarki= $("#txtProd").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
    fileData.append("RequestNumber", RequestNumber);
    fileData.append("MaterialCategory", dpMaterialCategory);
    fileData.append("PurchasingGroup", Purchasing);
    fileData.append("ItemCategoryGroup", dpItemCategoryGroup);
    fileData.append("RequestorName", RequestorName);
    fileData.append("RequestorEmail", RequestorEmail);
    fileData.append("PlantCode", PlantCode);
    fileData.append("Purchasing", Purchasing);
    fileData.append("MMType", dpMMType);
    fileData.append("DistrChanel", DistrChanel);
    fileData.append("Tax", TaxData);
    fileData.append("UOM", UOM);
    fileData.append("ManufacturerPartNumber", Manuf);
    fileData.append("ProdHierarchy", ProdHierarki);
    fileData.append("MaterialGroups", MaterialGroup);
    fileData.append("Availability", Availability);
    fileData.append("ValuationClass", ValuationClass);
    fileData.append("LoadingGrp", LoadingGrp);
    fileData.append("TransGrp", TransGrp);
    fileData.append("MRPType", MRPType);
    fileData.append("SerialNumber", SerialNoProfile);
    fileData.append("SalesOrg", SalesOrg);
    fileData.append("ProfitCentre", ProfitCentre);
    fileData.append("WarehouseNumber", WarehouseNumber);
    fileData.append("Purpose", Purpose);
    fileData.append("ExternalManufacturer", ExternalManufacturer);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("AccAssmtGrpMat", AcctAssmtGrpMat);
    fileData.append("IndustrySector", IndustrySector);
   
   
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/CreateDraftMMTradingNewVer',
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
    $.LoadingOverlay("show");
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
    let MMExtraDesc = $("#txtAdditionalDesc").val();
    let PICApprover = $("#txtPICApproval").val();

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
    fileData.append("AdditionalMMDesc", MMExtraDesc);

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
    fileData.append("PICApprover", PICApprover);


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
        ValuationClass: ValuationClass,
                AdditionalMMDesc: MMExtraDesc

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/CreateDraftMMNonTrading',
        data: fileData,
        /*accepts: "application/json",*/
        processData: false,
        contentType: false,
        //beforeSend: function () {
        //    $.LoadingOverlay("show");
        //},
        success: function (data) {
            if (data.Data.Error == false) {
                alert("MM Request Has Been Saved As A Draft");
                open("/EMM/MMRequestNonTrading","_self");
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




function Upload(RequestNumber) {
    $.LoadingOverlay("show");
    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
  
    fileData.append("RequestNumber", RequestNumber);

     
        $.ajax({
            async: false,
            type: "POST",
            url: '/EMM/MMUpload',
            data: fileData,
            contentType: false,
            processData: false,
            //beforeSend: function () {
            //    $.LoadingOverlay("show"); 
            //},

            success: function (data) {
                if (data.Error == true) {
                    alert("Upload File Is Failed  : " + data.Message);
                    location.reload();
                }
                else {
                    alert("File Is Uploaded");
                    location.reload();
                }
            },
            error: function (data) {

            }
            
        });
    }


function CreateMMTrading() {
    $.LoadingOverlay("show");
    let RequestNumber = $("#txtReqNumber").val();
    let RequestorName = $("#txtReqName").val();
    let RequestorEmail = $("#txtEmail").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let dpItemCategoryGroup = $("#txtItemCategoryGroup").val();
    let dpMMType = $("#dpMMType").val() + "-" + $("#dpMMType option:selected").text();
    let DistrChanel = $("#txtDistrChanel").val();
    let TaxData = $("#txtTaxData").val();
    let UOM = $("#txtUOM").val();
    let dpMaterialCategory = $("#dpMaterialCategory").val() + "-" + $("#dpMaterialCategory option:selected").text();
    let Manuf = $("#txtManuf").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Availability = $("#txtAvailability").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let MRPType = $("#txtMRP").val();
    let MaterialGroup = $("#txtMaterialGroup").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();

    let AcctAssmtGrpMat = $("#dpAcct").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let ProdHierarki = $("#txtProd").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
    fileData.append("RequestNumber", RequestNumber);
    fileData.append("MaterialCategory", dpMaterialCategory);
    fileData.append("PurchasingGroup", Purchasing);
    fileData.append("ItemCategoryGroup", dpItemCategoryGroup);
    fileData.append("RequestorName", RequestorName);
    fileData.append("RequestorEmail", RequestorEmail);
    fileData.append("PlantCode", PlantCode);
    fileData.append("Purchasing", Purchasing);
    fileData.append("MMType", dpMMType);
    fileData.append("DistrChanel", DistrChanel);
    fileData.append("Tax", TaxData);
    fileData.append("UOM", UOM);
    fileData.append("ManufacturerPartNumber", Manuf);
    fileData.append("ProdHierarchy", ProdHierarki);
    fileData.append("MaterialGroups", MaterialGroup);
    fileData.append("Availability", Availability);
    fileData.append("ValuationClass", ValuationClass);
    fileData.append("LoadingGrp", LoadingGrp);
    fileData.append("TransGrp", TransGrp);
    fileData.append("MRPType", MRPType);
    fileData.append("SerialNumber", SerialNoProfile);
    fileData.append("SalesOrg", SalesOrg);
    fileData.append("ProfitCentre", ProfitCentre);
    fileData.append("WarehouseNumber", WarehouseNumber);
    fileData.append("Purpose", Purpose);
    fileData.append("ExternalManufacturer", ExternalManufacturer);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("AccAssmtGrpMat", AcctAssmtGrpMat);
    fileData.append("IndustrySector", IndustrySector);


    if (MaterialDescription == null || Purpose == null || fileupload == "" || fileupload.length < 0 || PlantCode == "" || PlantCode == null || MaterialGroup == null || MaterialGroup == "" || UOM == "" || UOM == null
        || ValuationClass == "" || ValuationClass == null) {
        alert("Cannot Leave a Blank, Value Must Be Inputted");
    }

    else {
        $.ajax({
            async: false,
            type: "POST",
            url: '/EMM/CreateMMTrading',
            data: fileData,
            /*accepts: "application/json",*/
            processData: false,
            contentType: false,
            //beforeSend: function () {
            //    $.LoadingOverlay("show");
            //},
            success: function (data) {
                if (data.Data.Error == false) {
                    alert("MM Request Has Been Submitted to CEG");
                    open("/EMM/MMRequestTrading", "_self");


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
}

function CreateMMNonTrading() {
    $.LoadingOverlay("show");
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
    let MMExtraDesc = $("#txtAdditionalDesc").val();
    let PICApprover = $("#txtPICApproval").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    if (fileupload.length < 0 || fileupload == null) {
        alert("Cannot be Null, Attachment Is Mandatory");
    }
  

    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
    fileData.append("IndustrySector", IndustrySector);
    fileData.append("AdditionalMMDesc", MMExtraDesc);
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
    fileData.append("GL", txtGL)
    fileData.append("GLDesc", txtGLDesc);
    fileData.append("Purpose", Purpose);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("ValuationClass", ValuationClass);
    fileData.append("PICApprover", PICApprover);

    let ObjectData =
    {
        AdditionalMMDesc: MMExtraDesc,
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

    if (filesUploads == null|| fileupload == null || fileupload == "" || fileupload.length < 0 || $("#dpMaterialCategory").val() == "0" || $("#dpMaterialCategory").val() == 0 || txtPlantCode == "" || txtPlantCode == null || txtMaterialGroup == null || txtMaterialGroup == "" || txtUOM == "" || txtUOM == null
        || txtGL == "" || txtGL == null || txtGLDesc == "" || txtGLDesc == null || Purpose == "" || Purpose == null || MaterialDescription == "" || MaterialDescription == null || ValuationClass=="" || ValuationClass == null) {
        alert("Cannot Leave a Blank, Value Must Be Inputted");
    }

    else { 
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/CreateMMNonTrading',
        data: fileData,
        /*accepts: "application/json",*/
        processData: false,
        contentType: false,
        //beforeSend: function () {
        //    $.LoadingOverlay("show");
        //},
        success: function (data) {
            if (data.Data.Error == false) {
                alert("MM Request Has Been Submitted to CEG");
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

function Reject(RequestNumber) {
    let Reason = $("#txtReason").val();
    if (Reason === "" || Reason === null) {
        alert("You Must Enter a Reject Notes");
    }
    else {
        let ObjectData =
        {
            RequestNumber: RequestNumber,
            Reason: Reason
        };
        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/Reject",
            data: JSON.stringify(ObjectData),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error === true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                  
                    alert("Request Have Been Rejected");
                    open("/EMM/MMApprovalRequestView", "_self");
              
                }
            },
            error: function (data) {

            }
        });
    }
}

function SubmitExtendNonReq(MARCId,MATNR,BWKEY) {

    let ObjectData =
    {
        MARCId: MARCId,
        MATNR: MATNR,
        BWKEY:BWKEY
      
    };
    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/SubmitExtendNonRequest",
        data: JSON.stringify(ObjectData),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error === true) {
                alert("Service Error " + data.Data.Message);
            }
            else {
                alert("Request For Extend Have Been Submitted");
                open("/EMM/MMCompletedList", "_self");
            }
        },
        error: function (data) {

        }
    });

}

function ApproveNonRequest(RequestNumber) {
    let Reason = $("#txtReason").val();
    let ReqEmail = $("#txtReqEmail").val();
    let Purpose = $("#txtReqEmail").val();
    let MatGroup = $("#txtMatGroup").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let PlantCode = $("#txtPlantCode").val();
    let PurchasingGroup = $("#txtPurchasingGroup").val();
    let MATNR = $("#txtMATNR").val();
    let UOM = $("#txtUOM").val();
    let Type = $("#txtReqType").val();

        let ObjectData =
        {
            RequestNumber: RequestNumber,
            TypeRequest:Type,
            MaterialDescription: MaterialDescription,
            Reason: Reason,
            Purpose: Purpose,
            MATNR: MATNR,
            MaterialGroup: MatGroup,
            ValuationClass: ValuationClass,
            PlantCode: PlantCode,
            PurchasingGroup: PurchasingGroup,
            UOM: UOM,
            RequestorEmail: ReqEmail
        };
        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/ApproveNonRequest",
            data: JSON.stringify(ObjectData),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error === true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Request Have Been Approved");
                    open("/EMM/MMApprovalRequestView", "_self");
                }
            },
            error: function (data) {

            }
        });
    
}

function RejectNonRequest(RequestNumber) {
    let Reason = $("#txtReason").val();
    let ReqEmail = $("#txtReqEmail").val();
    let Purpose = $("#txtReqEmail").val();
    let MatGroup = $("#txtMatGroup").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let PlantCode = $("#txtPlantCode").val();
    let PurchasingGroup = $("#txtPurchasingGroup").val();
    let MATNR = $("#txtMATNR").val();
    let UOM = $("#txtUOM").val();
    let Type = $("#txtReqType").val();

    if (Reason === "" || Reason === null) {
        alert("You Must Enter a Reject Notes");
    }
    else {
        let ObjectData =
        {
            RequestNumber: RequestNumber,
            TypeRequest: Type,
            MaterialDescription: MaterialDescription,
            Reason: Reason,
            Purpose: Purpose,
            MATNR: MATNR,
            MaterialGroup: MatGroup,
            ValuationClass: ValuationClass,
            PlantCode: PlantCode,
            PurchasingGroup: PurchasingGroup,
            UOM: UOM,
            RequestorEmail: ReqEmail
        };
        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/RejectNonRequest",
            data: JSON.stringify(ObjectData),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error === true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert("Request Have Been Rejected");
                    open("/EMM/MMApprovalRequestView", "_self");
                }
            },
            error: function (data) {

            }
        });
    }
}


function SkipApprovalToBuyerSCCP(RequestNumber) {
    let Reason = $("#txtReason").val();
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SkipApprovalToBuyerSCCP?&RequestNumber=' + RequestNumber + '&Reason=' + Reason,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
           
            alert(data.Data.Message);
            open("/EMM/MMApprovalRequestView", "_self");
        },
            complete: function () {
                setTimeout(function () {
                    $.LoadingOverlay("hide");
                }, 1000);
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
            if (data.Data.Error === false) {
                $("#txtReqDated").val(RequestDated);
                $("#txtReqNumber").val(RequestNumber);
                $("#txtItemCategory").val(data.Data.MMDetail.ItemCategoryGroup);
                $("#txtPlantCode").val(data.Data.MMDetail.PlantCode);
                $("#txtPurchasingGroup").val(data.Data.MMDetail.PurchasingGroup);
                $("#txtMMType").val(data.Data.MMDetail.MMType);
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
                $("#txtMaterialGroup").val(data.Data.MMDetail.MaterialGroup);
                $("#txtMRP").val(data.Data.MMDetail.MRPType);
                $("#txtIndustrySector").val(data.Data.MMDetail.IndustrySector);
                $("#txtGLDesc").val(data.Data.MMDetail.GLDesc);
                $("#txtGL").val(data.Data.MMDetail.GL);

                $("#txtSalesOrg").val(data.Data.MMDetail.SalesOrg);
                $("#txtProfitCentre").val(data.Data.MMDetail.ProfitCentre);
                $("#txtWarehouseNumber").val(data.Data.MMDetail.WarehouseNumber);
                $("#txtPurpose").val(data.Data.MMDetail.Purpose);
                $("#txtExternalManufacturer").val(data.Data.MMDetail.ExternalManufacturer);
                $("#txtMaterialDescription").val(data.Data.MMDetail.MaterialDescription);
                $("#txtValuationClass").val(data.Data.MMDetail.ValuationClass);
                $("#txtAcct").val(data.Data.MMDetail.AcctAssmtGrpMat);

                $("#txtReqDated").val(data.Data.DataMMHeaderView.RequestDate);
                $("#txtReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);
                $("#txtReqEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#lbRole").text(data.Data.WorkflowRole);
                $("#txtAdditionalDesc").val(data.Data.MMDetail.AdditionalMatDesc);
                $("#txtReqType").val(data.Data.DataMMHeaderView.RequestType);
                $("#txtDescMat").val(data.Data.MMDetail.MatDesc);
                $("#txtProdh").val(data.Data.MMDetail.ProdHierarchy);

                var btnReject = document.getElementById('btnReject');
                var btnApprove = document.getElementById('btnUpdateSubmit');
                var btnDisposisi= document.getElementById('btnDisposisi');
                var btnSourcing= document.getElementById('btnSourcing');
                var dpDisposisi = document.getElementById('dpDisposisi');
                var dpSourcing = document.getElementById('dpSourcing');
                var lbDisposisiTitle = document.getElementById('lbDisposisiTitle');
                var lbSourcingTitle = document.getElementById('lbSourcingTitle');
                var lbCKplant = document.getElementById('lbCKPlant');
                var ckPlant = document.getElementById('ckPlant');
                var SkipBuyerSCCP = document.getElementById('btnSkipToBuyer');

                if (data.Data.DataMMHeaderView.RequestType === "Deletion Request Non Trading"
                    || data.Data.DataMMHeaderView.RequestType === "UnDeletion Request Non Trading"
                    || data.Data.DataMMHeaderView.RequestType==="Modify Request Non Trading") {
                    btnListGrup.style.display = 'none';
                    txtReasonForMMChange.style.display = 'none';
                    btnChangeMaterialGroup.style.display = 'none';
                }

                if (data.Data.WorkflowRole === "SCCP") {
                    btnReject.style.display = 'block';
                    SkipBuyerSCCP.style.display = 'block';

                    btnApprove.style.display = 'none';
                    lbCKplant.style.display = 'none';
                    ckPlant.style.display = 'none';
                    btnSourcing.style.display = 'block';
                    btnDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    dpSourcing.style.display = 'block';
                    $("#lbDisposisiTitle").text("Re-Assign PIC");
                    $("#lbSourcingTitle").text("Assign Sourcing PIC");
                }
               
                if (data.Data.WorkflowRole=="Sourcing") {
                    btnReject.style.display = 'block';
                    btnApprove.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    btnDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'none';
                    btnSourcing.style.display = 'none';
                    lbCKplant.style.display = 'none';
                    ckPlant.style.display = 'none';
                    SkipBuyerSCCP.style.display = 'none';

                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("Re-Assign PIC Verifikator PIC");

                }
                if (data.Data.WorkflowRole == "CEG") {
                    btnReject.style.display = 'block';
                    btnApprove.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    btnSourcing.style.display = 'none';
                    btnDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'none';
                    lbCKplant.style.display = 'none';
                    ckPlant.style.display = 'none';
                    SkipBuyerSCCP.style.display = 'none';

                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("Re-Assign CEG");

                }
                if (data.Data.WorkflowRole == "Buyer SCCP") {
                    btnReject.style.display = 'block';
                    btnApprove.style.display = 'block';
                    btnSourcing.style.display = 'none';
                    btnDisposisi.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'none';
                    lbCKplant.style.display = 'block';
                    ckPlant.style.display = 'block';
                    SkipBuyerSCCP.style.display = 'none';

                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("Re-Assign PIC");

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
                $("#btnDoc").html(data.Data.MMDetail.FileNames);
                $("#btnDoc").attr("href", data.Data.MMDetail.FileUrl)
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


function GetMMDetailViewTradingApprover(RequestNumber, RequestDated) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDetail?&RequestNumber=' + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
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
                $("#txtMaterialGroup").val(data.Data.MMDetail.MaterialGroup);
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
                $("#txtAdditionalDesc").val(data.Data.MMDetail.AdditionalMatDesc);
                $("#txtReqType").val(data.Data.DataMMHeaderView.RequestType);
                $("#txtDescMat").val(data.Data.MMDetail.MatDesc);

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
                var SkipBuyerSCCP = document.getElementById('btnSkipToBuyer');

                if (data.Data.DataMMHeaderView.RequestType === "Deletion Request Non Trading"
                    || data.Data.DataMMHeaderView.RequestType === "UnDeletion Request Non Trading"
                    || data.Data.DataMMHeaderView.RequestType === "Modify Request Non Trading") {
                    btnListGrup.style.display = 'none';
                    txtReasonForMMChange.style.display = 'none';
                    btnChangeMaterialGroup.style.display = 'none';
                }

                if (data.Data.WorkflowRole === "SCCP") {
                    btnReject.style.display = 'block';
                    SkipBuyerSCCP.style.display = 'block';

                    btnApprove.style.display = 'none';
                    lbCKplant.style.display = 'none';
                    ckPlant.style.display = 'none';
                    btnSourcing.style.display = 'block';
                    btnDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    dpSourcing.style.display = 'block';
                    $("#lbDisposisiTitle").text("Re-Assign PIC");
                    $("#lbSourcingTitle").text("Assign Sourcing PIC");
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
                    SkipBuyerSCCP.style.display = 'none';

                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("Re-Assign PIC Verifikator PIC");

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
                    SkipBuyerSCCP.style.display = 'none';

                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("");

                }
                if (data.Data.WorkflowRole == "Buyer SCCP") {
                    btnReject.style.display = 'block';
                    btnApprove.style.display = 'block';
                    btnSourcing.style.display = 'none';
                    btnDisposisi.style.display = 'block';
                    dpDisposisi.style.display = 'block';
                    lbSourcingTitle.style.display = 'none';
                    lbCKplant.style.display = 'block';
                    ckPlant.style.display = 'block';
                    SkipBuyerSCCP.style.display = 'none';

                    dpSourcing.style.display = 'none';
                    $("#lbDisposisiTitle").text("Re-Assign PIC");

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
                $("#btnDoc").html(data.Data.MMDetail.FileNames);
                $("#btnDoc").attr("href", data.Data.MMDetail.FileUrl)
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

function GetHistoryMMDetailViewApproverTrading(RequestNumber, RequestDated) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDetail?&RequestNumber=' + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                $("#txtReqDated").val(RequestDated);
                $("#txtReqNumber").val(RequestNumber);
                $("#lbReqNumber").text(RequestNumber);
                $("#lbSAPMMNumber").text(data.Data.DataMMHeaderView.SAPMMNumber);

                $("#lbItemCatGroup").text(data.Data.MMDetail.ItemCategoryGroup);
                $("#lbPlant").text(data.Data.MMDetail.PlantCode);
                $("#lbPurchasing").text(data.Data.MMDetail.PurchasingGroup);
                $("#txtMM").val(data.Data.MMDetail.MMType);
                $("#txtAuthorization").val(data.Data.MMDetail.AuthorizationGroup);
                $("#lbMaterialCategory").text(data.Data.MMDetail.MaterialCategory);
                $("#lbMatType").text(data.Data.MMDetail.MMType);

                $("#lbDistr").text(data.Data.MMDetail.DistrChanel);
                $("#lbUOM").text(data.Data.MMDetail.UOM);
                $("#lbTax").text(data.Data.MMDetail.TaxData);
                $("#txtExtend").val(data.Data.MMDetail.Extend);

                $("#lbSerialNo").text(data.Data.MMDetail.SerialNumber);
                $("#lbManufPartNumber").text(data.Data.MMDetail.Manufacturer);
                $("#lbLoadingGrp").text(data.Data.MMDetail.LoadingGroup);
                $("#lbTransGrp").text(data.Data.MMDetail.TransGrp);
                $("#lbProdh").text(data.Data.MMDetail.ProdHierarchy);
                $("#txtMatDescGroup").val(data.Data.MMDetail.MatDesc);

                $("#txtBatch").val(data.Data.MMDetail.Batch);
                $("#lbAvail").text(data.Data.MMDetail.Availabilitys);
                $("#txtMaterialGroup").val(data.Data.MMDetail.MaterialGroup);
                $("#lbMRP").text(data.Data.MMDetail.MRPType);
          
                $("#lbSalesOrg").text(data.Data.MMDetail.SalesOrg);
                $("#lbProfitCentre").text(data.Data.MMDetail.ProfitCentre);
                $("#lbWarehouseNumber").text(data.Data.MMDetail.WarehouseNumber);
                $("#lbPurpose").text(data.Data.MMDetail.Purpose);
                $("#lbExtManuf").text(data.Data.MMDetail.ExternalManufacturer);
                $("#lbMaterialDescription").text(data.Data.MMDetail.MaterialDescription);
                $("#lbValuation").text(data.Data.MMDetail.ValuationClass);

                $("#lbAcct").text(data.Data.MMDetail.AcctAssmtGrpMat);

                $("#txtReqDated").val(data.Data.DataMMHeaderView.RequestDate);
                $("#txtReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);
                $("#txtReqEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#lbRole").text(data.Data.WorkflowRole);
                $("#txtAdditionalDesc").val(data.Data.MMDetail.AdditionalMatDesc);
                $("#txtReqType").val(data.Data.DataMMHeaderView.RequestType);
                $("#btnDoc").html(data.Data.MMDetail.FileNames);
                $("#btnDoc").attr("href", data.Data.MMDetail.FileUrl)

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

function GetHistoryMMDetailViewApproverTrading(RequestNumber, RequestDated) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDetail?&RequestNumber=' + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
                $("#txtReqDated").val(RequestDated);
                $("#txtReqNumber").val(RequestNumber);
                $("#lbReqNumber").text(RequestNumber);
                $("#lbSAPMMNumber").text(data.Data.DataMMHeaderView.SAPMMNumber);

                $("#lbItemCatGroup").text(data.Data.MMDetail.ItemCategoryGroup);
                $("#lbPlant").text(data.Data.MMDetail.PlantCode);
                $("#lbPurchasing").text(data.Data.MMDetail.PurchasingGroup);
                $("#txtMM").val(data.Data.MMDetail.MMType);
                $("#txtAuthorization").val(data.Data.MMDetail.AuthorizationGroup);
                $("#lbMaterialCategory").text(data.Data.MMDetail.MaterialCategory);
                $("#lbMatType").text(data.Data.MMDetail.MMType);

                $("#lbDistr").text(data.Data.MMDetail.DistrChanel);
                $("#lbUOM").text(data.Data.MMDetail.UOM);
                $("#lbTax").text(data.Data.MMDetail.TaxData);
                $("#txtExtend").val(data.Data.MMDetail.Extend);

                $("#lbSerialNo").text(data.Data.MMDetail.SerialNumber);
                $("#lbManufPartNumber").text(data.Data.MMDetail.Manufacturer);
                $("#lbLoadingGrp").text(data.Data.MMDetail.LoadingGroup);
                $("#lbTransGrp").text(data.Data.MMDetail.TransGrp);
                $("#lbProdh").text(data.Data.MMDetail.ProdHierarchy);

                $("#txtBatch").val(data.Data.MMDetail.Batch);
                $("#lbAvail").text(data.Data.MMDetail.Availabilitys);
                $("#txtMaterialGroup").val(data.Data.MMDetail.MaterialGroup);
                $("#lbMRP").text(data.Data.MMDetail.MRPType);
          
                $("#lbSalesOrg").text(data.Data.MMDetail.SalesOrg);
                $("#lbProfitCentre").text(data.Data.MMDetail.ProfitCentre);
                $("#lbWarehouseNumber").text(data.Data.MMDetail.WarehouseNumber);
                $("#lbPurpose").text(data.Data.MMDetail.Purpose);
                $("#lbExtManuf").text(data.Data.MMDetail.ExternalManufacturer);
                $("#lbMaterialDescription").text(data.Data.MMDetail.MaterialDescription);
                $("#lbValuation").text(data.Data.MMDetail.ValuationClass);

                $("#lbAcct").text(data.Data.MMDetail.AcctAssmtGrpMat);

                $("#txtReqDated").val(data.Data.DataMMHeaderView.RequestDate);
                $("#txtReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);
                $("#txtReqEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#lbRole").text(data.Data.WorkflowRole);
                $("#txtAdditionalDesc").val(data.Data.MMDetail.AdditionalMatDesc);
                $("#txtReqType").val(data.Data.DataMMHeaderView.RequestType);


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

function GetHistoryMMDetailViewApprover(RequestNumber, RequestDated) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDetail?&RequestNumber=' + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Data.Error === false) {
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
                $("#txtMatDescGroup").val(data.Data.MMDetail.MatDesc);

                $("#txtSerialNumber").val(data.Data.MMDetail.SerialNumber);
                $("#txtManufacturer").val(data.Data.MMDetail.Manufacturer);
                $("#txtLoadingGrp").val(data.Data.MMDetail.LoadingGroup);
                $("#txtTransGrp").val(data.Data.MMDetail.TransGrp);
                $("#txtBatch").val(data.Data.MMDetail.Batch);
                $("#txtAvailability").val(data.Data.MMDetail.Availabilitys);
                $("#txtMaterialGroup").val(data.Data.MMDetail.MaterialGroup);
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
                $("#lbValuation").val(data.Data.MMDetail.ValuationClass);

                $("#txtAcct").val(data.Data.MMDetail.Acct);

                $("#txtReqDated").val(data.Data.DataMMHeaderView.RequestDate);
                $("#txtReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);
                $("#txtReqEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#lbRole").text(data.Data.WorkflowRole);
                $("#txtAdditionalDesc").val(data.Data.MMDetail.AdditionalMatDesc);
                $("#txtReqType").val(data.Data.DataMMHeaderView.RequestType);
                $("#btnDoc").html(data.Data.MMDetail.FileNames);
                $("#btnDoc").attr("href", data.Data.MMDetail.FileUrl)
              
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

function ModifyTrading() {
    let RequestNumber = $("#txtReqNumber").val();
    let RequestorName = $("#txtReqName").val();
    let RequestorEmail = $("#txtEmail").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let dpItemCategoryGroup = $("#txtItemCategoryGroup").val();
    let dpMMType = $("#txtMaterialType").val();
    let AcctAssmtGrpMat = $("#txtAcct").val();

    let dpMaterialCategory = $("#txtMaterialCategory").val();

    let DistrChanel = $("#txtDistrChanel").val();
    let TaxData = $("#txtTaxData").val();
    let UOM = $("#txtUOM").val();
    // let dpMaterialCategory = $("#dpMaterialCategory option:selected").text();
    let Manuf = $("#txtManuf").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Availability = $("#txtAvailability").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let MRPType = $("#txtMRP").val();
    let MaterialGroup = $("#txtMaterialGroup").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();

    let IndustrySector = $("#txtIndustrySector").val();
    let ProdHierarki = $("#txtProd").val();


    let DataObject =
    {
        RequestNumber: RequestNumber,
        PurchasingGroup: Purchasing,
        ItemCategoryGroup: dpItemCategoryGroup,
        MMType: dpMMType,
        AccAssmtGrpMat: AcctAssmtGrpMat,
        MaterialCategory: dpMaterialCategory,
        IndustrySector: IndustrySector,
        MaterialDescription: MaterialDescription,
        ManufacturerPartNumber: Manuf,
        ExternalManufacturer: ExternalManufacturer,
        WarehouseNumber: WarehouseNumber,
        ProfitCentre: ProfitCentre,
        SalesOrg: SalesOrg,
        SerialNumber: SerialNoProfile,
        LoadingGrp: LoadingGrp,
        ValuationClass: ValuationClass,
        Availability: Availability,
        MaterialGroups: MaterialGroup,
        ProdHierarchy: ProdHierarki,
        Purpose: Purpose,
        IndustrySector: IndustrySector,
        Manuf: Manuf,
        UOM: UOM,
        Tax: TaxData,
        TransGrp: TransGrp,
        DistrChanel: DistrChanel,
        PlantCode: PlantCode,
        MRPType: MRPType

    };

    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/ModifyTrading",
        data: JSON.stringify(DataObject),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error === true) {
                alert("Service Error " + data.Data.Message);
            }
            else {
                alert(data.Data.Message);
                open("/EMM/MMCompletedList", "_self");

            }
        },
        error: function (data) {

        }
    });
}

function Modify() {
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
    let MMExtraDesc = $("#txtAdditionalDesc").val();

    let DataObject =
    {
        WorkflowRole: WorkflowRole,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        AdditionalMMDesc: MMExtraDesc,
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
        MaterialType: MaterialType,
        MMType: MaterialType

    };

    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/ModifySubmit",
        data: JSON.stringify(DataObject),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error === true) {
                alert("Service Error " + data.Data.Message);
            }
            else {
                alert(data.Data.Message);
                open("/EMM/MMCompletedList", "_self");

            }
        },
        error: function (data) {

        }
    });
}

function ModifyNewDraft() {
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
    let MMExtraDesc = $("#txtAdditionalDesc").val();

    let DataObject =
    {
        WorkflowRole: WorkflowRole,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        AdditionalMMDesc: MMExtraDesc,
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
        url: "/EMM/ModifyNewDraft",
        data: JSON.stringify(DataObject),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error === true) {
                alert("Service Error " + data.Data.Message);
            }
            else {
                alert(data.Data.Message);
                open("/EMM/MMCompletedList", "_self");

            }
        },
        error: function (data) {

        }
    });
}

function SubmitDeletionNonRequest() {
    let RowID = $("#lbROWID").text();
    let SAPMMNumber = $("#lbSAPMMNumber").text();
    let Description = $("#lbSAPDescription").text();
    let Plant = $("#lbPlantSAP").text();
    let UOM = $("#lbUOMSAP").text();
    let Reason = $("#txtReasonSAP").val();

    if (Reason === null || Reason === "") {
        alert("You Must Enter The Reason For The Request");
    }
    else { 

    let DataObject =
    {
        RowID: RowID,
        SAPMMNumber: SAPMMNumber,
        Description: Description,
        Plant: Plant,
        UOM: UOM,
        Reason: Reason
    };

    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/DeletionNonRequest",
        data: JSON.stringify(DataObject),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error === true) {
                alert("Service Error " + data.Data.Message);
            }
            else {
                alert(data.Data.Message);
                open("/EMM/MMCompletedList", "_self");

            }
        },
        error: function (data) {

        }
    });
}
}

function MMValidation(RequestNumber,JenisMM) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/ModifyValidation?&RequestNumber=" + RequestNumber,
        data: null,
        success: function (data) {
            if (data.Data.Error === true) {
                alert("Error Occured :" + data.Data.Message);
            }
            else {
                if (JenisMM === "Non Trading") {
                    open("/EMM/MMModify?&RequestNumber=" + RequestNumber, "_self");

                }
                else {
                    open("/EMM/MMModifyTrading?&RequestNumber=" + RequestNumber, "_self");
                }
            }

        },
        error: function (data) {

        }
    });
}

//function UpdateMMRequestSubmitTrading() {

//    let ReqDate = $("#txtReqDate").val();
//    let ReqNumber = $("#txtReqNumber").val();
//    let ReqEmail = $("#txtEmail").val();
//    let SNEmployee = $("#txtSNEmployee").val();
//    let ReqName = $("#txtReqName").val();
//    let BusinessArea = $("#txtBusinessArea").val();
//    let Departemen = $("#txtDepartemen").val();
//    let ItemCategoryGrp = $("#txtItemCategoryGrp").val();
//    let PlantCode = $("#txtPlantCode").val();
//    let Purchasing = $("#txtPurchasingGroup").val();
//    let Authorization = $("#txtAuthorization").val();
//    let MaterialCategory = $("#txtMaterialCategory").val();
//    let DistrChanel = $("#txtDistrChanel").val();
//    let UOM = $("#txtUOM").val();
//    let TaxData = $("#txtTaxData").val();
//    let SerialNoProfile = $("#txtSerialNoProfile").val();
//    let Manufacturer = $("#txtManuf").val();
//    let LoadingGrp = $("#txtLoadingGrp").val();
//    let TransGrp = $("#txtTransGrp").val();
//    let Batch = $("#txtBatch").val();
//    let Availability = $("#txtAvailability").val();
//    let MaterialGrp = $("#txtMaterialGroup").val();
//    let MRP = $("#txtMRP").val();

//    let SalesOrg = $("#txtSalesOrg").val();
//    let ProfitCentre = $("#txtProfit").val();
//    let WarehouseNumber = $("#txtWarehouseNumber").val();
//    let Purpose = $("#txtPurpose").val();
//    let ExternalManufacturer = $("#txtExternalManufacturer").val();
//    let MaterialDescription = $("#txtMaterialDescription").val();
//    let AcctAssmtGrpMat = $("#txtAcct").val();
//    let ProdHierarchy = $("#txtProd").val();
//    let StoreLocation = $("#txtStoreLocation").val();
//    let MM = $("#txtMM").val();
//    let IndustrySector = $("#txtIndustrySector").val();


//    let DataObject =
//    {
//        MMType: MM,
//        StoreLocation: StoreLocation,
//        ProdHierarchy: ProdHierarchy,
//        RequestorDate: ReqDate,
//        RequestNumber: ReqNumber,
//        RequestorEmail: ReqEmail,
//        RequestorSNEmployee: SNEmployee,
//        RequestorName: ReqName,
//        BusinessArea: BusinessArea,
//        Departemen: Departemen,
//        ItemCategoryGroup: ItemCategoryGrp,
//        PlantCode: PlantCode,
//        Purchasing: Purchasing,
//        Authorization: Authorization,
//        MaterialCategory: MaterialCategory,
//        DistrChanel: DistrChanel,
//        UOM: UOM,
//        TaxData: TaxData,
//        SerialNumber: SerialNoProfile,
//        Manufacturer: Manufacturer,
//        LoadingGrp: LoadingGrp,
//        TransGrp: TransGrp,
//        Batch: Batch,
//        Availability: Availability,
//        MaterialGroups: MaterialGrp,
//        MRPType: MRP,

//        SalesOrg: SalesOrg,
//        ProfitCentre: ProfitCentre,
//        WarehouseNumber: WarehouseNumber,
//        Purpose: Purpose,
//        ExternalManufacturer: ExternalManufacturer,
//        MaterialDescription: MaterialDescription,
//        AcctAssmtGrpMat: AcctAssmtGrpMat,
//        IndustrySector:IndustrySector
//    };
//    if (MaterialCategory == null || PlantCode == null || Purchasing == null || MM == null || Authorization == null || DistrChanel == null ||
//        TaxData == null || UOM == null || Batch == null || Manufacturer == null || MaterialGrp == null || MaterialGrp=="" || Availability == null ||
//        LoadingGrp == null || TransGrp == null || MRP == null || SerialNoProfile == null || SalesOrg == null || ProfitCentre == null ||
//        WarehouseNumber == null || Purpose == null || ExternalManufacturer == null || MaterialDescription == null || AcctAssmtGrpMat == null ||
//        IndustrySector == null) {
//        alert("Untuk Pengajuan Approval Data Tidak Boleh Kosong, Periksa Field Mandatory");
//    }
//    else { 
//    $.ajax({
//        async: false,
//        type: "POST",
//        url: "/EMM/UpdateMMReqSubmitTrading",
//        data: JSON.stringify(DataObject),
//        accepts: "application/json",
//        contentType: "application/json",
//        success: function (data) {
//            if (data.Data.Error === true) {
//                alert("Service Error " + data.Data.Message);
//            }
//            else {
//                alert("Data Telah Diajukan Untuk Proses Approval ");
//                open("/EMM/MMRequestTrading", "_self");

//            }
//        },
//        error: function (data) {

//        }
//    });
//}
//}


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
    if  ($('#ckPlants').is(':checked')){ 
        console.log('check');

    }
    else {
        console.log('not check');


    }
    //console.log(valPlantCode);
}

function UpdateMMGroup() {

    let Reason = $("#txtReasonForMMChange").val();
    let ReqNumber = $("#txtReqNumber").val();
    let MatGroup = $("#txtMaterialGroup").val();

    if (Reason === "" || Reason === null) {
        alert("Reason For Material Group Change Have To Fill");
    }
    else {
        let DataObject =
        {
            Reason: Reason,
            RequestNumber: ReqNumber,
            MaterialGroup: MatGroup

        };

        $.ajax({
            async: false,
            type: "POST",
            url: "/EMM/UpdateMaterialGroup",
            data: JSON.stringify(DataObject),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {
                if (data.Data.Error === true) {
                    alert("Service Error " + data.Data.Message);
                }
                else {
                    alert(data.Data.Message);
                    open("/EMM/MMApprovalRequestView", "_self");

                }
            },
            error: function (data) {

            }
        });
    }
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
    let ItemCategory = $("#txtItemCategory").val();

    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let MMExtraDesc = $("#txtAdditionalDesc").val();
    let Tax = $("#txtTaxData").val();
    let Distr = $("#txtDistrChanel").val();
    //let Authorization = $("#txtAuthorization").val();
    let Prodh = $("#txtProdh").val();

    let SerialNumber = $("#txtSerialNumber").val();
    let Manufacturer = $("#txtManufacturer").val();
    let LoadingGrp = $("#txtloadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let Availability = $("#txtAvailability").val();
    let MRP = $("#txtMRP").val();
    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfitCentre").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let Acct = $("#txtAcct").val();
    let MaterialType = $("#txtMMType").val();
    let MaterialGroup = $("#txtMaterialGroup").val();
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
        valPlantCode = "ALL";
    }
    else {
        valPlantCode = $("#txtPlantCode").val();

    }

    let DataObject =
    {
        AdditionalMMDesc: MMExtraDesc,
        SalesOrg: SalesOrg,
        MMType:MaterialType,
        ItemCategoryGroup: ItemCategory,
        LoadingGrp: LoadingGrp,
        TransGrp: TransGrp,
        ManufacturerPartNumber: Manufacturer,
        ExternalManufacturer: ExternalManufacturer,
        ProdHierarchy: Prodh,
        Availability: Availability,
        ProfitCentre: ProfitCentre,
        MRPType: MRP,
        WarehouseNumber: WarehouseNumber,
        AccAssmtGrpMat: Acct,
        DistrChanel: Distr,
        Tax: Tax,
        SerialNumber: SerialNumber,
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
        MaterialGroups: MaterialGroup,
        GL: GL,
        GLDesc: GLDesc,
        Purpose: Purpose,
        MaterialDescription: MaterialDescription,
        ValuationClass: ValuationClass,
        IndustrySector: IndustrySector
       // MaterialType: MaterialType
    };
   
            $.ajax({
                async: false,
                type: "POST",
                url: "/EMM/UpdateMMReqSubmitNonTradingApproval",
                data: JSON.stringify(DataObject),
                accepts: "application/json",
                contentType: "application/json",
                success: function (data) {
                    if (data.Data.Error === true) {
                        alert("Service Error " + data.Data.Message);
                    }
                    else {
                        alert("Data Have Been Updated See The OutComing Status " + data.Data.Message);
                        open("/EMM/MMApprovalRequestView", "_self");

                    }
                },
                error: function (data) {

                }
            });
        
    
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
    let MMExtraDesc = $("#txtAdditionalDesc").val();
    let PICApprover = $("#txtPICApproval").val();

    // let filesUploads = $('#MMDoc').get(0);
    //let fileupload = filesUploads.files;
    //console.log(fileupload);
    //console.log(fileupload[0]);
    let fileData = new FormData();
    //let fileLength = fileupload.length;
  
    //    for (let i = 0; i < fileupload.length; i++) {
    //        fileData.append("Files", fileupload[i]);
    //    }
    fileData.append("AdditionalMMDesc", MMExtraDesc);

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
    fileData.append("PICApprover", PICApprover);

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
        AdditionalMMDesc: MMExtraDesc,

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
    if ( PlantCode == "" || PlantCode == null || MaterialType == null || MaterialGrp == null || MaterialGrp == "" || UOM == null
        || UOM == "" || GL == "" || GL == null || GLDesc == "" || GLDesc == null || Purpose == "" || Purpose == null || MaterialDescription == "" || MaterialDescription == null || ValuationClass=="" || ValuationClass == null) {
        alert("You Must Enter All The Mandatory Value To Proceed");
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
                alert("Data is Updated And Submitted To The Next Phase");
                open("/EMM/MMRequestNonTrading", "_self");

            }
        },
        error: function (data) {

        }
    });
}
}

function UpdateMMRequestDraftTrading() {
    let RequestNumber = $("#txtReqNumber").val();
    let RequestorName = $("#txtReqName").val();
    let RequestorEmail = $("#txtEmail").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let dpItemCategoryGroup = $("#txtItemCategoryGroup").val();


       let dpMMType = $("#txtMaterialType").val();


    let AcctAssmtGrpMat = $("#txtAcct").val();

    let dpMaterialCategory = $("#txtMaterialCategory").val();

    
  

   
 
    let DistrChanel = $("#txtDistrChanel").val();
    let TaxData = $("#txtTaxData").val();
    let UOM = $("#txtUOM").val();
   // let dpMaterialCategory = $("#dpMaterialCategory option:selected").text();
    let Manuf = $("#txtManuf").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Availability = $("#txtAvailability").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let MRPType = $("#txtMRP").val();
    let MaterialGroup = $("#txtMaterialGroup").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();

    let IndustrySector = $("#txtIndustrySector").val();
    let ProdHierarki = $("#txtProd").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
    fileData.append("RequestNumber", RequestNumber);
    fileData.append("MaterialCategory", dpMaterialCategory);
    fileData.append("PurchasingGroup", Purchasing);
    fileData.append("ItemCategoryGroup", dpItemCategoryGroup);
    fileData.append("RequestorName", RequestorName);
    fileData.append("RequestorEmail", RequestorEmail);
    fileData.append("PlantCode", PlantCode);
    fileData.append("Purchasing", Purchasing);
    fileData.append("MMType", dpMMType);
    fileData.append("DistrChanel", DistrChanel);
    fileData.append("Tax", TaxData);
    fileData.append("UOM", UOM);
    fileData.append("ManufacturerPartNumber", Manuf);
    fileData.append("ProdHierarchy", ProdHierarki);
    fileData.append("MaterialGroups", MaterialGroup);
    fileData.append("Availability", Availability);
    fileData.append("ValuationClass", ValuationClass);
    fileData.append("LoadingGrp", LoadingGrp);
    fileData.append("TransGrp", TransGrp);
    fileData.append("MRPType", MRPType);
    fileData.append("SerialNumber", SerialNoProfile);
    fileData.append("SalesOrg", SalesOrg);
    fileData.append("ProfitCentre", ProfitCentre);
    fileData.append("WarehouseNumber", WarehouseNumber);
    fileData.append("Purpose", Purpose);
    fileData.append("ExternalManufacturer", ExternalManufacturer);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("AccAssmtGrpMat", AcctAssmtGrpMat);
    fileData.append("IndustrySector", IndustrySector);


    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/UpdateMMReqDraftTrading",
        data: fileData,
        processData: false,
        //accepts: "application/json",
        contentType: false,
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

function UpdateMMRequestSubmitTrading() {
    let RequestNumber = $("#txtReqNumber").val();
    let RequestorName = $("#txtReqName").val();
    let RequestorEmail = $("#txtEmail").val();
    let PlantCode = $("#txtPlantCode").val();
    let Purchasing = $("#txtPurchasingGroup").val();
    let dpItemCategoryGroup = $("#txtItemCategoryGroup").val();


    let dpMMType = $("#txtMaterialType").val();


    let AcctAssmtGrpMat = $("#txtAcct").val();

    let dpMaterialCategory = $("#txtMaterialCategory").val();






    let DistrChanel = $("#txtDistrChanel").val();
    let TaxData = $("#txtTaxData").val();
    let UOM = $("#txtUOM").val();
    // let dpMaterialCategory = $("#dpMaterialCategory option:selected").text();
    let Manuf = $("#txtManuf").val();
    let SerialNoProfile = $("#txtSerialNoProfile").val();
    let Availability = $("#txtAvailability").val();
    let LoadingGrp = $("#txtLoadingGrp").val();
    let TransGrp = $("#txtTransGrp").val();
    let MRPType = $("#txtMRP").val();
    let MaterialGroup = $("#txtMaterialGroup").val();

    let SalesOrg = $("#txtSalesOrg").val();
    let ProfitCentre = $("#txtProfit").val();
    let WarehouseNumber = $("#txtWarehouseNumber").val();
    let Purpose = $("#txtPurpose").val();
    let ExternalManufacturer = $("#txtExternalManufacturer").val();
    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuation").val();

    let IndustrySector = $("#txtIndustrySector").val();
    let ProdHierarki = $("#txtProd").val();

    let filesUploads = $('#MMDoc').get(0);
    let fileupload = filesUploads.files;
    console.log(fileupload);
    console.log(fileupload[0]);

    let fileData = new FormData();
    for (let i = 0; i < fileupload.length; i++) {
        fileData.append("Files", fileupload[i]);
    }
    fileData.append("RequestNumber", RequestNumber);
    fileData.append("MaterialCategory", dpMaterialCategory);
    fileData.append("PurchasingGroup", Purchasing);
    fileData.append("ItemCategoryGroup", dpItemCategoryGroup);
    fileData.append("RequestorName", RequestorName);
    fileData.append("RequestorEmail", RequestorEmail);
    fileData.append("PlantCode", PlantCode);
    fileData.append("Purchasing", Purchasing);
    fileData.append("MMType", dpMMType);
    fileData.append("DistrChanel", DistrChanel);
    fileData.append("Tax", TaxData);
    fileData.append("UOM", UOM);
    fileData.append("ManufacturerPartNumber", Manuf);
    fileData.append("ProdHierarchy", ProdHierarki);
    fileData.append("MaterialGroups", MaterialGroup);
    fileData.append("Availability", Availability);
    fileData.append("ValuationClass", ValuationClass);
    fileData.append("LoadingGrp", LoadingGrp);
    fileData.append("TransGrp", TransGrp);
    fileData.append("MRPType", MRPType);
    fileData.append("SerialNumber", SerialNoProfile);
    fileData.append("SalesOrg", SalesOrg);
    fileData.append("ProfitCentre", ProfitCentre);
    fileData.append("WarehouseNumber", WarehouseNumber);
    fileData.append("Purpose", Purpose);
    fileData.append("ExternalManufacturer", ExternalManufacturer);
    fileData.append("MaterialDescription", MaterialDescription);
    fileData.append("AccAssmtGrpMat", AcctAssmtGrpMat);
    fileData.append("IndustrySector", IndustrySector);

    if (UOM === null || UOM === "" || PlantCode === "" || PlantCode === null || ValuationClass === null || ValuationClass === "" || ProdHierarki === null || ProdHierarki === ""
        || MaterialGroup === null || MaterialGroup === "" || MaterialDescription === "" || MaterialDescription === null || Purpose === null || Purpose === "" || Purchasing === "" ||
        Purchasing === null

    )
    {
        alert("The Required Field Must Be Inputted");
    }

    else 
        {
            $.ajax({
                async: false,
                type: "POST",
                url: "/EMM/UpdateMMReqSubmitTrading",
                data: fileData,
                processData: false,
                //accepts: "application/json",
                contentType: false,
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
    let MMExtraDesc = $("#txtAdditionalDesc").val();
    let PICApprover = $("#txtPICApproval").val();

    let DataObject =
    {
        WorkflowRole: WorkflowRole,
        RequestorDate: ReqDate,
        RequestNumber: ReqNumber,
        RequestorEmail: ReqEmail,
        RequestorSNEmployee: SNEmployee,
        AdditionalMMDesc: MMExtraDesc,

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
        MaterialType: MaterialType,
        PICApprover: PICApprover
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

function GetModifiedData(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/GetModifiedData?&RequestNumber=" + RequestNumber,
        data: null,
        success: function (data) {
            if (data.Data.Error == false) {
                if (data.Data.DataMMHeaderView.SAPMMNumber == "null") {
                    $("#lbModSAPMMNumber").text("-");


                }
                else {
                    $("#lbModSAPMMNumber").text(data.Data.DataMMHeaderView.SAPMMNumber);
                }
                $("#lbModReqNumber").text(RequestNumber);
                       

                $("#lbModItemCatGroup").text(data.Data.DataMMRequestDetail.ItemCategoryGroup);
                
                $("#lbModPlant").text(data.Data.DataMMRequestDetail.PlantCode);
                $("#lbModPurchasing").text(data.Data.DataMMRequestDetail.PurchasingGroup);
                $("#lbModMMType").text(data.Data.DataMMRequestDetail.MMType);
                //$("#txtAuthorization").val(data.Data.DataMMRequestDetail.AuthorizationGroup);

                $("#lbModDistr").text(data.Data.DataMMRequestDetail.DistrChanel);
                $("#lbModUOM").text(data.Data.DataMMRequestDetail.UOM);
                $("#lbModTax").text(data.Data.DataMMRequestDetail.TaxData);
                // $("#txtExtend").val(data.Data.DataMMRequestDetail.Extend);

                $("#lbModSerialNo").text(data.Data.DataMMRequestDetail.SerialNumber);
                $("#lbModManufPartNumber").text(data.Data.DataMMRequestDetail.Manufacturer);
                $("#lbModLoadingGrp").text(data.Data.DataMMRequestDetail.LoadingGroup);
                $("#lbModTransGrp").text(data.Data.DataMMRequestDetail.TransGrp);
                $("#lbModAvail").text(data.Data.DataMMRequestDetail.Availabilitys);
                $("#lbModMaterialGroup").text(data.Data.DataMMRequestDetail.MaterialGroup);
                $("#lbModMRP").text(data.Data.DataMMRequestDetail.MRPType);
                $("#lbModGL").text(data.Data.DataMMRequestDetail.GL);
                $("#lbModGLDesc").text(data.Data.DataMMRequestDetail.GLDesc);

                $("#lbModMaterialCategory").text(data.Data.DataMMRequestDetail.MaterialCategory);

                $("#lbModValuation").text(data.Data.DataMMRequestDetail.ValuationClass);
                $("#lbModAdditionalMatDesc").text(data.Data.DataMMRequestDetail.AdditionalMatDesc);
                $("#lbModWarehouseNumber").text(data.Data.DataMMRequestDetail.WarehouseNumber);
                $("#lbModExtManuf").text(data.Data.DataMMRequestDetail.ExternalManufacturer);
                $("#lbModMaterialDescription").text(data.Data.DataMMRequestDetail.MaterialDescription);
                $("#lbModProfitCentre").text(data.Data.DataMMRequestDetail.ProfitCentre);
                $("#lbModSalesOrg").text(data.Data.DataMMRequestDetail.SalesOrg);
                $("#lbModIndustrySector").text(data.Data.DataMMRequestDetail.IndustrySector);
                $("#lbModProdh").text(data.Data.DataMMRequestDetail.ProdHierarchy);
                $("#lbModMatType").text(data.Data.DataMMRequestDetail.MMType);
                $("#lbModAcct").text(data.Data.DataMMRequestDetail.AcctAssmtGrpMat);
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

function GetMMDetailForView(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/GetMMDetailForEdit?&RequestNumber=" + RequestNumber,
        data: null,
        success: function (data) {
            if (data.Data.Error == false) {
                if (data.Data.DataMMHeaderView.SAPMMNumber == "null") {
                    $("#lbSAPMMNumber").text("-");


                }
                else {
                    $("#lbSAPMMNumber").text(data.Data.DataMMHeaderView.SAPMMNumber);
                }
                $("#lbReqDated").val(data.Data.DataMMHeaderView.RequestDate);
                $("#lbReqNumber").text(RequestNumber);
                $("#lbReqEmail").val(data.Data.DataMMHeaderView.RequestorEmail);
                $("#lbSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
               // $("#txtApprover").val(data.Data.DataMMHeaderView.Approver);

                $("#lbReqName").val(data.Data.DataMMHeaderView.RequestorName);
                $("#lbReqBusiness").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#lbReqDepartmen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);

                $("#lbItemCatGroup").text(data.Data.DataMMRequestDetail.ItemCategoryGroup);

                $("#lbPlant").text(data.Data.DataMMRequestDetail.PlantCode);
                $("#lbPurchasing").text(data.Data.DataMMRequestDetail.PurchasingGroup);
                $("#lbMMType").text(data.Data.DataMMRequestDetail.MMType);
                //$("#txtAuthorization").val(data.Data.DataMMRequestDetail.AuthorizationGroup);

                $("#lbDistr").text(data.Data.DataMMRequestDetail.DistrChanel);
                $("#lbUOM").text(data.Data.DataMMRequestDetail.UOM);
                $("#lbTax").text(data.Data.DataMMRequestDetail.TaxData);
               // $("#txtExtend").val(data.Data.DataMMRequestDetail.Extend);

                $("#lbSerialNo").text(data.Data.DataMMRequestDetail.SerialNumber);
                $("#lbManufPartNumber").text(data.Data.DataMMRequestDetail.Manufacturer);
                $("#lbLoadingGrp").text(data.Data.DataMMRequestDetail.LoadingGroup);
                $("#lbTransGrp").text(data.Data.DataMMRequestDetail.TransGrp);
                $("#txtBatch").text(data.Data.DataMMRequestDetail.Batch);
                $("#lbAvail").text(data.Data.DataMMRequestDetail.Availabilitys);
                $("#lbMaterialGroup").text(data.Data.DataMMRequestDetail.MaterialGroup);
                $("#lbMRP").text(data.Data.DataMMRequestDetail.MRPType);
                $("#lbGL").text(data.Data.DataMMRequestDetail.GL);
                $("#lbGLDesc").text(data.Data.DataMMRequestDetail.GLDesc);

                $("#lbMaterialCategory").text(data.Data.DataMMRequestDetail.MaterialCategory);

                $("#lbValuation").text(data.Data.DataMMRequestDetail.ValuationClass);
                $("#lbPurpose").text(data.Data.DataMMRequestDetail.Purpose);
                $("#lbAdditionalMatDesc").text(data.Data.DataMMRequestDetail.AdditionalMatDesc);
                $("#lbWarehouseNumber").text(data.Data.DataMMRequestDetail.WarehouseNumber);
                $("#lbExtManuf").text(data.Data.DataMMRequestDetail.ExternalManufacturer);
                $("#lbMaterialDescription").text(data.Data.DataMMRequestDetail.MaterialDescription);
                $("#lbProfitCentre").text(data.Data.DataMMRequestDetail.ProfitCentre);
                $("#lbSalesOrg").text(data.Data.DataMMRequestDetail.SalesOrg);
                $("#lbIndustrySector").text(data.Data.DataMMRequestDetail.IndustrySector);
                $("#lbProdh").text(data.Data.DataMMRequestDetail.ProdHierarchy);
                $("#lbMatType").text(data.Data.DataMMRequestDetail.MMType);
                $("#lbAcct").text(data.Data.DataMMRequestDetail.AcctAssmtGrpMat);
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



function GetMMHeaderSAP(MarcID, Plant, ReqType) {
    let Objects =
    {
        MATNR: MarcID,
        BWKEY: Plant,
        ReqType: ReqType
    };
    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/GetDetailSAPReq",
        data: JSON.stringify(Objects),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error === false) {

                if (ReqType === "Deletion Request" || ReqType === "UnDeletion Request") {
                    $("#txtReqNumber").val("SAP" + "-" + "000" + "-" + data.Data.DetailMMDeletionNonRequestDTO.RequestID);
                    if (data.Data.DetailMMDeletionNonRequestDTO.DeletionStatus === "ACTIVE") {
                        $("#txtReqType").val(ReqType);

                    }

                    else {
                        $("#txtReqType").val(ReqType);
                    }
                    $("#txtReqDated").val(data.Data.DetailMMDeletionNonRequestDTO.RequestedDated);
                    $("#txtReqEmail").val(data.Data.DetailMMDeletionNonRequestDTO.RequestedBy);

                    $("#txtMATNR").val(data.Data.DetailMMDeletionNonRequestDTO.RequestNumber);
                    $("#txtPurpose").val(data.Data.DetailMMDeletionNonRequestDTO.ReasonForDeletion);

                    $("#txtMatGroup").val(data.Data.DetailMaterialNumber.MATKL);

                    $("#txtMaterialDescription").val(data.Data.DetailMMDeletionNonRequestDTO.Descriptions);
                    $("#txtValuationClass").val(data.Data.DetailMaterialNumber.BKLAS);
                    $("#txtPlantCode").val(data.Data.DetailMMDeletionNonRequestDTO.Plant);
                    $("#txtPurchasingGroup").val(data.Data.DetailMaterialNumber.EKGRP);

                    $("#txtUOM").val(data.Data.DetailMMDeletionNonRequestDTO.UOM);


                }
                if (ReqType === "Extend Request") {


                    $("#txtReqNumber").val("SAP" + "-" + "000" + "-" + data.Data.DetailMaterialNumber.Id);
                    $("#txtReqType").val(ReqType);
                    $("#txtReqDated").val(data.Data.ViewDetailSAPExtend.RequestedDated);
                    $("#txtReqEmail").val(data.Data.ViewDetailSAPExtend.ExtendRequestor);

                    $("#txtMATNR").val(data.Data.DetailMaterialNumber.MATNR);
                    $("#txtPurpose").val("Material Extend All Plant");

                    $("#txtMatGroup").val(data.Data.DetailMaterialNumber.MATKL);

                    $("#txtMaterialDescription").val(data.Data.DetailMaterialNumber.MAKTX);
                    $("#txtValuationClass").val(data.Data.DetailMaterialNumber.BKLAS);
                    $("#txtPlantCode").val(data.Data.DetailMaterialNumber.BWKEY);
                    $("#txtPurchasingGroup").val(data.Data.DetailMaterialNumber.EKGRP);

                    $("#txtUOM").val(data.Data.DetailMaterialNumber.MEINS);


                }
                if (ReqType==="Modify Request") {
                    $("#txtReqNumber").val("SAP" + "-" + "000" + "-" + data.Data.DataSAPModify.ModifyId);
                    $("#txtReqType").val(ReqType);
                    $("#txtReqDated").val(data.Data.DataSAPModify.RequestedDated);
                    $("#txtReqDate").val(data.Data.DataSAPModify.RequestedDated);
                    $("#txtReqEmail").val(data.Data.DataSAPModify.ModifyRequestor);

                    $("#txtMATNR").val(data.Data.DataSAPModify.MATNR);
                    $("#txtPurpose").val(data.Data.DataSAPModify.ModifyReason);

                    $("#txtMatGroup").val(data.Data.DataSAPModify.MaterialGroup);                    
                    $("#txtMaterialGroup").val(data.Data.DataSAPModify.MaterialGroup);
                    $("#txtMaterialDescription").val(data.Data.DataSAPModify.MaterialDescription);
                    $("#txtValuationClass").val(data.Data.DataSAPModify.ValuationClass);
                    $("#txtValuation").val(data.Data.DataSAPModify.ValuationClass);

                    $("#txtPlantCode").val(data.Data.DataSAPModify.BWKEY);
                    //$("#txtPurchasingGroup").val(data.Data.DataSAPModify.EKGRP);

                    $("#txtUOM").val(data.Data.DataSAPModify.UOM);
                }


                $("#txtEmail").val(data.Data.EmployeeDetail.Email);
                $("#txtSNEmployee").val(data.Data.EmployeeDetail.SAP_USER_ID);
                $("#txtReqName").val(data.Data.EmployeeDetail.Employee_Name);
                $("#txtBusinessArea").val(data.Data.EmployeeDetail.Business_Area + "-" + data.Data.EmployeeDetail.Business_Area_Desc);
                $("#txtDepartemen").val(data.Data.EmployeeDetail.Department_Id + "-" + data.Data.EmployeeDetail.Department_Name);
                $("#txtWorkflowRole").val(data.Data.EmployeeDetail.WorkflowRole);


            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        }
    });

}



function GetMMHeaderSAPForExtend(MarcID, Plant,ReqType) {
    let Objects =
    {
        MATNR: MarcID,
        BWKEY: Plant
    };
    $.ajax({
        async: false,
        type: "POST",
        url: "/EMM/GetDetailSAPReqForExtend",
        data: JSON.stringify(Objects),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {
            if (data.Data.Error === false) {

             

                $("#txtMATNR").val(data.Data.DetailMaterialNumber.MATNR);

                $("#txtMatGroup").val(data.Data.DetailMaterialNumber.MATKL);
                $("#txtPurpose").val("Material Extend To All Plant");

                $("#txtMaterialDescription").val(data.Data.DetailMaterialNumber.MAKTX);
                $("#txtValuationClass").val(data.Data.DetailMaterialNumber.BKLAS);
                $("#txtPlantCode").val(data.Data.DetailMaterialNumber.BWKEY);
                $("#txtPurchasingGroup").val(data.Data.DetailMaterialNumber.EKGRP);

                $("#txtUOM").val(data.Data.DetailMaterialNumber.MEINS);
                $("#txtReqDated").val(data.Data.ViewDetailSAPExtend.RequestedDated);

                $("#txtReqEmail").val(data.Data.ViewDetailSAPExtend.ExtendRequestor);

            }
            else {
                alert(data.Data.Message);
            }
        },
        error: function (data) {

        }
    });

}

function GetMMDeletionDetailForView(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/GetMMDetailForEdit?&RequestNumber=" + RequestNumber,
        data: null,
        success: function (data) {
            if (data.Data.Error === false) {
                $("#lbMMNumber").text(data.Data.DataMMHeaderView.SAPMMNumber);
                $("#lbReqNumber").text(RequestNumber);
                $("#lbPurpose").text(data.Data.DataMMRequestDetail.Purpose);
                $("#lbMaterialDescription").text(data.Data.DataMMRequestDetail.MaterialDescription);          
                $("#btnDoc").html(data.Data.DataMMRequestDetail.FileNames);
                $("#btnDoc").attr("href", data.Data.DataMMRequestDetail.FileUrl)

                if (data.Data.DataMMHeaderView.WorkflowStatus=== "11") {
                    $("#lbType").text("Unblocked Request")
                }
                if (data.Data.DataMMHeaderView.WorkflowStatus === "15" || data.Data.DataMMHeaderView.WorkflowStatus === "09"
                    || data.Data.DataMMHeaderView.WorkflowStatus==="12") {
                    $("#lbType").text("Blocked Request")
                }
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

                $("#txtAcct").val(data.Data.DataMMRequestDetail.AcctAssmtGrpMat);
                $("#txtMaterialCategory").val(data.Data.DataMMRequestDetail.MaterialCategory);
                $("#txtMaterialType").val(data.Data.DataMMRequestDetail.MMType);

                $("#txtPlantCode").val(data.Data.DataMMRequestDetail.PlantCode);
                $("#txtPurchasingGroup").val(data.Data.DataMMRequestDetail.PurchasingGroup);
               // $("#txtMMNumber").val(data.Data.DataMMRequestDetail.MMType);
                $("#txtAuthorization").val(data.Data.DataMMRequestDetail.AuthorizationGroup);
                $("#txtMaterialCategory").val(data.Data.DataMMRequestDetail.MaterialCategory);
                $("#txtItemCategoryGroup").val(data.Data.DataMMRequestDetail.ItemCategoryGroup);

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
                $("#txtAdditionalDesc").val(data.Data.DataMMRequestDetail.AdditionalMatDesc);
                $("#txtMatDesc").val(data.Data.DataMMRequestDetail.MatDesc);
                $("#txtPICApproval").val(data.Data.DataMMHeaderView.Approver);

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

function ViewWorkflowLog(RequestNumber) {

    $.ajax({
        async: false,
        type: "GET",
        url: "/EMM/GetMMWorkflowLog?&RequestNumber=" + RequestNumber,
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbWorkflowLog').DataTable({
                    "bDestroy": true,

                    paging: false,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: false,
                    bAutoWidth:false,
                    searching: false,
                    data: data.Data.ListViewWorkflowLog,
                    columns: [
                      
                       /* { title:'Workflow Log ID',data: 'WorkflowLogID' },*/
                        {
                            title: 'Request Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Status Workflow', data: 'StatusWorkflow'
                        },
                        {
                            title: 'Reason', data: 'Reason'
                        },
                        {
                            title: 'Modified Dated', data: 'ModifiedDated'
                        },
                        {
                            title: 'PIC', data: 'Actor'
                        }

                    ]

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


function LoadUOM() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetT006',
        data: null,

        success: function (data) {

            if (data.Data.Error == false) {
                $('#tbUOM').DataTable({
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
                        //{
                        //    title: 'Id', data: 'Id'

                        //},
                        {
                            title:'Satuan',data: 'MSEHI'

                        },
                        {
                            title:'Description',  data: 'TEXT'
                        }

                    ]

                });
                $('#tbUOM tbody').on('click', '#btnCheckout', function () {
                    // Get the DataTable API

                    let Data = $('#tbUOM').DataTable().row($(this).parents('tr')).data();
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
                        { title:'Id', data: 'Id' },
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
                    RoleData1 += "<option value = '" + DataMaterial[i].ID + " '>" + DataMaterial[i].Prefix +"-"+ DataMaterial[i].Descriptions + " </option>";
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

function ValidasiEditRemoveTrading(RequestNumber) {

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
                open("/EMM/MMEditRequestFormTrading?&RequestNumber=" + RequestNumber, "_Self");

            }

        },
        error: function (data) {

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

function LoadMMRequestTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMRequestTrading',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error == false) {
                 $('#tbMMRequestTrading').DataTable({
                    "bDestroy": true,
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
                                return '<button type="button" title="View Detail MM Request" id="btnReqTrading" class="btn btn-link">' + data + '</button>'
                            }
                        },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Approver Create New (CEG|Sourcing Lead|Buyer SCCP)', data: 'Approver'
                        },
                        //{
                        //    title: 'Approver (CEG|Sourcing Lead|Buyer SCCP)', data: 'Approver',
                        //    render: function (data, type, row) {
                        //        if (data === null || data === "") {
                        //            return null;
                        //        }
                        //        else {
                        //            let SplitArray = data.split(',');
                        //            return '<Label  class="customCEG">' + SplitArray[0] + '</Label>' +
                        //                '<Label  class="customSCCP">' + SplitArray[1] + '</Label>' +
                        //                '<Label  class="customBuyer">' + SplitArray[2] + '</Label>'

                        //        }
                        //    }
                        //},
                        {
                            title: 'PIC Sourcing', data: 'PICSourcing'
                        },
                        //{
                        //    title: 'PIC Sourcing', data: 'PICSourcing',
                        //    render: function (data, type, row) {
                        //        if (data === null || data === "") {
                        //            return null;
                        //        }
                        //        else {
                        //        return '<Label  class="customSourcing">' + data + '</Label>'
                        //    }
                        //    }
                        //},
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        //{
                        //    title: 'Approval Status', data: 'ApprovalStatus',
                        //    render: function (data, type, row) {
                        //        if (data == "Draft") {
                        //            return '<Label  class="customDraft">' + data + '</Label>'
                        //        }
                        //        if (data == "Waiting For CEG / BPO Review") {
                        //            return '<Label class="customCEG">' + data + '</Label>'
                        //        }
                        //        if (data == "Completed") {
                        //            return '<Label class="customCompleted">' + data + '</Label>'
                        //        }
                        //        if (data == "Buyer SCCP Review") {
                        //            return '<Label class="customBuyer">' + data + '</Label>'
                        //        }
                        //        if (data == "Waiting For Sourcing Review") {
                        //            return '<Label class="customSourcing">' + data + '</Label>'
                        //        }
                        //        if (data == "Rejected") {
                        //            return '<Label class="customRejected">' + data + '</Label>'
                        //        }

                        //    else
                        //    {
                        //            return '<Label class="customOther">' + data + '</Label>'

                        //    }
                        //    }
                        //},
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'Purpose'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbMMRequestTrading tbody').on('click', '#btnReqTrading', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    open("/EMM/MMRequestViewTrading?&RequestNumber=" + RN, "_self");

                });
                $('#tbMMRequestTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    var ViewModal = document.getElementById('ViewModal');

                    ViewModal.style.display = 'block';
                    //GetMMDetailView(RN, RD);
                    GetWorkflowLog(RN);

                });

                $('#tbMMRequestTrading tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestTrading').DataTable().row($(this).parents('tr')).data();
                    ValidasiEditRemoveTrading(Data.RequestNumber);

                });

                $('#tbMMRequestTrading tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestTrading').DataTable().row($(this).parents('tr')).data();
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
                $('#tbMMRequestNonTrading').DataTable({
                    "bDestroy": true,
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
                            title: 'Approver Create New (CEG|Sourcing Lead|Buyer SCCP)', data: 'Approver'
                        },
                        //{
                        //    title: 'Approver (CEG|Sourcing Lead|Buyer SCCP)', data: 'Approver',
                        //    render: function (data, type, row) {
                        //        if (data === null || data === "") {
                        //            return null;
                        //        }
                        //        else {
                        //            let SplitArray = data.split(',');
                        //            return '<Label  class="customCEG">' + SplitArray[0] + '</Label>' +
                        //                '<Label  class="customSCCP">' + SplitArray[1] + '</Label>' +
                        //                '<Label  class="customBuyer">' + SplitArray[2] + '</Label>'

                        //        }
                        //    }
                        //},
                        {
                            title: 'PIC Sourcing', data: 'PICSourcing'
                        },
                        //{
                        //    title: 'PIC Sourcing', data: 'PICSourcing',
                        //    render: function (data, type, row) {
                        //        if (data === null || data === "") {
                        //            return null;
                        //        }
                        //        else {
                        //        return '<Label  class="customSourcing">' + data + '</Label>'
                        //    }
                        //    }
                        //},
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        //{
                        //    title: 'Approval Status', data: 'ApprovalStatus',
                        //    render: function (data, type, row) {
                        //        if (data == "Draft") {
                        //            return '<Label  class="customDraft">' + data + '</Label>'
                        //        }
                        //        if (data == "Waiting For CEG / BPO Review") {
                        //            return '<Label class="customCEG">' + data + '</Label>'
                        //        }
                        //        if (data == "Completed") {
                        //            return '<Label class="customCompleted">' + data + '</Label>'
                        //        }
                        //        if (data == "Buyer SCCP Review") {
                        //            return '<Label class="customBuyer">' + data + '</Label>'
                        //        }
                        //        if (data == "Waiting For Sourcing Review") {
                        //            return '<Label class="customSourcing">' + data + '</Label>'
                        //        }
                        //        if (data == "Rejected") {
                        //            return '<Label class="customRejected">' + data + '</Label>'
                        //        }

                        //    else
                        //    {
                        //            return '<Label class="customOther">' + data + '</Label>'

                        //    }
                        //    }
                        //},
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'Purpose'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnReq', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    open("/EMM/MMRequestViewNonTrading?&RequestNumber=" + RN,"_self");

                });
                $('#tbMMRequestNonTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;

                    var ViewModal = document.getElementById('ViewModal');

                    ViewModal.style.display = 'block';
                    //GetMMDetailView(RN, RD);
                    GetWorkflowLog(RN);

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    ValidasiEditRemove(Data.RequestNumber);

                });

                $('#tbMMRequestNonTrading tbody').on('click', '#btnRemove', function () {
                    // Get the DataTable API
                    let Data = $('#tbMMRequestNonTrading').DataTable().row($(this).parents('tr')).data();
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

function Deletion() {
    let ReqNumber = $("#lbReqNumber").text();
    let Status = $("#lbType").text();
    let Reason = $("#txtReason").val();
    if (Reason === null || Reason === "") {
        alert("You Must Enter The Reason Value");
    }
    else { 

        let ObjectData =
        {
            RequestNumber: ReqNumber,
            Reason: Reason,
            Status: Status
        };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/Deletion',
        data: JSON.stringify(ObjectData),
        accepts: "application/json",
        contentType: "application/json",
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            alert(data.Data.Message);
            open("/EMM/MMCompletedList", "_self");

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
}


function SLADeletionView(RequestNumber) {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SLADeletionView?&RequestNumber=' + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error === false) {

                 $('#tbSLAModify').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.SLAModifyView,
                    columns: [



                        {
                            title: 'Row ID', data: 'SLAId'

                        },
                        {
                            title: 'Requestor Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },

                        {
                            title: 'Last Approval Date', data: 'LastApprovalDated'
                        },
                        {
                            title: 'Progress Dated', data: 'ProgressDated'
                        },
                         {
                            title: 'Status', data: 'StatusApproval'
                        }

                    ]

                });



                $('#tbSLADeletion').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.SLADeletionView,
                    columns: [

                       

                        {
                             title: 'Row ID', data: 'SLAId'
                          
                        },
                        {
                            title: 'Requestor Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },

                        {
                            title: 'Last Approval Date', data: 'LastApprovalDated'
                        }, {
                            title: 'Progress Dated', data: 'ProgressDated'
                        }
                    

                    ]

                });
                 $('#tbSLAUnDeletion').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.SLAUnDeletionView,
                    columns: [



                        {
                            title: 'Row ID', data: 'SLAId'

                        },
                        {
                            title: 'Requestor Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },

                        {
                            title: 'Last Approval Date', data: 'LastApprovalDated'
                        }, {
                            title: 'Progress Dated', data: 'ProgressDated'
                        }


                    ]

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
function LoadMMNonRequestDeletionNonTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMDeletionNonRequest',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error === false) {
                //deletion
                $('#tbDeletionNonReqMMRequestDeletionNonTrading').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.MMDeletionNonRequestDTO,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnDeletionNonReqSLA" title="View SLA"  class="btn btn-primary detail">' +
                                    '<i class="fa fa-calendar"></i></button> <button type="button" id="btnDeletionNonReqView" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button>';
                                   
                            }
                        },
                        {
                            title: 'Request Number', data: 'MARCId',

                        },
                        //{
                        //    "bSortable": true, title: 'Request Number', data: 'MARCId',
                        //    render: function (data, type, row) {
                        //        return '<button type="button" title="View Detail MM Request" id="btnReqViewDetail" class="btn btn-link">' + data + '</button>'
                        //    }
                        //},
                        {
                            title: 'Requestor Name', data: 'RequestedBy'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },
                        {
                            title: 'Reason', data: 'ReasonForDeletion'
                        },
                        {
                            title: 'Descriptions', data: 'Descriptions'
                        },
                        {
                            title: 'Plant', data: 'Plant'
                        },
                        {
                            title: 'Approver', data: 'DeletionApprover'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        
                        {
                            title: 'SAP MM Number', data: 'RequestNumber'
                        }

                    ]

                });
                $('#tbDeletionNonReqMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqSLA', function () {
                    let Data = $('#tbDeletionNonReqMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    var SLAModal = document.getElementById('SAPSLAModal');
                    SLAModal.style.display = 'block';
                    //SLACreate(RN);
                    //SLADeletionView(RN)
                    ViewSLASAP(RN, Data.Plant) 

                });
                $('#tbDeletionNonReqMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqReq', function () {
                    let Data = $('#tbDeletionNonReqMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    open("/EMM/MMRequestDeletionViewNonTrading?&RequestNumber=" + RN, "_self");
                });
                $('#tbDeletionNonReqMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqView', function () {
                    let Data = $('#tbDeletionNonReqMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let Plant = Data.Plant;
                    let RD = Data.RequestDate;
                    var ViewModal = document.getElementById('ViewModal');
                    ViewModal.style.display = 'block';
                    GetWorkflowLogSAP(RN,Plant);

                });
                $('#tbDeletionNonReqMMRequestDeletionNonTrading tbody').on('click', '#btnReqViewDetail', function () {
                    let Data = $('#tbDeletionNonReqMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    let Plant = Data.Plant;

                    var ViewDetailModal = document.getElementById('ViewDetailModal');
                    ViewDetailModal.style.display = 'block';
                    GetMMHeaderSAP(RN,Plant,"Deletion Request");
                    //GetWorkflowLog(RN);

                });
                $('#tbDeletionNonReqMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqRemove', function () {
                    let Data = $('#tbDeletionNonReqMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    ValidatioNDeletion(Data.RequestNumber);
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

function LoadExtendNonRequest() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/ViewSAPExtend',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error === false) {
                //deletion
                $('#tbExtendMMRequestDeletionNonTrading').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ViewSAPExtend,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnDeletionNonReqSLA" title="View SLA"  class="btn btn-primary detail">' +
                                    '<i class="fa fa-calendar"></i></button> <button type="button" id="btnDeletionNonReqView" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button>';

                            }
                        },
                        {
                            title: 'Request Number', data: 'MarcID'

                        },
                        //{
                        //    "bSortable": true, title: 'Request Number', data: 'MarcID',
                        //    render: function (data, type, row) {
                        //        return '<button type="button" title="View Detail MM Request" id="btnExtendDetail" class="btn btn-link">' + data + '</button>'
                        //    }
                        //},
                        {
                            title: 'Requestor Name', data: 'ExtendRequestor'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },
                        {
                            title: 'Plant', data: 'BWKEY'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescriptions'
                        },
                        {
                            title: 'Approver', data: 'ExtendApprover'
                        },
                        {
                            title: 'Approval Status', data: 'WorkflowStatus'
                        },
                     
                        {
                            title: 'SAP MM Number', data: 'MATNR'
                        },
                       

                    ]

                });
                $('#tbExtendMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqSLA', function () {
                    let Data = $('#tbExtendMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    var SLAModal = document.getElementById('SAPSLAModal');
                    SLAModal.style.display = 'block';
                    //SLACreate(RN);
                    //SLADeletionView(RN)
                    ViewSLASAP(Data.MATNR, Data.BWKEY) 

                });
                $('#tbExtendMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqReq', function () {
                    let Data = $('#tbExtendMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    open("/EMM/MMRequestDeletionViewNonTrading?&RequestNumber=" + RN, "_self");
                });
                $('#tbExtendMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqView', function () {
                    let Data = $('#tbExtendMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.MATNR;
                    let Plant = Data.BWKEY;
                    let RD = Data.RequestDate;
                    var ViewModal = document.getElementById('ViewModal');
                    ViewModal.style.display = 'block';
                    GetWorkflowLogSAP(RN,Plant);

                });
                $('#tbExtendMMRequestDeletionNonTrading tbody').on('click', '#btnExtendDetail', function () {
                    let Data = $('#tbExtendMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                 
                    let RD = Data.RequestDate;
                    let RN = Data.MATNR;
                    let Plant = Data.BWKEY;
                    var ViewDetailModal = document.getElementById('ViewDetailModal');
                    ViewDetailModal.style.display = 'block';
                    GetMMHeaderSAPForExtend(RN, Plant,"Extend Request");
                    //GetWorkflowLog(RN);

                });
                $('#tbExtendMMRequestDeletionNonTrading tbody').on('click', '#btnDeletionNonReqRemove', function () {
                    let Data = $('#tbExtendMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    ValidatioNDeletion(Data.RequestNumber);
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



function LoadMMRequestDeletionNonTrading() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMRequestDeletionNonTrading',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error === false) {
                //active
                 $('#tbMMRequestDeletionNonTrading').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,             
                    searching: true,
                    data: data.Data.ListMMHeaderView,
                    columns: [

                        {
                            title:'Action',
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnSLA" title="View SLA"  class="btn btn-primary detail">' +
                                     '<i class="fa fa-calendar"></i></button> <button type="button" id="btnView" title="View History Approval"  class="btn btn-success detail">' +       
                                    '<i class="fa fa-eye"></i></button> <button title="Modify Request" type="button" id="btnEdit"  class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil"></i></button> <button title="Deletion Request" type="button" id="btnRemove"  class="btn btn-danger detail">' +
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
                            title: 'Approver (CEG|SCCP|Buyer SCCP)', data: 'Approver'
                        },
                        {
                            title: 'PIC Sourcing', data: 'PICSourcing'
                        },
                        {
                            title: 'Jenis Material', data: 'JenisMM'
                        },
                        {
                            title: 'MM Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbMMRequestDeletionNonTrading tbody').on('click', '#btnSLA', function () {
                    let Data = $('#tbMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    var SLAModal = document.getElementById('SLAModal');
                    SLAModal.style.display = 'block';
                    $("#txtReqNumber").val(RN);
                    SLACreate(RN);
                    SLADeletionView(RN)
                    console.log(RN);

                });
                $('#tbMMRequestDeletionNonTrading tbody').on('click', '#btnReq', function () {
                    let Data = $('#tbMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    if (Data.JenisMM === "Trading") {
                        open("/EMM/MMRequestDeletionViewTrading?&RequestNumber=" + RN, "_self");

                    }
                    else {
                        open("/EMM/MMRequestDeletionViewNonTrading?&RequestNumber=" + RN, "_self");

                    }
                });
                $('#tbMMRequestDeletionNonTrading tbody').on('click', '#btnView', function () {
                    let Data = $('#tbMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    var ViewModal = document.getElementById('ViewModal');
                    ViewModal.style.display = 'block';
                    GetWorkflowLog(RN);

                })
                $('#tbMMRequestDeletionNonTrading tbody').on('click', '#btnEdit', function () {
                    let Data = $('#tbMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    MMValidation(Data.RequestNumber, Data.JenisMM)                 
                });
                $('#tbMMRequestDeletionNonTrading tbody').on('click', '#btnRemove', function () {
                    let Data = $('#tbMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    ValidatioNDeletion(Data.RequestNumber);      
                });

                //inactive
                $('#tbMMRequestOnlyDeletionNonTrading').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListMMHeaderViewOnlyDeletion,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnSLAOnlyDeletion" title="View SLA"  class="btn btn-primary detail">' +
                                    '<i class="fa fa-calendar"></i></button> <button type="button" id="btnViewOnlyDeletion" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button> '+
                                   '<button title="Un-Deletion Request" type="button" id="btnRemoveOnlyDeletion"  class="btn btn-danger detail">' +
                                    '<i class="fa fa-check"></i></button>';
                            }
                        },

                        {
                            "bSortable": true, title: 'Request Number', data: 'RequestNumber',
                            render: function (data, type, row) {
                                return '<button type="button" title="View Detail MM Request" id="btnReqOnlyDeletion" class="btn btn-link">' + data + '</button>'
                            }
                        },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },

                        {
                            title: 'Approver (CEG|SCCP|Buyer SCCP)', data: 'Approver'
                        },
                        {
                            title: 'PIC Sourcing', data: 'PICSourcing'
                        },
                        {
                            title: 'Jenis Material', data: 'JenisMM'
                        },
                        {
                            title: 'MM Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },

                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbMMRequestOnlyDeletionNonTrading tbody').on('click', '#btnSLAOnlyDeletion', function () {
                    let Data = $('#tbMMRequestOnlyDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    var SLAModal = document.getElementById('SLAModal');
                    SLAModal.style.display = 'block';
                    $("#txtReqNumber").val(RN);
                    SLACreate(RN);
                    SLADeletionView(RN)
                    console.log(RN);

                });           
                $('#tbMMRequestOnlyDeletionNonTrading tbody').on('click', '#btnViewOnlyDeletion', function () {
                    let Data = $('#tbMMRequestOnlyDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    var ViewModal = document.getElementById('ViewModal');
                    ViewModal.style.display = 'block';
                    GetWorkflowLog(RN);

                })
                $('#tbMMRequestOnlyDeletionNonTrading tbody').on('click', '#btnRemoveOnlyDeletion', function () {
                    let Data = $('#tbMMRequestOnlyDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    ValidatioNDeletion(Data.RequestNumber);
                });
                $('#tbMMRequestOnlyDeletionNonTrading tbody').on('click', '#btnReqOnlyDeletion', function () {
                    let Data = $('#tbMMRequestOnlyDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    open("/EMM/MMRequestDeletionViewNonTrading?&RequestNumber=" + RN, "_self");
                });

                //deletion
                 $('#tbDeletionMMRequestDeletionNonTrading').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListMMHeaderViewDeletion,
                    columns: [

                        {
                            title:'Action',
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnSLADeletion" title="View SLA"  class="btn btn-primary detail">' +
                                    '<i class="fa fa-calendar"></i></button> <button type="button" id="btnViewDeletion" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button> ';
                            }
                        },

                        {
                            "bSortable": true, title: 'Request Number', data: 'RequestNumber',
                            render: function (data, type, row) {
                                return '<button type="button" title="View Detail MM Request" id="btnReqDeletion" class="btn btn-link">' + data + '</button>'
                            }
                        },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },

                        
                        {
                            title: 'Approver', data: 'DeletionApprover'
                        },
                        {
                            title: 'Jenis Material', data: 'JenisMM'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'PurposeDeletion'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbDeletionMMRequestDeletionNonTrading tbody').on('click', '#btnSLADeletion', function () {
                    let Data = $('#tbDeletionMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    var SLAModal = document.getElementById('SLAModal');
                    SLAModal.style.display = 'block';
                    $("#txtReqNumber").val(RN);
                    SLACreate(RN);
                    SLADeletionView(RN)
                    console.log(RN);

                });
            
                $('#tbDeletionMMRequestDeletionNonTrading tbody').on('click', '#btnViewDeletion', function () {
                    let Data = $('#tbDeletionMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    var ViewModal = document.getElementById('ViewModal');
                    ViewModal.style.display = 'block';
                    GetWorkflowLog(RN);

                });
                $('#tbDeletionMMRequestDeletionNonTrading tbody').on('click', '#btnReqDeletion', function () {
                    let Data = $('#tbDeletionMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    open("/EMM/MMRequestDeletionViewNonTrading?&RequestNumber=" + RN, "_self");
                });

                //modify
                 $('#tbModifyMMRequestDeletionNonTrading').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    searching: true,
                    data: data.Data.ListMMHeaderViewModify,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" id="btnSLAModify" title="View SLA"  class="btn btn-primary detail">' +
                                    '<i class="fa fa-calendar"></i></button> <button type="button" id="btnViewModify" title="View History Approval"  class="btn btn-success detail">' +
                                    '<i class="fa fa-eye"></i></button> ';
      
                            }
                        },

                        {
                            "bSortable": true, title: 'Request Number', data: 'RequestNumber',
                            render: function (data, type, row) {
                                return '<button type="button" title="View Detail MM Request" id="btnReqModify" class="btn btn-link">' + data + '</button>'
                            }
                        },
                        {
                            title: 'Requestor Name', data: 'RequestorName'

                        },
                        {
                            title: 'Request Date', data: 'RequestDate'
                        },
                        {
                            title: 'Jenis Material', data: 'JenisMM'
                        },
                        {
                            title: 'Approver', data: 'ModifyApprover'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                       
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'PurposeModify'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbModifyMMRequestDeletionNonTrading tbody').on('click', '#btnSLAModify', function () {
                    let Data = $('#tbModifyMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    var SLAModal = document.getElementById('SLAModal');
                    SLAModal.style.display = 'block';
                    $("#txtReqNumber").val(RN);
                    SLACreate(RN);
                    SLADeletionView(RN)
                    console.log(RN);

                });
                $('#tbModifyMMRequestDeletionNonTrading tbody').on('click', '#btnViewModify', function () {
                    let Data = $('#tbModifyMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    var ViewModal = document.getElementById('ViewModal');
                    ViewModal.style.display = 'block';
                    GetWorkflowLog(RN);

                });
                $('#tbModifyMMRequestDeletionNonTrading tbody').on('click', '#btnReqModify', function () {
                    let Data = $('#tbModifyMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let RD = Data.RequestDate;
                    if (Data.JenisMM === "Trading") {
                        open("/EMM/MMRequestViewModifyTrading?&RequestNumber=" + RN, "_self");

                    }
                    else {
                        open("/EMM/MMRequestViewModifyNonTrading?&RequestNumber=" + RN, "_self");

                    }                });
                $('#tbModifyMMRequestDeletionNonTrading tbody').on('click', '#btnRemoveModify', function () {
                    let Data = $('#tbModifyMMRequestDeletionNonTrading').DataTable().row($(this).parents('tr')).data();
                    ValidatioNDeletion(Data.RequestNumber);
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

function GetWorkflowLogSAP(Id) {
    openTab('tabx3');
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetWorkflowLog?&RequestNumber=' + Id,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                 $('#tbMMAvailabilityLog').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: false,
                    data: data.Data.ListViewWorkflowLog,
                    columns: [

                        //{
                        //  title:'WorkflowLogID',  data: 'WorkflowLogID'

                        //},
                        {
                            title: 'Request Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Status Workflow', data: 'StatusWorkflow'

                        },
                        {
                            title: 'Reason', data: 'Reason'

                        },
                        {
                            title: 'Action Dated', data: 'ModifiedDated'

                        },
                        {
                            title: 'PIC', data: 'Actor'

                        }
                    ]
                });
            }
            else {
                alert("Service Error " + data.Data.Message);

            }



        },
        error: function (data) {

        }
    });
}



function ValidatioNDeletionSAP(Id, SAPMMNumber, Descriptions, Plant, UOM, Prefix) {
    openTab('tabx2');
    if (Prefix === "ACTIVE") {
        $("#lbTypeSAP").text("Blocked Request");
    }
    else {
        $("#lbTypeSAP").text("UnBlocked Request");
    }
    $("#lbROWID").text(Id);
    $("#lbSAPMMNumber").text(SAPMMNumber);
    $("#lbSAPDescription").text(Descriptions);
    $("#lbPlantSAP").text(Plant);
    $("#lbUOMSAP").text(UOM);

}

function openTab(tabName) {
    var i;
    var tabs = document.getElementsByClassName("tab-content");
    for (i = 0; i < tabs.length; i++) {
        tabs[i].style.display = "none";
    }
    var activeTabs = document.getElementsByClassName("tab");
    for (i = 0; i < activeTabs.length; i++) {
        activeTabs[i].classList.remove("active");
    }

    document.getElementById(tabName).style.display = "block";

    event.currentTarget.classList.add("active");
  
}

function SLACreate(RequestNumber) {
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/SLACreate?&RequestNumber=' + RequestNumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Error === true) {
                alert(data.Data.Message);
            }
            else {
                $("#txtReqDatedCreate").val(data.Data.SLACreate.ReqDated);
                $("#txtLastApprovedCreate").val(data.Data.SLACreate.LastDated);
                $("#txtProgressCreate").val(data.Data.SLACreate.Progress);
            }

        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000)
        }
    });
}


function ValidatioNDeletion(requestnumber)
{
    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/ValidationDeletion?&RequestNumber=' + requestnumber,
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {
            if (data.Error === true) {
                alert(data.Data.Message);
            }
            else {
                var Deletionmodal = document.getElementById('DeletionModal');
                Deletionmodal.style.display = 'block';
                GetMMDeletionDetailForView(requestnumber);
            }

        },
        error: function (data) {

        },
        complete: function () {
            setTimeout(function () {
                $.LoadingOverlay("hide");
            }, 1000)
        }
    });
}


function CheckAuth(EmployeeId, EmployeeName, Email, WorkflowRole, IsRequestor) {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/CheckAuth',
        data: null,
      
        success: function (data) {
            if (data.Error === true) {
                alert(data.Message);
            }
            else {
                let ViewModal = document.getElementById('ViewModal');
                ViewModal.style.display = 'block';
                $("#txtEmployeeID").val(EmployeeId);
                $("#txtEmployeeName").val(EmployeeName);
                $("#txtEmail").val(Email);
                $("#txtWorkflowRole").val(WorkflowRole);
                $("#txtRequestor").val(IsRequestor);
            }

        },
        error: function (data) {

        }
    });
}


function UpdateMMWFRole() {


   

    let EmployeeID = $("#txtEmployeeID").val();
    let WorkflowRole = $("#txtWorkflowRole").val();
    let Requestor = $("#txtRequestor").val();

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/UpdateMMWFRole?&EmployeeID=' + EmployeeID + '&WorkflowRole=' + WorkflowRole + '&Requestor=' + Requestor,
        data: null,

        success: function (data) {
            if (data.Error === true) {
                alert(data.Message);
            }
            else {
                alert(data.Message);
                location.reload();
            }

        },
        error: function (data) {

        }
    });
}


function LoadMMWorkflowConfig() {

    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetMMWorkflowConfig',
        data: null,
        beforeSend: function () {
            $.LoadingOverlay("show");
        },
        success: function (data) {

            if (data.Data.Error == false) {
                let x = $('#tbMMWorkflowConfig').DataTable({
                    "bDestroy": true,
                    "bFilter": false,
                    paging: true,
                    bAutoWidth: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: true,
                    data: data.Data.ListMMWorkflowConfigView,
                    columns: [

                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button title="Edit MM Request" type="button" id="btnEdit"  class="btn btn-warning detail">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        {
                            "bSortable": true, title: 'Employee ID', data: 'EmployeeID'
                           
                        },
                        {
                            title: 'Employee Name', data: 'EmployeeName'

                        },
                        {
                            title: 'Email', data: 'Email'
                        },
                        {
                            title: 'Workflow Role', data: 'WorkflowRole'
                        },
                      
                        {
                            title: 'IsRequestor', data: 'IsRequestor'
                        }                     
                      

                    ]

                });
             
   

                $('#tbMMWorkflowConfig tbody').on('click', '#btnEdit', function () {
                    // Get the DataTable API


                    let Data = x.row($(this).parents('tr')).data();
                    CheckAuth(Data.EmployeeID, Data.EmployeeName, Data.Email, Data.WorkflowRole, Data.IsRequestor);
                 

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
function GetWorkflowLog(RequestNumber) {


    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetWorkflowLog?&RequestNumber=' + RequestNumber,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                let x = $('#tbWorkflowLog').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: false,
                    data: data.Data.ListViewWorkflowLog,
                    columns: [

                        //{
                        //  title:'WorkflowLogID',  data: 'WorkflowLogID'
                           
                        //},
                        {
                            title: 'Request Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Status Workflow', data: 'StatusWorkflow'

                        },
                        {
                            title: 'Reason', data: 'Reason'

                        },
                        {
                            title: 'Action Dated', data: 'ModifiedDated'

                        },
                        {
                            title: 'PIC', data: 'Actor'

                        }
                    ]
                });
            }
            else {
                alert("Service Error " + data.Data.Message);

            }



        },
        error: function (data) {

        }
    });
}

function GetWorkflowLogSAP(RequestNumber,Plant) {


    $.ajax({
        async: false,
        type: "GET",
        url: '/EMM/GetWorkflowLogSAP?&RequestNumber=' + RequestNumber + '&Plant=' + Plant,
        data: null,

        success: function (data) {
            if (data.Data.Error == false) {
                let x = $('#tbWorkflowLog').DataTable({
                    "bDestroy": true,
                    "bAutoWidth": true,
                    "bFilter": false,
                    paging: false,
                    // scrollCollapse: true,
                    //scrollY: '500em',
                    //ordering: true,
                    searching: false,
                    data: data.Data.ListViewWorkflowLog,
                    columns: [

                        //{
                        //  title:'WorkflowLogID',  data: 'WorkflowLogID'

                        //},
                        {
                            title: 'Request Number', data: 'RequestNumber'

                        },
                        {
                            title: 'Status Workflow', data: 'StatusWorkflow'

                        },
                        {
                            title: 'Reason', data: 'Reason'

                        },
                        {
                            title: 'Action Dated', data: 'ModifiedDated'

                        },
                        {
                            title: 'PIC', data: 'Actor'

                        }
                    ]
                });
            }
            else {
                alert("Service Error " + data.Data.Message);

            }



        },
        error: function (data) {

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


function SAPSubmitModify(RequestNumber,Plant) {
    let ValuationClass = $("#txtValuation").val();
    let UOM = $("#txtUOM").val();
    let ModifyReason = $("#txtReason").val();
    let MaterialGroup = $("#txtMaterialGroup").val();
    let Descriptions = $("#txtMaterialDescription").val();
    let BWKEY = Plant;
    let MATNR = RequestNumber;

   
        let ObjectData =
        {
            MATNR: MATNR,
            Plant: BWKEY,
            ModifyReason: ModifyReason,
            ValuationClass: ValuationClass,
            UOM: UOM,
            MaterialGroup: MaterialGroup,
            MaterialDescription: Descriptions
        };
        $.ajax({
            async: false,
            type: "POST",
            url: '/EMM/SAPSubmtiModify',
            data: JSON.stringify(ObjectData),
            accepts: "application/json",
            contentType: "application/json",
            success: function (data) {

                if (data.Data.Error == false) {
                    alert("Modify Request Have Been Submited");
                    open("/EMM/MMCompletedList", "_self");
                }
                else {
                    alert("Service Error " + data.Data.Message);
                }

            },
            error: function (data) {

            }
        });

    
}


function Disposisi() {
    let RequestNumber = $("#txtReqNumber").val();
    let EmailDispo = $("#dpDisposisi").val();
    let Reason = $("#txtReason").val();
    if (Reason == "" || Reason == null) {
        alert("You Must Enter The Reason For Changing PIC");
    }
    if (EmailDispo == "0" || EmailDispo == 0)
    {
        alert("You Must Select a PIC From The List");

    }
    else { 
        let ObjectData =
        {
            RequestNumber: RequestNumber,
            EmailDispo: EmailDispo,
            Reason:Reason
        };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/Disposisi',
        data: JSON.stringify(ObjectData),
        accepts: "application/json",
        contentType: "application/json",
        success: function (data) {

            if (data.Data.Error == false) {
                alert("You Are No Longer Authorized To View The Request");
                open("/EMM/MMApprovalRequestView", "_self");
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
    let MMExtraDesc = $("#txtAdditionalDesc").val();


    let Purpose = $("#txtPurpose").val();

    let MaterialDescription = $("#txtMaterialDescription").val();
    let ValuationClass = $("#txtValuationClass").val();
    let IndustrySector = $("#txtIndustrySector").val();
    let MaterialType = $("#txtMM").val();
    let UOM = $("#txtUOM").val();
    let Reason = $("#txtReason").val();
    let DataObject =
    {
        AdditionalMMDesc: MMExtraDesc,
        EmailSourcing: EmailSourcing,
        RequestNumber: ReqNumber,
        Reason: Reason,
        RequestorDate: ReqDate,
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
                open("/EMM/MMApprovalRequestView", "_self");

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

            if (data.Error === false) {

                //new create
                $('#tbApprovalRequestNonTrading').DataTable({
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
                            title:'Action',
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
                            title: 'Tipe MM Request', data: 'JenisMM'
                        },
                        {
                            title: 'Approval Status', data: 'StatusWorkflowDesc'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'Purpose'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbApprovalRequestNonTrading tbody').on('click', '#btnView', function () {
                    // Get the DataTable API
                    let Data = $('#tbApprovalRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    if (Data.JenisMM === "Trading") {
                        open("/EMM/MMApprovalViewsTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }
                    else {
                        open("/EMM/MMApprovalViewNonTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }

                    //GetMMDetailView(RN, RD);

                });

                //deletion request
                 $('#tbDeletionApprovalRequestNonTrading').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMHeaderViewDeletion,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewDeletion" class="btn btn-warning">' +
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
                            title: 'Jenis Material', data: 'JenisMM'
                        },
                        {
                            title: 'Approval Status', data: 'StatusWorkflowDesc'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'PurposeDeletion'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbDeletionApprovalRequestNonTrading tbody').on('click', '#btnViewDeletion', function () {
                    // Get the DataTable API
                    let Data = $('#tbDeletionApprovalRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    if (Data.JenisMM === "Trading") {
                        open("/EMM/MMApprovalViewsTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }
                    else {
                        open("/EMM/MMApprovalViewNonTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }

                    //GetMMDetailView(RN, RD);

                });

                //undeletion request
                $('#tbUnDeletionApprovalRequestNonTrading').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMHeaderViewUnDeletion,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewUnDeletion" class="btn btn-warning">' +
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
                            title: 'Jenis Material', data: 'JenisMM'
                        },
                        {
                            title: 'Approval Status', data: 'StatusWorkflowDesc'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'PurposeDeletion'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbUnDeletionApprovalRequestNonTrading tbody').on('click', '#btnViewUnDeletion', function () {
                    // Get the DataTable API
                    let Data = $('#tbUnDeletionApprovalRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    if (Data.JenisMM === "Trading") {
                        open("/EMM/MMApprovalViewsTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }
                    else {
                        open("/EMM/MMApprovalViewNonTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }

                    //GetMMDetailView(RN, RD);

                });

                //history approval
                 $('#tbAllApprovalRequestNonTrading').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMHAll,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewAll" class="btn btn-warning">' +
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
                            title: 'Tipe MM Request', data: 'JenisMM'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                        {
                            title: 'Purpose', data: 'Purpose'
                        },
                        {
                            title: 'Purpose Deletion', data: 'PurposeDeletion'
                        },
                        {
                            title: 'Purpose Modify', data: 'PurposeModify'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbAllApprovalRequestNonTrading tbody').on('click', '#btnViewAll', function () {
                    // Get the DataTable API
                    let Data = $('#tbAllApprovalRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    if (Data.JenisMM === "Non Trading") {
                        open("/EMM/MMHistoryApprovalViewNonTrading?&RequestNumber=" + RN, "_self");

                    }
                    else {
                        open("/EMM/MMHistoryApprovalViewTrading?&RequestNumber=" + RN, "_self");

                    }

                    //GetMMDetailView(RN, RD);

                });

                //deletion non request
                 $('#tbDeletionApprovalNonRequestNonTrading').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.MMDeletionNonRequestDTO,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewAllB" class="btn btn-warning">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'MARCId' },
                        {
                            title: 'Requestor Name', data: 'RequestedBy'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'Descriptions', data: 'Descriptions'
                        },
                        {
                            title: 'Plant', data: 'Plant'
                        },
                        {
                            title: 'Purpose', data: 'ReasonForDeletion'
                        },
                        {
                            title: 'SAP MM Number', data: 'RequestNumber'
                        }

                    ]

                });
                $('#tbDeletionApprovalNonRequestNonTrading tbody').on('click', '#btnViewAllB', function () {
                    // Get the DataTable API
                    let Data = $('#tbDeletionApprovalNonRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let BWKEY = Data.Plant;
                    let Indexs = Data.MARCId;
                    let Type = "Deletion Request";
                    open("/EMM/MMApprovalViewNonTradingSAP?&RequestNumber=" + RN + "&BWKEY=" + BWKEY + "&IndexNumber=" + Indexs + "&ReqType=" + Type ,"_self");
                    //GetMMDetailView(RN, RD);

                });

                //undeletion non request
                 $('#tbUnDeletionApprovalNonRequestNonTrading').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.MMUnDeletionNonRequestDTO,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewAllC" class="btn btn-warning">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'MARCId' },
                        {
                            title: 'Requestor Name', data: 'RequestedBy'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },
                        {
                            title: 'Approval Status', data: 'ApprovalStatus'
                        },
                        {
                            title: 'Descriptions', data: 'Descriptions'
                        },
                        {
                            title: 'Plant', data: 'Plant'
                        },
                        {
                            title: 'Purpose', data: 'ReasonForDeletion'
                        },
                        {
                            title: 'SAP MM Number', data: 'RequestNumber'
                        }

                    ]

                });
                $('#tbUnDeletionApprovalNonRequestNonTrading tbody').on('click', '#btnViewAllC', function () {
                    // Get the DataTable API
                    let Data = $('#tbUnDeletionApprovalNonRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;
                    let BWKEY = Data.Plant;
                    let Indexs = Data.MARCId;

                    let Type = "UnDeletion Request";
                    open("/EMM/MMApprovalViewNonTradingSAP?&RequestNumber=" + RN + "&BWKEY=" + BWKEY + "&IndexNumber=" + Indexs + "&ReqType=" + Type ,"_self");
                    //GetMMDetailView(RN, RD);

                });

                //modify request
                 $('#tbModifyApprovalRequestNonTrading').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ListMMHeaderViewModify,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewAll" class="btn btn-warning">' +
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
                            title: 'Jenis Material', data: 'JenisMM'
                        },
                        {
                            title: 'Approval Status', data: 'StatusWorkflowDesc'
                        },
                        {
                            title: 'Material Description', data: 'MaterialDescription'
                        },
                       
                        
                        {
                            title: 'Purpose', data: 'PurposeModify'
                        },
                        {
                            title: 'SAP MM Number', data: 'SAPMMNumber'
                        }

                    ]

                });
                $('#tbModifyApprovalRequestNonTrading tbody').on('click', '#btnViewAll', function () {
                    // Get the DataTable API
                    let Data = $('#tbModifyApprovalRequestNonTrading').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.RequestNumber;

                    if (Data.JenisMM === "Trading") {
                        open("/EMM/MMApprovalViewsTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }
                    else {
                        open("/EMM/MMApprovalViewNonTrading?&RequestNumber=" + RN + "&TipeMM=" + Data.JenisMM, "_self");

                    }

                    //GetMMDetailView(RN, RD);

                });

                //Extend Non request
                 $('#tbExtendRequestApproval').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.SAPExtendListDTO,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewAll" class="btn btn-warning">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'MarcID' },
                        {
                            title: 'Requestor Name', data: 'ExtendRequestor'

                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },

                        {
                            title: 'Approval Status', data: 'WorkflowStatus'
                        },
                        {
                            title: 'Material Description', data: 'Descriptions'
                        },

                        {
                            title: 'Plant', data: 'BWKEY'
                        },
                        {
                            title: 'SAP MM Number', data: 'MATNR'
                        },

                       
                        

                    ]

                });
                $('#tbExtendRequestApproval tbody').on('click', '#btnViewAll', function () {
                    // Get the DataTable API
                    let Data = $('#tbExtendRequestApproval').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.MATNR;
                    let BWKEY = Data.BWKEY;
                    let Indexs = Data.MarcID;
                    let Type = "Extend Request";

                    open("/EMM/MMApprovalViewNonTradingSAP?&RequestNumber=" + RN + "&BWKEY=" + BWKEY + "&IndexNumber=" + Indexs + "&ReqType=" + Type, "_self");
                    //GetMMDetailView(RN, RD);

                });



                //Modify Non request
                $('#tbSAPModify').DataTable({
                    "bDestroy": true,
                    bAutoWidth: false,
                    "bFilter": false,
                    paging: true,
                    scrollCollapse: true,
                    scrollY: '500em',
                    ordering: true,
                    searching: true,
                    data: data.Data.ViewSAPModify,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row) {
                                return '<button type="button" title="View Approval" id="btnViewAll" class="btn btn-warning">' +
                                    '<i class="fa fa-pencil"></i></button > ';
                            }
                        },

                        { "bSortable": true, title: 'Request Number', data: 'MarcId' },
                        {
                            title: 'SAP MM Number', data: 'MATNR'

                        },
                        {
                            title: 'Material Descriptions', data: 'MaterialDescription'
                        },
                        {
                            title: 'Material Group', data: 'MaterialGroup'
                        },
                        {
                            title: 'Request Date', data: 'RequestedDated'
                        },
                        {
                            title: 'Requested By', data: 'ModifyRequestor'
                        },
                        {
                            title: 'Purpose', data: 'ModifyReason'
                        },
                        {
                            title: 'ValuationClass', data: 'ValuationClass'
                        },
                        {
                            title: 'Plant Code', data: 'BWKEY'
                        },
                        {
                            title: 'UOM', data: 'UOM'
                        },
                        {
                            title: 'Workflow Status', data: 'WorkflowStatus'
                        },



                    ]

                });
                $('#tbSAPModify tbody').on('click', '#btnViewAll', function () {
                    // Get the DataTable API
                    let Data = $('#tbSAPModify').DataTable().row($(this).parents('tr')).data();
                    let RN = Data.MATNR;
                    let BWKEY = Data.BWKEY;
                    let Type = "Modify Request";
                 
                    open("/EMM/MMApprovalViewNonTradingSAP?&RequestNumber=" + RN + "&BWKEY=" + BWKEY + "&IndexNumber=" + BWKEY + "&ReqType=" + Type, "_self");
                
                    //GetMMDetailView(RN, RD);

                });

            }
            else {
                alert("Service Error " + data.Message);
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

                  
                    open("/EMM/MMApprovalViewTrading?&RequestNumber=" + RN , "_self");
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

function ExportToExcelDataTableMMReport() {
    let StartDated = $("#txtParamStartDated").val();
    let EndDated = $("#txtParamEndDated").val();
    let StatusWorkflow = $("#dpWorkflow").val();
    let MMStatus = $("#dpMMStatus").val();
    let MaterialDescription = $("#txtSearchMaterialDescription").val();
    let Purchasing = $("#dpPurchasing").val();
    let UOM = $("#dpUOM").val();
    let Valuation = $("#dpValuation").val();
    let MaterialGroup = $("#dpMaterial").val();
    let Plant = $("#dpPlant").val();
    let MMCategory = $("#dpMaterialCategory").val();

    let DataObject =
    {
        CodeWorkflowStatus: StatusWorkflow,
        StartDate: StartDated,
        PlantCode: Plant,
        MaterialCategory: MMCategory,
        EndDate: EndDated,
        StatusWorkflow: StatusWorkflow,
        MMStatus: "",
        Purchasing: Purchasing,
        MaterialDescription: MaterialDescription,
        Valuation: Valuation,
        UOM: UOM,
        MaterialGroup: MaterialGroup

    };
    $.ajax({
        async: false,
        type: "POST",
        url: '/EMM/GetMMRequestsForReport',
        accepts: "application/json",
        contentType: "application/json",
        data: JSON.stringify(DataObject),
        success: function (data) {
            if (data.Data.Error === false) {

                $('#tbMMRequestForExcel').DataTable({
                    "bDestroy": true,
                    "bDestroy": true,
                    "bAutoWidth": false,
                    "bFilter": false,
                    paging: false,
                    bAutoWidth: false,
                    searching: false,
                    data: data.Data.ListMMSPReport,
                    columns: [

                        {
                            title: 'E-MM REQUEST #', data: 'RequestNumber',

                        },
                        {
                            title: 'CREATED BY', data: 'RequestorName',

                        },
                        {
                            title: 'E-MM CREATED ON', data: 'RequestDate',

                        },
                        {
                            title: 'E-MM STATUS', data: 'ApprovalStatus',

                        },
                        {
                            title: 'PURCHASING GROUP',
                            data: 'PurchasingGroup',
                            render: function (data, type, row) {
                                let PurchasingGroup = '';
                                if (data != null) {
                                    PurchasingGroup = data;
                                }
                                return PurchasingGroup;
                            }

                        },
                        {
                            title: 'AREA', data: 'PlantCode',
                            render: function (data, type, row) {
                                let PlantCode = '';
                                if (data != null) {
                                    PlantCode = data;
                                }
                                return PlantCode;
                            }

                        },
                        {
                            title: 'DEPT/BRANCH', data: 'Dept'
                        },
                        {
                            title: 'MATERIAL GROUP', data: 'MaterialGroup',
                            render: function (data, type, row) {
                                return data + '-' + row.MaterialGroupDescription
                            }

                        },
                        {
                            title: 'Material  DESCRIPTION', data: 'MaterialDescription',

                        },
                        {
                            title: 'UOM', data: 'UOM',
                        },
                        {
                            title: 'VALUATION CLASS NO & DESCRIPTION', data: 'ValuationClass',

                        },
                        {
                            title: 'GL NO & DESCRIPTION', data: 'GL',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data + "-" + row.GLDesc;
                                }
                            }

                        },
                        {
                            title: 'E-MM FINAL APPROVAL DATE', data: 'SAPStatus',
                            render: function (data, type, row) {
                                return "-"
                            }

                        },
                        {
                            title: 'SAP STATUS', data: 'SAPStatus',

                        },
                        {
                            title: 'SAP MM#', data: 'MMNumber',
                            render: function (data, type, row) {
                                if (data == null) {
                                    return ""
                                } else {
                                    return data;
                                }
                            }
                        },
                        {
                            name: 'CEG', data: 'CEG'
                        },
                        {
                            name: 'DateCEG', data: 'DateCEG', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeCEG', data: 'LeadTimeCEG',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'SourcingLead', data: 'SourcingLead'
                        },
                        {
                            name: 'DateSL', data: 'DateSL', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSL', data: 'LeadTimeSL',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Sourcing', data: 'Sourcing'
                        },
                        {
                            name: 'DateSourcing', data: 'DateSourcing', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeSourcing', data: 'LeadTimeSourcing',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },
                        {
                            name: 'Buyer', data: 'Buyer'
                        },
                        {
                            name: 'DateBuyer', data: 'DateBuyer', render: function (data, type, row, meta) {
                                return convertToDate(data);
                            }
                        },
                        {
                            name: 'LeadTimeBuyer', data: 'LeadTimeBuyer',
                            render: function (data, type, row, meta) {
                                return minutesToDays(data, 1);
                            }
                        },

                    ],

                });

                exportToExcel();

            }
            else {
                alert(data.Message);
            }
        },
        error: function (data) {

        }
    });
}

function exportToExcel() {
    var table = document.getElementById('tbMMRequestForExcel');

    var wb = XLSX.utils.table_to_book(table);
    $('#tbMMRequestForExcel tbody').empty();
    var ws = wb.Sheets[wb.SheetNames[0]];

    var wscols = [
        { wch: 14 },
        { wch: 12 },
        { wch: 16 },
        { wch: 66 },
        { wch: 15 },
        { wch: 35 },
        { wch: 14 },
        { wch: 25 },
        { wch: 40 },
        { wch: 35 },
        { wch: 24 },
        { wch: 25 },
        { wch: 24 },
        { wch: 13 },
        { wch: 28 },
    ];
    ws['!cols'] = wscols;

    var wbout = XLSX.write(wb, { bookType: 'xlsx', type: 'binary' });

    function s2ab(s) {
        var buf = new ArrayBuffer(s.length);
        var view = new Uint8Array(buf);
        for (var i = 0; i < s.length; i++) view[i] = s.charCodeAt(i) & 0xFF;
        return buf;
    }

    const d = Date.now();
    saveAs(new Blob([s2ab(wbout)], { type: "application/octet-stream" }), 'MMReportDownload' + d + '.xlsx');
}

function convertToDate(input) {
    if (!input) return "";
    let match = input.match(/\d+/);
    if (match) {
        let timestamp = parseInt(match[0]);
        let date = new Date(timestamp);
        return date.getFullYear() + '-' + (date.getMonth() + 1).toString().padStart(2, '0') + '-' + date.getDate().toString().padStart(2, '0');
    }
    return input;
}

function minutesToDays(min, ep) {
    let totalMinutes = min * ep,
        cd = 24 * 60,
        ch = 60,
        day = Math.floor(totalMinutes / cd),
        hour = Math.floor((totalMinutes - day * cd) / ch),
        minute = Math.round(totalMinutes - day * cd - hour * ch),
        pad = n => { return n < 10 ? '0' + n : n; };
    if (minute === 60) {
        hour++;
        minute = 0;
    }
    if (hour === 24) {
        day++;
        hour = 0;
    }
    return [(day > 0 ? `${day}` + (day > 1 ? ` days` : ` day`) : ""), (hour > 0 ? `${pad(hour)}` + (hour > 1 ? ` hours` : ` hour`) : ''), `${pad(minute)}` + (minute > 1 ? ` minutes` : ` minute`)].join(" ");
}