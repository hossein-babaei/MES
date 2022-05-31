const ascIcon = '<i class="text-primary fa fa-long-arrow-up sort-icon"></i>',
    descIcon = '<i class="text-primary fa fa-long-arrow-down sort-icon"></i>';

let activeModal, activeModalCount = 0, zIndex = 1050, lastSortColumn = '', currentTableId = '', tableCacheName = '', tableColumns = [];

class DataModel {
    constructor(glue, conditionType, columnType, columnRelationType, column, status, type, keyword, year = '0', month = '0', day = '0') {
        this.Glue = glue;
        this.ConditionType = conditionType;
        this.ColumnType = columnType;
        this.ColumnRelationType = columnRelationType;
        this.Column = column;
        this.Status = status;
        this.Type = type;
        this.Keyword = keyword;
        this.Year = year;
        this.Month = month;
        this.Day = day;
    }

    setKeyword(keyword) {
        this.Keyword = keyword;
    }

    setYear(year) {
        this.Year = year;
    }

    setMonth(month) {
        this.Month = month;
    }

    setDay(day) {
        this.Day = day;
    }
}

function showSearchModal() {
    activeModal.on('hidden.bs.modal', function (event) {
        activeModalCount--;
        zIndex--;
        activeModal.remove();

        if (activeModalCount > 0)
            activeModal = $(`#advanced-search-modal${activeModalCount}`);
    });

    activeModal.on('show.bs.modal', function (event) {

        activeModal.css('z-index', zIndex);
        zIndex++;

        // set top and (right or left based on the current language) of modal
        let currentTop = parseInt(activeModal.css('top'));
        activeModal.css('top', (currentTop + 30) * (activeModalCount - 1));
        if (isRtl == 0) {
            let currentLeft = parseInt(activeModal.css('left'));
            activeModal.css('left', (currentLeft + 30) * (activeModalCount - 1));
        } else {
            let currentRight = parseInt(activeModal.css('right'));
            activeModal.css('right', (currentRight + 30) * (activeModalCount - 1));
        }

    });

    $(modalName).modal('show');
}

//type of template is GlobalSearchTemplateType in enums.js
//search type is GlobalSearchType in enums.js
async function makeModalTemplate(modelName, templateType, searchType) {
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
        if (templateType == GlobalSearchTemplateType.full || templateType == GlobalSearchTemplateType.fullWithGlue) {

            activeModalCount++;
            modalName = `advanced-search-modal${activeModalCount}`;

            template = `
<div class="modal fade" id="${modalName}" data-model="${modelName}" tabindex="-1" role="dialog" data-backdrop="static" aria-hidden="true">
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
                <div id="append-result"></div>
            </div>
        </div>
        <div class="modal-footer">
            <div class="w-100">
                <div class="row">
                    [Footer]
                    
                </div>
            </div>
        </div>
    </div>
</div>
</div>`;

            if (searchType == GlobalSearchType.notInitial) {
                template = template.replace('[Footer]', `
                    <div class="col-auto">
                        <button class="btn btn-secondary" type="button" data-dismiss="modal" onclick="moveResult(this)">${translate('Done')}</button>
                        <button class="btn btn-primary" type="button" onclick="submitSearch()">${translate('Submit')}</button>
                    </div>`);
            } else {
                template = template.replace('[Footer]', `
                    <div class="col">
                        <button class="btn btn-dark" onclick="resetAdvancedSearch()">${translate('Reset search')}</button>
                    </div>
                    <div class="col-auto">
                        <button class="btn btn-secondary" type="button" data-dismiss="modal">${translate('Cancel')}</button>
                        <button class="btn btn-primary" type="button" onclick="submitSearch()">${translate('Submit')}</button>
                    </div>`);
            }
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
        if (templateType == GlobalSearchTemplateType.full) {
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

            if (columnTranslate === undefined)
                options += `<option value="${v.Name}" data-type="${v.Type}" data-rel-type="${v.RelationType}" ${selected}>${v.Name}</option>`;
            else
                options += `<option value="${v.Name}" data-type="${v.Type}" data-rel-type="${v.RelationType}" ${selected}>${columnTranslate.Item2}</option>`;
        });

        formContentTemplate = formContentTemplate.replace('[SelectOptions]', options);

        let divClass = 'col-3';
        if (templateType == GlobalSearchTemplateType.full)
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
                formContentTemplate += `<option value="${years[i]}" ${years[i] == currentYear ? 'selected="selected"' : ''}>${years[i]}</option>`;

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
    let data,
        inputData = $(`#${currentTableId}`).next().val();
    if (inputData == '')
        data = await makeModalTemplate(model, GlobalSearchTemplateType.full, GlobalSearchType.initial);
    else
        data = await makeModalTemplate(model, GlobalSearchTemplateType.fullWithGlue, GlobalSearchType.initial);


    $('body').append(data.Template);

    modalName = '#' + data.ModalName;
    activeModal = $(modalName);

    if (inputData != '')
        makeSearchConditions();

    showSearchModal();
}

