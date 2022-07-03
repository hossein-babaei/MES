//treeContainer is defined in globalSearch.js
//this file must import to document after globalSearch.js

let treeModel = treeContainer.data('model'),
    treeSource = treeContainer.data('source'),
    treeRouteParam = treeContainer.data('route-params');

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

    let draggable = false;
    if (treeContainer.find('table').data('draggable') == true)
        draggable = true;

    data = $.extend({}, data, { 'draggable': draggable });

    $.ajax({
        type: 'POST',
        url: treeSource,
        data: data,
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {
            treeContainer.html(r);
            if ($('.select2-multiple').length > 0) {
                $('.select2-multiple').select2(
                    {
                        width: '100%'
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

function switchDrag(onDragStart = '', onDrop = '', onDragOver = '') {
    let dragStatus = treeContainer.find('table').data('draggable'),
        tbl = treeContainer.find('table');
    if (dragStatus == false) {
        tbl.data('draggable', true);
        tbl.find('thead tr').prepend('<th width="15px"></th>');
        tbl.find('tbody tr').attr('draggable', true).attr('ondragstart', `${onDragStart == '' ? 'drag(event)' : onDragStart}`);
        tbl.find('tbody tr').prepend(`<td ondrop="${onDrop == '' ? 'drop(event)' : onDrop}" ondragover="${onDragOver == '' ? 'allowDrop(event)' : onDragOver}" style="width: 15px; background: repeating-linear-gradient(-45deg, white 6px, black 11px)"></td>`);
    } else {
        tbl.data('draggable', false);
        tbl.find('thead tr th:first-child').remove();
        tbl.find('tbody tr').attr('draggable', false).attr('ondragstart', '');
        tbl.find('tbody tr td:first-child').remove();
    }
}

function allowDrop(ev) {
    ev.preventDefault();
}

function drag(ev) {
    ev.dataTransfer.dropEffect = 'move';
    ev.dataTransfer.setData('text', ev.target.id);
}

function drop(ev) {
    ev.preventDefault();
    let id = ev.dataTransfer.getData('text');
    //var template = $(`#${data}`)[0].outerHTML;
    //$(`#${data}`).remove();
    //$(ev.target).parent()[0].outerHTML = template;

    $.ajax({
        type: 'POST',
        url: treeContainer.find('table').data('drag-url'),
        data: $.extend({}, treeRouteParam, {
            'cacheId': sessionStorage.getItem('serverCacheId'),
            'itemToMove': id.replace('nm-', ''),
            'itemToPaste': $(ev.target).parent().attr('id').replace('nm-', '')
        }),
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {
            treeContainer.html(r);
            if ($('.select2-multiple').length > 0) {
                $('.select2-multiple').select2(
                    {
                        width: '100%',
                        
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

function submitTreeCrud(formId) {
    if ($(formId).data('valid') == 1) {
        if ($(formId).valid() == true) {
            preloader();
            sessionStorage.setItem('serverCacheId', new Date().getTime());
            $(formId).submit();
        }
    }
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