var employeeAllowanceListManager = {
    Clearform: function () {
        $("#EmpGradeId").val('');
        $("#EmpTypeId").val('');
        $("#EmpStatusId").val('');
        $("#ComponentId").val('');
        $("#AllowancePercent").val('');
    },

    // Load
    LoadEmployeeAllowanceListInGrid: function () {
        $('#grid').jtable({
            paging: true,
            pageSize: 10,
            sorting: true,
            actions: {
                listAction: function (postData, jtParams) {
                    return $.Deferred(function ($dfd) {
                        $.ajax({
                            //url: '/EmployeeAllowence/GetEmployeeAllowanceList?jtStartIndex=' + jtParams.jtStartIndex + '&jtPageSize=' + jtParams.jtPageSize + '&jtSorting=' + jtParams.jtSorting,
                            url: '/EmployeeAllowence/GetAllAllowance?jtStartIndex=' + jtParams.jtStartIndex + '&jtPageSize=' + jtParams.jtPageSize + '&jtSorting=' + jtParams.jtSorting,
                            type: 'POST',
                            dataType: 'json',
                            data: postData,
                            success: function (data) {
                                $dfd.resolve(data);
                            },
                            error: function () {
                                $dfd.reject();
                            }
                        });
                    });
                }
            },
            fields: {

                Id: {
                    key: true,
                    list: false,
                    create: false,
                    edit: false
                },
                EmpGradeName: {
                    width: '15%',
                    title: 'Grade'
                },
                EmpTypName: {
                    width: '15%',
                    title: 'Type'
                },
                EmpStatusName: {
                    width: '15%',
                    title: 'Status '
                },
                EmpComponentName: {
                    width: '10%',
                    title: 'Component'
                },
                AllowancePercent: {
                    width: '15%',
                    title: 'Allowance %'
                },
                EditLink: {
                    title: "Edit",
                    width: '15%',
                    sorting: false,
                    display: function (data) {
                        return '<div class="text-center"><a href="#" OnClick="employeeAllowanceListManager.EditGrid( ' + data.record.Id + ',' + "'" + data.record.EmpGradeId + "'" + ',' + "'" + data.record.EmpTypeId + "'" + ',' + data.record.EmpStatusId + ',' + "'" + data.record.ComponentId + "'" + ',' + "'" + data.record.AllowancePercent + "'" + ' );"><i class="fa fa-pencil-square-o"></i></a></div>';
                        
                    }
                },
                Delete: {
                    title: "Delete",
                    width: '5%',
                    display: function (data) {
                        return '<div class="text-center"><a href="#" OnClick="employeeAllowanceListManager.InformationDelete(' + data.record.Id + ');"><i class="fa fa-trash-o"></i></a></div>';
                    }
                }
            }

        });
        $('#grid').jtable('load');

    },

    // Edit
    EditGrid: function (Id, EmpGradeId, EmpTypeId, EmpStatusId, ComponentId, AllowancePercent ) {
        // alert("Edit Grid");
        $("#Id").val(Id);
        $("#EmpGradeId").val(EmpGradeId);
        $("#EmpTypeId").val(EmpTypeId);
        $("#EmpStatusId").val(EmpStatusId);
        $("#ComponentId").val(ComponentId);
        $("#AllowancePercent").val(AllowancePercent);

        $("#btnSave").hide();
        $("#btnUpdate").show();
        $("#btnRestore").show();

    },

    // Delete
    InformationDelete: function (Id) {
        $.alert.open('confirm', 'Are you sure you want to delete this record?', function (button) {
           
            if (button == 'yes') {
                $.ajax({
                    type: 'GET',
                    contentType: "application/json; charset=utf-8",
                    url: '/EmployeeAllowence/DeleteEmpAllowance',
                    data: { Id: Id },
                    dataType: 'json',
                    async: true,
                    success: function (data) {

                        $(document).ready(function () {
                            employeeAllowanceListManager.LoadEmployeeAllowanceListInGrid();
                        });


                        if (data.result == 1) {
                            $.alert.open("Success", data.message);
                            employeeGradeListManager.LoadEmployeeGradeListInGrid();
                        } else {
                            $.alert.open("Error", data.message);
                        }
                    },
                    error: function (request, status, error) {
                        alert(request.statusText + "/" + request.statusText + "/" + error);
                    }
                });
                return true;
            }
            else {
                hiddenField.value = 'false';
                return false;
            }
        });
    },

    toggleShowHide: function () {

        return;
    },
};

