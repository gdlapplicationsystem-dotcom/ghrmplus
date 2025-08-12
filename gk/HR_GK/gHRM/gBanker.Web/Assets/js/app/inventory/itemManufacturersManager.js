$(document).ready(function () {
    LoadManufacturers();
    $("#btnSave").click(function () {
        setTimeout(function () {
            reloadGrid();
        }, 1500);
    });
});

function LoadManufacturers() {
    var dataSource = new kendo.data.DataSource({
        type: "aspnetmvc-ajax",
        pageSize: 25,
        schema: {
            data: "data", // records are returned in the "data" field of the response
            total: "total" // total number of records is in the "total" field of the response
        },
        serverPaging: true,   // enable server paging
        serverSorting: true,
        serverFiltering: true,
        transport: {
            read: {
                url: '/Common/LoadManufacturers',
                dataType: 'json'
            }
        }
    });
    $("#grid").kendoGrid({
        dataSource: dataSource,
        groupable: false,
        reorderable: true,
        filterable: true,
        sortable: true,
        selectable: false,
        resizable: true,
        pageable: {
            refresh: true,
            pageSizes: true,
            buttonCount: 5
        },
        columns: [
            {
                field: "Id",
                hidden: true,
                filterable: false
            },
            {
                width: "120px",
                field: "Name",
                filterable: true,
                title: "Name"
            },
            {
                width: "120px",
                field: "Code",
                filterable: true,
                title: "Code"
            },
            {
                width: "120px",
                field: "Description",
                title: "Description"
            },
            {
                width: "50px",
                title: 'Edit',
                template: function (data) {
                    return "<div class='text-center'><a href='#' onclick='GetByID(" + data.Id + ",1)'><i class='fa fa-pencil-square-o'></i></a></div>";
                }
            },
            {
                title: "Delete",
                width: "50px",
                template: function (data) {
                    return '<div class="text-center delete-link"><a href="#" onclick="GetByID(' + data.Id + ',2)"><i class="fa fa-trash-o"></i></a></div>';
                }
            },
        ]
    });
}

function reloadGrid() {
    $('#grid').data('kendoGrid').dataSource.read();
    $('#grid').data('kendoGrid').refresh();
}

function GetByID(ids, status) {
    if (status == 1) {
        var data = GenerateAjaxRequest('/Common/GetByManufacturerID?ids=' + ids + '&status=' + (status == 1 ? 'u' : 'd'), null, "POST")
        $("#Id").val(data.Records.Id);
        $("#Code").val(data.Records.Code);
        $("#Name").val(data.Records.Name);
        $("#Description").val(data.Records.Description);
        $("#btnUpdate").show();
        $("#btnSave").hide();
    }
    else if (status == 2) {
        $.alert.open("confirm", "Delete this Manufacturer ?", function (x) {
            if ("yes" == x) {
                var data = GenerateAjaxRequest('/Common/GetByManufacturerID?ids=' + ids + '&status=' + (status == 1 ? 'u' : 'd'), null, "POST")
                $.alert.open("Success", data.message);
                reloadGrid();
            }
        });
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

function AddItemManufacturer(url) {
    //debugger;
    var dataObject = {
        Id: $("#Id").val(),
        Code: $("#Code").val(),
        Name: $("#Name").val(),
        Description: $("#Description").val(),
    };
    var data = GenerateAjaxRequest(url, JSON.stringify({ model: dataObject }), "POST")
    if (data.Result == "OK") {
        $.alert.open("Success", data.Message);
        $("input[type='text'],textarea").val('')
        reloadGrid();
    }
    else
        $.alert.open("Fail", data.Message);
}

function UpdateItemManufacturer() {
    //debugger;
    var dataObject = {
        Id: $("#Id").val(),
        Code: $("#Code").val(),
        Name: $("#Name").val(),
        Description: $("#Description").val(),
    };
    var data = GenerateAjaxRequest('/Common/UpdateItemManufacturer?', JSON.stringify({ model: dataObject }), "POST")
    if (data.result == 1) {
        $.alert.open("Success", data.message);
        $("input[type='text'],textarea").val('')
        reloadGrid();
    }
    else
        $.alert.open("error", data.message);
}
