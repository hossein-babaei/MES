const ascIcon = '<i class="text-primary fa fa-long-arrow-up sort-icon"></i>',
    descIcon = '<i class="text-primary fa fa-long-arrow-down sort-icon"></i>',
    ctxmenu = $('.ctxmenu'),
    editableTdObj = $('table.sortable td.editable'),
    editableInput = '<div class="td-input-container">' +
        '<input class="td-input" type="text" />' +
        '<span class="fa fa-save" onclick="saveInlineEdit(this)"></span>' +
        '<span class="fa fa-times" onclick="cancelInlineEdit(this)"></span>' +
        '</div>';

let searchModal, activeModalCount = 0, zIndex = 1050, lastSortColumn = '', currentTableId = '', tableCacheName = '';

$('#edit-condition-modal').on('show.bs.modal', function (event) {
    $(this).css('z-index', zIndex);
    zIndex++;
});

$('#edit-condition-modal').on('hidden.bs.modal', function (event) {
    zIndex--;
});

function closeSearchModal() {
    searchModal.modal('hide');
}

function resetAdvancedSearch() {
    $(searchModal).modal('hide');

    let inputData = $(`#${currentTableId}`).next().val(),
        localStorageCacheInput = '';

    //extracting readonly conditions (They should not be removed)
    if (inputData != '') {
        let inputArr = inputData.split(';;;'),
            readOnlyInputs = [];

        $.each(inputArr, function (i, v) {
            let searchStrArray = v.split('&');
            let conditionType = searchStrArray[1].split('=')[1];
            if (conditionType == 'readonly')
                readOnlyInputs.push(v);
        });

        if (readOnlyInputs.length > 0) {
            readOnlyInputsStr = readOnlyInputs.join(';;;')
            $(`#${currentTableId}`).next().val(readOnlyInputsStr);
            localStorageCacheInput = readOnlyInputsStr;
        }
    }

    //updating local storage cache with new input
    let cache = getLocalStorageValueWithExpiry(tableCacheName);
    setToLocalStorageWithExpiry(tableCacheName,
        {
            Input: localStorageCacheInput,
            ModelName: cache.ModelName,
            PageSize: cache.PageSize,
            SortColumn: cache.SortColumn,
            SortType: cache.SortType,
            EditController: cache.EditController
        },
        20);

    //refresh table data
    let input = localStorageCacheInput;
    if (input == '')
        input = [];
    else
        input = input.split(';;;');

    getTableData(cache.ModelName, input, 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);
}

function generateMinimizedConditionTitle(glue, colName, status, queryType, keyword) {
    if (queryType == '%a%')
        queryType = 'Contains';
    else if (queryType == 'a%')
        queryType = 'Start with';
    else if (queryType == '%a')
        queryType = 'Ends with';
    else if (queryType == 'eq')
        queryType = '=';
    else if (queryType == '>eq')
        queryType = '>=';
    else if (queryType == '<eq')
        queryType = '<=';

    let minimizedConditionTitle;
    if (glue == 'initial') {
        if (status == 0)
            minimizedConditionTitle = `!(${colName} ${queryType} ${keyword})`;
        else
            minimizedConditionTitle = `${colName} ${queryType} ${keyword}`;
    } else {
        if (status == 0)
            minimizedConditionTitle = `${capitalizeFirstLetter(glue)} !(${colName} ${queryType} ${keyword})`;
        else
            minimizedConditionTitle = `${capitalizeFirstLetter(glue)} ${colName} ${queryType} ${keyword}`;
    }

    return minimizedConditionTitle;
}

function checkAdvancedSearchMonth(t) {
    if ($(t).val() == 0)
        $(t).parent().next().find('select[name=Day]').val(0);
}

function chechAdvancedSearchDay(t) {
    if ($(t).val() > 0) {
        let monthVal = $(t).parents('.col').prev().find('select[name=Month]').val();
        if (monthVal == 0)
            $(t).val(0);
    }
}

function setTodayForAdvancedSearchDate(t) {
    let year = parseInt(fixNumbers(fYear.format(new Date()))), month = parseInt(fixNumbers(fMonth.format(new Date()))), day = parseInt(fixNumbers(fDay.format(new Date())));
    let parentTag = $(t).parents('div.form-row');
    parentTag.find('select[name=Year]').val(year);
    parentTag.find('select[name=Month]').val(month);
    parentTag.find('select[name=Day]').val(day);
}

function validateAdvancedSearchForm(form) {
    const relType = $(form).find('input[name=ColumnRelationType]').val();

    if (relType == 'None') {

        const colType = $(form).find('input[name=ColumnType]').val();

        if (colType == 'string' || colType == 'int' || colType == 'long') {

            const input = $(form).find('input[name=Keyword]').val();

            if (colType == 'string') {
                if ($.trim(input) == '')
                    return false;
            } else {
                var regex = /^[0-9]+$/;
                if (!input.replace('||', '').match(regex))
                    return false;
            }
        }

    } else {

        const input = $(form).find('input[name=Keyword]').val();

        if ($.trim(input) == '')
            return false;
    }

    return true;
}

