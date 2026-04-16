let purchaseOrderData = null;
let milestoneData = [];
let isTotalG = null;
let isPartial = false;
let isDataCurrency = "";
let isIncoming = false;
let isSubmit = false;
let isPoNO = null;
let dataDropdown = [];
let milestoneDataCheck = [];
let isValidate = false;
let isErr = [];

let modal = document.getElementById("myModal");
let totalPercentDiv = document.getElementById("totalPercentDiv");
let span = document.getElementsByClassName("close")[0];
let confirmBtn = document.getElementById("confirmBtn");

function updatePO(params) {
    isPoNO = params;
}

function showModal() {
    modal.style.display = "block";
    const isJquery = $('#table-inprogress').bootstrapTable('getData')[0]["PO_No"]
    if (isJquery) {
        fetchData(isJquery);
    }

}

function hideModal() {
    modal.style.display = "none";
}

span.onclick = function () {
    modal.style.display = "none";
}

window.onclick = function (event) {
    if (event.target === modal) {
        modal.style.display = "none";
    }
}

confirmBtn.onclick = function () {
    submitData();
}

function populateMilestoneOptions(index) {

    let select = document.querySelector(`select[name="milestonePayment-${index}"]`);
    if (select) {

        select.innerHTML = '';

        let defaultOption = document.createElement('option');
        defaultOption.text = 'Select Milestone Payment';
        defaultOption.value = '';
        defaultOption.hidden = true;
        select.appendChild(defaultOption);
        const isDataOption = milestoneData.filter((x) => x?.Code !== "FULL")
        isDataOption.forEach(item => {
            let option = document.createElement('option');
            option.value = item.Id;
            option.text = item.Name;
            select.appendChild(option);

        });
    }
}

function populateMilestoneDropdown(index, idx) {
    let select = document.querySelector(`select[name="isMilestone-${index}"]`);
    if (select) {

        select.innerHTML = '';

        let defaultOption = document.createElement('option');
        defaultOption.text = 'Select Milestone Payment';
        defaultOption.value = '';
        defaultOption.hidden = true;
        select.appendChild(defaultOption);

        if (milestoneData) {
            dataDropdown.forEach(item => {
                let option = document.createElement('option');
                option.value = item.value;
                option.text = item.text;
                select.appendChild(option);
            });
        }
    }
}

function updateMilestoneOptionsForNextRows(row, index, type, idAttachmentx) {
    const isIndex = parseInt(index)
    const isValue = row.value

    if (type === 'bast') populateMilestoneDropdown(isIndex + 1, isValue)
    else populateMilestoneOptions(isIndex + 1, isValue)
}

function populateCurrencyFields(index) {
    let currencyField = document.querySelector(`#isCurrency-${index}`);
    if (currencyField) {
        currencyField.innerHTML = '';
        let currencies = ['IDR', 'USD'];
        currencies.forEach(currency => {
            let option = document.createElement('option');
            option.value = currency;
            option.text = currency;
            currencyField.appendChild(option);
        });
    }
}

let formData = [];

