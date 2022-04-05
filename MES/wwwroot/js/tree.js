let treeContrainer = $('#tree-container'),
    treeModel = treeContrainer.data('model'),
    treeSource = treeContrainer.data('source'),
    treeRouteParam = treeContrainer.data('route-params');

function handleCheckbox(tag) {
    const isChecked = $(tag).is(':checked'),
        value = $(tag).val();
    getTree(0, -1, true, value, isChecked);
}

function getTree(itemId = 0, level = -1, isCheckbox = false, checkboxValue = -1, isChecked = false) {
    let data = $.extend({}, treeRouteParam, { 'cacheId': sessionStorage.getItem('serverCacheId') });

    if (itemId > 0)
        data = $.extend({}, data, { 'itemId': itemId });

    if (level >= 0)
        data = $.extend({}, data, { 'level': level });

    if (isCheckbox)
        data = $.extend({}, data, { 'itemId': checkboxValue, 'isChecked': isChecked });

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
            if ($('.select2-multiple').length > 0) {
                $('.select2-multiple').select2(
                    {
                        width: '100%',
                        theme: 'bootstrap'
                    }
                );
                $('.select2-multiple').on('select2:opening', function (e) {
                    try {
                        setPreviouslySelected(e.target);
                    } catch (err) {
                        console.log(err);
                    }
                });
            }
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}

//select table row on click
$(document).on('click', 'tbody td', (e) => {
    if (!$(e.target).hasClass('toggle-tree')) {
        $(e.target).parents('tbody').find('tr').removeClass('active');
        $(e.target).parents('tr').addClass('active');
    }
});

//unselect table row on click other page elements
$(document).on('click', (e) => {
    let selectedTr = $('table tbody tr.active');
    if (selectedTr.length > 0) {
        if ($(e.target).parents('table').length == 0)
            selectedTr.removeClass('active');
    }
});

$(document).ready(function () {
    //making tree server cacheId for every tab
    if (sessionStorage.getItem('serverCacheId') == null)
        sessionStorage.setItem('serverCacheId', new Date().getTime());

    getTree();
});