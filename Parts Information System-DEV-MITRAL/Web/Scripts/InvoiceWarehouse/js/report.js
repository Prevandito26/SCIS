function detailDrawerList(drawerID, type, documentId) {
    $.ajax({
        url: "/InvoiceWarehouse/GetDocumentById",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        data: {
            DocumentId: documentId
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            detailInvoice(drawerID, type, response)
        },
        error: function (error) {
            alert('Error: ' + error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });

}

function detailInvoice(drawerID, status, data) {
    toggleDrawer(drawerID, status)
    invoiceContent(status, data)
}

function invoiceContent(status, data) {
    let invoiceNumber = document.getElementById("invoice_number-detail-id");
    let invoiceDate = document.getElementById("invoice_date_col-id");
    let companyName = document.getElementById("companyname-id");
    let tax = document.getElementById("tax_col-id");
    let contractNumber = document.getElementById("contract_col-id");
    let submitteddate = document.getElementById("submitteddate-id");
    let docNumber = document.getElementById("doc_number-detail-id");
    let historyButton = document.getElementById('history_button-id');
    historyButton.setAttribute("onclick", `openModalFileHistory()`)
    // clear first
    //console.log(data)
    //console.log(data?.InvoiceDate)
    $("#documentId").text(data?.DocumentID);
    docNumber.innerHTML = data?.DocumentNumber;
    submitteddate.innerHTML = formatDate(data?.CreatedDate);
    companyName.innerHTML = data?.CompanyName;
    invoiceNumber.innerHTML = data?.InvoiceNumber;
    invoiceDate.innerHTML = formatDate(data?.InvoiceDate);
    tax.innerHTML = data?.FakturPajakNumber;
    contractNumber.innerHTML = data?.ContractNumber;

    let htmlStatus = '';
    $("#status_detail_id").html(htmlStatus);
    const orange = ['Need Verification', 'Need Approval', 'Action Needed - Revision Required', 'Action Needed - Waiting For Hard Copy'];
    const statusReport = data?.StatusDescriptionReport;
    if (orange.includes(statusReport)) {
        htmlStatus = `<div class="flex items-center">
                    <div class="flex items-center justify-center rounded-full h-10 w-10 me-3" id="status_detail_icon-id"><img src="/Images/InvoiceWarehouse/images/icons/round-warning-filled.svg" alt="warning"></div>
                    <div class="flex flex-col">
                      <span class="text-secondary-900" id="status_detail_name-id">${statusReport}</span>
                      <span class="text-gray_2-500 font-normal" id="status_detail_name_file-id"></span>
                    </div>
                  </div>`
    } else if (statusReport == 'Submitted To Finance') {
        htmlStatus = `<div class="flex items-center">
                    <div class="flex items-center justify-center rounded-full h-10 w-10 me-3" id="status_detail_icon-id"><img src="/Images/InvoiceWarehouse/images/icons/AccessTimeFilled2.svg" alt="access time blue"></div>
                    <div class="flex flex-col">
                      <span class="text-secondary-900" id="status_detail_name-id">${statusReport}</span>
                      <span class="text-gray_2-500 font-normal" id="status_detail_name_file-id"></span>
                    </div>
                  </div>`
    } else if (statusReport == 'Completed') {
        htmlStatus = `<div class="flex items-center">
                    <div class="flex items-center justify-center rounded-full h-10 w-10 me-3" id="status_detail_icon-id"><img src="/Images/InvoiceWarehouse/images/icons/round-check-filled.svg" alt="check"></div>
                    <div class="flex flex-col">
                      <span class="text-secondary-900" id="status_detail_name-id">${statusReport}</span>
                      <span class="text-gray_2-500 font-normal" id="status_detail_name_file-id"></span>
                    </div>
                  </div>`
    } else if (statusReport == 'Rejected') {
        htmlStatus = `<div class="flex items-center">
                    <div class="flex items-center justify-center rounded-full h-10 w-10 me-3" id="status_detail_icon-id"><img src="/Images/InvoiceWarehouse/images/icons/round-alert-filled.svg" alt="alert"></div>
                    <div class="flex flex-col">
                      <span class="text-secondary-900" id="status_detail_name-id">${statusReport}</span>
                      <span class="text-gray_2-500 font-normal" id="status_detail_name_file-id"></span>
                    </div>
                  </div>`
    }
    $("#status_detail-id").html(htmlStatus);

    if (data?.PricingDetail) {
        let htmlTable = '';
        let totalAmount = 0;
        (data?.PricingDetail ?? []).forEach((item) => {
            htmlTable += `<tr>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 w-8/12">
                            ${item?.Description}
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap w-1/12">
                            ${item?.Qty}
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 bg-cloudy-10 w-8/12">
                            ${IdrFormat(item?.Rate)}
                        </td>
                        <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 bg-cloudy-10 w-8/12 whitespace-nowrap">
                            ${IdrFormat(item?.Amount)}
                        </td>
                        </tr>
             `;

            totalAmount = totalAmount + item?.Amount;
        })
        $("#table-pricing-detail-data,#table-pricing-detail-data-draft").html(htmlTable)
        $("#table-pricing-detail-amount,#totalamount").text(IdrFormat(totalAmount))
    } else {
        $("#table-pricing-detail").hide();
    }

    if (data?.Files) {
        renderTableSupportingFilesNotDraft(data?.Files);
    } else {
        $("#table-supporting-files").hide();
    }
}

const renderTableSupportingFilesNotDraft = (files) => {
    let htmlTable = '';
    let indexumber = 1;

    (files ?? []).forEach((item) => {
        let labelStatus = `
                    <div class="flex items-center justify-between">
                        <label class="inline-flex items-center badge badge-blue cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-blue_2-500"></span>${item?.FilesStatusDescription}
                        </label>
                    </div>
                `

        if ([8].includes(item?.FilesStatus)) {
            labelStatus = `
                    <div class="flex items-center justify-between cursor-pointer" onclick="openModalRevisionNote('${item?.FilesId}')">
                        <label class="inline-flex items-center badge badge-warning cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-warning-500"></span>
                            ${item?.FilesStatusDescription}
                        </label>
                      </div>
                    `
        } else if (item?.FilesStatus == 9) {
            labelStatus = `
                    <div class="flex items-center justify-between">
                        <label class="inline-flex items-center badge badge-green cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-green-500"></span>Approved
                        </label>
                    </div>
                `
        } else if (item?.FilesStatus == -1) {
            labelStatus = `
                    <div class="flex items-center justify-between">
                        <label class="inline-flex items-center badge badge-error cursor-pointer font-medium">
                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-error-500"></span>${item?.FilesStatusDescription}
                        </label>
                    </div>
                `
        }

        htmlTable += `

            <tr>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10">
                    ${indexumber}
                </td>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${item?.FilesName}
                </td>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${item?.TypeDescription}
                </td>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-right border border-cloudy-140 whitespace-nowrap" id="detail_action1-id">
                    <div class="flex items-center justify-center gap-2">
                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-blue-90 cursor-pointer"
                                onclick="previewPdf('${item?.FilesName}')">
                            <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" alt="eye">
                        </div>
                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-cloudy-90 cursor-pointer"
                                onclick="downloadPdf('${item?.FilesName}')">
                            <img src="/Images/InvoiceWarehouse/images/icons/download.svg" alt="download">
                        </div>
                    </div>
                </td>
                <td class="px-6 py-4 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 bg-cloudy-10 whitespace-nowrap" id="detail_decision1-id">
                    ${labelStatus}
                </td>
            </tr>

             `;
        indexumber++;
    })
    $("#table-supporting-files-data").html(htmlTable)
}