function submitData() {
    isSubmit = true
    validateInputs();
    let isErrMsg = document.getElementById('isErrMsg');
    if (!isValidate && isErrMsg.textContent?.length === 0) {
        let dynamicInputs = document.querySelectorAll('#dynamicInputContainer .input-row');


        if (!isPartial) {
            const dateFullPayment = document.getElementById(`Payment Plan`)?.value
            const isMilestonePaymentFull = milestoneData.find((x) => x?.Code === "FULL")?.Id
            formData.push(
                {
                    MilestoneId: isMilestonePaymentFull,
                    MilestoneStatus: 1,
                    IdRequest: purchaseOrderData[0]?.IdRequest,
                    PO_Number: purchaseOrderData[0]?.PO_Number,
                    Currency: purchaseOrderData[0]?.Currency,
                    Amount: Math.floor(parseFloat(purchaseOrderData[0]?.SubTotal)),
                    Percentage: 100,
                    DueDate: new Date(dateFullPayment).toDateString(),
                }
            );
        } else {
            dynamicInputs.forEach(function (row) {
                let milestonePayment = row.querySelector(`select[name^="milestonePayment"]`)?.value;
                let amountInput = row.querySelector(`input[name^="amountInput"]`)?.value;
                let percentInput = row.querySelector(`input[name^="percentInput"]`)?.value;
                let dateInput = row.querySelector(`input[name^="paymentPlan"]`)?.value;
                formData.push(
                    {
                        MilestoneId: parseInt(milestonePayment),
                        MilestoneStatus: 1,
                        IdRequest: purchaseOrderData[0]?.IdRequest,
                        PO_Number: purchaseOrderData[0]?.PO_Number,
                        Currency: purchaseOrderData[0]?.Currency,
                        Amount: Math.floor(parseFloat(amountInput)),
                        Percentage: parseFloat(percentInput),
                        DueDate: new Date(dateInput).toDateString(),
                    }
                );
            });
        }

        ClickSubmit(2489)
    }
}

function fetchSubmitData() {
    let postUrl = 'MilestoneCreate';
    $.ajax({
        type: 'POST',
        url: postUrl,
        contentType: 'application/json',
        data: JSON.stringify(formData),
    }).done(function () {
        modal.style.display = "none";
        formData = []
    }).fail(function (msg) {
        console.log('FAIL', msg);
    }).always(function (msg) {
        console.log('ALWAYS', msg);
    });
}

function addInput() {
    let container = document.getElementById('dynamicInputContainer');
    let inputCount = container.querySelectorAll('.input-row').length;
    let newIndex = inputCount + 1;
    let newInputRow = document.createElement('tr');
    newInputRow.className = 'input-row';

    let previousDate = '';
    if (newIndex > 1) {
        let previousRow = container.querySelector(`tr:nth-child(${newIndex - 1})`);
        if (previousRow) {
            let previousDateInput = previousRow.querySelector('.form-control[type="date"]');
            previousDate = previousDateInput.value;
        }
    }

    newInputRow.innerHTML = `
        <td class="no" >${newIndex}</td>
        <td>
            <select onChange="updateMilestoneOptionsForNextRows(this, ${newIndex}); validateInputs();" name="milestonePayment-${newIndex}" id="milestonePayment-${newIndex}" style="height: 34px" class=" form-control custom-border-valid selectInput">
                <option hidden>Select Payment Milestone</option>
            </select>
        </td>
        <td><input disabled value="${isDataCurrency}" style=" border: 1px solid #FFAF10 !important;" type="text" id="currencyInput-${newIndex}" name="currencyInput-${newIndex}" class="form-control currency-input" placeholder=""/></td>
        <td><input style=" border: 1px solid #FFAF10 !important;" type="number" id="amountInput-${newIndex}" name="amountInput-${newIndex}" class="form-control amount-input" placeholder=""></td>
        <td><input min="0" max="100" style=" border: 1px solid #FFAF10 !important;" type="number"  id="percentInput-${newIndex}" name="percentInput-${newIndex}" class="form-control percent-input" placeholder="" step="1"></td>
        <td><input  onChange="setNextDate(this, ${newIndex})" style=" border: 1px solid #FFAF10 !important;" type="date" name="paymentPlan-${newIndex}" id="paymentPlan-${newIndex}" class="form-control" min="${getTomorrowDate(previousDate, newIndex)}"></td>
        ${newIndex > 2 ? `
        <td>
            <span onclick="removeInput(this)" style="cursor: pointer;">
                <svg width="24" height="24" style="margin-top: 3px;" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M3 6H5H21" stroke="#FC5369" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M19 6V20C19 20.5304 18.7893 21.0391 18.4142 21.4142C18.0391 21.7893 17.5304 22 17 22H7C6.46957 22 5.96086 21.7893 5.58579 21.4142C5.21071 21.0391 5 20.5304 5 20V6M8 6V4C8 3.46957 8.21071 2.96086 8.58579 2.58579C8.96086 2.21071 9.46957 2 10 2H14C14.5304 2 15.0391 2.21071 15.4142 2.58579C15.7893 2.96086 16 3.46957 16 4V6" stroke="#FC5369" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M10 11V17" stroke="#FC5369" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M14 11V17" stroke="#FC5369" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                </svg>
            </span>
        </td>
        ` : '<td><input type="text" hidden/></td>'}
    `;
    appendFunction(newInputRow, newIndex, container, previousDate);
}

