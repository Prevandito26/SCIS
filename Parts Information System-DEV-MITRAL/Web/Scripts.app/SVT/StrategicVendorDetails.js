var $table = $('#table-potential-vendors-details');

function SubmitData(Action) {
    var form = $("#StrategicVendorDetailsForm").serialize();
    $('.overlay').removeClass('hidden');

    var serializedData = [];

    $table.dataTable().api().rows().every(function () {
        var row = this.node();
        $(row).find('input, select, textarea').each(function () {
            var name = encodeURIComponent($(this).attr('name'));
            var value = encodeURIComponent($(this).val());
            serializedData.push(name + "=" + value);
        });
    });

    var serializedDataString = serializedData.join("&");

    $.ajax({
        url: "/SVT/StrategicVendorDetailsSave?action=" + Action,
        type: "POST",
        dataType: "json",
        data: form + "&" + serializedDataString,
        success: function (result) {
            $('.overlay').addClass('hidden');
            if (result.Status === 0) {
                if (result.Msg !== undefined) {
                    Swal.fire({ title: "Success", icon: "success", text: result.Msg }).then(result => {
                        if (Action == "calculate") window.location.reload();
                        else window.location.href = "/SVT/StrategicVendors"
                    })
                    
                }
                $("#progress").hide();
                $("[name=refresh]").trigger("click");
                $table.DataTable().ajax.reload();
            } else {
                if (result.Msg !== undefined) Swal.fire({ title: "Failed !", icon: "error", text: result.Msg })
                $("#progress").hide();
            }
            return false;
        },
    });
}

function btnLoading(action) {
    if (action == 'calculate') {
        $('.calculate').prop('disabled', true);
        $('.calculate').addClass('loading');
    } else if (action == 'save_as_draft') {
        $('.save_as_draft').prop('disabled', true);
        $('.save_as_draft').addClass('loading');
    } else if (action == 'submit') {
        $('.submit').prop('disabled', true);
        $('.submit').addClass('loading');
    }
}

function removeLoading(action) {
    if (action == 'calculate') {
        $('.calculate').prop('disabled', false);
        $('.calculate').removeClass('loading');
    } else if (action == 'save_as_draft') {
        $('.save_as_draft').prop('disabled', false);
        $('.save_as_draft').removeClass('loading');
    } else if (action == 'submit') {
        $('.submit').prop('disabled', false);
        $('.submit').removeClass('loading');
    }
}

function OpenAssessmentSignal() {
    const urlParams = new URLSearchParams(window.location.search);
    const Id = urlParams.get('Id');

    if (Id) $.ajax({
        type: "POST",
        url: "/SVT/OpenAssessmentSignal?Id=" + Id,
        dataType: "json",
        success: function (data) {
            //console.log(data);
        },
        error: function (data) {
            console.error(data);
        }
    });
}

$(function () {
    var buttons = [];
    if (!IsOriginal) buttons = [
        {
            className: 'btn btn-warning calculate',
            text: '<span style="vertical-align: middle;"><i class="fa fa-calculator"></i> Calculate</span>',
            action: function (e, dt, node, config) {
                SubmitData("calculate");
            }
        },
        {
            className: 'btn btn-secondary save_as_draft',
            text: '<span style="vertical-align: middle;"><i class="fa fa-pencil-square-o"></i> Save as Draft</span>',
            action: function (e, dt, node, config) {
                SubmitData("save_as_draft");
            }
        },
        {
            className: 'btn btn-success submit',
            text: '<span style="vertical-align: middle;"><i class="fa fa-floppy-o"></i> Submit</span>',
            action: function (e, dt, node, config) {
                SubmitData("submit");
            }
        },
        //{
        //    extend: 'excel',
        //    'title': 'Strategic Vendor Detail',
        //    customize: function (xlsx) {
        //        var sheet = xlsx.xl.worksheets['sheet1.xml'];
        //        $('c[r=A1] t', sheet).text('');
        //        //$('c[r=A2] t', sheet).text('Strategic Vendor Details');
        //        //$('row:first c', sheet).attr('s', '2'); // first row is bold
        //        var downrows = 3;
        //        var clRow = $('row', sheet);
        //        //update Row
        //        clRow.each(function () {
        //            var attr = $(this).attr('r');
        //            var ind = parseInt(attr);
        //            ind = ind + downrows;
        //            $(this).attr("r", ind);
        //        });

        //        // Update  row > c
        //        $('row c ', sheet).each(function () {
        //            var attr = $(this).attr('r');
        //            var pre = attr.substring(0, 1);
        //            var ind = parseInt(attr.substring(1, attr.length));
        //            ind = ind + downrows;
        //            $(this).attr("r", pre + ind);
        //        });
        //        function Addrow(index, data) {
        //            msg = '<row r="' + index + '">'
        //            for (i = 0; i < data.length; i++) {
        //                var key = data[i].k;
        //                var value = data[i].v;
        //                msg += '<c r="' + key + index + '">';
        //                msg += '<is>';
        //                msg += '<t>' + value + '</t>';
        //                msg += '</is>';
        //                msg += '</c>';
        //            }
        //            msg += '</row>';
        //            return msg;
        //        }

        //        //insert
        //        var typeSVL = $('#typeSVL').text();
        //        var nameSVL = $('#nameSVL').text();
        //        var categorySVL = $('#categorySVL').text();
        //        var r1 = Addrow(1, [{ k: 'A', v: 'Type : ' + typeSVL }]);
        //        var r2 = Addrow(2, [{ k: 'A', v: 'Name : ' + nameSVL }]);
        //        var r3 = Addrow(3, [{ k: 'A', v: 'Category : ' + categorySVL }]);

        //        sheet.childNodes[0].childNodes[1].innerHTML = r1 + r2 + r3 + sheet.childNodes[0].childNodes[1].innerHTML;
        //    },
        //    //className: 'btn-outline',
        //    text: '<span style="vertical-align: middle;"><i class="fa fa-file-excel-o"></i> Export To Excel</span>',
        //    exportOptions: {
        //        format: {
        //            body: function (inner, rowidx, colidx, node) {
        //                if ($(node).children("select").length > 0) {
        //                    var selectNode = node.firstElementChild;
        //                    var txt = selectNode.options[selectNode.selectedIndex].value;
        //                    return txt;
        //                } if ($(node).children("input").length > 0) {
        //                    var selectNode = node.firstElementChild;
        //                    var txt = selectNode.value;
        //                    return txt
        //                } if ($(node).children("span").length > 0) {
        //                    var txt = $(node).children("span").text();
        //                    return txt
        //                } else {
        //                    return inner; // the standard cell contents
        //                }
        //            }
        //        }
        //    }
        //    //action: function (e, dt, node, config) {
        //    //    //loadModal('/svt/BranchCreate');
        //    //}
        //}
    ]

    $table.DataTable({
        "bPaginate": false,
        "bLengthMenu": false,
        "bInfo": false,
        layout: {
            topEnd: {
                features: [
                    {
                        buttons: buttons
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

    OpenAssessmentSignal();
    setInterval(OpenAssessmentSignal, 30000)
});