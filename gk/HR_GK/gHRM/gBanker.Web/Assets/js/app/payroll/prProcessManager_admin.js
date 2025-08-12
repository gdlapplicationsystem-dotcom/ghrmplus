function PrintSalaryBeforeApprovalReportPDF(year, month, officeTypeId, salaryDate, OfficeId ) {
    url = '/PRSalaryReport/PrintSalaryBeforeApprovalReportPDF2?Year=' + year + '&Month=' + month + '&officeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintSalaryBeforeApprovalReportExel(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintSalaryBeforeApprovalReportExel2?Year=' + year + '&Month=' + month + '&officeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintRejectedEmployeesSalaryReportPDF(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintRejectedEmployeesSalaryReportPDF_Office?Year=' + year + '&Month=' + month + '&officeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId ;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintApprovedSalaryReportPDF(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintApprovedSalaryReportPDF2?Year=' + year + '&Month=' + month + '&OfficeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintApprovedSalaryReportExel(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintApprovedSalaryReportExel2?Year=' + year + '&Month=' + month + '&OfficeTypeId=' + officeTypeId + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintSalaryBeforeApprovalReportPDF_MD(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintSalaryBeforeApprovalReportPDF2_MD?Year=' + year + '&Month=' + month + '&officeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintSalaryBeforeApprovalReportExel_MD(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintSalaryBeforeApprovalReportExel2_MD?Year=' + year + '&Month=' + month + '&officeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintRejectedEmployeesSalaryReportPDF_MD(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintRejectedEmployeesSalaryReportPDF_Office_MD?Year=' + year + '&Month=' + month + '&officeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintApprovedSalaryReportPDF_MD(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintApprovedSalaryReportPDF2_MD?Year=' + year + '&Month=' + month + '&OfficeTypeId=' + officeTypeId + '&salaryDate=' + salaryDate + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintApprovedSalaryReportExel_MD(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintApprovedSalaryReportExel2_MD?Year=' + year + '&Month=' + month + '&OfficeTypeId=' + officeTypeId + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}


function PrintSalaryReportAfterApprovalGroupByOfficePDF(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintSalaryReportAfterApprovalGroupByOfficePDF?Year=' + year + '&Month=' + month + '&OfficeTypeId=' + officeTypeId + '&OfficeId=' + OfficeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintSalaryReportAfterApprovalGroupByOfficeExel(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintSalaryReportAfterApprovalGroupByOffice?Year=' + year + '&Month=' + month + '&OfficeTypeId=' + officeTypeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintSalaryReportAfterApprovalGroupByZoneAreaPDF(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/PrintSalaryReportAfterApprovalGroupByZoneAreaPDF?Year=' + year + '&Month=' + month + '&OfficeId=' + officeId;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function PrintSalaryBeforeApprovalNonBankAccountHolder(year, month, officeTypeId, salaryDate, OfficeId) {
    url = '/PRSalaryReport/SalaryBeforeApprovalNonBankAccountHolder?Year=' + year + '&Month=' + month;
    window.open(url, 'mywindow', 'fullscreen=yes, scrollbars=auto');
}

function ProcessMonthlySalary(empType, month) {
    $("#btnProcessMonthlySalary").hide();
    var salaryYear = $("#Year option:selected").val();
    var officeTypeId = $("#OfficeTypeId").val();
    var OfficeId = '';  // $('#OfficeId').val();

    console.log(officeTypeId);
    if (officeTypeId != "") {
        if (officeTypeId == 1) {
            OfficeId = $("#PVHeadOfficeId").val();
        } else if (officeTypeId == 3) {
            OfficeId = $("#PVProjectId").val();
        }
        else if (officeTypeId == 4) {
            OfficeId = $("#ZoneId").val();
        }
        else if (officeTypeId == 5) {
           // OfficeId = $("#AreaId").val();
            OfficeId = $("#UnitId").val();
            if (OfficeId == '0' || OfficeId == '') {
                OfficeId = $("#AreaId").val();
            }
        }
        else if (officeTypeId == 6) {
            OfficeId = $("#UnitId").val();
            if (OfficeId == '0' || OfficeId == '' ) {
                OfficeId = $("#AreaId").val();
            }
        }
    }
    console.log(OfficeId);
    //if (OfficeId != '')
    //    if (parseInt(OfficeId) > 0)
    //        if (officeTypeId == 5)
    //            officeTypeId = 6;

    $("#AjaxLoader").show();

    $.ajax({
        type: 'GET',
        contentType: "application/json; charset=utf-8",
        url: '/PRProcess/MonthlySalaryProcess_Office',
        data: {
            empType: empType,
            month: month,
            salaryYear: salaryYear,
            OfficeTypeId: officeTypeId,
            OfficeId: OfficeId
        },
        dataType: 'json',
        async: true,
        success: function (data) {
            $("#btnProcessMonthlySalary").show();
            $("#AjaxLoader").hide();
            $.alert.open("Message", data);
        },
        error: function (request, status, error) {
            $("#AjaxLoader").hide();
            $.alert.open("Message", error);
        }
    });
}

function SalarySendForApproval(year, month, officeTypeId, OfficeId) {

    if (year != "" && month != "") {
        $("#AjaxLoader").show();
        $.ajax({
            type: 'GET',
            contentType: "application/json; charset=utf-8",
            url: '/PRProcess/SalarySendForApproval',
            data: { Year: year, Month: month, officeTypeId: officeTypeId, officeId: OfficeId },
            dataType: 'json',
            async: true,
            success: function (data) {
                $("#AjaxLoader").hide();
                $.alert.open("Message", data);
            },
            error: function (request, status, error) {
                $("#AjaxLoader").hide();
                $.alert.open(request.statusText + "/" + request.statusText + "/" + error);
            }
        });
    }
}

function getSalarySummaryBeforeSendForApproval() {
    var year = $("#Year").val();
    var month = $("#Month").val();
    var officeTypeId = $("#OfficeTypeId").val();


    var officeId = '0';  // $('#OfficeId').val();

    console.log(officeTypeId);
    if (officeTypeId != "") {
        if (officeTypeId == 1) {
            officeId = $("#PVHeadOfficeId").val();
        } else if (officeTypeId == 3) {
            officeId = $("#PVProjectId").val();
        }
        else if (officeTypeId == 4) {
            officeId = $("#ZoneId").val();
        }
        else if (officeTypeId == 5) {
            //officeId = $("#AreaId").val();
            officeId = $("#UnitId").val();
            if (officeId == '0' || officeId == '') {
                officeId = $("#AreaId").val();
            }
        }
        else if (officeTypeId == 6) {
            officeId = $("#UnitId").val();
            if (officeId == '0' || officeId == '') {
                officeId = $("#AreaId").val();
            }
        }
    }
    console.log(officeId);

    if (officeId == '')
        officeId = 0;

    if (year != "" && year != '0' && month != "" && month != '0') {
        SummaryPreview(year, month, officeTypeId, officeId );
    } else {
        $.alert.open("Error", "Please Insert Required Fields");
    }
}

function HoldSalary(EmployeeId) {

    var year = $("#Year").val();
    var month = $("#Month").val();
    if (EmployeeId > 0 && year != "" && month > 0) {
        $.alert.open('confirm', "Are you sure you want to Hold this Employee's salary ?", function (button) {
            if (button == 'yes') {
                $.ajax({
                    type: 'GET',
                    contentType: "application/json; charset=utf-8",
                    url: '/PRProcess/HoldSalary',
                    data: { EmployeeId: EmployeeId, Year: year, Month: month },
                    dataType: 'json',
                    async: false,
                    success: function (data) {

                        if (data.result == 1) {
                            getSalarySummaryBeforeSendForApproval();
                        } else {
                            $.alert.open("Error", data.message);
                        }
                    },
                    error: function (request, status, error) {
                        $.alert.open(request.statusText + "/" + request.statusText + "/" + error);
                    }
                });
            }
            return true;
        });
    } else {
        $.alert.open("Error", "Invalid Employee Id");
    }
}

function SummaryPreview(year, month, officeTypeId, officeId) {

    $("#beforeApprovalLbl").show();
    $('#beforeApprovalGridKendo').html("");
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
                url: '/PRProcess/SalarySummaryPreviewBeforeSendForApproval',
                dataType: 'json',
                data: { year: year, month: month, officeTypeId: officeTypeId, officeId: officeId }
            }
        }
    });

    $("#beforeApprovalGridKendo").kendoGrid({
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
                field: "EmployeeId",
                hidden: true,
                filterable: false
            },
            {
                field: "EmployeeCode",
                title: "Code",
                width: "40px",
                filterable: true,
            },
            {
                field: "EmployeeName",
                title: "Name",
                width: "100px",
                filterable: true,
            },
            {
                field: "Department",
                title: "Department",
                width: "100px",
                filterable: true,
            },
            {
                field: "Designation",
                title: "Designation",
                width: "100px",
                filterable: true,
            },
            {
                field: "TotalEarning",
                title: "Total Earning",
                width: "50px",
                filterable: false,
            },
            {
                field: "TotalDeduction",
                title: "Total Deduction",
                width: "50px",
                filterable: false,
            },
            {
                field: "NetPayable",
                title: "Net Payable",
                width: "50px",
                filterable: false,
            },
            {
                title: "HoldSalary",
                width: "50px",
                template: function (dataItem) {
                    return "<a href='#' title='Hold Salary' OnClick='HoldSalary(" + dataItem.EmployeeId + ");'><i class='fa fa-pause'></i></a>";
                }
            }
        ]
    });
}

