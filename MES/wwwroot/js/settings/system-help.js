CKEDITOR.replace('Content', {
    customConfig: '/lib/ckeditor/Config.js'
});

CKEDITOR.instances['Content'].setData($('#last-content').val());

function showContent(t) {
    CKEDITOR.instances['Content'].setData($(t).data('content'));
}

function getHelpHistory(id) {
    preloader();
    $.get('/Settings/GetHelpHistory', { 'id': id }, function (r) {
        $('#history-modal').html(r);
    }, 'html').then(function () {
        $('#history-modal').modal('show');
        preloader();
    });
}