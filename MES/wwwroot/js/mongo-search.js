let searchModal, activeModalCount = 0, zIndex = 1050, lastSortColumn = '', currentTableId = '', tableCacheName = '', tableColumns = [];

function showSearchModal() {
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

    $(modalName).modal('show');
}

//type of template is MongoSearchTemplateType in enums.js
async function makeModalTemplate(modelName, type) {
    let data,
        outputData = { 'Template': '', 'ModalName': '' },
        tableColumnDataIndex = -1;

    if (tableColumns.length > 0)
        tableColumns.forEach((v, i) => {
            if (tableColumnDataIndex == -1)
                if (v.Model.Name == modelName)
                    tableColumnDataIndex = i;
        });

    if (tableColumnDataIndex >= 0)
        data = tableColumns[tableColumnDataIndex];
    else {
        await $.ajax({
            type: 'POST',
            url: '/mongo-search',
            data: { 'modelName': modelName },
            dataType: 'json',
            beforeSend: function () {
                blockUserAction();
            },
            success: function (r) {
                if (typeof (r) !== null) {
                    //save data for future using
                    tableColumns.push(r);
                    data = r;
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

    if (typeof (data) != undefined) {
        let modalName = '';

        let template = '';
        if (type == MongoSearchTemplateType.full) {

            activeModalCount++;
            modalName = `advanced-search-modal${activeModalCount}`;

            template = `
<div class="modal" id="${modalName}" data-model="${modelName}" tabindex="-1" role="dialog" data-backdrop="static" aria-hidden="true">
<div class="modal-dialog modal-lg">
    <div class="modal-content">
        <div class="modal-header">
            <h5 class="modal-title">${translate('Advanced Search')}</h5>
            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
            </button>
        </div>
        <div class="modal-body">
            <div class="row head-row">
                <div class="col-auto">
                    <button class="btn btn-primary" onclick="newSearchCondition()">${translate('Add condition')}</button>
                </div>
                <div class="col">
                    <div class="row"></div>
                </div>
            </div>
            <hr />
            <div class="new-row">
                <form class="form-row position-relative">
                    <div class="col-12">
                        <div class="form-row">
                            [FormContent1]
                        </div>
                    </div>
                    <div class="col-12 keyword">
                        [FormContent2]
                    </div>
                </form>
            </div>
        </div>
        <div class="modal-footer">
            <div class="w-100">
                <div class="row">
                    <div class="col">
                        <button class="btn btn-dark" onclick="resetAdvancedSearch()">${translate('Reset search')}</button>
                    </div>
                    <div class="col-auto">
                        <button class="btn btn-secondary" type="button" data-dismiss="modal">${translate('Cancel')}</button>
                        <button class="btn btn-primary" type="button" onclick="submitSearch('${data.Model.Name}')">${translate('Submit')}</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
</div>`;
        } else {
            template = `
            <div class="new-row">
                <form class="form-row position-relative">
                    <div class="col-12">
                        <div class="form-row">
                            [FormContent1]
                        </div>
                    </div>
                    <div class="col-12 keyword">
                        [FormContent2]
                    </div>
                </form>
                <div id="append-result"></div>
            </div>`;
        }

        let defaultColumn = data.Model.Properties[data.Model.Properties.findIndex(a => a.Name == data.Model.DefaultSelectedProperty)];

        let selectedColumnType = defaultColumn.Type,
            selectedRelationType = defaultColumn.RelationType;

        //making [FormContent1] html
        let formContentTemplate = '';
        if (type == MongoSearchTemplateType.full) {
            formContentTemplate = `
                    <div class="col-4">
                        <div class="form-group">
                            <input name="Glue" value="initial" type="hidden" />
                            <input name="ConditionType" value="normal" type="hidden" />
                            <input name="ColumnType" value="${selectedColumnType}" type="hidden" />
                            <input name="ColumnRelationType" value="${selectedRelationType}" type="hidden" />
                            <label class="label-sm">${translate('Table column')}</label>
                            <select name="Column" class="form-control form-control-sm" onchange="searchColumnChange(this)">
                                [SelectOptions]
                            </select>
                        </div>
                    </div>`;
        } else {
            formContentTemplate = `
                    <div class="col-2">
                        <div class="form-group">
                            <label class="label-sm">${translate('Query glue')}</label>
                            <select name="Glue" class="form-control form-control-sm">
                                <option value="and">${translate('And')}</option>
                                <option value="or">${translate('Or')}</option>
                            </select>
                        </div>
                        <input name="ConditionType" value="normal" type="hidden" />
                        <input name="ColumnType" value="${selectedColumnType}" type="hidden" />
                        <input name="ColumnRelationType" value="${selectedRelationType}" type="hidden" />
                    </div>
                    <div class="col-3">
                        <div class="form-group">
                            <label class="label-sm">${translate('Table column')}</label>
                            <select name="Column" class="form-control form-control-sm" onchange="searchColumnChange(this)">
                                [SelectOptions]
                            </select>
                        </div>
                    </div>`;
        }

        let options = '';
        $.each(data.Model.Properties, (i, v) => {
            let selected = '';
            if (data.Model.DefaultSelectedProperty == v.Name)
                selected = 'selected="selected"';

            //finding translate
            const columnNameKey = data.Model.Name + "**" + v.Name;
            let columnTranslate = data.Translates[data.Translates.findIndex(a => a.Item1 == columnNameKey)];

            options += `<option value="${v.Name}" data-type="${v.Type}" data-rel-type="${v.RelationType}" ${selected}>${columnTranslate.Item2}</option>`;
        });

        formContentTemplate = formContentTemplate.replace('[SelectOptions]', options);

        let divClass = 'col-3';
        if (type == MongoSearchTemplateType.full)
            divClass = 'col-4';
        formContentTemplate += ` 
                <div class="${divClass}">
                    <div class="form-group">
                        <label class="label-sm">${translate('Status')}</label>
                        <select name="Status" class="form-control form-control-sm">
                            <option value="1">${translate('Normal')}</option>
                            <option value="0">${translate('Antonym (!)')}</option>
                        </select>
                    </div>
                </div>
                <div class="col-4">
                    <div class="form-group">
                        <label class="label-sm">${translate('Type')}</label>
                        <select name="Type" class="form-control form-control-sm">
                            [SelectOptions]
                        </select>
                    </div>
                </div>`;

        if (selectedColumnType == 'string') {
            options = `<option value="eq">${translate('Equals to')}</option>
                                <option value="%a%">${translate('Contains')}</option>
                                <option value="a%">${translate('Start with')}</option>
                                <option value="%a">${translate('End with')}</option>
                                <option value=">">></option>
                                <option value="<">&lt;</option>
                                <option value=">eq">>=</option>
                                <option value="<eq">&lt;=</option>`;
        } else if (selectedColumnType == "int" || selectedColumnType == "long" || selectedColumnType == "DateTime") {
            options = `<option value="eq">${translate('Equals to')}</option>
                                <option value=">">></option>
                                <option value="<">&lt;</option>
                                <option value=">eq">>=</option>
                                <option value="<eq">&lt;=</option>`;
        } else if (selectedColumnType == "bool") {
            options = `<option value="%a%">${translate('Contains')}</option>`;
        } else {
            options = `<option value="eq">${translate('Equals to')}</option>`;

            if (selectedRelationType == SystemModelPropertyRelationType.none)
                options += `<option value="%a%">${translate('Contains')}</option>`;

            options += `<option value="a%">${translate('Start with')}</option>
                                <option value="%a">${translate('End with')}</option>
                                <option value=">">></option>
                                <option value="<">&lt;</option>
                                <option value=">eq">>=</option>
                                <option value="<eq">&lt;=</option>`;
        }

        formContentTemplate = formContentTemplate.replace('[SelectOptions]', options);

        template = template.replace('[FormContent1]', formContentTemplate);
        //[FormContent1] Completed

        //making [FormContent2] html
        if (selectedColumnType == 'bool') {
            formContentTemplate = `
                <div class="form-check form-check-inline">
                    <input class="form-check-input" type="radio" name="Keyword" value="1" checked><label class="form-check-label">True</label>
                </div>
                <div class="form-check form-check-inline">
                    <input class="form-check-input" type="radio" name="Keyword" value="0"><label class="form-check-label">False</label>
                </div>`;
        } else if (selectedColumnType == "DateTime") {
            let years = [];
            for (var i = currentYear - 30; i <= currentYear; i++)
                years.push(i);

            formContentTemplate = `
                <div class="form-row">
                    <div class="col">
                        <select name="Year" class="form-control form-control-sm">`;

            for (var i = 0; i < years.length; i++)
                if (years[i] == currentYear)
                    formContentTemplate += `<option value="${years[i]}" selected="selected">${years[i]}</option>`;
                else
                    formContentTemplate += `<option value="${years[i]}">${years[i]}</option>`;

            formContentTemplate += `
                        </select>
                    </div>
                    <div class="col">
                        <select name="Month" class="form-control form-control-sm" onchange="checkAdvancedSearchMonth(this)">
                            <option value="0" selected="selected">---</option>`;
            for (var i = 1; i <= 12; i++)
                formContentTemplate += `<option value="${i}">${i}</option>`;

            formContentTemplate += `
                        </select>
                    </div>
                    <div class="col">
                        <select name="Day" class="form-control form-control-sm" onchange="checkAdvancedSearchDay(this)">
                            <option value="0" selected="selected">---</option>`;
            for (var i = 1; i <= 31; i++)
                formContentTemplate += `<option value="${i}">${i}</option>`;

            formContentTemplate += `
                        </select>
                    </div>
                    <div class="col-auto">
                        <a class="btn btn-primary btn-sm" onclick="setTodayForAdvancedSearchDate(this)">${translate('Today')}</a>
                    </div>
                </div>`;
        } else {
            if (selectedRelationType == SystemModelPropertyRelationType.none) {
                if (data.EnumValues.length > 0) {
                    options = '';
                    $.each(data.EnumValues, (i, v) => {
                        options += `<option value="${v.Value}">${v.Name}</option>`;
                    });

                    formContentTemplate = `<select name="Keyword" class="form-control form-control-sm">${options}</select>`;
                }
                else {
                    formContentTemplate = `<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="${translate('Type here...')}" >`;
                }
            } else {
                formContentTemplate = `
                    <div class="form-row">
                        <div class="col-auto">
                            <a class="btn btn-outline-primary btn-sm" onclick="searchInRelation(this)">${translate('See More')}</a>
                        </div>
                        <div class="col">
                            <input name="Keyword" class="form-control form-control-sm" type="text" placeholder="${translate('Type here...')}">
                        </div>
                    </div>`;
            }
        }
        template = template.replace('[FormContent2]', formContentTemplate);
        //[FormContent2] Completed

        outputData.Template = template;
        outputData.ModalName = modalName;
    }

    return outputData;
}

async function getSearchModal(model) {
    const data = await makeModalTemplate(model, MongoSearchTemplateType.full);

    $('body').append(data.Template);
    modalName = '#' + data.ModalName;
    searchModal = $(modalName);

    showSearchModal();
}

function closeSearchModal() {
    searchModal.modal('hide');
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

function makeTypeSelectOptions(colType, colRelType) {

    let input = '';
    let searchType = '<option value="eq">' + translate('Equals to') + '</option>' +
        '<option value="%a%">' + translate('Contains') + '</option>' +
        '<option value="a%">' + translate('Start with') + '</option>' +
        '<option value="%a">' + translate('End with') + '</option>' +
        '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';

    if (colType == 'int' || colType == 'long') {

        input = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + translate('Type here...') + '">';
        searchType = '<option value="=" selected="selected">' + translate('Equals to') + '</option>' +
            '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';

    }
    else if (colType == 'bool') {
        input = '<div class="form-check form-check-inline"><input class="form-check-input" type="radio" name="Keyword" value="1" checked><label class="form-check-label">True</label></div><div class="form-check form-check-inline"> <input class="form-check-input" type="radio" name="Keyword" value="0"><label class="form-check-label">False</label></div>';
        searchType = '<option value="=" selected="selected">' + translate('Equals to') + '</option>';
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
            '<div class="col"><select name="Day" class="form-control form-control-sm" onchange="checkAdvancedSearchDay(this)">' + dayOptions + '</select></div>' +
            '<div class="col-auto"><a class="btn btn-primary btn-sm" onclick="setTodayForAdvancedSearchDate(this)">' + translate('Today') + '</a></div>' +
            '</div>';
        searchType = '<option value="=" selected="selected">' + translate('Equals to') + '</option>' +
            '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';
    }
    else {
        if (colRelType == 'None') {
            let colTypeArr = colType.split('|');
            if (colTypeArr.length > 1) {

                var optTag = '';

                $.ajax({
                    async: false,
                    type: 'POST',
                    url: `/get-enum-values`,
                    data: {
                        'enumName': colTypeArr[0]
                    },
                    dataType: 'json',
                    beforeSend: function () {
                        blockUserAction();
                    },
                    success: function (r) {
                        $.each(r, function (i, v) {
                            optTag += `<option value="${v.Value}">${v.Name}</option>`;
                            input = '<select name="Keyword" class="form-control form-control-sm">' + optTag + '</select>';
                        });
                    },
                    error: function (e) {
                        notify(e.responseText, 'error');
                    },
                    complete: function () {
                        blockUserAction();
                    }
                });
                console.log(optTag);
                input = '<select name="Keyword" class="form-control form-control-sm">' + optTag + '</select>';

                if (colTypeArr[1].includes('enum'))
                    searchType = '<option value="eq">' + translate('Equals to') + '</option>' +
                        '<option value="%a%">' + translate('Contains') + '</option>';

            } else
                input = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + translate('Type here...') + '">';

        } else {
            input = '<div class="form-row">' +
                '<div class="col-auto"><a class="btn btn-outline-primary btn-sm" onclick="searchInRelation(this)">' + translate('See More') + '</a></div>' +
                '<div class="col"><input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + translate('Type here...') + '"></div>' +
                '</div>';

            searchType =
                '<option value="eq">' + translate('Equals to') + '</option>' +
                '<option value="a%">' + translate('Start with') + '</option>' +
                '<option value="%a">' + translate('End with') + '</option>' +
                '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';
        }
    }

    return { searchType, input };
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

async function newSearchCondition() {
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
        } else if (colType.includes('|enum'))
            keyword = $(lastForm).find('select[name=Keyword] option:selected').text();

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
        } else if (colType.includes('|enum'))
            newForm.find('select[name=Keyword]').val(formToMinimizeObject[7].value);
        else
            newForm.find('input[name=Keyword]').val(keyword);
        //remove old form
        $(lastForm).parent().remove();
        //get new condition template
        let template = await (await makeModalTemplate(searchModal.data('model'), MongoSearchTemplateType.partial)).Template;
        searchModal.find('.modal-body').append(template);
    } else {
        $(lastForm).find('input[name=Keyword]').focus();
        notify(translate('Form validation was failed. Please review your information.'), 'error');
    }
}

function checkAdvancedSearchMonth(t) {
    if ($(t).val() == 0)
        $(t).parent().next().find('select[name=Day]').val(0);
}

function checkAdvancedSearchDay(t) {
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

    if (relType == SystemModelPropertyRelationType.none) {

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

$(document).ready(function () {

});