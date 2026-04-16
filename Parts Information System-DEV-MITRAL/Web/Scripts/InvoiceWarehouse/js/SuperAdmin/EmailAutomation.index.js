const allowedEmailAutomation = ["DOCUMENT_REMINDER_HARDCOPY_BEFORE", "DOCUMENT_REMINDER_HARDCOPY_AFTER"]
let defaultParameters = [
    {
        label: "To",
        value: "{{TO}}"
    },
    {
        label: "Invoice Number",
        value: "{{No-Invoice}}"
    }
];
const receipentLabelEmail = [
    {
        code: "DOCUMENT_NEW",
        sendTo: "Vendor,Warehouse PIC",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_REJECTED",
        sendTo: "Vendor",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_NEED_REVISION",
        sendTo: "Vendor",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_NEED_APPROVAL",
        sendTo: "Role",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_APPROVED",
        sendTo: "Role",
        parameters: [...defaultParameters, {
            label: "Approved By",
            value: "{{ROLE_BEFORE}}"
        }]
    },
    {
        code: "DOCUMENT_NEED_HARDCOPY",
        sendTo: "Vendor",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_COMPLETED",
        sendTo: "Vendor",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_FINANCE",
        sendTo: "Finance",
        parameters: [
            {
                label: "Date of Batch",
                value: "{{DATE_BATCH}}"
            }
        ]
    },
    {
        code: "DOCUMENT_REJECTED_PIC",
        sendTo: "Warehouse PIC",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_REMINDER_HARDCOPY_BEFORE",
        sendTo: "Vendor",
        parameters: defaultParameters
    },
    {
        code: "DOCUMENT_REMINDER_HARDCOPY_AFTER",
        sendTo: "Vendor",
        parameters: defaultParameters
    }]

$(function () {
    getListEmailAutomation();

    tinymce.init({
        selector: '#preview_text-id',
        width:700
    })
})

