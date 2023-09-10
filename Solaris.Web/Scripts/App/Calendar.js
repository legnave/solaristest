var calendar;
document.addEventListener('DOMContentLoaded', function () {
    var events = [];
    var selectedEvent = null;
    FetchEventAndRenderCalendar();
});

$(document).ready(function () {
    $('body').on('click', '.fc-prev-button', function () {
        alert('prev is clicked, do something');
    });
    $('body').on('click', '.fc-next-button', function () {
        alert('prev is clicked, do something');
    });
});
function FetchEventAndRenderCalendar() {
    var isRequestFromDashboard = false;
    if (typeof isDashboard !== 'undefined') {
        isRequestFromDashboard = isDashboard;
    }

    events = [];
    //events.push({
    //    id: 'a',       
    //    title: 'Event 1',
    //    description: 'Event 1',
    //    start: '2020-09-02 10:00',
    //    end: '2020-09-02 11:00',
    //    //startTime: '10:00',
    //    //endTime: '11:00',
    //    allDay: false,
    //    //duedate: new Date(parseInt(v.ToDate.substr(6))),
    //    //ranges: [{ start: new Date(parseInt(v.FromDate.substr(6))), end: endDate }],
    //    //IsRepeatEveryYear: v.IsRepeatEveryYear,
    //    //IsRepeatEveryMonth: v.IsRepeatEveryMonth,
    //    fname: 'Chirag'
    //});
    //events.push({
    //    id: 'b',
    //    title: 'Event 2',
    //    description: 'Event 2',
    //    start: '2020-09-03 10:00',
    //    end: '2020-09-03 11:00',
    //    //startTime: '10:00',
    //    //endTime: '11:00',
    //    allDay: false,
    //    //duedate: new Date(parseInt(v.ToDate.substr(6))),
    //    //ranges: [{ start: new Date(parseInt(v.FromDate.substr(6))), end: endDate }],
    //    //IsRepeatEveryYear: v.IsRepeatEveryYear,
    //    //IsRepeatEveryMonth: v.IsRepeatEveryMonth,
    //    fname: 'Chirag -1'
    //});
    $.ajax({
        type: "POST",
        url: "/TeamDashboard/Appointments/Get",
        data: { LocalAuthorityCareID: lid, IsAll: IsAll },
        success: function (responce) {
            if (responce.status) {
                $.each(responce.data, function (i, v) {
                    var st = moment.utc(new Date(parseInt(v.Date.substr(6))));
                    var stdate = moment(st).add(moment(st).utcOffset(), 'm').utc().format()
                    events.push({
                        id: v.ID + "_" + v.Type + "_" + v.AppointmentTime,
                        title: v.Title,
                        start: stdate,
                        end: stdate,
                        duedate: stdate,
                        IsRepeatEveryYear: false,
                        IsRepeatEveryMonth: false,
                        allDay: false,
                        FullName: '',
                        color: getcolor(v.Type)
                    });
                });
                $("#Calender").html("");
                GenerateCalender(events);
            }
            else {
                showAlert("error", responce.message)
            }
        },
        error: function (error) {
        }
    });
    GenerateCalender(events);
}

function getcolor(etype) {
    if (etype == "1")
        return "#FC8212";
    else if (etype == "2")
        return "#299609";
    else if (etype == "3")
        return "#4B4B4B";
    else if (etype == "4")
        return "#E40613";
    else if (etype == "5")
        return "black";

}
function GenerateCalender(events) {
    var calendarEl = document.getElementById('Calender');
    calendar = new FullCalendar.Calendar(calendarEl, {
        plugins: ['interaction', 'dayGrid', 'timeGrid', 'list'],
        customButtons: {
            MonthlyView: {
                text: 'Monthly view',
                click: function () {

                }
            }
        },
        dateClick: function (info) {
            if (!IsAll)
                window.location.href = editUrl + "&appdate=" + info.dateStr;
        },
        header: {
            left: 'prev,MonthlyView,next, today',
            center: 'title',
            right: ''
        },
        defaultDate: new Date(),
        locale: 'en',
        timeZone: 'UTC',
        //timeFormat: 'h(:mm)a',
        navLinks: false, // can click day/week names to navigate views
        businessHours: true, // display business hours
        editable: false,
        selectable: true,
        eventSources: [events],
        eventClick: function (calEvent, jsEvent, view) {
            var id = calEvent.event.id.split('_')[0];
            ViewEvent(id);
        },
        eventRender: function (info, cell) {
            //console.log(info.el.querySelector('.fc-time').innerHTML);
            //info.el.querySelector('.fc-time').innerHTML=
            //console.log(info.event.id);
            var etype = info.event.id.split('_')[1];
            var imgPath = "";
            if (etype == "1")
                imgPath = "tick-orange.png";
            else if (etype == "2")
                imgPath = "tick-green.png";
            else if (etype == "3")
                imgPath = "cross-gray.png";
            else if (etype == "4")
                imgPath = "cross-red.png";
            else
                imgPath = "tick-orange.png";
            var appTime = info.event.id.split('_')[2];
            if ($(info.el).css("background-color") === "black") {
                $(info.el).css("background-color", "");
                $(info.el).css("border-color", "");
                $(info.el).css("background", "repeating-linear-gradient(45deg,#606dbc,#606dbc 10px,#465298 10px,#465298 20px)");
            }
            var thtml = info.el.querySelector('.fc-time').innerHTML;
            info.el.querySelector('.fc-time').innerHTML = '<i>' + appTime + '</i>'; //+ '<img style="width:20px;float:right" src="/Content/Images/' + imgPath + '">'
            info.el.querySelector('.fc-title').innerHTML = "<i>" + info.event.title + "</i>"
        }
    });
    calendar.render();
}