function makeSearchConditions() {
    const data = JSON.parse($(`#${currentTableId}`).next().val());
    $.each(data, (i, v) => {
        let glue = v.Glue,
            conditionType = v.ConditionType,
            colType = v.ColumnType,
            colRelType = v.ColumnRelationType,
            colName = v.Column,
            status = v.Status, //0 for Antonym and 1 for normal
            queryType = v.Type,
            keyword = v.Keyword,
            year = v.Year,
            month = v.Month,
            day = v.Day;

        if (colType == 'DateTime') {
            if (month == 0)
                keyword = year;
            else if (month > 0 && day == 0)
                keyword = `${year}/${month}`;
            else
                keyword = `${year}/${month}/${day}`;
        }

        if (colType.includes('|enum') || colType.includes('|commaSeparatedEnum')) {
            var enumList;
            //getting enum name from server to generate condition title
            let colTypeArr = colType.split('|');
            $.ajax({
                async: false,
                type: 'POST',
                url: `/get-enum-values`,
                data: {
                    'enumName': colTypeArr[0]
                },
                dataType: 'json',
                success: function (r) {
                    enumList = r;
                    keyword = r[r.findIndex(a => a.Value == keyword)].Name;
                },
                error: function (e) {
                    notify(e.responseText, 'error');
                }
            });
        }

        let minimizedConditionTitle = generateMinimizedConditionTitle(glue, colName, status, queryType, keyword);
        let newId = `condition-${Date.now()}`;
        let minimizedConditionTemplate = '';
        if (conditionType == 'readonly') {
            let readOnlyForm = '<form>' +
                '<input type="hidden" name="Glue" value="' + glue + '" />' +
                '<input type="hidden" name="ConditionType" value="' + conditionType + '" />' +
                '<input type="hidden" name="ColumnType" value="' + colType + '" />' +
                '<input type="hidden" name="ColumnRelationType" value="' + colRelType + '" />' +
                '<input type="hidden" name="Column" value="' + colName + '" />' +
                '<input type="hidden" name="Status" value="' + status + '" />' +
                '<input type="hidden" name="Type" value="' + queryType + '" />' +
                '<input type="hidden" name="Keyword" value="' + keyword + '" />' +
                '</form>';
            //appending minimized condition
            $(modalName).find('.head-row .row').append('<div class="col-auto min-con-container" id="' + newId + '"><div class="minimized-condition"><div class="d-none">' + readOnlyForm + '</div><span class="condition-title">' + minimizedConditionTitle + '</span></div></div>');
        } else
            minimizedConditionTemplate = '<div class="col-auto min-con-container" id="' + newId + '"><div class="minimized-condition"><div class="d-none">' + makeFormContent(glue, conditionType, colType, colRelType, colName, status, queryType, v.Keyword, year, month, day, enumList) + '</div><span class="condition-title">' + minimizedConditionTitle + '</span><span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span><span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span></div></div>';

        activeModal.find('.head-row .row').append(minimizedConditionTemplate);
    })
}

