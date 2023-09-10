
$(document).ready(function () {
/* When user clicks the Icon */

	$(".nav-toggle").click(function() {
		$(this).toggleClass("active");
		$(".nav_main").toggleClass("open");
		$("body").toggleClass("nav_open");
		
	});

});


if((navigator.userAgent.match(/iPhone/i)) || (navigator.userAgent.match(/iPod/i)) || (navigator.userAgent.match(/iPad/i))) {
    $(".intervent_list ul li").click(function(){
        //we just need to attach a click event listener to provoke iPhone/iPod/iPad's hover event
        //strange
    });
	$(".partenaires_con ul li").click(function(){
        //we just need to attach a click event listener to provoke iPhone/iPod/iPad's hover event
        //strange
    });
}


if (document.documentElement.clientWidth < 768) {

(function($){
$(document).ready(function(){
$('.nav_main ul li').children('ul').toggle();
	$('.nav_main ul li.has-sub span').on('click', function(){
		$(this).removeAttr('href');
		var element = $(this).parent('li');
		if (element.hasClass('open')) {
			element.removeClass('open');
			element.find('li').removeClass('open');
			element.find('ul').slideUp(200);
		}
		else {
			element.addClass('open');
			element.children('ul').slideDown(200);
			element.siblings('li').children('ul').slideUp(200);
			element.siblings('li').removeClass('open');
			element.siblings('li').find('li').removeClass('open');
			element.siblings('li').find('ul').slideUp(200);
		}
	});
	
$(".nav_main ul li.has-sub ul li a, .nav_main ul li a").click(function() {
	$(".nav-toggle").removeClass("active");
	$(".nav_main").removeClass("open");
	$("body").removeClass("nav_open");
});

});
})(jQuery);


}

function showAlert(type, message) {
    toastr.clear();
    switch (type) {
        case "success":
            toastr.success(message, null, { "positionClass": "toast-top-center", "progressBar": true, });
            break;
        case "error":
            toastr.error(message, null, { "positionClass": "toast-top-center", "progressBar": true, });
            break;
        case "warning":
            toastr.warning(message, null, { "positionClass": "toast-top-center", "progressBar": true, });
            break;
        case "info":
            toastr.info(message, null, { "positionClass": "toast-top-center", "progressBar": true, });
            break;
        default:
            break;
    }
}

function SendComment() {
    if ($("#frmCommentDetails").valid()==true) {
        $.ajax({
            url: commentSendURL,
            method: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ "Name": $("#txtCommentName").val(), "JobTitle": $("#txtCommentJobTitle").val(), "Organisation": $("#txtCommentOrganisation").val(), "Comments": $("#txtCommentDetails").val(), "Source": commentType, "Title": reportContent, "Link": reportLink }),
            //dataType: 'json',
            success: function (data) {
                if (data == "True") {
                    showAlert("success", "Thanks for your comment/feedback.This will be sent to management instantly.");
                    $(".comment").val("");
                }
                else {
                    showAlert("warning", "Email sent failed.please check network connection");
                }
            },
            error: function () {

            }
        })
    }
    else {
        $("#frmCommentDetails").submit();
    }

}


$(document).ajaxStop(function () {
    hideLoading();
});
$(document).ajaxStart(function () {
    showLoading();
});

function showLoading()
{
    $("#loading").show();
}

function hideLoading() {
    $("#loading").hide();
}

function ValidateEmail(email) {
    var regex = /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    if (!regex.test(email)) {
        return false;
    } else {
        return true;
    }
}

$('body').on('keypress', '.allownumber', function (e) {   
    //if the letter is not digit then display error and don't type anything
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        //display error message       
        return false;
    }
});

function DataTableCommon(tableName, url, postData, dataObjectColumns, callback=undefined){
    $.fn.dataTable.ext.errMode = 'none';
    $('#' + tableName).dataTable({
        "oLanguage": {
            "sEmptyTable": "No data found!",
            oPaginate: {
                sFirst: 'First',
                sLast: 'Last',
                sPrevious: 'Previous',
                sNext: 'Next'
            }
        },
        "serverSide": true,
        "bFilter": false,
        "bInfo": false,
        "bLengthChange": false,
        "autoWidth": false,
        "pageLength": parseInt(15),
        "ordering": false,
        "conditionalPaging": true,
        "ajax": {
            "url": url,
            "type": "POST",
            "data": postData,
            "error": function (xhr, error, thrown) {
            },
            "dataSrc": function (response) {
                if (response.status === false) {
                    if (UnAuthorizedError === response.error) {
                        window.location.href = ROOTPath + '/Error/PermissionError';
                    }
                    else {
                        showAlert("error", response.error);
                    }
                }
                return response.data;
            }
        },
        destroy: true,
        "columns": dataObjectColumns,
        "fnInitComplete": function (oSettings, json) {
            //alert('DataTables has finished its initialisation.');
            if (callback !== undefined) {
                callback();
            }
        }
    });
}