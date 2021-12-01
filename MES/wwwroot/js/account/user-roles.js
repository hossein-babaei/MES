function setRole(t) {
    const selectedOption = $(t).val();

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

$(document).ready(function () {
    $('#role-select').select2({
        width: '100%',
        theme: 'bootstrap'
    });
});