function GetData(id, actionID) {
    var data = {
        id: id,
        actionID: actionID
    };
    $.get(ROOTPath + "/Complience/Calendar/Get", data, function (response) {
        $("#CalenderModel").empty().html(response);
        var date = new Date();
        date.setDate(date.getDate());
        //$('#FromEventDate, #ToEventDate').datetimepicker({
        //    todayHighlight: true,
        //    keyboardNavigation: false,
        //    forceParse: false,
        //    calendarWeeks: true,
        //    autoclose: true,
        //    showMeridian: true,
        //    format: "mm/dd/yyyy",
        //    pickTime: false,
        //    startDate: date
        //});
        //$('#FromEventDate, #ToEventDate').datepicker({
        //    todayHighlight: true,
        //    keyboardNavigation: false,
        //    forceParse: false,
        //    calendarWeeks: true,
        //    autoclose: true,
        //    format: "mm/dd/yyyy",
        //    startDate: date
        //}).change(function (ev) {
        //    if ($(this).attr('id') === "FromEventDate");
        //    {
        //        //if (!$("#ToEventDate").val()) {
        //        $("#ToEventDate").val($(this).val());
        //        //}
        //    }
        //});
        //$(".select2").select2({
        //    width: "100%"
        //});
        //$('.i-checks').iCheck({ checkboxClass: 'icheckbox_square-orange' });
        //$("#panelDay").hide();

        //$("#FromEventDateHour").change(function () {
        //    if ($(this).val()) {
        //        var hour = parseInt($(this).val());
        //        if (hour === 12)
        //            hour = 1;
        //        else
        //            hour = hour + 1;
        //        $("#ToEventDateHour").val(hour);
        //        $("#ToEventDateHour").select2();
        //    }
        //});
        //$("#FromEventDateHourType").change(function () {
        //    if ($(this).val()) {
        //        $("#ToEventDateHourType").val($(this).val());
        //        $("#ToEventDateHourType").select2();
        //    }
        //});
        //$("#ToEventDate").on('change', function () {
        //    if ((Date.parse($("#ToEventDate").val()) < Date.parse($("#FromEventDate").val()))) {
        //        $("#spanToDate").show();
        //        $("#ToEventDate").val('');
        //    }
        //    else {
        //        $("#spanToDate").hide();
        //    }
        //});
        $('#IsRepeatDay').on('ifChanged', function (event) {
            if ($('#IsRepeatDay').is(":checked")) {
                $("#panelDay").show();
            }
            else {
                $("#IsMonday").iCheck('uncheck');
                $("#IsTuesday").iCheck('uncheck');
                $("#IsWednesday").iCheck('uncheck');
                $("#IsThursday").iCheck('uncheck');
                $("#IsFriday").iCheck('uncheck');
                $("#panelDay").hide();
            }
        });
        if ($('#IsRepeatDay').is(":checked")) {
            $("#panelDay").show();
        }
        else {
            $("#panelDay").hide();
        }
        $("#CalenderModel").modal("show");
    });
}

function ViewEvent(id) {

    window.location.href = editUrl + '&viewType=' + viewType + '&ID=' + id + '&IsAll=' + IsAll;
}

function EditEvent(id) {
    GetData(id, 2);
}

function DeleteEvent(id) {
    swal({
        title: "",
        text: "",
        type: "warning",
        showCancelButton: true,
        cancelButtonText: 'Cancel',
        confirmButtonColor: "#DD6B55",
        confirmButtonText: 'Ok',
        closeOnConfirm: true
    }, function () {
        $.ajax({
            type: "POST",
            url: ROOTPath + '/Complience/Calendar/Delete',
            data: { id: id },
            success: function (response) {
                if (response.Status) {
                    $("#CalenderModel").modal("hide");
                    //location.reload();                   
                    FetchEventAndRenderCalendar();
                    showAlert("success", response.Message);
                }
                else {
                    showAlert("error", response.Message);
                }
            },
            error: function (xhr, error, thrown) { }
        });

    });

}

function StartValidation() {
    if ($("#frmEvents").valid()) {
        return true;
    }
    else {
        return false;
    }
}

function onSaveCallback(response) {
    if (response.Status) {
        //location.reload();
        $("#CalenderModel").modal("hide");
        FetchEventAndRenderCalendar();
        showAlert("success", response.Message);
    }
    else {
        showAlert("error", response.Message);
    }
}



