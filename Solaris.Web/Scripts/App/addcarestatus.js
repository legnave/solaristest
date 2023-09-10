function SetPrimaryOutComes(e) {
    //$(e).toggleClass("greenbackground");
    $(e).find('input[type=checkbox]').prop('checked', false);

    var updatedValue = 0;
    if ($(e).find('i').hasClass("fa-times")) {
        $(e).find('i').removeClass('fa-times');
        $(e).find('i').addClass('fa-check');
        updatedValue = 1;
    }
    else {
        $(e).find('i').removeClass("fa-check");
        $(e).find('i').addClass("fa-times");
        updatedValue = 0;
    }
    //if($(e).hasClass('greenbackground'))
    //{
    //    updatedValue=1;
    //}
    //else
    //{
    //    updatedValue=0;
    //}
    $.ajax({
        type: "GET",
        url: updateoutcomeurl,
        data: { LocalAuthorityCareID: localAuthorityCareID, UpdateTypes: e, UpdatedValue: updatedValue },
        cache: false,
        success: function (responce) {
            if (responce.status) {
                showAlert("success", responce.message);
            }
            else {
                showAlert("error", responce.message);
            }
        }
    });
}