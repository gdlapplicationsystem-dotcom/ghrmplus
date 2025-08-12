$(document).ready(function () {

    $('#grid').jtable({
        paging: true,
        pageSize: 20,
        sorting: true,
        actions: {
            listAction: function (postData, jtParams) {
                return $.Deferred(function ($dfd) {
                    $.ajax({
                        url: '/Common/GetAllItemUnits?jtStartIndex=' + jtParams.jtStartIndex + '&jtPageSize=' + jtParams.jtPageSize + '&jtSorting=' + jtParams.jtSorting,
                        type: 'POST',
                        dataType: 'json',
                        data: postData,
                        success: function (data) {
                            $dfd.resolve(data);
                        },
                        error: function () {
                            $dfd.reject();
                        }
                    });
                });
            }

        },
        fields: {
            Id: {
                key: true,
                list: false,
                create: false,
                edit: false
            },            
            Name: {
                title: 'Name',
                width: '30%'

            },
            ShortName: {
                title: 'Short Name',
                width: '30%'

            },
            EditLink: {
                title: "Edit",
                sorting: false,
                display: function (data) {
                    return "<div class='text-center'><a href='#' onclick='GetByID(" + data.record.Id + ",1)'><i class='fa fa-pencil-square-o'></i></a></div>";
                }
            },
            Delete: {
                title: "Delete",
                display: function (data) {
                    return '<div class="text-center delete-link"><a href="#" onclick="GetByID(' + data.record.Id + ',2)"><i class="fa fa-trash-o"></i></a></div>';
                }
            },
        }
    });
    $('#grid').jtable('load');
    $("#btnSave").click(function () {
        setTimeout(function () {
            $('#grid').jtable('reload');
        }, 1500);
    });
});

function reloadGrid() {
    $('#grid').jtable('load', { filterColumn: $('#filterColumn').val(), filterValue: $('#filterValue').val() });
}

function GetByID(ids, status) {
    var data = GenerateAjaxRequest('/Common/GetByItemUnitID?ids=' + ids + '&status=' + (status == 1 ? 'u' : 'd'), null, "POST")
    if (status == 1) {
        $("#Id").val(data.Records.Id);
        $("#Name").val(data.Records.Name);
        $("#ShortName").val(data.Records.ShortName);
        $("#btnUpdate").show();
        $("#btnSave").hide();
    }
    else if (status == 2) {
        $.alert.open("Success", data.message);
        reloadGrid();
    }
}

function GenerateAjaxRequest(url, paramObject, type) {
    var objData = {};
    if (paramObject === null) {
        $.ajax({
            type: type,
            contentType: "application/json; charset=utf-8",
            url: url,
            dataType: 'json',
            cache: false,
            async: false,
            success: function (data) {
                objData = data;
            },
            error: function (request, status, error) {
                console.log(status.statusText);
                objData = {};
                alert(request.statusText + "/" + request.statusText + "/" + error);
            }
        });
    }
    else {
        $.ajax({
            type: type,
            contentType: "application/json; charset=utf-8",
            url: url,
            data: paramObject,
            dataType: 'json',
            cache: false,
            async: false,
            success: function (data) {
                objData = data;
            },
            error: function (request, status, error) {
                console.log(status.statusText);
                objData = {};
                alert(request.statusText + "/" + request.statusText + "/" + error);
            }
        });
    }
    return objData;
}

function UpdateItemUnits() {
    var dataObject = {
        Id: $("#Id").val(),
        Name: $("#Name").val(),
        ShortName: $("#ShortName").val(),
    };
    var data = GenerateAjaxRequest('/Common/UpdateItemUnits?', JSON.stringify({ model: dataObject }), "POST")
    if (data.result == 1) {
        $.alert.open("Success", data.message);
        reloadGrid();
    }
    else
        $.alert.open("Fail", data.message);
}
