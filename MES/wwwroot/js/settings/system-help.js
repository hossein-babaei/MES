CKEDITOR.replace('Content', {
    customConfig: '/lib/ckeditor/Config.js'
});

function getHelpHistory(id) {
    preloader();
    $.get('/Settings/GetHelpHistory', { 'id': id }, function (r) {
        $('#history-modal').html(r);
    }, 'html').then(function () {
        $('#history-modal').modal('show');
        preloader();
    });
}