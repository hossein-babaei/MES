//This file must be imported after the advanced search

// usable types => text, bool, enum, date, number as InlineEditDataType in enum.js

// -> enum type td must have [data-enum-name] attr
// -> number type can has [data-step, data-min, data-max] attr

const ctxmenu = $('.ctxmenu'),
    editableTdObj = $('table.sortable td.editable');

function saveInlineEditToServer(rowId, colName, value) {
    const dataSource = $('body').data('search-source');

    let data = {};
    if (dataSource == 'db')
        data = {
            'RowId': rowId,
            'Column': colName,
            'Value': value
        }
    else
        data = {
            'RowId': rowId,
            'Column': colName,
            'Value': value,
            'CacheId': $('input[name=CacheId]').val()
        }

    $.ajax({
        type: 'POST',
        url: `/InlineEdit/${$(`#${currentTableId}`).data('model')}`,
        data: data,
        dataType: 'json',
        success: function (r) {
            console.log('edit completed.');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        }
    });
}

//revert all changes that made to the TD
function discardInlineEditChanges(li) {
    const td = $($(li).parents('.ctxmenu').data('event')),
        type = td.data('input-type'),
        initialValue = td.data('initial-val'),
        colName = td.data('col-name');

    if (type == InlineEditDataType.enum) {
        td.text(td.data('initial-text'));
        td.data('text', '');
    } else 
        td.text(initialValue);

    td.data('val', '');
    td.removeClass('edited');

    saveInlineEditToServer(td.parent().data('row-id'), colName, initialValue);
}

//cancel edit TD and removes input/select
function cancelInlineEdit(t) {
    const td = $(t).parents('td');
    const type = td.data('input-type'),
        initialValue = td.data('initial-val'),
        newValue = td.data('val');

    if (type == InlineEditDataType.enum) {
        if (newValue != '')
            td.text(td.data('text'));
        else
            td.text(td.data('initial-text'));
    } else {
        if (newValue != '')
            td.text(newValue);
        else
            td.text(initialValue);
    }

    if (type == InlineEditDataType.number) {
        let thisTdIndex = 0,
            colName = td.data('col-name'),
            thisTdNeighbor = td.parents('tr').find('td');

        $.each(thisTdNeighbor, function (i, v) {
            if ($(v).data('col-name') == colName)
                thisTdIndex = i;
        });

        let thisTdTh = td.parents('table').find('thead th')[thisTdIndex];
        $(thisTdTh).css('min-width', 'unset');
    }

    $(t).remove();
}

//save changes on TD
function saveInlineEdit(t) {
    const td = $(t).parents('td');
    const type = td.data('input-type'),
        initialValue = td.data('initial-val'),
        colName = td.data('col-name')

    let newVal = '',
        isValid = true;
    if (type == InlineEditDataType.text || type == InlineEditDataType.date) {
        newVal = td.find('input').val();
        newVal = $.trim(newVal);
        if (newVal == '' && (initialValue != '---' && initialValue != '')) {
            isValid = false;
            notify(translate('Form validation was failed. Please review your information.'), 'error');
        } else {
            if (!td.hasClass('edited'))
                if (newVal != initialValue)
                    td.addClass('edited');

            if (td.hasClass('edited') && newVal == initialValue)
                td.removeClass('edited');

            td.data('val', newVal);
            td.text(newVal);
        }
    } else if (type == InlineEditDataType.enum) {

        let selectTag = td.find('select');
        newVal = selectTag.val();
        if (!td.hasClass('edited'))
            if (newVal != initialValue)
                td.addClass('edited');

        if (td.hasClass('edited') && newVal == initialValue)
            td.removeClass('edited');

        td.data('val', newVal);
        td.data('text', selectTag.find('option:selected').text());
        td.text(selectTag.find('option:selected').text());

    } else if (type == InlineEditDataType.bool) {
        newVal = 'false';
        if (td.find('input').prop('checked'))
            newVal = 'true';

        if (!td.hasClass('edited'))
            if (newVal != initialValue)
                td.addClass('edited');

        if (td.hasClass('edited') && newVal == initialValue)
            td.removeClass('edited');

        td.data('val', newVal);
        td.text(newVal);
    } else { //number

        newVal = td.find('input').val();
        newVal = $.trim(newVal);

        var regex = /^[0-9]+$/;
        if (!newVal.match(regex)) {
            isValid = false;
            notify(translate('Form validation was failed. Please review your information.'), 'error');
        } else {
            if (!td.hasClass('edited'))
                if (newVal != initialValue)
                    td.addClass('edited');

            if (td.hasClass('edited') && newVal == initialValue)
                td.removeClass('edited');

            td.data('val', newVal);
            td.text(newVal);

            let thisTdIndex = 0,
                colName = td.data('col-name'),
                thisTdNeighbor = td.parents('tr').find('td');

            $.each(thisTdNeighbor, function (i, v) {
                if ($(v).data('col-name') == colName)
                    thisTdIndex = i;
            });

            let thisTdTh = td.parents('table').find('thead th')[thisTdIndex];
            $(thisTdTh).css('min-width', 'unset');
        }
    }

    if (initialValue != newVal && isValid)
        saveInlineEditToServer(td.parent().data('row-id'), colName, td.data('val'));

    $(t).parents('td-input-container').remove();

    return isValid;
}

