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

function removeFunc(id) {
    deleteForm.attr('action', $('delete-url').val());
    deleteForm.find('input[name=id]').val(id);
    $('#delete-modal').modal('show');
}

function resetFilter() {
    $('form.k-filter-menu button[type="reset"]').trigger('click');
}