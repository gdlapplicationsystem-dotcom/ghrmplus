var Page = {
    Load: function () {
        this.BindEvents();

    },
    IsNumber: function (Value) {
        return ![null, ""].includes(Value) && !isNaN(Value);
    },
    BindEvents: function () {
        $("#txtReceiveDate").datepicker({ dateFormat: "dd-M-yy", showAnim: "scale" });
        $("#txtReceiveReferenceDate").datepicker({ dateFormat: "dd-M-yy", showAnim: "scale" });
       
    },
    Clear: function () {
        $("#lblReceiveNumber").val('');
        $("#txtReceiveDate").val('');
        $("#txtReceiveReferenceNumber").val('');
        $("#txtReceiveReferenceDate").val('');
        TableGrid.Clear();
    },
    Save: function () {
        $("#btnSave").prop("disabled", true); // Disabling the save button to prevent multiple icks

        var id = $("#id").val();
        var Invoice_Number = $("#Invoice_Number").val();
        var Paid_Amount = $("#Paid_Amount").val();
        var Payable_Amount = $("#Payable_Amount").val();
        var Dues_Amount = $("#Dues_Amount").val();
        var Return_Amount = $("#Return_Amount").val();
        var Less_Amount = $("#Less_Amount").val();
        var Adjustment_Amount = $("#Adjustment_Amount").val();
        var Balance = $("#Balance").val();
        var Subtotal_Discount = $("#Subtotal_Discount").val();
        var Sub_Total = $("#Sub_Total").val();

        var invoice = new Object();
        invoice.id = id;
        invoice.Invoice_Number = Invoice_Number;
        invoice.Payable_Amount = Payable_Amount;
        invoice.Paid_Amount = Paid_Amount;
        invoice.Dues_Amount = Dues_Amount;
        invoice.Return_Amount = Return_Amount;
        invoice.Less_Amount = Less_Amount;
        invoice.Adjustment_Amount = Adjustment_Amount;
        invoice.Balance = Balance;
        invoice.Subtotal_Discount = Subtotal_Discount;
        invoice.Sub_Total = Sub_Total;

        var invoice = JSON.stringify(invoice);

        // Pushing the JSON object into the array
       // jsonObj.push(item);
        console.log(invoice);
        // Validating the page using a function named IsValid (not defined here)
     

        // Sending the data to a server-side script using AJAX
        var data = GenerateAjaxRequist('/Stock/UpdateGetStoreOutInvoiceReport_Admin', invoice , "POST");

        // Checking the result returned by the server
        if (data.message == "") {
            $.alert.open("Success", "Data Saved Successfully !"); // Showing a success message
            Page.Clear(); // Clearing the page (not defined here)
            $("#btnSave").prop("disabled", false); // Enabling the save button again
        }
        else {
            $.alert.open("Error", data.message); // Showing an error message
            $("#btnSave").prop("disabled", false); // Enabling the save button again
        }
    },

    IsValid: function (List) {
        var Valid = true;
   
        return Valid;
    },
    AddReceiveReference: function () {
        var rrData = GenerateAjaxRequist('/Stock/GetAllReceiveReference', null, "Get");
        var _optionFirstText = '<option value="">Please Select</option>';
        $("#ddlReceiveReference").html('');
        if (rrData.Records.length > 0) {
            $.each(rrData.Records, function (i, v) {
                _optionFirstText = '<option value="' + v.Value + '">' + v.Text + '</option>';
            });
            $("#ddlReceiveReference").html(_optionFirstText);

        } else {
            $("#ddlReceiveReference").html('');
        }
    },
    CalculateTotal: function () {
        var Total = 0;
        $("#tbody tr").each(function () {
            var Qty = $(this).find(".stockin-qty").val();
            var Price = $(this).find(".stockin-regular-price").val();
            Qty = Page.IsNumber(Qty) ? parseFloat(Qty) : parseFloat(0);
            Price = Page.IsNumber(Price) ? parseFloat(Price) : parseFloat(0);
            Total += Qty * Price;
        });
        $("#PurchaseTotal").html(Total.toFixed(2));
    }
};