function getListEmailAutomation() {
    $.ajax({
        url: "/InvoiceWarehouse/GetListEmailAutomation",
        method: 'POST',
        dataType: 'JSON',
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            renderEmailAutomationCard(response?.data)
        },
        error: function (error) {
            alert('Error: ' + error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });

}

const renderEmailAutomationCard = (datas) => {
    console.log(datas)
    var html = ''
    $("#emailautomation-list").html(html);
    (datas ?? []).forEach((item) => {
        const isAutomation = allowedEmailAutomation.includes(item?.Code)
        const receipent = receipentLabelEmail.filter(x => x.code == item?.Code)?.pop()

        html += `
            
            <div class="flex flex-col gap-8">
                    <div class="w-full bg-white rounded-lg shadow-8">
                        <div class="flex flex-row items-center justify-between bg-cloudy-20 mb-4 px-3 pt-4 pb-4 md:pt-6 md:px-8 md:pb-4 rounded-tl-lg rounded-tr-lg md:flex-row">
                            <h3 class="text-xl md:text-2xl font-semibold text-secondary-900">${(item?.Name ?? '-')}</h3>
                            <a href="#" onclick="getEmailAutomationDetail('${item?.ID}')" class="inline-flex items-center text-sm md:text-base text-blue_general font-bold whitespace-nowrap">
                                <div class="hidden md:flex items-center">
                                    <span>Edit Template</span>
                                    <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none" class="text-blue_general -rotate-90 ms-2 hidden md:block">
                                        <path d="M15 7.5L10 12.5L5 7.5" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"></path>
                                    </svg>
                                </div>
                                <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none">
                                    <path d="M9.16675 3.33301H3.33341C2.89139 3.33301 2.46746 3.5086 2.1549 3.82116C1.84234 4.13372 1.66675 4.55765 1.66675 4.99967V16.6663C1.66675 17.1084 1.84234 17.5323 2.1549 17.8449C2.46746 18.1574 2.89139 18.333 3.33341 18.333H15.0001C15.4421 18.333 15.866 18.1574 16.1786 17.8449C16.4912 17.5323 16.6667 17.1084 16.6667 16.6663V10.833" stroke="#2196F3" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"></path>
                                    <path d="M15.4167 2.0832C15.7483 1.75168 16.1979 1.56543 16.6667 1.56543C17.1356 1.56543 17.5852 1.75168 17.9167 2.0832C18.2483 2.41472 18.4345 2.86436 18.4345 3.3332C18.4345 3.80204 18.2483 4.25168 17.9167 4.5832L10.0001 12.4999L6.66675 13.3332L7.50008 9.99986L15.4167 2.0832Z" stroke="#2196F3" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"></path>
                                </svg>
                            </a>
                        </div>
                        <div class="flex flex-col items-start md:items-center md:justify-between pb-6 md:flex-row">
                            <div class="flex flex-1 flex-col px-3 pb-6 mb-6 gap-5 border-b border-secondary-100 md:border-b-transparent md:border-r md:px-6 md:pb-0 md:mb-0">
                                <div>
                                    <p class="text-sm md:text-base font-semibold text-cloudy-90 uppercase mb-1">Subject</p>
                                    <p class="text-lg md:text-xl font-medium text-cloudy-120">${(item?.Subject ?? '-') }</p>
                                </div>
                                ${isAutomation ? 
                                `
                                <div>
                                    <p class="text-sm md:text-base font-semibold text-cloudy-90 uppercase mb-1">Schedule</p>
                                    <div class="flex items-center gap-2">
                                        <div class="inline-flex items-center text-xs md:text-sm font-medium text-gray_2-500 p-2 md:p-4 md:py-2 border border-gray-300 shadow-xs rounded-lg">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 20 20" fill="none" class="me-2 h-4 w-4 md:h-5 md:w-5">
                                                <path d="M13.3333 1.66797V5.0013M6.66667 1.66797V5.0013M2.5 8.33464H17.5M4.16667 3.33464H15.8333C16.7538 3.33464 17.5 4.08083 17.5 5.0013V16.668C17.5 17.5884 16.7538 18.3346 15.8333 18.3346H4.16667C3.24619 18.3346 2.5 17.5884 2.5 16.668V5.0013C2.5 4.08083 3.24619 3.33464 4.16667 3.33464Z" stroke="#FDBA12" stroke-width="1.67" stroke-linecap="round" stroke-linejoin="round"></path>
                                            </svg>
                                            Monthly, Every ${addOrdinalSuffix(item?.RepeatAt)}
                                        </div>
                                    </div>
                                </div>
                                ` : ''
                                }
                            </div>
                            <div class="flex flex-1 flex-col px-3 md:px-6 gap-5">
                                <div>
                                    <p class="text-sm md:text-base font-semibold text-cloudy-90 uppercase mb-1">TO</p>
                                    <p class="text-lg md:text-xl font-medium md:font-normal text-cloudy-120">${receipent?.sendTo}</p>
                                </div>
                                <div class="hidden">
                                    <span class="text-base flex flex-col text-start justify-start md:inline-flex md:flex-row md:items-center flex-wrap gap-2 font-medium text-cloudy-90">
                                        With
                                        <span class="inline-flex items-center badge badge-md badge-primary font-medium cursor-pointer">
                                            Action Needed - Send Hard Copy
                                        </span>
                                    </span>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            
        `;
    })

    $("#emailautomation-list").html(html);
}
function getEmailAutomationDetail(id) {
    $.ajax({
        url: "/InvoiceWarehouse/GetListEmailAutomationById",
        method: 'POST',
        dataType: 'JSON',
        data: {
            id
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            toggleDrawer('drawer_email_template-id', '', 'z-50')
            const data = response?.data;
            prepareDetailDrawer(data)
            
        },
        error: function (error) {
            alert('Error: ' + error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });

}

function prepareDetailDrawer(data) {
    const receipent = receipentLabelEmail.filter(x => x.code == data?.Code)?.pop();
    const receipentArr = receipent?.sendTo?.split(",");
    const isAutomation = allowedEmailAutomation.includes(data?.Code)
    let htmlRecipent = "";
    $("#info-receipent").html(htmlRecipent);
    let htmlParameters = "";
    $("#parametersContainer").html(htmlParameters);

    $("#email-id").val(data?.ID);
    $("#email-name").val(data?.Name);
    $("#input_email_subject").val(data?.Subject).trigger('input');
    $("#email-code").val(data?.Code);
    tinymce.get('preview_text-id').setContent(data?.Body);
    $("#count_day-id").val(data?.RepeatAt).change();

    (receipentArr ?? [])?.forEach((item) => {
        htmlRecipent += `
                <label class="inline-flex items-center text-secondary-900 text-sm font-medium cursor-pointer border rounded-lg p-3 select-none border-secondary-100">
                    ${item}
                </label>
                `
    })
    $("#info-receipent").html(htmlRecipent);

    (receipent?.parameters ?? []).forEach((item) => {
        htmlParameters += `
                    <span class="inline-flex items-center badge badge-blue2 font-medium cursor-pointer" onclick="addQuickWord('${item?.value}')">
                        ${item?.label}
                    </span>
                `
    })
    $("#parametersContainer").html(htmlParameters);

    if (isAutomation) {
        $("#repeat-section").show();
    } else {
        $("#repeat-section").hide();
    }
}

function SubmitData() {
    const ID = $("#email-id").val();
    const Name = $("#email-name").val();
    const Subject = $("#input_email_subject").val();
    const Body = encodeURIComponent(tinymce.get('preview_text-id').getContent());
    const Code = $("#email-code").val();
    const isAutomation = allowedEmailAutomation.includes(Code)
    let RepeatAt = $("#count_day-id option:selected").val();
    RepeatAt = isAutomation ? RepeatAt : 0;

    $.ajax({
        url: "/InvoiceWarehouse/UpdateEmailTemplate",
        method: 'POST',
        dataType: 'JSON',
        data: {
            ID,
            Name,
            Subject,
            Body,
            RepeatAt
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            toggleDrawer('drawer_email_template-id', '', 'z-50');
            toggleSnackbar('snackbar-id', 'other', '', '', 'Template Updated');
            getListEmailAutomation();

        },
        error: function (error) {
            alert('Error: ' + error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });
}

function addQuickWord(quickWord) {
    let currentValue = tinymce.get('preview_text-id').getContent()
    currentValue += `${quickWord} `
    tinymce.get('preview_text-id').setContent(currentValue);
}