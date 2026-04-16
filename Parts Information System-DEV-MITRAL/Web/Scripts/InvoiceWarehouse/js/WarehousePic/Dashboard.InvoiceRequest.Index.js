jQuery(function ($) {
});

function GetCountData() {
    $.ajax({
        url: "GetCountData",
        method: 'POST',
        dataType: 'JSON',
        cache: false,
        success: function (response) {
            $("#total-draft").text(response?.TotalDraft)
            $("#total-inprogress").text(response?.TotalInprogressVendor)
            $("#total-completed").text(response?.TotalCompleted)
            $("#total-rejected").text(response?.TotalRejected)
            $("#total-actionneeded").text(response?.TotalActionNeeded)

            $("#total-need-verification").text(response?.TotalNeedVerification)
            $("#total-waiting-revision").text(response?.TotalWaitingForRevision)
            $("#total-waiting-approval").text(response?.TotalWaitingForApproval)
            $("#total-submitted-finance").text(response?.TotalSubmittedToFinance)
            $("#total-rejected-warehouse").text(response?.TotalRejected)
        },
        error: function (error) {
            alert('Error: ' + error);
        }
    });

}