class Report {
    constructor(id, parameters = []) {
        this.Id = id;
        this.Parameters = parameters;
    }

    pushParameter(params) {
        this.Parameters.push(params);
    }
}

class Parameter {
    constructor(id, value = '') {
        this.Id = id;
        this.Value = value;
    }
}

function showReport(id) {

    let report = new Report(id);

    $.each($('.param-id'), (i, v) => {
        let value,
            type = $(v).data('param-type');

        if (type == SystemReportParameterType.Lookup)
            value = $(v).prev().find('input[type=hidden]').val();
        else if (type == SystemReportParameterType.List) 
            value = $(v).prev().find('select').val();
        else 
            value = $(v).prev().find('input').val();

        report.pushParameter(new Parameter($(v).val(), value));
    });

    $.ajax({
        type: 'Post',
        url: '/Report/ShowReport',
        data: report,
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {

        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}

$(document).ready(function () {
    if ($('.date-picker').length > 0) {
        initializeDateTimePicker(DateTimePickerType.date, '.date-picker', false);
    }
});