function camelCaseToWords(s) {
    const result = s.replace(/([A-Z])/g, ' $1');
    return result.charAt(0).toUpperCase() + result.slice(1);
}

function validateField(input, value) {
    let isErrMsg = document.getElementById('isErrMsg');

    if (!value) {
        const isName = input?.name?.includes("Input") ? input?.name?.replace("Input", "") : input?.name
        isErr.push(camelCaseToWords(isName))
        input.style.setProperty('border', '1px solid rgb(255, 0, 0)', 'important');
        input.style.setProperty('background-color', 'rgba(255, 0, 0, 0.1)', 'important');
        isValidate = true;
    } else {
        input.style.setProperty('background-color', '');
        input.style.setProperty('border', '1px solid #FFAF10', 'important');
        isErrMsg.textContent = "";
        isValidate = false;
    }
}

function validateInputs() {
    let isValid = true;
    let rows = document.querySelectorAll('.input-row');
    const isPercent = parseFloat(document.getElementById('isTotalPercentPartial').textContent);
    let isErrMsg = document.getElementById('isErrMsg');
    isErr = []
    if (isPartial) {
        rows.forEach(function (row, index) {
            const isIndex = index + 1;
            let selectInput = document.getElementById(`milestonePayment-${isIndex}`);
            let amountInput = document.getElementById(`amountInput-${isIndex}`);
            let percentInput = document.getElementById(`percentInput-${isIndex}`);
            let dateInput = document.getElementById(`paymentPlan-${isIndex}`);

            validateField(selectInput, selectInput?.value);
            validateField(amountInput, amountInput?.value);
            validateField(percentInput, percentInput?.value);
            validateField(dateInput, dateInput?.value);


            if (!selectInput?.value || !amountInput?.value || !percentInput?.value || !dateInput?.value) {
                isValid = false;
            }
        });

        if (isPercent !== 100) {
            isErrMsg.textContent = "Percentage must equal to 100.00%";
            isValid = false;
        } else {
            isErrMsg.textContent = "";
        }
        if (isErr?.length && isSubmit) {
            isErrMsg.textContent = `${isErr?.toString()} is required`;
        }
    } else {
        let dateInput = document.getElementById(`Payment Plan`);
        validateField(dateInput, dateInput?.value);
        if (isErr?.length && isSubmit) {
            isErrMsg.textContent = `${isErr?.toString()} is required`;
        }
    }

    return isValid;
}


function setupInputListeners(newInputRow, newIndex) {
    let percentInput = newInputRow.querySelector(`input[name="percentInput-${newIndex}"]`);
    let amountInput = newInputRow.querySelector(`input[name="amountInput-${newIndex}"]`);
    let dateInput = newInputRow.querySelector(`input[name="paymentPlan-${newIndex}"]`);

    if (percentInput || amountInput || dateInput) {
        amountInput.addEventListener('input', function () {
            updatePercentage(this);
            updateTotalValues();
            validateInputs();
        });

        amountInput.addEventListener('keydown', function (event) {
            if (event.key === 'Backspace' || event.key === 'Delete') {
                updatePercentage(this);
                updateTotalValues();
                validateInputs();
            }
        });

        percentInput.addEventListener('input', function () {
            updateAmount(this);
            updateTotalValues();
            validateInputs();
        });

        percentInput.addEventListener('keydown', function (event) {
            if (event.key === 'Backspace' || event.key === 'Delete') {
                updateAmount(this);
                updateTotalValues();
                validateInputs();
            }
        });

        dateInput.addEventListener('input', function () {
            validateInputs();
        });
    }
}

