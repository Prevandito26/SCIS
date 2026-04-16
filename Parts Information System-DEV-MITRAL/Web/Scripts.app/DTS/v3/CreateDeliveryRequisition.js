$formCustomerRequest = $("#formCustomerRequest");
$tableDeliveryRequisitionUnit = $("table.tableDeliveryRequisitionUnit");
$overviewTableMachine = $("#overviewTableDeliveryRequisitionUnit");
let fileSupportingDocumentSummary;
let fileSupportingDocument
let fileSuratKuasaSummary
let fileDataArmadaSummary
let fileInsuranceSummary
let fileSuratKuasa
let fileDataArmada
let fileSupportingDocumentApproval
let isWithErrorAddFile = false;
let isWithErrorAddFileSuratKuasa = false;
let isWithErrorAddFileDataArmada = false;
let isWithErrorAddFileInsurance = false;
let isWithErrorAddFileSupportingDocumentApproval = false;
let submitApprovalType
let dsrSection = false;
let dsrSectionRequired = false;
let isDemobilization = true;
let isShowButtonSummary = false;
let isRevise = false;
let detailsReal= [];

let submitStepForm = '';

const FORM_TYPE = {
    VIEW: "V",
    UPDATE: "U",
    NEW: "I",
    APPROVAL_APPROVE: "AA",
    APPROVAL_SUBMIT: "AS",
    APPROVAL_VIEW: "AV",
}
const referenceEvent = {
    formType: null,
    dataRef: null,
    header: null,
    selectedMachine: [],
    transportationService: [],
    supportingOfDelivery: null,
    transportationObligation: null,
    fileSuratKuasa: null,
    fileDataArmada: null,
    fileInsurance: null,
    detailUnit: {},
    modaTransport: null,
    refType: "SO",
    mailCkb: [
        {name: "SendEmailToCkbSurabaya", value: false},
        {name: "SendEmailToCkbMakassar", value: false},
        {name: "SendEmailToCkbCakungStandartKit", value: false},
        {name: "SendEmailToCkbBalikpapan", value: false},
        {name: "SendEmailToCkbBanjarmasin", value: false},
        {name: "SendEmailToCkbPontianak", value: false},
        {name: "SendEmailToCkbSumatera", value: false},
    ],
    mailWarehouse: [
        {name: "SendEmailToCakung", value: false},
        {name: "SendEmailToBalikPapan", value: false},
        {name: "SendEmailToMakasar", value: false},
        {name: "SendEmailToSurabaya", value: false},
        {name: "SendEmailToBanjarMasin", value: false},
        {name: "SendEmailToSumatera", value: false},
    ],
    fieldRevised: [
        { name: "FieldOrigin", value: false },
        { name: "FieldDestination", value: false },
        { name: "FieldSubDistrict", value: false },
        { name: "FieldDistrict", value: false },
        { name: "FieldProvince", value: false },
        { name: "FieldDdp", value: false },
        { name: "FieldShipmmentRoute", value: false },
        { name: "FieldAttachment", value: false },
        { name: "FieldAttachment", value: false },
        { name: "FieldTransportationObligation", value: false },
    ],
    files: [],
    cva: null
}
const FORM_STEP = {
    CustomerRequest: "CustomerRequest",
    MaterialInfo: "MaterialInfo",
    DeliveryTerm: "DeliveryTerm",
    SupportingDocument: "SupportingDocument",
    Summary: "Summary",
}
const tabs = [
    {type: "SO", label: "SO/RO Number"},
    {type: "STR", label: "STR Number"},
    {type: "DI", label: "STR to Site Number"},
    {type: "PO", label: "PO Number"}
];
const FORM_STEP_COUNTER = {
    ["CustomerRequest"]: 1,
    ["MaterialInfo"]: 2,
    ["DeliveryTerm"]: 3,
    ["SupportingDocument"]: 4,
    ["Summary"]: 5,
}
const MATERIAL_INFO_TABLE = {
    MACHINE: [
        {
            data: 'Model',
            className: 'p-2 text-wrap break-words',
            width: '10%',
        },
        {
            data: 'SerialNumber',
            className: 'p-2',
            width: '5%',
        },
        {
            data: 'Ddp',
            className: 'p-2'
        },
        {
            data: 'ShipmentRoute',
            className: 'p-2'
        }
    ]
}

const TRANSPORTATION_OBLIGATION_TYPE = {
    CUSTOMER: "Customer",
    PTTU: "PTTU"
}

const SUPPORTING_OF_DELIVERY_TYPE = {
    UNLOADING_BY_CUSTOMER: "UNLOADING BY CUSTOMER",
    UNLOADING_BY_PTTU: "UNLOADING BY PTTU",
    UNLOADING_BY_VENDOR: "UNLOADING BY VENDOR",
}

const TRANSPORTATION_SERVICE_TYPE = {
    ON_TRUCK: "FOT ( ON TRUCK EXCLUDE UNLOADING )",
    ON_BOARD: "FOB ( ON BOARD INCLUDE LOADING & UNLOADING )",
    ON_GROUND: "ON GROUND ( INCLUDE UNLOADING )",
    ONTO_PONDATION: "ON PONDATION ( INCLUDE LOADING & UNLOADING )",
    ONTO_CONTAINER: "ONTO CONTAINER ( INCLUDE LOADING & UNLOADING )",
}

const MODE_TRANSPORT_TYPE = {
    SEA: "SEA",
    LAND: "LAND",
    AIR: "AIR",
    FERRY: "FERRY",
    DRIVE: "DRIVE"
}

const MATERIAL_TYPE = {
    ["MACHINE"]: "MAC",
    ["ENGINE"]: "ENG",
    ["FORKLIFT"]: "FLT",
    ["RENTAL"]: "RUE",
    ["NON CAT"]: "NC",
    ["ATTACHMENT CAT"]: "AC",
    ["ATTACHMENT NON CAT"]: "ANC",
    ["UE-ASSET"]: "UEA",
    ["UE-STOCK"]: "UES",
}

let supportingDocumentFiles = [];
let suratKuasaDocumentFiles = [];
let dataArmadaDocumentFiles = [];

let fieldRevise = [];

const isObjectEmpty = (objectName) => {
    return (
        objectName &&
        Object.keys(objectName).length === 0 &&
        objectName.constructor === Object
    );
};

