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
    var form = $('#create-form');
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



$(document).ready(function () {
    initializeDateTimePicker(DateTimePickerType.time, '.time-picker');
    initializeDateTimePicker(DateTimePickerType.date, '.date-picker');
    initializeDateTimePicker(DateTimePickerType.nullableDate, '.nullable-date-picker');
});