function appendFunction(newInputRow, newIndex, container, previousDate) {
    container.appendChild(newInputRow);
    populateMilestoneDropdown(newIndex);
    updateRowNumbers();
    if (newIndex > 2) {
        setNextDate(previousDate, newIndex);
        populateMilestoneOptions(newIndex, document.querySelector(`#milestonePayment-${newIndex - 1}`)?.value);
    }

    setupInputListeners(newInputRow, newIndex);
}


function setNextDate(previousDate = '', isIndex) {
    let date = previousDate ? new Date(previousDate) : new Date();
    const isDate = getTomorrowDate(previousDate.value);
    let rows = document.querySelectorAll('.input-row');
    if (rows?.length > isIndex) {
        document.getElementById(`paymentPlan-${isIndex + 1}`).setAttribute('min', isDate)
    }
}

function getTomorrowDate(previousDate = '', isIndex) {
    let date = previousDate ? new Date(previousDate) : new Date();
    date.setDate(date.getDate() + 1);
    const isDate = date.toISOString().split('T')[0];
    return isDate;
}

function updateRowNumbers() {
    let rows = document.querySelectorAll('#dynamicInputContainer tr');
    rows.forEach((row, index) => {
        row.cells[0].innerText = index + 1;
    });
}


function removeInput(button) {

    const row = button.closest('.input-row');
    if (row) {

        row.parentElement.removeChild(row);
        updateRowNumbers();
        updateTotalValues();
    }
}


function updateTotalValues() {
    let percentInputs = document.querySelectorAll('.percent-input');
    let totalAmount = 0;
    let totalPercentage = 0;

    let amountInputs = document.querySelectorAll('.amount-input');
    amountInputs.forEach(function (input) {
        let value = parseFloat(input.value) || 0;
        totalAmount += value;
    });

    percentInputs.forEach(function (input) {
        let value = parseFloat(input.value) || 0;
        totalPercentage += value;
    });

    document.getElementById('isTotalPercentPartial').textContent = totalPercentage.toFixed(2) + '%';
    document.getElementById('totalPartialX').textContent = formatRupiah(totalAmount);
}

//function formatRupiah(angka) {
//    if (angka === null || angka === undefined) {
//        return "Rp0";
//    }

//    let isNegative = false;
//    if (angka < 0) {
//        isNegative = true;
//        angka = Math.abs(angka);
//    }

//    let separator;
//    if (angka) {
//        let number_string = angka.toString().replace(/[^,\d]/g, ''),
//            split = number_string.split(','),
//            sisa = split[0].length % 3,
//            rupiah = split[0].substr(0, sisa),
//            ribuan = split[0].substr(sisa).match(/\d{3}/gi);

//        if (ribuan) {
//            separator = sisa ? '.' : '';
//            rupiah += separator + ribuan.join('.');
//        }

//        rupiah = split[1] !== undefined ? rupiah + ',' + split[1] : rupiah;
//        return (isNegative ? '-' : '') + 'Rp' + rupiah;
//    } else {
//        return "Rp0";
//    }
//}

function formatRupiah(angka) {
    if (angka === null || angka === undefined) {
        return "Rp0";
    }

    let isNegative = angka < 0;
    angka = Math.abs(angka);

    let formatted = angka.toLocaleString('id-ID'); // Format otomatis sesuai format Rupiah

    return (isNegative ? '-' : '') + 'Rp' + formatted;
}


function updatePercentage(amountInput) {
    let totalAmount = purchaseOrderData[0]["SubTotal"] || 0;
    let percentInput = amountInput.closest('tr').querySelector('.percent-input');
    let amountValue = parseFloat(amountInput.value) || 0;

    if (totalAmount > 0) {
        let percentValue = (amountValue / totalAmount) * 100;
        let hasDecimal = percentValue.toString().includes('.');
        percentInput.value = hasDecimal ? percentValue.toFixed(2) : percentValue.toFixed();
    }
}

