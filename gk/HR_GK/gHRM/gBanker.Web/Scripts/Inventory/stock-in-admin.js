var Page = {
    Load: function () {
        this.BindEvents();

        if (StockInId > 0) {
            SIDetailList.forEach(function (x) {
                TableGrid.AddRow(x);
            });
        } else {
            TableGrid.AddRow();
        }
        this.AddReceiveReference();
    },
    IsNumber: function (Value) {
        return ![null, ""].includes(Value) && !isNaN(Value);
    },
    BindEvents: function () {
        $("#txtReceiveDate").datepicker({ dateFormat: "dd-M-yy", showAnim: "scale" });
        $("#txtReceiveReferenceDate").datepicker({ dateFormat: "dd-M-yy", showAnim: "scale" });
        $("#btnAddRow").click(function (e) {
            e.preventDefault();
            if (StockInId > 0) {
                $.alert.open("Error", "Adding new row is not allowed in Edit Mode");
                return;
            }
            TableGrid.AddRow();
        });
    },
    Clear: function () {
        $("#lblReceiveNumber").val('');
        $("#txtReceiveDate").val('');
        $("#txtReceiveReferenceNumber").val('');
        $("#txtReceiveReferenceDate").val('');
        TableGrid.Clear();
    },
    Save: function () {
        $("#btnSave").prop("disabled", true);
        jsonObj = [];
        $("#ifrReport").attr('src', '');
        $("#tbody tr").each(function () {
            item = {}
            item["Id"] = 0;
            var ItemName = $(this).find("input[type='text'].stockin-item").val();
            var ItemId = [null, ""].includes(ItemName) ? 0 : $(this).find("input[type='text'].stockin-item").attr("data-item-id");
            ItemId = Page.IsNumber(ItemId) ? parseInt(ItemId) : 0;
            item["ItemID"] = ItemId;
            item["Stock_Quantity"] = $(this).find(".stockin-stockqty").val();
            item["Out_Quantity"] = $(this).find(".stockin-outqty").val();
            item["Current_Quantity"] = $(this).find(".stockin-currentqty").val();
            item["Transfer_Quantity"] = $(this).find(".stockin-transferqty").val();
            item["Expired_Date"] = $(this).find(".stockin-exp-date").val();

            item["Receive_Number"] = $("#lblReceiveNumber").val();
            item["Receive_Date"] = $("#txtReceiveDate").val();
            item["Receive_Reference"] = $("#ddlReceiveReference").val();
            item["Receive_Reference_Number"] = $("#txtReceiveReferenceNumber").val();
            item["Receive_Reference_Date"] = $("#txtReceiveReferenceDate").val();

            item["RowNo"] = $(this).find(".stockin-row-no").html();
            item["IsActive"] = true;
            jsonObj.push(item);
        });
        if (!Page.IsValid(jsonObj)) {
            $("#btnSave").prop("disabled", false);
            return;s
        }
        if (StockInId > 0) {
            var Data = {
                Id: StockInId,
                SIDetail: jsonObj.map(function (x) {
                    return {
                        ItemId: x.ItemID,
                        Stock_Quantity: x.Stock_Quantity,
                        Out_Quantity: x.Out_Quantity,
                        Current_Quantity: x.Current_Quantity,
                        Transfer_Quantity: x.Transfer_Quantity,
                        ExpiredDate: x.Expired_Date,                        
                    };
                }),
                OfficeId: $('#ddlOffice').val()
            };
            Req.POST.Update(JSON.stringify(Data), function () {
                $.alert.open("Success", "Data Saved successfully!");
            }, function () {
                $("#btnSave").prop("disabled", false);
            });
            return;
        }
        var data = GenerateAjaxRequist('/Stock/SaveStockInInfo_Admin', JSON.stringify({ obj: jsonObj }), "POST");
        if (data.result == 1) {
            $.alert.open("Success", data.message);
            Page.Clear();
            $("#btnSave").prop("disabled", false);
        }
        else {
            $.alert.open("Error", data.message);
            $("#btnSave").prop("disabled", false);
        }
    },
    IsValid: function (List) {
        var Valid = true;

        if (0 == StockInId) {
            if ([null, ""].includes($("#lblReceiveNumber").val())) {
                $.alert.open("Error", "Receive Number is Required");
                return false;
            }
            if ([null, ""].includes($("#txtReceiveDate").val())) {
                $.alert.open("Error", "Receive Date is Required");
                return false;
            }
            if ([null, ""].includes($("#ddlReceiveReference").val())) {
                $.alert.open("Error", "Receive Reference is Required");
                return false;
            }
        }
        var Count = 0;
        for (var i = 0; i < List.length; i++) {
            x = List[i];

            if (0 == x.ItemID && [null, "", "0"].includes(x.Stock_Quantity)
                && [null, "", "0"].includes(x.Regular_Price) && [null, "", "0"].includes(x.Sale_Price)
                && [null, ""].includes(x.Manufacturing_Date) && [null, ""].includes(x.Expired_Date)) {
                continue;
            }
            Count++;
            if (0 == x.ItemID) {
                $.alert.open("Error", "Valid Item is required on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if ([null, "", "0"].includes(x.Stock_Quantity)) {
                $.alert.open("Error", "Stock Quantity is required on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if (parseFloat(x.Stock_Quantity) != parseInt(x.Stock_Quantity)) {
                $.alert.open("Error", "Stock Quantity must be a valid Integer on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if (parseInt(x.Stock_Quantity) < 0) {
                $.alert.open("Error", "Stock Quantity must be positive number on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if ([null, "", "0"].includes(x.Regular_Price)) {
                $.alert.open("Error", "Regular Price is required on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if (parseInt(x.Transfer_Quantity) > parseInt(x.Current_Quantity) ) {
                $.alert.open("Error", "Transfer quantity can not be grater than current quantity  on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if ([null, "", "0"].includes(x.Sale_Price)) {
                $.alert.open("Error", "Sale Price is required on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if (parseInt(x.Sale_Price) < 0) {
                $.alert.open("Error", "Sale Price must be positive number on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
            if ([null, ""].includes(x.Expired_Date)) {
                $.alert.open("Error", "Exp.Date is required on Row No: " + x.RowNo);
                Valid = false;
                break;
            }
        }
        if (0 == Count) {
            $.alert.open("Error", "Atleast one Item is required to Stock In");
            return false;
        }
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
                "<td style='width: 80px;'><input type='number' class='stockin-stockqty form-control input-sm' onkeypress='return validDecimalNumber(this,event);' onkeyup='Page.CalculateTotal()' value='" + (null == Data ? "0" : Data.Qty) + "' " + (null == Data ? "" : "disabled") + "/></td>" +

            "<td style='width: 80px;'><input type='number' class='stockin-outqty form-control input-sm' onkeypress='return validDecimalNumber(this,event);' onkeyup='Page.CalculateTotal()' value='" + (null == Data ? "0" : Data.OutQty) + "' " + (null == Data ? "" : "disabled") + "/></td>" +
            "<td style='width: 80px;'><input type='number' class='stockin-currentqty form-control input-sm' onkeypress='return validDecimalNumber(this,event);' onkeyup='Page.CalculateTotal()' value='" + (null == Data ? "0" : Data.CurrentQty) + "' " + (null == Data ? "" : "disabled") + "/></td>" +
            "<td style='width: 80px;'><input type='number' class='stockin-transferqty form-control input-sm' onkeypress='return validDecimalNumber(this,event);' onkeyup='Page.CalculateTotal()' value='" + (null == Data ? "0" : "0") + "' " + (null == Data ? "" : "") + "/></td>" +



                "<td><input type='text' class='stockin-exp-date form-control input-sm' value='" + (null == Data ? "" : Data.ExpiredDate) + "'/></td>"
            // +  "<td style='width: 20px;'><a href='javascript:;' id='btnDelete' onclick='TableGrid.DeleteRow(this,event)'><i class='fa fa-trash-o fa-2x'></i></a></td>"
            +   "</tr>");
        var Row = $("#tblGrid tbody tr:last-child");
        TableGrid.RowBindEvents(Row);
    },
    DeleteRow: function (t, e) {
        e.preventDefault();
        if (StockInId > 0) {
            $.alert.open("Error", "Deleting row is not allowed in Edit Mode");
            return;
        }
        if ($("#tblGrid tbody tr").length == 1) {
            $.alert.open("Error", "Atleast one Item is required to Stock In");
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
                url: '/Stock/Transfer_StockInInfo_Admin',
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