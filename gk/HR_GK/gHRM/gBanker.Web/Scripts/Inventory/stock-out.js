var Page = {
    TempId: 0,
    CusEmail: "",
    CusCardNumber: "",
    CusAge: 0,
    CusGender: "",
    ValidationMsg: "",
    IsPatient: true,
    IsCardHolder: false,
    LotList: {},
    PriceInfoList: {},
    pid_get_api_id:0,
    GetNextTempId: function () {
        Page.TempId++;
        return Page.TempId;
    },
    IsNumber: function (Value) {
        return ![null, ""].includes(Value) && !isNaN(Value);
    },
    Clear: function () {
        sl = 0;
        $("#tblGrid tbody,#tbody").html('');
        $("#Invoice_Number,#CustomerName,#PIdSearch,#CName,#Contact_Number,#Contact_Address").val("");
        $("#Sub_Total, #Subtotal_Discount, #Payable_Amount, #Paid_Amount, #Dues_Amount, #Return_Amount").val(0);
        $("#Store_Out_Date").datepicker('setDate', new Date());
        $(".pid-search-container").prop("disabled", false);
        $("#btnSale, #btnSaleAndPrint").prop("disabled", false);
        Page.AddRow();
    },
    AddRow: function () {
        var TempId = Page.GetNextTempId();

        //if ($("#PaymentAmount").val() > 0) {
        sl += 1;
        $("#tbody").append("<tr data-id='" + TempId + "'><td class='grid-serial-no'>" + (sl) + "</td>" +
            "<td><input type='hidden' name='ItemID' value='0'><input data-id='" + TempId + "' type='text' class='form-control input-sm' autocomplete='off' name='ItemName' value='' placeholder='Search Medicine Name' style='width: 300px;'/></td > " +
            "<td style='display: none;'><input type='text' class='form-control input-sm' autocomplete='off' name='Discription' value=''/></td>" +
            "<td><input type='text' class='form-control input-sm' onkeypress='return validDecimalNumber(this,event);' name='AvailableQty' value='0' readonly='readonly' style='width: 60px;'/></td>" +
            "<td><input type='number' class='form-control input-sm' onkeypress='return validDecimalNumber(this,event);' name='Quantity' value='0' min='0' style='min-width: 50px;'/></td>" +
            "<td><input type='number' class='form-control input-sm' onkeypress='return validDecimalNumber(this,event);' name='Discount' value='0'/></td>" +
            "<td style='width: 120px'>" +
            "<input type='text' class='form-control input-sm' onkeypress='return validDecimalNumber(this,event);' name='Total' value='0' readonly='readonly' style='display: inline-block; width: 70px;'/>" +
            "<button type='button' class='btn btn-info' style='display: inline-block; margin-top: -3px; padding: 2px 10px;' onclick='Page.LotSaleInfo(" + TempId + ")'><i class='fa fa-info fa-2x'></i></button>" +
            "</td>" +
            "<td><a href='javascript:;' id='btnDelete' onclick='DeleteRow(this,event)'><i class='fa fa-trash-o fa-2x'></i></a></td></tr>");
        AutoComplete(TempId);
        $("input[type='number']").bind("change keyup input", function () {
            Calculation()
        });
        // }
    },
    SearchByPId: function (PIdSearch) {
        if (null == PIdSearch && [null, ""].includes($("#PIdSearch").val())) {
            $.alert.open("Error", "Please enter a PID to Search");
            return;
        }
        if (null == PIdSearch) PIdSearch = $("#PIdSearch").val();
        $(".pid-search-container").prop("disabled", true);
        $("#CName").val("");
        $("#Contact_Number").val("");
        $("#Contact_Address").val("");
        var fdata = new FormData();
        var token = $("input[name='__RequestVerificationToken']").val();
        fdata.append("__RequestVerificationToken", token);
        fdata.append("Data", PIdSearch);
        Req.POST.SearchByPId(fdata, function (data) {
            var fullName = "", mobileNumber = "", email = "", streetAddress = "", village = {}, villageName = "", registration = {}, gender = "", age = 0, cardNumber = "", pid_from_api = 0;
            Page.IsCardHolder = false;

            if (data.hasOwnProperty("patient")) {
                var patient = data["patient"];
                if (patient.hasOwnProperty("fullName")) fullName = patient["fullName"];
                if (patient.hasOwnProperty("mobileNumber")) mobileNumber = patient["mobileNumber"];
                if (patient.hasOwnProperty("email")) email = patient["email"];
                if (patient.hasOwnProperty("streetAddress")) streetAddress = patient["streetAddress"];
                if (patient.hasOwnProperty("gender")) gender = patient["gender"];
                if (patient.hasOwnProperty("age")) age = patient["age"];
                if (patient.hasOwnProperty("village")) village = patient["village"];
                if (patient.hasOwnProperty("pid")) pid_from_api = patient["pid"];
                if (null != village && village.hasOwnProperty("villageName")) villageName = village["villageName"];
                if (patient.hasOwnProperty("registration")) registration = patient["registration"];
                if (null != registration && registration.hasOwnProperty("active")) Page.IsCardHolder = registration["active"];
                if (null == Page.IsCardHolder) Page.IsCardHolder = false;
                if (Page.IsCardHolder && registration.hasOwnProperty("cardNumber")) cardNumber = registration["cardNumber"];
                fullName = null == fullName ? "" : fullName;
                mobileNumber = null == mobileNumber ? "" : mobileNumber;
                email = null == email ? "" : email;
                cardNumber = null == cardNumber ? "" : cardNumber;
                age = [null, ""].includes(age) ? 0 : age;
                gender = null == gender ? "" : gender;
                streetAddress = null == streetAddress ? "" : streetAddress;
                villageName = null == villageName ? "" : villageName;
                pid_from_api = null == pid_from_api ? "" : pid_from_api;
            }
            Page.CusEmail = email;
            Page.CusCardNumber = cardNumber;
            Page.CusAge = age;
            Page.CusGender = gender;
            var Address = streetAddress + ("" == villageName ? "" : ", " + villageName);
            Page.pid_get_api_id = pid_from_api;
            $("#CName").val(fullName);
            $("#Contact_Number").val(mobileNumber);
            $("#Contact_Address").val(Address);
            $("#dvCustomer").show();
            $("#Subtotal_Discount").val(Page.IsCardHolder ? 10 : 0);
            $(".pid-search-container").prop("disabled", false);
            $('#pid_from_api').val(pid_from_api);
        }, function () {
            $(".pid-search-container").prop("disabled", false);
        });
    },
    GetCustomerModel: function () {
        var CustomerId = $("#Customer_Id").val();
        var PID = $("#PIdSearch").val();
        var Name = $("#CName").val();
        var MobileNo = $("#Contact_Number").val();
        var Address = $("#Contact_Address").val();
        var Email = Page.CusEmail;
        var CardNumber = Page.CusCardNumber;
        var Age = Page.CusAge;
        var Gender = Page.CusGender;
        var pid_from_api = Page.pid_get_api_id;

        CustomerId = Page.IsNumber(CustomerId) ? parseInt(CustomerId) : 0;
        PID = null == pid_from_api ? "" : pid_from_api;
        Name = null == Name ? "" : Name;
        MobileNo = null == MobileNo ? "" : MobileNo;
        Address = null == Address ? "" : Address;
        return {
            IsPatient: Page.IsPatient,
            CustomerId: CustomerId,
            PID: PID,
            Name: Name,
            MobileNo: MobileNo,
            Address: Address,
            Email: Email,
            CardNumber: CardNumber,
            Age: Age,
            Gender: Gender
        };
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
    },
    LotSaleInfo: function (Id) {
        if (null == Page.PriceInfoList[Id]) return;
        Page.LoadLotSaleGrid(Id);
        var Row = $("#tblGrid tbody tr[data-id=" + Id + "]");
        var ItemName = Row.find("[name='ItemName']").val();
        $("#LotSaleModalTitle").html(ItemName);
        var discount = Row.find("input[name='Discount']").val();
        discount = discount ? parseFloat(discount) : 0;
        var total = Page.PriceInfoList[Id].reduce(function (t, x) {
            return t + ((x.Qty * x.Price) - x.DiscAmount);
        }, 0);
        $("#LotSaleModalTotal").html(total.toFixed(2));
        $('#LotSaleModal').modal('show');
    },
    LoadLotSaleGrid: function (Id) {
        $("#LotSaleGrid").kendoGrid({
            columns: [
                {
                    field: "RNo",
                    title: "Receive No",
                    headerAttributes: { style: "white-space: normal; vertical-align: top" },
                    encoded: false
                },
                {
                    field: "Date",
                    title: "Receive Date",
                    headerAttributes: { style: 'width: 70px; text-align: right; white-space: normal; vertical-align: top' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Qty",
                    title: "Quantity",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 70px; text-align: right; white-space: normal; vertical-align: top' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "Price",
                    title: "Unit Price",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 70px; text-align: right; white-space: normal; vertical-align: top' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "DiscPer",
                    title: "Discount %",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 70px; text-align: right; white-space: normal; vertical-align: top' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    field: "DiscAmount",
                    title: "Discount Amount",
                    format: "{0:0.00}",
                    headerAttributes: { style: 'width: 70px; text-align: right; white-space: normal; vertical-align: top' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                },
                {
                    title: "Total",
                    template: function (x) { return ((x.Qty * x.Price) - x.DiscAmount).toFixed(2); },
                    headerAttributes: { style: 'width: 70px; text-align: right; white-space: normal; vertical-align: top' },
                    attributes: { style: 'width: 70px; text-align: right' },
                    encoded: false
                }
            ],
            noRecords: {
                template: "<span style='padding: 10px;display: block;'>No data available</span>"
            },
            dataSource: { data: Page.PriceInfoList[Id] }
        });
    }
};

var sl = 0;
function DeleteRow(t, e) {
    e.preventDefault();
    t.parentElement.parentElement.remove()
    sl = 0;
    $("#tblGrid tbody tr").each(function () {
        sl += 1;
        $(this).find('.grid-serial-no').html(sl);
    });

}
function validDecimalNumber(t, event) {

    if ((event.keyCode < 48 || event.keyCode > 57) && event.keyCode != 46 && event.keyCode != 8) {
        event.preventDefault();
    }
}

function Calculation() {
    var subtotal = 0;
    $("#tblGrid tbody tr").each(function () {
        var RowId = parseInt($(this).attr("data-id"));
        var ItemId = $(this).find("input[name='ItemID']").val();
        ItemId = ItemId ? ItemId : 0;
        var qty = $(this).find("input[name='Quantity']").val();
        qty = qty ? parseFloat(qty): 0;
        var discount = $(this).find("input[name='Discount']").val();
        discount = discount ? parseFloat(discount) : 0;
        var PriceInfoList = [];

        if (null != Page.LotList[ItemId]) {
            var LotList = Page.LotList[ItemId];
            LotList.every(function (x) {
                var IsBreak = false;
                var PriceInfo = { Qty: 0 };
                if (0 == qty) return false;
                PriceInfo.SIId = x.SIId;
                PriceInfo.RNo = x.RNo;
                PriceInfo.Date = x.Date;
                PriceInfo.Price = x.Price;
                PriceInfo.DiscPer = discount;

                if (x.Qty >= qty) {
                    PriceInfo.Qty = qty;
                    IsBreak = true;
                }
                else if (x.Qty < qty) {
                    qty -= x.Qty;
                    PriceInfo.Qty = x.Qty;
                }
                PriceInfo.DiscAmount = parseFloat(((PriceInfo.Qty * PriceInfo.Price * discount) / 100).toFixed(2));
                if (0 != PriceInfo.Qty) PriceInfoList.push(PriceInfo);
                return !IsBreak;
            });
        }
        var total = PriceInfoList.reduce(function (t, x) {
            return t + ((x.Qty * x.Price) - x.DiscAmount);
        }, 0);
        total = parseFloat(total.toFixed(2));
        $(this).find("input[name='Total']").val(total);
        Page.PriceInfoList[RowId] = PriceInfoList;
        subtotal += total;
    });

    $("#Sub_Total").val(subtotal);
    var disc = parseFloat($("#Subtotal_Discount").val() ? $("#Subtotal_Discount").val() : 0);
    var less = 0;//parseFloat($("#Less_Amount").val() ? $("#Less_Amount").val() : 0);
    var adj = 0;//parseFloat($("#Adjustment_Amount").val() ? $("#Adjustment_Amount").val() : 0);
    var paid = parseFloat($("#Paid_Amount").val() ? $("#Paid_Amount").val() : 0);
    subtotal -= ((subtotal * disc) / 100);
    subtotal = Math.round(subtotal);
    var returnAmount = paid - subtotal;
    var due = subtotal - paid;
    returnAmount = returnAmount < 0 ? 0 : returnAmount;
    due = due < 0 ? 0 : due;
    $("#Payable_Amount").val(subtotal);
    $("#Return_Amount").val(returnAmount);
    $("#Dues_Amount").val(due);
}

function AutoComplete(TempId) {
    $("[name='ItemName'][data-id='" + TempId + "']").kendoAutoComplete({
        template: '<span class="stockout-auto-code">#= Code #</span> #= Name #',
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
            var TempId = this.element.attr("data-id");
            Req.GET.GetStockQuantity("?ItemId=" + Item.Id, function (StockQuantity, PurchaseList) {
                Page.LotList[Item.Id] = PurchaseList;
                var Row = $("#tbody tr[data-id='" + TempId + "']");
                Row.find("[name='ItemID']").val(Item.Id);
                Row.find("input[name='AvailableQty']").val(StockQuantity);
                Row.find("input[name='Quantity']").attr("max", StockQuantity);
            });
        }
    });
    /*$("[name='ItemName'][data-id='" + TempId + "']").kendoAutoComplete({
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
            var TempId = this.element.attr("data-id");
            var UnitPrice = GetUnit(Item.Id);
            var Row = $("#tbody tr[data-id='" + TempId + "']");
            Row.find("[name='ItemID']").val(Item.Id);
            Row.find("[name='Sale_Price']").val(UnitPrice);
            Row.find("input[name='AvailableQty']").val(Item.Qty);
            Row.find("input[name='Quantity']").attr("max", Item.Qty);
        }
    });*/
}

function GetUnit(itemid) {
    return GenerateAjaxRequist('/Item/UnitPrice', { itemID: itemid }, "GET");
}

function hasDuplicates(array) {
    return (new Set(array)).size !== array.length;
}

var Req = {
    GET: {
        GetStockQuantity: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Stock/GetStockQuantity2' + Data,
                type: 'Get',
                dataType: "text",
                async: true,
                contentType: false,
                processData: false,
                success: function (response) {
                    response = JSON.parse(response);

                    if (!response.success) {
                        $.alert.open("Error", response.message);
                        if (null != err_callback) { err_callback(); }
                        return;
                    }
                    if (null != callback) { callback(response.stockQty, response.purchaseList); }
                },
                error: function (data, textStatus, jqXHR) {
                    $.alert.open("Error", data + ": " + textStatus + ": " + jqXHR, 'Error!!!');
                    if (null != err_callback) { err_callback(); }
                }
            });
        },
        GetCustomerInfoById: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Customer/GetCustomerInfoById' + Data,
                type: 'Get',
                dataType: "text",
                async: true,
                contentType: false,
                processData: false,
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
        }
    },
    POST: {
        SearchByPId: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Stock/GetDetailByPId',
                type: 'Post',
                data: Data,
                dataType: "text",
                async: true,
                contentType: false,
                processData: false,
                success: function (response) {
                    response = JSON.parse(response);

                    if ("200" != response["status"]) {
                        $.alert.open("Error", response["message"]);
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
    $("#CSearchOption").hide();
    $("#Store_Out_Date").datepicker(
        {
            dateFormat: "dd-M-yy",
            showAnim: "scale",
        });
    $("#Store_Out_Date").datepicker('setDate', new Date());
    Page.AddRow();
    $("#btnAddRow").click(function (e) {
        e.preventDefault();
        Page.AddRow();
    });
    $("#Subtotal_Discount,#Adjustment_Amount,#Paid_Amount").bind("change keyup input", function () {
        Calculation();
    });

    $("#btnClear").click(function () {
        Page.Clear();
    });
    $("#btnSale,#btnSaleAndPrint").click(function (e) {
        e.preventDefault();
        $("#btnSale, #btnSaleAndPrint").prop("disabled", true);
        var isprint = false;
        if ($(this).prop("id") == "btnSaleAndPrint") isprint = true;
        var failed = "", success = "";
        if (!$("#Store_Out_Date").val()) failed = "Date is Required"
        if (failed) {
            $("#btnSale, #btnSaleAndPrint").prop("disabled", false);
            $("#dvMessage").removeClass().addClass("failed").text(failed).show();
            $("#dvMessage").delay(1000).fadeOut(1);
        }
        else {
            var master = {
                Store_Out_Date: $("#Store_Out_Date").val(),
                Invoice_Number: $("#Invoice_Number").val(),
                Customer_Id: 0,
                Sub_Total: $("#Sub_Total").val(),
                Less_Amount: 0,// $("#Less_Amount").val(),
                Subtotal_Discount: $("#Subtotal_Discount").val(),
                Payable_Amount: $("#Payable_Amount").val(),
                Adjustment_Amount: 0,//$("#Adjustment_Amount").val(),
                Paid_Amount: $("#Paid_Amount").val(),
                Dues_Amount: $("#Dues_Amount").val(),
                Return_Amount: $("#Return_Amount").val()
            };
            var mCustomer = Page.GetCustomerModel();
            var details = new Array();
            $("#tblGrid tbody tr").each(function () {
                var RowId = $(this).attr("data-id");
                var ItemName = $(this).find("input[name='ItemName']").val();
                var ItemId = [null, ""].includes(ItemName) ? 0 : $(this).find("input[name='ItemID']").val();
                ItemId = Page.IsNumber(ItemId) ? parseInt(ItemId) : 0;
                var detailRow = {
                    RowNo: $(this).find(".grid-serial-no").html(),
                    ItemID: ItemId,
                    Discription: $(this).find("input[name='Discription']").val(),
                    Quantity: $(this).find("input[name='Quantity']").val(),
                    Sale_Price: $(this).find("input[name='Sale_Price']").val(),
                    Discount: $(this).find("input[name='Discount']").val(),
                    Total: $(this).find("input[name='Total']").val(),
                    AvailableQty: $(this).find("input[name='AvailableQty']").val()
                };
                Page.PriceInfoList[RowId].forEach(function (x) {
                    var DataItem = JSON.parse(JSON.stringify(detailRow));
                    DataItem.Quantity = x.Qty;
                    DataItem.Sale_Price = x.Price;
                    DataItem.StockInId = x.SIId;
                    details.push(DataItem);
                });
            });
            //debugger
            var result = "", msg = "", css = "failed";
            if (!Page.IsValid(details)) msg = Page.ValidationMsg;
            if (msg) {
                $("#btnSale, #btnSaleAndPrint").prop("disabled", false);
                $("#dvMessage").attr('class', css);
                $("#dvMessage").html(msg);
                $("#dvMessage").show();
                $("#dvMessage").toggle('fade', 2000);
            }
            else {
                $.ajax({
                    url: "/Stock/StockOut",
                    type: "POST",
                    data: { model: master, dModel: details, mCustomer: mCustomer },
                    dataType: "json",
                    success: function (resp) {
                        $("#loading").hide();
                        result = resp.Result;
                        msg = resp.Message;
                        if (result == "OK")
                            css = "success";
                        $("#dvMessage").attr('class', css);
                        $("#dvMessage").html(msg);
                        $("#dvMessage").show();
                        if (result == "OK") {
                            $("#dvMessage").toggle('fade', 1500);
                            $("#Invoice_Number").val(resp.InvoiceNo);

                            if (isprint)
                                window.open("/Stock/GetStoreOutInvoiceReport?id=" + resp.mid + "", 'mywindow', 'fullscreen=yes, scrollbars=auto');
                        } else {
                            $("#btnSale, #btnSaleAndPrint").prop("disabled", false);
                        }
                    },
                    error: function (err) {
                        $("#btnSale, #btnSaleAndPrint").prop("disabled", false);
                        $("#loading").hide();
                        var msg = err.responseText;
                        $("#dvMessage").attr('class', css);
                        $("#dvMessage").html(msg);
                        $("#dvMessage").show();
                        //$("#dvMessage").toggle('fade',1500);
                    }
                })
            }

            // StockOut
        }
    });
    $("#btnCustomerAdd").click(function (e) {
        e.preventDefault();
        $("#dvCustomer").toggle();
    });
    $('[name="CusType"]').change(function () {
        var CusType = $(this).val();
        if ("patient" == CusType) {
            Page.IsPatient = true;
            $(".customer-add-container").hide();
            $(".pid-search-container").show();
            $("#CName,#Contact_Number, #Contact_Address").prop("disabled", true);
            $("#lbl_CName, #lbl_Contact_Number").removeClass("required");
        } else {
            Page.IsPatient = false;
            $(".customer-add-container").show();
            $(".pid-search-container").hide();
            $("#CName,#Contact_Number, #Contact_Address").prop("disabled", false);
            $("#lbl_CName, #lbl_Contact_Number").addClass("required");
        }
    });
    $("#btnCustomerSave").click(function (e) {
        e.preventDefault();
        var model = {
            PID: 0,
            Name: $("#CName").val(),
            Contact_Number: $("#Contact_Number").val(),
            Contact_Address: $("#Contact_Address").val(),
        };
        $.ajax({
            url: "/Customer/Add",
            type: "POST",
            data: { model: model },
            dataType: "json",
            success: function (resp) {
                var result = resp.Result;
                var msg = resp.Message;
                var css = "failed";
                if (result == "OK")
                    css = "success";
                $("#dvMessage").attr('class', css);
                $("#dvMessage").html(msg);
                $("#dvMessage").show();
                if (result == "OK") {
                    $("#dvMessage").toggle('fade', 1500);
                    $("#CName,#Contact_Number,#Contact_Address").val('')
                    $("#dvCustomer").toggle();
                }
            },
            error: function (err) {
                $("#loading").hide();
                var msg = err.responseText;
                var css = "failed";
                $("#dvMessage").attr('class', css);
                $("#dvMessage").html(msg);
                $("#dvMessage").show();
                //$("#dvMessage").toggle('fade',1500);
            }
        })
    });
    $("#CustomerName").kendoAutoComplete({
        dataTextField: "CNo",
        filter: "contains",
        minLength: 1,
        dataSource: new kendo.data.DataSource({
            type: "aspnetmvc-ajax",
            serverFiltering: true,
            transport: {
                read: {
                    url: "/Customer/NonPatientCustomerSearch",
                    dataType: 'json',
                    data: function (options) {
                        console.log(options);
                        return { Term: options.filter.filters[0].value, SearchOption: $("#CSearchOption").val() };
                    }
                },
            },
            schema: { data: "data" }
        }),
        select: function (e) {
            var Item = this.dataItem(e.item.index());
            $("#Customer_Id").val(Item.Id);
            Req.GET.GetCustomerInfoById("?Id=" + Item.Id, function (data) {
                console.log(data);
                $("#CName").val(data.Name);
                $("#Contact_Number").val(data.MobileNo);
                $("#Contact_Address").val(data.Address);
                $("#dvCustomer").show();
            });
        }
    });
    $("#PIdSearch").kendoAutoComplete({

        dataTextField: "searchString",
       
        template: '<span class="k-state-default">#: data.pid # (#: data.fullName #)</span>',
        height: 400,
       // dataTextField: "fullName",
        filter: "contains",
        minLength: 1,
        dataSource: new kendo.data.DataSource({
            type: "aspnetmvc-ajax",
            serverFiltering: true,
            transport: {
                read: {
                    url: "/Stock/PatientSearch",
                    dataType: 'json',
                    data: function (response) {
                        //console.log(options);
                        //return { Term: options.filter.filters[0].value, SearchOption: $("#PSearchOption").val() };
                        $.each(response, function (k, v) {
                            response[k].searchString = v.pid + " " + v.fullName;
                        });

                       // return response;

                        return { Term: response.filter.filters[0].value, SearchOption: $("#PSearchOption").val() };

                    }
                },
            },
            schema: { data: "collection" }
        }),
        select: function (e) {
            var Item = this.dataItem(e.item.index());
            Page.SearchByPId(Item.pid);
        }
    });
});