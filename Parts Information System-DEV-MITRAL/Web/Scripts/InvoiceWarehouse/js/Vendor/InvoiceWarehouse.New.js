$(document).ready(function () { });
//let date = Date();
//let formattedNow = '';
async function UploadFiles() {
    let formData = new FormData();
    (filesUploaded ?? []).forEach((item) => {
        (item?.files ?? []).forEach((child) => {
            formData.append("files[]", child, item?.newFileName);
        })
    })
    await PostUploadFiles(formData)
}

async function PostUploadFiles(formData) {
    $.ajax({
        type: "POST",
        url: "UploadFiles",
        data: formData,
        contentType: false,
        processData: false,
        success: function (response) {
            //alert(response);
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}

async function saveDocument(drawerID, type, confirmID) {
    let invoiceNumber = $('#invoice_number-id').val(),
        invoiceDate = $('#invoice-date').val(),
        fakturPajakNumber = $('#faktur-pajak').val(),
        contractNumber = $('#contract-number').val(),
        documentId = $("#document-id").val(),

        whtTaxRate = $("#whtTax").val(),
        TotalAmountWhtTax = $("#whtTaxVal").text(),

        taxRate = $("#ddtaxvalue").val(),
        TotalAmountBaseTax = $("#totalamountwithtaxVal").text(),

        TotalAmountTax = $("#subtotalAmountVal").text();

    let descriptions = document.getElementsByName("desc[]");
    let quantities = document.getElementsByName("qty[]");
    let rates = document.getElementsByName("rate[]");
    let amounts = document.getElementsByName("amount[]");

    let pricingDetailsRequests = [];

    for (let i = 0; i < descriptions.length; i++) {
        let pricingDetailsRequest = {
            Description: descriptions[i].value,
            Qty: quantities[i].value,
            Rate: rates[i].value,
            Amount: amounts[i].value
        };

        pricingDetailsRequests.push(pricingDetailsRequest);
    }

    //supporting files
    let filesRequests = [];
    (filesUploaded ?? []).forEach((item) => {
        if (item?.files?.length <= 0) {
            filesRequests.push({
                Type: item?.fileTypeId,
                FilesName: item?.fileName,
                FilesId: item?.id
            })
        }
        (item?.files ?? []).forEach((child) => {
            filesRequests.push({
                Type: item?.fileTypeId,
                FilesName: item?.newFileName,
                FilesId: item?.id
            })
        })
    })

    if (pricingDetailsRequests.length <= 0) {
        toggleSnackbar("snackbar-id", 'rejected', '', 'success', 'Good and Service must require at least 1 data');
        return false;
    }

    if (!filesRequests?.some(x => x.Type == 1)) {
        toggleSnackbar("snackbar-id", 'rejected', '', 'success', 'File Invoice Required');
        return false;
    }
  
    if (filesRequests.length > 0) {
        await UploadFiles();
    }

    let paramInput = {
        "InvoiceNumber": invoiceNumber,
        "InvoiceDate": invoiceDate,
        "FakturPajakNumber": fakturPajakNumber,
        "ContractNumber": contractNumber,
        "InsertAs": type,
        "PricingDetails": pricingDetailsRequests,
        "FilesRequest": filesRequests,
        "DocumentID": documentId,
        "WhtTax": whtTaxRate, // wht tax rate
        "TotalAmountWhtTax": TotalAmountWhtTax, // TotalAmountWhtTax
        "TaxValue": taxRate, // tax rate
        "TotalAmountBaseTax": TotalAmountBaseTax, // TotalAmountBaseTax
        "TotalAmountTax": TotalAmountTax, // total amount fix tax
    };

    $.ajax({
        url: "InsertData",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        data: paramInput,
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            if (response?.Status == -2) {
                toggleSnackbar("snackbar-id", 'rejected', '', 'success', response?.Message);
            } else {
                toggleDrawer(drawerID, type);
                toggleSnackbar("snackbar-id", type, response?.InvoiceNumber);
                GenerateTable(null);
                GetCountData();
            }
        },
        error: function (error) {
            alert('Error: ' + error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });
}

const onResubmitDocument = async () => {
    const filterByType = filesUploadedForRevision?.filter(x => [8, 9].includes(x?.FilesStatus) && x?.file != null);
    const formData = new FormData();
    let filesNameParam = []
    filterByType?.forEach((item) => {
        if (item?.file) {
            formData.append("files[]", item?.file, item?.newFileName);
        }
        filesNameParam.push({
            FilesId: item?.FilesId,
            FilesName: item?.newFileName,
            FilesStatus: item?.FilesStatus,
            RevisedReason: item?.RevisionNote
        })
    })
    if (filterByType.length > 0) {
        await PostUploadFiles(formData)

        const documentId = $("#document-id").val()
        const paramInput = {
            documentId,
            files: filesNameParam
        }

        $.ajax({
            url: "UpdateFilesRevisionNote",
            method: 'POST',
            dataType: 'JSON',
            cache: false,
            data: paramInput,
            beforeSend: function () {
                toggleModalDialog('modal_loading-id')
            },
            success: function (response) {
                toggleDrawer('drawer_document_detail-id', 'action_needed-revise');
                const invoiceNumber = $("#invoice_number-id").val();
                toggleSnackbar("snackbar-id", 'revision', invoiceNumber, 'success');
                window.location.reload();
            },
            error: function (error) {
                alert('Error: ' + error);
            },
            complete: function () {
                toggleModalDialog('modal_loading-id')
            },
        });
    }
}
function addRowGoods() {
    // Get the tbody element
    let tbody = document.querySelector("#goods_services-id tbody");

    // Insert a new row at the end of the tbody
    let newRow = tbody.insertRow(tbody.rows.length);

    // Insert cells in the new row
    let cell1 = newRow.insertCell(0);
    let cell2 = newRow.insertCell(1);
    let cell3 = newRow.insertCell(2);
    let cell4 = newRow.insertCell(3);
    let cell5 = newRow.insertCell(4);

    // Add classes to the cells
    cell1.className = "px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 md:w-96 bg-white"; // description class
    cell2.className = "px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 md:w-24 whitespace-nowrap bg-white"; // qty class
    cell3.className = "px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 text-right md:w-48 bg-white"; // rate class
    cell4.className = "px-6 py-4 text-sm font-medium text-secondary-900 border border-cloudy-140 text-right md:w-48 bg-cloudy-30 whitespace-nowrap"; // amount class
    cell5.className = "px-4 py-4 text-sm font-medium text-center bg-white border md:px-6 md:py-4 text-secondary-900 border-cloudy-140 md:w-20 whitespace-nowrap"; // action class

    // Set the content of cells (you can set this dynamically based on user input)
    cell1.innerHTML = '<input type="text" name="desc[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap" id="pricingdetaildesc_' + countRowGoods + '">';
    cell2.innerHTML = '<input type="number" name="qty[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap" id="pricingdetailqty_' + countRowGoods + '" onkeyup="calculate(' + countRowGoods + ')">';
    cell3.innerHTML = '<input type="number" name="rate[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap text-right" id="pricingdetailrate_' + countRowGoods + '" onkeyup="calculate(' + countRowGoods + ')">';
    cell4.innerHTML = '<input type="text" name="amount[]" class="text-sm font-medium text-secondary-900 w-full outline-none whitespace-nowrap bg-cloudy-30 text-right" id="pricingdetailamount_' + countRowGoods + '" disabled hidden><span id="pricingdetailamountval_' + countRowGoods + '"></span>';
    cell5.innerHTML = `

    <div class="flex items-center justify-center gap-2">
        <div class="flex items-center justify-center w-6 h-6 rounded cursor-pointer shadow-one bg-red-90" onclick="removeRowGoods(this)">
        <img src="/Images/InvoiceWarehouse/images/icons/material-symbols_delete.svg" alt="delete">
        </div>
    </div>

    `;

    countRowGoods++;
}

function calculate(index) {
    let total = 0;
    let qty = $("#pricingdetailqty_" + index+"").val();
    let rate = $("#pricingdetailrate_" + index + "").val();
    let amount = qty * rate;
    $("#pricingdetailamount_" + index + "").val(amount);
    $("#pricingdetailamountval_" + index + "").text(parseIntToIdr(amount));

    let amountInputs = document.querySelectorAll('input[name="amount[]"]');
    amountInputs.forEach(function (input) {
        total += parseFloat(input.value);
    });
    $("#totalamount").text(parseIntToIdr(total));
    $("#totalamountVal").text(total);

    // WHT tax
    let whtTaxRate = $("#whtTax").val(); // WhtTax rate
    let amountWhtTax = calculateTaxByNumber(total, whtTaxRate);//total * (1 + whtTaxRate / 100);
    $("#whtTaxLabel").text(parseIntToIdr(amountWhtTax)); 
    $("#whtTaxVal").text(amountWhtTax); // TotalAmountWhtTax

    // Tax 
    let taxRate = $("#ddtaxvalue").val(); // tax rate
    let amountWithTax = calculateTaxByNumber(total, taxRate);
    $("#totalamountwithtax").text(parseIntToIdr(amountWithTax));
    $("#totalamountwithtaxVal").text(amountWithTax);  //TotalAmountBaseTax

    // calc subtotal amount
    let subtotalAmount = total + amountWhtTax + amountWithTax;
    $("#subtotalAmount").text(parseIntToIdr(subtotalAmount));
    $("#subtotalAmountVal").text(subtotalAmount); //TotalAmountTax
}

function removeLastRow() {
    // Get the tbody element
    let tbody = document.querySelector("#goods_services-id tbody");
    let removeBtnEl = document.getElementById("remove_goods_row-id");

    // Check if there is at least one row in the tbody
    if (tbody.rows.length >= 1) {
        removeBtnEl.classList.remove("hidden")
        removeBtnEl.classList.add("inline-flex")
        // Remove the last row
        tbody.deleteRow(tbody.rows.length - 1);
    }

    if (tbody.rows.length == 0) {
        removeBtnEl.classList.add("hidden")
        removeBtnEl.classList.remove("inline-flex")
    }
    calculate(countRowGoods);
    countRowGoods--;
}

function handleDragOver(event) {
    event.preventDefault();
    event.dataTransfer.dropEffect = 'copy';
}

function handleFileDrop(event, inputID, buttonID, tableID, dropzoneID, type = 'single') {
    event.preventDefault();

    let fileInput = document.getElementById(inputID);
    let buttonUpload = document.getElementById(buttonID);
    let dropZone = document.getElementById(dropzoneID);
    let fileTable = document.getElementById(tableID);
    let fileTypeId = 0;
    if (inputID == 'upload_invoice_pajak_input-id') {
        fileTypeId = 1
    } else if (inputID == 'upload_bast_input-id') {
        fileTypeId = 2
    } else if (inputID == 'upload_other_doc_input-id') {
        fileTypeId = 3
    }
    if (event.dataTransfer.items) {
        if (type == 'single' && event.dataTransfer.items[0].kind === 'file') {
            let file = event.dataTransfer.items[0].getAsFile();
            filesUploaded = [...filesUploaded, { fileTypeId, idUnique: randomId(), newFileName: FormatFileName(file?.name), files: [file] }];
            renderTableSupportingFiles(inputID, buttonID, tableID, dropzoneID, type, fileTypeId)
        } else {
            for (let i = 0; i < event.dataTransfer.items.length; i++) {
                if (event.dataTransfer.items[i].kind === 'file') {
                    let file = event.dataTransfer.items[i].getAsFile();
                    filesUploaded = [...filesUploaded, { fileTypeId, idUnique: randomId(), newFileName: FormatFileName(file?.name), files: [file] }];
                }
            }
            renderTableSupportingFiles(inputID, buttonID, tableID, dropzoneID, type, fileTypeId)
        }
    }
}

function handleFileDropRevisionFile(event,type = 'single') {
    event.preventDefault();
    if (event.dataTransfer.items) {
        if (type == 'single' && event.dataTransfer.items[0].kind === 'file') {
            let file = event.dataTransfer.items[0].getAsFile();
            var dataTransfer = new DataTransfer();
            dataTransfer.items.add(file);
            renderTableSelectedRevision(dataTransfer?.files, 'upload_files_revise_input-id', 'upload_files_revise-id', 'upload_files_revise_table-id','upload_files_revise_btn-id')
        }
    }
}
function handleFileSelect(inputID, buttonID, tableID, dropzoneID, type = 'single', files) {
    let fileInput = document.getElementById(inputID);
    let fileTypeId = 0;

    if (inputID == 'upload_invoice_pajak_input-id') {
        fileTypeId = 1
    } else if (inputID == 'upload_bast_input-id') {
        fileTypeId = 2
    } else if (inputID == 'upload_other_doc_input-id') {
        fileTypeId = 3
    }

    fileInput.addEventListener('change', function (event) {
        if (files == null) {
            files = event.target.files;
        }
        if (files.length > 0) {
            Array.from(files).forEach((item) => {
                filesUploaded = [...filesUploaded, { fileTypeId, idUnique: randomId(), newFileName: FormatFileName(item?.name), files: [item] }]
            })
        }
        renderTableSupportingFiles(inputID, buttonID, tableID, dropzoneID, type, fileTypeId)
    });
    fileInput.value = null
}

function handleFileSelectRevisionNote(inputID, buttonID, tableID, dropzoneID, type = 'single') {
    let fileInput = document.getElementById(inputID);
    let dropZone = document.getElementById(dropzoneID);
    let fileTable = document.getElementById(tableID);
    let tbody = fileTable.querySelector("tbody");
    let buttonUpload = document.getElementById(buttonID);

    fileInput.addEventListener('change', function (event) {
        var files = event.target.files;
        renderTableSelectedRevision(files, inputID, dropzoneID, tableID, buttonID)
    });
}

const renderTableSelectedRevision = (files, inputID, dropzoneID, tableID, buttonID) => {
    if (files.length > 0) {
        let dropZone = document.getElementById(dropzoneID);
        let fileTable = document.getElementById(tableID);
        let tbody = fileTable.querySelector("tbody");
        let buttonUpload = document.getElementById(buttonID);

        dropZone.classList.remove("hidden", "flex");
        dropZone.classList.add("hidden");

        fileTable.classList.remove("hidden", "block");
        fileTable.classList.add("block");

        const htmlTableData = `
            <tr>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 text-center w-1 rounded-bl-lg">
                    1
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${files[0]?.name}
                </td>
                <td class="px-3 py-3 text-sm text-secondary-900 border border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                    ${formatDate(new Date())}
                </td>
                <td class="px-3 py-3 text-sm font-medium text-secondary-900 text-left border border-cloudy-140 bg-cloudy-10 rounded-br-lg whitespace-nowrap">
                    <div class="flex items-center justify-center gap-2">
                        <div class="flex items-center justify-center w-6 h-6 rounded shadow-one bg-red-90 cursor-pointer"
                                onclick="handleDeleteFileRevisionNote('${inputID}','${tableID}','${dropzoneID}','${buttonID}')">
                            <img src="/Images/InvoiceWarehouse/images/icons/material-symbols_delete.svg" alt="delete">
                        </div>
                    </div>
                </td>
            </tr>
            `

        tbody.innerHTML = htmlTableData
        buttonUpload.disabled = false
        selectedFileRevision = files
    }
}

const handleDeleteFileRevisionNote = (inputID, tableId, dropzoneID, buttonID) => {
    let fileInput = document.getElementById(inputID);
    let dropZone = document.getElementById(dropzoneID);
    let buttonUpload = document.getElementById(buttonID);
    buttonUpload.disabled = true
    fileInput.value = ''
    selectedFileRevision = null;
    let fileTable = document.getElementById(tableId);
    let tbody = fileTable.querySelector("tbody");
    tbody.innerHTML = ''

    dropZone.classList.add("hidden", "flex");
    dropZone.classList.remove("hidden");

    fileTable.classList.add("hidden", "block");
    fileTable.classList.remove("block");
}

const clearInputDrawerDocument = () => {
    filesUploaded = [];
    $("#document-id, #invoice_number-id, #invoice-date, #faktur-pajak, #contract-number").val('');
    $("#table-pricing-detail-data-draft").html('');
    $("#totalamount").text('');
    $("#totalamountVal").text('');
    $("#totalamountwithtax").text('');
    $("#whtTax").val('0');
    $("#whtTaxLabel").text('');
    $("#whtTaxVal").text('');
    $("#subtotalAmount").text('');
    $("#subtotalAmountVal").text('');
    rerenderTableSupportingFiles();
}

const openModalRevisionNote = (fileId) => {
    $("#revision-note").val('');
    toggleModalDialog('modal_status_revise-id', 'z-60', 'static', 'inline', 'action_needed-revise')
    $("#revision-note-file-id").val(fileId)
    const selectedData = filesUploadedForRevision?.filter(x => x?.FilesId == fileId)?.pop()
    $("#revision-note").val(selectedData?.RevisedReason);
    handleDeleteFileRevisionNote('upload_files_revise_input-id', 'upload_files_revise_table-id', 'upload_files_revise-id', 'upload_files_revise_btn-id')
}

const openUploadModalRevisionNote = () => {
    const selectedFileId = $("#revision-note-file-id").val();
    const revisionNoteData = $("#revision-note").val();
    toggleModalDialog('modal_status_revise-id');
    toggleModalDialog('modal_status_revise_upload-id', 'z-60', 'static', 'inline');
    let selectedFile = filesUploadedForRevision?.filter(x => x?.FilesId == selectedFileId)?.pop();
    selectedFile['RevisionNote'] = revisionNoteData
}

const onSubmitFileRevisionNote = () => {
    let filesInput = selectedFileRevision;
    if (filesInput.length > 0) {
        const selectedFileId = $("#revision-note-file-id").val();
        const uploadedFIle = filesInput[0]
        let selectedFile = filesUploadedForRevision?.filter(x => x?.FilesId == selectedFileId)?.pop();
        selectedFile['file'] = filesInput[0];
        selectedFile['FilesName'] = uploadedFIle?.name;
        selectedFile['newFileName'] = FormatFileName(uploadedFIle?.name);
        toggleModalDialog('modal_status_revise_upload-id', 'z-60', 'static', 'inline');
        renderTableSupportingFilesNotDraft();
    }
}
function FormatFileName(fileName) {
    let now = new Date();
    let formattedNow = now.getFullYear() + (now.getMonth() + 1).toString().padStart(2, '0') + now.getDate().toString().padStart(2, '0') + now.getHours().toString().padStart(2, '0') + now.getMinutes().toString().padStart(2, '0') + now.getSeconds().toString().padStart(2, '0');
    var fileExtension = fileName?.split('.')?.pop();
    var result = fileName?.replace('.' + fileExtension, '') + '_' + formattedNow + '.' + fileExtension;
    return result;
}