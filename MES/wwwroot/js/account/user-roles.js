function setRole(t) {
    const selectedOption = $(t).val();
    alert($(t).data('user-id'));
    if (selectedOption == 0) 
        return false;

    $.ajax({
        type: 'POST',
        url: '/Account/SetRoleToUser',
        data: { 'roleId': selectedOption, 'userId': $(t).data('user-id') },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#append').html(r);
            $(t).find('[value="' + selectedOption +'"]').remove();
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function removeRole(roleId, roleName) {
    $.ajax({
        type: 'POST',
        url: '/Account/RemoveRoleFromUser',
        data: { 'roleId': selectedOption, 'userId': $(t).data('user-id') },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#append').html(r);
            $('#role-select').append(`<option value="${roleId}">${roleName}</option>`);
            sortSelect($('#role-select'));
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function sortSelect(selElem) {
    var tmpAry = new Array();
    for (var i = 0; i < selElem.options.length; i++) {
        tmpAry[i] = new Array();
        tmpAry[i][0] = selElem.options[i].text;
        tmpAry[i][1] = selElem.options[i].value;
    }
    tmpAry.sort();
    while (selElem.options.length > 0) {
        selElem.options[0] = null;
    }
    for (var i = 0; i < tmpAry.length; i++) {
        var op = new Option(tmpAry[i][0], tmpAry[i][1]);
        selElem.options[i] = op;
    }
    return;
}

$(document).ready(function () {
    $('#role-select').select2({
        width: '100%',
        theme: 'bootstrap'
    });
});