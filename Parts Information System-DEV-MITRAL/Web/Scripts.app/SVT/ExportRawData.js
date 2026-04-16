var $table = $('#table-export');

$(function () {
    function search() {
        let formFilter = $("#filters-form").serializeArray();

        if ($.fn.DataTable.isDataTable($table)) {
            $table.DataTable().destroy();
        }

        if ($('#startDate').val().length <= 0 || $('#endDate').val().length <= 0) {
            Swal.fire({title: "Warning", icon: "warning", text: "Start Date, and End Date is Required!"})
            return;
        }

        $table.DataTable({
            ajax: {
                url: '/SVT/ExportRawDatatable',
                type: "POST",
                dataType: "json",
                data: (d) => {
                    
                    d.filters = [
                        {
                            name: "Vendor", value: () => {
                                let arr = [];
                                formFilter.filter(f => f.name === "Vendor").forEach(item => {
                                    arr.push(item.value);
                                });

                                return arr;
                            }
                        },
                        {
                            name: "Plant", value: () => {
                                let arr = [];
                                formFilter.filter(f => f.name === "Plant").forEach(item => {
                                    arr.push(item.value);
                                });

                                return arr;
                            }
                        },
                        { name: "StartDate", value: $('#startDate').val() },
                        { name: "EndDate", value: $('#endDate').val() }
                    ];
                }
            },
            language: {
                "lengthMenu": "Show _MENU_",
                "search": "",
            },
            layout: {
                topEnd: {
                    features: [
                        {
                            buttons: [
                                {
                                    //extend: 'excel',
                                    //title: 'Vendor List',
                                    //customize: function (xlsx) {
                                    //    var sheet = xlsx.xl.worksheets['sheet1.xml'];
                                    //    $('c[r=A1] t', sheet).text('Master Strategic Vendor');
                                    //    $('row:first c', sheet).attr('s', '2'); // first row is bold
                                    //    $('row c', sheet).attr('s', '25');
                                    //},
                                    //exportOptions: {
                                    //    columns: [0, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13]
                                    //},
                                    className: 'btn-outline',
                                    text: '<span style="vertical-align: middle;"<i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                    action: function () {
                                        var vendor = $('#vendorSelect').val() || '';
                                        var start = $('#startDate').val() || '';
                                        var end = $('#endDate').val() || '';
                                        var plant = $('#plantSelect').val() || '';

                                        console.log("count vendor: ", vendor.length);
                                        if (vendor.length > 50) vendor = '';

                                        window.open(`/SVT/ExportToExcel?VendorId=${vendor}&BusinessArea=${plant}&StartDate=${start}&EndDate=${end}`, '_blank');
                                    }

                                }
                            ]
                        }
                    ]

                }
            },
            processing: true,
            serverSide: true,
            columns: [
                {
                    title: 'No', className: "text-center", width: "5%",
                    render: function (data, type, row, meta) {
                        return meta.row + meta.settings._iDisplayStart + 1;
                    }
                },
                {
                    data: 'VendorId', title: 'Vendor ID', halign: 'right', align: 'left', sortable: true, switchable: false,
                },
                {
                    data: 'Vendor', title: 'Vendor Name', halign: 'left', align: 'left', sortable: true, switchable: false,
                    render: (data) => {
                        return data?.Name ?? "-";
                    },
                },
                {
                    data: 'CompanyCode', title: 'Company Code', halign: 'right', align: 'left', sortable: true, switchable: false,
                },
                {
                    data: 'Branch', title: 'Plant', halign: 'left', align: 'left', sortable: true, switchable: false,
                    render: (data) => {
                        if (!data?.BusinessArea) return "-";
                        return data?.BusinessArea.replace("0", "1") + " - " + data.Name;
                    },
                },
                {
                    data: 'DocumentNumber', title: 'Doc Number', halign: 'right', align: 'left', sortable: true, switchable: false,
                },
                {
                    data: 'ClearingDocument', title: 'Clearing Doc', halign: 'right', align: 'left', sortable: true, switchable: false,
                },
                {
                    data: 'Date', title: 'Date', halign: 'center', align: 'left', sortable: true, switchable: false,
                    render: function (data, row, alldata) {
                        return data == null ? "-" : dateToString(data);
                    }
                },
                {
                    data: 'Text', title: 'Text', halign: 'left', align: 'left', sortable: true, switchable: false,
                },
                {
                    data: 'Currency', title: 'Currency', halign: 'center', align: 'left', sortable: true, switchable: false,
                },
                {
                    data: 'Amount', title: 'Amount', halign: 'right', align: 'left', sortable: true, switchable: false,
                    render: (data) => {
                        return new Intl.NumberFormat('en-US').format(Math.abs(data))
                        //return new Intl.NumberFormat('en-US', {
                        //    style: 'currency',
                        //    currency: 'USD',
                        //}).format(Math.abs(data))
                    }
                },
            ],
        })
    }

    $("#btnSearch").on("click", search)

    $("#btnReset").on("click", () => {
        $('#vendorSelect').multiselect('refresh');
        $('#plantSelect').multiselect('refresh');
        $('#startDate').val(null)
        $('#endDate').val(null)
    })

});