function updateAmount(percentInput) {
    let totalAmount = purchaseOrderData[0]["SubTotal"] || 0;
    let amountInput = percentInput.closest('tr').querySelector('.amount-input');
    let percentValue = parseFloat(percentInput.value) || 0;

    if (percentValue > 0) {
        let amountValue = (percentValue / 100) * totalAmount;
        let hasDecimal = amountValue.toString().includes('.');
        amountInput.value = hasDecimal ? amountValue.toFixed(2) : amountValue.toFixed();
    } else {
        amountInput.value = 0;
    }
}

function getIdFullPayment() {
    const idFullPayment = milestoneData.find((x) => x.Code === "FULL")?.Id || 0
    return parseInt(idFullPayment);
}

function getAmountFullPayment() {
    const subTotal = purchaseOrderData[0].SubTotal || 0;
    return parseInt(subTotal);
}

function addInputFullPayment() {
    document.getElementById('totalPartialX').textContent = rpToInt(String(getAmountFullPayment()));
    let container = document.getElementById('dynamicInputContainer');
    let inputCount = container.querySelectorAll('.input-row').length;
    let newIndex = inputCount + 1;
    let newInputRow = document.createElement('tr');

    let previousDate = '';
    if (newIndex > 1) {
        let previousRow = container.querySelector(`tr:nth-child(${newIndex - 1})`);
        if (previousRow) {
            let previousDateInput = previousRow.querySelector('.form-control[type="date"]');
            previousDate = previousDateInput.value;
        }
    }

    newInputRow.className = 'input-row';
    newInputRow.innerHTML = `
        <td class="no" >${newIndex}</td>
        <td>
            <select disabled name="selectInputFullPament" class="form-control custom-border-valid " style="height: 34px">
                <option value="${getIdFullPayment()}">Full Payment</option>
            </select>
        </td>
        <td><input disabled value="${isDataCurrency}" type="text" id="currencyInput-${newIndex}" name="currencyInput-${newIndex}" style=" border: 1px solid #FFAF10 !important;" class=" form-control currency-input" placeholder=""/></td>
        <td>
            <input disabled value="${getAmountFullPayment()}"  type="number" id="amountInputFull" name="amountInput-full" style=" border: 1px solid #FFAF10 !important;" class=" form-control amount-input" placeholder="">
        </td>
        <td>
            <input disabled value="100"  type="number" name="percentInput-full" style=" border: 1px solid #FFAF10 !important;" class=" form-control" placeholder="" min="0" max="100" step="1">
        </td>
        <td>
            <input key="Payment Plan" onChange="validateInputs(this, ${newIndex})" style=" border: 1px solid #FFAF10 !important;" type="date" name="Payment Plan" id="Payment Plan" class="form-control" min="${getTomorrowDate(previousDate, newIndex)}">
        </td>
        <td><input type="text" hidden/></td>
    `;
    container.appendChild(newInputRow);
    updateRowNumbers();
    populateCurrencyFields(newIndex);
    appendFunction(newInputRow, newIndex, container, "");
}


function addPartialPaymentMilestones() {
    let container = document.getElementById('dynamicInputContainer');
    container.innerHTML = '';
    for (let i = 0; i < 2; i++) {
        addInput();
    }
}

function removeAllMilestones() {
    let container = document.getElementById('dynamicInputContainer');
    container.innerHTML = '';
    addInputFullPayment();
}

let isOri = '#modal-content-form'
let originalContent = $(isOri).html();
$(isOri).data('original-content', originalContent);

function showLoadingSpinner() {
    let spinnerHtml = `
        <div class="d-flex justify-content-center align-items-center" style="height: 100%;">
            <div class="spinner-border text-primary" role="status">
                <span class="sr-only">Loading...</span>
            </div>
            <span class="ml-2">Loading...</span>
        </div>
    `;


    $(isOri).html(spinnerHtml);
}

