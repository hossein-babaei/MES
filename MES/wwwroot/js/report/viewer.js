$(document).ready(function () {
    if ($('.date-picker').length > 0) {
        initializeDateTimePicker(DateTimePickerType.date, '.date-picker', false);
    }
});