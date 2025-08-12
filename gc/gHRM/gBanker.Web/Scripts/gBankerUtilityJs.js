

function gHRMDatePicker(controlid) {
    if (controlid == null) {
        return;
    }
    $("#" + controlid).datepicker(
           {
               dateFormat: "dd-M-yy",
               showAnim: "scale",
           });
}


validateEmail: function (mail) {
    var emailRegex = /^[\w.-]+@[\w.-]+\.\w{2,}$/;
    if (emailRegex.test(mail)) {
        return true;
    }
    $.alert.open("You have entered an invalid email address!");
    return false;
}
