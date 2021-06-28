var parameters = [];
var selectedPlans = [];

$('#ActionType').on('change', function () {
    var value = $(this).val();
    if (value == 0) {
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

    var listTag = $('#append ul');

    if (parameters.length == 0) {
        listTag.html('');
    }

    let paramStr = paramName + '=' + paramVal;
    parameters.push(paramStr);
    $('#append #QueryString').val(parameters);
    $('#append h5 span').text(parameters.length);

    $('#append input').val('');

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
        selected: selectedPlans.serializeArray()
    };
}

function onDataBound(e) {
    console.log(e);
}

function planSelected(e) {
    var DataItem = this.dataItem(e.item.index());
}