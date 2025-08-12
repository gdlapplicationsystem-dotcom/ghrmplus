var Page = {
    ReqId: 0,
    RDList: [],
    Load: function () {
        this.LoadReqGrid();
    },
    LoadReqGrid: function () {
        var fdata = new FormData();
        var token = $("input[name='__RequestVerificationToken']").val();
        fdata.append("__RequestVerificationToken", token);
        Req.POST.ApprovedRequisitionList(fdata, function (List) {
            ReqGrid.Load(List);
        });
    },
    ReqDetail: function (Id) {
        $("#req-appr-page").hide();
        var Found = ReqGrid.DataList.find(function (x) { return x.Id == Id; });
        if (Found) {
            $("#ReqDetailReqNo").html(Found.No);
            $("#ReqDetailReqDate").html(Found.Date);
            $("#ReqDetailReqBy").html(Found.EName);
            $("#btnSave").prop("disabled", false);
            $("#req-detail-appr-page,#GoBack").show();
            Page.ReqId = Id;
            var fdata = new FormData();
            var token = $("input[name='__RequestVerificationToken']").val();
            fdata.append("__RequestVerificationToken", token);
            fdata.append("Data", Id);
            Req.POST.RequisitionDetailList(fdata, function (List) {
                RDetailGrid.Load(List);
            });
        }
    },
    BackToMain: function () {
        $("#req-detail-appr-page,#GoBack").hide();
        $("#req-appr-page").show();
    },
    Save: function () {
        $("#btnSave").prop("disabled", true);
        var List = [];
        RDetailGrid.DataList.forEach(function (x) {
            var ApprQty = $("#rdgrid-appr-qty-" + x.Id).val();
            var IsRejected = "true" == $("#rdgrid-reject-" + x.Id).attr("data-rejected");
            ApprQty = IsRejected ? 0 : ApprQty;
            List.push({
                Id: x.Id,
                ApprQty: ApprQty,
                IsRejected: IsRejected
            });
        });
        Page.RDList = List;
        if (!Page.IsValid()) {
            $("#btnSave").prop("disabled", false);
            return;
        }
        var fdata = new FormData();
        var token = $("input[name='__RequestVerificationToken']").val();
        fdata.append("__RequestVerificationToken", token);
        fdata.append("Data", JSON.stringify({
            Id: Page.ReqId,
            DList: List
        }));
        Req.POST.RDIssue(fdata, function () {
            $.alert.open("Success", "Data Saved Successfully");
            Page.LoadReqGrid();
        }, function () {
            $("#btnSave").prop("disabled", false);
        });
    },
    IsValid: function () {
        var Valid = true;
        for (var i = 0; i < Page.RDList.length; i++) {
            var x = Page.RDList[i];

            if (!x.IsRejected) {
                if ([null, "", "0"].includes(x.ApprQty)) {
                    $.alert.open("Error", "Issue Qty is required on Row No: " + (i + 1));
                    Valid = false;
                    break;
                }
                if (parseFloat(x.ApprQty) != parseInt(x.ApprQty)) {
                    $.alert.open("Error", "Issue Qty must be a valid Integer on Row No: " + (i + 1));
                    Valid = false;
                    break;
                }
                if (parseInt(x.ApprQty) < 0) {
                    $.alert.open("Error", "Issue Qty can not be negetive on Row No: " + (i + 1));
                    Valid = false;
                    break;
                }
            }
        }
        return Valid;
    },
    ReqIssue: function (Id) {
        $(".rgrid-btn").prop("disabled", true);
        var fdata = new FormData();
        var token = $("input[name='__RequestVerificationToken']").val();
        fdata.append("__RequestVerificationToken", token);
        fdata.append("Data", Id);
        Req.POST.ReqIssue(fdata, function () {
            $(".rgrid-btn").prop("disabled", false);
            var RjBtn = $("#rgrid-approve-" + Id);
            RjBtn.removeClass("btn-success rgrid-btn");
            RjBtn.val("Issued");
            RjBtn.prop("disabled", true);
            $("#rgrid-reject-" + Id).removeClass("rgrid-btn").prop("disabled", true);
            $("#rgrid-detail-" + Id).removeClass("rgrid-btn").prop("disabled", true);
        }, function () {
            $(".rgrid-btn").prop("disabled", false);
        });
    },
    ReqReject: function (Id) {
        $(".rgrid-btn").prop("disabled", true);
        var fdata = new FormData();
        var token = $("input[name='__RequestVerificationToken']").val();
        fdata.append("__RequestVerificationToken", token);
        fdata.append("Data", Id);
        Req.POST.ReqReject(fdata, function () {
            $(".rgrid-btn").prop("disabled", false);
            var RjBtn = $("#rgrid-reject-" + Id);
            RjBtn.removeClass("btn-danger rgrid-btn");
            RjBtn.val("Rejected");
            RjBtn.prop("disabled", true);
            $("#rgrid-approve-" + Id).removeClass("rgrid-btn").prop("disabled", true);
            $("#rgrid-detail-" + Id).removeClass("rgrid-btn").prop("disabled", true);
        }, function () {
            $(".rgrid-btn").prop("disabled", false);
        });
    }
};