function makeTdEditable(td) {
    let tag = $(td);
    const type = tag.data('input-type'),
        initialValue = tag.data('initial-val'),
        newValue = tag.data('val');

    let v = '';
    if (newValue == '')
        v = initialValue;
    else
        v = newValue;

    if (type == InlineEditDataType.text) {

        tag.append('<div class="td-input-container">' +
            '<input class="td-input" type="text" value="' + v + '" />' +
            '<span class="fa fa-save" onclick="saveInlineEdit(this)"></span>' +
            '<span class="fa fa-times" onclick="cancelInlineEdit(this)"></span>' +
            '</div>');

        tag.find('input').focus();
        tag.find('input[type=text]').select();
    } else if (type == InlineEditDataType.enum) {
        //getting enum values and making select tag
        const enumName = tag.data('enum-name');
        $.post('/get-enum-values', { 'enumName': enumName }, function (r) {
            optTag = '';
            $.each(r, function (i, v2) {
                if (v == v2.Value)
                    optTag += `<option value="${v2.Value}" selected="selected">${v2.Name}</option>`;
                else
                    optTag += `<option value="${v2.Value}">${v2.Name}</option>`;
            });
            let select = '<div class="td-input-container">' +
                '<select class="td-input">' + optTag + '</select>' +
                '<span class="fa fa-save" onclick="saveInlineEdit(this)"></span>' +
                '<span class="fa fa-times" onclick="cancelInlineEdit(this)"></span>' +
                '</div>';

            tag.append(select);
            tag.find('select').focus();
        }, 'json');

    } else if (type == InlineEditDataType.date) {

        tag.append('<div class="td-input-container">' +
            '<input class="td-input date-picker" readonly type="text" value="' + v + '" />' +
            '<span class="fa fa-save" onclick="saveInlineEdit(this)"></span>' +
            '<span class="fa fa-times" onclick="cancelInlineEdit(this)"></span>' +
            '</div>');

        let calType = 'persian';
        let initialValType = 'persian';
        if (isRtl == 0) {
            calType = 'gregorian';
            initialValType = 'gregorian';
        }

        $('.date-picker').persianDatepicker({
            calendarType: calType,
            initialValueType: initialValType,
            initialValue: true,
            autoClose: true,
            timePicker: {
                enabled: false
            },
            format: 'YYYY/MM/DD',
            position: "auto",
            navigator: {
                enabled: true,
                scroll: {
                    "enabled": false
                }
            },
            toolbox: {
                calendarSwitch: {
                    enabled: false
                }
            }
        });

        tag.find('input').focus();
    } else if (type == InlineEditDataType.bool) {
        let checked = '';
        if (v == 'true')
            checked = 'checked';

        tag.append('<div class="td-input-container">' +
            '<input class="form-check-input mt-2 mr-0 ml-0" type="checkbox" ' + checked + ' />' +
            '<span class="fa fa-save" onclick="saveInlineEdit(this)"></span>' +
            '<span class="fa fa-times" onclick="cancelInlineEdit(this)"></span>' +
            '</div>');

        tag.find('input').focus();
    } else {//number

        let thisTdIndex = 0,
            colName = tag.data('col-name'),
            thisTdNeighbor = tag.parents('tr').find('td');

        $.each(thisTdNeighbor, function (i, v) {
            if ($(v).data('col-name') == colName)
                thisTdIndex = i;
        });

        let thisTdTh = tag.parents('table').find('thead th')[thisTdIndex];
        $(thisTdTh).css( 'min-width','130px');

        const step = tag.data('step'),
            min = tag.data('min'),
            max = tag.data('max');

        let finalStep = 1,
            finalMin = 0,
            finalMax = '';

        if (step != '' && step != undefined)
            finalStep = step;

        if (min != '' && step != undefined)
            finalMin = min;

        if (max != '' && step != undefined)
            finalMax = max;

        tag.append('<div class="td-input-container">' +
            '<input class="td-input" type="number" value="' + v + '" step="' + finalStep + '" min="' + finalMin + '" max="' + finalMax + '" />' +
            '<span class="fa fa-save" onclick="saveInlineEdit(this)"></span>' +
            '<span class="fa fa-times" onclick="cancelInlineEdit(this)"></span>' +
            '</div>');

        tag.find('input').focus();
    }
}

