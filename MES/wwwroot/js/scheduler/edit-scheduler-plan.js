var selectedActions = [];

$('#type-select').change(function () {
    let value = $(this).val();
    if (value == 0) {
        $('#append1').html($('#one-time-picker-input').html());
        initializeDateTimePicker(DateTimePickerType.date, '.date-picker');
        initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
    } else {
        $('#append1').html($('#recurring-type-content').html());
        initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
        initializeDateTimePicker(DateTimePickerType.date, '.date-picker');
        initializeDateTimePicker(DateTimePickerType.nullableDate, '.nullable-date-picker');

        var frequency = $('#Frequency').val();
        if (frequency == 0) {
            $('#append2').html($('#daily-recurs').html());
        } else if (frequency == 1) {
            $('#append2').html($('#weekdays-content').html());
        } else {
            $('#append2').html($('#monthly-content').html());
        }

        var dailyFrequenceType = $('#DailyFrequenceType').val();
        if (dailyFrequenceType == 0) {
            $('#append3').html($('#occurs-once-daily-content').html());
            initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
        } else {
            $('#append3').html($('#occurs-every-daily-content').html());
            initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
        }
    }
});

function schedulerPlanFrequencyChange(t) {
    let value = $(t).val();
    if (value == 0) {
        $('#append2').html($('#daily-recurs').html());
    } else if (value == 1) {
        $('#append2').html($('#weekdays-content').html());
    } else {
        $('#append2').html($('#monthly-content').html());
    }
}

function dailyFrequenceTypeChange(t) {
    let value = $(t).val();
    if (value == 0) {
        $('#append3').html($('#occurs-once-daily-content').html());
        initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
    } else {
        $('#append3').html($('#occurs-every-daily-content').html());
        initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
    }
}

function submitForm() {
    var form = $('#edit-form');
    if (form.valid() == true) {

        let type = form.find('#type-select').val();
        if (type == 1 && form.find('#Frequency').val() == 1) {

            var selectedWeekdays = [];
            form.find('input[name=Weekday]:checked').each(function () {
                selectedWeekdays.push(this.value);
            });

            //if (selectedWeekdays.length == 0) {
            //    notify($('#weekdays-not-selected-msg').val(), 'error');
            //}

            form.find('#Weekdays').val(selectedWeekdays);
        }

        preloader();
        form.submit();
    }
}

function onAdditionalData() {
    return {
        text: $('#SchedulerActions').val(),
        selected: $('#SelectedActionIds').val()
    };
}

function onDataBound(e) {
    console.log(e);
}

function onChange(e) {
    $('#SchedulerActions').data('kendoAutoComplete').value('');
}

function actionSelected(e) {
    var DataItem = this.dataItem(e.item.index());
    var rowId = DataItem.RowId;
    var title = DataItem.ActionName;
    var status = DataItem.IsActive;
    var type = DataItem.ActionType;

    var typeTitle;
    if (type == 0)
        typeTitle = $('#api-call-translate').val();
    else
        typeTitle = $('#execute-query-translate').val();

    var statusTitle;
    if (status)
        statusTitle = $('#active-translate').val();
    else
        statusTitle = $('#inactive-translate').val();

    if (selectedActions.length == 0)
        $('#append-action').html('<div class="row mt-3"></div>');

    selectedActions.push(rowId);
    $('#SelectedActionIds').val(selectedActions);

    $('#append-action > div').append('<div class="col-auto"><div class="btn btn-secondary pointer" data-row-id="' + rowId + '" onclick="removePlan(this)">' + title + ' <span class="badge badge-light">' + typeTitle + '</span> <span class="badge badge-light">' + statusTitle + '</span></div></div>');
}

function removePlan(t) {
    var rowId = $(t).data('row-id');

    selectedActions = arrayRemove(selectedActions, rowId);
    $('#SelectedActionIds').val(selectedActions);

    $(t).parent().fadeOut(200);
    setTimeout(function () {
        $(t).parent().remove();
    }, 201);
}

$(document).ready(function () {
    selectedActions = $('#SelectedActionIds').val().split(',');

    var type = $('#type-select option:selected').data('int');
    if (type == SchedulerPlanTypes.oneTime) {
        $('#append1').html($('#one-time-picker-input').html());
        initializeDateTimePicker(DateTimePickerType.date, '.date-picker');
        initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
    } else {
        $('#append1').html($('#recurring-type-content').html());
        initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
        initializeDateTimePicker(DateTimePickerType.date, '.date-picker');
        initializeDateTimePicker(DateTimePickerType.nullableDate, '.nullable-date-picker');

        var frequency = $('#Frequency option:selected').data('int');
        if (frequency == SchedulerPlanFrequency.daily) {
            $('#append2').html($('#daily-recurs').html());
        } else if (frequency == SchedulerPlanFrequency.weekly) {
            $('#append2').html($('#weekdays-content').html());
        } else {
            $('#append2').html($('#monthly-content').html());
        }

        var dailyFrequenceType = $('#DailyFrequenceType option:selected').data('int')
        if (dailyFrequenceType == SchedulerPlanDailyFrequence.occursOnce) {
            $('#append3').html($('#occurs-once-daily-content').html());
            initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
        } else {
            $('#append3').html($('#occurs-every-daily-content').html());
            initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
        }
    }
});

//function getActions(t) {
//    preloader();
//    var rowId = $(t).data('row-id');
//    $.get($('#get-actions-url').val(), { 'rowId': rowId }, function (r) {
//        $('#actions-modal #append-section').html('<div class="row"></div>');
//        $.each(r, function (i, v) {
//            $('#actions-modal #append-section .row').append('<div class="col-auto mb-3"><div class="btn btn-secondary">' + v.name + ' <span class="badge badge-light">' + v.type + '</span> <span class="badge badge-light">' + v.status + '</span></div></div>');
//        });
//    }, 'json').then(function () {
//        preloader();
//        $('#actions-modal').modal('show');
//    });
//}