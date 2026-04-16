$(document).ready(function () {
    console.log('hallo')
    GenerateTable(true);
    
});
var AuthLimitData;
function GenerateTable(isFirstLoad) {
    $.ajax({
        url: "GetAuthLimit",
        method: 'GET',
        dataType: 'JSON',
        cache: false,
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            AuthLimitData = response;
            var authTableHtml = '';
            (response ?? []).forEach((item) => {
                var position = '';
                if (item?.Position == "IW_Div_Head") {
                    position = "Division Head";
                } else {
                    position = "Chief/BOD";
                }
                if (item?.Type == 3) {
                    authTableHtml += `
                            <div class="flex flex-col items-start gap-4 w-full md:w-auto md:flex-row md:items-center ">
                            <div class="flex items-start flex-col gap-2 w-full md:w-auto md:flex-row md:items-center md:gap-4">
                                <span class="text-sm font-medium text-secondary-500">Below</span>
                                <div class="flex items-center w-full md:auto">
                                    <div class="relative z-0 w-full group">
                                        <div class="relative w-full md:w-[144px]">
                                            <div class="absolute inset-y-0 end-0 flex items-center pe-3 pointer-events-none">
                                                <span class="text-secondary-500">USD</span>
                                            </div>
                                            <input type="number" class="hidden block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500"
                                            placeholder="200.000" name="startAmount[]"
                                            id="Below_StartAmount_${item?.ID}" value="${item?.StartAmount}" >
                                            
                                            <input type="number" class="block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500"
                                            placeholder="200.000" name="endAmount[]"
                                            id="Below_EndAmount_${item?.ID}" value="${item?.EndAmount}" >
                                            <input name="type[]" value="${item?.Type}" class="hidden">
                                            <input name="id[]" value="${item?.ID}" class="hidden">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="flex items-start flex-col gap-2 w-full md:w-auto md:flex-row md:items-center md:gap-4">
                                <span class="text-sm font-medium text-secondary-500">USD, send Invoice to</span>
                                <div class="relative w-full md:w-[260px]">
                                    <input type="text" class="block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500" value="${position} (${item?.EmployeeName})" disabled>
                                </div>
                            </div>
                        </div>`;
                }
                if (item?.Type == 1) {
                    authTableHtml +=
                        `<div class="flex flex-col items-start gap-4 w-full md:w-auto md:flex-row md:items-center ">
                            <div class="flex items-center flex-row gap-2 w-full md:w-auto md:gap-4">
                                <div class="flex items-center w-full md:w-auto">
                                    <div class="relative w-full md:w-[144px]">
                                        <div class="absolute inset-y-0 end-0 flex items-center pe-3 pointer-events-none">
                                            <span class="text-secondary-500">USD</span>
                                        </div>
                                    <input type="number" class="block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500"
                                    placeholder="0" name="startAmount[]" id="Between_StartAmount_${item?.ID}" value="${item?.StartAmount}" >
                                </div>
                            </div>
                            <span class="w-5 h-[2px] bg-gray-1"></span>
                            <div class="flex items-center w-full md:w-auto">
                                <div class="relative z-0 w-full group">
                                    <div class="relative w-full md:w-[144px]">
                                        <div class="absolute inset-y-0 end-0 flex items-center pe-3 pointer-events-none">
                                            <span class="text-secondary-500">USD</span>
                                        </div>
                                        <input type="number" class="block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500"
                                        placeholder="0" name="endAmount[]" id="Between_EndAmount_${item?.ID}" value="${item?.EndAmount}" >
                                        <input name="type[]" value="${item?.Type}" class="hidden">
                                        <input name="id[]" value="${item?.ID}" class="hidden">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="flex items-start flex-col gap-2 w-full md:w-auto md:flex-row md:items-center md:gap-4">
                            <span class="text-sm font-medium text-secondary-500">USD, send Invoice to</span>
                            <div class="relative w-full md:w-[260px]">
                                <input type="text" class="block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500" value="${position} (${item?.EmployeeName})" disabled>
                            </div>
                        </div>
                        </div>`;
                }
                if (item?.Type == 2) {
                        authTableHtml += `
                            <div class="flex flex-col items-start gap-4 w-full md:w-auto md:flex-row md:items-center ">
                                <div class="flex items-start flex-col gap-2 w-full md:w-auto md:flex-row md:items-center md:gap-4">
                                    <span class="text-sm font-medium text-secondary-500">Above</span>
                                    <div class="flex items-center w-full md:auto">
                                        <div class="relative z-0 w-full group">
                                            <div class="relative w-full md:w-[144px]">
                                                <div class="absolute inset-y-0 end-0 flex items-center pe-3 pointer-events-none">
                                                    <span class="text-secondary-500">USD</span>
                                                </div>
                                                <input type="number" class="block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500"
                                                placeholder="200.000" id="Above_StartAmount_${item?.ID}" name="startAmount[]" value="${item?.StartAmount}"  >
                                                <input type="number" class="hidden block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500"
                                                placeholder="200.000" id="Above_EndAmount_${item?.ID}" name="endAmount[]" value="${item?.EndAmount}"  >
                                                <input name="type[]" value="${item?.Type}" class="hidden">
                                                <input name="id[]" value="${item?.ID}" class="hidden">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="flex items-start flex-col gap-2 w-full md:w-auto md:flex-row md:items-center md:gap-4">
                                    <span class="text-sm font-medium text-secondary-500">USD, send Invoice to</span>
                                    <div class="relative w-full md:w-[260px]">
                                        <input type="text" class="block w-full py-2 px-[14px] pe-10 text-gray_2-900 border border-gray-300 rounded-lg bg-white shadow-xs outline-none focus:ring-primary-500 focus:border-primary-500 read-only:text-secondary-500" value="${position} (${item?.EmployeeName})" disabled>
                                    </div>
                                </div>
                            </div>`;
                    }
            });
            $("#authrows-id").html(authTableHtml);
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
}
var selectedEmployeeId = '';
const PopUpAuthLimit = (id) => {
    toggleModalDialog('modal_auth_limit-id')
    $('#auth_limit-id').select2('open');
    selectedEmployeeId = id;
}
function SaveChanges() {
    console.log(AuthLimitData);
    var requestParam = [];
    var startAmount = document.getElementsByName("startAmount[]")
    var endAmount = document.getElementsByName("endAmount[]")
    var type = document.getElementsByName("type[]")
    var id = document.getElementsByName("id[]")
    for (let i = 0; i < startAmount.length; i++) {
        let data = {
            ID: id[i].value,
            StartAmount: type[i].value == 1 || type[i].value == 2 ? startAmount[i].value : null,
            EndAmount: type[i].value == 1 || type[i].value == 3 ? endAmount[i].value : null,
            Type: type[i].value
        };
        requestParam.push(data);
    }
    var paramInput = {
        Data: requestParam
    };
    $.ajax({
        url: "UpdateAuthLimit",
        method: 'POST',
        dataType: 'JSON',
        data: paramInput,
        cache: false,
        beforeSend: function () {
            toggleModalDialog('modal_loading-id')
        },
        complete: function () {
            toggleModalDialog('modal_loading-id')
        },
        success: function (response) {
            alert("success")
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });
    console.log(paramInput);
}