function makeTdEditableByCtxMenu(li) {
    const td = $(li).parents('.ctxmenu').data('event');
    //save and close current opened inline edit input
    let currentOpenInput = $('.td-input-container'),
        isValid = true;

    if (currentOpenInput.length > 0)
        isValid = saveInlineEdit(currentOpenInput);

    if (isValid)
        makeTdEditable(td);
}

//bind click event to editable td on sortable tables
$(document).on('click', 'table.sortable td.editable', function (e) {

    isValid = true;
    //save and close current opened inline edit input
    let currentOpenInput = $('.td-input-container');
    //if this td has not open input
    if ($(this).find('.td-input-container').length == 0) {
        if (currentOpenInput.length > 0)
            isValid = saveInlineEdit(currentOpenInput);

        if (isValid)
            makeTdEditable(this);
    }
});

//bind keydown event for (tab) and (enter) on editable td
$(document).on('keydown', 'table.sortable td.editable', function (e) {
    if (e.keyCode == 9 || e.keyCode == 13) {

        let nextEditableTd = $(e.target).parents('td').nextAll('td.editable');

        if (nextEditableTd.length > 0)
            $(nextEditableTd[0]).click();
        else {
            nextTr = $(e.target).parents('tr').next();
            nextEditableTd = $(nextTr.find('td.editable')[0]).click();
        }
        return false;
    }
});

//bind custom context menu on right click for editable td
document.querySelectorAll('table.sortable td.editable').forEach(a => a.addEventListener('contextmenu', onContextMenu, false));

//custom context menu handler
function onContextMenu(e) {
    e.preventDefault()
    e.stopPropagation() //important!!
    //move element
    ctxmenu.css('top', e.y + 'px').css('left', e.x + 'px');
    //save event to context menu
    ctxmenu.data('event', e.target);
    ctxmenu.find('ul').html('<li class="menu-item" onclick="makeTdEditableByCtxMenu(this)"><span>' + translate('Edit') + '</span></li>');
    if ($(e.target).hasClass('edited'))
        ctxmenu.find('ul').append('<li class="menu-item" onclick="discardInlineEditChanges(this)"><span>' + translate('Discard Changes') + '</span></li>');

    //alert($(e.target).text() + ' clicked!');
    //show element
    ctxmenu.addClass('show');
}

//close custom right click context on document click
$(document).on('click', function (e) {
    ctxmenu.removeClass('show');
});