var TableGrid = {
    MaxSerialNo: 0,
    AddRow: function (Data) {
        TableGrid.MaxSerialNo++;
        $("#tbody").append("" +
            "<tr>" +
                "<td style='width: 20px;' class='stockin-row-no'>" + (TableGrid.MaxSerialNo) + "</td>" +
                "<td style='width: 40%;'><input type='text' class='stockin-item form-control input-sm' autocomplete='off' value='" + (null == Data ? "" : Data.ItemName) + "' data-item-id='" + (null == Data ? "0" : Data.ItemId) + "' style='width: 100%;' " + (null == Data ? "" : "disabled") + "/></td > " +
                "<td style='width: 80px;'><input type='number' class='stockin-qty form-control input-sm' onkeypress='return validDecimalNumber(this,event);' onkeyup='Page.CalculateTotal()' value='" + (null == Data ? "0" : Data.Qty) + "' " + (null == Data ? "" : "disabled") + "/></td>" +
                "<td><input type='number' class='stockin-regular-price form-control input-sm' onkeypress='return validDecimalNumber(this,event);' onkeyup='Page.CalculateTotal()' value='" + (null == Data ? "0" : Data.RegularPrice) + "'/></td>" +
                "<td><input type='number' class='stockin-sale-price form-control input-sm' onkeypress='return validDecimalNumber(this,event);' value='" + (null == Data ? "0" : Data.SalePrice) + "'/></td>" +
                "<td><input type='text' class='stockin-mfg-date form-control input-sm' value='" + (null == Data ? "" : Data.MfgDate) + "'/></td>" +
                "<td><input type='text' class='stockin-exp-date form-control input-sm' value='" + (null == Data ? "" : Data.ExpiredDate) + "'/></td>" +
                "<td style='width: 20px;'><a href='javascript:;' id='btnDelete' onclick='TableGrid.DeleteRow(this,event)'><i class='fa fa-trash-o fa-2x'></i></a></td>" +
            "</tr>");
        var Row = $("#tblGrid tbody tr:last-child");
        TableGrid.RowBindEvents(Row);
    },
   
    RowBindEvents: function (Row) {
        Row.find(".stockin-mfg-date").datepicker({ dateFormat: "dd-M-yy", showAnim: "scale", changeMonth: true, changeYear: true });
        Row.find(".stockin-exp-date").datepicker({ dateFormat: "dd-M-yy", showAnim: "scale", changeMonth: true, changeYear: true });

        Row.find(".stockin-item").kendoAutoComplete({
            template: '<span class="stockin-auto-code">#= Code #</span> #= Name #',
            dataTextField: "Name",
            minLength: 3,
            dataSource: ItemList,
            delay: 500,
            filtering: function (e) {
                var filter = e.filter;
                if (!filter.value) {
                    e.preventDefault();
                }
                var DataList = ItemList.filter(function (x) {
                    return x.Name.toLowerCase().startsWith(filter.value) || x.Code.toLowerCase().startsWith(filter.value);
                });
                var IdList = DataList.map(function (x) { return x.Id; });
                DataList = DataList.concat(ItemList.filter(function (x) {
                    return !IdList.includes(x.Id) && (x.Name.toLowerCase().includes(filter.value) || x.Code.toLowerCase().includes(filter.value));
                }));
                filter.value = "";
                e.sender.dataSource._data = DataList.length == 0 ? [{ Code: "", Name: "No Items found" }] : DataList.slice(0, 20);
            },
            select: function (e) {
                var Item = this.dataItem(e.item.index());
                Row.find(".stockin-item").attr("data-item-id", Item.Id);
            }
        });
    },
    Clear: function () {
        $("#tblGrid tbody").html("");
        TableGrid.MaxSerialNo = 0;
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
        Update: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Stock/UpdateGetStoreOutInvoiceReport_Admin',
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