function makeFormContent(glue, conditionType, columnType, relationType, column, status, type, keyword, year, month, day, enumList) {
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

    //making [FormContent1] html
    let formContentTemplate = '';
    if (glue == 'initial') {
        formContentTemplate = `
                    <div class="col-4">
                        <div class="form-group">
                            <input name="Glue" value="initial" type="hidden" />
                            <input name="ConditionType" value="${conditionType}" type="hidden" />
                            <input name="ColumnType" value="${columnType}" type="hidden" />
                            <input name="ColumnRelationType" value="${relationType}" type="hidden" />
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
                                <option value="and" ${glue == 'and' ? 'selected="selected"' : ''}>${translate('And')}</option>
                                <option value="or" ${glue == 'or' ? 'selected="selected"' : ''}>${translate('Or')}</option>
                            </select>
                        </div>
                        <input name="ConditionType" value="${conditionType}" type="hidden" />
                        <input name="ColumnType" value="${columnType}" type="hidden" />
                        <input name="ColumnRelationType" value="${relationType}" type="hidden" />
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

    let data = tableColumns.find(a => a.Model.Name == $(`#${currentTableId}`).data('model'));
    let options = '';
    $.each(data.Model.Properties, (i, v) => {
        let selected = '';
        if (v.Name == column)
            selected = 'selected="selected"';

        //finding translate
        const columnNameKey = data.Model.Name + "**" + v.Name;
        let columnTranslate = data.Translates[data.Translates.findIndex(a => a.Item1 == columnNameKey)];

        if (columnTranslate === undefined)
            options += `<option value="${v.Name}" data-type="${v.Type}" data-rel-type="${v.RelationType}" ${selected}>${v.Name}</option>`;
        else
            options += `<option value="${v.Name}" data-type="${v.Type}" data-rel-type="${v.RelationType}" ${selected}>${columnTranslate.Item2}</option>`;
    });

    formContentTemplate = formContentTemplate.replace('[SelectOptions]', options);

    let divClass = 'col-3';
    if (glue == 'initial')
        divClass = 'col-4';
    formContentTemplate += ` 
                <div class="${divClass}">
                    <div class="form-group">
                        <label class="label-sm">${translate('Status')}</label>
                        <select name="Status" class="form-control form-control-sm">
                            <option value="1" ${status == 1 ? 'selected="selected"' : ''}>${translate('Normal')}</option>
                            <option value="0" ${status == 0 ? 'selected="selected"' : ''} >${translate('Antonym (!)')}</option>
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


    if (columnType == 'string') {
        options = `<option value="eq" ${type == 'eq' ? 'selected="selected"' : ''}>${translate('Equals to')}</option>
                                <option value="%a%" ${type == '%a%' ? 'selected="selected"' : ''}>${translate('Contains')}</option>
                                <option value="a%" ${type == 'a%' ? 'selected="selected"' : ''}>${translate('Start with')}</option>
                                <option value="%a" ${type == '%a' ? 'selected="selected"' : ''}>${translate('End with')}</option>
                                <option value=">" ${type == '>' ? 'selected="selected"' : ''}>></option>
                                <option value="<" ${type == '<' ? 'selected="selected"' : ''}>&lt;</option>
                                <option value=">eq" ${type == '>eq' ? 'selected="selected"' : ''}>>=</option>
                                <option value="<eq" ${type == '<eq' ? 'selected="selected"' : ''}>&lt;=</option>`;
    } else if (columnType == "int" || columnType == "long" || columnType == "DateTime") {
        options = `<option value="eq" ${type == 'eq' ? 'selected="selected"' : ''}>${translate('Equals to')}</option>
                                <option value=">" ${type == '>' ? 'selected="selected"' : ''}>></option>
                                <option value="<" ${type == '<' ? 'selected="selected"' : ''}>&lt;</option>
                                <option value=">eq" ${type == '>eq' ? 'selected="selected"' : ''}>>=</option>
                                <option value="<eq" ${type == '<eq' ? 'selected="selected"' : ''}>&lt;=</option>`;
    } else if (columnType == "bool") {
        options = `<option value="%a%" ${type == '%a%' ? 'selected="selected"' : ''}>${translate('Contains')}</option>`;
    } else {
        options = `<option value="eq" ${type == 'eq' ? 'selected="selected"' : ''}>${translate('Equals to')}</option>`;

        if (relationType == SystemModelPropertyRelationType.none)
            options += `<option value="%a%" ${type == '%a%' ? 'selected="selected"' : ''}>${translate('Contains')}</option>`;

        options += `<option value="a%" ${type == 'a%' ? 'selected="selected"' : ''}>${translate('Start with')}</option>
                                <option value="%a" ${type == '%a' ? 'selected="selected"' : ''}>${translate('End with')}</option>
                                <option value=">" ${type == '>' ? 'selected="selected"' : ''}>></option>
                                <option value="<" ${type == '<' ? 'selected="selected"' : ''}>&lt;</option>
                                <option value=">eq" ${type == '>eq' ? 'selected="selected"' : ''}>>=</option>
                                <option value="<eq" ${type == '<eq' ? 'selected="selected"' : ''}>&lt;=</option>`;
    }

    formContentTemplate = formContentTemplate.replace('[SelectOptions]', options);

    template = template.replace('[FormContent1]', formContentTemplate);
    //[FormContent1] Completed

    //making [FormContent2] html
    if (columnType == 'bool') {
        formContentTemplate = `
                <div class="form-check form-check-inline">
                    <input class="form-check-input" type="radio" name="Keyword" value="1" ${keyword == 1 ? 'checked' : ''}><label class="form-check-label">True</label>
                </div>
                <div class="form-check form-check-inline">
                    <input class="form-check-input" type="radio" name="Keyword" value="0" ${keyword == 0 ? 'checked' : ''}><label class="form-check-label">False</label>
                </div>`;
    } else if (columnType == "DateTime") {
        let years = [];
        for (var i = currentYear - 30; i <= currentYear; i++)
            years.push(i);

        formContentTemplate = `
                <div class="form-row">
                    <div class="col">
                        <select name="Year" class="form-control form-control-sm">`;

        for (var i = 0; i < years.length; i++)
            formContentTemplate += `<option value="${years[i]}" ${years[i] == year ? 'selected="selected"' : ''}>${years[i]}</option>`;

        formContentTemplate += `
                        </select>
                    </div>
                    <div class="col">
                        <select name="Month" class="form-control form-control-sm" onchange="checkAdvancedSearchMonth(this)">
                            <option value="0" selected="selected">---</option>`;
        for (var i = 1; i <= 12; i++)
            formContentTemplate += `<option value="${i}" ${i == month ? 'selected="selected"' : ''}>${i}</option>`;

        formContentTemplate += `
                        </select>
                    </div>
                    <div class="col">
                        <select name="Day" class="form-control form-control-sm" onchange="checkAdvancedSearchDay(this)">
                            <option value="0" selected="selected">---</option>`;
        for (var i = 1; i <= 31; i++)
            formContentTemplate += `<option value="${i}" ${i == day ? 'selected="selected"' : ''}>${i}</option>`;

        formContentTemplate += `
                        </select>
                    </div>
                    <div class="col-auto">
                        <a class="btn btn-primary btn-sm" onclick="setTodayForAdvancedSearchDate(this)">${translate('Today')}</a>
                    </div>
                </div>`;
    } else {
        if (relationType == SystemModelPropertyRelationType.none) {
            if (enumList.length > 0) {
                options = '';
                $.each(enumList, (i, v) => {
                    options += `<option value="${v.Value}" ${keyword == v.Value ? 'selected="selected"' : ''}>${v.Name}</option>`;
                });

                formContentTemplate = `<select name="Keyword" class="form-control form-control-sm">${options}</select>`;
            }
            else {
                formContentTemplate = `<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="${translate('Type here...')}" value="${keyword}">`;
            }
        } else {
            formContentTemplate = `
                    <div class="form-row">
                        <div class="col-auto">
                            <a class="btn btn-outline-primary btn-sm" onclick="searchInRelation(this)">${translate('See More')}</a>
                        </div>
                        <div class="col">
                            <input name="Keyword" class="form-control form-control-sm" type="text" placeholder="${translate('Type here...')}" value="${keyword}">
                        </div>
                    </div>`;
        }
    }
    template = template.replace('[FormContent2]', formContentTemplate);
    //[FormContent2] Completed

    return template;
}

function closeActiveModal() {
    activeModal.modal('hide');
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
        if (colRelType == SystemModelPropertyRelationType.none) {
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

async function newSearchCondition() {
    const forms = activeModal.find('.modal-body form');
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
        activeModal.find('.head-row .row').append(minimizedConditionTemplate);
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
        let template = await (await makeModalTemplate(activeModal.data('model'), GlobalSearchTemplateType.partial, GlobalSearchType.notInitial)).Template;
        activeModal.find('.modal-body').append(template);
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

async function searchInRelation(t) {
    const columnType = $(t).parents('form').find('input[name=ColumnType]').val(),
        columnName = columnType.replace('ICollection<', '').replace('>', '').replace('List<', '');

    const data = await makeModalTemplate(columnName, GlobalSearchTemplateType.full, GlobalSearchType.notInitial);

    $('body').append(data.Template);
    modalName = '#' + data.ModalName;
    activeModal = $(modalName);

    showSearchModal();
}

async function submitSearch() {
    let forms = activeModal.find('.modal-body form'),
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
            var formData = $(v).serializeArray();
            var data = new DataModel(formData[0].value, formData[1].value, formData[2].value, formData[3].value, formData[4].value, formData[5].value, formData[6].value, formData[7].value);
            if (data.columnType == 'DateTime') {
                data.setKeyword('');
                data.setYear(formData[7].value);
                data.setMonth(formData[8].value);
                data.setDay(formData[9].value);
            }
            dataList.push(data);
        }
        );

        let currentTable = $(`#${currentTableId}`);
        await getTableData(JSON.stringify(dataList), 1, currentTable.data('page-size'), currentTable.data('sort-column'), currentTable.data('sort-type'), currentTable.data('edit-controller'));
    } else {
        $(lastForm).find('input[name=Keyword]').get(0).focus();
        notify(translate('Form validation was failed. Please review your information.'), 'error');
    }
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
    let minimizedConditions = activeModal.find('.min-con-container');
    let firstItemId = minimizedConditions[0].attributes.id.nodeValue;

    let conditionToRemove = $(t).parents('.min-con-container');
    let thisItemId = conditionToRemove.attr('id');

    if (firstItemId == thisItemId) {
        if (minimizedConditions.length > 1) {
            //make next condition looks like first condition :)
            let nextConditionId = minimizedConditions[1].attributes.id.nodeValue;
            let nextCondition = activeModal.find(`#${nextConditionId}`);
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
            activeModal.find('.modal-body .new-row').html(hiddenForm);
            activeModal.find('.modal-body .new-row select[name=Column] option[value="' + selectedColumn + '"]').attr('selected', 'selected');
        }
    }

    conditionToRemove.remove();
}

