var Page = {
	Load: function () {
		this.BindEvents();
		this.LoadReqGrid();
	},
	BindEvents: function () {
		$(".toggle-req-stat .btn").click(function () {
			$(this).siblings().removeClass("btn-success").addClass("btn-primary");
			$(this).removeClass("btn-primary").addClass("btn-success");
			$(".toggle-req-stat .btn").prop("disabled", true);
			Page.LoadReqGrid();
		});
	},
	LoadReqGrid: function () {
		var Status = $(".toggle-req-stat .btn-success").attr("data-val");
		var fdata = new FormData();
		var token = $("input[name='__RequestVerificationToken']").val();
		fdata.append("__RequestVerificationToken", token);
		fdata.append("Data", Status);
		Req.POST.RequisitionList(fdata, function (response) {
			var List = response.map(function (x) {
				return {
					req_no: x.No,
					req_date: x.Date,
					status: x.Stat
				};
			});
			ReqGrid.Load(List);
			$(".toggle-req-stat .btn").prop("disabled", false);
		});
	}
};

var ReqGrid = {
	Load: function (dataSource) {
		$("#req-grid").kendoGrid({
			columns: [
				{ field: "req_no", title: "Requisition No" },
				{ field: "req_date", title: "Date" },
				{ field: "status", title: "Status" }
			],
			dataSource: {
				data: dataSource,
				pageSize: 15
			},
			pageable: true
		});
	}
};

var Req = {
	POST: {
		RequisitionList: function (Data, callback, err_callback) {
			$.ajax({
				url: '/Requisition/RequisitionListByEmployee',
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

$(function () {
	Page.Load();
});