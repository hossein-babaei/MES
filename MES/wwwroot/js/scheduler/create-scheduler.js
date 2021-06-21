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

$(document).ready(function () {
    initializeDateTimePicker('datetime', '.datetime-picker');
});