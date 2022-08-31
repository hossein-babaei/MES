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

function showReport(id, reportType, reportTitle) {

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

    if (reportType == SystemReportType.DataSheet) {
        $.ajax({
            type: 'Post',
            url: '/Report/ShowReportDataSheet',
            data: report,
            dataType: 'json',
            beforeSend: function () {
                blockUserAction();
            },
            success: function (r) {
                $('body').append(`<div id="sheet-container" style="margin:0px;padding:0px;position:fixed;width:100%;height:100%;left: 0px;top: 0px; background: #fff; z-index: 2000; direction: ltr">
    <div style="text-align: center">
        <a id="save-sheet-btn" class="btn btn-success btn-sm" style="margin: 2px">${translate('Save Report')}</a>
        <button class="btn btn-danger btn-sm" style="margin: 2px 0" onclick="closeSheet()">${translate('Close Report')}</button>
    </div>
    <div id="luckysheet" style="margin:0px;padding:0px;position:absolute;width:100%;height:100%;left: 0px;top: 34px;"></div>
</div>`);

                luckysheet.create({
                    container: 'luckysheet', //luckysheet is the container id
                    title: reportTitle,
                    showinfobar: false,
                    plugins: ['chart'],
                    data: JSON.parse(r.SheetData)
                });

                //making excel file for download
                $('#save-sheet-btn').attr('href', window.URL.createObjectURL(new Blob([base64ToArrayBuffer(r.SheetBytes)], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })));
                $('#save-sheet-btn').attr('download', reportTitle);
                //
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                blockUserAction();
            }
        });
    }
}

function base64ToArrayBuffer(base64) {
    var binaryString = window.atob(base64);
    var binaryLen = binaryString.length;
    var bytes = new Uint8Array(binaryLen);
    for (var i = 0; i < binaryLen; i++) {
        var ascii = binaryString.charCodeAt(i);
        bytes[i] = ascii;
    }
    return bytes;
}

function closeSheet() {
    $('#sheet-container').remove();
}

$(document).ready(function () {
    if ($('.date-picker').length > 0) {
        initializeDateTimePicker(DateTimePickerType.date, '.date-picker', false);
    }
});