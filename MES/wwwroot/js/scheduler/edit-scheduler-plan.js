function initializeDateTimePicker(type, selector) {
    let calType = 'persian';
    let initialValType = 'persian';
    if (isRtl == 0) {
        calType = 'gregorian';
        initialValType = 'gregorian';
    }

    if (type == 'time') {
        $(selector).persianDatepicker({
            calendarType: calType,
            initialValueType: initialValType,
            initialValue: true,
            onlyTimePicker: true,
            autoClose: true,
            position: "auto",
            format: 'H:m',
            timePicker: {
                second: {
                    enabled: false
                }
            }
        });
    } else if (type == 'date') {
        $(selector).persianDatepicker({
            calendarType: calType,
            initialValueType: initialValType,
            initialValue: true,
            autoClose: true,
            minDate: new persianDate().unix() * 1000,
            timePicker: {
                enabled: false
            },
            format: 'YYYY/MM/DD',
            position: "auto",
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": false
                }
            },
            toolbox: {
                calendarSwitch: {
                    enabled: false
                }
            }
        });
    } else if (type == 'nullable-date') {
        $(selector).persianDatepicker({
            calendarType: calType,
            initialValue: false,
            autoClose: true,
            minDate: new persianDate().unix() * 1000,
            timePicker: {
                enabled: false
            },
            format: 'YYYY/MM/DD',
            position: "auto",
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": false
                }
            },
            toolbox: {
                calendarSwitch: {
                    enabled: false
                }
            }
        });
    } else {
        $(selector).persianDatepicker({
            calendarType: calType,
            initialValueType: initialValType,
            initialValue: true,
            autoClose: true,
            minDate: new persianDate().unix() * 1000,
            timePicker: {
                enabled: true
            },
            format: 'YYYY/MM/DD - H:m:s',
            position: "auto",
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": false
                }
            },
            toolbox: {
                calendarSwitch: {
                    enabled: false
                }
            }
        });
    }
}

$('#type-select').change(function () {
    let value = $(this).val();
    if (value == 0) {
        $('#append1').html($('#one-time-picker-input').html());
        initializeDateTimePicker('datetime', '.datetime-picker');
    } else {
        $('#append1').html($('#recurring-type-content').html());
        initializeDateTimePicker('time', '.time-picker');
        initializeDateTimePicker('date', '.date-picker');
        initializeDateTimePicker('nullable-date', '.nullable-date-picker');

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
            initializeDateTimePicker('time', '.time-picker');
        } else {
            $('#append3').html($('#occurs-every-daily-content').html());
            initializeDateTimePicker('time', '.time-picker');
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
        initializeDateTimePicker('time', '.time-picker');
    } else {
        $('#append3').html($('#occurs-every-daily-content').html());
        initializeDateTimePicker('time', '.time-picker');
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



$(document).ready(function () {
    var type = $('#type-select').val();
    if (type == 0) {
        $('#append1').html($('#one-time-picker-input').html());
        initializeDateTimePicker('datetime', '.datetime-picker');
    } else {
        $('#append1').html($('#recurring-type-content').html());
        initializeDateTimePicker('time', '.time-picker');
        initializeDateTimePicker('date', '.date-picker');
        initializeDateTimePicker('nullable-date', '.nullable-date-picker');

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
            initializeDateTimePicker('time', '.time-picker');
        } else {
            $('#append3').html($('#occurs-every-daily-content').html());
            initializeDateTimePicker('time', '.time-picker');
        }
    }
});