function hideLoadingSpinner() {
    $(isOri).html(originalContent);
    handleRadio();
}

function handleRadio() {
    let isErrMsg = document.getElementById('isErrMsg');
    isErr = [];
    isErrMsg = "";
    document.querySelectorAll('input[name="option"]').forEach(function (radio) {
        radio.addEventListener('change', function () {
            document.getElementById("IDM").style.display = 'none';
            document.getElementById("SOW").style.display = 'none';
            document.getElementById('isTotalPercentPartial').textContent = '100%';

            if (purchaseOrderData?.length) {
                $('#amountInput-1').val(rpToInt(isTotalG || 0));
                $('#amountInputFull').val(rpToInt(isTotalG));
            }
            removeAllMilestones();
            if (this.value === '2') {

                document.getElementById("SOW").style.display = 'block';
                const isPono = $('#table-inprogress').bootstrapTable('getData')[0]["PO_No"]
                fetchMilestoneText(isPono);
                addPartialPaymentMilestones();
                populateMilestoneOptions(1);
                populateMilestoneOptions(2);
                document.getElementById("IDM").style.display = 'block';
                isPartial = true;
                $('#amountInputFull').val(rpToInt(isTotalG));

                document.getElementById('isTotalPercentPartial').textContent = '0%';
                document.getElementById('totalPartialX').textContent = '0';

            } else {
                isPartial = false;
                document.getElementById('totalPartialX').textContent = formatRupiah(purchaseOrderData[0]?.SubTotal || 0);

            }
        });
    });
}

function fetchMilestoneText(params) {
    const urlText = `GetMilestoneText?poNumber=${params}`
    $.post(urlText)
        .then((res) => {
            const isData = res?.result;
            const isDefaultText = `please complete your payment plan as per above payment term agreed <br/>`
            if (isData?.Text) document.getElementById("SOW").innerHTML = `<div class="p-3">${isDefaultText} ${isData?.Text}</div>`;
        })
        .fail((error) => {
            console.error('Error fetching PO data:', error);
        });
}

function rpToInt(rupiah) {
    if (!rupiah) {
        return 0
    }

    let cleanedString = rupiah?.replace(/Rp/g, '').replace(/\./g, '');

    let intValue;
    intValue = parseInt(cleanedString, 10);


    return intValue;
}

function fetchData(params) {
    showLoadingSpinner();
    let url0 = `GetByNoPO?poNumber=${params}`;
    $.get(url0)
        .then((res) => {
            purchaseOrderData = res?.result;
            if (purchaseOrderData) {
                getDataMilestone(params);
                let isTotal = purchaseOrderData[0]["SubTotal"];
                isDataCurrency = purchaseOrderData[0]?.Currency;
                $('#isTotalPercentPartial').text('100%');
                $('#totalPartialX').text(formatRupiah(isTotal));
                $('#isTotal').text(isTotal);
                $('#subTotal').text(formatRupiah(isTotal));
                $('#isTotalInput').val(isTotal);
                $('#amountInput').val(isTotal);

                $('#isCurrency').text(isDataCurrency);
                populateCurrencyFields(1);

            }
        })
        .fail((error) => {
            console.error('Error fetching PO data:', error);
        });

    let url1 = 'GetByMilestoneStatus';
    $.get(url1)
        .then((res) => {
            milestoneData = res?.result;
            $('#amountInput, #percentInput').prop('disabled', false);
            if (purchaseOrderData?.length) {
                let isTotal = purchaseOrderData[0]["SubTotal"] || 0;
                isDataCurrency = purchaseOrderData[0]?.Currency;

                hideLoadingSpinner();
                removeAllMilestones();
                $('#amountInputFull').val(isTotal);
                $('#isTotalPercentPartial').text('100%');
                $('#totalPartialX').text(formatRupiah(isTotal));
            }
        })
        .fail((error) => {
            console.error('Error fetching milestone status:', error);

            hideLoadingSpinner();
        });

    // Show loading animation
    if (!milestoneDataCheck?.length && isIncoming) {
        fetchDataActualPlan(params)
    }
}