// Document Ready

$(document).ready(function () {
    employeeAllowanceListManager.LoadEmployeeAllowanceListInGrid();
    employeeAllowanceListManager.toggleShowHide();

    $("#btnUpdate").hide();

    $("#btnRestore").hide();

    $("#btnSave").click(function () {
        var empGradeId = $("#EmpGradeId").val();
        var empTypeId = $("#EmpTypeId").val();
        var empStatusId = $("#EmpStatusId").val();
        var componentNameId = $("#ComponentId").val();
        var allowanceAmount = $("#AllowancePercent").val();

        var obj = {
            EmpGradeId: empGradeId,
            EmpTypeId: empTypeId,
            EmpStatusId: empStatusId,
            ComponentId: componentNameId,
            AllowancePercent: allowanceAmount
        }

        if (empGradeId != "" && empTypeId != "" && empStatusId != "" && componentNameId != "" && allowanceAmount != "" ) {
            $('#AjaxLoader').show();
            $.ajax({
                type: "POST",
                dataType: "json",
                async: true,
                cache: false,
                url: '/EmployeeAllowence/SaveEmployeeAllowance',
                data: JSON.stringify({ obj: obj }),
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    $('#AjaxLoader').hide();
                    if (data.result == 1) {
                        $.alert.open("Success", data.message);
                        employeeAllowanceListManager.LoadEmployeeAllowanceListInGrid();
                        employeeAllowanceListManager.Clearform();
                    } else {
                        $.alert.open("Error", data.message);
                    }

                },
                error: function (xhr, status, error) {
                    alert(error);
                }

            });

        } else {
            $.alert.open("Error", "Please insert required data");
        }
    });

    // Edit/Update

    $("#btnUpdate").click(function () {
        //  alert("Update");
        var id = $("#Id").val();
        var empGradeId = $("#EmpGradeId").val();
        var empTypeId = $("#EmpTypeId").val();
        var empStatusId = $("#EmpStatusId").val();
        var componentNameId = $("#ComponentId").val();
        var allowanceAmount = $("#AllowancePercent").val();

        var obj = {
            Id: id,
            EmpGradeId: empGradeId,
            EmpTypeId: empTypeId,
            EmpStatusId: empStatusId,
            ComponentId: componentNameId,
            AllowancePercent: allowanceAmount
        }
        if (empGradeId != "" && empTypeId != "" && empStatusId != "") {
            $('#AjaxLoader').show();
            $.ajax({
                type: "POST",
                dataType: "json",
                async: true,
                cache: false,
                url: '/EmployeeAllowence/UpdateEmployeeAllowance',
                data: JSON.stringify({ obj: obj }),
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    $('#AjaxLoader').hide();
                    if (data.result == 1) {
                        $.alert.open("Success", data.message);
                        employeeAllowanceListManager.LoadEmployeeAllowanceListInGrid();
                        employeeAllowanceListManager.Clearform();
                        $(function () {
                            $("#btnRestore").click();
                        });
                    } else {
                        $.alert.open("Error", data.message);
                    }

                },
                error: function (xhr, status, error) {
                    alert(error);
                }
            });

        } else {
            $.alert.open("Error", "Please insert required data");
        }
    });

    $("#btnRestore").click(function () {
        $("#btnSave").show();
        $("#btnUpdate").hide();
        $("#btnRestore").hide();
        employeeAllowanceListManager.Clearform();
    });


});