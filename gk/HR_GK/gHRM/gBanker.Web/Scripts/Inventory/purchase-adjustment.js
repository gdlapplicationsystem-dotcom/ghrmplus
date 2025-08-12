var Page = {
    Load: function () {
        this.BindEvents();
        AdjustGrid.Load(SIDetailList);
    },
    IsNumber: function (Value) {
        return ![null, ""].includes(Value) && !isNaN(Value);
    },
    BindEvents: function () { },
    Save: function () {
        $("#btnSave").prop("disabled", true);

        var DataList = AdjustGrid.GetData();
        if (!Page.IsValid(DataList)) {
            $("#btnSave").prop("disabled", false);
            return;
        }
        var Data = {
            Id: StockInId,
            AdjDetail: DataList
        };
        Req.POST.Save(JSON.stringify(Data), function (AdjustmentNo) {
            $.alert.open("Success", "Data Saved successfully!");
            $("#AdjustmentNoContainer").show();
            $("#AdjustmentNo").html(AdjustmentNo);
        }, function () {
            $("#btnSave").prop("disabled", false);
        });
    },
    IsValid: function (List) {
        var Valid = true;
        for (var i = 0; i < List.length; i++) {
            x = List[i];

            if ([null, "", "0"].includes(x.AdjQty)) {
                $.alert.open("Error", "Quantity is required for Item: " + x.ItemName);
                Valid = false;
                break;
            }
            if (x.AdjQty < 0) {
                $.alert.open("Error", "Quantity must be positive number for Item: " + x.ItemName);
                Valid = false;
                break;
            }
            if ("-" == x.AdjType && x.AdjQty > x.CurrQty) {
                $.alert.open("Error", "Quantity can not be greater than Current Qty for Item: " + x.ItemName);
                Valid = false;
                break;
            }
        }
        if (0 == List.length) {
            $.alert.open("Error", "Atleast one Item is required to make adjustment");
            return false;
        }
        return Valid;
    }
};

var AdjustGrid = {
    DataList: [],
    Load: function (List) {
        AdjustGrid.DataList = List;
        $("#adjustment-grid").kendoGrid({
            columns: [
                {
                    field: "ItemName",
                    title: "Item Description",
                    width: "60px",
                    encoded: false
                },
                {
                    field: "CurrentQty",
                    title: "Current Qty",
                    width: "10px",
                    headerAttributes: { style: 'width: 60px; text-align: right' },
                    attributes: { style: 'width: 60px; text-align: right' },
                    encoded: false
                },
                {
                    title: "Type",
                    width: "10px",
                    template: function (data) {
                        return "<select id='adjustment-grid-type-" + data.ItemId + "' class='form-control' onchange='AdjustGrid.OnAdjustQtyChange(" + data.ItemId + ")' style='padding: 0 12px; width: 36px;'>" +
                                "<option>-</option>" +
                                "<option>+</option>"
                            "</select>";
                    }
                },
                {
                    title: "Quantity",
                    width: "10px",
                    template: function (data) {
                        return "<input id='adjustment-grid-qty-" + data.ItemId + "' type='text' class='form-control' onkeypress='return validIntNumber(this,event);' onkeyup='AdjustGrid.OnAdjustQtyChange(" + data.ItemId + ")' style='padding: 0 12px; width: 36px; text-align: right;' value='0'/>"
                    }
                },
                {
                    title: "Balance",
                    width: "10px",
                    headerAttributes: { style: 'text-align: right' },
                    attributes: { style: 'text-align: right' },
                    template: function (data) {
                        return "<span id='adjustment-grid-balance-" + data.ItemId + "'>" + data.CurrentQty + "</span>"
                    }
                }
            ],
            noRecords: {
                template: "<span style='padding: 10px;display: block;'>No data available</span>"
            },
            dataSource: { data: AdjustGrid.DataList }
        });
    },
    OnAdjustQtyChange: function (ItemId) {
        var BalanceQty = 0;
        var AdjustmentType = $("#adjustment-grid-type-" + ItemId).val();
        var AdjustmentQty = $("#adjustment-grid-qty-" + ItemId).val();
        AdjustmentQty = Page.IsNumber(AdjustmentQty) ? parseFloat(AdjustmentQty) : 0;
        var x = AdjustGrid.DataList.find(function (y) { return y.ItemId == ItemId; });
        if (x) {
            AdjustmentQty = "+" == AdjustmentType ? AdjustmentQty : -AdjustmentQty;
            BalanceQty = x.CurrentQty + AdjustmentQty;
        }
        $("#adjustment-grid-balance-" + ItemId).html(BalanceQty);
    },
    GetData: function () {
        var DataList = [];
        AdjustGrid.DataList.forEach(function (x) {
            var AdjustmentType = $("#adjustment-grid-type-" + x.ItemId).val();
            var AdjustmentQty = $("#adjustment-grid-qty-" + x.ItemId).val();
            AdjustmentQty = Page.IsNumber(AdjustmentQty) ? parseFloat(AdjustmentQty) : 0;
            if (0 != AdjustmentQty) {
                DataList.push({
                    ItemId: x.ItemId,
                    ItemName: x.ItemName,
                    CurrQty: x.CurrentQty,
                    AdjType: AdjustmentType,
                    AdjQty: AdjustmentQty
                });
            }
        });
        return DataList;
    }
};

var Req = {
    POST: {
        Save: function (Data, callback, err_callback) {
            $.ajax({
                url: '/PurchaseAdjustment/Save',
                type: 'Post',
                data: Data,
                dataType: 'json',
                async: true,
                contentType: 'application/json',
                success: function (response) {

                    if (!response.success) {
                        $.alert.open("Error", response.message);
                        if (null != err_callback) { err_callback(); }
                        return;
                    }
                    if (null != callback) { callback(response.message); }
                },
                error: function (data, textStatus, jqXHR) {
                    $.alert.open("Error", data + ": " + textStatus + ": " + jqXHR, 'Error!!!');
                    if (null != err_callback) { err_callback(); }
                }
            });
        }
    }
};

function validIntNumber(t, event) {

    if (event.keyCode < 48 || event.keyCode > 57) {
        event.preventDefault();
    }
}

$(function () {
    Page.Load();
});