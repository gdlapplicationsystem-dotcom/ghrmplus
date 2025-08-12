
var cooperativeConfigurationManager = {
    clearform: function () {
        $(".input-validation-error").removeClass("input-validation-error");
    },

    CollectionAmounts: function (cooperativeConfigurationId, employeeId) {       

        var collectionAmount = $("#txtCollectionAmount" + employeeId).val();
        var collectionYear = $("#CollectionYear").val();
        var collectionMonth = $("#CollectionMonth").val();

        var model = {
            CooperativeConfigurationId: cooperativeConfigurationId,
            EmployeeId: employeeId,
            CollectionAmount: collectionAmount,
            CollectionYear: collectionYear,
            CollectionMonth: collectionMonth
        }

        var url = '/CooperativeConfiguration/CollectionAmount';
        $.ajax({
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            url: url,
            data: JSON.stringify({ model: model }),
            dataType: 'json',
            async: true,
            success: function (response) {
                if (response.IsSuccess) {
                    //get listing
                    var CollectionYear = $("#CollectionYear").val();
                    var CollectionMonth = $("#CollectionMonth").val();
                    cooperativeConfigurationManager.loadCooperativeConfigurationListing(CollectionYear, CollectionMonth);
                    //success alert
                    $.alert.open("Success", response.Message);
                } else {
                    $.alert.open("Error", response.Message);
                }
            },
        });
    },

    loadCooperativeConfigurationListing: function (collectionYear, collectionMonth) {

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
                    url: '/CooperativeConfiguration/GetCooperativeConfigurationListing',
                    dataType: 'json',
                    data: { collectionYear: collectionYear, collectionMonth: collectionMonth }
                }
            }
        });
        $("#grid").kendoGrid({
            dataSource: dataSource,
            //height: 600,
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
                     field: "CooperativeConfigurationId",
                     hidden: true,
                     filterable: false
                 },
                 {
                     field: "EmployeeId",
                     title: "EmployeeId",
                     hidden: true,
                     filterable: true,
                 },
                 {
                     field: "EmployeeCode",
                     title: "Employee Code",
                     width: "50px",
                     filterable: true,
                 },
                 {
                     field: "EmployeeName",
                     title: "Employee Name",
                     width: "50px",
                     filterable: true,
                 },
                  {
                      field: "PhoneNo",
                      title: "Phone No",
                      width: "50px",
                      filterable: true,
                  },
                 {
                     field: "GrossSalary",
                     title: "Gross Salary",
                     width: "50px",
                     filterable: true,
                 },
                 {
                     field: "CollectionAmount",
                     title: "Collection Amount",
                     filterable: false,
                     width: "50px",
                     template: function (dataItem) {
                         if (dataItem.CollectionAmount != 0 && dataItem.CooperativeConfigurationId != 0) {
                             return '<div class="text-center"><input type="text" class="text-center" value=' + dataItem.CollectionAmount + ' id="txtCollectionAmount' + dataItem.EmployeeId + '"></input></div>';
                         } else {
                             return '<div class="text-center"><input type="text" class="text-center" id="txtCollectionAmount' + dataItem.EmployeeId + '"></input></div>';
                         }
                     }
                 },
                {
                    field: "Collect",
                    title: "Collect",
                    filterable: false,
                    width: "30px",
                    template: function (dataItem) {
                        return '<div class="text-center"><a title="Provide Collection Amount" href="#" OnClick="cooperativeConfigurationManager.CollectionAmounts(' + dataItem.CooperativeConfigurationId + ',' + dataItem.EmployeeId + ');"><i class="fa fa-check"></i></a></div>';

                    }
                },
            ]
        });
    }
}

$(document).ready(function () {
    $("#btnSearch").click(function () {
        var CollectionYear = $("#CollectionYear").val();
        var CollectionMonth = $("#CollectionMonth").val();
        cooperativeConfigurationManager.loadCooperativeConfigurationListing(CollectionYear, CollectionMonth);
    });
});