var ReqGrid = {
    DataList: [],
    Load: function (List) {
        ReqGrid.DataList = List;
        var DataList = List.map(function (x) {
            return {
                req_no: x.No,
                req_date: x.Date,
                req_by: x.EName,
                btns: '<input id="rgrid-detail-' + x.Id + '" type="button" class="btn btn-info rgrid-btn" value="Detail" onclick="Page.ReqDetail(' + x.Id + ')" />' +
                    '<input id="rgrid-approve-' + x.Id + '" type="button" class="btn btn-success rgrid-btn" style="margin-left: 10px;" value="Issue" onclick="Page.ReqIssue(' + x.Id + ')" />' +
                    '<input id="rgrid-reject-' + x.Id + '" type="button" class="btn btn-danger rgrid-btn" style="margin-left: 10px;" value="Reject" onclick="Page.ReqReject(' + x.Id + ')" />'
            };
        });
        $("#rgrid").kendoGrid({
            columns: [
                {
                    field: "req_no",
                    title: "Requisition No",
                    encoded: false
                },
                {
                    field: "req_date",
                    title: "Requisition Date",
                    encoded: false
                },
                {
                    field: "req_by",
                    title: "Requested By",
                    encoded: false
                },
                {
                    field: "btns",
                    title: "&nbsp;",
                    encoded: false
                }
            ],
            dataSource: { data: DataList }
        });
    }
};

var RDetailGrid = {
    DataList: [],
    Load: function (List) {
        RDetailGrid.DataList = List;
        var DataList = List.map(function (x) {
            return {
                item_name: x.Name,
                req_qty: x.RQty,
                appr_qty: x.AQty,
                note: x.Note,
                ha_store: x.HAStoreQty,
                available_qty: x.OStoreQty,
                issue_qty: '<input id="rdgrid-appr-qty-' + x.Id + '" class="form-control" type="number" value="' + x.AQty + '" onkeypress="return validDecimalNumber(this,event);" style="padding: 0 12px; width: 80px;" />',
                btns: '<input id="rdgrid-reject-' + x.Id + '" data-rejected="false" type="button" class="btn btn-danger" value="Reject" onclick="RDetailGrid.Reject(' + x.Id + ')" />'
            };
        });
        $("#rdgrid").kendoGrid({
            columns: [
                {
                    field: "item_name",
                    title: "Item Name",
                    encoded: false
                },
                {
                    field: "note",
                    title: "Remarks",
                    encoded: false
                },
                {
                    field: "req_qty",
                    title: "Requisition Qty",
                    width: "100px",
                    encoded: false
                },
                {
                    field: "appr_qty",
                    title: "Approved Qty",
                    width: "100px",
                    encoded: false
                },
                {
                    field: "ha_store",
                    title: "HA Store",
                    width: "80px",
                    encoded: false
                },
                {
                    field: "available_qty",
                    title: "Available Qty",
                    width: "90px",
                    encoded: false
                },
                {
                    field: "issue_qty",
                    title: "Issue Qty",
                    width: "120px",
                    encoded: false
                },
                {
                    field: "btns",
                    title: "&nbsp;",
                    encoded: false
                }
            ],
            dataSource: { data: DataList }
        });
    },
    Reject: function (Id) {
        var RjBtn = $("#rdgrid-reject-" + Id);
        RjBtn.removeClass("btn-danger");
        RjBtn.val("Rejected");
        RjBtn.attr("data-rejected", true);
        RjBtn.prop("disabled", true);
        $("#rdgrid-appr-qty-" + Id).css("visibility", "hidden");
    }
};

var Req = {
    POST: {
        ApprovedRequisitionList: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Requisition/ApprovedRequisitionList',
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
        RequisitionDetailList: function(Data, callback, err_callback) {
            $.ajax({
                url: '/Requisition/ApprovedRequisitionDetailList',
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
        RDIssue: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Requisition/RDIssue',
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
        },
        ReqIssue: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Requisition/ReqIssue',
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
        },
        ReqReject: function (Data, callback, err_callback) {
            $.ajax({
                url: '/Requisition/ReqReject',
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