var Page = {
    StockOutId: 0,
    ValidationMsg: "",
    IsNumber: function (Value) {
        return ![null, ""].includes(Value) && !isNaN(Value);
    },
    Load: function () {
        ReturnGrid.Load([]);
        ExchangeGrid.Load();
        this.BindEvents();
    },
    BindEvents: function () {
        $("#InvoiceNo").kendoAutoComplete({
            dataTextField: "INo",
            filter: "contains",
            minLength: 1,
            dataSource: new kendo.data.DataSource({
                type: "aspnetmvc-ajax",
                serverFiltering: true,
                transport: {
                    read: {
                        url: "/SalesReturn/ReturnableInvoiceNoSearch",
                        dataType: 'json',
                        data: function (options) {
                            return { Term: options.filter.filters[0].value };
                        }
                    },
                },
                schema: { data: "data" }
            }),
            select: function (e) {
                var Item = this.dataItem(e.item.index());
                Page.StockOutId = Item.Id;
                Req.POST.GetStockOutDetailList(JSON.stringify({ Id: Item.Id }), function (data) {
                    ReturnGrid.Load(data);
                }, function () {
                    ReturnGrid.Load([]);
                });
            }
        });
        $("#Date").datepicker(
            {
                dateFormat: "dd-M-yy",
                showAnim: "scale",
            });
        $("#Date").datepicker('setDate', new Date());
    },
    Clear: function () {
        $("#tblGrid tbody,#tbody").html('');
        $("#Invoice_Number,#CustomerName,#PIdSearch,#CName,#Contact_Number,#Contact_Address").val("");
        $("#Sub_Total, #Subtotal_Discount, #Payable_Amount, #Paid_Amount, #Dues_Amount, #Return_Amount").val(0);
        $("#Store_Out_Date").datepicker('setDate', new Date());
        $(".pid-search-container").prop("disabled", false);
    },
    //Save: function (onSuccess) {
    //    $("#btnSave, #btnSavePrint").prop("disabled", true);
    //    var ReturnList = [], ExchangeList = [];

    //    ReturnGrid.DataList.forEach(function (x) {
    //        var ReturnQty = $("#return-grid-return-qty-" + x.Id).val();
    //        ReturnQty = Page.IsNumber(ReturnQty) ? parseFloat(ReturnQty) : 0;
    //        if (ReturnQty > 0) {
    //            var ReturnPrice = (x.Price * (100 - x.Disc)) / 100;
    //            ReturnList.push({ ItemId: x.Id, Qty: ReturnQty, Price: ReturnPrice });
    //        }
    //    });
    //    ExchangeGrid.DataList.forEach(function (x) {
    //        var ItemId = $("#exchange-grid-item-name-" + x.Id).attr("data-id");
    //        var Qty = $("#exchange-grid-qty-" + x.Id).val();
    //        var Price = $("#exchange-grid-price-" + x.Id).html();
    //        ItemId = Page.IsNumber(ItemId) ? parseFloat(ItemId) : 0;
    //        Qty = Page.IsNumber(Qty) ? parseFloat(Qty) : 0;
    //        Price = Page.IsNumber(Price) ? parseFloat(Price) : 0;
    //        ExchangeList.push({ ItemId: ItemId, Qty: Qty, Price: Price });
    //    });
    //    /*if (!Page.IsValid()) {
    //        $("#btnSave, #btnSavePrint").prop("disabled", false);
    //        $.alert.open("Error", Page.ValidationMsg);
    //        return;
    //    }*/
    //    var fdata = new FormData();
    //    var token = $("input[name='__RequestVerificationToken']").val();
    //    fdata.append("__RequestVerificationToken", token);
    //    fdata.append("Data", JSON.stringify({
    //        Date: $("#Date").val(),
    //        StockOutId: Page.StockOutId,
    //        ReturnList: ReturnList,
    //        ExchangeList: ExchangeList
    //    }));
    //    Req.POST.Save(fdata, function (response) {
    //        $.alert.open("Success", "Data Saved successfully!");
    //        $("#SalesReturnNo").html(response.SalesReturnNo);
    //        $("#ExchangeNo").html(response.ExchangeNo);
    //        if (null != onSuccess) onSuccess(response.SalesReturnId);
    //    }, function () {
    //        $("#btnSave, #btnSavePrint").prop("disabled", false);
    //    });
    //},

    Save: function (onSuccess) {
        $("#btnSave, #btnSavePrint").prop("disabled", true);
        var ReturnList = [], ExchangeList = [];

        // Ensure DataList is an array
        var returnData = Array.isArray(ReturnGrid.DataList) ? ReturnGrid.DataList : [ReturnGrid.DataList];
        returnData.forEach(function (x) {
            var ReturnQty = $("#return-grid-return-qty-" + x.Id).val();
            ReturnQty = Page.IsNumber(ReturnQty) ? parseFloat(ReturnQty) : 0;
            if (ReturnQty > 0) {
                //var ReturnPrice = (x.Price * (100 - x.Disc)) / 100;

                // Fallback to IDisc if Disc is 0 or invalid
                var discount = (Page.IsNumber(x.Disc) && parseFloat(x.Disc) !== 0)
                    ? parseFloat(x.Disc)
                    : (Page.IsNumber(x.IDisc) ? parseFloat(x.IDisc) : 0);

                var price = Page.IsNumber(x.Price) ? parseFloat(x.Price) : 0;

                var discountedPrice = (price * (100 - discount)) / 100;

                ReturnList.push({ ItemId: x.Id, Qty: ReturnQty, Price: discountedPrice });
            }
        });

        var exchangeData = Array.isArray(ExchangeGrid.DataList) ? ExchangeGrid.DataList : [ExchangeGrid.DataList];
        exchangeData.forEach(function (x) {
            var ItemId = $("#exchange-grid-item-name-" + x.Id).attr("data-id");
            var Qty = $("#exchange-grid-qty-" + x.Id).val();
            var Price = $("#exchange-grid-price-" + x.Id).html();
            ItemId = Page.IsNumber(ItemId) ? parseFloat(ItemId) : 0;
            Qty = Page.IsNumber(Qty) ? parseFloat(Qty) : 0;
            Price = Page.IsNumber(Price) ? parseFloat(Price) : 0;
            ExchangeList.push({ ItemId: ItemId, Qty: Qty, Price: Price });
        });

        var fdata = new FormData();
        var token = $("input[name='__RequestVerificationToken']").val();
        fdata.append("__RequestVerificationToken", token);
        fdata.append("Data", JSON.stringify({
            Date: $("#Date").val(),
            StockOutId: Page.StockOutId,
            ReturnList: ReturnList,
            ExchangeList: ExchangeList
        }));
        Req.POST.Save(fdata, function (response) {
            $.alert.open("Success", "Data Saved successfully!");
            $("#SalesReturnNo").html(response.SalesReturnNo);
            $("#ExchangeNo").html(response.ExchangeNo);
            if (null != onSuccess) onSuccess(response.SalesReturnId);
        }, function () {
            $("#btnSave, #btnSavePrint").prop("disabled", false);
        });
    },
    SavePrint: function () {
        Page.Save(function (Id) {
            var url = '/InventoryReport/SalesReturnReport?SalesReturnId=' + Id;
            window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
        });
    },
    IsValid: function (List) {
        var Valid = true;
        var Count = 0;
        var Paid_Amount = $("#Paid_Amount").val();
        Paid_Amount = Page.IsNumber(Paid_Amount) ? parseFloat(Paid_Amount) : 0;
        var Subtotal_Discount = $("#Subtotal_Discount").val();
        Subtotal_Discount = Page.IsNumber(Subtotal_Discount) ? parseFloat(Subtotal_Discount) : 0;

        if (0 == Paid_Amount) {
            Page.ValidationMsg = "Paid Amount is required";
            return false;
        }
        for (var i = 0; i < List.length; i++) {
            x = List[i];
            Count++;
            if (0 == x.ItemID) {
                Page.ValidationMsg = "Valid Item is required on Row No: " + x.RowNo;
                Valid = false;
                break;
            }
            if ([null, "", "0"].includes(x.Quantity)) {
                Page.ValidationMsg = "Quantity is required on Row No: " + x.RowNo;
                Valid = false;
                break;
            }
            if (parseFloat(x.Quantity) != parseInt(x.Quantity)) {
                Page.ValidationMsg = "Quantity must be a valid Integer on Row No: " + x.RowNo;
                Valid = false;
                break;
            }
            if (parseInt(x.Quantity) < 0) {
                Page.ValidationMsg = "Quantity must be positive number on Row No: " + x.RowNo;
                Valid = false;
                break;
            }
            if (parseInt(x.Quantity) > parseInt(x.AvailableQty)) {
                Page.ValidationMsg = "Quantity can not exceed Available Quantity on Row No: " + x.RowNo;
                Valid = false;
                break;
            }
            if ([null, "", "0"].includes(x.Sale_Price)) {
                Page.ValidationMsg = "Price is required on Row No: " + x.RowNo;
                Valid = false;
                break;
            }
        }
        if (0 == Count) {
            Page.ValidationMsg = "Atleast one Item is required for Sale";
            return false;
        }
        if (Subtotal_Discount > 0 && List.find(function (x) { return ![null, "", "0"].includes(x.Discount); })) {
            Page.ValidationMsg = "Discount can only be applied for either Individual item or on total";
            return false;
        }
        return Valid;
    }
};