function editMinimizedSearchCondition(t) {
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
    activeModalCount++;
    modalName = `advanced-search-modal${activeModalCount}`;

    const template = `
    <div class="modal fade" id="${modalName}" tabindex="-1" role="dialog" data-backdrop="static" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">${translate('Edit Condition')}</h5>
                    <button class="close" type="button" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <input name="id" value="${itemId}" type="hidden" />
                </div>
                <div class="modal-footer">
                    <button class="btn btn-secondary" type="button" data-dismiss="modal">${translate("Cancel")}</button>
                    <button class="btn btn-primary" type="button" onclick="saveAdvancedSearchEditCondition()">${translate("Save")}</button>
                </div>
            </div>
        </div>
    </div>`;

    $('body').append(template);
    modalName = '#' + modalName;
    activeModal = $(modalName);

    copy.appendTo(`${modalName} .modal-body`);

    showSearchModal();
}

function saveAdvancedSearchEditCondition() {
    const body = activeModal.find('.modal-body');
    const form = body.find('form')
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
    else if (colType.includes('|enum') || colType.includes('|commaSeparatedEnum'))
        keyword = form.find('select[name=Keyword] option:selected').text();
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

    closeActiveModal();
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
    closeActiveModal();
}

//This function changes the appearance of the search button based on existing conditions
function searchButtonHandler() {
    let btn = $(`#${currentTableId}`).parents('.card').find('button.search-btn'),
        cache = getLocalStorageValueWithExpiry(tableCacheName);

    if (cache.Input != null && cache.Input != '' && !btn.hasClass('active'))
        btn.addClass('active');

    if (cache.Input == null && cache.Input == '')
        btn.removeClass('active');
}