let isOriBodyPlan = '#bodyPlan'
let originalContentBodyPlan = $(isOriBodyPlan).html();
$(isOriBodyPlan).data('original-content-bodyPlan', originalContentBodyPlan);


let isOriBodyActual = '#bodyActual'
let originalContentBodyActual = $(isOriBodyActual).html();
$(isOriBodyActual).data('original-content-bodyPlan', originalContentBodyActual);

function showLoadingTable() {
    let spinnerHtml = `
        <tr id="loadingPlanRow" class="animate-pulse">
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
        </tr>
    `;
    let spinnerHtmlActual = `
        <tr id="loadingActualRow" class="animate-pulse">
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
                    <td  class="w-full text-center">Loading...</td>
        </tr>
    `;
    $(isOriBodyPlan).html(spinnerHtml);
    $(isOriBodyActual).html(spinnerHtmlActual);
}

function hideLoadingTable() {
    $(isOriBodyPlan).html(originalContentBodyPlan);
    $(isOriBodyActual).html(originalContentBodyActual);
}

function fetchDataActualPlan(params) {
    showLoadingTable();
    $('#actualPlan').show();

    let url2 = `GetListActualPlan`;
    $.ajax({
        url: url2,
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ poNumber: params }),
        success: function (res) {
            if (res.status === "SUCCESS") {
                milestoneDataCheck = res.result;
                if (milestoneDataCheck?.length) {
                    hideLoadingTable();
                    let tmpTotalActual = 0;
                    let tmpTotalDiff = 0;

                    milestoneDataCheck.forEach((item, index) => {
                        appendMilestoneToTableActual(item, index + 1);
                        appendMilestoneToTablePlan(item, index + 1);
                        tmpTotalActual += item?.ActualAmount;
                        tmpTotalDiff += item?.ActualAmount ? (item?.ActualAmount - item?.Amount) : 0;
                    });
                    $('#selectInput, #amountInput, #percentInput').prop('disabled', false);

                    let isActualPlan = document.getElementById("actualPlan");
                    isActualPlan.style.display = 'block';
                    $('#actualAmount').text(formatRupiah(tmpTotalActual));
                    $('#totalDiff').text(formatRupiah(tmpTotalDiff));


                } else {
                    hideActualPlan();
                }
            } else {
                console.error('Failed to fetch milestone list:', res.result);
                // Hide loading animation in case of error
                $('#loadingPlanRow').hide();
                $('#loadingActualRow').hide();
            }
        },
        error: function (error) {
            console.error('Error fetching milestone list:', error);
            // Hide loading animation in case of error
            $('#loadingPlanRow').hide();
            $('#loadingActualRow').hide();
        }
    });
}

function getDataMilestone(id) {
    let url4 = `MilestoneDropdown?poNumber=${id}`;
    $.post(url4)
        .then((res) => {
            dataDropdown = res?.result?.map(item => ({
                value: item.MilestoneId,
                text: item.Name,
                id: item.Id
            }));

            if (optionMilestone) {
                let inputMilestone = $('.isMilestone-0');
                inputMilestone.empty();
                if (dataDropdown) {
                    dataDropdown.forEach(item => {
                        inputMilestone.append($('<option>', {
                            value: item.value,
                            text: item.text
                        }));
                    });
                }
            }
        })
        .fail((error) => {
            console.error('Error fetching milestone status:', error);
        });
}

function checkMilestoneActive(params) {
    if ($('#IsBop').val() === "1") {
        showModal()
    } else {
        if ($("#ChkPrePayment").is(":checked")) {
            ClickSubmitPrepay();
        } else {
            ClickSubmit(params);
        }
    }
}