const validateEmail = (email) => {
    return email?.match(
        /^(([^<>()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/
    );
};

const POSTService = function () {
    const RetrieveData = ({type, url, data, ...props}) => {
        return $.ajax({
            type,
            url,
            data,
            ...props,
            beforeSend: () => ShowLoading(),
            complete: () => HideLoading(),
            dataType: "json",
            success: (res) => res,
            error: function (jqXHR, textStatus, errorThrown) {
                sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
            }
        });
    };
    return {
        RetrieveData: ({type, url, data, ...props}) => RetrieveData({type, url, data, props})
    };
}();

function getUrlParameter() {
    let sPageURL = window.location.search.substring(1),
        sURLVariables = sPageURL.split('&'),
        sParameterName,
        i, temp = {};

    for (i = 0; i < sURLVariables.length; i++) {
        if (sURLVariables[i]) {
            sParameterName = sURLVariables[i].split('=');
            temp[sParameterName[0]] = sParameterName[1];
        }
    }

    return temp;
}

function changeTab(tab) {
    referenceEvent.refType = tab;
    tabs.forEach(function (t) {
        let tabElement = document.getElementById('tab-' + t.type);
        if (t.type === tab) {
            tabElement.classList.remove('bg-[#DBDBDB]', 'hover:bg-white');
            tabElement.classList.add('bg-primary-500', 'text-white');
            $('input[name=keyType]').val(tab);
            $('input[name=refNo]').val(null).attr("placeholder", `Input ${t.label}`);
            $("#labelType").text(t.label);
        } else {
            tabElement.classList.remove('bg-primary-500', 'text-white');
            tabElement.classList.add('bg-[#DBDBDB]', 'hover:bg-white', 'text-black');
        }
    });
}

function materialInfoTable(detail) {
    $tableDeliveryRequisitionUnit.DataTable().destroy();
    $tableDeliveryRequisitionUnit.show();
    const table = $tableDeliveryRequisitionUnit.DataTable({
        columns: [
            {
                render: DataTable.render.select(),
                orderable: false,
                className: 'p-2',
                width: '3%',
                targets: 0
            },
            ...MATERIAL_INFO_TABLE.MACHINE
        ],
        searching: false,
        paging: false,
        info: false,
        data: detail.map((d) => ({...d, Unit: referenceEvent.header.Unit})) || [],
        rowCallback: function (row, data) {
            if (referenceEvent.header.ID !== data?.HeaderID && data?.HeaderID !== 0) {
                $(row).addClass("bg-gray-700/30")
                $('input[type="checkbox"]', row).prop('disabled', 'disabled')
            }
            if (data.Checked === 1) {
                $('input[type="checkbox"]', row).prop('checked', true)
            }
        }
    });

    if (detail.length > 0) {
        referenceEvent.selectedMachine = detail.filter(x => x?.Model && x?.Checked === 1).map((x, i) => ({Number: i + 1, ...x}));
    }

    $tableDeliveryRequisitionUnit.on('change', 'input[type="checkbox"]', function () {
        const data = [];
        $tableDeliveryRequisitionUnit.find('input[type="checkbox"]:checked').each(function () {
            const row = table.row($(this).closest('tr')).data();
            data.push({...row, Checked: 1});
        });
        const newData = data.filter(x => x?.Model).map((x, i) => ({Number: i + 1, ...x}))
        referenceEvent.selectedMachine = newData;
    });

    $overviewTableMachine.DataTable().destroy();
    $overviewTableMachine.DataTable(
        {
            columns: [
                {
                    data: 'Number',
                    className: 'p-2',
                    width: '5%'
                },
                {
                    data: 'Unit',
                    className: 'p-2'
                },
                ...MATERIAL_INFO_TABLE.MACHINE
            ],
            searching: false,
            paging: false,
            info: false,
            data: referenceEvent.selectedMachine.map((a, i) => ({
                ...a,
                Number: i + 1,
                Unit: referenceEvent.header.Unit
            })),
        }
    );

    $("[aria-label='Select all rows']").hide();
}

function isNullOrUndefined(value) {
    return value === undefined || value === null;
}

const numberWithDelimeter = (val, delimeter = ".") =>
    !isNullOrUndefined(val) ? val?.toString().replace(/\B(?=(\d{3})+(?!\d))/g, delimeter) : "";

function materialInfoTableApproval(detail) {
    referenceEvent.selectedMachine = detail;

    $("#overviewTableDeliveryRequisitionUnitApproval").DataTable().destroy();
    $("#overviewTableDeliveryRequisitionUnitApproval").DataTable({
        scrollXInner: true,
        responsive: true,
        columns: [
            {
                data: 'Number',
                className: 'p-2',
                width: '5%'
            },
            {
                data: 'Unit',
                className: 'p-2',
                width: '8%'
            },
            {
                data: 'ModaTransport',
                className: 'p-2',
                width: '10%'
            },
            ...MATERIAL_INFO_TABLE.MACHINE.filter(i => !['Ddp', 'ShipmentRoute'].includes((i.data))),
            {
                data: 'VendorName',
                className: 'p-2 text-center',
                width: '10%'
            },
            {
                data: 'StandardCost',
                className: 'p-2 text-center',
                render: (_, type, row) => {
                    return row.StandardCost !== null ? numberWithDelimeter(row.StandardCost) : "";
                }
            },
            {
                data: 'FreightCost',
                className: 'p-2 text-center',
                render: (_, type, row) => {
                    return row.FreightCost !== null ? numberWithDelimeter(row.FreightCost) : "-";
                }
            },
            {
                data: 'ActualCost',
                className: 'p-2 text-center',
                render: (_, type, row) => {
                    return row.ActualCost !== null ? numberWithDelimeter(row.ActualCost) : "-";
                }
            },
            {
                data: 'VarianceCost',
                className: 'p-2 text-center',
                render: (_, type, row) => {

                    if (row.VarianceCost === null && row.PercentageVariance === null) {
                        return "";
                    } else {
                        var variance = row.VarianceCost !== null ? numberWithDelimeter(row.VarianceCost) : "-";
                        var percentage = row.PercentageVariance !== null ? numberWithDelimeter(row.PercentageVariance) : "0";

                        return variance + ' (' + percentage + '%)';
                    }
                }
            },
            {
                render: (_, type, row) => {
                    if (referenceEvent.formType === FORM_TYPE.APPROVAL_VIEW) {
                        return '<div class="flex gap-2">' +
                            '<button type="button" class="bg-green-600 hover:bg-green-800 font-bold rounded-md px-[.5rem] py-[.25rem] text-black w-20"  onclick="editModel(' + "'" + encodeURIComponent(JSON.stringify(row)) + "'" + ')">' +
                            'View <i class="fas fa-eye ml-2"></i>' +
                            '</button>' +
                            '</div>'
                    }

                    return '<div class="flex gap-2">' +
                        '<button type="button" class="bg-primary-500 hover:bg-primary-500 font-bold rounded-md px-[.5rem] py-[.25rem] text-black w-20"  onclick="editModel(' + "'" + encodeURIComponent(JSON.stringify(row)) + "'" + ')">' +
                        'Edit <i class="fas fa-pen ml-2"></i>' +
                        '</button>' +
                        '</div>'
                },
                className: 'p-2'
            },
        ],
        searching: false,
        paging: false,
        info: false,
        data: detail.map((d) => ({...d, Unit: MATERIAL_TYPE[referenceEvent.header.Unit]})),
    });
}

//function selectFieldsToRevised(name) {

//    console.log(referenceEvent.fieldRevised);

//    if (referenceEvent.fieldRevised.find(i => i.name === name).value) {
//        referenceEvent.fieldRevised = referenceEvent.fieldRevised.map(i => {

//            if (i.name === name) {
//                return {
//                    name: i.name,
//                    value: false
//                }
//            }


//        });
//        $(`span[for=${name}`)
//            .addClass("border-secondary/70")
//            .removeClass("border-primary-500")
//            .children("span:first")
//            .addClass("bg-primary-500/30")
//            .removeClass("bg-primary-500")
//            .children("i:first")
//            .addClass("hidden")
//    } else {
//        referenceEvent.fieldRevised = referenceEvent.fieldRevised.map(i => {
//            if (i.name === name) {
//                i = {
//                    name,
//                    value: true
//                }
//            }
//            return i
//        });
//        $(`span[for=${name}`)
//            .removeClass("border-secondary/70")
//            .addClass("border-primary-500")
//            .children("span:first")
//            .removeClass("bg-primary-500/30")
//            .addClass("bg-primary-500")
//            .children("i:first")
//            .removeClass("hidden")
//    }


//}

function selectFieldsToRevised(name) {
    console.log("Before:", referenceEvent.fieldRevised);

    referenceEvent.fieldRevised = referenceEvent.fieldRevised.map(i => {
        if (i.name === name) {
            return { name: i.name, value: !i.value }; 
        }
        return i;
    });

    console.log("After:", referenceEvent.fieldRevised);

    const selectedField = $(`span[for=${name}]`);

    if (referenceEvent.fieldRevised.find(i => i.name === name).value) {
        selectedField
            .removeClass("border-secondary/70")
            .addClass("border-primary-500")
            .children("span:first")
            .removeClass("bg-primary-500/30")
            .addClass("bg-primary-500")
            .children("i:first")
            .removeClass("hidden");
    } else {
        selectedField
            .addClass("border-secondary/70")
            .removeClass("border-primary-500")
            .children("span:first")
            .addClass("bg-primary-500/30")
            .removeClass("bg-primary-500")
            .children("i:first")
            .addClass("hidden");
    }
}

function selectMailCkb(name, value = null, isSetFromDetail = false) {
    if (isSetFromDetail) {
        referenceEvent.mailCkb = referenceEvent.mailCkb.map(i => {
            if (i.name === name) {
                i = {
                    name: name,
                    value: !!value
                }
            }

            if (value) {
                $(`span[for=${name}`)
                    .removeClass("border-secondary/70")
                    .addClass("border-primary-500")
                    .children("span:first")
                    .removeClass("bg-primary-500/30")
                    .addClass("bg-primary-500")
                    .children("i:first")
                    .removeClass("hidden")
            }

            return i;
        });

        return
    }

    if (referenceEvent.mailCkb.find(i => i.name === name).value) {
        referenceEvent.mailCkb = referenceEvent.mailCkb.map(i => {
            return {
                name: i.name,
                value: false
            }
        });
        $(`span[for=${name}`)
            .addClass("border-secondary/70")
            .removeClass("border-primary-500")
            .children("span:first")
            .addClass("bg-primary-500/30")
            .removeClass("bg-primary-500")
            .children("i:first")
            .addClass("hidden")
    } else {
        referenceEvent.mailCkb = referenceEvent.mailCkb.map(i => {
            if (i.name === name) {
                i = {
                    name,
                    value: true
                }
            } else {
                i = {
                    name: i.name,
                    value: false
                }
            }
            return i
        });
        $(`span[for=${name}`)
            .removeClass("border-secondary/70")
            .addClass("border-primary-500")
            .children("span:first")
            .removeClass("bg-primary-500/30")
            .addClass("bg-primary-500")
            .children("i:first")
            .removeClass("hidden")

        referenceEvent.mailCkb.forEach(e => {
            if (e.name !== name) {
                $(`span[for=${e.name}`)
                    .addClass("border-secondary/70")
                    .removeClass("border-primary-500")
                    .children("span:first")
                    .addClass("bg-primary-500/30")
                    .removeClass("bg-primary-500")
                    .children("i:first")
                    .addClass("hidden")
            }
        })
    }
}

//function selectMailWarehouse(name, value = null, isSetFromDetail) {
//    console.log(referenceEvent.mailWarehouse)
//    console.log(referenceEvent.mailCkb)

//    if (isSetFromDetail) {
//        referenceEvent.mailWarehouse = referenceEvent.mailWarehouse.map(i => {
//            if (i.name === name) {
//                i = {
//                    name: name,
//                    value: !!value
//                }
//            }

//            if (value) {
//                $(`span[for=${name}`)
//                    .removeClass("border-secondary/70")
//                    .addClass("border-primary-500")
//                    .children("span:first")
//                    .removeClass("bg-primary-500/30")
//                    .addClass("bg-primary-500")
//                    .children("i:first")
//                    .removeClass("hidden")
//            }

//            return i;
//        });


//        return
//    }

//    if (referenceEvent.mailWarehouse.find(i => i.name === name).value) {
//        referenceEvent.mailWarehouse = referenceEvent.mailWarehouse.map(i => {
//            if (i.name === name) {
//                i = {
//                    name,
//                    value: false
//                }
//            }
//            return i;
//        });
//        $(`span[for=${name}`)
//            .addClass("border-secondary/70")
//            .removeClass("border-primary-500")
//            .children("span:first")
//            .addClass("bg-primary-500/30")
//            .removeClass("bg-primary-500")
//            .children("i:first")
//            .addClass("hidden")
//    } else {
//        referenceEvent.mailWarehouse = referenceEvent.mailWarehouse.map(i => {
//            if (i.name === name) {
//                i = {
//                    name,
//                    value: true
//                }
//            }
//            return i;
//        });
//        $(`span[for=${name}`)
//            .removeClass("border-secondary/70")
//            .addClass("border-primary-500")
//            .children("span:first")
//            .removeClass("bg-primary-500/30")
//            .addClass("bg-primary-500")
//            .children("i:first")
//            .removeClass("hidden")
//    }
//}
function selectMailWarehouse(name, value = null, isSetFromDetail = false) {
    if (isSetFromDetail) {
        referenceEvent.mailWarehouse = referenceEvent.mailWarehouse.map(i => {
            if (i.name === name) {
                return {
                    name: name,
                    value: !!value
                };
            }
            return i;
        });

        if (value) {
            $(`span[for=${name}]`)
                .removeClass("border-secondary/70")
                .addClass("border-primary-500")
                .children("span:first")
                .removeClass("bg-primary-500/30")
                .addClass("bg-primary-500")
                .children("i:first")
                .removeClass("hidden");
        }

        return;
    }

    let current = referenceEvent.mailWarehouse.find(i => i.name === name);

    if (!current) return; // Pastikan data ada

    let newValue = !current.value; // Toggle nilai value

    referenceEvent.mailWarehouse = referenceEvent.mailWarehouse.map(i => {
        if (i.name === name) {
            return { name: i.name, value: newValue };
        } else {
            return { name: i.name, value: false }; // Unselect lainnya
        }
    });

    // Update UI
    if (newValue) {
        $(`span[for=${name}]`)
            .removeClass("border-secondary/70")
            .addClass("border-primary-500")
            .children("span:first")
            .removeClass("bg-primary-500/30")
            .addClass("bg-primary-500")
            .children("i:first")
            .removeClass("hidden");
    } else {
        $(`span[for=${name}]`)
            .addClass("border-secondary/70")
            .removeClass("border-primary-500")
            .children("span:first")
            .addClass("bg-primary-500/30")
            .removeClass("bg-primary-500")
            .children("i:first")
            .addClass("hidden");
    }

    // Reset semua selain yang diklik
    referenceEvent.mailWarehouse.forEach(e => {
        if (e.name !== name) {
            $(`span[for=${e.name}]`)
                .addClass("border-secondary/70")
                .removeClass("border-primary-500")
                .children("span:first")
                .addClass("bg-primary-500/30")
                .removeClass("bg-primary-500")
                .children("i:first")
                .addClass("hidden");
        }
    });
}

function editModel(data) {
    let row = JSON.parse(decodeURIComponent(data))

    $("#editMaterialPerRow").show();
    referenceEvent.detailUnit = row;

    $("#checkVesselName").addClass("hidden")
    $("#checkTruckType").addClass("hidden")
    $("#checkPickupPlan").addClass("hidden")
    $("#checkEtd").addClass("hidden")
    $("#checkEta").addClass("hidden")
    $("#checkFreightCost").addClass("hidden")
    $("#checkForwarder").addClass("hidden")
    $("#checkPicName").addClass("hidden")
    $("#checkPicContact").addClass("hidden")
    $("#checkVesselText").addClass("hidden")
    $("#checkPoliceNo").addClass("hidden")
    $("#checkDriverName").addClass("hidden")
    $("#checkDriverHp").addClass("hidden")
    $("#checkDaNo").addClass("hidden")
    $("#checkSioNumber").addClass("hidden")
    $("#checkSioDate").addClass("hidden")
    $("#checkOperatorName").addClass("hidden")

    modeTransport(row.ModaTransport, true)

    let $PickUpPlan = $("#Pickup_Plan")
    if (row?.PickUpPlan) {
        $PickUpPlan.val(moment(row?.PickUpPlan).format("YYYY-MM-DD"))
    } else {
        $PickUpPlan.val(null)
    }

    let $Etd = $("#Etd")
    if (row?.EstTimeDeparture) {
        $Etd.val(moment(row?.EstTimeDeparture).format("YYYY-MM-DD"))
    } else {
        $Etd.val(null)
    }

    let $Eta = $("#Eta")
    if (row?.EstTimeArrival) {
        $Eta.val(moment(row?.EstTimeArrival).format("YYYY-MM-DD"))
    } else {
        $Eta.val(null)
    }

    let $VesselName = $("#VesselName")
    if (row?.VeselName) {
        // $VesselName.empty().trigger('change');

        $VesselName
            // .append(row?.VeselName?.split(',').slice(0, 1).map(i => new Option(i, i, false, false)))
            .val(row?.VeselName?.split(',').slice(0, 1)?.[0])
            .trigger("change")
    } else {
        $VesselName.val(null).trigger("change")
    }

    let $TruckType = $("#TruckType")
    if (row?.TruckType) {
        $TruckType
            // .append(row?.TruckType?.split(',').slice(0, 1).map(i => new Option(i, i, false, false)))
            .val(row?.TruckType?.split(',').slice(0, 1)?.[0])
            .trigger("change")
    } else {
        $TruckType.val(null).trigger("change")
    }

    let $FreightCost = $("#FreightCost")
    if (row?.FreightCost) {
        $FreightCost.val(numberWithDelimeter(row.FreightCost?.toString().replace(".", "")))
    } else {
        $FreightCost.val(null)
    }

    let $Forwarder = $("#Forwarder")
    if (row?.VendorId) {
        $Forwarder
            .append(new Option(row?.VendorName, row?.VendorId?.toString(), false, false))
            .val(row?.VendorId.toString())
            .trigger("change")
    } else {
        $Forwarder.val(null).trigger("change")
    }

    let $PicName = $("#PicName")
    if (row?.PICName) {
        $PicName.val(row.PICName)
    } else {
        $PicName.val(null)
    }

    let $PicContact = $("#PicContact")
    if (row?.PICHp) {
        $PicContact.val(row.PICHp)
    } else {
        $PicContact.val(null)
    }

    let $PicEmail = $("#PicEmail")
    if (row?.PICHp) {
        $PicEmail.val(row.PicEmail)
    } else {
        $PicEmail.val(null)
    }

    let $VesselText = $("#VesselText")
    if (row?.VesselText) {
        $VesselText.val(row.VesselText)
    } else {
        $VesselText.val(null)
    }

    let $PoliceNo = $("#PoliceNo")
    if (row?.VeselNoPolice) {
        $PoliceNo.val(row.VeselNoPolice)
    } else {
        $PoliceNo.val(null)
    }

    let $DriverName = $("#DriverName")
    if (row?.DriverName) {
        $DriverName.val(row.DriverName)
    } else {
        $DriverName.val(null)
    }

    let $DriverHp = $("#DriverHp")
    if (row?.DriverHp) {
        $DriverHp.val(row.DriverHp)
    } else {
        $DriverHp.val(null)
    }

    let $DaNo = $("#DaNo")
    if (row?.DANo) {
        $DaNo.val(row.DANo)
    } else {
        $DaNo.val(null)
    }

    let $SioNumber = $("#SioNumber")
    if (row?.SIONumber) {
        $SioNumber.val(row.SIONumber)
    } else {
        $SioNumber.val(null)
    }

    let $SioDate = $("#SioDate")
    if (row?.SIODate) {
        $SioDate.val(moment(row?.SIODate).format("YYYY-MM-DD"))
    } else {
        $SioDate.val(null)
    }

    let $OperatorName = $("#OperatorName")
    if (row?.OperatorName) {
        $OperatorName.val(row.OperatorName)
    } else {
        $OperatorName.val(null)
    }

    if (referenceEvent.formType === FORM_TYPE.APPROVAL_APPROVE) {
        $("#FreightCostInput").hide();
        $Etd.attr("disabled", "disabled")
        $Eta.attr("disabled", "disabled")
        $("#ForwarderInput").addClass("hidden")
        $("#PicNameInput").addClass("hidden")
        $("#PicContactInput").addClass("hidden")
        $("#PicEmailInput").addClass("hidden")
        $("#VesselTextInput").addClass("hidden")
        $("#PoliceNoInput").addClass("hidden")
        $("#DriverNameInput").addClass("hidden")
        $("#DriverHpInput").addClass("hidden")
    }

    if (referenceEvent.formType === FORM_TYPE.APPROVAL_VIEW) {

        $PickUpPlan.attr("disabled", "disabled")
        $Etd.attr("disabled", "disabled")
        $Eta.attr("disabled", "disabled")
        $VesselName.attr("disabled", "disabled")
        $TruckType.attr("disabled", "disabled")
        $FreightCost.attr("disabled", "disabled")
        $Forwarder.attr("disabled", "disabled")
        $PicName.attr("disabled", "disabled")
        $PicContact.attr("disabled", "disabled")
        $PicEmail.attr("disabled", "disabled")
        $VesselText.attr("disabled", "disabled")
        $PoliceNo.attr("disabled", "disabled")
        $DriverName.attr("disabled", "disabled")
        $DriverHp.attr("disabled", "disabled")
        $DaNo.attr("disabled", "disabled")
        $SioNumber.attr("disabled", "disabled")
        $SioDate.attr("disabled", "disabled")
        $OperatorName.attr("disabled", "disabled")

        $("#saveUnit").addClass("hidden")
        $(".select2-selection__choice__remove").remove()
        $(".select2-selection__choice").css("background-color", "#868686")
    }

    if ([FORM_TYPE.APPROVAL_APPROVE].includes(referenceEvent.formType)) {
        $("#ForwarderInput").hide()
        $("#PicNameInput").hide()
        $("#PicContactInput").hide()
        $("#PicEmailInput").hide()
        $("#VesselTextInput").hide()
        $("#PoliceNoInput").hide()
        $("#DriverNameInput").hide()
        $("#DriverHpInput").hide()
        $("#DaNoInput").hide()
        $("#SioNumberInput").hide()
        $("#SioDateInput").hide()
        $("#OperatorNameInput").hide()
    }

    if ([FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_APPROVE].includes(referenceEvent.formType)) {
        $("#ApplyToInput")
            .removeClass("hidden");

        let $ApplyTo = $("#ApplyTo");
        $ApplyTo.empty().trigger('change');

        $ApplyTo.append(new Option(`All`, 'all', false, false)).trigger('change');
        $ApplyTo.append(new Option(`Current - ${referenceEvent.detailUnit.Model} - ${referenceEvent.detailUnit.SerialNumber}`, referenceEvent.detailUnit.Number, true, true)).trigger('change');

        referenceEvent.selectedMachine
            .filter(i => i.Number !== referenceEvent.detailUnit.Number && (FORM_TYPE.APPROVAL_APPROVE === referenceEvent.formType ? i.ModaTransport === '-' : !i.FreightCost))
            .forEach((opt) => {
                $ApplyTo.append(new Option(`${opt.Model} - ${opt.SerialNumber}`, opt.Number, false, false)).trigger('change');
            })

        $ApplyTo.val([referenceEvent.detailUnit.Number]).trigger('change')
    }
}

function showTooltipRevise(msg) {
    $(".msg").text(msg);

    $(".alert").addClass("show");
    $(".alert").removeClass("hide");
    $(".alert").addClass("showAlert");
}

function setValueForm({
                          header,
                          details,
                          isApproval = false,
                          isReference = false,
                          files = []
}) {

    $("#Origin").val(formatUpperCase(header?.Origin));
    $("select[name='unit']").val(header.Unit);
    if (header.Unit === "ATTACHMENT CAT" || header.Unit === "ATTACHMENT NON CAT") {
        $("#section-dimension").show();
        $("#on_pondation").hide();
        $('#u-weight').val(header.UnitDimWeight);
        $('#u-length').val(header.UnitDimLength);
        $('#u-width').val(header.UnitDimWidth);
        $('#u-height').val(header.UnitDimHeight);
        $('#u-vol').val(header.UnitDimVol);
    } else if (header.Unit === "ENGINE") {
        $("#section-dimension").hide();
        $("#on_pondation").show();
    } else {
        $("#section-dimension").hide();
        $("#on_pondation").hide();
    }

    if (referenceEvent.refType !== 'STR' || (referenceEvent.refType === 'STR' && !!header?.AreaCoverage)) {
        dsrSection = true
    }

    if (header?.RefNo?.startsWith('20')) {
        dsrSectionRequired = true;
    }

    if (dsrSection) {
        $("#dsrSection").removeClass("hidden")
        $("#dsrSectionSummary").removeClass("hidden")
    }

    if (header?.RefNo?.startsWith('75') && referenceEvent.refType === "SO") {
        $("#demobSection").removeClass("hidden")
    }

    if (details.length > 0 && !isApproval) {
        $("#overviewTableDeliveryRequisitionUnit").removeClass("hidden")
        materialInfoTable(details?.map((e) => ({...e, Ddp: e.Ddp || '-', ShipmentRoute: e.ShipmentRoute || '-'})));
    }

    if (details.length > 0 && isApproval) {
        $("#overviewTableDeliveryRequisitionUnitApproval").removeClass("hidden")
        materialInfoTableApproval(details.filter(i => i.Checked === 1 && i.Selectable === 1).map((da, i) => ({
            ...da,
            VendorName: da.VendorName || '-',
            Number: i + 1,
            Ddp: da.Ddp || '-',
            ShipmentRoute: da.ShipmentRoute || '-',
            ModaTransport: da.ModaTransport || '-',
            isRowSelected: false
        })));

        console.log(details);
    }

    // Form Customer Info
    $("#Requestor_Name_View")
        .text(header?.ReqName)
    $("#Customer_Name_Id")
        .append(new Option(header?.CustName, header?.CustID, false, false))
        .trigger("change")
        .val(header?.CustID);
    $("#Destination")
        .val(formatUpperCase(header?.CustAddress))
        //.val(formatUpperCase(header?.CustAddress))
    $("#Customer_Pic_Name_1")
        .val(formatUpperCase(header?.PicName))
    $("#Customer_Pic_Hp_1")
        .val(header?.PicHP?.replace(/\D/g, ''));
    $("#Customer_Pic_Email_1")
        .val(formatUpperCase(header?.PicEmail) === "-" ? "" : formatUpperCase(header?.PicEmail));
    $("#Customer_Pic_Name_2")
        .val(formatUpperCase(header?.PicName2))
    $("#Customer_Pic_Hp_2")
        .val(header?.PicHp2?.replace(/\D/g, ''));
    $("#Customer_Pic_Email_2")
        .val(header?.PicEmail2);
    if (header?.Sales1Name && header?.Sales1ID) {
        $("#Sales_1_Name_Id")
            .append(new Option(header?.Sales1Name?.toUpperCase(), header?.Sales1ID, false, false))
            .trigger("change")
            .val(header.Sales1ID)
    } else {
        $("#Sales_1_Name_Id")
            .removeAttr("disabled")
    }

    if (header?.Sales2Name && header?.Sales2ID) {
        $("#Sales_2_Name_Id")
            .append(new Option(header?.Sales2Name?.toUpperCase(), header?.Sales2ID, false, false))
            .trigger("change")
            .val(header?.Sales2ID)
    } else {
        $("#Sales_2_Name_Id")
            .removeAttr("disabled")
    }

    if (header?.Province || header?.ProvinsiId) {
        $("#Province_Id")
            .append(new Option(header?.Province, header?.ProvinsiId || header?.Province, false, false))
            .trigger("change")
            .val(header?.ProvinsiId || header?.Province)
    }

    if (header?.KabupatenId || header?.Kabupaten) {
        $("#District_Id")
            .append(new Option(header?.Kabupaten?.toUpperCase(), header?.KabupatenId || header?.Kabupaten, false, false))
            .trigger("change")
            .val(header?.KabupatenId || header?.Kabupaten)
    }

    if (header?.KecamatanId || header?.Kecamatan) {
        $("#Sub_District_Id")
            .append(new Option(header?.Kecamatan?.toUpperCase(), header?.KecamatanId || header?.Kecamatan, false, false))
            .trigger("change")
            .val(header?.KecamatanId || header?.Kecamatan)
    }

    if (header?.AreaCoverage) {
        $("#Area_Coverage_Id")
            .append(new Option(header?.AreaCoverage?.toUpperCase(), header?.AreaCoverage, false, false))
            .trigger("change")
            .val(header?.AreaCoverage)
    }

    if (header?.BranchManager) {
        $("#Branch_Manager_Id")
            .append(new Option(header?.BranchManager?.toUpperCase(), header?.BranchManager, false, false))
            .trigger("change")
            .val(header?.BranchManager)
    }

    if (header?.Pssr) {
        $("#Pssr_Id")
            .append(new Option(header?.Pssr?.toUpperCase(), header?.Pssr, false, false))
            .trigger("change")
            .val(header?.Pssr)
    }

    if (header?.Ppsr) {
        $("#Ppsr_Id")
            .append(new Option(header?.Ppsr?.toUpperCase(), header?.Ppsr, false, false))
            .trigger("change")
            .val(header?.Ppsr)
    }

    if (header?.Scc) {
        $("#Scc_Id")
            .append(new Option(header?.Scc?.toUpperCase(), header?.Scc, false, false))
            .trigger("change")
            .val(header?.Scc)
    }

    if (header?.Service) {
        $("#Service_Id")
            .append(new Option(header?.Service?.toUpperCase(), header?.Service, false, false))
            .trigger("change")
            .val(header?.Service)
    }

    $("#notes").val(header?.RequestNotes)
    $("#ApprovalNotes").val(header?.ApprovalNotes && header?.ApprovalNotes !== 'null' ? header?.ApprovalNotes : '')
    let transportationObligationText = "By Customer"
    if (header?.Transportation === TRANSPORTATION_OBLIGATION_TYPE.PTTU) {
        transportationObligationText = "By PTTU"
    }
    $("#Transportation_Obligation_View").text(transportationObligationText)
    transportationObligation(header?.Transportation, false)

    let supportingDeliveryText;

    if (header?.SupportingOfDelivery === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_PTTU) {
        supportingDeliveryText = "Unloading by PTTU"
    } else if (header?.SupportingOfDelivery === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_CUSTOMER) {
        supportingDeliveryText = "Unloading by Customer"
    } else if (header?.SupportingOfDelivery === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_VENDOR) {
        supportingDeliveryText = "Unloading by Forwarder"
    }
    referenceEvent.supportingOfDelivery = header?.SupportingOfDelivery;

    // Form Delivery Term
    if (header?.Transportation) {
        transportationObligation(header?.Transportation, false)
    } else {
        transportationObligation("Customer", false);
    }

    if (header?.SupportingOfDelivery) {
        supportingOfDelivery(header?.SupportingOfDelivery, false)
    } else {
        supportingOfDelivery("UNLOADING BY CUSTOMER", false)
    }

    console.log(header.Incoterm, 'dari set value')

    if (header?.Incoterm) {
        const transportationServices = header?.Incoterm?.split(',');
        for (const tService of transportationServices) {
            transportationServiceOnLoad(tService?.trim());
        }
    } else {
        transportationServiceOnLoad("FOT ( ON TRUCK EXCLUDE UNLOADING )");
    }

    if (header?.IsDemob || isDemobilization) {
        $("#demobilization-yes").prop('checked', 'checked');
    } else {
        $("#demobilization-no").prop('checked', 'checked');
    }

    $("#Customer_Pic_Name_1_View").text(header?.PicName ? formatUpperCase(header?.PicName) : "-")
    $("#Customer_Pic_Name_2_View").text(header?.PicName2 ? formatUpperCase(header?.PicName2) : "-")
    $("#Sales_1_Name_View").text(header?.Sales1Name)
    $("#Customer_Pic_Hp_1_View").text($("#Customer_Pic_Hp_1").val() || "-")
    $("#Customer_Pic_Hp_2_View").text($("#Customer_Pic_Hp_2").val() || "-")
    $("#Sales_2_Name_View").text($("#Sales_2_Name_Id").select2("data")?.[0]?.text || "-")
    $("#Customer_Pic_Email_1_View").text($("#Customer_Pic_Email_1")?.val() || "-")
    $("#Customer_Pic_Email_2_View").text($("#Customer_Pic_Email_2").val() || "-")
    $("#Customer_Name_View").text($("#Customer_Name_Id").select2("data")?.[0]?.text || "-")

    $("#Destination_View").text($("#Destination").val() || "-")
    $("#District_Name_View").text($("#District_Id").select2("data")?.[0]?.text)
    $("#Province_Name_View").text($("#Province_Id").select2("data")?.[0]?.text)
    $("#Sub_District_Name_View").text($("#Sub_District_Id").select2("data")?.[0]?.text)

    $("#Area_Coverage_View").text(header?.AreaCoverage || '-')
    $("#PSSR_View").text(header?.Pssr || '-')
    $("#PPSR_View").text(header?.Ppsr || '-')
    $("#Branch_Manager_View").text(header?.BranchManager || '-')
    $("#Scc_View").text(header?.Scc || '-')
    $("#Service_View").text(header?.Service || '-')

    $("#Origin_View").text(formatUpperCase(header?.Origin))
    $("#Type_View").text(header?.Unit)

    $("#Supporting_Delivery_View").text(supportingDeliveryText)

    $("#Demobilization_View").text(header?.IsDemob ? 'Yes' : 'No')

    $("#notes-summary").val(header?.RequestNotes || '');

    $("#Ddp_View").text(referenceEvent.selectedMachine?.[0]?.Ddp || '-')
    $("#Shipment_Route_View").text(referenceEvent.selectedMachine?.[0]?.ShipmentRoute || '-')

    files.filter(i => i.DocumentName.startsWith("SupportingDocument"))
        .forEach((f, i) => {
            fileSupportingDocument.addFile(myApp.fullPath + '/' + f?.DocumentURL)
            fileSupportingDocumentSummary.addFile(myApp.fullPath + '/' + f?.DocumentURL)
        })

    files
        .filter(i => i.DocumentName.startsWith("DataArmada"))
        .forEach((f, i) => {
            fileDataArmada.addFile(myApp.fullPath + '/' + f?.DocumentURL)
            fileDataArmadaSummary.addFile(myApp.fullPath + '/' + f?.DocumentURL)
        })

    files
        .filter(i => i.DocumentName.startsWith("SuratKuasa"))
        .forEach((f, i) => {
            fileSuratKuasa.addFile(myApp.fullPath + '/' + f?.DocumentURL)
            fileSuratKuasaSummary.addFile(myApp.fullPath + '/' + f?.DocumentURL)
        })

    files
        .filter(i => i.DocumentName.startsWith("Insurance"))
        .forEach((f, i) => {
            fileInsurance.addFile(myApp.fullPath + '/' + f?.DocumentURL)
            fileInsuranceSummary.addFile(myApp.fullPath + '/' + f?.DocumentURL)
        })

    files
        .filter(i => i.DocumentName.startsWith("ApprovalDocument"))
        .forEach((f, i) => {
            fileSupportingDocumentApproval.addFile(myApp.fullPath + '/' + f?.DocumentURL)
        })

    if (referenceEvent.transportationObligation === TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER) {
        $("#fileForByCustomerSummary").removeClass("hidden")
    } else {
        $("#fileForByCustomerSummary").addClass("hidden")
    }

    if(referenceEvent.formType !== null){
        if (referenceEvent.cva) {
            if (referenceEvent.cva.status === 1) {
                $("#cva-sum").html(referenceEvent.cva.data);
            } 
        } else {
            const title = document.getElementById('cva-title');
            const section = document.getElementById('cva-section');

            title.setAttribute('hidden', true);
            section.setAttribute('hidden', true);
        }
    }
}

const getDRReferenceNo = async (keyType, refNo) => {
    const {header, details} = await POSTService.RetrieveData({
        url: myApp.root + 'DTS/GetDRReferenceNo',
        data: {keyType, number: refNo}
    });

    if (!header.RefNo || header.RefNo == 'null') {
        return sAlert('Error', 'REF NO ' + refNo + " Not Found!", "error");
    }

    $("#sectionCustomerRequest").removeClass("hidden");
    $("#formStepInfo").removeClass("hidden")

    referenceEvent.header = header;
    setValueForm({header, details, isApproval: false});
}

function htmlEncode(str) {
    return String(str).replace(/[^a-zA-Z 0-9'.<>]+/g, '').replace(/^\s+|\s+$/g, '')
}

async function getDRDetails(number, formType = FORM_TYPE.VIEW) {

    const { header, details, files, cvadata, fieldToBeRevised } = await POSTService.RetrieveData({
        url: myApp.root + 'DTS/GetDRDetails',
        data: {number}
    });

    if (!header && !header?.RefNo) {
        return sAlert('Error', 'REF NO ' + (header?.RefNo ?? number) + " Not Found!", "error");
    }
    referenceEvent.header = header;
    referenceEvent.formType = FORM_TYPE.VIEW;
    referenceEvent.files = files;
    referenceEvent.cva = cvadata;

    //await GetDataCVA();
    const searchForm = header?.RefNoType

    changeTab(searchForm);
    $('ul#searchCategory').find('a').removeAttr('onclick').parent().addClass('cursor-not-allowed');
    $('#form-dr').find(':input').prop('disabled', true).addClass('cursor-not-allowed');
    $('#loadButton').prop('disabled', true).addClass('cursor-not-allowed');

    $("input[name=refNo]").val(header.RefNo);
    $("input[name=formType]").val(formType);

    if ([FORM_TYPE.NEW, FORM_TYPE.UPDATE].includes(formType)) {
        console.log("masuk 1");

        $("#sectionCustomerRequest").removeClass("hidden");
        $("#formStepInfo").removeClass("hidden");

        referenceEvent.formType = FORM_TYPE.UPDATE;

        if (formType === 'U' && referenceEvent.header.Status === "revise") {


            if (fieldToBeRevised.length > 0) {
                var msg = 'Please revise field '
                var isShowToolTip = false;

                fieldRevise = fieldToBeRevised;

                fieldRevise.map(i => {
                    if (i.FieldCode === 'DEST') {
                        $("#DEST i").removeClass("hidden");
                        $("#step-1")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")

                        msg += 'Destination, '

                        isShowToolTip = true;
                    }

                    if (i.FieldCode === 'SUBDIS') {
                        $("#subdist i").removeClass("hidden");
                        $("#step-1")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")

                        msg += 'Sub District, '
                        isShowToolTip = true;
                    }

                    if (i.FieldCode === 'DIST') {
                        $("#district i").removeClass("hidden");
                        $("#step-1")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")

                        msg += 'District, '
                        isShowToolTip = true;
                    }

                    if (i.FieldCode === 'PROV') {
                        $("#province i").removeClass("hidden");
                        $("#step-1")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                        msg += 'Province, '
                        isShowToolTip = true;
                    }

                    if (i.FieldCode === 'ATT') {
                        $("#attachment i").removeClass("hidden");
                        $("#step-4")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                    }

                    if (i.FieldCode === 'ORG') {
                        $("#origin i").removeClass("hidden");
                        $("#step-2")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                    }

                    if (i.FieldCode === 'DDP') {
                        $("#ddp i").removeClass("hidden");
                        $("#step-2")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                    }

                    if (i.FieldCode === 'SHPR') {
                        $("#shiproute i").removeClass("hidden");
                        $("#step-2")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                    }

                    if (i.FieldCode === 'TRO') {
                        $("#transportObli i").removeClass("hidden");
                        $("#step-3")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                    }
                });

                //const containsField = fieldRevise.some(item =>
                //    item.FieldCode === 'DEST'
                //    || item.FieldCode === 'SUBDIS'
                //    || item.FieldCode === 'DIST'
                //    || item.FieldCode === 'PROV');

                if (isShowToolTip) {
                    showTooltipRevise(msg);
                }
            }

        }
    } else {
        $("#contentScroll").css("margin-top", "0px");

        $("#step-2")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#timeline-step-2")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#step-3")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#timeline-step-3")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#step-4")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#timeline-step-4")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#step-5")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")

        $("#sectionSummary")
            .removeClass("hidden")
            .removeClass("mt-4");
        $("#formInputNumber").addClass("hidden");
        $("#formStepInfo").addClass("hidden");
        $("#textDr").text(`DR Number #${header?.KeyCustom} - ${header?.SoNo ?? header?.STRNo ?? header?.STONo ?? header?.DINo}`).removeClass("hidden")

        const transService = [...new Set(header?.Incoterm?.split(',')?.map(i => i?.trim()))];
        transportationServiceSummary(transService);
        $(".editCustomerInfo").addClass("hidden");
        if ([FORM_TYPE.APPROVAL_APPROVE, FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_VIEW].includes(formType)) {
            $("#sectionMailInfo").removeClass("hidden");
            $overviewTableMachine.hide();
            $("#remarksApproval").removeClass("hidden");
            $("#sectionUploadAttachmentComplete").removeClass("hidden");

            if (header?.OtherRecipients) {
                $("#MailNonCkb")
                    .append(header?.OtherRecipients?.split(';').map(i => new Option(i, i, false, false)))
                    .val(header?.OtherRecipients?.split(";"))
                    .trigger("change")
            } else {
                $("#MailNonCkb")
                    .append(new Option('-', '-', false, false))
                    .val('-')
                    .trigger("change")
            }

            if (header?.OtherRecipientsComplete && header?.OtherRecipientsComplete !== "null") {
                $("#MailOther")
                    .append(header?.OtherRecipientsComplete?.split(';').map(i => new Option(i, i, false, false)))
                    .val(header?.OtherRecipientsComplete?.split(";"))
                    .trigger("change")
            } else {
                $("#MailOther")
                    .append(new Option('-', '-', false, false))
                    .val('-')
                    .trigger("change")
            }
            let refMailCkb = [
                {name: "SendEmailToCkbSurabaya", value: header?.SendEmailToCkbSurabaya},
                {name: "SendEmailToCkbMakassar", value: header?.SendEmailToCkbMakassar},
                {name: "SendEmailToCkbCakungStandartKit", value: header?.SendEmailToCkbCakungStandartKit},
                {name: "SendEmailToCkbBalikpapan", value: header?.SendEmailToCkbBalikpapan},
                {name: "SendEmailToCkbBanjarmasin", value: header?.SendEmailToCkbBanjarmasin},
                {name: "SendEmailToCkbPontianak", value: header?.SendEmailToCkbPontianak},
                {name: "SendEmailToCkbSumatera", value: header?.SendEmailToCkbSumatera},
            ]

            refMailCkb.forEach(i => {
                selectMailCkb(i.name, i.value, true);
            })

            referenceEvent.mailCkb = refMailCkb;

            let refMailWarehouse = [
                { name: "SendEmailToCakung", value: header?.SendEmailToCakung === null ? false : header?.SendEmailToCakung },
                { name: "SendEmailToBalikPapan", value: header?.SendEmailToBalikPapan === null ? false : header?.SendEmailToBalikPapan },
                { name: "SendEmailToMakasar", value: header?.SendEmailToMakasar === null ? false : header?.SendEmailToMakasar },
                { name: "SendEmailToSurabaya", value: header?.SendEmailToSurabaya === null ? false : header?.SendEmailToSurabaya },
                { name: "SendEmailToBanjarMasin", value: header?.SendEmailToBanjarMasin === null ? false : header?.SendEmailToBanjarMasin },
                { name: "SendEmailToSumatera", value: header?.SendEmailToSumatera === null ? false : header?.SendEmailToSumatera },
            ];

            refMailWarehouse.forEach(i => {
                selectMailWarehouse(i.name, i.value, true);
            })

            referenceEvent.mailWarehouse = refMailWarehouse

            referenceEvent.formType = FORM_TYPE.APPROVAL_VIEW;

            if (FORM_TYPE.APPROVAL_APPROVE === formType && ["submit", "revised"].includes(header?.Status)) {
                fileSupportingDocumentApproval.setOptions({
                    allowRemove: true,
                    disabled: false,
                })

                $("#ApprovalNotes").removeAttr("disabled")
                $("#submitApproval").removeClass("hidden")
                $("#parentMailTuWarehouse span").each(function (i) {
                    if (i > 0) {
                        $(this)
                            .removeAttr('onclick')
                            .removeClass("cursor-pointer")
                            .removeClass("border-primary-500")
                            .addClass("border-secondary/70")
                            .children("p:first")
                            .addClass("text-gray-400")

                        $(this)
                            .children("span:first")
                            .removeClass("bg-primary-500/30")
                            .addClass("bg-gray-300")
                    }
                });
                $("#MailNonCkb").removeAttr("disabled")

                referenceEvent.formType = FORM_TYPE.APPROVAL_APPROVE;
            }

            if (FORM_TYPE.APPROVAL_SUBMIT === formType && ["approve", "complete"].includes(header?.Status)) {
                $("#ApprovalNotes").removeAttr("disabled")
                $("#completeApproval").removeClass("hidden")
                $("#editDeliveryTermAs").removeClass("hidden")
                //$("#parentMailCkb span").each(function (i) {
                //    if (i > 0) {
                //        $(this)
                //            .removeAttr('onclick')
                //            .removeClass("cursor-pointer")
                //            .removeClass("border-primary-500")
                //            .addClass("border-secondary/70")
                //            .children("p:first")
                //            .addClass("text-gray-400")

                //        $(this)
                //            .children("span:first")
                //            .removeClass("bg-primary-500/30")
                //            .addClass("bg-gray-300")
                //    }
                //});
                $("#MailOther").removeAttr("disabled")
                $("#MailNonCkb").removeAttr("disabled")

                fileSupportingDocumentApproval.setOptions({
                    allowRemove: true,
                    disabled: false,
                })

                $("#supporting-document-complete-summary").removeAttr("disabled")

                referenceEvent.formType = FORM_TYPE.APPROVAL_SUBMIT;
            }

            if (formType === FORM_TYPE.APPROVAL_VIEW) {
                fileSupportingDocumentApproval.setOptions({
                    labelIdle: "",
                })

                $("#parentMailTuWarehouse span").each(function (i) {
                    if (i > 0) {
                        $(this)
                            .removeAttr('onclick')
                            .removeClass("cursor-pointer")
                            .removeClass("border-primary-500")
                            .addClass("border-secondary/70")
                            .children("p:first")
                            .addClass("text-gray-400")

                        $(this)
                            .children("span:first")
                            .removeClass("bg-primary-500/30")
                            .addClass("bg-gray-300")
                    }
                });

                $("#parentMailCkb span").each(function (i) {
                    if (i > 0) {
                        $(this)
                            .removeAttr('onclick')
                            .removeClass("cursor-pointer")
                            .removeClass("border-primary-500")
                            .addClass("border-secondary/70")
                            .children("p:first")
                            .addClass("text-gray-400")

                        $(this)
                            .children("span:first")
                            .removeClass("bg-primary-500/30")
                            .addClass("bg-gray-300")
                    }
                });

            }
            if ([FORM_TYPE.APPROVAL_VIEW].includes((referenceEvent.formType))) {
                $(".select2-selection__choice__remove").remove()
                $(".select2-selection__choice").css("background-color", "#E8A24A")
            }
        }
    }

    setValueForm({
        header,
        details,
        isApproval: ([FORM_TYPE.APPROVAL_APPROVE, FORM_TYPE.APPROVAL_SUBMIT].includes(formType) && ["submit", "approve", "revised", "complete"].includes(header?.Status)) || FORM_TYPE.APPROVAL_VIEW === formType,
        files
    });
}

function hideAlert() {
    $(".alert").removeClass("show");
    $(".alert").addClass("hide");
}

$('form#form-dr').submit(async (e) => {
    e.preventDefault();
    const keyType = $('input[name=keyType]').val();
    const refNo = $('input[name=refNo]').val();
    const {header} = await POSTService.RetrieveData({url: myApp.root + 'DTS/GetDRExist', data: {refNo: refNo}});
    if (header != null) {
        return sAlert('Warning', "SO/RO/STR had been assigned on " + header.KeyCustom + "", "warning");
    }

    referenceEvent.header = header;
    return await getDRReferenceNo(keyType, refNo);
});

$('form#formCustomerRequest').submit(async (e) => {
    e.preventDefault();

    $("#Customer_Pic_Name_1_View").text(formatUpperCase($("#Customer_Pic_Name_1").val()))
    $("#Customer_Pic_Name_2_View").text(formatUpperCase($("#Customer_Pic_Name_2").val()))
    $("#Sales_1_Name_View").text($("#Sales_1_Name_Id").select2("data")?.[0]?.text || '-')
    $("#Customer_Pic_Hp_1_View").text($("#Customer_Pic_Hp_1").val() || '-')
    $("#Customer_Pic_Hp_2_View").text($("#Customer_Pic_Hp_2").val() || '-')
    $("#Sales_2_Name_View").text($("#Sales_2_Name_Id").select2("data")?.[0]?.text || '-')
    $("#Customer_Pic_Email_1_View").text($("#Customer_Pic_Email_1")?.val() || '-')
    $("#Customer_Pic_Email_2_View").text($("#Customer_Pic_Email_2").val() || '-')
    $("#Customer_Name_View").text($("#Customer_Name_Id").select2("data")?.[0]?.text || '-')

    $("#Destination_View").text($("#Destination").val())
    $("#District_Name_View").text($("#District_Id").select2("data")?.[0]?.text)
    $("#Province_Name_View").text($("#Province_Id").select2("data")?.[0]?.text)
    $("#Sub_District_Name_View").text($("#Sub_District_Id").select2("data")?.[0]?.text)

    $("#Area_Coverage_View").text($("#Area_Coverage_Id").val()?.split("_")?.[0] || '-')
    $("#PPSR_View").text($("#Ppsr_Id").val() || '-')
    $("#Scc_View").text($("#Scc_Id").val() || '-')
    $("#Branch_Manager_View").text($("#Branch_Manager_Id").val() || '-')
    $("#PSSR_View").text($("#Pssr_Id").val() || '-')
    $("#Service_View").text($("#Service_Id").val() || '-')

    $("#Requestor_Name_View")
        .text(myApp.userName)

    let isError = false;

    if (!$("#Province_Id").val()) {
        isError = true
        $("#checkProvince").removeClass("hidden")
    } else {
        $("#checkProvince").addClass("hidden")
    }

    if (!$("#District_Id").val()) {
        isError = true
        $("#checkDistrict").removeClass("hidden")
    } else {
        $("#checkDistrict").addClass("hidden")
    }

    if (!$("#Sub_District_Id").val()) {
        isError = true
        $("#checkSubDistrict").removeClass("hidden")
    } else {
        $("#checkSubDistrict").addClass("hidden")
    }

    if (!$("#Customer_Name_Id").val()) {
        isError = true
        $("#checkCustomerName").removeClass("hidden")
    } else {
        $("#checkCustomerName").addClass("hidden")
    }

    if (!$("#Sales_1_Name_Id").val()) {
        isError = true
        $("#checkSalesName1").removeClass("hidden")
    } else {
        $("#checkSalesName1").addClass("hidden")
    }

    if (!$("#Destination").val()) {
        isError = true
        $("#checkDestination").removeClass("hidden")
    } else {
        $("#checkDestination").addClass("hidden")
    }

    if (!$("#Sales_2_Name_Id").val()) {
        isError = true
        $("#checkSalesName2").removeClass("hidden")
    } else {
        $("#checkSalesName2").addClass("hidden")
    }

    if (dsrSectionRequired && !$("#Area_Coverage_Id").val()) {
        isError = true
        $("#checkAreaCoverage").removeClass("hidden").text("Select Area Coverage")
    } else {
        $("#checkAreaCoverage").addClass("hidden")
    }

    if (!$("#Branch_Manager_Id").select2("data")?.[0]?.Email && dsrSectionRequired && !$("#Branch_Manager_Id").prop("disabled")) {
        isError = true
        $("#checkBranchManager").removeClass("hidden").text("Select Branch Manager")
    } else {
        $("#checkBranchManager").addClass("hidden")
    }

    if (!$("#Pssr_Id").select2("data")?.[0]?.Email && dsrSectionRequired && !$("#Pssr_Id").prop("disabled")) {
        isError = true
        $("#checkPssr").removeClass("hidden").text("Select PSSR/PSSE")
    } else {
        $("#checkPssr").addClass("hidden")
    }

    if (!$("#Scc_Id").select2("data")?.[0]?.Email && dsrSectionRequired && !$("#Scc_Id").prop("disabled")) {
        isError = true
        $("#checkScc").removeClass("hidden").text("Select SCC/Event Planner")
    } else {
        $("#checkScc").addClass("hidden")
    }

    if (!$("#Service_Id").select2("data")?.[0]?.Email && dsrSectionRequired && !$("#Service_Id").prop("disabled")) {
        isError = true
        $("#checkService").removeClass("hidden").text("Select Service")
    } else {
        $("#checkService").addClass("hidden")
    }

    if (isError) {
        return;
    }

    const [{id: Sales1ID, text: Sales1Name}] = $("#Sales_1_Name_Id").select2("data");
    const [{id: Sales2ID, text: Sales2Name}] = $("#Sales_2_Name_Id").select2("data");
    const [{id: CustID, text: CustName}] = $("#Customer_Name_Id").select2("data");
    const [{id: ProvinceID, text: ProvinceName}] = $("#Province_Id").select2("data");
    const [{id: DistrictID}] = $("#District_Id").select2("data");
    const [{id: KecamatanID, text: KabupatenName}] = $("#Sub_District_Id").select2("data");

    const urlParams = getUrlParameter();
    const formType = !isObjectEmpty(urlParams) || !!referenceEvent.header.ID ? "U" : "I"

    let data = {
        ...referenceEvent.header,
        ID: referenceEvent.header.ID,
        ReqID: $("input[name='ReqID']").val(),
        ReqName: $("input[name='Requestor_Name']").val(),
        refNo: referenceEvent.header.RefNo,
        KeyCustom: referenceEvent.header.KeyCustom,
        Sales1ID,
        Sales1Name,
        Sales1Hp: $("#Customer_Pic_Hp_1").val(),
        Sales2ID,
        Sales2Name,
        Sales2Hp: $("#Customer_Pic_Hp_2").val(),
        CustID,
        CustName,
        PicName: $("#Customer_Pic_Name_1").val(),
        PicEmail: $("#Customer_Pic_Email_1")?.val() || null,
        PicHP: $("#Customer_Pic_Hp_1").val(),
        PicName2: $("#Customer_Pic_Name_2").val(),
        PicEmail2: $("#Customer_Pic_Email_2").val(),
        PicHp2: $("#Customer_Pic_Hp_2").val(),
        CustAddress: $("#Destination").val(),
        Province: ProvinceID,
        ProvinceID,
        ProvinceName,
        DistrictID,
        DistrictName: DistrictID,
        Kabupaten: DistrictID,
        Kecamatan: KecamatanID,
        SubDistrictID: KecamatanID,
        SubDistrictName: KecamatanID,
        SubdistrictName: KabupatenName,
        formType,
        Status: referenceEvent?.header?.Status?.includes("revise") ? "revise" : "draft",
        RefNoType: $('input[name=keyType]').val(),
        IsDemob: formType === "I" ? true : referenceEvent.header?.IsDemob ?? true
    }

    let dsrPayload = {
        AreaCoverage: $("#Area_Coverage_Id").val()?.split("_")?.[0]?.toUpperCase() || null,
        BranchManager: $("#Branch_Manager_Id").val()?.toUpperCase() || null,
        Ppsr: $("#Ppsr_Id").val()?.toUpperCase() || null,
        Pssr: $("#Pssr_Id").val()?.toUpperCase() || null,
        Scc: $("#Scc_Id").val()?.toUpperCase() || null,
        Service: $("#Service_Id").val()?.toUpperCase() || null,
        BranchManagerEmail: $("#Branch_Manager_Id").select2("data")?.[0]?.Email || null,
        PpsrEmail: $("#Ppsr_Id").select2("data")?.[0]?.Email || null,
        PssrEmail: $("#Pssr_Id").select2("data")?.[0]?.Email || null,
        SccEmail: $("#Scc_Id").select2("data")?.[0]?.Email || null,
        ServiceEmail: $("#Service_Id").select2("data")?.[0]?.Email || null,
    }

    const detailUnits = [];
    const uniqueCombinations = {};

    referenceEvent.selectedMachine.forEach(item => {
        const key = `${item.HeaderID}-${item.RefNo}-${item.RefItemId}`;
        if (!uniqueCombinations[key]) {
            detailUnits.push(item);
            uniqueCombinations[key] = true;
        }
    });
    for (var x in detailUnits) {
        detailUnits[x].CustID = htmlEncode(referenceEvent.header.CustID);
        detailUnits[x].CustName = htmlEncode(referenceEvent.header.CustName);
        detailUnits[x].CustAddress = htmlEncode(referenceEvent.header.CustAddress);
        detailUnits[x].Kecamatan = htmlEncode(referenceEvent.header.SubDistrictName?.trim());
        detailUnits[x].Kabupaten = htmlEncode(referenceEvent.header.DistrictName?.trim()?.replace('-', '')?.replace('-', ''));
        detailUnits[x].Province = htmlEncode(referenceEvent.header.ProvinceName?.trim()?.replace('-', '')?.replace('-', ''));
    }
    data = {
        ...data,
        ...dsrPayload,
        detailUnits
    }

    POSTService.RetrieveData({
        type: "POST",
        data,
        url: myApp.fullPath + 'DTS/DeliveryRequisitionProccessForm'
    }).then(ress => {
        const {result} = ress || {};
        if (result?.ID) {
            $.ajax({
                type: "GET",
                url: myApp.root + 'DTS/GetDRDetails',
                data: {number: result?.ID},
                dataType: "json",
                beforeSend: () => ShowLoading(),
                complete: () => HideLoading(),
                success: (res) => {
                    materialInfoTable(res.details?.map((e) => ({
                        ...e,
                        Ddp: e.Ddp || '-',
                        ShipmentRoute: e.ShipmentRoute || '-'
                    })))
                    $('ul#searchCategory').find('a').removeAttr('onclick').parent().addClass('cursor-not-allowed');
                    $('#form-dr').find(':input').prop('disabled', true).addClass('cursor-not-allowed');
                    $('#loadButton').prop('disabled', true).addClass('cursor-not-allowed');

                    $("#sectionCustomerRequest").addClass('hidden');
                    $("#sectionMaterialInfo").removeClass('hidden');

                    referenceEvent.header = {
                        ...referenceEvent.header,
                        ID: result?.ID,
                        formType: "U"
                    }

                    hideAlert();

                    if (fieldRevise.length > 0) {
                        var msg = 'Please revise field '
                        var isShowToolTip = false;

                        fieldRevise.map(i => {

                            if (i.FieldCode === 'ORG') {
                                $("#step-2")
                                    .addClass("text-danger-500")
                                    .removeClass("text-primary-500")
                                    .children("div:first-child")
                                    .addClass("border-danger-500")
                                    .removeClass("border-primary-500")
                                $("#timeline-step-2")
                                    .addClass("border-primary-500")
                                    .removeClass("border-ternary-gray-500")

                                msg += 'Origin, '

                                isShowToolTip = true;
                            }

                            if (i.FieldCode === 'DDP') {
                                $("#step-2")
                                    .addClass("text-danger-500")
                                    .removeClass("text-primary-500")
                                    .children("div:first-child")
                                    .addClass("border-danger-500")
                                    .removeClass("border-primary-500")
                                $("#timeline-step-2")
                                    .addClass("border-primary-500")
                                    .removeClass("border-ternary-gray-500")

                                msg += 'DDP, '
                                isShowToolTip = true;
                            }

                            if (i.FieldCode === 'SHPR') {
                                $("#step-2")
                                    .addClass("text-danger-500")
                                    .removeClass("text-primary-500")
                                    .children("div:first-child")
                                    .addClass("border-danger-500")
                                    .removeClass("border-primary-500")
                                $("#timeline-step-2")
                                    .addClass("border-primary-500")
                                    .removeClass("border-ternary-gray-500")

                                msg += 'Shipment Route, '
                                isShowToolTip = true;
                            }
                        });


                        if (isShowToolTip) {
                            showTooltipRevise(msg);
                        } else {
                            $("#step-2")
                                .addClass("text-primary-500")
                                .removeClass("text-ternary-gray-500")
                                .children("div:first-child")
                                .addClass("border-primary-500")
                                .removeClass("border-ternary-gray-500")
                            $("#timeline-step-2")
                                .addClass("border-primary-500")
                                .removeClass("border-ternary-gray-500")
                        }


                    } else {
                        $("#step-2")
                            .addClass("text-primary-500")
                            .removeClass("text-ternary-gray-500")
                            .children("div:first-child")
                            .addClass("border-primary-500")
                            .removeClass("border-ternary-gray-500")
                        $("#timeline-step-2")
                            .addClass("border-primary-500")
                            .removeClass("border-ternary-gray-500")

                       
                        
                    }

                    if (submitStepForm === "summary") {
                        backToSection(FORM_STEP.Summary, true);
                    }
                },
            });
        }
    })

    referenceEvent.header = {
        ...referenceEvent.header,
        ...data,
    }
});

$('form#formMaterialInfo').submit(async (e) => {
    e.preventDefault();

    if (referenceEvent.selectedMachine < 1) {
        $("#checkUnitSelected").removeClass("hidden")
        return;
    } else {
        $("#checkUnitSelected").addClass("hidden")
    }

    $("#Origin_View").text(formatUpperCase($("#Origin").val()))
    $("#Type_View").text($("#materialType").val())
    $("#Ddp_View").text(referenceEvent.selectedMachine?.[0]?.Ddp || '-')
    $("#Shipment_Route_View").text(referenceEvent.selectedMachine?.[0]?.ShipmentRoute || '-')

    const detailUnits = [];
    const uniqueCombinations = {};

    referenceEvent.selectedMachine.forEach(item => {
        const key = `${item.HeaderID}-${item.RefNo}-${item.RefItemId}`;
        if (!uniqueCombinations[key]) {
            detailUnits.push(item);
            uniqueCombinations[key] = true;
        }
    });
    for (var x in detailUnits) {
        detailUnits[x].CustID = htmlEncode(referenceEvent.header.CustID);
        detailUnits[x].CustName = htmlEncode(referenceEvent.header.CustName);
        detailUnits[x].CustAddress = htmlEncode(referenceEvent.header.CustAddress);
        detailUnits[x].Kecamatan = htmlEncode(referenceEvent.header.SubDistrictName.trim());
        detailUnits[x].Kabupaten = htmlEncode(referenceEvent.header.DistrictName.trim().replace('-', '').replace('-', ''));
        detailUnits[x].Province = htmlEncode(referenceEvent.header.ProvinceName.trim().replace('-', '').replace('-', ''));
    }
    const formMaterialInfo = {
        ...referenceEvent.header,
        Origin: $("#Origin").val(),
        Unit: $("#materialType").val(),
        detailUnits,
    };

    POSTService.RetrieveData({
        type: "POST",
        data: formMaterialInfo,
        url: myApp.fullPath + 'DTS/DeliveryRequisitionProccessForm',
        dataType: "json",
        contentType: false,
        processData: false,
    }).then(ress => {
        const {result} = ress || {};
        if (result?.ID) {
            referenceEvent.header = {
                ...referenceEvent.header,
                ...result
            }
            $("#sectionMaterialInfo").addClass('hidden');
            $("#sectionDeliveryTeam").removeClass('hidden');

            $.ajax({
                type: "GET",
                url: myApp.root + 'DTS/GetDRDetails',
                data: {number: referenceEvent.header.ID},
                dataType: "json",
                success: (res) => {
                    materialInfoTable(res.details?.map((e) => ({
                        ...e,
                        Ddp: e.Ddp || '-',
                        ShipmentRoute: e.ShipmentRoute || '-'
                    })))
                },
            });

            hideAlert();

            if (fieldRevise.length > 0) {
                var msg = 'Please revise field '
                var isShowToolTip = false;

                fieldRevise.map(i => {

                    if (i.FieldCode === 'TRO') {
                        $("#step-3")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                        $("#timeline-step-3")
                            .addClass("border-primary-500")
                            .removeClass("border-ternary-gray-500")

                        msg += 'Transportation Obilgation'
                        isShowToolTip = true;
                    }

                });

                if (isShowToolTip) {
                    showTooltipRevise(msg);
                } else {
                    $("#step-3")
                        .addClass("text-primary-500")
                        .removeClass("text-ternary-gray-500")
                        .children("div:first-child")
                        .addClass("border-primary-500")
                        .removeClass("border-ternary-gray-500")
                    $("#timeline-step-3")
                        .addClass("border-primary-500")
                        .removeClass("border-ternary-gray-500")
                }
            } else {
                $("#step-3")
                    .addClass("text-primary-500")
                    .removeClass("text-ternary-gray-500")
                    .children("div:first-child")
                    .addClass("border-primary-500")
                    .removeClass("border-ternary-gray-500")
                $("#timeline-step-3")
                    .addClass("border-primary-500")
                    .removeClass("border-ternary-gray-500")
            }

            //$("#step-3")
            //    .addClass("text-primary-500")
            //    .removeClass("text-ternary-gray-500")
            //    .children("div:first-child")
            //    .addClass("border-primary-500")
            //    .removeClass("border-ternary-gray-500")
            //$("#timeline-step-3")
            //    .addClass("border-primary-500")
            //    .removeClass("border-ternary-gray-500")

            if (submitStepForm === "summary") {
                backToSection(FORM_STEP.Summary, true);
            }
        }
    })
});

$('form#formDeliveryTeam').submit(async (e) => {
    e.preventDefault();

    await GetDataCVA();


    let isError = false
    //if ((referenceEvent.transportationObligation === TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER && !referenceEvent.fileDataArmada) || isWithErrorAddFileDataArmada) {
    //    $("#checkFileDataArmada").removeClass("hidden")
    //    isError = true
    //} else {
    //    $("#checkFileDataArmada").addClass("hidden")
    //}

    if ((referenceEvent.transportationObligation === TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER && dataArmadaDocumentFiles?.length === 0) || isWithErrorAddFileDataArmada) {
        $("#checkFileDataArmada").removeClass("hidden")
        isError = true
    } else {
        $("#checkFileDataArmada").addClass("hidden")
    }

    //if ((referenceEvent.transportationObligation === TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER && !referenceEvent.fileSuratKuasa) || isWithErrorAddFileSuratKuasa) {
    //    $("#checkFileSuratKuasa").removeClass("hidden")
    //    isError = true
    //} else {
    //    $("#checkFileSuratKuasa").addClass("hidden")
    //}

    if ((referenceEvent.transportationObligation === TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER && suratKuasaDocumentFiles?.length === 0) || isWithErrorAddFileSuratKuasa) {
        $("#checkFileSuratKuasa").removeClass("hidden")
        isError = true
    } else {
        $("#checkFileSuratKuasa").addClass("hidden")
    }

    if ($("#parentTransportationObligation").find(".border-primary-500").length < 1) {
        $("#checkTransportationObligation").removeClass("hidden")
        isError = true
    } else {
        $("#checkTransportationObligation").addClass("hidden")
    }

    if ($("#parentSupportingDelivery").find(".border-primary-500").length < 1) {
        $("#checkSupportingDelivery").removeClass("hidden")
        isError = true
    } else {
        $("#checkSupportingDelivery").addClass("hidden")
    }

    if (referenceEvent.transportationService.length < 1) {
        $("#checkTransportationService").removeClass("hidden")
        isError = true
    } else {
        $("#checkTransportationService").addClass("hidden")
    }

    let transportationObligationText = "By Customer"
    if ($("div[for=transportation_obligation_pttu]").hasClass("border-primary-500")) {
        transportationObligationText = "By PTTU"
    }
    $("#Transportation_Obligation_View").text(transportationObligationText)

    let supportingDeliveryText;

    if ($("div[for=supporting_delivery_pttu]").hasClass("border-primary-500")) {
        supportingDeliveryText = "Unloading by PTTU"
    } else if ($("div[for=supporting_delivery_customer]").hasClass("border-primary-500")) {
        supportingDeliveryText = "Unloading by Customer"
    } else if ($("div[for=supporting_delivery_vendor]").hasClass("border-primary-500")) {
        supportingDeliveryText = "Unloading by Forwarder"
    }
    $("#Supporting_Delivery_View").text(supportingDeliveryText)

    $("#Demobilization_View").text($("#demobilization-yes").is(':checked') && isDemobilization ? 'Yes' : 'No')

    const valTransportObligation = referenceEvent.transportationObligation;
    const valTransportService = referenceEvent.transportationService.join(", ");
    const detailUnits = [];
    const uniqueCombinations = {};

    referenceEvent.selectedMachine.forEach(item => {
        const key = `${item.HeaderID}-${item.RefNo}-${item.RefItemId}`;
        if (!uniqueCombinations[key]) {
            detailUnits.push(item);
            uniqueCombinations[key] = true;
        }
    });
    const formData = new FormData();
    const data = {...referenceEvent.header, SupportingOfDelivery: referenceEvent.supportingOfDelivery};
    for (var name in data) {
        var val = data[name]; // == "null" ? null : dataForm[name];
        if (val !== null && val !== "null") {
            formData.set(name, val);
        }
    }
    formData.set("Transportation", valTransportObligation);

    let filesFormDelivery = [];
    //let fileFormSuratKuasa = null;
    //let fileFormDataArmada = null;
    let fileFormInsurance = null;
    //if (referenceEvent.fileSuratKuasa && !!$("#fileSuratKuasa")
    //    .prop("required")) {
    //    const file = new File([referenceEvent.fileSuratKuasa], referenceEvent.fileSuratKuasa.name)
    //    fileFormSuratKuasa = {
    //        DR_Id: referenceEvent.header.ID,
    //        file,
    //        DocumentType: "Requestor",
    //        DocumentName: "SuratKuasa",
    //        FileName: file.name,
    //    }

    //    fileSuratKuasaSummary.removeFiles();

    //    fileSuratKuasaSummary.addFile(referenceEvent.fileSuratKuasa)
    //} else {
    //    fileFormSuratKuasa = null
    //}

    //if (referenceEvent.fileDataArmada && !!$("#fileDataArmada")
    //    .prop("required")) {
    //    const file = new File([referenceEvent.fileDataArmada], referenceEvent.fileDataArmada.name)
    //    fileFormDataArmada = {
    //        DR_Id: referenceEvent.header.ID,
    //        file,
    //        DocumentType: "Requestor",
    //        DocumentName: "DataArmada",
    //        FileName: file.name,
    //    }

    //    fileDataArmadaSummary.removeFiles();

    //    fileDataArmadaSummary.addFile(referenceEvent.fileDataArmada)
    //} else {
    //    fileFormSuratKuasa = null
    //}

    if (referenceEvent.fileInsurance) {
        const file = new File([referenceEvent.fileInsurance], referenceEvent.fileInsurance.name)
        fileFormInsurance = {
            DR_Id: referenceEvent.header.ID,
            file,
            DocumentType: "Requestor",
            DocumentName: "Insurance",
            FileName: file.name,
        }

        fileInsuranceSummary.removeFiles();

        fileInsuranceSummary.addFile(referenceEvent.fileInsurance)
    } else {
        fileFormInsurance = null
    }

    let isDemob = false;

    if ($('#demobilization-yes').is(':checked') && isDemobilization) {
        isDemob = true
    }

    formData.set("IsDemob", isDemob);
    formData.set("Incoterm", valTransportService);
    formData.set("detailUnits", JSON.stringify(detailUnits));
    if (isError) {
        $('body').scrollTop(0);
        return;
    }

    //if (fileFormSuratKuasa) {
    //    filesFormDelivery.push(fileFormSuratKuasa);
    //}

    //if (fileFormDataArmada) {
    //    filesFormDelivery.push(fileFormDataArmada);
    //}

    if (fileFormInsurance) {
        filesFormDelivery.push(fileFormInsurance);
    }

    let fileSupportingDocumentLocal = [];
    let fileSuratKuasaLocal = [];
    let fileDataArmadaLocal = [];

    if (supportingDocumentFiles?.length > 0 && referenceEvent.files.filter(i => !["SuratKuasa", "DataArmada", "Insurance"].includes(i.DocumentName)).length === 0) {
        supportingDocumentFiles.forEach((doc, i) => {
            let file = doc.file
            if (doc.file instanceof Blob) {
                file = new File([doc.file], doc.file.name)
            }

            const item = {
                DR_Id: referenceEvent.header.ID,
                file,
                DocumentType: "Requestor",
                DocumentName: "SupportingDocument",
                FileName: file.name,
            }

            fileSupportingDocumentLocal.push(item)
        });
    } else {
        fileSupportingDocumentLocal = [...referenceEvent.files.filter(i => !["SuratKuasa", "DataArmada", "Insurance"].includes(i.DocumentName))];
    }


    if (suratKuasaDocumentFiles?.length > 0) {

        suratKuasaDocumentFiles.forEach((doc, i) => {
            let file = doc.file
            if (doc.file instanceof Blob) {
                file = new File([doc.file], doc.file.name)
            }

            const item = {
                DR_Id: referenceEvent.header.ID,
                file,
                DocumentType: "Requestor",
                DocumentName: "SuratKuasa",
                FileName: file.name,
            }

            fileSuratKuasaLocal.push(item)
        });
    } 
    else {
        fileSuratKuasaLocal = [...referenceEvent.files.filter(i => !["SupportingDocument", "DataArmada", "Insurance"].includes(i.DocumentName))];
    }

    if (dataArmadaDocumentFiles?.length > 0) {

        dataArmadaDocumentFiles.forEach((doc, i) => {
            let file = doc.file
            if (doc.file instanceof Blob) {
                file = new File([doc.file], doc.file.name)
            }

            const item = {
                DR_Id: referenceEvent.header.ID,
                file,
                DocumentType: "Requestor",
                DocumentName: "DataArmada",
                FileName: file.name,
            }

            fileDataArmadaLocal.push(item)
        });
    } else {
        fileDataArmadaLocal = [...referenceEvent.files.filter(i => !["SupportingDocument", "SuratKuasa", "Insurance"].includes(i.DocumentName))];
    }

    filesFormDelivery = [
        ...fileSupportingDocumentLocal,
        ...fileSuratKuasaLocal,
        ...fileDataArmadaLocal,
        ...filesFormDelivery,
    ]

    filesFormDelivery.forEach((item, i) => {
        for (const f in item) {
            formData.set(`deliveryRequisitionAttachmentRef.${i}.${f}`, item[f]);
        }
    })

    fileSuratKuasaSummary.removeFiles();
    fileDataArmadaSummary.removeFiles();

    for (const doc of suratKuasaDocumentFiles) {
        fileSuratKuasaSummary.addFile(doc.file)
    }

    for (const doc of dataArmadaDocumentFiles) {
        fileDataArmadaSummary.addFile(doc.file)
    }

    $.ajax({
        type: "POST",
        url: myApp.fullPath + 'DTS/DeliveryRequisitionProccessForm',
        data: formData,
        dataType: "json",
        contentType: false,
        processData: false,
        beforeSend: function () {
            ShowLoading();
        },
        complete: function () {
            HideLoading();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', "Unable insert data", "error");
        }
    }).then(ress => {
        const {result} = ress || {};
        if (result?.ID) {
            transportationServiceSummary([...new Set([...referenceEvent.transportationService]?.map(i => i?.trim()))])
            referenceEvent.header = {
                ...referenceEvent.header,
                ...result
            }

            if (referenceEvent.transportationObligation === TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER) {
                $("#fileForByCustomerSummary").removeClass("hidden")
            } else {

                fileSuratKuasa.removeFiles();
                suratKuasaDocumentFiles.length = 0;

                fileDataArmada.removeFiles();
                dataArmadaDocumentFiles.length = 0;

                fileInsurance.removeFiles();
                $("#fileForByCustomerSummary").addClass("hidden")
            }

            referenceEvent.files = filesFormDelivery;


            if (referenceEvent.cva.status === 1) {

                //let result = `<b>${referenceEvent.cva.data[0]}</b><br><br>`;
                //result += referenceEvent.cva.data.slice(1, -1).join('<br>');
                //result += `<br><br><b>${referenceEvent.cva.data[referenceEvent.cva.data.length - 1]}</b>`;

                $("#cva").html(referenceEvent.cva.data);
            } else {
                const title = document.getElementById('cva-title-form');
                const section = document.getElementById('cva-section-form');

                title.setAttribute('hidden', true);
                section.setAttribute('hidden', true);
            }

            $("#sectionDeliveryTeam").addClass('hidden');
            $("#sectionSupportingDocument").removeClass('hidden');

            hideAlert();

            if (fieldRevise.length > 0) {
                var msg = 'Please revise field '
                var isShowToolTip = false;

                fieldRevise.map(i => {

                    if (i.FieldCode === 'ATT') {
                        $("#step-4")
                            .addClass("text-danger-500")
                            .removeClass("text-primary-500")
                            .children("div:first-child")
                            .addClass("border-danger-500")
                            .removeClass("border-primary-500")
                        $("#timeline-step-4")
                            .addClass("border-primary-500")
                            .removeClass("border-ternary-gray-500")

                        msg += 'Attachment'
                        isShowToolTip = true;
                    }

                });

                if (isShowToolTip) {
                    showTooltipRevise(msg);
                } else {
                    $("#step-4")
                        .addClass("text-primary-500")
                        .removeClass("text-ternary-gray-500")
                        .children("div:first-child")
                        .addClass("border-primary-500")
                        .removeClass("border-ternary-gray-500")
                    $("#timeline-step-4")
                        .addClass("border-primary-500")
                        .removeClass("border-ternary-gray-500")
                }


            } else {
                $("#step-4")
                    .addClass("text-primary-500")
                    .removeClass("text-ternary-gray-500")
                    .children("div:first-child")
                    .addClass("border-primary-500")
                    .removeClass("border-ternary-gray-500")
                $("#timeline-step-4")
                    .addClass("border-primary-500")
                    .removeClass("border-ternary-gray-500")

            }

            
            if (submitStepForm === "summary") {
                backToSection(FORM_STEP.Summary, true);
            }
        }
    })

});

$('form#formSupportingDocument').submit(async (e) => {
    e.preventDefault();

    await GetDataCVA();

    if (isWithErrorAddFile) {
        return;
    }

    fileSupportingDocumentSummary.removeFiles();

    for (const doc of supportingDocumentFiles) {
        fileSupportingDocumentSummary.addFile(doc.file)
    }

    if (referenceEvent.transportationObligation === TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER) {
        $("#fileForByCustomerSummary").removeClass("hidden")
    } else {

        fileSuratKuasa.removeFiles();
        suratKuasaDocumentFiles.length = 0;

        fileDataArmada.removeFiles();
        dataArmadaDocumentFiles.length = 0;

        fileInsurance.removeFiles();
        $("#fileForByCustomerSummary").addClass("hidden")
    }

    $("#notes-summary").val($("#notes").val());
    const formData = new FormData();
    const data = referenceEvent.header;
    for (var name in data) {
        var val = data[name];
        if (val !== null && val !== "null") {
            formData.set(name, val);
        }
    }

    const fileFormSupportingDocument = [
        ...referenceEvent.files.filter(i => ["SuratKuasa", "DataArmada", "Insurance"].includes(i.DocumentName))
    ]

    if (supportingDocumentFiles?.length > 0) {
        supportingDocumentFiles.forEach((doc, i) => {
            let file = doc.file
            if (doc.file instanceof Blob) {
                file = new File([doc.file], doc.file.name)
            }

            const item = {
                DR_Id: referenceEvent.header.ID,
                file,
                DocumentType: "Requestor",
                DocumentName: "SupportingDocument",
                FileName: file.name,
            }

            fileFormSupportingDocument.push(item)
        });
    }

    fileFormSupportingDocument.forEach((item, i) => {
        for (const f in item) {
            formData.set(`deliveryRequisitionAttachmentRef.${i}.${f}`, item[f]);
        }
    })

    if (!formData.has('SDOC')) {
        formData.set('SupportingDocument', null)
    }

    if (!formData.has('SDOC1')) {
        formData.set('SupportingDocument1', null)
    }

    if (!formData.has('SDOC2')) {
        formData.set('SupportingDocument2', null)
    }
    formData.set('RequestNotes', $("#notes").val())
    const detailUnits = [];
    const uniqueCombinations = {};

    referenceEvent.selectedMachine.forEach(item => {
        const key = `${item.HeaderID}-${item.RefNo}-${item.RefItemId}`;
        if (!uniqueCombinations[key]) {
            detailUnits.push(item);
            uniqueCombinations[key] = true;
        }
    });
    formData.set("detailUnits", JSON.stringify(detailUnits));
    $.ajax({
        type: "POST",
        url: myApp.fullPath + 'DTS/DeliveryRequisitionProccessForm',
        data: formData,
        dataType: "json",
        contentType: false,
        processData: false,
        beforeSend: function () {
            ShowLoading();
        },
        complete: function () {
            HideLoading();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', "Unable insert data", "error");
        }
    }).then(ress => {
        const {result} = ress || {};
        if (result?.ID) {
            transportationServiceSummary([...new Set([...referenceEvent.transportationService]?.map(i => i?.trim()))])
            referenceEvent.header = {
                ...referenceEvent.header,
                ...result
            };
           

            if (referenceEvent.cva.status === 1) {

                //const title = document.getElementById('cva-title');
                //const section = document.getElementById('cva-section');

                //title.setAttribute('hidden', false);
                //section.setAttribute('hidden', false);
                $("#cva-sum").html(referenceEvent.cva.data);
                
            } else {
                const title = document.getElementById('cva-title');
                const section = document.getElementById('cva-section');

                title.setAttribute('hidden', true);
                section.setAttribute('hidden', true);
            }

            // overviewTableMachine.clear().rows.add(referenceEvent.selectedMachine.filter(x => x?.Model && x?.Checked === 1).map((x, i) => ({Number: i + 1, ...x}))).draw();
            $("#sectionSupportingDocument").addClass('hidden');
            $("#sectionSummary").removeClass('hidden');
            $("#submitRequestor").removeClass("hidden")

            hideAlert();

            $("#step-5")
                .addClass("text-primary-500")
                .removeClass("text-ternary-gray-500")
                .children("div:first-child")
                .addClass("border-primary-500")
                .removeClass("border-ternary-gray-500")

            $(".editCustomerInfo").removeClass("hidden");
            $("#editMaterialInfo").removeClass("hidden");
            $("#editDeliveryTerm").removeClass("hidden");
            $("#editSupportingDocument").removeClass("hidden");
            $overviewTableMachine.DataTable().destroy();
            $overviewTableMachine.DataTable(
                {
                    columns: [
                        {
                            data: 'Number',
                            className: 'p-2',
                            width: '5%',
                        },
                        {
                            data: 'Unit',
                            className: 'p-2'
                        },
                        ...MATERIAL_INFO_TABLE.MACHINE
                    ],
                    searching: false,
                    paging: false,
                    info: false,
                    data: referenceEvent.selectedMachine.map((a, i) => ({
                        ...a,
                        Number: i + 1,
                        Unit: referenceEvent.header.Unit
                    })),
                }
            );
        }
    })
}); 

$('form#formApprove').submit(async (e) => {

    e.preventDefault();

    //console.log(referenceEvent.fieldRevised);
    //return;

    if (["Reject", "Revise"].includes(submitApprovalType) && !$("#ApproveNote").val()) {
        $("#error-notes-summary").removeClass("hidden")
        return;
    } else {
        $("#error-notes-summary").addClass("hidden")
    }

    if (isRevise) {
        if (referenceEvent.fieldRevised.every(item => item.value === false)) {
            return swal({
                title: "Choose Field Revised!",
                text: `Select the fields that need to be revised.`,
                type: "warning",
                confirmButtonText: `OK`,
            })
        }
    }

    const formData = new FormData();
    formData.set("ID", referenceEvent.header.ID)
    formData.set("KeyCustom", referenceEvent.header.KeyCustom)
    formData.set("formType", "U")
    formData.set("ReqName", referenceEvent.header.ReqName)
    formData.set("ReqID", "")
    formData.set("SalesEmailAdditional", "")
    formData.set("OldCustName", "")
    formData.set("CreateDate", formatDateTimeLocal(formatUpperCase(referenceEvent.header.CreateDate)))
    formData.set("SupportingOfDelivery", referenceEvent.header.SupportingOfDelivery)
    formData.set("Incoterm", referenceEvent.header.Incoterm)
    formData.set("type", submitApprovalType)
    formData.set("RejectNote", $("#ApproveNote").val());
    formData.set("OtherRecipients", $("#MailNonCkb")?.val() ? $("#MailNonCkb")?.val()?.filter(i => i !== '-')?.join(";") : null)
    formData.set("OtherRecipientsComplete", referenceEvent.header?.OtherRecipientsComplete)
    formData.set("ApprovalNotes", $("#ApprovalNotes")?.val() ? $("#ApprovalNotes")?.val() : null)

    referenceEvent.mailCkb.forEach(i => {
        formData.set(i.name, i.value)
    });

    referenceEvent.fieldRevised.forEach(i => {
        formData.set(i.name, i.value)
    });

    let fileFormApproval = []
    fileSupportingDocumentApproval
        .getFiles()
        .map(i => i.file)
        .forEach((doc) => {
            let file = doc
            if (doc instanceof Blob) {
                file = new File([doc], doc.name)
            }

            const item = {
                DR_Id: referenceEvent.header.ID,
                file,
                DocumentType: "Approval",
                DocumentName: "ApprovalDocument",
                FileName: file.name,
                CreatedBy: myApp.userName
            }

            fileFormApproval.push(item)
        });

    fileFormApproval.forEach((item, i) => {
        for (const f in item) {
            formData.set(`deliveryRequisitionAttachmentRef.${i}.${f}`, item[f]);
        }
    })

    $.ajax({
        type: "POST",
        url: myApp.fullPath + 'DTS/DeliveryValidateProccess',
        data: formData,
        dataType: "json",
        contentType: false,
        processData: false,
        beforeSend: function () {
            ShowLoading();
        },
        complete: function () {
            HideLoading();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', "Unable approve data", "error");
        }
    }).then(ress => {
        swal({
            title: "Success",
            text: `Success ${submitApprovalType} No ${referenceEvent.header.KeyCustom}`,
            type: "success",
            confirmButtonText: `OK`,
            html: true
        }, function (isConfirm) {
            if (isConfirm) {
                window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionListAcc');
            }
        })
    })
});

function submitDetailUnit() {
    let modaTransport = null;
    $("#parentModeTransport").find("[for]").each(function () {
        if ($(this).hasClass("border-primary-500")) {
            modaTransport = $($(this).children()?.[0]).val()
        }
    })

    let isError = false
    if (!modaTransport) {
        $("#checkModeTransport").removeClass("hidden")
        isError = true
    } else {
        $("#checkModeTransport").addClass("hidden")
    }

    if (!$("#VesselName")?.val() && [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkVesselName").removeClass("hidden")
        isError = true
    } else {
        $("#checkVesselName").addClass("hidden")
    }

    if (!$("#TruckType")?.val() && [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkTruckType").removeClass("hidden")
        isError = true
    } else {
        $("#checkTruckType").addClass("hidden")
    }

    if (!$("#Pickup_Plan")?.val()) {
        $("#checkPickupPlan").removeClass("hidden")
        isError = true
    } else {
        $("#checkPickupPlan").addClass("hidden")
    }

    if (!$("#Etd").prop("disabled")) {
        if (!$("#Etd")?.val()) {
            $("#checkEtd")
                .removeClass("hidden")
                .text("Input Estimate Time Departure")
            isError = true
        } else {
            if (moment($("#Etd").val()).isBefore(moment($("#Pickup_Plan").val()))) {
                $("#checkEtd")
                    .removeClass("hidden")
                    .text("Estimate Time Departure must be bigger or equal than Pickup Plan")
                isError = true
            } else {
                $("#checkEtd").addClass("hidden")
            }
        }
    }

    if (!$("#Eta").prop("disabled")) {
        if (!$("#Eta")?.val()) {
            $("#checkEta").removeClass("hidden")
            isError = true
        } else {
            if (moment($("#Eta").val()).isBefore(moment($("#Etd").val()))) {
                $("#checkEta")
                    .removeClass("hidden")
                    .text("Estimate Time Arrival must be bigger or equal than Estimate Time Departure")
                isError = true
            } else {
                $("#checkEta").addClass("hidden")
            }
        }
    }

    if (!$("#FreightCost")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT) {
        $("#checkFreightCost").removeClass("hidden")
        isError = true
    } else {
        $("#checkFreightCost").addClass("hidden")
    }

    if (!$("#Forwarder")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT) {
        $("#checkForwarder").removeClass("hidden")
        isError = true
    } else {
        $("#checkForwarder").addClass("hidden")
    }

    if (!$("#PicName")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkPicName").removeClass("hidden")
        isError = true
    } else {
        $("#checkPicName").addClass("hidden")
    }

    if (!$("#PicContact")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkPicContact").removeClass("hidden")
        isError = true
    } else {
        $("#checkPicContact").addClass("hidden")
    }

    if ((!$("#PicEmail")?.val() || !validateEmail($("#PicEmail")?.val())) && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkPicEmail").removeClass("hidden")
            .text(!validateEmail($("#PicEmail")?.val()) ? "Email is not valid" : "Input Pic Email");
        isError = true
    } else {
        $("#checkPicEmail").addClass("hidden")
    }

    if (!$("#VesselText")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkVesselText").removeClass("hidden")
        isError = true
    } else {
        $("#checkVesselText").addClass("hidden")
    }

    if (!$("#PoliceNo")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkPoliceNo").removeClass("hidden")
        isError = true
    } else {
        $("#checkPoliceNo").addClass("hidden")
    }

    if (!$("#DriverName")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkDriverName").removeClass("hidden")
        isError = true
    } else {
        $("#checkDriverName").addClass("hidden")
    }

    if (!$("#DriverHp")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport)) {
        $("#checkDriverHp").removeClass("hidden")
        isError = true
    } else {
        $("#checkDriverHp").addClass("hidden")
    }

    if (!$("#DaNo")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.AIR].includes(referenceEvent.modaTransport)) {
        $("#checkDaNo").removeClass("hidden")
        isError = true
    } else {
        $("#checkDaNo").addClass("hidden")
    }

    if (!$("#SioNumber")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport)) {
        $("#checkSioNumber").removeClass("hidden")
        isError = true
    } else {
        $("#checkSioNumber").addClass("hidden")
    }

    if (!$("#SioDate")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport)) {
        $("#checkSioDate").removeClass("hidden")
        isError = true
    } else {
        $("#checkSioDate").addClass("hidden")
    }

    if (!$("#OperatorName")?.val() && referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT && [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport)) {
        $("#checkOperatorName").removeClass("hidden")
        isError = true
    } else {
        $("#checkOperatorName").addClass("hidden")
    }

    if (isError) return;

    let $applyTo = $("#ApplyTo").val();

    let detail = [];

    if ($applyTo?.includes('all')) {
        referenceEvent.selectedMachine.forEach((ref) => {
            detail.push({
                ...ref,
                VeselName: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#VesselName")?.val() : null,
                TruckType: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#TruckType")?.val() : null,
                ModaTransport: modaTransport,
                PickUpPlan: $("#Pickup_Plan").val(),
                EstTimeDeparture: $("#Etd").val(),
                EstTimeArrival: $("#Eta").val(),
                FreightCost: referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT ? $("#FreightCost").val()?.replace(/\./g, "") : referenceEvent.detailUnit.FreightCost,
                Checked: true,
                VendorId: $("#Forwarder").val(),
                VendorName: $("#Forwarder").select2("data")?.[0]?.text,
                PICName: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PicName").val() : null,
                PICHp: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PicContact").val() : null,
                PicEmail: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PicEmail").val() : null,
                VesselText: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#VesselText").val() : null,
                VeselNoPolice: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PoliceNo").val() : null,
                DriverName: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#DriverName").val() : null,
                DriverHp: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#DriverHp").val() : null,
                DANo: [MODE_TRANSPORT_TYPE.AIR].includes(referenceEvent.modaTransport) ? $("#DaNo").val() : null,
                SIONumber: [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport) ? $("#SioNumber").val() : null,
                SIODate: [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport) ? $("#SioDate").val() : null,
                OperatorName: [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport) ? $("#OperatorName").val() : null,
            })
        })
    } else {
        $applyTo?.forEach((v) => {
            const ref = referenceEvent.selectedMachine.find(i => i.Number.toString() === v);

            detail.push({
                ...ref,
                VeselName: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#VesselName")?.val() : null,
                TruckType: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#TruckType")?.val() : null,
                ModaTransport: modaTransport,
                PickUpPlan: $("#Pickup_Plan").val(),
                EstTimeDeparture: $("#Etd").val(),
                EstTimeArrival: $("#Eta").val(),
                FreightCost: referenceEvent.formType === FORM_TYPE.APPROVAL_SUBMIT ? $("#FreightCost").val()?.replace(/\./g, "") : referenceEvent.detailUnit.FreightCost,
                Checked: true,
                VendorId: $("#Forwarder").val(),
                VendorName: $("#Forwarder").select2("data")?.[0]?.text,
                PICName: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PicName").val() : null,
                PICHp: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PicContact").val() : null,
                PicEmail: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PicEmail").val() : null,
                VesselText: [MODE_TRANSPORT_TYPE.SEA, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#VesselText").val() : null,
                VeselNoPolice: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#PoliceNo").val() : null,
                DriverName: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#DriverName").val() : null,
                DriverHp: [MODE_TRANSPORT_TYPE.LAND, MODE_TRANSPORT_TYPE.FERRY].includes(referenceEvent.modaTransport) ? $("#DriverHp").val() : null,
                DANo: [MODE_TRANSPORT_TYPE.AIR].includes(referenceEvent.modaTransport) ? $("#DaNo").val() : null,
                SIONumber: [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport) ? $("#SioNumber").val() : null,
                SIODate: [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport) ? $("#SioDate").val() : null,
                OperatorName: [MODE_TRANSPORT_TYPE.DRIVE].includes(referenceEvent.modaTransport) ? $("#OperatorName").val() : null,
            })
        })
    }

    const payload = {
        ...referenceEvent.header,
        detailUnits: detail
    };

    POSTService.RetrieveData({
        type: "POST",
        data: payload,
        url: myApp.fullPath + 'DTS/DeliveryRequisitionUnitUpdate',
        dataType: "json",
        contentType: false,
        processData: false,
    }).then(ress => {
        if (ress.status === 0) {
            console.log(ress, 'ini ress')

            swal({
                title: "Success",
                text: "Success update material info",
                type: "success",
                confirmButtonText: `OK`,
                html: true
            }, function (isConfirm) {
                if (isConfirm) {
                    let newDetail = [...referenceEvent.selectedMachine].filter(i => !$applyTo.includes(i.Number.toString()));
                    newDetail = [...newDetail, ...detail]

                    if ($applyTo.includes("all")) {
                        newDetail = [...detail];
                    }

                    materialInfoTableApproval(newDetail.map((d, i) => ({
                        ...d,
                        Number: i + 1,
                        VendorName: d.VendorName || '-',
                        Ddp: d.Ddp || '-',
                        ShipmentRoute: d.ShipmentRoute || '-',
                        ModaTransport: d.ModaTransport || '-',
                        ActualCost: ress.Detail.filter(e => e.SerialNumber === d.SerialNumber).map(e => e.ActualCost)[0] || null,
                        VarianceCost: ress.Detail.filter(e => e.SerialNumber === d.SerialNumber).map(e => e.VarianceCost)[0] || null,
                        PercentageVariance: ress.Detail.filter(e => e.SerialNumber === d.SerialNumber).map(e => e.PercentageVariance)[0] || null,
                        StandardCost: ress.Detail.filter(e => e.SerialNumber === d.SerialNumber).map(e => e.StandardCost)[0] || null,
                        isRowSelected: false
                    })))
                    $("#editMaterialPerRow").hide();
                }
            })
        }
    })
}

function transportationServiceSummary(transService) {
    $("#transportationServiceSummary").empty();

    for (const transServiceKey of transService) {
        if (transServiceKey === TRANSPORTATION_SERVICE_TYPE.ON_TRUCK) {
            const onTruck = $("#optionOnTruck").html()
            $("#transportationServiceSummary")
                .append($('<div class="flex flex-col gap-2 w-16 md:w-20 lg:w-24">' + onTruck + '</div>'))
        }

        if (transServiceKey === TRANSPORTATION_SERVICE_TYPE.ON_BOARD) {
            const optionOnBoard = $("#optionOnBoard").html()
            $("#transportationServiceSummary")
                .append($('<div class="flex flex-col gap-2 w-16 md:w-20 lg:w-24">' + optionOnBoard + '</div>'))
        }

        if (transServiceKey === TRANSPORTATION_SERVICE_TYPE.ON_GROUND) {
            const optionOnGround = $("#optionOnGround").html()
            $("#transportationServiceSummary")
                .append($('<div class="flex flex-col gap-2 w-16 md:w-20 lg:w-24">' + optionOnGround + '</div>'))
        }

        if (transServiceKey === TRANSPORTATION_SERVICE_TYPE.ONTO_PONDATION) {
            const optionOnPondation = $("#optionOnPondation").html()
            $("#transportationServiceSummary")
                .append($('<div class="flex flex-col gap-2 w-16 md:w-20 lg:w-24">' + optionOnPondation + '</div>'))
        }

        if (transServiceKey === TRANSPORTATION_SERVICE_TYPE.ONTO_CONTAINER) {
            const optionOnContainer = $("#optionOnContainer").html()
            $("#transportationServiceSummary")
                .append($('<div class="flex flex-col gap-2 w-16 md:w-20 lg:w-24">' + optionOnContainer + '</div>'))
        }
    }
}

function transportationObligation(type, autoTickFromSOD = true) {
    if (type === TRANSPORTATION_OBLIGATION_TYPE.PTTU) {
        $("div[for=transportation_obligation_pttu]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("font-bold")

        $("div[for=transportation_obligation_customer]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("font-bold")

        $("#fileForByCustomer")
            .addClass("hidden")
            .hide()
        $("#fileSuratKuasa")
            .prop("required", false)
        $("#fileDataArmada")
            .prop("required", false)
        referenceEvent.transportationObligation = TRANSPORTATION_OBLIGATION_TYPE.PTTU

        //referenceEvent.fileDataArmada = null;
        //referenceEvent.fileSuratKuasa = null;
        dataArmadaDocumentFiles.length = 0;
        fileDataArmada.removeFiles();

        suratKuasaDocumentFiles.length = 0;
        fileSuratKuasa.removeFiles();

        referenceEvent.fileInsurance = null;
        fileInsurance.removeFiles();

        if (autoTickFromSOD) {
            supportingOfDelivery("UNLOADING BY PTTU", true)
        }


    } else {
        $("div[for=transportation_obligation_customer]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("font-bold")

        $("div[for=transportation_obligation_pttu]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("font-bold")

        $("#fileForByCustomer")
            .removeClass("hidden")
            .show()

        $("#fileSuratKuasa")
            .prop("required", true)
        $("#fileDataArmada")
            .prop("required", true)
        referenceEvent.transportationObligation = TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER

        if (autoTickFromSOD) {
            supportingOfDelivery("UNLOADING BY CUSTOMER", true)
        }
    }
}

function supportingOfDelivery(type, setTransportationService = true) {

    referenceEvent.supportingOfDelivery = type;

    if (type === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_CUSTOMER) {
        $("div[for=supporting_delivery_customer]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=supporting_delivery_pttu]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("div[for=supporting_delivery_vendor]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        // Checkbox for Transportation Service
        if (setTransportationService) {
            referenceEvent.transportationService = []

            if (referenceEvent.formType === 'AS' || referenceEvent.formType === 'U' || referenceEvent.formType === 'I' || referenceEvent.formType === null) {
                $("div[for=transportation_service_on_truck]")
                    .removeClass("bg-zinc-400/50 border-2 border-zinc-500/50")
                    .addClass("bg-primary-500/20")
                    .addClass("border-2 border-primary-500")
                    .addClass("bg-zinc-100")
                    .siblings("span")
                    .addClass("text-black")
                    .removeClass("text-gray-400 text-gray-400/40")

                transportationService(TRANSPORTATION_SERVICE_TYPE.ON_TRUCK, true);
                //transportationObligation(TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER, false);
            } else {
                $("div[for=transportation_service_on_truck]")
                    .removeClass("bg-zinc-400/50")
                    .removeClass("border-2")
                    .removeClass("border-zinc-500/50")
                    .addClass("bg-zinc-100")
                    .siblings("span")
                    .addClass("text-black")
                    .removeClass("text-gray-400 text-gray-400/40")
            }
           
        }

        $("div[for=transportation_service_on_board]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")

        $("div[for=transportation_service_on_ground]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")

        $("div[for=transportation_service_onto_pondation]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")

        $("div[for=transportation_service_onto_container]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")
    } else if (type === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_PTTU) {
        $("div[for=supporting_delivery_pttu]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=supporting_delivery_customer]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("div[for=supporting_delivery_vendor]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        // Checkbox for Transportation Service
        if (setTransportationService) {
            referenceEvent.transportationService = []

            if (referenceEvent.formType === 'AS' || referenceEvent.formType === 'U' || referenceEvent.formType === 'I' || referenceEvent.formType === null) {

                $("div[for=transportation_service_on_ground]")
                    .removeClass("bg-zinc-400/50 border-2 border-zinc-500/50")
                    .addClass("bg-primary-500/20")
                    .addClass("border-2 border-primary-500")
                    .addClass("bg-zinc-100")
                    .siblings("span")
                    .addClass("text-black")
                    .removeClass("text-gray-400 text-gray-400/40")

                transportationService(TRANSPORTATION_SERVICE_TYPE.ON_GROUND, true);
                //transportationObligation(TRANSPORTATION_OBLIGATION_TYPE.PTTU, false);
                
            } else {
                $("div[for=transportation_service_on_ground]")
                    .removeClass("bg-zinc-400/50 border-2 border-zinc-500/50")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")
                    .siblings("span")
                    .addClass("text-black")
                    .removeClass("text-gray-400 text-gray-400/40")
            }

            
        }
        $("div[for=transportation_service_on_board]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")

        $("div[for=transportation_service_on_truck]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")

        $("div[for=transportation_service_onto_pondation]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")

        $("div[for=transportation_service_onto_container]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")
    } else {
        $("div[for=supporting_delivery_vendor]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=supporting_delivery_customer]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("div[for=supporting_delivery_pttu]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        // Checkbox for Transportation Service
        if (setTransportationService) {
            referenceEvent.transportationService = []
            $("div[for=transportation_service_onto_container]")
                .removeClass("bg-zinc-400/50 border-2 border-zinc-500/50")
                .addClass("bg-zinc-100")
                .siblings("span")
                .addClass("text-black")
                .removeClass("text-gray-400 text-gray-400/40")

            $("div[for=transportation_service_on_board]")
                .removeClass("bg-zinc-400/50 border-2 border-zinc-500/50")
                .addClass("bg-zinc-100")
                .siblings("span")
                .addClass("text-black")
                .removeClass("text-gray-400 text-gray-400/40")

            $("div[for=transportation_service_on_ground]")
                .removeClass("bg-zinc-400/50 border-2 border-zinc-500/50")
                .addClass("bg-zinc-100")
                .removeClass("bg-primary-500/20")
                .siblings("span")
                .addClass("text-black")
                .removeClass("text-gray-400 text-gray-400/40")

            $("div[for=transportation_service_onto_pondation]")
                .removeClass("bg-zinc-400/50 border-2 border-zinc-500/50")
                .addClass("bg-zinc-100")
                .siblings("span")
                .addClass("text-black")
                .removeClass("text-gray-400 text-gray-400/40")

            //transportationObligation(TRANSPORTATION_OBLIGATION_TYPE.PTTU, false);
        }
        $("div[for=transportation_service_on_truck]")
            .removeClass("border-primary-500")
            .removeClass("border-2")
            .removeClass("bg-primary-500/20")
            .removeClass("bg-zinc-100")
            .addClass("bg-zinc-400/50")
            .addClass("border-2")
            .addClass("border-zinc-500/50")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400/40")
    }
}

function transportationServiceOnLoad(type) {
    const transportation_service_on_truck = $("div[for=transportation_service_on_truck]"),
        transportation_service_on_ground = $("div[for=transportation_service_on_ground]"),
        transportation_service_on_board = $("div[for=transportation_service_on_board]"),
        transportation_service_onto_container = $("div[for=transportation_service_onto_container]"),
        transportation_service_onto_pondation = $("div[for=transportation_service_onto_pondation]")

    if (type === TRANSPORTATION_SERVICE_TYPE.ON_TRUCK) {
        $("div[for=transportation_service_on_truck]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .removeClass("bg-zinc-100")

        referenceEvent.transportationService = [...referenceEvent.transportationService, type]
    } else if (type === TRANSPORTATION_SERVICE_TYPE.ON_GROUND) {
        $("div[for=transportation_service_on_ground]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .removeClass("bg-zinc-100")

        referenceEvent.transportationService = [...referenceEvent.transportationService, type]
    } else if (type === TRANSPORTATION_SERVICE_TYPE.ON_BOARD) {
        $("div[for=transportation_service_on_board]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .removeClass("bg-zinc-100")

        referenceEvent.transportationService = [...referenceEvent.transportationService, type]
    } else if (type === TRANSPORTATION_SERVICE_TYPE.ONTO_PONDATION) {
        $("div[for=transportation_service_onto_pondation]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .removeClass("bg-zinc-100")

        referenceEvent.transportationService = [...referenceEvent.transportationService, type]
    } else if (type === TRANSPORTATION_SERVICE_TYPE.ONTO_CONTAINER) {
        $("div[for=transportation_service_onto_container]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .removeClass("bg-zinc-100")

        referenceEvent.transportationService = [...referenceEvent.transportationService, type]
    }
}

function transportationService(type, isClick = false) {
    const transportation_service_on_truck = $("div[for=transportation_service_on_truck]"),
        transportation_service_on_ground = $("div[for=transportation_service_on_ground]"),
        transportation_service_on_board = $("div[for=transportation_service_on_board]"),
        transportation_service_onto_container = $("div[for=transportation_service_onto_container]"),
        transportation_service_onto_pondation = $("div[for=transportation_service_onto_pondation]")

    if (type === TRANSPORTATION_SERVICE_TYPE.ON_TRUCK) {
        if (
            $("div[for=supporting_delivery_customer]")
                .hasClass("border-primary-500")
        ) {
            if (
                transportation_service_on_truck
                    .hasClass("border-primary-500") && !isClick
            ) {
                $("div[for=transportation_service_on_truck]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [...referenceEvent.transportationService.filter(i => i !== type)]

            } else {
                $("div[for=transportation_service_on_truck]")
                    .addClass("border-primary-500 border-2 bg-primary-500/20")
                referenceEvent.transportationService = [type]
            }
        }
    } else if (type === TRANSPORTATION_SERVICE_TYPE.ON_GROUND) {
        if (
            $("div[for=supporting_delivery_pttu]")
                .hasClass("border-primary-500") ||
            $("div[for=supporting_delivery_vendor]")
                .hasClass("border-primary-500")
        ) {
            if (
                transportation_service_on_ground
                    .hasClass("border-primary-500") && !isClick
            ) {
                $("div[for=transportation_service_on_ground]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_board]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_pondation]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_container]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [...referenceEvent.transportationService.filter(i => i !== type)]
            } else {
                $("div[for=transportation_service_on_ground]")
                    .addClass("border-primary-500 border-2 bg-primary-500/20")

                $("div[for=transportation_service_on_board]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_pondation]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_container]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")
                referenceEvent.transportationService = [type]
            }
        }
    } else if (type === TRANSPORTATION_SERVICE_TYPE.ON_BOARD) {
        if (
            $("div[for=supporting_delivery_vendor]")
                .hasClass("border-primary-500")
        ) {
            if (
                transportation_service_on_board
                    .hasClass("border-primary-500") && !isClick
            ) {
                $("div[for=transportation_service_on_board]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_ground]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_pondation]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_container]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [...referenceEvent.transportationService.filter(i => i !== type)]

            } else {
                $("div[for=transportation_service_on_board]")
                    .addClass("border-primary-500 border-2 bg-primary-500/20")

                $("div[for=transportation_service_on_ground]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_pondation]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_container]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [type]
            }
        }
    } else if (type === TRANSPORTATION_SERVICE_TYPE.ONTO_PONDATION) {
        if (
            $("div[for=supporting_delivery_vendor]")
                .hasClass("border-primary-500")
        ) {
            if (
                transportation_service_onto_pondation
                    .hasClass("border-primary-500") && !isClick
            ) {
                $("div[for=transportation_service_onto_pondation]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_ground]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_board]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_container]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [...referenceEvent.transportationService.filter(i => i !== type)]

            } else {
                $("div[for=transportation_service_onto_pondation]")
                    .addClass("border-primary-500 border-2 bg-primary-500/20")

                $("div[for=transportation_service_on_ground]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_board]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_container]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [type]
            }
        }
    } else {
        if (
            $("div[for=supporting_delivery_vendor]")
                .hasClass("border-primary-500")
        ) {
            if (
                transportation_service_onto_container
                    .hasClass("border-primary-500") && !isClick
            ) {
                $("div[for=transportation_service_onto_container]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_ground]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_board]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_pondation]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [...referenceEvent.transportationService.filter(i => i !== type)]
            } else {
                $("div[for=transportation_service_onto_container]")
                    .addClass("border-primary-500 border-2 bg-primary-500/20")

                $("div[for=transportation_service_on_ground]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_on_board]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                $("div[for=transportation_service_onto_pondation]")
                    .removeClass("border-primary-500")
                    .removeClass("border-2")
                    .removeClass("bg-primary-500/20")
                    .addClass("bg-zinc-100")

                referenceEvent.transportationService = [type]
            }
        }
    }
}

function modeTransport(type, isSetter = false) {
    if (![FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_APPROVE].includes(referenceEvent.formType) && !isSetter) {
        return;
    }

    if (!type || type === '-') {
        $("div[for=mode_transport_sea_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_land]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_air_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_ferry]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_driven]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("#VesselInput").addClass("hidden")
        $("#TruckInput").addClass("hidden")
        $("#PicNameInput").addClass("hidden")
        $("#PicContactInput").addClass("hidden")
        $("#PicEmailInput").addClass("hidden")
        $("#VesselTextInput").addClass("hidden")
        $("#PoliceNoInput").addClass("hidden")
        $("#DriverNameInput").addClass("hidden")
        $("#DriverHpInput").addClass("hidden")
        $("#DaNoInput").addClass("hidden")
        $("#SioNumberInput").addClass("hidden")
        $("#SioDateInput").addClass("hidden")
        $("#OperatorNameInput").addClass("hidden")
    }

    $("#checkVesselName").addClass("hidden")
    $("#checkTruckType").addClass("hidden")
    $("#checkPickupPlan").addClass("hidden")
    $("#checkEtd").addClass("hidden")
    $("#checkEta").addClass("hidden")
    $("#checkFreightCost").addClass("hidden")
    $("#checkForwarder").addClass("hidden")
    $("#checkPicName").addClass("hidden")
    $("#checkPicContact").addClass("hidden")
    $("#checkVesselText").addClass("hidden")
    $("#checkPoliceNo").addClass("hidden")
    $("#checkDriverName").addClass("hidden")
    $("#checkDriverHp").addClass("hidden")
    $("#checkDaNo").addClass("hidden")
    $("#checkSioNumber").addClass("hidden")
    $("#checkSioDate").addClass("hidden")
    $("#checkOperatorName").addClass("hidden")

    referenceEvent.modaTransport = type;
    if (type === MODE_TRANSPORT_TYPE.SEA) {
        $("div[for=mode_transport_sea_freight]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=mode_transport_land]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_air_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_ferry]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_driven]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("#VesselInput").removeClass("hidden")
        $("#TruckInput").addClass("hidden").val(null)

        if ([FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_VIEW].includes(referenceEvent.formType)) {
            $("#PicNameInput").removeClass("hidden")
            $("#PicContactInput").removeClass("hidden")
            $("#PicEmailInput").removeClass("hidden")
            $("#VesselTextInput").removeClass("hidden")
            $("#PoliceNoInput").addClass("hidden")
            $("#DriverNameInput").addClass("hidden")
            $("#DriverHpInput").addClass("hidden")

            $("#DaNoInput").addClass("hidden")

            $("#SioNumberInput").addClass("hidden")
            $("#SioDateInput").addClass("hidden")
            $("#OperatorNameInput").addClass("hidden")
        }
    } else if (type === MODE_TRANSPORT_TYPE.LAND) {
        $("div[for=mode_transport_land]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=mode_transport_sea_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_air_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_ferry]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_driven]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("#TruckInput").removeClass("hidden")
        $("#VesselInput").addClass("hidden").val(null)

        if ([FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_VIEW].includes(referenceEvent.formType)) {
            $("#PicNameInput").addClass("hidden")
            $("#PicContactInput").addClass("hidden")
            $("#PicEmailInput").addClass("hidden")
            $("#VesselTextInput").addClass("hidden")
            $("#PoliceNoInput").removeClass("hidden")
            $("#DriverNameInput").removeClass("hidden")
            $("#DriverHpInput").removeClass("hidden")

            $("#DaNoInput").addClass("hidden")

            $("#SioNumberInput").addClass("hidden")
            $("#SioDateInput").addClass("hidden")
            $("#OperatorNameInput").addClass("hidden")
        }
    } else if (type === MODE_TRANSPORT_TYPE.AIR) {
        $("div[for=mode_transport_air_freight]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=mode_transport_sea_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_land]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_ferry]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_driven]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("#TruckInput").addClass("hidden").val(null)
        $("#VesselInput").addClass("hidden").val(null)

        if ([FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_VIEW].includes(referenceEvent.formType)) {
            $("#PicNameInput").addClass("hidden")
            $("#PicContactInput").addClass("hidden")
            $("#PicEmailInput").addClass("hidden")
            $("#VesselTextInput").addClass("hidden")
            $("#PoliceNoInput").addClass("hidden")
            $("#DriverNameInput").addClass("hidden")
            $("#DriverHpInput").addClass("hidden")

            $("#DaNoInput").removeClass("hidden")

            $("#SioNumberInput").addClass("hidden")
            $("#SioDateInput").addClass("hidden")
            $("#OperatorNameInput").addClass("hidden")
        }
    } else if (type === MODE_TRANSPORT_TYPE.FERRY) {
        $("div[for=mode_transport_ferry]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=mode_transport_sea_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_land]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_air_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
        $("div[for=mode_transport_driven]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("#TruckInput").removeClass("hidden")
        $("#VesselInput").removeClass("hidden")

        if ([FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_VIEW].includes(referenceEvent.formType)) {
            $("#PicNameInput").removeClass("hidden")
            $("#PicContactInput").removeClass("hidden")
            $("#PicEmailInput").removeClass("hidden")
            $("#VesselTextInput").removeClass("hidden")
            $("#PoliceNoInput").removeClass("hidden")
            $("#DriverNameInput").removeClass("hidden")
            $("#DriverHpInput").removeClass("hidden")

            $("#DaNoInput").addClass("hidden")

            $("#SioNumberInput").addClass("hidden")
            $("#SioDateInput").addClass("hidden")
            $("#OperatorNameInput").addClass("hidden")
        }
    } else if (type === MODE_TRANSPORT_TYPE.DRIVE) {
        $("div[for=mode_transport_driven]")
            .addClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .addClass("text-black")
            .removeClass("text-gray-400")

        $("div[for=mode_transport_sea_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_land]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_air_freight]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")
        $("div[for=mode_transport_ferry]")
            .removeClass("border-primary-500 border-2 bg-primary-500/20")
            .siblings("span")
            .removeClass("text-black")
            .addClass("text-gray-400")

        $("#TruckInput").addClass("hidden").val(null)
        $("#VesselInput").addClass("hidden").val(null)

        if ([FORM_TYPE.APPROVAL_SUBMIT, FORM_TYPE.APPROVAL_VIEW].includes(referenceEvent.formType)) {
            $("#PicNameInput").addClass("hidden")
            $("#PicContactInput").addClass("hidden")
            $("#PicEmailInput").addClass("hidden")
            $("#VesselTextInput").addClass("hidden")
            $("#PoliceNoInput").addClass("hidden")
            $("#DriverNameInput").addClass("hidden")
            $("#DriverHpInput").addClass("hidden")

            $("#DaNoInput").addClass("hidden")

            $("#SioNumberInput").removeClass("hidden")
            $("#SioDateInput").removeClass("hidden")
            $("#OperatorNameInput").removeClass("hidden")
        }
    }
}

function backToSection(section, isWithSummary = false) {
    isShowButtonSummary = isWithSummary;

    if (section === FORM_STEP.CustomerRequest) {
        $("#sectionCustomerRequest").removeClass('hidden');
        $("#sectionMaterialInfo").addClass('hidden');
        $("#sectionSummary").addClass('hidden');

        if (isShowButtonSummary) {
            $("#toSummaryCustomerRequest").removeClass("hidden");
        }
    } else if (section === FORM_STEP.MaterialInfo) {
        $("#sectionMaterialInfo").removeClass('hidden');
        $("#sectionDeliveryTeam").addClass('hidden');
        $("#sectionSummary").addClass('hidden');

        if (isShowButtonSummary) {
            $("#toSummaryMaterialInfo").removeClass("hidden");
        }
    } else if (section === FORM_STEP.DeliveryTerm) {
        $("#sectionDeliveryTeam").removeClass('hidden');
        $("#sectionSupportingDocument").addClass('hidden');
        $("#sectionSummary").addClass('hidden');

        if (isShowButtonSummary) {
            $("#toSummaryDeliveryTeam").removeClass("hidden");
        }
    } else if (section === FORM_STEP.SupportingDocument) {
        $("#sectionSupportingDocument").removeClass('hidden');
        $("#sectionSummary").addClass('hidden');
    } else {
        $("#sectionCustomerRequest").addClass('hidden');
        $("#sectionMaterialInfo").addClass('hidden');
        $("#sectionSupportingDocument").addClass('hidden');
        $("#sectionDeliveryTeam").addClass('hidden');
        $("#sectionSummary").removeClass('hidden');
    }

    for (let i = parseInt(FORM_STEP_COUNTER[section]) + 1; i <= 5; i++) {

        $(`#step-${i}`)
            .removeClass("text-primary-500")
            .addClass("text-ternary-gray-500")
            .children("div:first-child")
            .removeClass("border-primary-500")
            .addClass("border-ternary-gray-500")
        $(`#timeline-step-${i}`)
            .removeClass("border-primary-500")
            .addClass("border-ternary-gray-500")
    }

    if (section === FORM_STEP.Summary) {
        $("#step-2")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#timeline-step-2")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#step-3")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#timeline-step-3")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#step-4")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#timeline-step-4")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
        $("#step-5")
            .addClass("text-primary-500")
            .removeClass("text-ternary-gray-500")
            .children("div:first-child")
            .addClass("border-primary-500")
            .removeClass("border-ternary-gray-500")
    }
}

const bytesToSize = bytes => {
    const sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
    if (bytes === 0) return 'n/a';
    const i = parseInt(
        Math.floor(Math.log(Math.abs(bytes)) / Math.log(1024)),
        10,
    );
    if (i === 0) return `${bytes} ${sizes[i]}`;
    return `${(bytes / 1024 ** i).toFixed(1)} ${sizes[i]}`;
};

$(function () {
    const urlParams = getUrlParameter();
    if (!isObjectEmpty(urlParams)) {
        const {ID, formType = "V"} = urlParams;
        getDRDetails(ID, formType).catch((e) => console.log(e));
    }
    // $overviewTableMachine.hide();
    $("#Sales_1_Name_Id").select2({
        placeholder: 'Nama sales yang meminta pengiriman',
        minimumInputLength: 3,
        dropdownParent: $("#Sales_1_Name_Id_Select"),
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployee',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.UserID;
                    obj.text = obj.FullName;
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
    $('#Sales_1_Name_Id').on('select2:select', function (e) {
        var data = e.params.data;
        $("div[for=Sales1ID]").hide();
        $("input[name=Sales1Name]").val(data.FullName);
        $("input[name=Sales1Hp]").val(data.Phone);
    });
    $("#Sales_2_Name_Id").select2({
        placeholder: 'Nama Atasan Sales yang Meminta Pengiriman (ASM Level)',
        minimumInputLength: 3,
        dropdownParent: $("#Sales_2_Name_Id_Select"),
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployee',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.UserID;
                    obj.text = obj.FullName;
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
    $('#Sales_2_Name_Id').on('select2:select', function (e) {
        var data = e.params.data;
        $("div[for=Sales1ID]").hide();
        $("input[name=Sales1Name]").val(data.FullName);
        $("input[name=Sales1Hp]").val(data.Phone);
    });
    $("#Customer_Name_Id").select2({
        placeholder: 'Nama perusahaan Customer',
        minimumInputLength: 3,
        dropdownParent: $("#Customer_Name_Id_Select"),
        ajax: {
            url: myApp.root + 'DTS/getMasterCustomer',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.Customer_ID_SAP;
                    obj.text = obj.Customer_Full_Name;
                    return obj;
                });
                return {
                    results: newData
                };
            }
        }
    });
    $('#Customer_Name_Id').on('select2:select', function (e) {
        var data = e.params.data;
        $("div[for=Sales1ID]").hide();
        $("input[name=Sales1Name]").val(data.FullName);
        $("input[name=Sales1Hp]").val(data.Phone);
    });

    $("#Province_Id").select2({
        placeholder: 'Select Provinsi',
        allowClear: true,
        /*dropdownParent: $("#Province_Id_Select"),*/
        dropdownParent: $("body"),
        dropdownPosition: 'below',
        ajax: {
            url: myApp.root + 'DTS/getMasterProvince',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.ProvinsiId;
                    obj.text = obj.ProvinsiName?.toUpperCase();
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    });

    $('#Province_Id')
        .on('select2:select', function (e) {
            $("#District_Id")
                .removeAttr("disabled")
                .val(null)
                .trigger("change")
            $("#Sub_District_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
            $("#checkProvince").addClass("hidden")
        })
        .on('select2:unselect', function (e) {
            $("#District_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
            $("#Sub_District_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
        })

    $("#District_Id").select2({
        placeholder: 'Select Kabupaten',
        allowClear: true,
        ajax: {
            url: myApp.root + 'DTS/getMasterDistrict',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    provinsiid: $('#Province_Id').val(),
                    type: 'public'
                };

                return query;
            },
            processResults: function (data) {

                var newData = $.map(data, function (obj) {
                    obj.id = obj.KabupatenId;
                    obj.text = obj.KabupatenName?.toUpperCase();
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    });
    $('#District_Id')
        .on('select2:select', function (e) {
            $("#Sub_District_Id")
                .removeAttr("disabled")
                .val(null)
                .trigger("change")
            $("#checkDistrict").addClass("hidden")
        })
        .on('select2:unselect', function (e) {
            $("#Sub_District_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
        })

    $("#Sub_District_Id").select2({

        placeholder: 'Select Kecamatan',
        allowClear: true,
        width: '100%',
        ajax: {
            url: myApp.root + 'DTS/getMasterSubDistrict',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    districtid: $('#District_Id').val(),
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.KecamatanId;
                    obj.text = obj.KecamatanName?.toUpperCase();
                    return obj;
                });
                return {
                    results: newData
                };
            },
            cache: true
        }
    });
    $('#Sub_District_Id').on('select2:select', function (e) {
        $("#checkSubDistrict").addClass("hidden")
    });

    $("#Area_Coverage_Id").select2({
        placeholder: 'Area PT. Trakindo Utama',
        width: 'auto !important',
        ajax: {
            url: myApp.root + 'DTS/GetMasterDivisionName',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    obj.id = obj.LocationName + '_' + obj.DivisionName;
                    obj.text = obj.LocationName?.toUpperCase();
                    return obj;
                });
                return {
                    results: newData
                };
            },
        },
        templateResult: function (obj) {
            return $('<span class="flex flex-col w-full"><p>Location - ' + obj.LocationName?.toUpperCase() + '</p> <p>Division - ' + obj.DivisionName?.toUpperCase() + '</p></span>')
        },
        templateSelection: function (data) {
            return data.text
        },
        escapeMarkup: function (markup) {
            return markup;
        },
    });
    $('#Area_Coverage_Id')
        .on('select2:select', function (e) {
            $branchManagerSelect = $("#Branch_Manager_Id")
            $branchManagerSelect.removeAttr("disabled")
            $branchManagerSelect.val(null).trigger("change")
            $branchManagerSelect.select2('data', null)

            $ppsrSelect = $("#Ppsr_Id")
            $ppsrSelect.removeAttr("disabled")
            $ppsrSelect.val(null).trigger("change")
            $ppsrSelect.select2('data', null)

            $pssrSelect = $("#Pssr_Id")
            $pssrSelect.removeAttr("disabled")
            $pssrSelect.val(null).trigger("change")
            $pssrSelect.select2('data', null)

            $scc = $("#Scc_Id")
            $scc.removeAttr("disabled")
            $scc.val(null).trigger("change")
            $scc.select2('data', null)

            $service = $("#Service_Id")
            $service.removeAttr("disabled")
            $service.val(null).trigger("change")
            $service.select2('data', null)
        })
        .on('select2:unselect', function (e) {
            $("#Branch_Manager_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
            $("#Pssr_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
            $("#Scc_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
            $("#Service_Id")
                .val(null)
                .trigger("change")
                .attr("disabled", "disabled")
        })

    $("#Branch_Manager_Id").select2({
        placeholder: 'Nama Branch Manager yang Bertanggung jawab terhadap penerimaan Unit di tujuan',
        width: 'auto !important',
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployeeBranchManager',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    location: $('#Area_Coverage_Id').val().split("_")[0],
                    division: $("#Area_Coverage_Id").select2("data")?.[0]?.DivisionName,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    return {
                        ...obj,
                        id: obj.Employee_Name,
                        text: obj.Employee_Name?.toUpperCase(),
                    };
                });

                // if (newData.length > 0) {
                //     $("#Branch_Manager_Id")
                //         .append(new Option(newData?.[0]?.Employee_Name?.toUpperCase(), newData?.[0]?.id, false, false))
                //         .trigger("change")
                //         .val(newData?.[0]?.id)
                // }

                return {
                    results: newData
                };
            },
        },
        templateResult: function (obj) {
            return $(`<span class="flex flex-col w-full"><p class="font-bold">${obj.Employee_Name?.toUpperCase()}</p><p>Division - ${obj.Division_Name?.toUpperCase()}</p><p>Location - ${obj.Location_Name?.toUpperCase()}</p></span>`)
        },
    });

    $("#Ppsr_Id").select2({
        placeholder: 'Nama PPSR di tujuan penerimaan unit',
        width: 'auto !important',
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployeePpsr',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    soNumber: referenceEvent.header.RefNo,
                    refType: referenceEvent.refType,
                    location: $('#Area_Coverage_Id').val()?.split("_")?.[0],
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    return {
                        ...obj,
                        id: obj.Employee_Name,
                        text: obj.Employee_Name?.toUpperCase(),
                    };
                });

                return {
                    results: newData
                };
            }
        },
        templateResult: function (obj) {
            return $(`<span class="flex flex-col w-full"><p class="font-bold">${obj.Employee_Name?.toUpperCase()}</p><p>Division - ${obj.Division_Name?.toUpperCase()}</p><p>Location - ${obj.Location_Name?.toUpperCase()}</p></span>`)
        },
    });

    $("#Pssr_Id").select2({
        placeholder: 'Nama PSSR di tujuan penerimaan unit',
        width: 'auto !important',
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployeePssr',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    location: $('#Area_Coverage_Id').val()?.split("_")?.[0],
                    division: $("#Area_Coverage_Id").select2("data")?.[0]?.DivisionName,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    return {
                        ...obj,
                        id: obj.Employee_Name,
                        text: obj.Employee_Name?.toUpperCase(),
                    };
                });

                // if (newData.length > 0) {
                //     $("#Pssr_Id")
                //         .append(new Option(newData?.[0]?.text?.toUpperCase(), newData?.[0]?.id, false, false))
                //         .trigger("change")
                //         .val(newData?.[0]?.id)
                // }

                return {
                    results: newData
                };
            }
        },
        templateResult: function (obj) {
            return $(`<span class="flex flex-col w-full"><p class="font-bold">${obj.Employee_Name?.toUpperCase()}</p><p>Division - ${obj.Division_Name?.toUpperCase()}</p><p>Location - ${obj.Location_Name?.toUpperCase()}</p></span>`)
        },
    });

    $("#Scc_Id").select2({
        placeholder: 'Nama SCC/ Event Planner yang meng-cover Customer sesuai dengan Tujuan Pengiriman',
        width: 'auto !important',
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployeeScc',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    location: $('#Area_Coverage_Id').val()?.split("_")?.[0],
                    division: $("#Area_Coverage_Id").select2("data")?.[0]?.DivisionName,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    return {
                        ...obj,
                        id: obj.Employee_Name,
                        text: obj.Employee_Name?.toUpperCase(),
                    };
                });

                // if (newData.length > 0) {
                //     $("#Scc_Id")
                //         .append(new Option(newData?.[0]?.text?.toUpperCase(), newData?.[0]?.id, false, false))
                //         .trigger("change")
                //         .val(newData?.[0]?.id)
                // }

                return {
                    results: newData
                };
            }
        },
        templateResult: function (obj) {
            return $(`<span class="flex flex-col w-full"><p class="font-bold">${obj.Employee_Name?.toUpperCase()}</p><p>Division - ${obj.Division_Name?.toUpperCase()}</p><p>Location - ${obj.Location_Name?.toUpperCase()}</p></span>`)
        },
    });

    $("#Service_Id").select2({
        placeholder: 'Nama Team Service yang meng-cover Customer sesuai dengan Tujuan Pengiriman',
        width: 'auto !important',
        ajax: {
            url: myApp.root + 'DTS/GetMasterEmployeeService',
            async: false,
            dataType: 'json',
            data: function (params) {
                var query = {
                    key: params.term,
                    location: $('#Area_Coverage_Id').val()?.split("_")?.[0],
                    division: $("#Area_Coverage_Id").select2("data")?.[0]?.DivisionName,
                    type: 'public'
                };
                return query;
            },
            processResults: function (data) {
                var newData = $.map(data, function (obj) {
                    return {
                        ...obj,
                        id: obj.Employee_Name,
                        text: obj.Employee_Name?.toUpperCase(),
                    };
                });

                // if (newData.length > 0) {
                //     $("#Service_Id")
                //         .append(new Option(newData?.[0]?.text?.toUpperCase(), newData?.[0]?.id, false, false))
                //         .trigger("change")
                //         .val(newData?.[0]?.id)
                // }

                return {
                    results: newData
                };
            }
        },
        templateResult: function (obj) {
            return $(`<span class="flex flex-col w-full"><p class="font-bold">${obj.Employee_Name?.toUpperCase()}</p><p>Division - ${obj.Division_Name?.toUpperCase()}</p><p>Location - ${obj.Location_Name?.toUpperCase()}</p></span>`)
        },
    });

    $("#VesselName").select2({
        placeholder: 'Input Vessel Type',
        width: 'auto !important',
        tags: true,
    })

    $("#Forwarder").select2({
        placeholder: 'Forwarder',
        width: 'auto !important',
        ajax: {
            url: myApp.root + 'DTS/GetAllVendor',
            async: false,
            dataType: 'json',
            data: function (params) {
                return {
                    search: params?.term || '',
                    type: 'public'
                };
            },
            processResults: function (data, param) {
                let newData = $.map(data.result, function (obj) {
                    return {
                        ...obj,
                        id: obj.Id,
                        text: obj.VendorName?.toUpperCase(),
                        PicContact: obj.PicContact,
                        PicEmail: obj.PicEmail,
                        PicName: obj.PicName
                    };
                });

                return {
                    results: newData
                };
            }
        },
    })
        .on('select2:select', function (e) {
            $("#PicName").val($("#Forwarder").select2("data")?.[0]?.PicName)
            $("#PicContact").val($("#Forwarder").select2("data")?.[0]?.PicContact)
            $("#PicEmail").val($("#Forwarder").select2("data")?.[0]?.PicEmail)
        })

    $("#TruckType").select2({
        placeholder: 'Input Truck Type',
        width: 'auto !important',
        tags: true,
    })

    $("#MailNonCkb").select2({
        placeholder: 'Input Mail Non Ckb',
        width: 'auto !important',
        tags: true,
        multiple: true
    })

    $("#MailOther").select2({
        placeholder: 'Input Other Mail',
        width: 'auto !important',
        tags: true,
        multiple: true
    })

    $("#ApplyTo").select2({
        placeholder: 'Select Apply To',
        width: 'auto !important',
        multiple: true
    })
        .on('select2:select', function (e) {
            console.log(e.params.data.id)
            let $ApplyTo = $("#ApplyTo")
            if (e.params.data.id === 'all') {
                $ApplyTo.val(["all"]).trigger("change")
            } else {
                $ApplyTo.val([e.params.data.id, ...$ApplyTo.val().filter(i => i !== 'all')]).trigger("change")
            }
        })

    // BEGIN: Material Info
    $tableDeliveryRequisitionUnit.hide();
    $("div#section-dimension").hide();
    $("#on_pondation").hide();
    $("select[name='unit']").change(function () {
        if (this.value === "ATTACHMENT CAT" || this.value === "ATTACHMENT NON CAT") {
            $("div#section-dimension").show();
            $("#on_pondation").hide();
        } else if (this.value === "ENGINE") {
            $("#on_pondation").show();
            $("div#section-dimension").hide();
        } else {
            $("div#section-dimension").hide();
            $("#on_pondation").hide();
        }
    });
    $('.u-dimension').change(function (e) {
        let uLength = $('#u-length').val();
        let uWidth = $('#u-width').val();
        let uHeight = $('#u-height').val();

        uLength = parseFloat(uLength) || 0;
        uWidth = parseFloat(uWidth) || 0;
        uHeight = parseFloat(uHeight) || 0;
        $('#u-vol').val(uLength * uWidth * uHeight);
    });
    // END: Material Info

    $("div[for=transportation_obligation_pttu]").on("click", function (e) {
        transportationObligation(TRANSPORTATION_OBLIGATION_TYPE.PTTU)
    })

    $("div[for=transportation_obligation_customer]").on("click", function (e) {
        transportationObligation(TRANSPORTATION_OBLIGATION_TYPE.CUSTOMER)
    })

    $("div[for=supporting_delivery_customer]").on("click", function (e) {
        supportingOfDelivery(SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_CUSTOMER)
    })

    $("div[for=supporting_delivery_pttu]").on("click", function (e) {
        supportingOfDelivery(SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_PTTU)
    })

    $("div[for=supporting_delivery_vendor]").on("click", function (e) {
        supportingOfDelivery(SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_VENDOR)
    })

    $("div[for=transportation_service_on_truck]").on("click", function (e) {
        transportationService(TRANSPORTATION_SERVICE_TYPE.ON_TRUCK)
    })

    $("div[for=transportation_service_on_ground]").on("click", function (e) {
        transportationService(TRANSPORTATION_SERVICE_TYPE.ON_GROUND)
    })

    $("div[for=transportation_service_on_board]").on("click", function (e) {
        transportationService(TRANSPORTATION_SERVICE_TYPE.ON_BOARD)
    })

    $("div[for=transportation_service_onto_pondation]").on("click", function (e) {
        transportationService(TRANSPORTATION_SERVICE_TYPE.ONTO_PONDATION)
    })

    $("div[for=transportation_service_onto_container]").on("click", function (e) {
        transportationService(TRANSPORTATION_SERVICE_TYPE.ONTO_CONTAINER)
    })

    $("div[for=mode_transport_sea_freight]").on("click", function (e) {
        modeTransport(MODE_TRANSPORT_TYPE.SEA)
    })

    $("div[for=mode_transport_land]").on("click", function (e) {
        modeTransport(MODE_TRANSPORT_TYPE.LAND)
    })

    $("div[for=mode_transport_air_freight]").on("click", function (e) {
        modeTransport(MODE_TRANSPORT_TYPE.AIR)
    })

    $("div[for=mode_transport_driven]").on("click", function (e) {
        modeTransport(MODE_TRANSPORT_TYPE.DRIVE)
    })

    $("div[for=mode_transport_ferry]").on("click", function (e) {
        modeTransport(MODE_TRANSPORT_TYPE.FERRY)
    })


    FilePond.registerPlugin(FilePondPluginFileValidateType, FilePondPluginGetFile, FilePondPluginFileValidateSize, FilePondPluginPdfPreview, FilePondPluginImagePreview);

    fileSupportingDocumentSummary = FilePond.create(
        document.querySelector('#supporting-document-summary'), {
            acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
            maxFiles: 5,
            allowRemove: false,
            labelIdle: "",
            allowFileSizeValidation: true,
            maxFileSize: "2MB"
        })

    fileSupportingDocumentApproval = FilePond.create(
        document.querySelector('#supporting-document-complete-summary'), {
            acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', '.rar', 'application/vnd.rar', 'application/x-rar-compressed', 'application/x-rar', 'application/x-compressed', 'application/octet-stream', 'application/zip', 'application/x-zip-compressed', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
            allowRemove: false,
            allowFileSizeValidation: true,
            maxFileSize: "2MB",
            disabled: true
        })

    fileSuratKuasaSummary = FilePond.create(
        document.querySelector('#fileSuratKuasaSummary'), {
            acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
            allowRemove: false,
            labelIdle: "",
            allowFileSizeValidation: true,
            maxFileSize: "2MB"
        })

    fileDataArmadaSummary = FilePond.create(
        document.querySelector('#fileDataArmadaSummary'), {
            acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
            allowRemove: false,
            labelIdle: "",
            allowFileSizeValidation: true,
            maxFileSize: "2MB"
        })

    fileInsuranceSummary = FilePond.create(
        document.querySelector('#fileInsuranceSummary'), {
        acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
        allowRemove: false,
        labelIdle: "",
        allowFileSizeValidation: true,
        maxFileSize: "2MB"
    })

    //fileSuratKuasa = FilePond.create(
    //    document.querySelector('#fileSuratKuasa'), {
    //        acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
    //        allowFileSizeValidation: true,
    //        maxFileSize: "2MB"
    //    })

    //fileSuratKuasa.on('addfile', (error, file) => {
    //    if (file) {
    //        referenceEvent.fileSuratKuasa = file.file;
    //    }
    //    isWithErrorAddFileSuratKuasa = !!error;
    //    if (error && isWithErrorAddFileSuratKuasa) {
    //        fileSuratKuasa.removeFiles();
    //        sAlert("Error", error?.sub || error?.main, "error")
    //    }
    //});

    //fileSuratKuasa.on('removefile', (error, file) => {
    //    if (error) {
    //        sAlert("Error", error?.sub || error?.main, "error")
    //    }
    //    referenceEvent.fileSuratKuasa = null
    //});


    fileSuratKuasa = FilePond.create(
        document.querySelector('#fileSuratKuasa'), {
        acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
        //maxFiles: 5,
        allowFileSizeValidation: true,
        maxFileSize: "2MB",
        allowPdfPreview: true,
        pdfPreviewHeight: 200,
        pdfComponentExtraParams: 'toolbar=0&view=fit&page=1'
    })

    fileSuratKuasa.on('addfile', (error, file) => {
        if (fileSuratKuasa.getFiles().length > 5) {
            sAlert("Error", `Max upload: 5 files (less than 2MB each). Please adjust your selection! File "${file.filename}" not uploaded!`, "error");
            fileSuratKuasa.removeFile(file.id); 
            return;
        }

        isWithErrorAddFileSuratKuasa = !!error;

        if (error && isWithErrorAddFileSuratKuasa) {
            fileSuratKuasa.removeFiles();
            sAlert("Error", error?.sub || error?.main, "error");
        }

        //handleFileConversion(file);

        suratKuasaDocumentFiles.push({ file: file.file, id: file.id });
    });

    fileSuratKuasa.on('removefile', (error, file) => {
        if (error) {
            sAlert("Error", error?.sub || error?.main, "error")
        }

        isWithErrorAddFileSuratKuasa = !!error;
        suratKuasaDocumentFiles = suratKuasaDocumentFiles.filter(f => f.id !== file.id);
    });

    //fileSuratKuasa.setOptions({
    //    allowPdfPreview: true,
    //    pdfPreviewHeight: 200,
    //    pdfComponentExtraParams: 'toolbar=0&view=fit&page=1'
    //});

    fileDataArmada = FilePond.create(
        document.querySelector('#fileDataArmada'), {
        acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
        //maxFiles: 5,
        allowFileSizeValidation: true,
        maxFileSize: "2MB",
        allowPdfPreview: true,
        pdfPreviewHeight: 200,
        pdfComponentExtraParams: 'toolbar=0&view=fit&page=1'
    })

    fileDataArmada.on('addfile', (error, file) => {
        if (fileDataArmada.getFiles().length > 5) {
            sAlert("Error", `Max upload: 5 files (less than 2MB each). Please adjust your selection! File "${file.filename}" not uploaded!`, "error");
            fileDataArmada.removeFile(file.id);
            return;
        }

        isWithErrorAddFileDataArmada = !!error;

        if (error && isWithErrorAddFileDataArmada) {
            fileDataArmada.removeFiles()
            sAlert("Error", error?.sub || error?.main, "error")
        }

        dataArmadaDocumentFiles.push({ file: file.file, id: file.id })

    });

    fileDataArmada.on('removefile', (error, file) => {
        if (error) {
            sAlert("Error", error?.sub || error?.main, "error")
        }

        isWithErrorAddFileDataArmada = !!error;
        dataArmadaDocumentFiles = dataArmadaDocumentFiles.filter(f => f.id !== file.id);
    });

    fileSupportingDocument = FilePond.create(
        document.querySelector('#supporting-document'), {
            acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
            //maxFiles: 5,
            allowFileSizeValidation: true,
            maxFileSize: "2MB",
            allowPdfPreview: true,
            pdfPreviewHeight: 360,
            pdfComponentExtraParams: 'toolbar=0&view=fit&page=1'
        })

    fileSupportingDocument.on('addfile', (error, file) => {
        if (fileSupportingDocument.getFiles().length > 5) {
            sAlert("Error", `Max upload: 5 files (less than 2MB each). Please adjust your selection! File "${file.filename}" not uploaded!`, "error");
            fileSupportingDocument.removeFile(file.id);
            return;
        }

        isWithErrorAddFile = !!error;

        if (error && isWithErrorAddFile) {
            fileSupportingDocument.removeFiles()
            sAlert("Error", error?.sub || error?.main, "error")
        }

        supportingDocumentFiles.push({file: file.file, id: file.id})
    });

    fileSupportingDocument.on('removefile', (error, file) => {
        if (error) {
            sAlert("Error", error?.sub || error?.main, "error")
        }
        isWithErrorAddFile = !!error;
        supportingDocumentFiles = supportingDocumentFiles.filter(f => f.id !== file.id);
    });

    fileSupportingDocumentApproval.on('addfile', (error, file) => {
        isWithErrorAddFileSupportingDocumentApproval = !!error;

        if (error && isWithErrorAddFileSupportingDocumentApproval) {
            fileSupportingDocumentApproval.removeFile(file.id)
            sAlert("Error", error?.sub || error?.main, "error")
        }

        let fileSize = fileSupportingDocumentApproval.getFiles().map(i => i.file).reduce((a, b) => a + b.size, 0)
        const exactSize = bytesToSize(fileSize);

        if (fileSize / 1024 > 1024 * 20) {
            isWithErrorAddFileSupportingDocumentApproval = true;
            $("#checkFileApproval").removeClass("hidden").text(`Maximum total file upload 20 MB, your total file size is ${exactSize}`)
        } else {
            $("#checkFileApproval").addClass("hidden")
        }
    });

    fileSupportingDocumentApproval.on('removefile', (error, file) => {
        if (error) {
            sAlert("Error", error?.sub || error?.main, "error")
        }
        isWithErrorAddFileSupportingDocumentApproval = !!error;

        let fileSize = fileSupportingDocumentApproval.getFiles().map(i => i.file).reduce((a, b) => a + b.size, 0)
        const exactSize = bytesToSize(fileSize);

        if (fileSize / 1024 > 1024 * 20) {
            $("#checkFileApproval").removeClass("hidden").text(`Maximum total file upload 20 MB, your total file size is ${exactSize}`)
        } else {
            $("#checkFileApproval").addClass("hidden")
        }
    });

    //fileDataArmada = FilePond.create(
    //    document.querySelector('#fileDataArmada'), {
    //        acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
    //        allowFileSizeValidation: true,
    //        maxFileSize: "2MB"
    //    })

    //fileDataArmada.on('addfile', (error, file) => {
    //    if (file) {
    //        referenceEvent.fileDataArmada = file.file;
    //    }
    //    isWithErrorAddFileDataArmada = !!error;
    //    if (error && isWithErrorAddFileDataArmada) {
    //        fileDataArmada.removeFiles()
    //        sAlert("Error", error?.sub || error?.main, "error")
    //    }
    //});

    //fileDataArmada.on('removefile', (error, file) => {
    //    if (error) {
    //        sAlert("Error", error?.sub || error?.main, "error")
    //    }
    //    referenceEvent.fileDataArmada = null
    //});

    fileInsurance = FilePond.create(
        document.querySelector('#fileInsurance'), {
        acceptedFileTypes: ['image/png', 'image/jpeg', 'image/gif', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/vnd.ms-excel', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
        allowFileSizeValidation: true,
        maxFileSize: "2MB",
        allowPdfPreview: true,
        pdfPreviewHeight: 200,
        pdfComponentExtraParams: 'toolbar=0&view=fit&page=1'
    })

    fileInsurance.on('addfile', (error, file) => {

        if (file) {
            referenceEvent.fileInsurance = file.file;
        }
        isWithErrorAddFileInsurance = !!error;
        if (error && isWithErrorAddFileInsurance) {
            fileInsurance.removeFiles()
            sAlert("Error", error?.sub || error?.main, "error")
        }
    });

    fileInsurance.on('beforeAddFile', (file) => {
        if (fileInsurance.getFiles().length > 0) {
            sAlert("Error", `Hanya bisa mengunggah 1 file. File "${file.filename}" tidak terupload.`, "error");
            return false; // Mencegah file baru ditambahkan
        }
    });

    fileInsurance.on('removefile', (error, file) => {
        if (error) {
            sAlert("Error", error?.sub || error?.main, "error")
        }
        referenceEvent.fileInsurance = null
    });

    $(".filepond--credits").hide();

    $("i[for=accordionCustomerInfo]").on("click", function (e) {
        if ($("i[for=accordionCustomerInfo]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionCustomerInfo").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionCustomerInfo").slideUp();
        }
    })

    $("i[for=accordionRequestorInfo]").on("click", function (e) {
        if ($("i[for=accordionRequestorInfo]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionRequestorInfo").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionRequestorInfo").slideUp();
        }
    })

    $("i[for=accordionShipmentData]").on("click", function (e) {
        if ($("i[for=accordionShipmentData]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionShipmentData").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionShipmentData").slideUp();
        }
    })

    $("i[for=accordionDsrInfo]").on("click", function (e) {
        if ($("i[for=accordionDsrInfo]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionDsrInfo").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionDsrInfo").slideUp();
        }
    })

    $("i[for=accordionMaterialInfo]").on("click", function (e) {
        if ($("i[for=accordionMaterialInfo]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionMaterialInfo").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionMaterialInfo").slideUp();
        }
    })

    $("i[for=accordionDeliveryTeam]").on("click", function (e) {
        if ($("i[for=accordionDeliveryTeam]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionDeliveryTeam").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionDeliveryTeam").slideUp();
        }
    })

    $("i[for=accordionSupportingDocument]").on("click", function (e) {
        if ($("i[for=accordionSupportingDocument]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionSupportingDocument").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionSupportingDocument").slideUp();
        }
    })

    $("i[for=accordionMailInfo]").on("click", function (e) {
        if ($("i[for=accordionMailInfo]").hasClass("rotate-180")) {
            $(this)
                .removeClass("rotate-180")

            $("#accordionMailInfo").slideDown();
        } else {
            $(this)
                .addClass("rotate-180")

            $("#accordionMailInfo").slideUp();
        }
    })

    const card_open = $('.card_open')
    const card_panel = $('#card_panel')

    function modalState() {
        if (card_panel.hasClass('hidden')) {
            // Show modal
            card_panel.removeClass('hidden')
            card_panel.addClass('block')

            // Delete button
            card_open.addClass('hidden')
            card_open.removeClass('block')

            // Start animation open
            card_panel.addClass('card_open')
        } else {
            // Delete modal
            card_panel.addClass('hidden')
            card_panel.removeClass('block')

            // Show button
            card_open.removeClass('hidden')
            card_open.addClass('block')

            // Remove animation open
            card_panel.removeClass('card_open')
        }
    }

    $("#approve").on("click", function () {

        isRevise = false;

        if (referenceEvent.selectedMachine.filter(i => i.ModaTransport === '-').length > 0) {
            return swal({
                title: "Fill all data",
                text: `Fill all data material info`,
                type: "warning",
                confirmButtonText: `OK`,
            })
        }

        if (isWithErrorAddFileSupportingDocumentApproval) {
            return
        }

        submitApprovalType = "Approve"
        $("#error-notes-summary").addClass("hidden")
        $('#ApproveNoteInput').addClass("hidden");
        $('#selectRevise').addClass("hidden");
        $('#confirmApprove').removeClass("hidden");
        setTimeout(function () {
            $('#sectionModalApprove').removeClass("hidden");
        }, 500);
        modalState();
    })

    $("#reject").on("click", function () {
        isRevise = false;

        if (isWithErrorAddFileSupportingDocumentApproval) {
            return
        }
        submitApprovalType = "Reject"
        $("#error-notes-summary").addClass("hidden")
        $('#ApproveNoteInput').removeClass("hidden");
        $('#selectRevise').addClass("hidden");
        $('#confirmApprove').addClass("hidden");
        setTimeout(function () { 
            $('#sectionModalApprove').removeClass("hidden");
        }, 500);
        modalState();
    })

    $("#revise").on("click", function () {
        isRevise = true;

        if (isWithErrorAddFileSupportingDocumentApproval) {
            return
        }
        submitApprovalType = "Revise"
        $("#error-notes-summary").addClass("hidden")
        $('#ApproveNoteInput').removeClass("hidden");
        $('#selectRevise').removeClass("hidden");
        $('#confirmApprove').addClass("hidden");
        setTimeout(function () {
            $('#sectionModalApprove').removeClass("hidden"); 
        }, 500);
        modalState();
    })

    $(".close-modal").on("click", function () {
        modalState();
    })

    $("#saveAsDraft").on("click", function () {
        ShowLoading();
        setTimeout(() => {
            HideLoading();
            swal({
                title: "Success",
                text: `Success save as draft No ${referenceEvent.header.KeyCustom}`,
                type: "success",
                confirmButtonText: `OK`,
                html: true
            }, function (isConfirm) {
                if (isConfirm) {
                    window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');
                }
            })
        }, 1000);
    })

    $("#saveUnit").on("click", function () {
        submitDetailUnit();
    })

    $("#hideFormUnit").on("click", function () {
        $('#overviewTableDeliveryRequisitionUnitApproval tr')
            .each(function () {
                $(this).removeClass("bg-slate-200")
            });
        $("#editMaterialPerRow").hide();
    })

    $(".cancelApprove").on("click", function () {
        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionListAcc');
    })

    $("#submitRequest").on("click", function () {
        const formData = new FormData();
        const data = referenceEvent.header;
        for (var name in data) {
            var val = data[name];
            if (val !== null && val !== "null") {
                formData.set(name, val);
            }
        }

        formData.set("Status", referenceEvent.header.Status === "revise" ? "revised" : "submit")

        const detailUnits = [];
        const uniqueCombinations = {};

        referenceEvent.selectedMachine.forEach(item => {
            const key = `${item.HeaderID}-${item.RefNo}-${item.RefItemId}`;
            if (!uniqueCombinations[key]) {
                detailUnits.push(item);
                uniqueCombinations[key] = true;
            }
        });
        formData.set("detailUnits", JSON.stringify(detailUnits));
        referenceEvent.mailCkb.forEach(i => {
            formData.set(i.name, i.value)
        })
        formData.set("detailUnits", JSON.stringify(detailUnits));
        $.ajax({
            type: "POST",
            url: myApp.fullPath + 'DTS/DeliveryRequisitionProccessForm',
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                ShowLoading();
            },
            complete: function () {
                HideLoading();
            },
            error: function (jqXHR, textStatus, errorThrown) {
                sAlert('Error', "Unable submit data", "error");
            }
        }).then(ress => {
            const {result} = ress || {};
            if (result?.ID) {
                swal({
                    title: "Success",
                    text: `Success submit No ${result.KeyCustom}`,
                    type: "success",
                    confirmButtonText: `OK`,
                    html: true
                }, function (isConfirm) {
                    if (isConfirm) {
                        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionList');
                    }
                })
            }
        })
    })

    $("#complete").on("click", function () {
        if (referenceEvent.selectedMachine.filter(i => i.FreightCost === 0).length > 0) {
            return swal({
                title: "Fill all data",
                text: `Fill all data material info`,
                type: "warning",
                confirmButtonText: `OK`,
            })
        }

        if (isWithErrorAddFileSupportingDocumentApproval) {
            return;
        }

        const formData = new FormData();
        const data = referenceEvent.header;
        for (var name in data) {
            var val = data[name];
            if (val !== null && val !== "null") {
                formData.set(name, val);
            }
        }

        formData.set("Status", "complete")
        formData.set("ForceComplete", "false")
        formData.set("OtherRecipientsComplete", $("#MailOther")?.val() ? $("#MailOther")?.val()?.filter(i => i !== '-')?.join(";") : '')
        formData.set("OtherRecipients", $("#MailNonCkb")?.val() ? $("#MailNonCkb")?.val()?.filter(i => i !== '-')?.join(";") : '')
        formData.set("ApprovalNotes", $("#ApprovalNotes")?.val() ? $("#ApprovalNotes")?.val() : '')

        const detailUnits = [];
        const uniqueCombinations = {};

        referenceEvent.selectedMachine.forEach(item => {
            const key = `${item.HeaderID}-${item.RefNo}-${item.RefItemId}`;
            if (!uniqueCombinations[key]) {
                detailUnits.push(item);
                uniqueCombinations[key] = true;
            }
        });
        for (var x in detailUnits) {
            detailUnits[x].CustID = htmlEncode(referenceEvent.header.CustID);
            detailUnits[x].CustName = htmlEncode(referenceEvent.header.CustName);
            detailUnits[x].CustAddress = htmlEncode(referenceEvent.header.CustAddress);
            detailUnits[x].Kecamatan = htmlEncode(referenceEvent.header.Kecamatan);
            detailUnits[x].Kabupaten = htmlEncode(referenceEvent.header.Kabupaten);
            detailUnits[x].Province = htmlEncode(referenceEvent.header.Province);
        }

        referenceEvent.mailWarehouse.forEach(i => {
            formData.set(i.name, i.value)
        })

        referenceEvent.mailCkb.forEach(i => {
            formData.set(i.name, i.value)
        })

        formData.set("detailUnits", JSON.stringify(detailUnits))

        let fileFormApproval = []
        fileSupportingDocumentApproval
            .getFiles()
            .map(i => i.file)
            .forEach((doc) => {
                let file = doc
                if (doc instanceof Blob) {
                    file = new File([doc], doc.name)
                }

                const item = {
                    DR_Id: referenceEvent.header.ID,
                    file,
                    DocumentType: "Approval",
                    DocumentName: "ApprovalDocument",
                    FileName: file.name,
                    CreatedBy: myApp.userName
                }

                fileFormApproval.push(item)
            });

        fileFormApproval.forEach((item, i) => {
            for (const f in item) {
                formData.set(`deliveryRequisitionAttachmentRef.${i}.${f}`, item[f]);
            }
        })

        $.ajax({
            type: "POST",
            url: myApp.fullPath + 'DTS/DeliveryCompleteProccess',
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                ShowLoading();
            },
            complete: function () {
                HideLoading();
            },
            error: function (jqXHR, textStatus, errorThrown) {
                sAlert('Error', "Unable submit data", "error");
            }
        }).then(ress => {
            const {status, Msg} = ress || {};
            if (status === 0) {
                swal({
                    title: "Success",
                    text: 'Modify data DR Success',
                    type: "success",
                    confirmButtonText: `OK`,
                    html: true
                }, function (isConfirm) {
                    if (isConfirm) {
                        window.location.replace(myApp.fullPath + 'DTS/DeliveryRequisitionListAcc');
                    }
                })
            } else {
                sAlert('Error', Msg, 'error');
            }
        })
    })

    $('#overviewTableDeliveryRequisitionUnitApproval').on('click', 'button', function () {
        $(this).parents('tr').addClass('bg-slate-200').siblings().removeClass('bg-slate-200');
    });

    $("#FreightCost").on("change paste keyup", function (event) {
        let $this = $(this);
        if(!isNaN(parseInt($this.val()))){
            let extra = 0;
            let selection = window.getSelection().toString();
            if (selection !== '') {
                return;
            }
            
            if ($.inArray(event.keyCode, [38, 40, 37, 39]) !== -1) {
                if (event.keyCode === 38) {
                    extra = 1000;
                } else if (event.keyCode === 40) {
                    extra = -1000;
                } else {
                    return;
                }

            }


            let input = $this.val();
            input = input.replace(/[\D\s\._\-]+/g, "");
            input = input ? parseInt(input, 10) : "";
            input += extra;
            extra = 0;
            $this.val(function () {
                return input.toLocaleString("en-US")?.replace(/,/g, ".")
            });
        }
    });

    $("#Destination").on("change paste keyup", function () {
        if (referenceEvent.refType === "STR") {
            if (!isObjectEmpty(urlParams) || !!referenceEvent.header.ID) { // update
                if ($("#Destination")?.val()?.toLowerCase() === referenceEvent.header?.CustAddress?.toLowerCase() && !referenceEvent.header?.AreaCoverage) {
                    dsrSectionRequired = false;
                    $("#dsrSection").addClass("hidden")
                    $("#dsrSectionSummary").addClass("hidden")
                } else {
                    dsrSectionRequired = true;
                    $("#dsrSection").removeClass("hidden")
                    $("#dsrSectionSummary").removeClass("hidden")
                }
            } else { // new
                if ($("#Destination")?.val()?.toLowerCase() === referenceEvent.header?.CustAddress?.toLowerCase()) {
                    dsrSectionRequired = false;
                    $("#dsrSection").addClass("hidden")
                    $("#dsrSectionSummary").addClass("hidden")
                } else {
                    dsrSectionRequired = true;
                    $("#dsrSection").removeClass("hidden")
                    $("#dsrSectionSummary").removeClass("hidden")
                }
            }
        }
    });

    $('button[type="submit"][form="formCustomerRequest"]').click(function () {
        submitStepForm = $(this).attr('name');
    });

    $('button[type="submit"][form="formMaterialInfo"]').click(function () {
        submitStepForm = $(this).attr('name');
    });

    $('button[type="submit"][form="formDeliveryTeam"]').click(function () {
        submitStepForm = $(this).attr('name');
    });

    const dropdownButton = document.getElementById('btnLogoutDts');
    const logoutMenu = document.getElementById('logoutDts');

    document.getElementById('btnLogoutDts').addEventListener('click', function () {
        const dropdownMenu = document.getElementById('logoutDts');
        dropdownMenu.classList.toggle('hidden');
    });

    document.addEventListener('click', function (event) {
        const isClickInside = dropdownButton.contains(event.target) || logoutMenu.contains(event.target);

        if (!isClickInside) {
            logoutMenu.classList.add('hidden');
        }
    });

    const parentElement = document.getElementById("parentSupportingDelivery");

    // Add an event listener to the parent element
    parentElement.addEventListener('change', function () {
        // Get all the radio buttons within the parent element
        const radioButtons = parentElement.querySelectorAll('input[type="radio"]');

        // Iterate through the radio buttons to find the checked one
        for (const radioButton of radioButtons) {
            if (radioButton.checked) {
                // Get the value of the checked radio button
                const selectedValue = radioButton.value;

                // Do something with the selected value, e.g., log it to the console
                console.log("Selected value:", selectedValue);

                // You can also send this value to your server-side code using AJAX or a form submission
                // ...
            }
        }
    });

    //async function handleFileConversion(file) {
    //    const originalFile = file.file;
    //    let convertedFile;

    //    if (file.file.type === 'application/vnd.openxmlformats-officedocument.wordprocessingml.document' ||
    //        file.file.type === 'application/msword') {

    //        const pdfBytes = await convertWordToPDF(file.file);
    //        convertedFile = new File([pdfBytes], `${file.file.name}.pdf`, { type: 'application/pdf' });

    //    } else if (file.file.type === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' ||
    //        file.file.type === 'application/vnd.ms-excel') {

    //        const pdfBytes = await convertExcelToPDF(file);
    //        convertedFile = new File([pdfBytes], `${file.file.name}.pdf`, { type: 'application/pdf' });

    //    }

    //    if (convertedFile) {
    //        fileSuratKuasa.removeFile(file.id);
    //        fileSuratKuasa.addFile(convertedFile);
    //    }

    //    suratKuasaDocumentFiles.push({ file: originalFile, id: file.id });
    //}

    //async function convertWordToPDF(file) {
    //    const reader = new FileReader();
    //    return new Promise((resolve, reject) => {
    //        reader.onload = async (event) => {
    //            const arrayBuffer = event.target.result;

    //            // Menggunakan Mammoth.js untuk mengekstrak teks dari Word
    //            mammoth.extractRawText({ arrayBuffer: arrayBuffer })
    //                .then(async (result) => {
    //                    const extractedText = result.value; // Teks asli dari file Word
    //                    const { PDFDocument } = PDFLib;
    //                    const pdfDoc = await PDFDocument.create();
    //                    const page = pdfDoc.addPage([600, 800]);

    //                    // Tambahkan teks hasil ekstraksi ke PDF
    //                    page.drawText(extractedText, {
    //                        x: 50,
    //                        y: 750,
    //                        size: 12,
    //                        maxWidth: 500
    //                    });

    //                    resolve(await pdfDoc.save());
    //                })
    //                .catch((err) => reject(err));
    //        };
    //        reader.readAsArrayBuffer(file);
    //    });
    //}

    //async function convertExcelToPDF(file) {
    //    const reader = new FileReader();
    //    return new Promise((resolve) => {
    //        reader.onload = function (e) {
    //            const data = new Uint8Array(e.target.result);
    //            const workbook = XLSX.read(data, { type: 'array' });
    //            const firstSheet = workbook.Sheets[workbook.SheetNames[0]];
    //            const jsonData = XLSX.utils.sheet_to_json(firstSheet, { header: 1 });

    //            const { jsPDF } = window.jspdf;
    //            const doc = new jsPDF();
    //            let y = 10;

    //            jsonData.forEach((row) => {
    //                const rowText = row.join(' | ');
    //                doc.text(rowText, 10, y);
    //                y += 10;
    //            });

    //            const pdfBlob = doc.output('blob');
    //            resolve(new File([pdfBlob], "converted.pdf", { type: "application/pdf" }));
    //        };
    //        reader.readAsArrayBuffer(file);
    //    });
    //}
    $(".close-btn-alert").click(function () {
        $(".alert").removeClass("show");
        $(".alert").addClass("hide");
    });
});

function EditDeliveryTermAs() {

    const parentDivTransSer = document.getElementById('parentTransportationServiceAs');
    const parentSupportingDeliveryAs = document.getElementById('parentSupportingDeliveryAs');
    const parentSupportingDeliveryView = document.getElementById('Supporting_Delivery_View');
    const parentTransSerView = document.getElementById('transportationServiceSummary');
    const btnAction = document.getElementById('btn-action-delterm-as');
    const btnEdit = document.getElementById('editDeliveryTermAs');


    parentDivTransSer.removeAttribute('hidden');
    parentSupportingDeliveryAs.removeAttribute('hidden');
    btnAction.removeAttribute('hidden');
    parentSupportingDeliveryView.setAttribute('hidden', true);
    parentTransSerView.setAttribute('hidden', true);
    btnEdit.setAttribute('hidden', true);
}

function HideEditDelTermAs(){
    const parentDivTransSer = document.getElementById('parentTransportationServiceAs');
    const parentSupportingDeliveryAs = document.getElementById('parentSupportingDeliveryAs');
    const parentSupportingDeliveryView = document.getElementById('Supporting_Delivery_View');
    const parentTransSerView = document.getElementById('transportationServiceSummary');
    const btnAction = document.getElementById('btn-action-delterm-as');
    const btnEdit = document.getElementById('editDeliveryTermAs');
    const targetDiv = document.getElementById('accordionDeliveryTeam');


    parentDivTransSer.setAttribute('hidden', true);
    parentSupportingDeliveryAs.setAttribute('hidden', true);;
    btnAction.setAttribute('hidden', true);
    btnEdit.removeAttribute('hidden');
    parentSupportingDeliveryView.removeAttribute('hidden');
    parentTransSerView.removeAttribute('hidden');

    //targetDiv.scrollIntoView({
    //    behavior: 'smooth', 
    //    block: 'center',    
    //});
}

function SaveEditDeliveryTermAs() {
    var key = referenceEvent.header.KeyCustom;
    var tranSer = referenceEvent.transportationService[0];
    var sod = referenceEvent.supportingOfDelivery;

    if (typeof tranSer === "undefined") {
        sAlert('Error', "Please choose Transportation Service Arrangement!", "error");
        return;
    }

    var payload = {
        keyCustom: key,
        trans: tranSer,
        supportofdel: sod
    };

    $.ajax({
        type: "POST",
        url: myApp.fullPath + 'DTS/EditDeliveryTermAs',
        data: payload,
        dataType: "json",
        contentType: "application/x-www-form-urlencoded; charset=UTF-8", 
        beforeSend: function () {
            ShowLoading();
        },
        complete: function () {
            HideLoading();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            sAlert('Error', "Unable update data", "error");
        }
    }).then(ress => {
        swal({
            title: "Success",
            text: `Data has been updated!`,
            type: "success",
            confirmButtonText: `OK`,
            html: true
        }, function (isConfirm) {
            if (isConfirm) {
                referenceEvent.header.SupportingOfDelivery = sod;
                referenceEvent.header.Incoterm = tranSer;


                const parentDivTransSer = document.getElementById('parentTransportationServiceAs');
                const parentSupportingDeliveryAs = document.getElementById('parentSupportingDeliveryAs');
                const parentSupportingDeliveryView = document.getElementById('Supporting_Delivery_View');
                const parentTransSerView = document.getElementById('transportationServiceSummary');
                const btnAction = document.getElementById('btn-action-delterm-as');
                const btnEdit = document.getElementById('editDeliveryTermAs');

                parentDivTransSer.setAttribute('hidden', true);
                parentSupportingDeliveryAs.setAttribute('hidden', true);
                btnAction.setAttribute('hidden', true);
                btnEdit.removeAttribute('hidden');
                parentSupportingDeliveryView.removeAttribute('hidden');
                parentTransSerView.removeAttribute('hidden');
                
                transportationServiceSummary(referenceEvent.transportationService);

                let supportingDeliveryText;

                if (referenceEvent.header.SupportingOfDelivery === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_PTTU) {
                    supportingDeliveryText = "Unloading by PTTU"
                } else if (referenceEvent.header.SupportingOfDelivery === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_CUSTOMER) {
                    supportingDeliveryText = "Unloading by Customer"
                } else if (referenceEvent.header.SupportingOfDelivery === SUPPORTING_OF_DELIVERY_TYPE.UNLOADING_BY_VENDOR) {
                    supportingDeliveryText = "Unloading by Forwarder"
                }

                $("#Supporting_Delivery_View").text(supportingDeliveryText);

                //targetDiv.scrollIntoView({
                //    behavior: 'smooth', 
                //    block: 'center',    
                //});
            }
        })
    })
}

async function GetDataCVA() {
    var payload = {
        id: referenceEvent.header.ID
    };

    const ress = await $.ajax({
        type: "POST",
        url: myApp.fullPath + 'DTS/GetCVA',
        data: payload,
        dataType: "json",
        contentType: "application/x-www-form-urlencoded; charset=UTF-8"
    });

    referenceEvent.cva = ress;
}



//function generatepdf() {
//    var payload = {
//        id: referenceEvent.header.ID
//    };


//    const ress = $.ajax({
//        type: "POST",
//        url: myApp.fullPath + 'DTS/GenerateCVAPdf',
//        data: payload,
//        dataType: "json",
//        contentType: "application/x-www-form-urlencoded; charset=UTF-8"
//    });

//    console.log(ress);
//}