
function ProcessProfitDistribution(distributionYear, transDate) {
    $.ajax({
        type: 'GET',
        contentType: "application/json; charset=utf-8",
        url: '/PFProfitDistributionProcess/ProcessProfitDistribution',
        data: { distributionYear: distributionYear, transDate: transDate },
        dataType: 'json',
        async: true,
        success: function (data) {
            $.alert.open("Message", data.message);
            if (data.status == 'ok' && data.IsProcessed == true) {
                $('#btnProcessProfitDistribution').prop('disabled', true);
            }
        },
        error: function (request, status, error) {
            $.alert.open("Message", "Unable to Process");
            $('#grid2').jtable('load', { filterColumn: $('#filterColumn').val(), filterValue: $('#filterValue').val() });
        }
    });
}

function clear() {
    $('#ProfitRate').val('');
    $('#DistributionYear').val('');
    $('#TransactionDate').val('');
}

function Distribute() {
    var distributionYear = $('#DistributionYear').val();
    var transDate = $('#TransactionDate').val();
    if (transDate == '') {
        alert('Check Transaction date');
        return;
    }

    ProcessProfitDistribution(distributionYear, transDate);
}

$(document).ready(function () {

    var isValidDistribution = $('#IsValidDistribution').val();

    if (isValidDistribution) {
        $('#btnProcessProfitDistribution').prop('disabled', false);       
    }
    else {
        $('#btnProcessProfitDistribution').prop('disabled', true);
    }

    $("#btnProcessProfitDistribution").click(function () {
        $.alert.open('confirm', 'Are you sure you want to distribute profit?', function (button) {
            if (button == 'yes') {
                Distribute();
                return true;
            }
            else {
                return false;
            }
        });
    });
});
