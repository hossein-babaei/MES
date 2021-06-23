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
            format: 'H:m:s'
        });
    } else if (type == 'date') {
        $(selector).persianDatepicker({
            calendarType: calType,
            initialValueType: initialValType,
            initialValue: true,
            autoClose: true,
            minDate: new persianDate().unix(),
            timePicker: {
                enabled: false
            },
            format: 'YYYY/MM/DD',
            position: "auto",
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": false
                },
                text: {
                    btnNextText: '>',
                    btnPrevText: '<'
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
            minDate: new persianDate().unix(),
            timePicker: {
                enabled: false
            },
            format: 'YYYY/MM/DD',
            position: "auto",
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": false
                },
                text: {
                    btnNextText: '>',
                    btnPrevText: '<'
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
            minDate: new persianDate().unix(),
            timePicker: {
                enabled: true
            },
            format: 'YYYY/MM/DD - H:m:s',
            position: "auto",
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": false
                },
                text: {
                    btnNextText: '>',
                    btnPrevText: '<'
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
    }
});

function schedulerPlanFrequencyChange(t) {
    let value = $(t).val();
    if (value == 0) {
        $('#append2').html('');
    } else if (value == 1) {
        $('#append2').html($('#weekdays-content').html());
    } else {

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



$(document).ready(function () {
    initializeDateTimePicker('datetime', '.datetime-picker');
});