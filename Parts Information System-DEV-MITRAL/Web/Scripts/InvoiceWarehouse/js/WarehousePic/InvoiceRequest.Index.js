function formatOption2(option) {
    if (!option.id) {
        return option.text;
    }

    let optionData = option.text.split(' - ');
    let number = optionData[0];
    let separator = optionData[1] ? "-" : "";
    let name = optionData[1] ?? "";

    let $option = $(
        `<div class="block text-base font-medium bg-white px-2 py-3 border-b border-cloudy-140 mb-3 hover:bg-cloudy-10">
        <span class="inline-block text-gray-700 font-normal">${number}</span> ${separator} <span class="inline-block text-gray_natural-1300">${name}</span>
      </div>`
    );

    return $option;
}

$(document).ready(function () {
    $("#form-detail").prop("hidden", true);
    $("#stickyfoot").prop("hidden", true);
    
    const urlParams = new URLSearchParams(window.location.search);
    const selectedDocumentId = urlParams.get('id');
    const selectedPicStatus = urlParams.get('status');
    if (selectedDocumentId && selectedPicStatus) {
        $(`#scrollContainer a[data-status-id=${selectedPicStatus}]`).click();
    } else {
        GenerateTable(1, 'tab-need-verification', true);
    }
    if (currentRole == "Warehouse PIC") {
        DisabledSubmitButtonByCondition()
    }

    getGlAccount("");
    getCostCenter("");
    getIoNumber("");
    
    $(document).on('keyup', '.select2-search__field', function (event) {
        const target = event.target;

        var self = $(this);
        var type = self.attr('aria-controls')
        
        if (self.val().length >= 1 && type == "select2-gl_account-id-results") {
            var searchTerm = self.val();
            getGlAccount(searchTerm);
            $("#gl_account-id").trigger('change')
        }

        if (self.val().length >= 1 && type == "select2-cost_center-id-results") {
            var searchTerm = self.val();
            getCostCenter(searchTerm);
            $("#cost_center-id").trigger('change')
        }

        if (self.val().length >= 1 && type == "select2-io_number-id-results") {
            var searchTerm = self.val();
            getIoNumber(searchTerm);
            $("#io_number-id").trigger('change')
        }
    });
    
});
function getGlAccount(param) {
    $.ajax({
        url: "GetListGlAccounts",
        method: 'GET',
        dataType: 'JSON',
        cache: false,
        data: {
            searchTerm: param
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            populateGlAccounts(response);
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}

function populateGlAccounts(data) {
    let glAccountSelect = $('#gl_account-id');
    glAccountSelect.empty();
    glAccountSelect.append('<option value=""></option>');
    $.each(data, function (index, glAccount) {
        glAccountSelect.append('<option value="' + glAccount.Value + '-' + glAccount.Display + '">' + glAccount.Value + '-' + glAccount.Display + '</option>');
    });
    $(".select2-search__field").trigger("input")
}

function getCostCenter(param) {
    $.ajax({
        url: "GetListCostCenters",
        method: 'GET',
        dataType: 'JSON',
        cache: false,
        data: {
            searchTerm: param
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            populateCostCenters(response);
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}

function populateCostCenters(data) {
    let elementId = $('#cost_center-id');
    elementId.empty();
    elementId.append('<option value=""></option>');
    $.each(data, function (index, data) {
        elementId.append('<option value="' + data.Value + '-' + data.Display + '">' + data.Value + '-' + data.Display + '</option>');
    });
    $(".select2-search__field").trigger("input")
}

function getIoNumber(param) {
    $.ajax({
        url: "GetListIoNumbers",
        method: 'GET',
        dataType: 'JSON',
        cache: false,
        data: {
            searchTerm: param
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            populateIoNumbers(response);
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}

function populateIoNumbers(data) {
    var elementId = $('#io_number-id');
    elementId.empty();
    elementId.append('<option value=""></option>');
    $.each(data, function (index, data) {
        elementId.append('<option value="' + data.Value + '-' + data.Display + '">' + data.Value + '-' + data.Display + '</option>');
    });
    $(".select2-search__field").trigger("input")
}

//define variable
let statusDetail = '';
let files = '';
let indexumber = 0;
let assigntoYardLeaderUser = [];
const urlParams = new URLSearchParams(window.location.search);
const selectedDocumentId = urlParams.get('id');
const selectedPicStatus = urlParams.get('status');

//functions
function formatOption6(option) {
    if (!option.id) {
        return option.text;
    }

    let color = $(option.element).data('color')
    let textColor = color == 'white' ? 'cloudy-70' : 'white'

    let $option = $(
        `<div class="text-cloudy-70 font-medium bg-white border-b border-cloudy-20 px-4 py-2.5 w-full whitespace-nowrap hover:bg-cloudy-20">${option.text}</div>`
    );

    return $option;
}
function changeActiveTab(event, tabID, tabStatus) {
    $("#form-detail").prop("hidden", true);
    $("#stickyfoot").prop("hidden", true);
    let element = event.target;
    while (element.nodeName !== "A") {
        element = element.parentNode;
    }
    ulElement = element.parentNode.parentNode;
    aElements = ulElement.querySelectorAll("div > a");
    tabContents = document.getElementById("tabs-id").querySelectorAll(".content-tab-status > div");
    for (let i = 0; i < aElements.length; i++) {
        aElements[i].classList.remove("active");
        tabContents[i].classList.add("hidden");
        tabContents[i].classList.remove("block");
    }

    let container = document.getElementById('scrollContainer');
    let tabPosition = element.offsetLeft - 50;

    container.scrollTo({
        left: tabPosition,
        behavior: 'smooth' // You can use 'auto' for instant scroll
    });

    element.classList.add("active");
    document.getElementById(tabID).classList.remove("hidden");
    document.getElementById(tabID).classList.add("block");
    GenerateTable(tabStatus, tabID, false);
    
}
const onfilterDataTable = () => {
    let statusIds = $("#filter-by-status input:checkbox:checked").map(function () {
        return $(this).val();
    }).toArray();
    const dateFrom = $("#filter-by-from").val()
    const dateTo = $("#filter-by-to").val()
    const rateId = $("#rate_field-id option:selected").val()

    const filter = {
        statusIds,
        InvoiceDateFrom: dateFrom,
        InvoiceDateTo: dateTo,
        rateId
    }
    if (statusIds.includes("verification")) {
        filter.TabStatus = 1;
        GenerateTable(null, 'tab-need-verification', false, filter)
    }
    if (statusIds.includes("waiting_revision")) {
        filter.TabStatus = 2;
        GenerateTable(null, 'tab-waiting-revision', false, filter);
    }
    if (statusIds.includes("rejected")) {
        filter.TabStatus = 3;
        GenerateTable(null, 'tab-rejected', false, filter);
    }
    if (statusIds.length === 0) {
        filter.TabStatus = 1;
        GenerateTable(null, 'tab-need-verification', false, filter);
    }
}
function SortDatatable(event) {
    $("#form-detail").prop("hidden", true);
    $("#stickyfoot").prop("hidden", true);
    const value = $('input[name="sortby"]:checked').val();
    const selectedTab = getSelectedTabId();
    if (value) {
        const paramTable = {
            SortBy: value,
            TabStatus: selectedTab
        }
        GenerateTable(null, selectedTab == 1 ? 'tab-need-verification' : 'tab-waiting-revision', false, paramTable);
        openDropdown(event, 'filterSortby-id', 'bottom-end', 'fixed')
    }
}
function GetCountData() {
    $.ajax({
        url: "GetCountData",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            $("#tabNeedVerification").text(response?.TotalNeedVerification);
            $("#tabWaitingRevision").text(response?.TotalWaitingForRevision);
            $("#tabRejected").text(response?.TotalRejected);
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });

}
function GenerateTable(tabsStatus, tabName, isFirstload, filter,keyword) {
    ClearFormDetail();
    var paramInput = {
        "TabStatus": tabsStatus
    };
    $.ajax({
        url: 'GetInvoiceRequestList', //replace 'YourController' with your actual controller name
        type: 'POST',
        data: filter != null ? filter : paramInput, //replace 'yourDocumentID' with the actual document id
        dataType: 'json',
        success: function (data) {
            let dataResponse = data;
            if (keyword) {
                dataResponse = dataResponse?.filter(x => (x.InvoiceNumber?.toLowerCase().includes(keyword?.toLowerCase())) || (x.TotalAmountTax?.toString()?.includes(keyword)))
            }

            if (dataResponse.length === 0) {
                $("#tab-need-verification-content").html('');
                $("#tab-waiting-revision-content").html('');
                $("#tab-rejected-content").html('');
            }
            GenerateDocumentList(dataResponse, tabName);

            
            toggleDetailInvoice(null, 'detail_invoice-id', true, selectedDocumentId, tabName, statusDetail)
            //$("#contentlist_" + selectedDocumentId).focus().find(":selected")[0].scrollIntoView();
            //tab-need-verification-content
            //tab-waiting-revision

            
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        error: function (xhr, status, error) {
            console.log(xhr);
            console.log(status);
            console.log(error);
            //your code here to handle any errors
        }
    });
}
function GenerateDocumentList(data, tabName) {
    let domHtml = '';
    //var isList = false;
    //if (currentRole != "Warehouse PIC") isList = true;
    (data ?? []).forEach((item) => {
        if (tabName === "tab-need-verification") {
            statusLabelClass = 'badge-warning-dark';
            statusSpanClass = 'bg-warning_d-10';
            statusDetail = firstTabName
        } else if (tabName === "tab-waiting-revision") {
            statusLabelClass = 'badge-blue';
            statusSpanClass = 'bg-blue_2-500';
            statusDetail = 'Waiting For Revision'
        } else if (tabName === "tab-rejected") {
            statusLabelClass = 'badge-error';
            statusSpanClass = 'bg-error-500';
            statusDetail = 'Rejected'
        }
        var amount = item?.TotalAmountTax == null ? "-" : IdrFormat(item?.TotalAmountTax)
        domHtml += `
                    <div class="list-item px-3 py-3 border-b cursor-pointer border-secondary-100 md:px-8 md:py-6 hover:bg-cloudy-10" id="contentlist_${item.DocumentID}" onclick="toggleDetailInvoice(this, 'detail_invoice-id',true,${item.DocumentID}, '${tabName}','${statusDetail}')">
                        <div class="flex items-center mb-6">
                            <div class="items-center w-[20px] check-item hidden mr-3">
                                <input type="checkbox" class="custom-checkbox list-checkbox c-need-approval me-3" name="docIds[]" value="${item.DocumentID}">
                            </div>
                            <h3 class="text-2xl font-medium text-semi_black-100">${item.InvoiceNumber}</h3>
                        </div>
                        <div class="flex items-center justify-between text-sm font-medium">
                            <div class="flex flex-col gap-4">
                                <div>
                                    <span class="block mb-1 text-gray_natural-100">Company Name</span>
                                    <span class="block text-base text-semi_black-100">${item.CompanyName}</span>
                                </div>
                                <div>
                                    <span class="block mb-1 text-gray_natural-100">Status</span>
                                    <label class="inline-flex items-center font-medium cursor-pointer badge badge-warning-dark whitespace-nowrap">
                                        <span class="dot-filter-badge w-2 h-2 rounded-full me-1.5 bg-warning_d-10"></span>
                                        ${statusDetail}
                                    </label>
                                </div>
                            </div>
                            <div class="flex flex-col gap-4 text-right">
                                <div>
                                    <span class="block mb-1 text-gray_natural-100">Issued Date</span>
                                    <span class="block text-base text-semi_black-100">${formatDate(item?.CreatedDate)}</span>
                                </div>
                                <div>
                                    <span class="block mb-1 text-gray_natural-100">Total Amount</span>
                                    <span class="block text-base text-semi_black-100">${amount}</span>
                                </div>
                            </div>
                        </div>
                    </div>
                `;
    });
    if (tabName == "tab-need-verification") {
        $("#" + tabName + "-content").html(domHtml);
        $("#" + tabName + "-content").off('click');
    } else {
        $("#" + tabName + "").html(domHtml);
        $("#" + tabName + "").off('click');
    }
}

function GetDocumentById(data, tabName, statusDetail) {
    let paramInput = { "DocumentID": data, "TabStatus": '' };
    $.ajax({
        url: 'GetDocumentById',
        type: 'POST',
        data: paramInput,
        dataType: 'json',
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            if (response != null) {
                PopulateDetail(response, tabName, statusDetail);
                $("#form-detail").prop("hidden", false);
                $("#stickyfoot").prop("hidden", false);
            }
        },
        error: function (xhr, status, error) {
            console.log(xhr);
            console.log(status);
            console.log(error);
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
    });
}
let checkedValues = [];
function toggleDetailInvoice(button, drawerID, isList = true, data, tabName, statusDetail) {
    button = document.getElementById("contentlist_" + data);
    if (data == null || button == null) return false;
    const parentListID = document.getElementById(tabName);
    
    let filterOptions = parentListID.getAttribute("filter");
    let drawerEl = document.getElementById(drawerID)
    let tabButtons = document.querySelectorAll(".content-tab-status .list-item");
    let checkbox = button.querySelector('.list-checkbox');
    let btnApproveAll = parentListID.querySelector('.btn-approve-all');
    let btnApproveAllImg = parentListID.querySelector('img');

    let checkboxAllEl = parentListID.querySelector(`.checkbox-list-all`);
    if (isList) {
        if (filterOptions == 'selected') {
            tabButtons.forEach(function (tabButton) {
                tabButton.classList.remove("bg-cloudy-10");
                tabButton.classList.remove("border");
                tabButton.classList.remove("border-primary-500");
                tabButton.classList.add("border-b");
                tabButton.classList.add("border-secondary-100");
            });
        }

        if (button) {
            button.classList.add("bg-cloudy-10");
            button.classList.add("border");
            button.classList.add("border-primary-500");
            button.classList.remove("border-b");
            button.classList.remove("border-secondary-100");

            if (isList) {
                if (filterOptions == 'approve') {
                    if (checkbox.checked) {
                        button.classList.remove("bg-cloudy-10");
                        button.classList.remove("border");
                        button.classList.remove("border-primary-500");
                        button.classList.add("border-b");
                        button.classList.add("border-secondary-100");
                    } else {
                        button.classList.add("bg-cloudy-10");
                        button.classList.remove("border");
                        button.classList.remove("border-primary-500");
                        button.classList.add("border-b");
                        button.classList.add("border-secondary-100");
                    }
                    checkbox.checked = !checkbox.checked

                    checkedValues = [];
                    let checkboxesChecked = parentListID.querySelectorAll('.list-checkbox:checked');
                    let checkboxes = parentListID.querySelectorAll('.list-checkbox');

                    checkboxesChecked.forEach(function (checkbox) {
                        let docIdsReq = { id: checkbox.value };
                        checkedValues.push(docIdsReq);
                    });

                    if (checkedValues.length === checkboxes.length) {
                        checkboxAllEl.checked = true;
                    } else {
                        checkboxAllEl.checked = false;
                    }

                    if (checkedValues.length > 0) {
                        btnApproveAll.disabled = false
                        btnApproveAllImg.setAttribute('src', '/Images/InvoiceWarehouse/images/icons/checkbox-primary.png');
                    } else {
                        btnApproveAll.disabled = true
                        btnApproveAllImg.setAttribute('src', '/Images/InvoiceWarehouse/images/icons/checkbox-white.png');
                    }
                }
            }
        }
    }

    if (filterOptions == 'selected' || filterOptions == null) {
        if (window.innerWidth <= 768) {
            if (drawerEl.classList.contains("translate-x-full")) {
                document.body.style.overflow = "hidden"
            } else {
                document.body.style.overflow = "auto"
            }

            drawerEl.classList.toggle("transform-none");
            drawerEl.classList.toggle("translate-x-full");
        }
    }

    GetDocumentById(data, tabName, statusDetail);
}

function checkAllList(checkbox, checkAllList) {
    const parentListID = checkbox.parentElement.parentElement.parentElement.parentElement.parentElement.parentElement.getAttribute("id")
    const parentList = checkbox.parentElement.parentElement.parentElement.parentElement.parentElement.parentElement;
    let checkboxes = document.querySelectorAll('.' + checkAllList);
    let tabButtons = document.querySelectorAll(`.content-tab-status #${parentListID} .list-item`);
    let btnApproveAll = parentList.querySelector('.btn-approve-all');
    let btnApproveAllImg = parentList.querySelector('img');
    checkedValues = [];

    if (checkbox.checked) {
        checkboxes.forEach(function (checkbox) {
            checkbox.checked = true;
            let docIdsReq = { id: checkbox.value };
            checkedValues.push(docIdsReq);
        });
        btnApproveAll.disabled = false
        btnApproveAllImg.setAttribute('src', '/Images/InvoiceWarehouse/images/icons/checkbox-primary.png');
        tabButtons.forEach(function (tabButton) {
            tabButton.classList.add("bg-cloudy-10");
            tabButton.classList.remove("border");
            tabButton.classList.remove("border-primary-500");
            tabButton.classList.add("border-b");
            tabButton.classList.add("border-secondary-100");
        });
    } else {
        checkboxes.forEach(function (checkbox) {
            checkbox.checked = false;
        });
        btnApproveAll.disabled = true
        btnApproveAllImg.setAttribute('src', '/Images/InvoiceWarehouse/images/icons/checkbox-white.png');
        tabButtons.forEach(function (tabButton) {
            tabButton.classList.remove("bg-cloudy-10");
            tabButton.classList.remove("border");
            tabButton.classList.remove("border-primary-500");
            tabButton.classList.add("border-b");
            tabButton.classList.add("border-secondary-100");
        });
    }
}
function filterOptionsItem(btn, value) {
    const parentListID = btn.parentElement.parentElement.parentElement.parentElement;

    let optionSelectEl = parentListID.querySelector(`.option-filter-select`)
    let optionApproveEl = parentListID.querySelector(`.option-filter-approve`)

    let approveContainer = parentListID.querySelector('.approve-container');
    let checkboxAllEl = parentListID.querySelector(`.checkbox-list-all`);
    let checkboxContainers = parentListID.querySelectorAll(`.check-item`);
    let checkboxes = parentListID.querySelectorAll(`.check-item input[type=checkbox]`);
    let listItems = parentListID.querySelectorAll(`.list-item`);

    if (value == 'btn-approve') {
        optionSelectEl.classList.add("hidden");
        optionSelectEl.classList.remove("flex");
        optionApproveEl.classList.add("flex");
        optionApproveEl.classList.remove("hidden");
        parentListID.setAttribute("filter", "approve");
        approveContainer.classList.add("block")
        approveContainer.classList.remove("hidden")
    } else if (value == 'btn-cancel') {
        optionSelectEl.classList.add("flex");
        optionSelectEl.classList.remove("hidden");
        optionApproveEl.classList.add("hidden");
        optionApproveEl.classList.remove("flex");
        parentListID.setAttribute("filter", "selected");
        approveContainer.classList.remove("block")
        approveContainer.classList.add("hidden")

        checkboxes.forEach(function (checkbox) {
            checkbox.checked = false;
        });
        checkboxAllEl.checked = false;

    }

    checkboxContainers.forEach(function (checkbox) {
        checkbox.classList.toggle('hidden');
        checkbox.classList.toggle('flex');
    });

    listItems.forEach(function (item) {
        item.classList.remove("bg-cloudy-10");
        item.classList.remove("border");
        item.classList.remove("border-primary-500");
        item.classList.add("border-b");
        item.classList.add("border-secondary-100");
    });
}

function ApproveAllDoc() {
    let param = {
        DocumentIDs: checkedValues
    }
    $.ajax({
        url: 'ApproveStatusAll',
        type: 'POST',
        data: param,
        dataType: 'json',
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            alert('save success');
            window.location.reload();
        },
        error: function (xhr, status, error) {
            console.log(xhr);
            console.log(status);
            console.log(error);
            //your code here to handle any errors
        },
    });
}
function ClearFormDetail() {
    $('#documentId').text('');
    $('#documentNumber').text('');
    $('#companyName').text('');
    $('#invoiceNumber').text('');
    $('#invoiceDate').text('');
    $('#submittedDate').text('');
    $('#contractNo').text('');
    $('#transactionType').text('');
    $("#status_detail_icon-id").html('');
    $('#status_detail_name-id').text('');
    $("#table-detail-price").html('');
    $("#totalamount").text('');
    $("#documentDescription").val('');
    $("#totalamountwithtax").text('');
    $("#whtTaxLabelView").text('');
    $("#totalamountwithtaxprogress").text('');
    $("#table-detail-supporting-files").html('');
}
function PopulateDetail(data, tabName, statusDetail) {
    if (currentRole != "Warehouse PIC") {
        $("#documentDescription").prop("disabled", true);
        $("#documentDescription").val(data?.Description);
        $("#description-column-id").removeClass('bg-white').addClass('bg-cloudy-30');
    }
    
    $("#status_detail_name-id").text(statusDetail);
    $('#documentId').text(data?.DocumentID);
    $('#documentNumber').text(data?.DocumentNumber);
    $('#companyName').text(data?.CompanyName);
    $('#invoiceNumber, #invoiceNumber-mobile').text(data?.InvoiceNumber);
    $('#invoiceDate').text(formatDate(data?.InvoiceDate));
    $('#submittedDate').text(formatDate(data?.CreatedDate));
    $('#contractNo').text(data?.ContractNumber);
    $('#transactionType').text('Service');

    let whtTaxRate = data?.WhtTax ?? 0;
    let taxRate = data?.TaxValue ?? 0;
    $('#taxvalue').text(taxRate);
    $('#whtTaxView').text(whtTaxRate);

    let tagHtml = '';
    tagHtml += `
        <div class="flex items-center justify-center w-10 h-10 rounded-full me-3" id="status_detail_icon-id">
            <img src="/Images/InvoiceWarehouse/images/icons/clockFilledWarning.svg" alt="clock warning">
        </div>
        <div class="flex flex-col">
            <span class="font-semibold text-secondary-900" id="status_detail_name-id"></span>
            <span class="font-normal text-gray_2-500" id="status_detail_name_file-id"></span>
        </div>
    `
    $("#status_detail_icon-id").html(tagHtml);
    $('#status_detail_name-id').text(statusDetail);
    GeneratePricingDetail(data?.PricingDetail, data?.TotalAmountTax, whtTaxRate, taxRate);
    GenerateSupportingFiles(data?.Files, tabName);
    files = data?.Files;
    GenerateModalStatus(data?.Files);
    GenerateSelect2Plugin();
    if (currentRole == "Warehouse PIC") {
        DisabledSubmitButtonByCondition();
    }
}
function GeneratePricingDetail(pricingdetail, totalamounttax, whtTaxRate, taxRate) {
    if (pricingdetail) {
        let htmlTable = '';
        let totalAmount = 0;
        var searchIcon = '';
        if (currentRole == "Warehouse PIC") {
            searchIcon += `<div class="absolute inset-y-0 end-0 flex items-center ps-3.5 pointer-events-none"><img src="/Images/InvoiceWarehouse/images/icons/fi_search.svg" alt="search"></div>`;
        }

        (pricingdetail ?? []).forEach((item) => {
            htmlTable += `<tr>
                    <td class="w-2/14 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10" hidden>
                        <input type="hidden" name="PricingDetailId[]" id="pricingdetailid-${item?.PricingDetailId}"/>
                    </td>
                    <td class="w-8/12 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10">
                        <p class="w-[300px]">${item?.Description}</p>
                    </td>
                    <td id="ionumber-column-${item?.PricingDetailId}" class="w-8/12 px-6 py-4 text-sm font-medium text-right border text-secondary-900 border-cloudy-140 bg-white">
                        <div class="relative">
                            ${searchIcon}
                            <input type="text" class="w-full pr-5 form-control-none form-control-wcustom bg-transparent text-secondary-900 io_number_data-id" id="io_number_data-${item?.PricingDetailId}" onclick="PopUpIONumber(${item?.PricingDetailId})" readonly>
                            <input type="hidden" id="io_number_value-${item?.PricingDetailId}" readonly name="ioNumber[]">
                        </div>
                    </td>
                    <td id="glaccount-column-${item?.PricingDetailId}" class="w-8/12 px-6 py-4 text-sm font-medium text-right border text-secondary-900 border-cloudy-140 bg-white">
                        <div class="relative">
                            ${searchIcon}
                            <input type="text" class="w-full pr-5 form-control-none form-control-wcustom bg-transparent text-secondary-900 gl_search_data-id" id="gl_search_data-${item?.PricingDetailId}" onclick="PopUpGlAccount(${item?.PricingDetailId})" readonly>
                            <input type="hidden" id="gl_search_value-${item?.PricingDetailId}" readonly name="glAccount[]">
                        </div>
                    </td>
                    <td id="costcenter-column-${item?.PricingDetailId}" class="w-8/12 px-6 py-4 text-sm font-medium text-right border text-secondary-900 border-cloudy-140 bg-white">
                        <div class="relative">
                            ${searchIcon}
                            <input type="text" class="w-full pr-5 form-control-none form-control-wcustom bg-transparent text-secondary-900 cost_center_data-id" id="cost_center_data-${item?.PricingDetailId}" onclick="PopUpCostCenter(${item?.PricingDetailId})" readonly>
                            <input type="hidden" id="cost_center_value-${item?.PricingDetailId}" readonly name="costCenter[]">
                        </div>
                    </td>
                    <td class="w-1/12 px-6 py-4 text-sm font-medium border text-secondary-900 border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                        ${item?.Qty}
                    </td>
                    <td class="w-8/12 px-6 py-4 text-sm font-medium text-right border text-secondary-900 border-cloudy-140 bg-cloudy-10">
                        ${IdrFormat(item?.Rate)}
                    </td>
                    <td class="w-8/12 px-6 py-4 text-sm font-medium text-right border text-secondary-900 border-cloudy-140 bg-cloudy-10 whitespace-nowrap">
                        ${IdrFormat(item?.Amount)}
                    </td>
                </tr>
            `;

            totalAmount = totalAmount + item?.Amount;
        });
        $("#table-detail-price").html(htmlTable);
        $("#totalamount").text(IdrFormat(totalAmount) ?? IdrFormat(0));

        // wht
        let whtTaxValue = calculateTaxByNumber(totalAmount, whtTaxRate)
        $("#whtTaxLabelView").text(IdrFormat(whtTaxValue) ?? IdrFormat(0));

        //tax
        let taxValue = calculateTaxByNumber(totalAmount, taxRate)
        $("#totalamountwithtaxprogress").text(IdrFormat(taxValue) ?? IdrFormat(0));
        // subtotal
        let subtotal = totalAmount + whtTaxValue + taxValue;
        $("#totalamountwithtax").text(IdrFormat(subtotal) ?? IdrFormat(0));
        

        if (currentRole != "Warehouse PIC") {
            (pricingdetail ?? []).forEach((item) => {
                $("#gl_search_data-" + item?.PricingDetailId).prop("disabled", true);
                $("#cost_center_data-" + item?.PricingDetailId).prop("disabled", true);
                $("#io_number_data-" + item?.PricingDetailId).prop("disabled", true);
                $("#gl_search_data-" + item?.PricingDetailId).val(item?.GLAccount);
                $("#cost_center_data-" + item?.PricingDetailId).val(item?.CostCenter);
                $("#io_number_data-" + item?.PricingDetailId).val(item?.IONumber);

                $("#gl_search_data-" + item?.PricingDetailId).attr("title",item?.GLAccount);
                $("#cost_center_data-" + item?.PricingDetailId).attr("title", item?.CostCenter);
                $("#io_number_data-" + item?.PricingDetailId).attr("title", item?.IONumber);
            });
        }
    } else {
        $("#table-pricing-detail").hide();
        $("#totalamount").text('');
        $("#totalamountwithtax").text('');
    }
}
function GenerateSupportingFiles(files, tabName) {
    if (files) {
        let htmlTable = '';
        (files ?? []).forEach((item) => {
            indexumber = item?.FilesId;
            htmlTable += `
                <div class="flex flex-col gap-3 px-4 py-4 bg-white border rounded-lg border-cloudy-140 md:px-8 md:py-4">
                    <div class="flex flex-col justify-between gap-6 md:flex-row md:gap-4">
                      <div class="flex flex-col gap-6 md:gap-3">
                            <h3 class="text-base font-medium md:text-xl text-secondary-900">${item?.FilesName}</h3>
                            <div class="flex flex-col gap-3 text-sm font-medium text-secondary-500">
                                <div>
                                    <span class="inline-block w-[105px]">TYPE</span><span class="text-base text-secondary-900">: ${item?.TypeDescription}</span>
                                </div>
                                <div>
                                    <span class="inline-block w-[105px]">UPLOAD DATE</span><span class="text-base text-secondary-900">: ${formatDate(item?.CreatedDate)}</span>
                                </div>
                            </div>
                        </div>
                        <div class="flex flex-row-reverse items-end justify-between gap-4 md:items-end md:flex-col">
                            <div class="flex items-end justify-end gap-2">
                                <div class="flex items-center justify-center w-8 h-8 rounded cursor-pointer shadow-one bg-blue-90" onclick="previewPdf('${item?.FilesName}')">
                                    <img src="/Images/InvoiceWarehouse/images/icons/RemoveRedEyeFilled.svg" class="w-5 h-5" alt="eye">
                                </div>
                                <div class="flex items-center justify-center w-8 h-8 rounded cursor-pointer shadow-one bg-cloudy-90" onclick="downloadPdf('${item?.FilesName}')">
                                    <img src="/Images/InvoiceWarehouse/images/icons/download.svg" class="w-4 h-4" alt="download">
                                </div>
                            </div>

                            <div class="flex flex-col items-start gap-3 md:flex-row md:items-center">
                                <div class="items-center hidden gap-3" id="yard_group_value-${indexumber}">
                                    <div class="flex flex-shrink-0 -space-x-4 rt rtl:space-x-reverse">
                                    </div>
                                    <span class="text-sm font-medium md:text-base text-cloudy-130"></span>
                                </div>`;
            if (currentRole === "Warehouse PIC") {
                if (item?.FilesStatus == 8) {
                    htmlTable += `<label class="inline-flex items-center font-medium cursor-pointer badge badge-blue whitespace-nowrap">
                                <span class="dot-filter-badge w-2 h-2 rounded-full me-1.5 bg-blue_2-500"></span>
                                Waiting For Revision
                            </label>`;
                }
                else if (item?.FilesStatus == 4 || item?.FilesStatus == 5) {
                    htmlTable += `<label class="inline-flex items-center font-medium cursor-pointer badge badge-green whitespace-nowrap">
                                <span class="dot-filter-badge w-2 h-2 rounded-full me-1.5 bg-green-500"></span>
                                Approve
                            </label>`;
                }
                else if (item?.FilesStatus == 3 && tabName == "tab-waiting-revision") {
                    htmlTable += `<label class="inline-flex items-center font-medium cursor-pointer badge badge-gray whitespace-nowrap">
                                <span class="dot-filter-badge w-2 h-2 rounded-full me-1.5 bg-gray_2-500"></span>
                                Undecided
                            </label>`;
                }
                else if (item?.FilesStatus == -1 && tabName == "tab-rejected") {
                    htmlTable += `<label class="inline-flex items-center font-medium cursor-pointer badge badge-error whitespace-nowrap">
                                <span class="dot-filter-badge w-2 h-2 rounded-full me-1.5 bg-error-500"></span>
                                Rejected
                            </label>`;
                }
                else {
                    if (item?.Type == 1) {
                        htmlTable += `<div class="flex">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                        <option value="undecided_${indexumber}" data-color="white">Undecided</option>
                                        <option value="revision_${indexumber}" data-color="blue_general">Revision Needed</option>
                                        <option value="rejected_${indexumber}" data-color="red_general">Rejected</option>
                                        <option value="approved_${indexumber}" data-color="green_general">Verified</option>
                                    </select>
                                </div>`;
                    } else if (item?.Type == 2) {
                        htmlTable += `<div class="flex">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                        <option value="undecided_${indexumber}" data-color="white">Undecided</option>
                                        <option value="revision_${indexumber}" data-color="blue_general">Revision Needed</option>
                                        <option value="rejected_${indexumber}" data-color="red_general">Rejected</option>
                                        <option value="approved_${indexumber}" data-color="green_general">Verified</option>
                                        <option value="assignedToYardLeader_${indexumber}" data-color="warning_b_general">Assign to Yard Leader</option>
                                    </select>
                                </div>`;
                    } else if (item?.Type == 3) {
                        htmlTable += `<div class="flex hidden">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                    </select>
                                </div>`;
                    }
                }
            }
            if (currentRole === "Yard Leader") {
                if (item?.AssignedToEmployeeId) {
                    if (item?.AssignedToEmployeeId.includes(currentUserId)) {
                        htmlTable += `
                            <div class="flex">
                                <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                    <option value="undecided_${indexumber}" data-color="white" class="active">Undecided</option>
                                    <option value="rejected_${indexumber}" data-color="red_general" class="active">Rejected</option>
                                    <option value="approved_${indexumber}" data-color="green_general" class="active">Approved</option>
                                </select>
                            </div>`;
                    }
                } else {
                    htmlTable += `</div>`;
                }
            }
            if (currentRole === "Warehouse Manager") {
                
                if (item?.FilesStatus == 5) {
                    if (item?.Type == 3) {
                        htmlTable += `<div class="flex hidden">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                    </select>
                                </div>`;
                    } else {
                        
                    htmlTable += `<div class="flex">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                        <option value="undecided_${indexumber}" data-color="white">Undecided</option>
                                        <option value="rejected_${indexumber}" data-color="red_general">Rejected</option>
                                        <option value="approved_${indexumber}" data-color="green_general">Approved</option>
                                    </select>
                                </div>`;
                    }
                }
                else {
                    htmlTable += `<div class="flex"><span>undecided</span></div>`;
                }
            }
            if (currentRole === "Div. Head") {
                if (![2, 3].includes(item?.Type)) { //selain bast
                    if (item?.FilesStatus == 6) {
                        htmlTable += `<div class="flex">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                        <option value="undecided_${indexumber}" data-color="white">Undecided</option>
                                        <option value="rejected_${indexumber}" data-color="red_general">Rejected</option>
                                        <option value="approved_${indexumber}" data-color="green_general">Approved</option>
                                    </select>
                                </div>`;
                    }
                    else {
                        htmlTable += `<div class="flex"><span>undecided</span></div>`;
                    }
                } else {
                    htmlTable += `<div class="flex hidden">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                    </select>
                                </div>`;
                }
                
            }
            if (currentRole === "Chief_BOD") {
                if (![2, 3].includes(item?.Type)) {
                    if (item?.FilesStatus == 7) {
                        htmlTable += `<div class="flex">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                        <option value="undecided_${indexumber}" data-color="white">Undecided</option>
                                        <option value="rejected_${indexumber}" data-color="red_general">Rejected</option>
                                        <option value="approved_${indexumber}" data-color="green_general">Approved</option>
                                    </select>
                                </div>`;
                    }
                    else {
                        htmlTable += `<div class="flex"><span>undecided</span></div>`;
                    }
                } else {
                    htmlTable += `<div class="flex hidden">
                                    <select class="action_status" style="width: 223px;" name="gl_account" id="action_status_${indexumber}">
                                    </select>
                                </div>`;
                }
                
            }
            
            htmlTable += `</div></div></div></div>`;
        });
        $("#table-detail-supporting-files").html(htmlTable);
        (files ?? []).forEach((item) => {
            indexumber = item?.FilesId;
            
            if (item?.FilesStatus == -1) {
                $("#action_status_" + indexumber + "").select2().val("rejected_" + indexumber + "").trigger("change");
            }
            if (currentRole === "Warehouse PIC") {
                if (item?.FilesStatus == 3) {
                    $("#action_status_" + indexumber + "").select2().val("undecided_" + indexumber + "").trigger("change");
                }
                if (item?.FilesStatus > 3 && item?.FilesStatus < 8) {
                    $("#action_status_" + indexumber + "").select2().val("approved_" + indexumber + "").trigger("change");
                    $("#action_status_" + indexumber + "").select2({disabled: true});
                }
            }
            if (currentRole === "Yard Leader") {
                // if revise and 
                if (item?.FilesStatus == 8) {
                    $("#action_status_" + indexumber + "").select2().val("revision_" + indexumber + "").trigger("change");
                    if (item?.RevisedByEmployeeId !== currentUserId) {
                        $("#action_status_" + indexumber + "").select2({
                            disabled: true
                        });
                    }
                }
                if (item?.FilesStatus == 4) {
                    $("#action_status_" + indexumber + "").select2().val("undecided_" + indexumber + "").trigger("change");

                }
                if (item?.FilesStatus > 4 && item?.FilesStatus < 8) {
                    $("#action_status_" + indexumber + "").select2().val("approved_" + indexumber + "").trigger("change");
                    if (item?.UpdatedByEmployeeId !== currentUserId) {
                        $("#action_status_" + indexumber + "").select2({
                            disabled: true
                        });
                    }
                }
            }
            if (currentRole === "Warehouse Manager") {
                if (item?.FilesStatus == 8) {
                    $("#action_status_" + indexumber + "").select2().val("revision_" + indexumber + "").trigger("change");
                    if (item?.RevisedByEmployeeId !== currentUserId) {
                        $("#action_status_" + indexumber + "").select2({
                            disabled: true
                        });
                    }
                }
                if (item?.FilesStatus == 5) {
                    $("#action_status_" + indexumber + "").select2().val("undecided_" + indexumber + "").trigger("change");
                }
                if (item?.FilesStatus > 5 && item?.FilesStatus < 8) {
                    $("#action_status_" + indexumber + "").select2().val("approved_" + indexumber + "").trigger("change");
                }
            }
            if (tabName !== "tab-need-verification") {
                $("#action_status_" + indexumber + "").select2({
                    disabled: true
                });
            }
        });
    } else {
        $("#table-detail-supporting-files").hide();
    }
}
function toggleEnableDisableOptionActionFiles(indexumber) {
    var element = $("#action_status_" + indexumber + "");
    element.classList.toggle('active');
    element.classList.toggle('inactive');
}
function GenerateModalStatus(files) {
    if (files) {
        let htmlTable = '';
        let index = 0;
        (files ?? []).forEach((item) => {
            index = item?.FilesId;
            htmlTable += `
            <div id="modal_status-${index}" tabindex="-1" class="hidden overflow-y-auto overflow-x-hidden fixed z-60 justify-center items-center w-auto inset-0 md:w-full h-[calc(100%-1rem)] max-h-full">
                <div class="relative w-full max-h-full p-2 md:p-4 md:max-w-3xl">
                <div class="relative bg-white rounded-lg shadow">
                    <div class="p-4 text-center">
                        <div class="flex items-start justify-between mb-5">
                            <div class="flex items-center">
                                <img src="/Images/InvoiceWarehouse/images/icons/note_blue.svg" class="me-3" alt="note icon" id="note_icon-${index}">
                                <h3 class="text-base font-semibold text-gray_2-900" id="note_title-${index}"></h3>
                            </div>
                            <button class="focus:ring-primary-500 focus:border-primary-500" onclick="toggleModalDialog('modal_status-${index}')">
                                <img src="/Images/InvoiceWarehouse/images/icons/CloseFilled.svg" alt="CloseFilled">
                            </button>
                        </div>
                        <form id="form_note-${index}">
                            <textarea name="note" id="note_text-${index}" rows="6" class="block mb-4 form-control" placeholder="Insert revision explanation here..." oninput="checkInput(event, 'note_btn-${index}')"></textarea>
                            <input type="hidden" id="status_value-${index}" placeholder="...">
                            <div class="flex justify-end w-full">
                                <button type="button" class="block btn btn-primary" id="note_btn-${index}" onclick="submitNote('modal_status-${index}', 'form_note-${index}',${index})" disabled>
                                    Save Notes
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
            </div>
             `;
        });
        $("#renderModalStatusHeader").html(htmlTable);
    } else {
        $("#renderModalStatusHeader").hide();
    }
}
function GenerateSelect2Plugin() {
    $('.action_status').select2({
        theme: 'custom-theme-3',
        minimumResultsForSearch: Infinity, // disable search
        selectionCssClass: 'select2-action-selection',
        dropdownCssClass: 'select2-action-dropdown',
        templateSelection: function (data, container) {
            let text = data.text
            let color = $(data.element).data('color')
            let textColor = color == 'white' ? 'cloudy-70' : 'white'
            let borderColor = color == 'white' ? 'cloudy-120' : color
            let iconColor = color == 'white' ? 'cloudy-120' : "white"
            let icon = `<svg xmlns="http://www.w3.org/2000/svg" width="14" height="8" viewBox="0 0 14 8" fill="none" class="text-${iconColor}">
        <path d="M1.51301 0.153333L0.333008 1.33333L6.99967 8L13.6663 1.33333L12.4863 0.153332L6.99967 5.64L1.51301 0.153333Z" fill="currentColor"/>
      </svg>`
            let element = `<div class="flex items-center justify-between font-medium border border-${borderColor} px-4 py-2.5 md:px-4 md:py-4 w-full rounded-md text-${textColor} bg-${color}">
        <span class="block">${text}</span>${icon}           
      </div>`;

            if (data.element) {
                return $(element);
            }
            return data.text;
        },
        templateResult: formatOption6, // Function for formatting the display of options,
    });

    $('.action_status').on('select2:select', function (e) {
        let selectedValue = e.params.data.id;
        var selectedValueIndex = selectedValue.split("_"); // revision_1 

        let yardLeader = document.getElementById("yard_group_value-" + selectedValueIndex[1] +"");
        let statusEl = document.getElementById("status_value-" + selectedValueIndex[1]);
        $(`#selected-file-id`).val(selectedValueIndex[1])
        yardLeader.classList.remove('flex');
        yardLeader.classList.add('hidden');
        yardLeader.children[0].textContent = '';
        yardLeader.children[1].textContent = '';

        if (selectedValueIndex[0] == 'revision') {
            statusEl.value = selectedValueIndex[0];

            document.getElementById("note_icon-" + selectedValueIndex[1]).setAttribute('src', '/Images/InvoiceWarehouse/images/icons/note_blue.svg');
            document.getElementById("note_title-" + selectedValueIndex[1]).textContent = "Add Revision Notes"

            toggleModalDialog('modal_status-' + selectedValueIndex[1]);
        } else if (selectedValueIndex[0] == 'rejected') {
            statusEl.value = selectedValueIndex[0]

            document.getElementById("note_icon-" + selectedValueIndex[1]).setAttribute('src', '/Images/InvoiceWarehouse/images/icons/note_red.svg');
            document.getElementById("note_title-" + selectedValueIndex[1]).textContent = "Add Rejected Notes"

            toggleModalDialog('modal_status-' + selectedValueIndex[1]);
        }
        //else if (selectedValueIndex[0] == 'verified') {
        //    toggleSnackbar("snackbar-id", 'verified');
        //} else if (selectedValueIndex[0] == 'approved') {
        //    toggleSnackbar("snackbar-id", 'approved');
        //}
        else if (selectedValueIndex[0] == 'assignedToYardLeader') {
            toggleModalDialog('modal_yard_leader-id', 'z-50', 'static');
        }

        if (selectedValueIndex[0] != 'assignedToYardLeader') {
            const filteredData = assigntoYardLeaderUser?.filter(x => x.fileId != selectedValueIndex[1])
            assigntoYardLeaderUser = [...filteredData]
        }
    });
}
function submitNote(modalID, formID, index) {
    let statusEl = document.getElementById("status_value-"+index);
    
    //var notesDescription = $("#note_text-" + index).val();
    //var paramInput = {
    //    "FilesId": index,
    //    "RevisedReason": notesDescription
    //}
    //$.ajax({
    //    url: 'UpdateFileStatusPartial',
    //    type: 'POST',
    //    data: paramInput,
    //    dataType: 'json',
    //    success: function (data) {
            //your code here to handle the response data
            //toggleSnackbar("snackbar-id", statusEl.value);

    //clearForm(formID);
    toggleModalDialog(modalID);
    //    },
    //    error: function (xhr, status, error) {
    //        console.log(xhr);
    //        console.log(status);
    //        console.log(error);
    //        //your code here to handle any errors
    //    }
    //});
}
function findStatus(list, name) {
    return list.find(status => status.StatusString === name)
}
function saveNextInvoice() {
    let statulEl = document.getElementById("checking_status-id");
    let detailEl = document.getElementById('detail_invoice-id');
    let filesRequests = [];
    (files ?? []).forEach((item) => {
        let statusValueString = $("#action_status_" + item?.FilesId).val();
        if (statusValueString !== undefined) {
            let splitStatus = statusValueString?.split("_");
            let status = '';
            let noteReason = '';
            let valueStatus = '';
            if (splitStatus) {
                valueStatus = splitStatus[0]
            }

            if (valueStatus === "revision") {
                status = 8;
                noteReason = $("#note_text-" + item?.FilesId).val();
            } else if (valueStatus === "rejected") {
                status = -1;
                noteReason = $("#note_text-" + item?.FilesId).val();
            } else if (valueStatus === "approved") {
                status = 5;
            } else if (valueStatus === "assignedToYardLeader") {
                status = 4;
            }

            if (valueStatus == '' && [3, 2].includes(item?.Type)) { // hardcode for others file always approve because no action taken should taken by user.
                status = 5;
            }
            const assigntoyardleaderIds = assigntoYardLeaderUser?.filter(x => x?.fileId == item?.FilesId)?.pop()
            filesRequests.push({
                FilesStatus: status,
                StatusString: valueStatus,
                RevisedReason: noteReason,
                RejectReason: noteReason,
                FilesId: item?.FilesId,
                AssigntoYardLeaderIds: assigntoyardleaderIds?.userIds ?? []
            });
        }
    });

    let containsUndecided = findStatus(filesRequests, 'undecided'); //filesRequests.StatusString.includes('undecided');
    if (containsUndecided != undefined) {
        statulEl.innerHTML = 'Decide each files status to finish the document checking';
        return false;
    }
    statulEl.textContent = '';

    let pricingDetailsRequests = [];
    let pricingDetailIds = document.getElementsByName("PricingDetailId[]");
    let GlAccount = document.getElementsByName("glAccount[]");
    let CostCenter = document.getElementsByName("costCenter[]");
    let IoNumber = document.getElementsByName("ioNumber[]");
    for (let i = 0; i < pricingDetailIds.length; i++) {
        let pricingDetailsRequest = {
            GlAccount: GlAccount[i].value,
            CostCenter: CostCenter[i].value,
            IONumber: IoNumber[i].value,
            PricingDetailId: pricingDetailIds[i].value
        };

        pricingDetailsRequests.push(pricingDetailsRequest);
    }
    let paramInput = {
        "DocumentID": $('#documentId').text(),
        "Description": $("#documentDescription").val(),
        "PricingDetail": pricingDetailsRequests,
        "Files": filesRequests
    }
    $.ajax({
        url: 'UpdateFileStatusAll',
        type: 'POST',
        data: paramInput,
        dataType: 'json',
        success: function (data) {
            //your code here to handle the response data

            alert('save success');
            detailEl.classList.remove('transform-none')
            detailEl.classList.add('translate-x-full')
            window.location.reload();
        },
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
    return true;
}
function assignYardLeader() {
    const fileId = $(`#selected-file-id`).val();
    let selectedValues = $('#yard_leader-id').val();
    let groupData = document.getElementById('yard_group_value-' + fileId)
    let resultData = [];
    let usersSelected = []

    // Iterate over selected values and log data and text
    selectedValues.forEach(function (value) {
        let option = $('#yard_leader-id').find('option[value="' + value + '"]');

        let dataImage = option.data('image');
        let optionText = option.text();

        let item = {
            value: value,
            dataImage: dataImage,
            optionText: optionText
        };

        usersSelected.push()

        resultData.push(item);
    });
    assigntoYardLeaderUser.push({
        fileId,
        userIds: selectedValues
    })

    if (selectedValues) {
        groupData.classList.remove('hidden');
        groupData.classList.add('flex');
        if (selectedValues && selectedValues.length == 1) {
            groupData.children[0].innerHTML = `<img class="w-8 h-8 border-[1.5px] border-warning_b_general rounded-full object-cover" src="${resultData[0].dataImage}" alt="avatar">`;
            groupData.children[1].innerHTML = `${selectedValues.length} Yard Leader`;
        } else if (selectedValues && selectedValues.length > 1) {
            let imagesData = ``;
            resultData.forEach(function (value) {
                imagesData += `<img class="w-8 h-8 object-cover border-[1.5px] border-warning_b_general rounded-full" src="${value.dataImage}" alt="avatar">`
            });
            groupData.children[0].innerHTML = `${imagesData}`;
            groupData.children[1].innerHTML = `${selectedValues.length} Yard Leader`;
        }
    }

    toggleModalDialog('modal_yard_leader-id', 'z-50', 'static');
    $("#yard_leader-id").val(null).trigger('change')
}


const DisabledSubmitButtonByCondition = () => {
    let GlAccounts = document.getElementsByName("glAccount[]");
    let CostCenter = document.getElementsByName("costCenter[]");
    var validatearr = [];
    for (let i = 0; i < GlAccounts.length; i++) {
        if (GlAccounts[i].value == "" || CostCenter[i].value == "") {
            validatearr.push(false)
        } else {
            validatearr.push(true)
        }
    }
    if (validatearr.includes(false) || validatearr.length == 0) {
        $("#btnSaveNext").prop("disabled", true);
    } else {
        $("#btnSaveNext").prop("disabled", false);
    }
}


var selectedGlId = 0;
var selectedCostCenterId = 0;
var selectedIONumberId = 0;
const PopUpGlAccount = (id) => {
    toggleModalDialog('modal_gl_account-id')
    $('#gl_account-id').select2('open');
    selectedGlId = id;
}

$('#gl_account-id').on('select2:open', function () {
    $('#card_gl_account-id').height("444px");
});

$('#gl_account-id').on('select2:close', function (i,e) {
    $('#gl_search_data-' + selectedGlId).val($(this).find(':selected').text());
    $('#gl_search_value-' + selectedGlId).val($(this).find(':selected').val());
    $('#pricingdetailid-' + selectedGlId).val(selectedGlId);
    toggleModalDialog('modal_gl_account-id');
    $('#card_gl_account-id').height('auto');
    DisabledSubmitButtonByCondition();
});

// open modal cost 
//$('#cost_center_data-id').on('click', function () {
//    // Trigger the select2 dropdown to open
//    toggleModalDialog('modal_cost_center-id');
//    $('#cost_center-id').select2('open');
//});

const PopUpCostCenter = (id) => {
    toggleModalDialog('modal_cost_center-id')
    $('#cost_center-id').select2('open');
    selectedCostCenterId = id;
}

// open cost
$('#cost_center-id').on('select2:open', function () {
    $('#card_cost_center-id').height("444px");
});

// close cost
$('#cost_center-id').on('select2:close', function () {
    $('#cost_center_data-' + selectedCostCenterId).val($(this).find(':selected').text());
    $('#cost_center_value-' + + selectedCostCenterId).val($(this).find(':selected').val());
    toggleModalDialog('modal_cost_center-id');
    $('#card_cost_center-id').height('auto');
    DisabledSubmitButtonByCondition();
});

const PopUpIONumber = (id) => {
    toggleModalDialog('modal_io_number-id')
    $('#io_number-id').select2('open');
    selectedIONumberId = id;
}

// open cost
$('#io_number-id').on('select2:open', function () {
    $('#card_io_number-id').height("444px");
});

// close cost
$('#io_number-id').on('select2:close', function () {
    $('#io_number_data-' + selectedIONumberId).val($(this).find(':selected').text());
    $('#io_number_value-' + selectedIONumberId).val($(this).find(':selected').val());
    toggleModalDialog('modal_io_number-id');
    $('#card_io_number-id').height('auto');
});

const resetFilter = (type = 'vendor') => {
    $("#form-detail").prop("hidden", true);
    $("#stickyfoot").prop("hidden", true);
    $("#filter-by-status input:checkbox").map(function () {
        $(this).prop('checked', true);
        toggleDotVisibility(this)
    });

    $("#filter-by-from").val('')
    $("#filter-by-to").val('')
    $("#rate_field-id").val('').change();
    $("#search_input_vendor").val('');
    if (type == 'pic') {
        const selectedTab = getSelectedTabId();
        const paramTable = {
            TabStatus: selectedTab
        }
        GenerateTable(1, selectedTab == 1 ? 'tab-need-verification' : 'tab-waiting-revision', true, paramTable)

    } else {
        const paramTable = {
            Status: getSelectedTabId()
        }
        GenerateTable(paramTable)
    }
}

const getSelectedTabId = () => {
    return $("#scrollContainer a.tab-invoice.active").data('status-id');
}

//const openModalFileHistory = () => {
//    const documentId = $("#documentId").text()
//    GenerateApprovalListHistory(documentId);
//    GenerateLogHistoryList(documentId);
//    toggleModalDialog('modal_history-id', 'z-50');

//}
//function GenerateLogHistoryList(documentId) {
//    $.ajax({
//        url: "GetLogHistory?documentId=" + documentId,
//        method: 'GET',
//        dataType: 'JSON',
//        beforeSend: function () {
//            toggleModalDialog('modal_loading-id')
//        },
//        success: function (response) {
//            let html = '';
//            $("#table-doc-history-data").html(html);
//            (response ?? []).forEach((item) => {
//                html += `
                
//                 <tr>
//                    <td class="px-3 py-3 text-sm font-medium border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        ${item?.FullName}
//                    </td>
//                    <td class="px-3 py-3 text-sm font-medium border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        ${item?.PositionName}
//                    </td>
//                    <td class="px-3 py-3 text-sm font-medium text-left border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        <label class="inline-flex items-center font-medium cursor-pointer badge badge-green">
//                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-green-500"></span>
//                            ${item?.StatusDescription}
//                        </label>
//                    </td>
//                    <td class="px-3 py-3 text-sm font-medium text-left border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        ${formatDate(item?.CreatedDate)}
//                    </td>
//                </tr>

//                `
//            });
//            $("#table-doc-history-data").html(html);
//        },
//        error: function (error) {
//            alert('Error: ' + error);
//        },
//        complete: function () {
//            toggleModalDialog('modal_loading-id')
//        },
//    });
//}
//function GenerateApprovalListHistory(documentId) {
//    $.ajax({
//        url: "GetFileHistory?documentId=" + documentId,
//        method: 'GET',
//        dataType: 'JSON',
//        beforeSend: function () {
//            toggleModalDialog('modal_loading-id')
//        },
//        success: function (response) {
//            let html = '';
//            $("#table-file-history-data").html(html);
//            (response ?? []).forEach((item) => {
//                html += `
                
//                 <tr>
//                    <td class="px-3 py-3 text-sm font-medium border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        ${item?.FullName}
//                    </td>
//                    <td class="px-3 py-3 text-sm font-medium border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        ${item?.PositionName}
//                    </td>
//                    <td class="px-3 py-3 text-sm font-medium text-left border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        <label class="inline-flex items-center font-medium cursor-pointer badge badge-green">
//                            <span class="dot-filter-badge w-1.5 h-1.5 rounded-full me-1.5 bg-green-500"></span>
//                            ${item?.StatusDescription}
//                        </label>
//                    </td>
//                    <td class="px-3 py-3 text-sm font-medium text-left border text-secondary-900 border-cloudy-140 whitespace-nowrap">
//                        ${formatDate(item?.CreatedDate)}
//                    </td>
//                </tr>

//                `
//            });
//            $("#table-file-history-data").html(html);
//            //toggleModalDialog('modal_history-id', 'z-50');
//        },
//        error: function (error) {
//            alert('Error: ' + error);
//        },
//        complete: function () {
//            toggleModalDialog('modal_loading-id')
//        },
//    });
//}

const onDownloadMultipleFile = (e) => {
    e.preventDefault();
    const documentId = $("#documentId").text()
    $.ajax({
        url: "DownloadMultipleFileAsZip",
        method: 'POST',
        data: {
            documentId: documentId
        },
        cache: false,
        xhrFields: {
            responseType: 'blob'
        },
        success: function (response, textStatus, request) {
            downloadBlobFile(new Blob([response], { type: request.getResponseHeader('content-type') }), `files-${formatDateyyyymmddhhmmss()}`);
            toggleSnackbar('snackbar-id', 'other', '', '', 'File Downloaded')
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}