function makeTypeSelectOptions(colType, colRelType) {

    let input = '';
    let searchType = '<option value="eq">' + $('#equals-to-translate').val() + '</option>' +
        '<option value="%a%">' + $('#contains-translate').val() + '</option>' +
        '<option value="a%">' + $('#start-with-translate').val() + '</option>' +
        '<option value="%a">' + $('#end-with-translate').val() + '</option>' +
        '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';

    if (colType == 'int' || colType == 'long') {

        input = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + $('#type-here-translate').val() + '">';
        searchType = '<option value="=" selected="selected">' + $('#equals-to-translate').val() + '</option>' +
            '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';

    }
    else if (colType == 'bool') {
        input = '<div class="form-check form-check-inline"><input class="form-check-input" type="radio" name="Keyword" value="1" checked><label class="form-check-label">True</label></div><div class="form-check form-check-inline"> <input class="form-check-input" type="radio" name="Keyword" value="0"><label class="form-check-label">False</label></div>';
        searchType = '<option value="=" selected="selected">' + $('#equals-to-translate').val() + '</option>';
    }
    else if (colType == 'DateTime') {
        let year = parseInt(fixNumbers(fYear.format(new Date()))), yearOptions = '',
            monthOptions = '<option value="0" selected="selected">---</option>', dayOptions = '<option value="0" selected="selected">---</option>';

        for (var i = year - 30; i <= year + 10; i++) {
            if (year == i)
                yearOptions += '<option value="' + i + '" selected="selected">' + i + '</option>';
            else
                yearOptions += '<option value="' + i + '">' + i + '</option>';
        }

        for (var i = 1; i <= 12; i++)
            monthOptions += '<option value="' + i + '">' + i + '</option>';

        for (var i = 1; i <= 31; i++)
            dayOptions += '<option value="' + i + '">' + i + '</option>';

        input = '<div class="form-row">' +
            '<div class="col"><select name="Year" class="form-control form-control-sm">' + yearOptions + '</select></div>' +
            '<div class="col"><select name="Month" class="form-control form-control-sm" onchange="checkAdvancedSearchMonth(this)">' + monthOptions + '</select></div>' +
            '<div class="col"><select name="Day" class="form-control form-control-sm" onchange="chechAdvancedSearchDay(this)">' + dayOptions + '</select></div>' +
            '<div class="col-auto"><a class="btn btn-primary btn-sm" onclick="setTodayForAdvancedSearchDate(this)">' + $('#today-translate').val() + '</a></div>' +
            '</div>';
        searchType = '<option value="=" selected="selected">' + $('#equals-to-translate').val() + '</option>' +
            '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';
    }
    else {
        if (colRelType == 'None') {
            let colTypeArr = colType.split('|');
            if (colTypeArr.length > 1) {

                var optTag = '';

                $.ajax({
                    type: 'POST',
                    url: `/get-enum-values`,
                    data: {
                        'enumName': colTypeArr[0]
                    },
                    dataType: 'json',
                    beforeSend: function () {
                        preloader();
                    },
                    success: function (r) {
                        $.each(r, function (i, v) {
                            optTag += `<option value="${v.Value}">${v.Name}</option>`;
                            console.log(optTag);
                        });
                    },
                    error: function (e) {
                        notify(e.responseText, 'error');
                    },
                    complete: function () {
                        preloader();
                    }
                });
                console.log(optTag);
                input = '<select name="Keyword" class="form-control form-control-sm">' + optTag + '</select>';
            } else {
                input = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + $('#type-here-translate').val() + '">';
            }
        } else {
            input = '<div class="form-row">' +
                '<div class="col-auto"><a class="btn btn-outline-primary btn-sm" onclick="searchInRelation(this)">' + $('#see-more-translate').val() + '</a></div>' +
                '<div class="col"><input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + $('#type-here-translate').val() + '"></div>' +
                '</div>';

            searchType =
                '<option value="eq">' + $('#equals-to-translate').val() + '</option>' +
                '<option value="a%">' + $('#start-with-translate').val() + '</option>' +
                '<option value="%a">' + $('#end-with-translate').val() + '</option>' +
                '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';
        }
    }

    return { searchType, input };
}

function searchColumnChange(t) {
    const
        colType = $(t).find(':selected').data('type'),
        form = $(t).parents('form'),
        colRelType = $(t).find(':selected').data('rel-type');

    form.find('input[name=ColumnType]').val(colType);
    form.find('input[name=ColumnRelationType]').val(colRelType);

    let result = makeTypeSelectOptions(colType, colRelType);

    form.find('select[name=Type]').html(result.searchType);
    form.find('.keyword').html(result.input);
}

