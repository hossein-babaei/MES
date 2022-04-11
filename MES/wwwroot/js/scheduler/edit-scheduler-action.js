var parameters = [];
var selectedPlans = [];

$('#ActionType').on('change', function () {
    var value = $(this).find('option:selected').data('int');
    if (value == SchedulerActionTypes.apiCall) {
        $('#append').html($('#parameter-input').html());
    } else {
        $('#append').html($('#query-string-input').html());
    }
});

function addToParameters() {
    var paramName = $('#param-name').val();
    var paramVal = $('#param-value').val();

    if ($.trim(paramName) == '') {
        $('#param-name').get(0).focus();
        return false;
    }

    if ($.trim(paramVal) == '') {
        $('#param-value').get(0).focus();
        return false;
    }

    paramName = paramName.replace(',', '');
    paramVal = paramVal.replace(',', '');

    paramName = paramName.replace('&', '');
    paramVal = paramVal.replace('&', '');

    paramName = paramName.replace('=', '');
    paramVal = paramVal.replace('=', '');

    var listTag = $('#append ul');

    if (parameters.length == 0) {
        listTag.html('');
    }

    let paramStr = paramName + '=' + paramVal;
    parameters.push(paramStr);
    $('#append #QueryString').val(parameters);
    $('#append h5 span').text(parameters.length);

    $('#append input:not(#QueryString)').val('');

    listTag.append('<li class="list-group-item text-center" data-param="' + paramStr + '"><div class="row"><div class="col"><strong>' + $('#param-name-translate').val() + ': </strong> ' + paramName + '</div><div class="col"><strong>' + $('#param-value-translate').val() + ': </strong> ' + paramVal + '</div><div class="col-auto"><button onclick="removeParam(this)" class="btn btn-danger btn-sm"><i class="fa fa-trash"></i></button></div></div></li>');

}

function removeParam(t) {
    var li = $(t).parents('li');
    li.remove();
    parameters = [];
    if ($('#append ul li').length > 0) {
        $('#append ul li').each(function () {
            parameters.push($(this).data('param'));
        });
    }
    $('#append #QueryString').val(parameters);
    $('#append h5 span').text(parameters.length);
    console.log($('#append #QueryString').val());

    if (parameters.length == 0) {
        $('#append ul').html('<li class="list-group-item">' + $('#no-param-translate').val() + '</li>');
    }
}

function onAdditionalData() {
    return {
        text: $('#SchedulerPlans').val(),
        selected: $('#SelectedPlansId').val()
    };
}

function onDataBound(e) {
    console.log(e);
}

function onChange(e) {
    $('#SchedulerPlans').data('kendoAutoComplete').value('');
}

function planSelected(e) {
    var DataItem = this.dataItem(e.item.index());
    var rowId = DataItem.RowId;
    var title = DataItem.Title;
    var frequency = DataItem.Frequency;
    var type = DataItem.Type;

    var frequncyTitle;
    switch (frequency) {
        case 0:
            frequncyTitle = $('#daily-translate').val();
            break;
        case 1:
            frequncyTitle = $('#weekly-translate').val();
            break;
        case 2:
            frequncyTitle = $('#monthly-translate').val();
            break;
        default:
            frequncyTitle = $('#daily-translate').val();
            break;
    }

    var typeTitle;
    if (type == 0)
        typeTitle = $('#one-time-translate').val();
    else
        typeTitle = $('#recurring-translate').val();

    if (selectedPlans.length == 0)
        $('#append-plan').html('<div class="row mt-3"></div>');

    selectedPlans.push(rowId);
    $('#SelectedPlansId').val(selectedPlans);

    $('#append-plan > div').append('<div class="col-auto"><div class="btn btn-secondary pointer" data-row-id="' + rowId + '" onclick="removePlan(this)">' + title + ' <span class="badge badge-light">' + typeTitle + '</span> <span class="badge badge-light">' + frequncyTitle + '</span></div></div>');
}

function removePlan(t) {
    var rowId = $(t).data('row-id');

    selectedPlans = arrayRemove(selectedPlans, rowId);
    $('#SelectedPlansId').val(selectedPlans);

    $(t).parent().fadeOut(200);
    setTimeout(function () {
        $(t).parent().remove();
    }, 201);
}

function submitForm() {
    var form = $('#edit-form');
    if (form.valid() == true) {
        if ($('#ActionType option:selected').data('int') == SchedulerActionTypes.apiCall) {
            if ($.trim(form.find('#BaseUrl').val()) == '') {
                form.find('#BaseUrl').get(0).focus();
                return false;
            }
        } else {
            if ($.trim(form.find('#QueryString').val()) == '') {
                form.find('#QueryString').get(0).focus();
                return false;
            }
        }
        form.submit();
    }
}

$(document).ready(function () {
    selectedPlans = $('#SelectedPlansId').val().split(',');

    var type = $('#ActionType option:selected').data('int');
    if (type == SchedulerActionTypes.apiCall) {
        $('#append').html($('#parameter-input').html());

        $('#parameter-input li').each(function () {
            parameters.push($(this).data('param'));
        });
    } else {
        $('#append').html($('#query-string-input').html());
    }
});