function changeLogPageSize(tag) {
    window.location.replace(`${pathName}?pageNumber=1&pageSize=${$(tag).val()}`);
}

function showDetail(id) {
    $.ajax({
        type: 'POST',
        url: '/LogMonitor/LogDetail',
        data: { 'id': id },
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {
            $('#detail-modal').html(r);
            $('#detail-modal').modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}

function filterChanged(tag) {
    const tags = $('#detail-modal .fa-times').parents('tr');

    if ($(tag).is(":checked"))
        tags.fadeOut();
    else
        tags.fadeIn();
}

function logSearch() {

}