function getGeneratedSalaryDate() {
    var month = $("#Month").val();
    var year = $("#Year").val();
    if (!(month > 0 && year > 0)) {
        return;
    }

    var salaryDay = $("#SalaryDay").val();
    var monthName = $("#Month option:selected").text();

    if (monthName != "" && monthName != "Please Select") {
        monthName = monthName.substring(0, 3);
    }

    var generatedDate = salaryDay + "-" + monthName + "-" + year;
    $("#ProcessDate").val(generatedDate);
}

$(document).ready(function () {
    $("#beforeApprovalLbl").hide();
    //$("#ZoneDiv").hide();

    //$("#OfficeTypeId").change(function () {
    //    var OfficeTypeId = $("#OfficeTypeId").val();
    //    if (OfficeTypeId == 4) {
    //        $("#ZoneDiv").show();
    //    } else {
    //        $("#ZoneDiv").hide();
    //    }

    //    GetRelatedOfficeXOfficeType($(this).val())
    //});


    function GetRelatedOfficeXOfficeType(OfficeTypeId) {
        if (OfficeTypeId > 0) {
            $.ajax({
                type: 'GET',
                contentType: "application/json; charset=utf-8",
                url: '/PRProcess/GetRelatedOfficeXOfficeType',
                data: { OfficeTypeId: OfficeTypeId },
                dataType: 'json',
                async: false,
                success: function (data) {
                    var htm = "";
                    for (var i = 0; i < data.length; i++) {

                        htm += "<option " + (data[1].Selected ? "Selected='Selected'" : "") + " value='" + data[i].Value + "'>" + data[i].Text + "</option>"
                    }
                    $("#OfficeId").html(htm)

                },
                error: function (request, status, error) {
                    $.alert.open(request.statusText + "/" + request.statusText + "/" + error);
                }
            });
        }
    }

    $("#ProcessDate").datepicker({
        dateFormat: "dd-M-yy",
        showAnim: "scale",
        changeMonth: true,
        changeYear: true,
        yearRange: "1920:2100"
    });

    $("#ProcessDate").datepicker('setDate', new Date());

    $("#btnSummaryPreview").click(function () {
        getSalarySummaryBeforeSendForApproval();
    });

    $("#btnProcessMonthlySalary").click(function () {

        var officeTypeId = $("#OfficeTypeId").val();
        var Year = $("#Year option:selected").val();
        var Month = $('#Month option:selected').val();
        var ProcessDate = $('#ProcessDate').val();
        var emptype = 0;

        if (Year == "" || Month == 0 || ProcessDate == "" || officeTypeId == "") {
            $.alert.open("Message", "Please Fill All required Data.");
            return false;
        }
        $.alert.open('confirm', "Are you sure you want to perform salary process?", function (button) {
            if (button == 'yes') {
                ProcessMonthlySalary(emptype, Month);
            }
        });
    });// End Of Process1

    $("#btnSendForApproval").click(function () {
        var year = $("#Year").val();
        var month = $("#Month").val();
        //var officeTypeId = $("#OfficeTypeId").val();

        var officeTypeId = $("#OfficeTypeId").val();


        var officeId = '0';  // $('#OfficeId').val();

        console.log(officeTypeId);
        if (officeTypeId != "") {
            if (officeTypeId == 1) {
                officeId = $("#PVHeadOfficeId").val();
            } else if (officeTypeId == 3) {
                officeId = $("#PVProjectId").val();
            }
            else if (officeTypeId == 4) {
                officeId = $("#ZoneId").val();
            }
            else if (officeTypeId == 5) {
                //officeId = $("#AreaId").val();
                officeId = $("#UnitId").val();
                if (officeId == '0' || officeId == '') {
                    officeId = $("#AreaId").val();
                }
            }
            else if (officeTypeId == 6) {
                officeId = $("#UnitId").val();
                if (officeId == '0' || officeId == '') {
                    officeId = $("#AreaId").val();
                }
            }
        }
        console.log(officeId);

        if (officeId == '')
            officeId = 0;


        if (year != "" && year != '0' && month != "" && month != '0' && officeTypeId != "" && officeTypeId != '0') {
            $.alert.open('confirm', "Are you sure you want to send salary for approval?", function (button) {
                if (button == 'yes') {
                    SalarySendForApproval(year, month, officeTypeId, officeId);
                }
            });
        } else {
            $.alert.open("Error", "Please Insert Required Fields");
        }
    });

    $("#btnPrint").click(function () {        
        var type = $("#ReportType").val();

        var year = $("#Year").val();
        var month = $("#Month").val();
        var officeTypeId = $("#OfficeTypeId").val();
        var salaryDate = $("#ProcessDate").val();

        //var officeTypeId = $("#OfficeTypeId").val();
        console.log(officeTypeId);
        if (officeTypeId != "") {
            if (officeTypeId == 1) {
                OfficeId = $("#PVHeadOfficeId").val();
            } else if (officeTypeId == 3) {
                OfficeId = $("#PVProjectId").val();
            }
            else if (officeTypeId == 4) {
                OfficeId = $("#ZoneId").val();
            }
            else if (officeTypeId == 5) {
                //OfficeId = $("#AreaId").val();
                OfficeId = $("#UnitId").val();
                if (OfficeId == '0' || OfficeId == '') {
                    OfficeId = $("#AreaId").val();
                }
            }
            else if (officeTypeId == 6) {
                OfficeId = $("#UnitId").val();
                if (OfficeId == '0' || OfficeId == '') {
                    OfficeId = $("#AreaId").val();
                }
            }
        }
        console.log(OfficeId);

        if (OfficeId == '')
            OfficeId = 0;

        //var OfficeId = $("#OfficeId").val();

        if (type == "1") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryBeforeApprovalReportPDF(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "2") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryBeforeApprovalReportExel(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "3") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintRejectedEmployeesSalaryReportPDF(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "4") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintApprovedSalaryReportPDF(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "5") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintApprovedSalaryReportExel(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "6") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryReportAfterApprovalGroupByOfficePDF(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "7") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryReportAfterApprovalGroupByOfficeExel(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "8") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryReportAfterApprovalGroupByZoneAreaPDF(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "9") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryBeforeApprovalNonBankAccountHolder(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }
        if (type == "11") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryBeforeApprovalReportPDF_MD(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "22") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintSalaryBeforeApprovalReportExel_MD(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }
 

        if (type == "44") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintApprovedSalaryReportPDF_MD(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }

        if (type == "55") {
            if (year != "" && year != '0' && month != "" && month != '0') {
                PrintApprovedSalaryReportExel_MD(year, month, officeTypeId, salaryDate, OfficeId);
            } else {
                $.alert.open("Error", "Please Insert Required Fields");
            }
        }



    });

    $("#Year").change(function () {
        getGeneratedSalaryDate();
    })

    $("#Month").change(function () {
        getGeneratedSalaryDate();
    })
});
