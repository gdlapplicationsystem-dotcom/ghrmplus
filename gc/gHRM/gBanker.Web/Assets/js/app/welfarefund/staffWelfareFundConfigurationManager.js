
var staffWelfareFundConfigurationManager = {
    clearform: function () { 
        $("#StaffWelfareFundSettingId").val("");
        $(".input-validation-error").removeClass("input-validation-error");
    },

    informationDelete: function (id) {
        $.alert.open('confirm', 'Are you sure you want to delete this record?', function (button) {
            if (button == 'yes') {
                $.ajax({
                    type: 'GET',
                    contentType: "application/json; charset=utf-8",
                    url: '/StaffWelfareFundConfiguration/Delete',
                    data: { id: id },
                    dataType: 'json',
                    async: true,
                    success: function (data) {
                        if (data.type == 'success') {
                            //get listing
                            staffWelfareFundConfigurationManager.loadstaffWelfareFundConfigurationListing();
                            //success alert
                            $.alert.open("Success", data.message);
                            //form clear
                            staffWelfareFundConfigurationManager.clearform();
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

    populateEditableInfo: function (id) {
        $(".input-validation-error").removeClass("input-validation-error");
        if (!id) {
            staffWelfareFundConfigurationManager.clearform();
            return;
        }

        $.ajax({
            url: '/StaffWelfareFundConfiguration/GetStaffWelfareFundConfiguration/' + id,
            method: 'GET',
            cache: false,
            dataType: 'json'
        }).done(function (result) {

            if (!result.isSuccess) {
                staffWelfareFundConfigurationManager.clearform();
                return;
            }

            $("#StaffWelfareFundSettingId").val(result.data.StaffWelfareFundSettingId);
            $("#IsPercentage").prop('checked', result.data.IsPercentage);
        });       
    }    
}

$(document).ready(function () {
    //get listing
    $("#DeductionAmount").val("");    

    //submit to change userrole
    $('#add-or-edit-form').on('submit', function (event) {
       
        event.preventDefault();
        var form = $(this);

        //for form validation
        var isValid = app.validateForm('#add-or-edit-form');
        if (!isValid) return;
        
        $("#AjaxLoader").show();
        $.ajax({
            type: form.attr('method'),
            url: form.attr('action'),
            data: form.serialize()
        }).done(function (response) {
            if (response.type == 'success') { 
                //success alert
                $("#AjaxLoader").hide();
                $.alert.open("Success", "Successfully Configured Staff Welfare Fund Configuration.");
                //form clear
                staffWelfareFundConfigurationManager.clearform();
            }
            else {
                $.alert.open("Error", response.message);
            }
        });

    });
});
