function resetPassword(userId) {
    $('#reset-form input').val(userId);
    $('#reset-modal').modal('show');
}

function submitReset() {
    var userId = $('#reset-form input').val();
    $.ajax({
        type: 'POST',
        url: $('#reset-form').prop('action'),
        data: { 'id': userId },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            notify(r.msg, r.status);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
            $('#reset-modal').modal('hide');
        }
    });
}

function blockUser(userId) {
    $('#block-form input').val(userId);
    $('#block-modal').modal('show');
}