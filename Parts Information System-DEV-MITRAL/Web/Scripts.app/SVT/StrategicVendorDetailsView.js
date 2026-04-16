var $table = $('#table-potential-vendors-details');

$(function () {
    $table.DataTable({
        "bPaginate": false,
        "bLengthMenu": false,
        "bInfo": false,   
        fixedHeader: {
            header: false,
            footer: false
        },
        layout: {
            topEnd: {
                features: [
                    {
                        buttons: [
                            //{
                                //extend: 'excel',
                                //'title': 'Strategic Vendor Detail',
                                //customize: function (xlsx) {
                                //    var sheet = xlsx.xl.worksheets['sheet1.xml'];
                                //    $('c[r=A1] t', sheet).text('Strategic Vendor Details');
                                //    $('row:first c', sheet).attr('s', '2'); // first row is bold
                                //    $('row c', sheet).attr('s', '25');
                                //},
                                //className: 'btn-outline',
                                //text: '<span style="vertical-align: middle;"><i class="fa fa-file-excel-o"></i> Export To Excel</span>',
                                //exportOptions: {
                                //    format: {
                                //        body: function (inner, rowidx, colidx, node) {
                                //            if ($(node).children("select").length > 0) {
                                //                var selectNode = node.firstElementChild;
                                //                var txt = selectNode.options[selectNode.selectedIndex].value;
                                //                return txt;
                                //            } if ($(node).children("input").length > 0) {
                                //                var selectNode = node.firstElementChild;
                                //                var txt = selectNode.value;
                                //                return txt
                                //            } if ($(node).children("span").length > 0) {
                                //                var txt = $(node).children("span").text();
                                //                return txt
                                //            } else {
                                //                return inner; // the standard cell contents
                                //            }
                                //        }
                                //    }
                                //}
                                //action: function (e, dt, node, config) {
                                //    //loadModal('/svt/BranchCreate');
                                //}
                            //}
                        ]
                    }
                ]

            }
        },
        dataType: "json",
        processing: true,
        serverSide: false,
        paging: false,
        responsive: true,
        autoWidth: true,
        paging: true,
        fixedColumns: {
            leftColumns: 4
        },
    })

});