var ReturnGrid = {
    DataList: [],
    Load: function (List) {
        ReturnGrid.DataList = List;
        var DataList = List.map(function (x) {
            var Disc = 0 == x.Disc ? x.IDisc : x.Disc;
            return {
                Id: x.Id,
                Name: x.Name,
                Qty: x.Qty,
                Price: x.Price,
                Disc: Disc,
                Cost: (x.Qty * x.Price * (100 - Disc)) / 100,
                RQty: '<input id="return-grid-return-qty-' + x.Id + '" class="form-control" type="text" value="0" onkeypress="return validDecimalNumber(this,event);" onkeyup="ReturnGrid.OnReturnQtyChange(' + x.Id + ');" style="padding: 0 12px; width: 36px; text-align: right;" />',
                RPrice: '<span id="return-grid-return-price-' + x.Id + '">0.00</span>',
                RCost: '<span id="return-grid-return-cost-' + x.Id + '">0.00</span>'
            };
        });
        $("#return-grid").kendoGrid({
            columns: [
                {
                    field: "Name",
                    title: "Item Description",
                    encoded: false
                },
                {
                    field: "Qty",
                    title: "Sale Qty",
                    headerAttributes: { style: 'width: 60px; text-align: right' },
                    attributes: { style: 'width: 60px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Price",
                    title: "Unit Price",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 70px; text-align: right' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Disc",
                    title: "Discount(%)",
                    headerAttributes: { style: 'width: 70px; text-align: right' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Cost",
                    title: "Sale Amount",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 70px; text-align: right' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "RQty",
                    title: "Return Qty",
                    headerAttributes: { style: 'width: 60px; text-align: right' },
                    attributes: { style: 'width: 60px; text-align: right' },
                    encoded: false
                },
                {
                    field: "RPrice",
                    title: "Return Price",
                    headerAttributes: { style: 'width: 70px; text-align: right' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "RCost",
                    title: "Return Amount",
                    headerAttributes: { style: 'width: 80px; text-align: right' },
                    attributes: { style: 'width: 80px; text-align: right' },
                    encoded: false
                }
            ],
            noRecords: {
                template: "<span style='padding: 10px;display: block;'>No data available</span>"
            },
            dataSource: { data: DataList }
        });
    },
    OnReturnQtyChange: function (Id) {
        var InvoiceNo = $("#InvoiceNo").val();
        // Check if the invoice is fully returned
        $.ajax({
            url: '/SalesReturn/CheckFullReturn',
            type: 'POST',
            data: { InvoiceNo: InvoiceNo }, // Use the correct parameter expected by your server
            success: function (response) {
                if (response.data === 'Full Return') {
                    alert('This invoice has already been fully returned.');
                    autoComplete.value(""); // Clear the input
                } else {
                    var ReturnPrice = 0, Amount = 0;
                    var ReturnQty = $("#return-grid-return-qty-" + Id).val();
                    ReturnQty = Page.IsNumber(ReturnQty) ? parseFloat(ReturnQty) : 0;
                    var x = ReturnGrid.DataList.find(function (y) { return y.Id == Id; });
                    if (x) {
                        var Disc = 0 == x.Disc ? x.IDisc : x.Disc;
                        ReturnPrice = (x.Price * (100 - Disc)) / 100;
                        Amount = ReturnQty * ReturnPrice;
                    }
                    $("#return-grid-return-price-" + Id).html(ReturnPrice.toFixed(2));
                    $("#return-grid-return-cost-" + Id).html(Amount.toFixed(2));
                    CalcPanel.ReCalculate();
                }
            }
        });
    },
    //FullReturn: function () {
    //    ReturnGrid.DataList.forEach(function (x) {
    //        $("#return-grid-return-qty-" + x.Id).val(x.Qty);
    //        ReturnGrid.OnReturnQtyChange(x.Id);
    //    });
    //}

    FullReturn: function () {
        var InvoiceNo = $("#InvoiceNo").val(); // or however you get the current Stock_Out_Id

        $.ajax({
            url: '/SalesReturn/CheckFullReturn', // replace with your actual endpoint
            type: 'POST',
            data: { InvoiceNo: InvoiceNo },
            success: function (response) {
                if (response.data === 'Full Return') {
                    alert('This stock out already has a full return.');
                } else {
                    ReturnGrid.DataList.forEach(function (x) {
                        $("#return-grid-return-qty-" + x.Id).val(x.Qty);
                        ReturnGrid.OnReturnQtyChange(x.Id);
                    });
                }
            },
            error: function (xhr, status, error) {
                console.error("Error checking return status:", error);
                alert("An error occurred while checking return status.");
            }
        });
    }



};

var ExchangeGrid = {
    TempId: 0,
    DataList: [],
    Load: function () {
        var DataList = ExchangeGrid.DataList.map(function (x) {
            return {
                Id: x.Id,
                Name: '<input id="exchange-grid-item-name-' + x.Id + '" class="form-control" type="text" style="margin-top: 4px; padding: 0 2px; box-shadow: none; background: transparent;" />',
                AvlQty: '<span id="exchange-grid-available-qty-' + x.Id + '">0.00</span>',
                Qty: '<input id="exchange-grid-qty-' + x.Id + '" class="form-control" type="text" value="0" onkeypress="return validDecimalNumber(this,event);" onkeyup="ExchangeGrid.OnQtyChange(' + x.Id + ');" style="padding: 0 12px; width: 36px; text-align: right;" />',
                Price: '<span id="exchange-grid-price-' + x.Id + '">0.00</span>',
                Total: '<span id="exchange-grid-total-' + x.Id + '">0.00</span>',
                btns: '<span id="exchange-grid-delete-btn-' + x.Id + '" type="button" class="fa fa-trash" onclick="ExchangeGrid.Delete(' + x.Id + ')" ></span>'
            };
        });
        $("#exchange-grid").kendoGrid({
            toolbar: "<span class='grid-title' style='padding: 0 5px; font-size: 16px;'>Item List " +
                "<span onclick='ExchangeGrid.AddNew()' style='float: right; padding-right: 5px; cursor: pointer;'><i class='fa fa-plus'></i> Add New</span>" +
                "</span>",
            columns: [
                {
                    field: "Name",
                    title: "Item Description",
                    encoded: false
                },
                {
                    field: "AvlQty",
                    title: "Available Qty",
                    headerAttributes: { style: 'width: 70px; text-align: right' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Qty",
                    title: "Qty",
                    headerAttributes: { style: 'width: 60px; text-align: right' },
                    attributes: { style: 'width: 60px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Price",
                    title: "Unit Price",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 80px; text-align: right' },
                    attributes: { style: 'width: 80px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Total",
                    title: "Total",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 80px; text-align: right' },
                    attributes: { style: 'width: 80px; text-align: right' },
                    encoded: false
                },
                {
                    field: "btns",
                    title: "&nbsp;",
                    headerAttributes: { style: 'width: 30px; text-align: center' },
                    attributes: { style: 'width: 30px; text-align: center' },
                    encoded: false
                }
            ],
            noRecords: {
                template: "<span style='padding: 10px;display: block;'>No data available</span>"
            },
            dataSource: { data: DataList }
        });
        ExchangeGrid.DataList.forEach(function (x) {
            var Data_ItemId = null == x.Data_ItemId ? 0 : parseFloat(x.Data_ItemId);
            var Data_Name = null == x.Data_Name ? "" : x.Data_Name;
            var Data_AvlQty = null == x.Data_AvlQty ? 0 : parseFloat(x.Data_AvlQty);
            var Data_Qty = null == x.Data_Qty ? 0 : parseFloat(x.Data_Qty);
            var Data_Price = null == x.Data_Price ? 0 : parseFloat(x.Data_Price);
            $("#exchange-grid-item-name-" + x.Id).attr("data-id", Data_ItemId);
            $("#exchange-grid-item-name-" + x.Id).val(Data_Name);
            $("#exchange-grid-available-qty-" + x.Id).html(Data_AvlQty);
            $("#exchange-grid-qty-" + x.Id).val(Data_Qty);
            $("#exchange-grid-price-" + x.Id).html(Data_Price.toFixed(2));
            $("#exchange-grid-total-" + x.Id).html((Data_Qty * Data_Price).toFixed(2));
            ExchangeGrid.BindRowEvents(x.Id);
        });
    },
    AddNew: function () {
        ExchangeGrid.TempId++;
        ExchangeGrid.CollectRowData();
        ExchangeGrid.DataList.push({ Id: ExchangeGrid.TempId });
        ExchangeGrid.Load();
    },
    CollectRowData: function () {
        ExchangeGrid.DataList.forEach(function (x) {
            x.Data_ItemId = $("#exchange-grid-item-name-" + x.Id).attr("data-id");
            x.Data_Name = $("#exchange-grid-item-name-" + x.Id).val();
            x.Data_AvlQty = $("#exchange-grid-available-qty-" + x.Id).html();
            x.Data_Qty = $("#exchange-grid-qty-" + x.Id).val();
            x.Data_Price = $("#exchange-grid-price-" + x.Id).html();
        });
    },
    BindRowEvents: function (Id) {
        $("#exchange-grid-item-name-" + Id).kendoAutoComplete({
            dataTextField: "Name",
            filter: "contains",
            minLength: 3,
            dataSource: new kendo.data.DataSource({
                type: "aspnetmvc-ajax",
                serverFiltering: true,
                transport: {
                    read: {
                        url: "/Item/AutocompleteItemXStore",
                        dataType: 'json',
                        data: function (options) {
                            return { Term: options.filter.filters[0].value };
                        }
                    },
                },
                schema: { data: "data" }
            }),
            select: function (e) {
                var Item = this.dataItem(e.item.index());
                var UnitPrice = GetUnit(Item.Id);
                $("#exchange-grid-item-name-" + Id).attr("data-id", Item.Id);
                $("#exchange-grid-available-qty-" + Id).html(Item.Qty);
                $("#exchange-grid-price-" + Id).html(UnitPrice.toFixed(2));
            }
        });
    },
    OnQtyChange: function (Id) {
        var Amount = 0;
        var Qty = $("#exchange-grid-qty-" + Id).val();
        var Price = $("#exchange-grid-price-" + Id).html();
        Qty = Page.IsNumber(Qty) ? parseFloat(Qty) : 0;
        Price = Page.IsNumber(Price) ? parseFloat(Price) : 0;
        Amount = Qty * Price;
        $("#exchange-grid-total-" + Id).html(Amount.toFixed(2));
        CalcPanel.ReCalculate();
    },
    Delete: function (Id) {
        ExchangeGrid.CollectRowData();
        var Index = ExchangeGrid.DataList.findIndex(function (x) { return x.Id == Id; });
        if (-1 != Index) {
            ExchangeGrid.DataList.splice(Index, 1);
            ExchangeGrid.Load();
        }
    }
};


var CalcPanel = {
    ReCalculate: function () {
        var SalesReturnTotal = 0, ExchangeTotal = 0, NetAmount = 0, DueAmount = 0, ReturnAmount = 0;

        var PaidAmount = $("#PaidAmount").val();
        PaidAmount = Page.IsNumber(PaidAmount) ? parseFloat(PaidAmount) : 0;

        ReturnGrid.DataList.forEach(function (x) {
            var ReturnQty = $("#return-grid-return-qty-" + x.Id).val();
            ReturnQty = Page.IsNumber(ReturnQty) ? parseFloat(ReturnQty) : 0;

            // Fallback to IDisc if Disc is 0 or invalid
            var discount = (Page.IsNumber(x.Disc) && parseFloat(x.Disc) !== 0)
                ? parseFloat(x.Disc)
                : (Page.IsNumber(x.IDisc) ? parseFloat(x.IDisc) : 0);

            var price = Page.IsNumber(x.Price) ? parseFloat(x.Price) : 0;
            var discountedPrice = (price * (100 - discount)) / 100;

            SalesReturnTotal += ReturnQty * discountedPrice;
        });

        ExchangeGrid.DataList.forEach(function (x) {
            var Qty = $("#exchange-grid-qty-" + x.Id).val();
            var Price = $("#exchange-grid-price-" + x.Id).html();

            Qty = Page.IsNumber(Qty) ? parseFloat(Qty) : 0;
            Price = Page.IsNumber(Price) ? parseFloat(Price) : 0;

            ExchangeTotal += Qty * Price;
        });

        NetAmount = ExchangeTotal - SalesReturnTotal;
        DueAmount = (NetAmount - PaidAmount) < 0 ? 0 : (NetAmount - PaidAmount);
        ReturnAmount = (PaidAmount - NetAmount) < 0 ? 0 : (PaidAmount - NetAmount);

        $("#SalesReturnAmount").val(SalesReturnTotal.toFixed(2));
        $("#ExchangeAmount").val(ExchangeTotal.toFixed(2));
        $("#NetAmount").val(NetAmount.toFixed(2));
        $("#DueAmount").val(DueAmount.toFixed(2));
        $("#ReturnAmount").val(ReturnAmount.toFixed(2));
    }
};




//var CalcPanel = {
//    ReCalculate: function () {
//        var SalesReturnTotal = 0, ExchangeTotal = 0, NetAmount = 0, DueAmount = 0, ReturnAmount = 0;
//        var PaidAmount = $("#PaidAmount").val();
//        PaidAmount = Page.IsNumber(PaidAmount) ? parseFloat(PaidAmount) : 0;
//        ReturnGrid.DataList.forEach(function (x) {
//            var ReturnQty = $("#return-grid-return-qty-" + x.Id).val();
//            ReturnQty = Page.IsNumber(ReturnQty) ? parseFloat(ReturnQty) : 0;
//            SalesReturnTotal += (ReturnQty * x.Price * (100 - x.Disc)) / 100;
//        });
//        ExchangeGrid.DataList.forEach(function (x) {
//            var Qty = $("#exchange-grid-qty-" + x.Id).val();
//            var Price = $("#exchange-grid-price-" + x.Id).html();
//            Qty = Page.IsNumber(Qty) ? parseFloat(Qty) : 0;
//            Price = Page.IsNumber(Price) ? parseFloat(Price) : 0;
//            ExchangeTotal += Qty * Price;
//        });
//        NetAmount = ExchangeTotal - SalesReturnTotal;
//        DueAmount = (NetAmount - PaidAmount) < 0 ? 0 : (NetAmount - PaidAmount);
//        ReturnAmount = (PaidAmount - NetAmount) < 0 ? 0 : (PaidAmount - NetAmount);
//        $("#SalesReturnAmount").val(SalesReturnTotal.toFixed(2));
//        $("#ExchangeAmount").val(ExchangeTotal.toFixed(2));
//        $("#NetAmount").val(NetAmount.toFixed(2));
//        $("#DueAmount").val(DueAmount.toFixed(2));
//        $("#ReturnAmount").val(ReturnAmount.toFixed(2));
//    }
//};

function validDecimalNumber(t, event) {

    if ((event.keyCode < 48 || event.keyCode > 57) && event.keyCode != 46 && event.keyCode != 8) {
        event.preventDefault();
    }
}

function GetUnit(itemid) {
    return GenerateAjaxRequist('/Item/UnitPrice', { itemID: itemid }, "GET");
}

var Req = {
    POST: {
        GetStockOutDetailList: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Stock/GetStockOutDetailList',
                type: 'Post',
                data: Data,
                async: true,
                contentType: 'application/json',
                success: function (response) {
                    response = JSON.parse(response);

                    if (!response.success) {
                        $.alert.open("Error", response.message);
                        if (null != err_callback) { err_callback(); }
                        return;
                    }
                    if (null != callback) { callback(response.data); }
                },
                error: function (data, textStatus, jqXHR) {
                    $.alert.open("Error", data + ": " + textStatus + ": " + jqXHR, 'Error!!!');
                    if (null != err_callback) { err_callback(); }
                }
            });
        },
        Save: function (Data, callback, err_callback) {
            $.ajax({
                url: '/SalesReturn/Save',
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
        }
    }
};

$(document).ready(function () {
    Page.Load();
});