function appendMilestoneToTablePlan(item, index) {
    const dueDate = item["DueDate"] ? new Date(parseInt(item["DueDate"].substr(6))).toISOString().split('T')[0] : 0;
    const milestoneName = item["Name"] || '';
    const currency = item.Currency || 'IDR';
    const amount = item.Amount != null ? item.Amount : '';
    const isAmount = formatRupiah(amount);
    const percentage = item.Percentage != null ? item.Percentage + "%" : '';

    const rowPlan = `
    <tr>
        <td style="text-align: center; ">${index}</td>
        <td>
            <input disabled style="width: 100%; border: 1px solid #FFAF10;" type="text"
                   name="milestoneFullPayment-${index}" class="custom-border-valid  form-control" value="${milestoneName}">
        </td>
        <td>
            <input disabled style="width: 100%; border: 1px solid #FFAF10; text-align: center;" type="text"
                   name="currency-${index}" class="custom-border-valid  form-control" value="${currency}">
        </td>
        <td>
            <input disabled style="width: 100%; border: 1px solid #FFAF10;" type="text"
                   name="amountPlan-${index}" class="custom-border-valid  form-control" value="${isAmount}">
        </td>
        <td class="items-center">
            <input disabled style="width: 100%; border: 1px solid #FFAF10; " type="text"
                   name="percentInputPlan-${index}" class="custom-border-valid form-control text-center" value="${percentage}" >
        </td>
        <td style="text-align: center;"><input disabled style="width: 100%;"  type="text" name="DueDate" class="custom-border-valid form-control" value="${dueDate}"></td>
    </tr>
    `;

    $('#bodyPlan').append(rowPlan);
}

function appendMilestoneToTableActual(item, index) {
    const actualDate = item["ActualDate"] ? new Date(parseInt(item["ActualDate"].substr(6))).toISOString().split('T')[0] : 0;
    const actualAmount = item["ActualAmount"] != null ? formatRupiah(item["ActualAmount"]) : 0;
    const diffAmount = item["ActualAmount"] > 0 ? (item?.ActualAmount - item?.Amount) : 0;
    let isMilestoneStatus = item["MilestoneStatus"] ?? ''
    if (item?.MilestoneStatus === 2) {
        isMilestoneStatus = "Bast"
    } else if (item?.MilestoneStatus === 3) {
        isMilestoneStatus = "Invoice";
    } else if (item?.MilestoneStatus === 1 && new Date() > item?.DueDate) {
        isMilestoneStatus = "Outstanding"
    } else if (item?.MilestoneStatus === 1 && new Date() <= item?.DueDate) {
        isMilestoneStatus = "Created"
    } else {
        isMilestoneStatus = "Created"
    }
    const actualDateInput = actualDate
        ? `<input disabled style="width: 100%;"  type="text" name="ActualDate" class="custom-border-valid form-control" value="${actualDate}">`
        : `<input disabled style="width: 100%;"  type="text" name="ActualDate" class="custom-border-valid form-control" value="">`;

    const rowActual = `
    <tr>
        <td style="text-align: center;">${index}</td>
        <td style="text-align: center;" class="items-center">${actualDateInput}</td>
        <td>
            <input disabled style="width: 100%;  type="text"name="milestoneStatus-${index}" class="custom-border-valid form-control text-center" value="${isMilestoneStatus}">
        </td>
        <td>
            <input disabled style="width: 100%;  type="text"name="amountActual-${index}" class="custom-border-valid form-control" value="${item["ActualAmount"] != null ? actualAmount : ""}">
        </td>
        <td>
            <input disabled style="width: 100%;  type="text"
                   name="percentInputActual-${index}" class="custom-border-valid form-control" value="${item["ActualAmount"] != null ? formatRupiah(diffAmount) : ""}" min="0" max="100"
                   step="1">
        </td>
    </tr>
    `;

    $('#bodyActual').append(rowActual);
}

function hideActualPlan() {
    let isActualPlan = document.getElementById("actualPlan")
    isActualPlan.style.display = 'none'
    $('#actualPlan').hide();
}

function showActualPlan(ponox, isCurrent) {
    if (isCurrent) {
        isIncoming = true;
    }
    fetchData(ponox);
    isPoNO = ponox;
}

