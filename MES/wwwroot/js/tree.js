let treeContrainer = $('#tree-container'),
    treeModel = treeContrainer.data('model'),
    treeSource = treeContrainer.data('source'),
    treeRouteParam = treeContrainer.data('route-params');

function getTree(parentId = 0, level = 0) {
    let data = $.extend(treeRouteParam, { 'cacheId': sessionStorage.getItem('serverCacheId')});

    if (parentId > 0)
        data = $.extend(treeRouteParam, { 'parentId': parentId });

    if (level > 0)
        data = $.extend(treeRouteParam, { 'level': level });

    $.ajax({
        type: 'POST',
        url: treeSource,
        data: data,
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {
            treeContrainer.html(r);
            if ($('.select2-multiple').length > 0)
                $('.select2-multiple').select2(
                    {
                        width: '100%',
                        theme: 'bootstrap'
                    }
                );
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}

$(document).on('click', 'tbody td', () => {
    $(this).parents('tbody td').removeClass('active');
    $(this).parents('tr').addClass('active');
})

$(document).ready(function () {
    //making tree server cacheId for every tab
    if (sessionStorage.getItem('serverCacheId') == null) 
        sessionStorage.setItem('serverCacheId', new Date().getTime());

    getTree();
});