function getAdvancedSearchModal(modelName, type) {
    let modalName;

    activeModalCount++;
    modalName = `advanced-search-modal${activeModalCount}`;

    $('body').append('<div class="modal" id="' + modalName + '" tabindex="-1" role="dialog" data-backdrop="static" aria-hidden="true"></div>');
    modalName = '#' + modalName;

    $.ajax({
        type: 'POST',
        url: '/advanced-search',
        data: { 'modelName': modelName, 'type': type },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {

            $(modalName).html(r);

            //building condition template if exist
            if (type == 'initial') {

                let inputData = $(`#${currentTableId}`).next().val();
                if (inputData != '') {

                    //removing current form
                    $(modalName).find('.modal-body form').parent().remove();
                    //get new condition template
                    let template = $(modalName).find('#new-condition').html();
                    $(modalName).find('.modal-body').append(template);
                    //decoding input
                    inputData = decodeURIComponent(inputData);
                    //converting input to array
                    let inputArr = inputData.split(';;;');
                    $.each(inputArr, function (i, v) {

                        //getting required values
                        let searchStrArray = v.split('&');
                        let glue = searchStrArray[0].split('=')[1],
                            conditionType = searchStrArray[1].split('=')[1],
                            colType = searchStrArray[2].split('=')[1],
                            colRelType = searchStrArray[3].split('=')[1],
                            colName = searchStrArray[4].split('=')[1],
                            status = searchStrArray[5].split('=')[1],
                            queryType = searchStrArray[6].split('=')[1],
                            keywordOrYear = searchStrArray[7].split('=')[1],
                            month = '',
                            day = '';

                        let keyword = keywordOrYear;
                        if (colType == 'DateTime') {
                            month = searchStrArray[8].split('=')[1];
                            day = searchStrArray[9].split('=')[1];

                            if (month == 0)
                                keyword = keywordOrYear;
                            else if (month > 0 && day == 0)
                                keyword = `${keywordOrYear}/${month}`;
                            else
                                keyword = `${keywordOrYear}/${month}/${day}`;
                        }

                        let newId = `condition-${Date.now()}${i}`;
                        let minimizedConditionTitle = generateMinimizedConditionTitle(glue, colName, status, queryType, keyword);

                        if (conditionType == 'readonly') {

                            let readOnlyForm = '<form>' +
                                '<input type="hidden" name="Glue" value="' + glue + '" />' +
                                '<input type="hidden" name="ConditionType" value="' + conditionType + '" />' +
                                '<input type="hidden" name="ColumnType" value="' + colType + '" />' +
                                '<input type="hidden" name="ColumnRelationType" value="' + colRelType + '" />' +
                                '<input type="hidden" name="Column" value="' + colName + '" />' +
                                '<input type="hidden" name="Status" value="' + status + '" />' +
                                '<input type="hidden" name="Type" value="' + queryType + '" />' +
                                '<input type="hidden" name="Keyword" value="' + keywordOrYear + '" />' +
                                '</form>';
                            //appending minimized condition
                            $(modalName).find('.head-row .row').append('<div class="col-auto min-con-container" id="' + newId + '"><div class="minimized-condition"><div class="d-none">' + readOnlyForm + '</div><span class="condition-title">' + minimizedConditionTitle + '</span></div></div>');

                        } else {

                            let section1 = '',
                                statusContainerClass = '',
                                section1SelectOptions = $(modalName).find('.modal-body select[name=Column]').html();
                            //deleting selected keyword from option
                            section1SelectOptions = section1SelectOptions.replace('selected="selected"', '');

                            if (glue == 'initial') {
                                statusContainerClass = 'col-4';
                                section1 = '<div class="col-4">' +
                                    '<div class="form-group">' +
                                    '<input name="Glue" value="initial" type="hidden" />' +
                                    '<input name="ConditionType" value="normal" type="hidden" />' +
                                    '<input name="ColumnType" value="' + colType + '" type="hidden" />' +
                                    '<input name="ColumnRelationType" value="' + colRelType + '" type="hidden" />' +
                                    '<label class="label-sm">' + $('#table-column-translate').val() + '</label>' +
                                    '<select name="Column" class="form-control form-control-sm" onchange="searchColumnChange(this)">' + section1SelectOptions + '</select>' +
                                    '</div></div>';
                            } else {
                                statusContainerClass = 'col-3';
                                section1 = '<div class="col-2">' +
                                    '<div class="form-group">' +
                                    '<label class="label-sm">' + $('#query-glue-translate').val() + '</label>' +
                                    '<select name="Glue" class="form-control form-control-sm">' +
                                    '<option value="and">' + $('#and-translate').val() + '</option>' +
                                    '<option value="or">' + $('#or-translate').val() + '</option>' +
                                    '</select>' +
                                    '</div>' +
                                    '<input name="ConditionType" value="normal" type="hidden" />' +
                                    '<input name="ColumnType" value="' + colType + '" type="hidden" />' +
                                    '<input name="ColumnRelationType" value="' + colRelType + '" type="hidden" />' +
                                    '</div>' +
                                    '<div class="col-3">' +
                                    '<div class="form-group">' +
                                    '<label class="label-sm">' + $('#table-column-translate').val() + '</label>' +
                                    '<select name="Column" class="form-control form-control-sm" onchange="searchColumnChange(this)">' + section1SelectOptions + '</select>' +
                                    '</div></div>';
                            }

                            const section2 = '<div class="' + statusContainerClass + '"><div class="form-group">' + $(modalName).find('.modal-body select[name=Status]').parent().html() + '</div></div>',
                                makeResult = makeTypeSelectOptions(colType, colRelType),
                                section3 = '<div class="col-4">' +
                                    '<div class="form-group">' +
                                    '<label class="label-sm">' + $('#type-translate').val() + '</label>' +
                                    '<select name="Type" class="form-control form-control-sm">' + makeResult.searchType + '</select>' +
                                    '</div></div>',
                                htmlMarkup = '<div class="new-row">' +
                                    '<form class="form-row position-relative">' +
                                    '<div class="col-12">' +
                                    '<div class="form-row">' + section1 + '' + section2 + '' + section3 + '</div>' +
                                    '</div>' +
                                    '<div class="col-12 keyword">' + makeResult.input + '</div>' +
                                    '</form></div>';

                            //appending minimized condition
                            $(modalName).find('.head-row .row').append('<div class="col-auto min-con-container" id="' + newId + '"><div class="minimized-condition"><div class="d-none">' + htmlMarkup + '</div><span class="condition-title">' + minimizedConditionTitle + '</span><span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span><span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span></div></div>');
                            //selecting values
                            let htmlObj = $(modalName).find(`#${newId}`);
                            htmlObj.find('select[name=Column]').val(colName);
                            htmlObj.find('select[name=Type]').val(queryType);
                            if (glue != 'initial')
                                htmlObj.find('select[name=Glue]').val(glue);
                            if (colType == 'DateTime') {
                                htmlObj.find('select[name=Year]').val(keywordOrYear);
                                htmlObj.find('select[name=Month]').val(month);
                                htmlObj.find('select[name=Day]').val(day);
                            } else {
                                if (colRelType == 'None')
                                    if (colType.includes('|enum'))
                                        htmlObj.find('select[name=Keyword]').val(keywordOrYear);
                                    else
                                        htmlObj.find('input[name=Keyword]').val(keywordOrYear);
                                else
                                    htmlObj.find('input[name=Keyword]').val(keywordOrYear);
                            }
                        }
                    });
                }
            }

            $(modalName).modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
    searchModal = $(modalName);

    searchModal.on('hidden.bs.modal', function (event) {
        activeModalCount--;
        zIndex--;
        searchModal.remove();

        if (activeModalCount > 0)
            searchModal = $(`#advanced-search-modal${activeModalCount}`);
    });

    searchModal.on('show.bs.modal', function (event) {

        searchModal.css('z-index', zIndex);
        zIndex++;

        // set top and (right or left based on the current language) of modal
        let currentTop = parseInt(searchModal.css('top'));
        searchModal.css('top', (currentTop + 30) * (activeModalCount - 1));
        if (isRtl == 0) {
            let currentLeft = parseInt(searchModal.css('left'));
            searchModal.css('left', (currentLeft + 30) * (activeModalCount - 1));
        } else {
            let currentRight = parseInt(searchModal.css('right'));
            searchModal.css('right', (currentRight + 30) * (activeModalCount - 1));
        }

    });
}

function advancedSearch(modelName) {
    if ($.trim(modelName) == '')
        return false;

    getAdvancedSearchModal(modelName, 'initial');
}

function newSearchCondition() {
    const forms = searchModal.find('.modal-body form');
    let lastForm = forms[forms.length - 1];

    const formIsValid = validateAdvancedSearchForm(lastForm);
    if (formIsValid) {
        //minimize last condition
        const formToMinimizeObject = $(lastForm).serializeArray();

        let glue = formToMinimizeObject[0].value;
        let conditionType = formToMinimizeObject[1].value;
        let colType = formToMinimizeObject[2].value;
        let colRelType = formToMinimizeObject[3].value;
        let colName = formToMinimizeObject[4].value;
        let status = formToMinimizeObject[5].value; //0 for Antonym and 1 for normal
        let queryType = formToMinimizeObject[6].value;

        let keyword = formToMinimizeObject[7].value;
        if (colType == 'DateTime') {
            let year = formToMinimizeObject[7].value,
                month = formToMinimizeObject[8].value,
                day = formToMinimizeObject[9].value;

            if (month == 0)
                keyword = year;
            else if (month > 0 && day == 0)
                keyword = `${year}/${month}`;
            else
                keyword = `${year}/${month}/${day}`;
        }

        let minimizedConditionTitle = generateMinimizedConditionTitle(glue, colName, status, queryType, keyword);
        let newId = `condition-${Date.now()}`;
        let minimizedConditionTemplate = '<div class="col-auto min-con-container" id="' + newId + '"><div class="minimized-condition"><div class="d-none">' + $(lastForm).parent().get(0).outerHTML + '</div><span class="condition-title">' + minimizedConditionTitle + '</span><span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span><span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span></div></div>';
        searchModal.find('.head-row .row').append(minimizedConditionTemplate);
        //setting form values
        let newForm = $(`#${newId} form`);
        if (glue == 'initial')
            newForm.find('input[name=Glue]').val(glue);
        else
            newForm.find('select[name=Glue]').val(glue);
        newForm.find('select[name=Column]').val(colName);
        newForm.find('select[name=Status]').val(status);
        newForm.find('select[name=Type]').val(queryType);
        if (colType == 'bool')
            newForm.find('input:radio[name="Keyword"]').filter('[value="' + keyword + '"]').attr('checked', true);
        else if (colType == 'DateTime') {
            newForm.find('select[name=Year]').val(formToMinimizeObject[6].value);
            newForm.find('select[name=Month]').val(formToMinimizeObject[7].value);
            newForm.find('select[name=Day]').val(formToMinimizeObject[8].value);
        }
        else
            newForm.find('input[name=Keyword]').val(keyword);
        //remove old form
        $(lastForm).parent().remove();
        //get new condition template
        let template = searchModal.find('#new-condition').html();
        searchModal.find('.modal-body').append(template);
    } else {
        $(lastForm).find('input[name=Keyword]').get(0).focus();
        notify($('#search-validation-message-translate').val(), 'error');
    }
}

//this function removes minimized search condition element and form from advanced search modal
function removeMinimizedSearchCondition(t) {
    //get minimized search condition list from modal
    let minimizedConditions = searchModal.find('.min-con-container');
    let firstItemId = minimizedConditions[0].attributes.id.nodeValue;

    let conditionToRemove = $(t).parents('.min-con-container');
    let thisItemId = conditionToRemove.attr('id');

    if (firstItemId == thisItemId) {
        if (minimizedConditions.length > 1) {
            //make next condition looks like first condition :)
            let nextConditionId = minimizedConditions[1].attributes.id.nodeValue;
            let nextCondition = searchModal.find(`#${nextConditionId}`);
            let nextConditionTitle = nextCondition.find('.condition-title').text();
            nextConditionTitle = nextConditionTitle.replace('And ', '').replace('Or ', '');
            nextCondition.find('.condition-title').text(nextConditionTitle);
            let nextConHiddenForm = nextCondition.find('.d-none form');
            nextConHiddenForm.find('.col-3').addClass('col-4').removeClass('col-3');
            let colType = nextConHiddenForm.find('input[name=ColumnType]').val();
            let colRelType = nextConHiddenForm.find('input[name=ColumnRelationType]').val();
            nextConHiddenForm.find('.col-2').remove();
            nextConHiddenForm.prepend('<input name="Glue" value="initial" type="hidden" /><input name="ConditionType" value="normal" type="hidden" /><input name="ColumnType" value="' + colType + '" type="hidden" /><input name="ColumnRelationType" value="' + colRelType + '" type="hidden" />');
        } else {
            let selectedColumn = conditionToRemove.find('select[name=Column]').find('option:selected').val();
            let hiddenForm = conditionToRemove.find('.d-none > div').html();
            searchModal.find('.modal-body .new-row').html(hiddenForm);
            searchModal.find('.modal-body .new-row select[name=Column] option[value="' + selectedColumn + '"]').attr('selected', 'selected');
        }
    }

    conditionToRemove.remove();
}

function editMinimizedSearchCondition(t) {
    const append = '#edit-condition-modal .modal-body';
    $(append).html('');
    //getting form from minimized condition
    const itemId = $(t).parents('.min-con-container').attr('id');
    const form = $(t).parents('.minimized-condition').find('form');
    //clone form into memory
    let copy = form.clone();
    //reset user selected values in select tags
    copy.find('select').each(function (i, v) {
        $(v).find('option:selected').removeAttr('selected');
    });
    //set user selected values
    form.find('select').each(function (i, v) {
        let selectedValue = $(v).find('option:selected').val();
        $(copy.find('select')[i]).find('option[value="' + selectedValue + '"]').attr('selected', 'selected');
    });
    //append
    copy.appendTo(append);
    $(append).append('<input name="id" value="' + itemId + '" type="hidden" />');

    $('#edit-condition-modal').modal('show');
}

function saveAdvancedSearchEditCondition() {
    const body = $('#edit-condition-modal .modal-body');
    const form = body.find('form');
    const minimizedConditionId = body.find('input[name=id]').val();

    let glue = form.find('input[name=Glue]').val();
    if (glue == '' && glue == undefined)
        glue = form.find('select[name=Glue]').val();

    let colType = form.find('input[name=ColumnType]').val();
    let colName = form.find('select[name=Column]').val();
    let status = form.find('select[name=Status]').val();
    let queryType = form.find('select[name=Type]').val();
    let keyword = '';
    if (colType == 'DateTime') {
        let year = form.find('select[name=Year]').val();
        let month = form.find('select[name=Month]').val();
        let day = form.find('select[name=Day]').val();
        if (month == 0)
            keyword = year;
        else if (month > 0 && day == 0)
            keyword = `${year}/${month}`;
        else
            keyword = `${year}/${month}/${day}`;
    }
    else
        keyword = form.find('input[name=Keyword]').val();

    let minimizedConditionTitle = generateMinimizedConditionTitle(glue, colName, status, queryType, keyword);

    //clone form into memory
    let copy = form.clone(true);
    //reset user selected values in select tags
    copy.find('select').each(function (i, v) {
        $(v).find('option:selected').removeAttr('selected');
    });
    //set user selected values
    form.find('select').each(function (i, v) {
        let selectedValue = $(v).find('option:selected').val();
        $(copy.find('select')[i]).find('option[value="' + selectedValue + '"]').attr('selected', 'selected');
    });

    $(`#${minimizedConditionId} .d-none > div`).html('');
    copy.appendTo(`#${minimizedConditionId} .d-none > div`);
    $(`#${minimizedConditionId} .condition-title`).text(minimizedConditionTitle);

    $('#edit-condition-modal').modal('hide');
}

function submitSearch(modelName) {
    let forms = searchModal.find('.modal-body form'),
        lastForm = forms[forms.length - 1],
        formIsValid = true;

    //Validation of the form if other conditions have not already been applied. Otherwise the last form (the form that is displayed) will be deleted and will not be posted
    if (forms.length > 1) {
        if (!validateAdvancedSearchForm(lastForm)) {
            let newFormArr = [];
            $.each(forms, function (i, v) {
                if (i != forms.length - 1)
                    newFormArr.push(v);
            });
            forms = newFormArr;
            lastForm = forms[forms.length - 1];
        }
    } else
        formIsValid = validateAdvancedSearchForm(forms[0]);


    if (formIsValid) {
        var dataList = [];
        $.each(forms, function (i, v) {
            var data = $(v).serialize();
            dataList.push(data);
        }
        );

        //console.log(dataList);

        let dataSource = $('body').data('search-source'),
            cacheId = $('input[name=CacheId]').val();

        let url = `/Search/${modelName}`;
        if (dataSource == 'cache')
            url = `/Search/${modelName}Cache`;

        $.ajax({
            type: 'POST',
            url: url,
            data: {
                'Input': dataList,
                'CacheId': cacheId,
                'TargetControllerForEditUrl': $(`#${currentTableId}`).data('edit-controller')
            },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {

                let htmlObject = $($.parseHTML(r));
                let cardHeader = htmlObject.find('.card-header');
                let cardBody = htmlObject.find('.card-body');
                let cardFooter = htmlObject.find('.card-footer');

                if (activeModalCount <= 1) {

                    if (cardHeader.length > 0)
                        $('#append .card-header').html(cardHeader.html());

                    if (cardBody.length > 0)
                        $('#append .card-body').html(cardBody.html());

                    if (cardFooter.length > 0)
                        $('#append .card-footer').html(cardFooter.html());

                    searchModal.modal('hide');

                    //updating local storage cache after successful response
                    let cache = getLocalStorageValueWithExpiry(tableCacheName);
                    setToLocalStorageWithExpiry(tableCacheName,
                        {
                            Input: $(`#${currentTableId}`).next().val(),
                            ModelName: cache.ModelName,
                            PageSize: cache.PageSize,
                            SortColumn: cache.SortColumn,
                            SortType: cache.SortType,
                            EditController: cache.EditController
                        },
                        20);

                } else {

                    cardBody.find('table').addClass(['table-hover', 'mt-3', 'mb-0']).removeClass('m-0');
                    cardBody.find('table .d-none').removeClass('d-none');
                    let htmlStr = '<div class="body">' + cardBody.html() + '</div>';

                    if (cardFooter.length > 0)
                        htmlStr += '<div class="footer">' + cardFooter.html() + '</div>';

                    searchModal.find('#append-result').html('<div id="append">' + htmlStr + '</div>');
                }
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
                handleSearchButton();
            }
        });
    } else {
        $(lastForm).find('input[name=Keyword]').get(0).focus();
        notify($('#search-validation-message-translate').val(), 'error');
    }
}

function searchInRelation(t) {
    let columnType = $(t).parents('form').find('input[name=ColumnType]').val();
    let columnName = columnType.replace('ICollection<', '').replace('>', '').replace('List<', '');

    getAdvancedSearchModal(columnName, 'notInitial');
}

function moveResult(t) {
    let checkboxes = $(t).parents('.modal-content').find('#append-result input[type=checkbox]');
    let values = [];
    if (checkboxes.length > 0) {
        $.each(checkboxes, function (i, v) {
            if ($(v).prop('checked'))
                values.push($(v).val());
        });
    }

    //find previous modal and move selected ids to form
    const prevModal = $(`#advanced-search-modal${activeModalCount - 1}`);
    let forms = prevModal.find('.modal-body form');
    let lastForm = forms[forms.length - 1];

    let toRequiredString = '';

    $.each(values, function (i, v) {
        if (i == values.length - 1)
            toRequiredString += v;
        else
            toRequiredString += `${v}||`;
    });

    $(lastForm).find('input[name=Keyword]').val(toRequiredString);
    searchModal.modal('hide');
}

function advancedSearchPagingHandler(data, status, xhr) {

    let htmlObject = $($.parseHTML(data));
    let cardHeader = htmlObject.find('.card-header');
    let cardBody = htmlObject.find('.card-body');
    let cardFooter = htmlObject.find('.card-footer');

    if (activeModalCount <= 1) {

        if (cardHeader.length > 0)
            $('#append .card-header').html(cardHeader.html());

        if (cardBody.length > 0)
            $('#append .card-body').html(cardBody.html());

        if (cardFooter.length > 0)
            $('#append .card-footer').html(cardFooter.html());

        if (searchModal != undefined)
            searchModal.modal('hide');

        goUp();

    } else {

        cardBody.find('table').addClass(['table-hover', 'mt-3', 'mb-0']).removeClass('m-0');
        cardBody.find('table .d-none').removeClass('d-none');
        let htmlStr = '<div class="body">' + cardBody.html() + '</div>';

        if (cardFooter.length > 0)
            htmlStr += '<div class="footer">' + cardFooter.html() + '</div>';

        searchModal.find('#append-result').html('<div id="append">' + htmlStr + '</div>');
    }

}

function getTableData(modelName, input, pageNumber, pageSize, colName, sortType, editController) {
    let dataSource = $('body').data('search-source'),
        cacheId = $('input[name=CacheId]').val();

    let url = `/Search/${modelName}`;
    if (dataSource == 'cache')
        url = `/Search/${modelName}Cache`;

    $.ajax({
        type: 'POST',
        url: url,
        data: {
            'Input': input,
            'PageNumber': pageNumber,
            'PageSize': pageSize,
            'SortBy': colName,
            'SortType': sortType,
            'CacheId': cacheId,
            'TargetControllerForEditUrl': editController
        },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {

            let htmlObject = $($.parseHTML(r));
            let cardHeader = htmlObject.find('.card-header');
            let cardBody = htmlObject.find('.card-body');
            let cardFooter = htmlObject.find('.card-footer');

            if (activeModalCount <= 1) {

                if (cardHeader.length > 0)
                    $('#append .card-header').html(cardHeader.html());

                if (cardBody.length > 0)
                    $('#append .card-body').html(cardBody.html());

                if (cardFooter.length > 0)
                    $('#append .card-footer').html(cardFooter.html());

                //updating local storage cache after successful response
                setToLocalStorageWithExpiry(tableCacheName,
                    {
                        Input: $(`#${currentTableId}`).next().val(),
                        ModelName: modelName,
                        PageSize: pageSize,
                        SortColumn: colName,
                        SortType: sortType,
                        EditController: editController
                    },
                    20);

            } else {

                cardBody.find('table').addClass(['table-sm', 'table-hover', 'mt-3', 'mb-0']).removeClass('m-0');
                cardBody.find('table .d-none').removeClass('d-none');
                let htmlStr = '<div class="body">' + cardBody.html() + '</div>';

                if (cardFooter.length > 0)
                    htmlStr += '<div class="footer">' + cardFooter.html() + '</div>';

                searchModal.find('#append-result').html('<div id="append">' + htmlStr + '</div>');

            }

            //appending arrow template
            if (colName != 'reset')
                if (sortType == 'asc')
                    $('table.sortable th[data-col=' + colName + ']').append(ascIcon);
                else
                    $('table.sortable th[data-col=' + colName + ']').append(descIcon);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
            handleSearchButton();
        }
    });
}

function refreshTable(table) {

    //using reset at column name for refresh
    const
        tbl = $(table),
        colName = 'reset',
        sortType = 'desc',
        modelName = tbl.data('model'),
        pageNumber = tbl.data('page'),
        pageSize = tbl.data('page-size'),
        editController = tbl.data('edit-controller');

    lastSortColumn = colName;

    let input = tbl.next().val();
    if (input == '')
        input = [];
    else
        input = input.split(';;;');

    getTableData(modelName, input, pageNumber, pageSize, colName, sortType, editController);
}

function changePageSize(tag) {
    const
        tbl = $(tag).parents('.card').find('table.sortable'),
        sortType = 'desc',
        modelName = tbl.data('model'),
        pageNumber = tbl.data('page'),
        pageSize = $(tag).val(),
        editController = tbl.data('edit-controller');

    let colName = 'reset';
    if (lastSortColumn != '')
        colName = lastSortColumn;

    let input = tbl.next().val();
    if (input == '')
        input = [];
    else
        input = input.split(';;;');

    getTableData(modelName, input, pageNumber, pageSize, colName, sortType, editController);
}

//This function changes the appearance of the search button based on existing conditions
function handleSearchButton() {
    let btn = $('button.search-btn'),
        cache = getLocalStorageValueWithExpiry(tableCacheName);

    if (cache.Input != '' && !btn.hasClass('active'))
        btn.addClass('active');

    if (cache.Input == '')
        btn.removeClass('active');
}

function standardSearch(url, modalId) {
    if ($.trim(url) == '' || $.trim(modalId) == '')
        return false;

    let path = window.location.pathname.split('/');

    $.ajax({
        type: 'POST',
        url: url,
        data: { 'action': path[2] },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $(modalId).html(r);

            //handling datepicker
            let calType = 'persian';
            let initialValType = 'persian';
            if (isRtl == 0) {
                calType = 'gregorian';
                initialValType = 'gregorian';
            }

            var datePicker = $(modalId).find('.date-picker');
            var dateTimePicker = $(modalId).find('.datetime-picker');

            if (datePicker.length > 0) {
                datePicker.persianDatepicker({
                    calendarType: calType,
                    initialValueType: initialValType,
                    initialValue: true,
                    autoClose: true,
                    minDate: new persianDate().unix() * 1000,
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
            }
            if (dateTimePicker.length) {
                dateTimePicker.persianDatepicker({
                    calendarType: calType,
                    initialValueType: initialValType,
                    initialValue: true,
                    autoClose: true,
                    minDate: new persianDate().unix() * 1000,
                    timePicker: {
                        second: {
                            enabled: false
                        }
                    },
                    format: 'YYYY/MM/DD HH:mm',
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
            }

            $(modalId).modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

//revert all changes that made to the TD
function discardInlineEditChanges(li) {
    const td = $($(li).parents('.ctxmenu').data('event'));
    const initialValue = td.data('initial-val')

    td.text(initialValue);
    td.data('val', '');
    td.removeClass('edited');
}

//cancel edit TD and removes input/select
function cancelInlineEdit(t) {
    const td = $(t).parents('td');
    const type = td.data('input-type'),
        initialValue = td.data('initial-val'),
        newValue = td.data('val');

    if (newValue != '')
        td.text(newValue);
    else
        td.text(initialValue);

    $(t).parent().fadeOut(200);
    setTimeout(function () {
        $(t).parent().remove()
    }, 201);
}

//save changes on TD
function saveInlineEdit(t) {
    const td = $(t).parents('td');
    const type = td.data('input-type'),
        initialValue = td.data('initial-val'),
        newValue = td.data('val');

    if (type == 'text') {
        let newVal = td.find('input').val();
        newVal = $.trim(newVal);
        if (newVal == '')
            notify($('#search-validation-message-translate').val(), 'error');
        else {
            if (!td.hasClass('edited'))
                if (newVal != initialValue)
                    td.addClass('edited');

            if (td.hasClass('edited') && newVal == initialValue)
                td.removeClass('edited');

            td.data('val', newVal);
            td.text(newVal);
        }
    }

    $(t).parent().fadeOut(200);
    setTimeout(function () {
        $(t).parent().remove()
    }, 201);
}

function makeTdEditable(td) {
    let tag = $(td);
    const type = tag.data('input-type'),
        initialValue = tag.data('initial-val'),
        newValue = tag.data('val');

    if (type == 'text') {
        tag.append(editableInput);
        if (newValue == '')
            tag.find('input').val(initialValue);
        else
            tag.find('input').val(newValue);

        tag.find('input').focus();
    }
}

function makeTdEditableByCtxMenu(li) {
    const td = $(li).parents('.ctxmenu').data('event');
    makeTdEditable(td);
}

//bind click event to editable td on sortable tables
$(document).on('click', 'table.sortable td.editable', function (e) {
    //save and close current opened inline edit input
    let currentOpenInput = $('.td-input-container');
    saveInlineEdit(currentOpenInput);
    //if ($('.td-input-container').length > 0)
    //    return false;

    makeTdEditable(this);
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
    ctxmenu.find('ul').html('<li onclick="makeTdEditableByCtxMenu(this)">Edit</li>');
    if ($(e.target).hasClass('edited'))
        ctxmenu.find('ul').append('<li onclick="discardInlineEditChanges(this)">Discard Changes</li>');

    //alert($(e.target).text() + ' clicked!');
    //show element
    ctxmenu.addClass('show');
}

//close custom right click context on document click
$(document).on('click', function (e) {
    ctxmenu.removeClass('show');
});

//click event for table head (th) to sort the result
$(document).on('click', 'table.sortable th', function () {
    const
        th = $(this),
        colName = th.data('col'),
        table = th.parents('table'),
        modelName = table.data('model'),
        pageNumber = table.data('page'),
        pageSize = table.data('page-size'),
        editController = table.data('edit-controller');

    if (colName === undefined)
        return false;

    //prevent to submit reset frequently
    if (lastSortColumn == 'reset' && colName == 'reset')
        return false;

    let sortType = table.data('sort-type');
    if (lastSortColumn != colName) {
        sortType = 'desc';
        lastSortColumn = colName;
    }

    let input = table.next().val();
    if (input == '')
        input = [];
    else
        input = input.split(';;;');

    getTableData(modelName, input, pageNumber, pageSize, colName, sortType, editController);
});

//click event for table row of result table and toggle checkbox in the table
$(document).on('click', '.table-sm.table-hover tbody tr', function () {
    $(this).find('input[type=checkbox]').prop("checked", !$(this).find('input[type=checkbox]').prop("checked"));
});

$(document).ready(function () {

    //chaking sortable table exist in page to proccess local storage cache
    if ($('table.sortable').length > 0) {

        currentTableId = $('table.sortable').attr('id');
        const controllerName = window.location.pathname.split('/')[1];

        tableCacheName = currentTableId + '-' + controllerName + '-cache';

        let cache = getLocalStorageValueWithExpiry(tableCacheName),
            table = $(`#${currentTableId}`),
            currentInputData = table.next().val(),
            currentSortData = {
                modelName: table.data('model'),
                sortColumn: table.data('sort-column'),
                sortType: table.data('sort-type'),
                pageSize: table.data('page-size')
            };

        if (currentInputData != '') {

            let refreshData = false;
            //let currentInputDataArr = currentInputData.split(';;;');

            if (cache != null) {

                //checking input
                if (cache.Input != currentInputData)
                    refreshData = true;

                //checking other stuffs
                if (cache.SortColumn != currentSortData.sortColumn ||
                    cache.SortType != currentSortData.sortType ||
                    cache.PageSize != currentSortData.pageSize) {
                    refreshData = true;
                }

                if (refreshData)
                    getTableData(cache.ModelName, cache.Input.split(';;;'), 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);

                setToLocalStorageWithExpiry(tableCacheName,
                    {
                        Input: cache.Input,
                        ModelName: cache.ModelName,
                        PageSize: cache.PageSize,
                        SortColumn: cache.SortColumn,
                        SortType: cache.SortType,
                        EditController: cache.EditController
                    },
                    20);
            } else {
                setToLocalStorageWithExpiry(tableCacheName,
                    {
                        Input: currentInputData,
                        ModelName: table.data('model'),
                        PageSize: table.data('page-size'),
                        SortColumn: table.data('sort-column'),
                        SortType: table.data('sort-type'),
                        EditController: table.data('edit-controller')
                    },
                    20);
            }

        } else {

            let refreshData = false;

            if (cache != null) {
                if (cache.SortColumn != currentSortData.sortColumn ||
                    cache.SortType != currentSortData.sortType ||
                    cache.PageSize != currentSortData.pageSize)
                    refreshData = true;

                if (cache.Input != '')
                    refreshData = true;

                if (refreshData)
                    if (cache.Input != null)
                        getTableData(cache.ModelName, cache.Input.split(';;;'), 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);
                    else
                        getTableData(cache.ModelName, [], 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);
            } else
                setToLocalStorageWithExpiry(tableCacheName,
                    {
                        Input: [],
                        ModelName: table.data('model'),
                        PageSize: table.data('page-size'),
                        SortColumn: table.data('sort-column'),
                        SortType: table.data('sort-type'),
                        EditController: table.data('edit-controller')
                    },
                    20);

        }

        handleSearchButton();
    }
});


                //let cacheInputDataArr = cache.Input.split(';;;');

                //if (!checkArrays(cacheInputDataArr, currentInputDataArr)) {

                //    //checking input and readonly conditions
                //    if (cacheInputDataArr.length > 0) {
                //        let currentReadOnlyConditions = [], cacheReadOnlyConditions = [];

                //        $.each(currentInputDataArr, function (i, v) {
                //            //search for ConditionType=readonly
                //            let isReadOnly = v.search('ConditionType=readonly');
                //            if (isReadOnly > -1)
                //                currentReadOnlyConditions.push(v);
                //        });

                //        $.each(cacheInputDataArr, function (i, v) {
                //            let isReadOnly = v.search('ConditionType=readonly');
                //            if (isReadOnly > -1)
                //                cacheReadOnlyConditions.push(v);
                //        });

                //        let checkResult = !checkArrays(currentReadOnlyConditions, cacheReadOnlyConditions);
                //        if (!checkArrays(currentReadOnlyConditions, cacheReadOnlyConditions)) {
                //            cache.Input = currentInputData;
                //            refreshData = true;
                //        }
                //    } else {
                //        if (currentInputData != '') {
                //            cache.Input = currentInputData;
                //            refreshData = true;
                //        }
                //    }

                //}


//function advancedSearchWithCondition(modelName, searchString) {
//    if ($.trim(modelName) == '' || $.trim(searchString) == '')
//        return false;

//    let searchStrArray = searchString.split('&');

//    let glue = searchStrArray[0].split('=')[1],
//        conditionType = searchStrArray[1].split('=')[1],
//        colType = searchStrArray[2].split('=')[1],
//        colRelType = searchStrArray[3].split('=')[1],
//        colName = searchStrArray[4].split('=')[1],
//        status = searchStrArray[5].split('=')[1],
//        queryType = searchStrArray[6].split('=')[1],
//        keyword = searchStrArray[7].split('=')[1];

//    let readOnlyForm = '<form>' +
//        '<input type="hidden" name="Glue" value="' + glue + '" />' +
//        '<input type="hidden" name="ConditionType" value="' + conditionType + '" />' +
//        '<input type="hidden" name="ColumnType" value="' + colType + '" />' +
//        '<input type="hidden" name="ColumnRelationType" value="' + colRelType + '" />' +
//        '<input type="hidden" name="Column" value="' + colName + '" />' +
//        '<input type="hidden" name="Status" value="' + status + '" />' +
//        '<input type="hidden" name="Type" value="' + queryType + '" />' +
//        '<input type="hidden" name="Keyword" value="' + keyword + '" />' +
//        '</form>';

//    let minimizedConditionTitle = generateMinimizedConditionTitle(glue, colName, status, queryType, keyword);
//    let newId = `condition-${Date.now()}`;

//    let minimizedConditionTemplate = '<div class="col-auto min-con-container" id="' + newId + '"><div class="minimized-condition"><div class="d-none">' + readOnlyForm + '</div><span class="condition-title">' + minimizedConditionTitle + '</span></div></div>';
//    getAdvancedSearchModal(modelName, 'initial', minimizedConditionTemplate);
//}