async function tableCacheHandler() {

    const controllerName = pathName.split('/')[1],
        urlParam = pathName.split('/')[3];

    if ($.trim(urlParam) == '')
        tableCacheName = `${currentTableId}-${controllerName}-cache`;
    else
        tableCacheName = `${currentTableId}-${controllerName}-${urlParam.toLowerCase()}-cache`;

    let cache = getLocalStorageValueWithExpiry(tableCacheName),
        table = $(`#${currentTableId}`),
        currentInputData = table.next().val(),
        currentSortData = {
            sortColumn: table.data('sort-column'),
            sortType: table.data('sort-type'),
            pageSize: table.data('page-size')
        };

    if (currentInputData != '') {

        let refreshData = false;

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
                await getTableData(cache.Input, 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);

            setToLocalStorageWithExpiry(tableCacheName,
                {
                    Input: cache.Input,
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
                if (cache.Input != '' && cache.Input != null)
                    await getTableData(cache.Input, 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);
                else
                    await getTableData(null, 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);
        } else
            setToLocalStorageWithExpiry(tableCacheName,
                {
                    Input: null,
                    PageSize: table.data('page-size'),
                    SortColumn: table.data('sort-column'),
                    SortType: table.data('sort-type'),
                    EditController: table.data('edit-controller')
                },
                20);

    }

    searchButtonHandler();
}

async function getTableData(input, pageNumber, pageSize, colName, sortType, editController) {
    let cacheId = $('input[name=cacheId]').val();

    await $.ajax({
        type: 'POST',
        url: $(`#${currentTableId}`).data('search-url'),
        data: {
            'Input': input,
            'PageNumber': pageNumber,
            'PageSize': pageSize,
            'SortBy': colName,
            'SortType': sortType,
            'cacheId': cacheId,
            'TargetControllerForEditUrl': editController
        },
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {

            let htmlObject = $($.parseHTML(r)),
                appendArea = $(`#${currentTableId}`).parents('.card'),
                cardHeader = htmlObject.find('.card-header'),
                cardBody = htmlObject.find('.card-body'),
                cardFooter = htmlObject.find('.card-footer');

            if (activeModalCount <= 1) {

                if (cardHeader.length > 0)
                    appendArea.find('.card-header').html(cardHeader.html());

                if (cardBody.length > 0)
                    appendArea.find('.card-body').html(cardBody.html());

                if (cardFooter.length > 0)
                    appendArea.find('.card-footer').html(cardFooter.html());

                if (activeModalCount > 0)
                    activeModal.modal('hide');

                //updating local storage cache after successful response
                let cache = getLocalStorageValueWithExpiry(tableCacheName);
                setToLocalStorageWithExpiry(tableCacheName,
                    {
                        Input: $(`#${currentTableId}`).next().val(),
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

                activeModal.find('#append-result').html('<div id="append">' + htmlStr + '</div>');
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
            blockUserAction();
            goUp();
            searchButtonHandler();
        }
    });
}

async function changePageSize(tag) {
    const
        tbl = $(`#${currentTableId}`),
        sortType = 'desc',
        pageNumber = 1,
        pageSize = $(tag).val(),
        editController = tbl.data('edit-controller');

    let colName = 'reset';
    if (lastSortColumn != '')
        colName = lastSortColumn;

    let input = tbl.next().val();

    await getTableData(input, pageNumber, pageSize, colName, sortType, editController);
}

async function paginationHandler(pageNumber) {
    const
        tbl = $(`#${currentTableId}`),
        sortType = tbl.data('sort-type'),
        pageSize = tbl.data('page-size'),
        editController = tbl.data('edit-controller');

    let colName = 'reset';
    if (lastSortColumn != '')
        colName = lastSortColumn;

    let input = tbl.next().val();

    await getTableData(input, pageNumber, pageSize, colName, sortType, editController);
}

function resetAdvancedSearch() {
    $(activeModal).modal('hide');

    let inputData = $(`#${currentTableId}`).next().val(),
        localStorageCacheInput = '';

    //extracting readonly conditions (They should not be removed)
    if (inputData != '') {
        let inputArr = JSON.parse(inputData),
            readOnlyInputs = [];

        $.each(inputArr, function (i, v) {
            let conditionType = v.ConditionType;
            if (conditionType == 'readonly')
                readOnlyInputs.push(v);
        });

        if (readOnlyInputs.length > 0) {
            localStorageCacheInput = JSON.stringify(readOnlyInputs);
            $(`#${currentTableId}`).next().val(localStorageCacheInput);
        }
    }

    //updating local storage cache with new input
    let cache = getLocalStorageValueWithExpiry(tableCacheName);
    setToLocalStorageWithExpiry(tableCacheName,
        {
            Input: localStorageCacheInput,
            PageSize: cache.PageSize,
            SortColumn: cache.SortColumn,
            SortType: cache.SortType,
            EditController: cache.EditController
        },
        20);

    //refresh table data
    let input = localStorageCacheInput;

    getTableData(input, 1, cache.PageSize, cache.SortColumn, cache.SortType, cache.EditController);
}

//click event for table head (th) to sort the result
$(document).on('click', 'table.sortable th', function () {
    const
        th = $(this),
        colName = th.data('col'),
        table = th.parents('table'),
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
    } else {
        if (sortType == 'desc')
            sortType = 'asc';
        else
            sortType = 'desc';
    }

    let input = table.next().val();

    getTableData(input, pageNumber, pageSize, colName, sortType, editController);
});

$(document).ready(function () {
    //chaking sortable table exist in page to proccess local storage cache
    if ($('table.sortable').length > 0) {

        currentTableId = $('table.sortable').attr('id');
        tableCacheHandler();

    }
});