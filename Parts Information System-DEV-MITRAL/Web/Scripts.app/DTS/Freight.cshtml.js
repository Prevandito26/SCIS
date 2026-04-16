$table = $('#tableFreightCost');


const columnList1 = [
    {
        title: 'No',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        formatter: function (value, row, index) {
            return index + 1;  // Menampilkan nomor urut mulai dari 1
        },
        //sortable: true
    },
    {
        field: 'Origin',
        title: 'Origin',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Destination',
        title: 'Destination',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'Route',
        title: 'Route',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true
    },
    {
        field: 'ProductID',
        title: 'Product ID',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (value, row, index) {
            if (value == null) return '-';

            return value.replace(/^0+/, '');
        },
    },
    {
        field: 'Model',
        title: 'Model',
        halign: 'center',
        align: 'center',
        class: 'text-wrap',
        sortable: true
    },
    {
        field: 'Amount',
        title: 'Amount',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (value, row, index) {
            if (value == null) return '0';

            return parseFloat(value).toLocaleString('en-US', { minimumFractionDigits: 0, maximumFractionDigits: 0 });
        },
    },
    {
        field: 'ValidFrom',
        title: 'Valid From',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (value, row, index) {
            if (!value) return '-'; // Jika value kosong
            let date = new Date(parseInt(value.replace(/\/Date\((\d+)\)\//, '$1'))); // Parsing timestamp
            return date.toLocaleDateString('id-ID', {
                day: '2-digit',
                month: 'long',
                year: 'numeric'
            });
        },
    },
    {
        field: 'ValidTo',
        title: 'Valid To',
        halign: 'center',
        align: 'center',
        class: 'text-nowrap',
        sortable: true,
        formatter: function (value, row, index) {
            if (!value) return '-'; // Jika value kosong
            let date = new Date(parseInt(value.replace(/\/Date\((\d+)\)\//, '$1'))); // Parsing timestamp
            return date.toLocaleDateString('id-ID', {
                day: '2-digit',
                month: 'long',
                year: 'numeric'
            });
        },
    },
];

function showList() {    
    //var Route = $('#searchRoute').val();
    //var Model = $('#searchModel').val()
    //var Origin = $('#searchOrigin').val()
    //var Destination = $('#searchDestination').val()
    //    window.pis.table({
    //        objTable: $table,
    //        urlSearch: '/DTS/FreighCostPage',
    //        urlPaging: '/DTS/FreighCostXt',

    //        searchParams: {
    //            Route: Route,
    //            Model: Model,
    //            Origin: Origin,
    //            Destination: Destination
    //        },


    //        autoLoad: true

    //    })


    //$table.bootstrapTable({
    //    cache: false,
    //    pagination: true,
    //    search: false,
    //    striped: false,
    //    clickToSelect: false,
    //    sidePagination: 'server',
    //    showColumns: false,
    //    smartDisplay: false,
    //    pageSize: '10',
    //    formatNoMatches: function () {
    //        return 'Please contact Distribution for estimate freight cost';
    //    },
    //    responseHandler: function (resp) {
    //        var data = {};
    //        $.map(resp, function (value, key) {
    //            data[value.Key] = value.Value;
    //        });
    //        return data;
    //    },
    //    filterControl: true,
    //    columns: columnList

    //});

    materialInfoTableApproval();

} 

function showLoading() {
    var customElement = $("<div>", {
        "class": "col-md-12 text-center",
        "html": '<img src="' + myApp.fullPath + '/Content/Images/ajax-loading.gif" />',
        //"html"  : '<span class="text-center" style="font-size:16px;"><i class="fa fa-spinner fa-pulse fa-fw"></i></span> Loading, please wait...'
    });

    //$.LoadingOverlaySetup({
    //    background      : "rgba(0, 0, 0, 0.5)",
    //    //image           : "img/custom.svg",
    //    imageAnimation  : "1.5s fadein",
    //    imageColor      : "#ffcc00",
    //});
    //$.LoadingOverlay("show");
    $.LoadingOverlay("show", {
        image: "",
        //fontawesome : "fa fa-cog fa-spin",
        custom: customElement
    });

    if (myApp.Loading == null) {
        myApp.Loading = setTimeout(function () {
            $.LoadingOverlay("hide");
        }, 30000);
    }
}

function hideLoading() {
    $.LoadingOverlay("hide");
    if (myApp.Loading != null) {
        clearTimeout(myApp.Loading);
    }
}

function materialInfoTableApproval() {

    ShowLoading(); 

    var model = $('#searchModel').val();
    var origin = $('#searchOrigin').val();
    var destination = $('#searchDestination').val();
    var product = $('#searchProduct').val();

    if ($('#table-CKB').data('bootstrap.table')) {
        console.log('Destroying table...');
        $('#contentFreight').hide();
        $('#table-CKB').bootstrapTable('destroy');
    }

    console.log('Initializing table...');

    $("#table-CKB").bootstrapTable({
        url: '/DTS/GetDataFreight',
        method: 'post',
        contentType: 'application/x-www-form-urlencoded',
        queryParams: function (params) {

            var param = {
                "Origin": origin,
                "Destination": destination,
                "Model": model,
                "Product": product,
            };

            return {
                model: param,
            };

        },
        responseHandler: function (res) {
            return res.result || [];  
        },
        pagination: true,
        sidePagination: 'client',
        pageSize: 10,           
        //pageList: [10, 20, 30, 40, 50, 100, All],
        columns: columnList1,
        onPreBody: function () {
            $('#contentNotFound').hide();
            $('#table-container').show();
        },
        onLoadSuccess: function (data) {

            $('#contentFreight').fadeIn();

            if (data.length === 0) {
                $('#table-container').hide();
                $('#contentNotFound').fadeIn();
                console.log('Data kosong');
                HideLoading();
            } else {
                $('#contentNotFound').hide();
                observeTableRender(); 
               
            }

          
        },
        onRefresh: function () {
            $('#contentNotFound').hide();  
            $('#table-container').hide();  
        },
        onLoadError: function () {
            HideLoading();
            console.error('Failed to load data! Status:', status);
            alert('Failed to load data!');  
        },
        onPageChange: function (number, size) {
            console.log('Halaman:', number, 'Page Size:', size);
        },
        onPostBody: function () {
            $("#table-CKB tbody tr:odd").addClass('table-warning');
        }
    });
}

function observeTableRender() {
    const tableContainer = document.getElementById('table-container');
    const observer = new MutationObserver((mutations) => {
        mutations.forEach((mutation) => {
            if (tableContainer.offsetHeight > 0) {  
                HideLoading();
                console.log('Table fully rendered and visible.');
                observer.disconnect();  
            }
        });
    });

    observer.observe(tableContainer, {
        attributes: true,
        childList: true,
        subtree: true
    });
}


function sendEmail(event) {
    event.preventDefault();

    var model = $('#searchModel').val();
    var origin = $('#searchOrigin').val();
    var destination = $('#searchDestination').val();
    var product = $('#searchProduct').val();

    var param = {
        "origin": origin,
        "destination": destination,
        "model": model,
        "product": product,
    };

    $.ajax({
        url: '/DTS/SendEmailRequestCost',
        type: 'POST',
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify(param),
        success: function (res) {

            var textModal = 'Your request '  + res.result + ' successfully sent.' 

            if (res.result !== null && res.result !== "-") {
                swal({
                    title: "Email Delivered!",
                    text: textModal,
                    type: "success",
                    confirmButtonText: `OK`,
                })
            } else {
                swal({
                    title: "Email not delivered!",
                    text: "Something went wrong! Pleace contact your administrator.",
                    type: "error",
                    confirmButtonText: `OK`,
                })
            }

        }
    });
}

document.getElementById('btnLogoutDts').addEventListener('click', function () {
    const dropdownMenu = document.getElementById('logoutDts');
    dropdownMenu.classList.toggle('hidden');
});

$(document).ready(function () {
    $("#searchRoute").select2({
        placeholder: "Select a Route",
        minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetFreightRouteOption",
            type: "POST",
            data: function (params) {
                return {
                    type : 'Route',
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
                            text: list.Route,
                            id: list.Route
                        };
                    })
                };
            }
        }
    })

    $("#searchOrigin").select2({
        placeholder: "Select a Origin",
        //minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetFreightRouteOption",
            type: "POST",
            data: function (params) {
                return {
                    type: 'Origin',
                    key: params.term
                };
            },
            dataType: 'json',
            processResults: function (data) {
               
                var list = [];
                for (var i = 0; i < data.length; i++) {
                    list.push(data[i]);
                }

                return {
                    results: $.map(data, function (list) {
                        return {
                            text: list.Origin,
                            id: list.Origin
                        };
                    })
                };
            }
        }
    })

    $("#searchDestination").select2({
        placeholder: "Select a Destination",
        //minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetFreightRouteOption",
            type: "POST",
            data: function (params) {
                return {
                    type: 'Destination',
                    key: params.term
                };
            },
            dataType: 'json',
            processResults: function (data) {
                
                var list = [];
                for (var i = 0; i < data.length; i++) {
                    list.push(data[i]);
                }

                return {
                    results: $.map(data, function (list) {
                        return {
                            text: list.Destination,
                            id: list.Destination
                        };
                    })
                };
            }
        }
    })

    $("#searchProduct").select2({
        placeholder: "Select a Product",
        //minimumInputLength: 3,
        allowClear: true,
        ajax: {
            url: "/DTS/GetFreightRouteOption",
            type: "POST",
            data: function (params) {
                return {
                    type: 'Product',
                    key: params.term
                };
            },
            dataType: 'json',
            processResults: function (data) {
               
                var list = [];
                for (var i = 0; i < data.length; i++) {
                    list.push(data[i]);
                }

                return {
                    results: $.map(data, function (list) {
                        return {
                            text: list.Product,
                            id: list.Product
                        };
                    })
                };
            }
        }
    })
    //$("#searchModel").select2({
    //    placeholder: "Select a Model",
    //    //minimumInputLength: 3,
    //    allowClear: true,
    //    ajax: {
    //        url: "/DTS/GetFreightRouteOption",
    //        type: "POST",
    //        data: function (params) {
    //            return {
    //                type: 'Model',
    //                key: params.term
    //            };
    //        },
    //        dataType: 'json',
    //        processResults: function (data) {
    //            // Tranforms the top-level key of the response object from 'items' to 'results'
    //            console.log(data);
    //            var list = [];
    //            for (var i = 0; i < data.length; i++) {
    //                list.push(data[i]);
    //            }

    //            return {
    //                results: $.map(data, function (list) {
    //                    return {
    //                        text: list.Model,
    //                        id: list.Model
    //                    };
    //                })
    //            };
    //        }
    //    }
    //})
});


