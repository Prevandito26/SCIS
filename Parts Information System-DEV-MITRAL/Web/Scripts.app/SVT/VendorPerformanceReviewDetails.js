var $table = $('#table-potential-vendors-details');

function SubmitData(Action) {
    var form = $("#StrategicVendorDetailsForm").serialize();

    if (Action == "uploadVPR") {
        if ($('.vprfileinput').filter((_, input) => input.value === "").length > 0) return Swal.fire({ title: "Warning!", icon: "warning", text: "VPR File must be attached." });
    }

    $('.overlay').removeClass('hidden');
    $.ajax({
        url: "/SVT/StrategicVendorDetailsSave?action=" + Action,
        type: "POST",
        dataType: "json",
        data: form,
        success: function (result) {
            if (result.Status === 0) {
                if (result.Msg !== undefined) {
                    Swal.fire({ title: "Success", icon: "success", text: result.Msg }).then(result => {
                        if (Action == "saveVPR") return window.location.reload();
                        window.location.href = "/SVT/PerformanceVendors"
                    })
                }
            } else {
                if (result.Msg !== undefined) Swal.fire({ title: "Failed !", icon: "error", text: result.Msg })
                $("#progress").hide();
            }
            $('.overlay').addClass('hidden');
            return false;
        },
    });
}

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
                            {
                                className: 'btn btn-secondary uploadVPR',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-pencil-square-o"></i> Save as Draft</span>',
                                action: function (e, dt, node, config) {
                                    SubmitData("saveVPR");
                                }
                            },
                            {
                                className: 'btn btn-success uploadVPR',
                                text: '<span style="vertical-align: middle;"><i class="fa fa-floppy-o"></i> Submit</span>',
                                action: function (e, dt, node, config) {
                                    SubmitData("uploadVPR");
                                }
                            }
                        ]
                    }
                ]

            }
        },
        dataType: "json",
        processing: true,
        serverSide: false,
    })

});


function calculateScore() {
    $("input[name='Vendors.VendorId']").each(function (e, el) {
        const index = el.getAttribute('data-index');
        let VPRScore = parseFloat($("#VPRScore-" + index).val() ?? 0);
        let RCAScore = parseFloat($("#RCAScore-" + index).val() ?? 0);
        let RCAOLIScore = parseFloat($("#RCAOLIScore-" + index).val() ?? 0);
        let RCASLScore = parseFloat($("#RCASLScore-" + index).val() ?? 0);
        let ICScore = parseFloat($("#ICScore-" + index).val() ?? 0);
        let RCAUsageScore = parseFloat($("#RCAUsageScore-" + index).val() ?? 0);
        console.log("VPRScore", VPRScore)

        let totalScore = VPRScore + RCAScore + RCAOLIScore + RCASLScore + ICScore + RCAUsageScore;

        if (totalScore) $("#TotalScore-" + index).val(totalScore);

        let RiskAssessment = "Low Risk";
        let Evaluation = "No";

        if (totalScore >= 15) {
            RiskAssessment = "High Risk";
            Evaluation = "Yes";
        }
        else if (totalScore >= 10) {
            RiskAssessment = "Medium Risk";
            Evaluation = "Yes";
        }

        $("#RiskAssessment-" + index).val(RiskAssessment);

        $("#Evaluation-" + index).html(`<span class='badge text-bg-${Evaluation == "Yes" ? "success" : "danger"}'>${Evaluation}</span>`);
    })
}