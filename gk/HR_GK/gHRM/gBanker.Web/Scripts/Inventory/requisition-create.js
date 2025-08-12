var Page = {
    RDList: [],
    Load: function () {
        this.BindEvents();
        TableGrid.AddRow();
    },
    BindEvents: function () {
        $("#RequisitionDate").datepicker({ dateFormat: "dd-M-yy", showAnim: "scale" });
        $("#RequisitionDate").datepicker('setDate', new Date());
        $("#btnAddRow").click(function (e) {
            e.preventDefault();
            TableGrid.AddRow();
        });
    },
    Clear: function () {
        $("#RequisitionNo").val("");
        $("#RequestStore").val("");
        $("#RequisitionDate").datepicker('setDate', new Date());
        TableGrid.Clear();
    },
    Save: function () {
        $("#btnSave").prop("disabled", true);

        if (!Page.IsValid()) {
            $("#btnSave").prop("disabled", false);
            return;
        }
        var fdata = new FormData();
        var token = $("input[name='__RequestVerificationToken']").val();
        fdata.append("__RequestVerificationToken", token);
        fdata.append("Data", JSON.stringify({
            RequisitionNo: $("#RequisitionNo").val(),
            RequisitionDate: $("#RequisitionDate").val(),
            RDList: Page.RDList
        }));
        Req.POST.Save(fdata, function () {
            $.alert.open("Success", "Data Saved successfully!");
            $("#btnSave").prop("disabled", false);
        }, function () {
            $("#btnSave").prop("disabled", false);
        });
    },
    IsValid: function () {
        var Valid = true;

        if ([null, ""].includes($("#RequisitionNo").val())) {
            $.alert.open("Error", "Requisition No is required");
            return false;
        }
        if ([null, ""].includes($("#RequisitionDate").val())) {
            $.alert.open("Error", "Date is required");
            return false;
        }
        Page.RDList = TableGrid.GetDataList();

        for (var i = 0; i < Page.RDList.length; i++) {
            x = Page.RDList[i];

            if (0 == x.ItemId && [null, "", "0"].includes(x.Qty) && [null, ""].includes(x.Remark)) {
                continue;
            }
            if (0 == x.ItemId) {
                $.alert.open("Error", "Valid Item is required on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if ([null, "", 0].includes(x.Qty)) {
                $.alert.open("Error", "Quantity is required on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if (parseFloat(x.Qty) != parseInt(x.Qty)) {
                $.alert.open("Error", "Quantity must be a valid Integer on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if (parseInt(x.Qty) < 0) {
                $.alert.open("Error", "Quantity must be positive number on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
        }
        return Valid;
    }
};

var TableGrid = {
    MaxSerialNo: 0,
    AddRow: function () {
        TableGrid.MaxSerialNo += 1;
        $("#tbody").append("" +
            "<tr>" +
                "<td style='width: 20px;' class='rdetail-row-no'>" + (TableGrid.MaxSerialNo) + "</td>" +
                "<td><input type='text' class='rdetail-item form-control input-sm' autocomplete='off' value=''/></td > " +
                "<td style='width: 80px;'><input type='number' class='rdetail-qty form-control input-sm' onkeypress='return validDecimalNumber(this,event);' value='0'/></td>" +
                "<td><input type='text' class='rdetail-remark form-control input-sm' autocomplete='off' value=''/></td>" +
                "<td style='width: 20px;'><a href='javascript:;' id='btnDelete' onclick='TableGrid.DeleteRow(this,event)'><i class='fa fa-trash-o fa-2x'></i></a></td>" +
            "</tr>");
        var Row = $("#tblGrid tbody tr:last-child");
        TableGrid.RowBindEvents(Row);
    },
    DeleteRow: function(t, e) {
        e.preventDefault();
        if ($("#tblGrid tbody tr").length == 1) {
            $.alert.open("Error", "Atleast one Item is required to make a Requisition");
            return;
        }
        t.parentElement.parentElement.remove();
        TableGrid.MaxSerialNo = 0;
        $("#tblGrid tbody tr").each(function () {
            TableGrid.MaxSerialNo += 1;
            $(this).closest('tr').find('td').eq(0).html(TableGrid.MaxSerialNo);
        });
    },
    RowBindEvents: function (Row) {
        Row.find(".rdetail-item").autocomplete({
            source: function (request, response) {
                var fdata = new FormData();
                var token = $("input[name='__RequestVerificationToken']").val();
                fdata.append("__RequestVerificationToken", token);
                fdata.append("Data", request.term);
                Req.POST.ItemAutocomplete(fdata, function (data) {
                    response(data);
                });
            },
            minLength: 3,
            select: function (event, ui) {
                $(this).closest("tr").attr("data-item-id", ui.item.Id);
            }
        });
    },
    Clear: function () {
        $("#tblGrid tbody").html("");
        this.AddRow();
    },
    GetDataList: function () {
        var List = [];
        $("#tblGrid tbody tr").each(function () {
            var ItemName = $(this).find(".rdetail-item").val();
            var ItemId = $(this).attr("data-item-id");
            ItemId = null == ItemId ? 0 : parseInt(ItemId);
            ItemId = [null, ""].includes(ItemName) ? 0 : ItemId;
            List.push({
                RowNo: $(this).find(".rdetail-row-no").html(),
                ItemId: ItemId,
                Qty: $(this).find(".rdetail-qty").val(),
                Remark: $(this).find(".rdetail-remark").val()
            });
        });
        return List;
    }
};

var Req = {
    POST: {
        ItemAutocomplete: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Requisition/ItemAutocomplete',
                type: 'Post',
                data: Data,
                async: true,
                contentType: false,
                processData: false,
                success: function (response) {

                    if ("Error" == response.Result) {
                        $.alert.open("Error", response.Message);
                        if (null != err_callback) { err_callback(); }
                        return;
                    }
                    if (null != callback) { callback(response); }
                },
                error: function (data, textStatus, jqXHR) {
                    $.alert.open("Error", data + ": " + textStatus + ": " + jqXHR, 'Error!!!');
                    if (null != err_callback) { err_callback(); }
                }
            });
        },
        Save: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Requisition/Save',
                type: 'Post',
                data: Data,
                async: true,
                contentType: false,
                processData: false,
                success: function (response) {

                    if ("Error" == response.Result) {
                        $.alert.open("Error", response.Message);
                        if (null != err_callback) { err_callback(); }
                        return;
                    }
                    if (null != callback) { callback(); }
                },
                error: function (data, textStatus, jqXHR) {
                    $.alert.open("Error", data + ": " + textStatus + ": " + jqXHR, 'Error!!!');
                    if (null != err_callback) { err_callback(); }
                }
            });
        }
    }
};

function validDecimalNumber(t, event) {

    if ((event.keyCode < 48 || event.keyCode > 57) && event.keyCode != 46 && event.keyCode != 8) {
        event.preventDefault();
    }
}

$(function () {
    Page.Load();
});