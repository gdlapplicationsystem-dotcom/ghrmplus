

$(function () {
    $('#batchSyncToAuthUser').on('click', function () {

        $.alert.open('confirm', 'Are you sure you want to sync user to auth server?', function (button) {
            if (button == 'yes') {

                $.ajax({
                    type: 'GET',
                    contentType: "application/json; charset=utf-8",
                    url: '/Account/SyncUserToAuthServer',
                    data: {},
                    dataType: 'json',
                    async: true,
                    success: function (data) {
                        if (data.result === 1) {
                            $.alert.open("Success", data.message);
                        } else {
                            $.alert.open("Error", data.message);
                        }
                    },
                    error: function (request, status, error) {
                        alert(request.statusText + "/" + request.statusText + "/" + error);
                    }
                });

            }
        });

    })
})