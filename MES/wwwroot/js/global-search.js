class ContainerNodeModel {
    constructor(glue, items = [], containers = []) {
        this.Glue = glue;
        this.Items = items;
        this.Containers = containers;
    }

    setItems(items) {
        this.Items.push(items);
    }

    setContainers(containers) {
        this.Containers.push(containers);
    }
}

class ItemsModel {
    constructor(column, status, relationType, operator, keyword, conditionType, columnType) {
        this.Column = column;
        this.Status = status;
        this.RelationType = relationType;
        this.Operator = operator;
        this.Keyword = keyword;
        this.ConditionType = conditionType;
        this.ColumnType = columnType;
    }
}

class PageDataModel {
    constructor(columnName, sortType, pageSize, pageNumber, editController, searchJsonData) {
        this.ColumnName = columnName;
        this.SortType = sortType;
        this.PageSize = pageSize;
        this.PageNumber = pageNumber;
        this.EditController = editController;
        this.SearchJsonData = searchJsonData;
    }

    setColumnName(columnName) {
        this.ColumnName = columnName;
    }
}

const ascIcon = '<i class="text-primary fa fa-long-arrow-up sort-icon"></i>',
    descIcon = '<i class="text-primary fa fa-long-arrow-down sort-icon"></i>';

let activeModal, lookupPlaceHolderObject, lookupHiddenInputObject, lastKeywordBeforeOperatorChange,
    activeModalCount = 0, zIndex = 1050, currentSearchType = GlobalSearchType.initial,
    lastSortColumn = '', currentTableId = '', tableCacheName = '', initialLookupModelName = '', treeSearchUrl = '',
    tableColumns = [], selectedLookupIdList = [], readOnlyConditions = [], enumDataList = [],
    treeContainer = $('#tree-container'), isTree = treeContainer.length == 0 ? false : true;

async function showSearchModal() {
    activeModal.on('hidden.bs.modal', function (event) {
        activeModalCount--;
        zIndex--;
        activeModal.remove();

        if (activeModalCount > 0) {

            if (activeModalCount == 1) {
                if (currentSearchType == GlobalSearchType.notInitial) {
                    if (!isTree)
                        currentSearchType = GlobalSearchType.initial;
                    else
                        currentSearchType = GlobalSearchType.initialTree;
                }
                else if (currentSearchType == GlobalSearchType.notInitialLookup)
                    currentSearchType = GlobalSearchType.initialLookup;
            }

            activeModal = $(`#global-search-modal${activeModalCount}`);
        } else {
            if (currentSearchType == GlobalSearchType.notInitial) {
                if (!isTree)
                    currentSearchType = GlobalSearchType.initial;
                else
                    currentSearchType = GlobalSearchType.initialTree;
            }
            else if (currentSearchType == GlobalSearchType.notInitialLookup)
                currentSearchType = GlobalSearchType.initialLookup;
        }

        if (!isTree) {
            if (activeModalCount == 0 || (activeModalCount == 1 && currentSearchType == GlobalSearchType.initial))
                currentTableId = $('table.sortable').attr('id');
            else
                currentTableId = activeModal.find('table').attr('id');
        } else {
            if (activeModalCount == 0 || (activeModalCount == 1 && currentSearchType == GlobalSearchType.initialTree))
                currentTableId = treeContainer.find('table').attr('id');
            else
                currentTableId = activeModal.find('table').attr('id');
        }

        selectedLookupIdList = [];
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

    activeModal.on('shown.bs.modal', function (event) {
        if (activeModalCount == 1 && currentSearchType == GlobalSearchType.initial)
            currentTableId = $('table.sortable').attr('id');
        else if (activeModalCount == 1 && currentSearchType == GlobalSearchType.initialTree)
            currentTableId = treeContainer.find('table').attr('id');
        else
            currentTableId = activeModal.find('table').attr('id');

        activeContainerHandler();
    });

    $(modalName).modal('show');

    //prevent form from submitting with enter key
    activeModal.find('form.main-form').on('submit', async (e) => {
        e.preventDefault();
        await newSearchCondition();
    });

    setTimeout(() => { activeModal.find('.keyword input').focus(); }, 600);
}

//type of template is GlobalSearchTemplateType in enums.js
//search type is GlobalSearchType in enums.js
async function makeModalTemplate(modelName, templateType, searchType, defaultColParam = '', preloadedInputJsonString = '') {
    currentSearchType = searchType;

    let data,
        outputData = { 'Template': '', 'ModalName': '' };

    if (tableColumns.length > 0 && tableColumns.findIndex(a => a.Model.Name == modelName) > -1)
        data = tableColumns.find(a => a.Model.Name == modelName);
    else {
        await $.ajax({
            type: 'POST',
            url: '/global-search',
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
            modalName = `global-search-modal${activeModalCount}`;

            template = `
<div class="modal fade" id="${modalName}" data-model="${modelName}" tabindex="-1" role="dialog" data-backdrop="static" aria-hidden="true">
<div class="modal-dialog modal-lg">
    <div class="modal-content">
        <div class="modal-header">
            <h5 class="modal-title">${translate('Global Search')}</h5>
            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
            </button>
        </div>
        <div class="modal-body">
            <div class="new-row">
                <form class="form-row position-relative main-form">
                    <div class="col-12">
                        <div class="form-row">
                            [FormContent1]
                        </div>
                    </div>
                    <div class="col-12 keyword">
                        <div class="row">
                            <div class="col">
                                [FormContent2]
                            </div>
                            <div class="col-auto">
                                <button type="button" class="btn btn-primary btn-sm" onclick="newSearchCondition()">${translate('Add condition')}</button>
                            </div>
                        </div>
                    </div>
                </form>
            </div>
            <div id="read-only"></div>
            <div id="playground">
                <div class="h-container"></div>
            </div>
            <div id="append-result">
                [AppendResult]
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

            //getting lookup data
            if (searchType != GlobalSearchType.initial && searchType != GlobalSearchType.initialTree) {
                await $.ajax({
                    type: 'POST',
                    url: data.Model.SearchPath,
                    data: {
                        'Input': preloadedInputJsonString == '' ? {} : preloadedInputJsonString,
                        'PageNumber': 1,
                        'PageSize': 10,
                        'SortBy': 'reset',
                        'SortType': 'desc',
                        'SearchType': currentSearchType,
                        'cacheId': '',
                        'TargetControllerForEditUrl': ''
                    },
                    dataType: 'html',
                    beforeSend: function () {
                        blockUserAction();
                    },
                    success: function (r) {

                        //getting selected values from previous modal keyword input (used for edit condition)
                        if (typeof (activeModal) != 'undefined') {
                            let keywordValue = activeModal.find('input[name=Keyword]').val();
                            if (keywordValue != '') {
                                if (keywordValue.indexOf('||') > -1)
                                    selectedLookupIdList = keywordValue.split('||');
                                else
                                    selectedLookupIdList.push(keywordValue);
                            } else
                                selectedLookupIdList = [];
                        }
                        //

                        let htmlObject = $($.parseHTML(r)),
                            cardBody = htmlObject.find('.card-body'),
                            cardFooter = htmlObject.find('.card-footer');

                        cardBody.find('table').addClass(['table-hover', 'mt-3', 'mb-0']).removeClass('m-0');
                        cardBody.find('table .d-none').removeClass('d-none');

                        if (searchType == GlobalSearchType.initialLookup)
                            $.each(cardBody.find('table tbody input[type=checkbox]'), (i, v) => {
                                $(v).replaceWith(`<input class="form-check-input" type="radio" onchange="finishLookup(this)" name="Id" value="${$(v).val()}">`);
                            });
                        else
                            $.each(cardBody.find('table tbody input[type=checkbox]'), (i, v) => {
                                $(v).attr('onchange', 'tableCheckboxHandler(this)');
                            });

                        //processing selected Ids
                        if (selectedLookupIdList.length > 0) {
                            let checkBoxes = cardBody.find('table tbody input[type=checkbox]');
                            $.each(checkBoxes, (i, v) => {
                                if (selectedLookupIdList.findIndex(a => a == $(v).val()) > -1)
                                    $(v).attr('checked', true);
                            });
                        }

                        let htmlStr = '<div class="body mt-3">' + cardBody.html() + '</div>';

                        if (cardFooter.length > 0) {
                            //removing page size select
                            cardFooter.find('.w45p').parent().remove();
                            //
                            htmlStr += '<div class="footer mt-3">' + cardFooter.html() + '</div>';
                        }

                        template = template.replace('[AppendResult]', '<div id="append">' + htmlStr + '</div>');
                    },
                    error: function (e) {
                        notify(e.responseText, 'error');
                    },
                    complete: function () {
                        blockUserAction();
                    }
                });
            } else {
                template = template.replace('[AppendResult]', '');
            }


            if (searchType == GlobalSearchType.notInitial) {
                template = template.replace('[Footer]', `
                    <div class="col-auto">
                        <button class="btn btn-secondary btn-sm" type="button" data-dismiss="modal" onclick="moveResult()">${translate('Done')}</button>
                        <button class="btn btn-primary btn-sm" type="button" onclick="submitSearch()">${translate('Submit')}</button>
                    </div>`);
            } else if (searchType == GlobalSearchType.initialLookup) {
                template = template.replace('[Footer]', `
                    <div class="col-auto">
                        <button class="btn btn-primary btn-sm" type="button" onclick="submitSearch()">${translate('Submit')}</button>
                    </div>`);
            } else if (searchType == GlobalSearchType.notInitialLookup) {
                template = template.replace('[Footer]', `
                    <div class="col-auto">
                        <button class="btn btn-secondary btn-sm" type="button" data-dismiss="modal" onclick="moveResult()">${translate('Done')}</button>
                        <button class="btn btn-primary btn-sm" type="button" onclick="submitSearch()">${translate('Submit')}</button>
                    </div>`);
            } else {
                template = template.replace('[Footer]', `
                    <div class="col">
                        <button class="btn btn-dark btn-sm" onclick="resetAdvancedSearch()">${translate('Reset search')}</button>
                    </div>
                    <div class="col-auto">
                        <button class="btn btn-secondary btn-sm" type="button" data-dismiss="modal">${translate('Cancel')}</button>
                        <button class="btn btn-primary btn-sm" type="button" onclick="submitSearch()">${translate('Submit')}</button>
                    </div>`);
            }
        } else {
            template = `
            <form class="form-row position-relative main-form">
                    <div class="col-12">
                        <div class="form-row">
                            [FormContent1]
                        </div>
                    </div>
                    <div class="col-12 keyword">
                        <div class="row">
                            <div class="col">
                                [FormContent2]
                            </div>
                            <div class="col-auto">
                                <button type="button" class="btn btn-primary btn-sm" onclick="newSearchCondition()">${translate('Add condition')}</button>
                            </div>
                        </div>
                    </div>
                </form>`;
        }


        let defaultColumn;
        if (defaultColParam != '')
            defaultColumn = data.Model.Properties[data.Model.Properties.findIndex(a => a.Name == defaultColParam)];
        else
            defaultColumn = data.Model.Properties[data.Model.Properties.findIndex(a => a.Name == data.Model.DefaultSelectedProperty)];

        let selectedColumnType = defaultColumn.Type,
            selectedRelationType = defaultColumn.RelationType;

        //making [FormContent1] html
        let formContentTemplate = `
                    <div class="col-4">
                        <div class="form-group">
                            <label class="label-sm">${translate('Table column')}</label>
                            <select name="Column" class="form-control form-control-sm" onchange="searchColumnChange(this)">
                                [SelectOptions]
                            </select>
                        </div>
                    </div>`;

        let options = '';
        $.each(data.Model.Properties, (i, v) => {
            let selected = '';
            if (defaultColumn.Name == v.Name)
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

        formContentTemplate += ` 
                <div class="col-4">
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
                        <select name="Type" class="form-control form-control-sm" onchange="searchOperatorChangeHandler(this, ${SearchFormContentType.SearchForm})">
                            [SelectOptions]
                        </select>
                    </div>
                </div>`;

        if (selectedColumnType == 'string') {
            options = `<option value="eq">${translate('Equals to')}</option>
                                <option value="%a%">${translate('Contains')}</option>
                                <option value="a%">${translate('Start with')}</option>
                                <option value="%a">${translate('End with')}</option>
                                <option value="null">${translate('Equals to Empty')}</option>
                                <option value=">">></option>
                                <option value="<">&lt;</option>
                                <option value=">eq">>=</option>
                                <option value="<eq">&lt;=</option>`;
        } else if (selectedColumnType == "int" || selectedColumnType == "long" || selectedColumnType == "DateTime") {
            options = `<option value="eq">${translate('Equals to')}</option>
                                <option value="null">${translate('Equals to Empty')}</option>
                                <option value=">">></option>
                                <option value="<">&lt;</option>
                                <option value=">eq">>=</option>
                                <option value="<eq">&lt;=</option>`;

        } else if (selectedColumnType == "bool") {
            options = `<option value="%a%">${translate('Contains')}</option>`;
        } else {
            options = `<option value="eq">${translate('Equals to')}</option>
                                ${selectedRelationType == SystemModelPropertyRelationType.none ? '<option value="%a%">' + translate('Contains') + '</option>' : ''}
                                <option value="a%">${translate('Start with')}</option>
                                <option value="%a">${translate('End with')}</option>
                                ${selectedRelationType == SystemModelPropertyRelationType.none || selectedRelationType == SystemModelPropertyRelationType.many ? `<option value="null">${translate('Equals to Empty')}</option>` : ''}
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
                formContentTemplate = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + translate('Type here...') + '">';
            } else if (selectedRelationType == SystemModelPropertyRelationType.enum || selectedRelationType == SystemModelPropertyRelationType.enumList) {

                let options = '';
                if (data.EnumValues.length > 0) {
                    options = '';
                    $.each(data.EnumValues, (i, v) => {
                        options += `<option value="${v.Value}">${v.Name}</option>`;
                    });
                } else {
                    if (enumDataList.findIndex(a => a.EnumName == selectedColumnType) == -1) {
                        $.ajax({
                            async: false,
                            type: 'POST',
                            url: `/get-enum-values`,
                            data: {
                                'enumName': selectedColumnType
                            },
                            dataType: 'json',
                            beforeSend: function () {
                                blockUserAction();
                            },
                            success: function (r) {
                                //pushing to enum list
                                enumDataList.push({ 'EnumName': columnType, 'EnumItems': r });

                                $.each(r, function (i, v) {
                                    options += `<option value="${v.Value}">${v.Name}</option>`;
                                });
                            },
                            error: function (e) {
                                notify(e.responseText, 'error');
                            },
                            complete: function () {
                                blockUserAction();
                            }
                        });
                    } else {
                        $.each(enumDataList.find(a => a.EnumName == selectedColumnType).EnumItems, function (i, v) {
                            options += `<option value="${v.Value}">${v.Name}</option>`;
                        });
                    }
                }

                formContentTemplate = `<select name="Keyword" class="form-control form-control-sm">${options}</select>`;

            } else {
                formContentTemplate = `
                    <div class="form-row">
                        <div class="col-auto">
                            <a class="btn btn-outline-primary btn-sm" onclick="searchInRelation('${selectedColumnType}', ${(currentSearchType == GlobalSearchType.notInitial || currentSearchType == GlobalSearchType.notInitialLookup) ?
                        currentSearchType : currentSearchType == GlobalSearchType.initial ? GlobalSearchType.notInitial : GlobalSearchType.notInitialLookup})">${translate('See More')}</a>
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

async function globalSearch(model) {
    let data = await makeModalTemplate(model, GlobalSearchTemplateType.full, !isTree ? GlobalSearchType.initial : GlobalSearchType.initialTree),
        inputData = $(`#${currentTableId}`).next().val();

    $('body').append(data.Template);

    modalName = '#' + data.ModalName;
    activeModal = $(modalName);

    if (inputData != '') {
        let jsonData = JSON.parse(inputData),
            pgArea = activeModal.find('#playground .h-container'),
            normalConditions = jsonData.Items.filter(a => a.ConditionType == GlobalSearchConditionType.normal);

        readOnlyConditions = jsonData.Items.filter(a => a.ConditionType == GlobalSearchConditionType.readOnly);

        if (readOnlyConditions.length > 0) {
            let appendArea = activeModal.find('#read-only');
            appendArea.html('<hr /><div class="h-container"></div>');
            $.each(readOnlyConditions, (i, v) => {
                appendArea.find('.h-container').append(makeReadOnlyCondition(v));
            });
        }

        if (normalConditions.length > 0) {
            activeModal.find('#playground').prepend('<hr />');

            jsonData.Items = jsonData.Items.filter(a => a.ConditionType == GlobalSearchConditionType.normal);
            pgArea.html(convertObjectToHtml(jsonData, 0));

            pgArea.find('.condition-title').not('move').addClass('move').attr('draggable', true).attr('ondragstart', 'dragItem(event)').attr('ondragend', 'itemDragEndHandler(event)');
            containerRemoveButtonHandler();
        }
    }

    await showSearchModal();
}

function closeActiveModal() {
    activeModal.modal('hide');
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

function validateGlobalSearchForm(form) {
    if ($(form).find('select[name=Type]').val() == 'null')
        return true;

    let modelData = tableColumns.find(a => a.Model.Name == activeModal.data('model'));
    let propertyData = modelData.Model.Properties.find(a => a.Name == $(form).find('select[name=Column]').val());

    if (propertyData.RelationType == SystemModelPropertyRelationType.none) {

        const colType = propertyData.Type;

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

        const input = $(form).find('[name=Keyword]').val();

        if ($.trim(input) == '')
            return false;
    }

    return true;
}

function searchColumnChange(t) {
    const
        colType = $(t).find(':selected').data('type'),
        form = $(t).parents('form'),
        colRelType = $(t).find(':selected').data('rel-type');

    let result = makeTypeSelectOptions(colType, colRelType);

    form.find('select[name=Type]').html(result.searchType);
    form.find('.keyword').html(`<div class="row">
                                    <div class="col">
                                        ${result.input}
                                    </div>
                                    <div class="col-auto">
                                        <button type="button" class="btn btn-primary btn-sm" onclick="newSearchCondition()">${translate('Add condition')}</button>
                                    </div>
                                </div>`);
}

function makeTypeSelectOptions(colType, colRelType) {

    let input = '';
    let searchType = '<option value="eq">' + translate('Equals to') + '</option>' +
        '<option value="%a%">' + translate('Contains') + '</option>' +
        '<option value="a%">' + translate('Start with') + '</option>' +
        '<option value="%a">' + translate('End with') + '</option>' +
        '<option value="null">' + translate('Equals to Empty') + '</option>' +
        '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';

    if (colType == 'int' || colType == 'long') {

        input = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + translate('Type here...') + '">';
        searchType = '<option value="eq" selected="selected">' + translate('Equals to') + '</option>' +
            '<option value="null">' + translate('Equals to Empty') + '</option>' +
            '<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>';

    }
    else if (colType == 'bool') {
        input = '<div class="form-check form-check-inline"><input class="form-check-input" type="radio" name="Keyword" value="1" checked><label class="form-check-label">True</label></div><div class="form-check form-check-inline"> <input class="form-check-input" type="radio" name="Keyword" value="0"><label class="form-check-label">False</label></div>';
        searchType = '<option value="eq" selected="selected">' + translate('Equals to') + '</option>';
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
        searchType = `<option value="eq" selected="selected">${translate('Equals to')}</option>
                                <option value="null">${translate('Equals to Empty')}</option>
                                <option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>`;
    }
    else {
        if (colRelType == SystemModelPropertyRelationType.none) {
            input = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + translate('Type here...') + '">';
        } else if (colRelType == SystemModelPropertyRelationType.enum || colRelType == SystemModelPropertyRelationType.enumList) {
            let optTag = '';

            if (enumDataList.findIndex(a => a.EnumName == colType) == -1) {
                $.ajax({
                    async: false,
                    type: 'POST',
                    url: `/get-enum-values`,
                    data: {
                        'enumName': colType
                    },
                    dataType: 'json',
                    beforeSend: function () {
                        blockUserAction();
                    },
                    success: function (r) {

                        enumDataList.push({ 'EnumName': colType, 'EnumItems': r });

                        $.each(r, function (i, v) {
                            optTag += `<option value="${v.Value}">${v.Name}</option>`;
                        });
                    },
                    error: function (e) {
                        notify(e.responseText, 'error');
                    },
                    complete: function () {
                        blockUserAction();
                    }
                });
            } else {
                $.each(enumDataList.find(a => a.EnumName == colType).EnumItems, function (i, v) {
                    optTag += `<option value="${v.Value}">${v.Name}</option>`;
                });
            }
            input = '<select name="Keyword" class="form-control form-control-sm">' + optTag + '</select>';

            searchType = '<option value="eq">' + translate('Equals to') + '</option>' +
                '<option value="%a%">' + translate('Contains') + '</option>';
        } else {
            input = `<div class="form-row">
<div class="col-auto"><a class="btn btn-outline-primary btn-sm" onclick="searchInRelation('${colType}', 
${(currentSearchType == GlobalSearchType.notInitial || currentSearchType == GlobalSearchType.notInitialLookup) ?
                    currentSearchType : (currentSearchType == GlobalSearchType.initial || currentSearchType == GlobalSearchType.initialTree) ? GlobalSearchType.notInitial : GlobalSearchType.notInitialLookup})">${translate('See More')}</a></div>
<div class="col"><input name="Keyword" class="form-control form-control-sm" type="text" placeholder="${translate('Type here...')}"></div>
</div>`;

            searchType = `<option value="eq">${translate('Equals to')}</option>
<option value="a%">${translate('Start with')}</option>
<option value="%a">${translate('End with')}</option>
${colRelType == SystemModelPropertyRelationType.many ? `<option value="null">${translate('Equals to Empty')}</option>` : ''}
<option value=">">></option><option value="<"><</option><option value=">eq">>=</option><option value="<eq"><=</option>`;
        }
    }

    return { searchType, input };
}

async function searchInRelation(columnType, searchType) {
    try {
        const columnName = columnType.replace('ICollection<', '').replace('>', '').replace('List<', ''),
            data = await makeModalTemplate(columnName, GlobalSearchTemplateType.full, searchType);

        $('body').append(data.Template);
        modalName = '#' + data.ModalName;
        activeModal = $(modalName);

        await showSearchModal();
    }
    catch (e) {
        activeModalCount = $('.modal[data-model]').length;
    }
}

async function globalLookup(modelName, placeHolderObj, hiddenInputObj, readOnlyConditionList = []) {
    const cacheName = `${modelName}-lookup`,
        cache = getLocalStorageValueWithExpiry(cacheName);

    let readOnlyConditionsAppendArea,
        data;

    if (cache != '{}' && cache != null) {
        let jsonData = JSON.parse(cache);

        if (readOnlyConditionList.length > 0) {
            data = await makeModalTemplate(modelName, GlobalSearchTemplateType.full, GlobalSearchType.initialLookup, '', JSON.stringify(jsonData.Items.push(readOnlyConditionList)));
        } else
            data = await makeModalTemplate(modelName, GlobalSearchTemplateType.full, GlobalSearchType.initialLookup, '', cache);

        $('body').append(data.Template);

        modalName = '#' + data.ModalName;
        activeModal = $(modalName);

        readOnlyConditionsAppendArea = activeModal.find('#read-only');

        const pgArea = activeModal.find('#playground .h-container');

        activeModal.find('#playground').prepend('<hr />');
        pgArea.html(convertObjectToHtml(jsonData, 0));

        pgArea.find('.condition-title').not('move').addClass('move').attr('draggable', true).attr('ondragstart', 'dragItem(event)').attr('ondragend', 'itemDragEndHandler(event)');
        containerRemoveButtonHandler();
    } else {
        if (readOnlyConditionList.length > 0)
            data = await makeModalTemplate(modelName, GlobalSearchTemplateType.full, GlobalSearchType.initialLookup, '', JSON.stringify(new ContainerNodeModel('', readOnlyConditionList)));
        else
            data = await makeModalTemplate(modelName, GlobalSearchTemplateType.full, GlobalSearchType.initialLookup);

        $('body').append(data.Template);
        modalName = '#' + data.ModalName;
        activeModal = $(modalName);

        readOnlyConditionsAppendArea = activeModal.find('#read-only');
    }

    if (readOnlyConditionList.length > 0) {
        readOnlyConditions = readOnlyConditionList;

        readOnlyConditionsAppendArea.html('<hr /><div class="h-container"></div>');
        $.each(readOnlyConditions, (i, v) => {
            readOnlyConditionsAppendArea.find('.h-container').append(makeReadOnlyCondition(v));
        });
    }

    initialLookupModelName = modelName;
    lookupHiddenInputObject = hiddenInputObj;
    lookupPlaceHolderObject = placeHolderObj;
    await showSearchModal();

}

function finishLookup(radio) {
    let propertyValues = [],
        value = $(radio).val(),
        modelData = tableColumns.find(a => a.Model.Name == initialLookupModelName);

    lookupHiddenInputObject.val(value).trigger('change');

    $.each(modelData.Model.Properties, (i, v) => {
        if (v.LookupDisplayValue) {
            let dataInitialVal = $(radio).parents('tr').find(`td[data-col-name=${v.Name}]`).data('initial-val');
            if (dataInitialVal == '' || dataInitialVal === undefined)
                propertyValues.push($(radio).parents('tr').find(`td[data-col-name=${v.Name}]`).text())
            else
                propertyValues.push(dataInitialVal);
        }
    });

    $.each(propertyValues, (i, v) => {
        if (i == 0)
            lookupPlaceHolderObject.val(v);
        else {
            if (propertyValues[i - 1] != v)
                lookupPlaceHolderObject.val(`${lookupPlaceHolderObject.val()} - ${v}`);
        }
    });

    //handling cache
    let result;
    if (activeModal.find('#playground > .h-container > .gs-condition-container').length == 0)
        result = JSON.stringify(convertSearchHtmlToJson(activeModal.find('#playground > .h-container > .min-con-container')));
    else
        result = JSON.stringify(convertSearchHtmlToJson(activeModal.find('#playground > .h-container > .gs-condition-container')));

    setToLocalStorageWithExpiry(`${activeModal.data('model')}-lookup`, result, 20);

    closeActiveModal();
}

function moveResult() {
    //find previous modal and move selected ids to form
    const prevModal = $(`#global-search-modal${activeModalCount - 1}`);

    let toRequiredString = '';

    $.each(selectedLookupIdList, function (i, v) {
        if (i == selectedLookupIdList.length - 1)
            toRequiredString += v;
        else
            toRequiredString += `${v}||`;
    });

    prevModal.find('.modal-body form input[name=Keyword]').val(toRequiredString);
    closeActiveModal();
}

function tableCheckboxHandler(checkbox) {
    let value = $(checkbox).val();

    if ($(checkbox).is(':checked'))
        selectedLookupIdList.push(value);
    else
        selectedLookupIdList.splice(selectedLookupIdList.findIndex(a => a == value), 1);
}

function generateMinimizedConditionTitle(colName, colType, relType, status, queryType, keyword) {
    if (queryType == '%a%')
        queryType = translate('Contains');
    else if (queryType == 'a%')
        queryType = translate('Start with');
    else if (queryType == '%a')
        queryType = translate('End with');
    else if (queryType == 'eq')
        queryType = '=';
    else if (queryType == '>eq')
        queryType = '>=';
    else if (queryType == '<eq')
        queryType = '<=';
    else if (queryType == 'null')
        queryType = '= ' + translate('null')

    if (relType == SystemModelPropertyRelationType.enum || relType == SystemModelPropertyRelationType.enumList) {
        let enumItem = enumDataList.find(a => a.EnumName == colType).EnumItems;
        keyword = enumItem[enumItem.findIndex(a => a.Value == keyword)].Name;
    }

    if (status == 0)
        return `!(${colName} ${queryType}${keyword == '' || keyword === undefined ? '' : ' ' + keyword})`;
    else
        return `${colName} ${queryType}${keyword == '' || keyword === undefined ? '' : ' ' + keyword}`;
}

function removeMinimizedSearchCondition(t) {
    let item = $(t).parents('.min-con-container'),
        parentContainer = item.closest('.gs-condition-container');

    item.remove();

    let itemsAndContainers = parentContainer.find('> .gs-body > div > div');
    if (itemsAndContainers.length < 2)
        parentContainer.replaceWith(itemsAndContainers);

    if (itemsAndContainers.length == 0)
        activeModal.find('#playground hr').remove();

    sortPlaygroundItems();
    activeContainerHandler();
}

async function editMinimizedSearchCondition(t) {
    //getting form from minimized condition
    const container = $(t).parents('.min-con-container');
    let keyword = container.data('keyword');

    //append
    activeModalCount++;
    modalName = `global-search-modal${activeModalCount}`;

    const template = `
    <div class="modal fade" id="${modalName}" data-model="${activeModal.data('model')}" tabindex="-1" role="dialog" data-backdrop="static" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">${translate('Edit Condition')}</h5>
                    <button class="close" type="button" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <input name="id" value="${container.prop('id')}" type="hidden" />
                    ${makeFormContent(container.data('column'), container.data('status'), container.data('operator'), keyword, SearchFormContentType.EditForm)}
                </div>
                <div class="modal-footer">
                    <button class="btn btn-secondary btn-sm" type="button" data-dismiss="modal">${translate("Cancel")}</button>
                    <button class="btn btn-primary btn-sm" type="button" onclick="saveAdvancedSearchEditCondition()">${translate("Save")}</button>
                </div>
            </div>
        </div>
    </div>`;

    $('body').append(template);
    modalName = '#' + modalName;
    activeModal = $(modalName);

    //prevent form from submitting with enter key
    activeModal.find('form').on('submit', (e) => {
        e.preventDefault();
        saveAdvancedSearchEditCondition();
    });

    await showSearchModal();
}

//formType is SearchFormContentType in enum.js
function makeFormContent(column, status, type, keyword, formType) {
    template = `
                <form class="form-row position-relative">
                    <div class="col-12">
                        <div class="form-row">
                            [FormContent1]
                        </div>
                    </div>
                    <div class="col-12 keyword">
${formType == SearchFormContentType.SearchForm ?
            `<div class="row">
                            <div class="col">
                                [FormContent2]
                            </div>
                            <div class="col-auto">
                                <button type="button" class="btn btn-primary btn-sm" onclick="newSearchCondition()">${translate('Add condition')}</button>
                            </div>
                        </div>`
            :
            `<div>[FormContent2]</div>`
        }
                    </div>
                </form>`;

    //making [FormContent1] html
    let formContentTemplate = `
                    <div class="col-4">
                        <div class="form-group">
                            <label class="label-sm">${translate('Table column')}</label>
                            <select name="Column" class="form-control form-control-sm" onchange="searchColumnChange(this)">
                                [SelectOptions]
                            </select>
                        </div>
                    </div>`;

    let data = tableColumns.find(a => a.Model.Name == activeModal.data('model')),
        columnData = data.Model.Properties.find(a => a.Name == column),
        columnType = columnData.Type,
        relationType = columnData.RelationType,
        options = '';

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

    formContentTemplate += ` 
                <div class="col-4">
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
                        <select name="Type" class="form-control form-control-sm" onchange="searchOperatorChangeHandler(this, ${formType})">
                            [SelectOptions]
                        </select>
                    </div>
                </div>`;


    if (columnType == 'string') {
        options = `<option value="eq" ${type == 'eq' ? 'selected="selected"' : ''}>${translate('Equals to')}</option>
                                <option value="%a%" ${type == '%a%' ? 'selected="selected"' : ''}>${translate('Contains')}</option>
                                <option value="a%" ${type == 'a%' ? 'selected="selected"' : ''}>${translate('Start with')}</option>
                                <option value="%a" ${type == '%a' ? 'selected="selected"' : ''}>${translate('End with')}</option>
                                <option value="null" ${type == 'null' ? 'selected="selected"' : ''}>${translate('Equals to Empty')}</option>
                                <option value=">" ${type == '>' ? 'selected="selected"' : ''}>></option>
                                <option value="<" ${type == '<' ? 'selected="selected"' : ''}>&lt;</option>
                                <option value=">eq" ${type == '>eq' ? 'selected="selected"' : ''}>>=</option>
                                <option value="<eq" ${type == '<eq' ? 'selected="selected"' : ''}>&lt;=</option>`;
    } else if (columnType == "int" || columnType == "long" || columnType == "DateTime") {
        options = `<option value="eq" ${type == 'eq' ? 'selected="selected"' : ''}>${translate('Equals to')}</option>
                                <option value="null" ${type == 'null' ? 'selected="selected"' : ''}>${translate('Equals to Empty')}</option>
                                <option value=">" ${type == '>' ? 'selected="selected"' : ''}>></option>
                                <option value="<" ${type == '<' ? 'selected="selected"' : ''}>&lt;</option>
                                <option value=">eq" ${type == '>eq' ? 'selected="selected"' : ''}>>=</option>
                                <option value="<eq" ${type == '<eq' ? 'selected="selected"' : ''}>&lt;=</option>`;
    } else if (columnType == "bool") {
        options = `<option value="%a%" ${type == '%a%' ? 'selected="selected"' : ''}>${translate('Contains')}</option>`;
    } else {
        options = `<option value="eq" ${type == 'eq' ? 'selected="selected"' : ''}>${translate('Equals to')}</option>
                                <option value="null" ${type == 'null' ? 'selected="selected"' : ''}>${translate('Equals to Empty')}</option>
                                ${relationType == SystemModelPropertyRelationType.none ? `<option value="=null">${translate('Contains')}</option>` : ''}
                                <option value="a%" ${type == 'a%' ? 'selected="selected"' : ''}>${translate('Start with')}</option>
                                <option value="%a" ${type == '%a' ? 'selected="selected"' : ''}>${translate('End with')}</option>
                                ${relationType == SystemModelPropertyRelationType.none || relationType == SystemModelPropertyRelationType.many ? `<option value="null" ${type == 'null' ? 'selected="selected"' : ''}>${translate('Equals to Empty')}</option>` : ''}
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
        let years = [],
            year = 0,
            month = 0,
            day = 0;

        keywordArr = [];
        if (keyword.toString().indexOf('/') > -1)
            keyword.split('/');
        else
            keywordArr.push(keyword);

        if (keywordArr.length == 1) {
            year = keywordArr[0];
        } else if (keywordArr.length == 2) {
            year = keywordArr[0];
            month = keywordArr[1];
        } else {
            year = keywordArr[0];
            month = keywordArr[1];
            day = keywordArr[2];
        }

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

            formContentTemplate = `<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="${translate('Type here...')}" value="${keyword}">`;

        } else if (relationType == SystemModelPropertyRelationType.enum || relationType == SystemModelPropertyRelationType.enumList) {

            options = '';

            if (enumDataList.findIndex(a => a.EnumName == columnType) == -1) {
                $.ajax({
                    async: true,
                    type: 'POST',
                    url: `/get-enum-values`,
                    data: {
                        'enumName': columnType
                    },
                    dataType: 'json',
                    success: function (r) {

                        enumDataList.push({ 'EnumName': columnType, 'EnumItems': r });

                        $.each(r, (i, v) => {
                            options += `<option value="${v.Value}" ${keyword == v.Value ? 'selected="selected"' : ''}>${v.Name}</option>`;
                        });
                    },
                    error: function (e) {
                        notify(e.responseText, 'error');
                    }
                });
            } else {
                let enumItem = enumDataList.find(a => a.EnumName == columnType).EnumItems;

                $.each(enumItem, (i, v) => {
                    options += `<option value="${v.Value}" ${keyword == v.Value ? 'selected="selected"' : ''}>${v.Name}</option>`;
                });
            }

            formContentTemplate = `<select name="Keyword" class="form-control form-control-sm">${options}</select>`;

        } else {
            formContentTemplate = `
                    <div class="form-row">
                        <div class="col-auto">
                            <a class="btn btn-outline-primary btn-sm" onclick="searchInRelation('${columnType}', ${(currentSearchType == GlobalSearchType.initial || currentSearchType == GlobalSearchType.initialTree) ? GlobalSearchType.notInitial :
                    currentSearchType == GlobalSearchType.initialLookup ? GlobalSearchType.notInitialLookup : currentSearchType})">${translate('See More')}</a>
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

function saveAdvancedSearchEditCondition() {
    const body = activeModal.find('.modal-body'),
        form = body.find('form'),
        minimizedConditionId = body.find('input[name=id]').val();

    let modelData = tableColumns.find(a => a.Model.Name == activeModal.data('model')),
        propertyData = modelData.Model.Properties.find(a => a.Name == form.find('select[name=Column]').val());

    let keyword,
        colType = propertyData.Type,
        colName = propertyData.Name,
        status = form.find('select[name=Status]').val(), //0 for Antonym and 1 for normal
        operator = form.find('select[name=Type]').val();

    if (colType == 'DateTime') {
        let year = form.find('select[name=Year]').val(),
            month = form.find('select[name=Month]').val(),
            day = form.find('select[name=Day]').val();

        if (month == 0)
            keyword = year;
        else if (month > 0 && day == 0)
            keyword = `${year}/${month}`;
        else
            keyword = `${year}/${month}/${day}`;
    } else {
        keyword = form.find('[name=Keyword]').val();
    }

    let minimizedConditionTitle = generateMinimizedConditionTitle(colName, colType, propertyData.RelationType, status, operator, keyword);

    let minimizedConditionTemplate = `<div class="min-con-container" id="${minimizedConditionId}"
                                            data-column="${colName}" data-status="${status}" data-operator="${operator}" data-relation-type="${propertyData.RelationType}" data-keyword="${keyword}" data-condition-type="${GlobalSearchConditionType.normal}" data-column-type="${colType}">
                                            <div class="minimized-condition">
                                                <span class="condition-title move" draggable="true" ondragstart="dragItem(event)" ondragend="itemDragEndHandler(event)">${minimizedConditionTitle}</span>
                                                <span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span>
                                                <span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span>
                                            </div>
                                        </div>`;

    $('#' + minimizedConditionId).replaceWith(minimizedConditionTemplate);

    closeActiveModal();
}

//data type is ItemsModel
function makeReadOnlyCondition(data) {
    let keyword = data.Keyword,
        colName = data.Column,
        status = data.Status, //0 for Antonym and 1 for normal
        operator = data.Operator,
        relType = data.RelationType,
        colType = data.ColumnType;

    let minimizedConditionTitle = generateMinimizedConditionTitle(colName, colType, relType, status, operator, keyword);

    return `<div class="min-con-container" id="condition-${Date.now()}"
                                            data-column="${colName}" data-status="${status}" data-operator="${operator}" data-relation-type="${relType}" data-keyword="${keyword}" data-condition-type="${GlobalSearchConditionType.readOnly}"  data-column-type="${colType}">
                                            <div class="minimized-condition">
                                                <span class="condition-title">${minimizedConditionTitle}</span>
                                            </div>
                                        </div>`;
}

async function newSearchCondition() {
    const form = activeModal.find('.modal-body .main-form');

    const formIsValid = validateGlobalSearchForm(form);
    if (formIsValid) {
        //minimize last condition
        let modelData = tableColumns.find(a => a.Model.Name == activeModal.data('model'));
        let propertyData = modelData.Model.Properties.find(a => a.Name == form.find('select[name=Column]').val());

        let keyword,
            colType = propertyData.Type,
            colName = propertyData.Name,
            relType = propertyData.RelationType,
            status = form.find('select[name=Status]').val(), //0 for Antonym and 1 for normal
            operator = form.find('select[name=Type]').val(),
            newId = `condition-${Date.now()}`;

        if (colType == 'DateTime') {
            let year = form.find('select[name=Year]').val(),
                month = form.find('select[name=Month]').val(),
                day = form.find('select[name=Day]').val();

            if (month == 0)
                keyword = year;
            else if (month > 0 && day == 0)
                keyword = `${year}/${month}`;
            else
                keyword = `${year}/${month}/${day}`;
        } else {
            keyword = form.find('[name=Keyword]').val();
        }

        let minimizedConditionTitle = generateMinimizedConditionTitle(colName, colType, relType, status, operator, keyword);

        let minimizedConditionTemplate = `<div class="min-con-container" id="${newId}"
                                            data-column="${colName}" data-status="${status}" data-operator="${operator}" data-relation-type="${relType}" data-keyword="${keyword}" data-condition-type="${GlobalSearchConditionType.normal}" data-column-type="${colType}">
                                            <div class="minimized-condition">
                                                <span class="condition-title">${minimizedConditionTitle}</span>
                                                <span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span>
                                                <span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span>
                                            </div>
                                        </div>`;


        addToPlayGround(minimizedConditionTemplate);

        //remove old form
        form.remove();
        //get new condition template
        let template = await (await makeModalTemplate(activeModal.data('model'), GlobalSearchTemplateType.partial, currentSearchType, propertyData.Name)).Template;
        activeModal.find('.modal-body .new-row').append(template);
        activeModal.find('.keyword input').focus();

        //prevent form from submitting with enter key
        activeModal.find('form.main-form').on('submit', async (e) => {
            e.preventDefault();
            await newSearchCondition();
        });
    } else {
        activeModal.find('.keyword input').focus();
        notify(translate('Form validation was failed. Please review your information.'), 'error');
    }
}

// data is PageDataModel
async function getTableData(data) {
    let searchUrl = $(`#${currentTableId}`).data('url'),
        cacheId = isTree ? sessionStorage.getItem('serverCacheId') : $('input[name=cacheId]').val(),
        dataSource = $('body').data('search-source'),
        modelInfo = tableColumns.find(a => a.Model.Name == activeModal.data('model'));

    // modelInfo is equals to undefined when the request sent from tableCache Handler; in this case we use data-search-url from table
    if (modelInfo !== undefined && !isTree) {
        let searchPath = modelInfo.Model.SearchPath;
        if (currentSearchType == GlobalSearchType.initial) {
            if (dataSource == 'cache')
                searchUrl = `${searchPath}Cache`;
            else
                searchUrl = searchPath;
        } else
            searchUrl = searchPath;
    }

    await $.ajax({
        type: 'POST',
        url: searchUrl,
        data: {
            'Input': data.SearchJsonData,
            'PageNumber': data.PageNumber,
            'PageSize': data.PageSize,
            'SortBy': data.ColumnName,
            'SortType': data.SortType,
            'SearchType': currentSearchType,
            'CacheId': cacheId,
            'TargetControllerForEditUrl': data.EditController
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

            if (currentSearchType == GlobalSearchType.initial) {

                if (cardHeader.length > 0)
                    appendArea.find('.card-header').html(cardHeader.html());

                if (cardBody.length > 0)
                    appendArea.find('.card-body').html(cardBody.html());

                if (cardFooter.length > 0)
                    appendArea.find('.card-footer').html(cardFooter.html());

                if (activeModalCount > 0)
                    closeActiveModal();

                //updating local storage cache after successful response
                let cache = getLocalStorageValueWithExpiry(tableCacheName);

                if (cache == null) {
                    setToLocalStorageWithExpiry(tableCacheName,
                        {
                            Input: $(`#${currentTableId}`).next().val(),
                            PageSize: data.PageSize,
                            SortColumn: data.ColumnName,
                            SortType: data.SortType,
                            EditController: data.EditController
                        },
                        20);
                } else {
                    setToLocalStorageWithExpiry(tableCacheName,
                        {
                            Input: $(`#${currentTableId}`).next().val(),
                            PageSize: data.PageSize != cache.PageSize ? data.PageSize : cache.pageSize,
                            SortColumn: data.ColumnName != cache.SortColumn ? data.ColumnName : cache.SortColumn,
                            SortType: data.SortType != cache.SortType ? data.SortType : cache.SortType,
                            EditController: cache.EditController
                        },
                        20);
                }

            } else if (currentSearchType == GlobalSearchType.initialTree) {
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
                closeActiveModal();
            } else {

                cardBody.find('table').addClass(['table-hover', 'mt-3', 'mb-0']).removeClass('m-0');
                cardBody.find('table .d-none').removeClass('d-none');

                if (currentSearchType == GlobalSearchType.initialLookup)
                    $.each(cardBody.find('table tbody input[type=checkbox]'), (i, v) => {
                        $(v).replaceWith(`<input class="form-check-input" type="radio" onchange="finishLookup(this)" name="Id" value="${$(v).val()}">`);
                    });
                else
                    $.each(cardBody.find('table tbody input[type=checkbox]'), (i, v) => {
                        $(v).attr('onchange', 'tableCheckboxHandler(this)');
                    });

                let htmlStr = '<div class="body mt-3">' + cardBody.html() + '</div>';

                if (cardFooter.length > 0) {
                    //removing page size select
                    cardFooter.find('.w45p').parent().remove();
                    //
                    htmlStr += '<div class="footer mt-3">' + cardFooter.html() + '</div>';
                }

                activeModal.find('#append-result').html('<div id="append">' + htmlStr + '</div>');
            }

            //appending arrow template
            if (currentSearchType != GlobalSearchType.initialTree) {
                if (data.ColumnName != 'reset')
                    if (data.SortType == 'asc')
                        $('table.sortable th[data-col=' + data.ColumnName + ']').append(ascIcon);
                    else
                        $('table.sortable th[data-col=' + data.ColumnName + ']').append(descIcon);
            }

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

async function submitSearch() {

    let result,
        tbl = $(`#${currentTableId}`),
        levelOneContainers = activeModal.find('#playground > .h-container > .gs-condition-container'),
        levelOneCondition = activeModal.find('#playground > .h-container > .min-con-container');

    //if we have one condition without container
    if (levelOneContainers.length == 0 && levelOneCondition.length > 0)
        result = convertSearchHtmlToJson(levelOneCondition);
    else if (levelOneContainers.length > 0 && levelOneCondition.length == 0)
        result = convertSearchHtmlToJson(levelOneContainers);

    //prevent submitting search without condition
    if (typeof (result) === 'undefined' || Object.keys(result).length == 0) {

        const formIsValid = validateGlobalSearchForm(activeModal.find('.modal-body .main-form'));

        //add current search form (if that valid) to the playground, then submit
        if (formIsValid) {
            await newSearchCondition().then(async () => {
                await submitSearch();
            });
        } else {
            activeModal.find('.keyword button').focus();
            notify(translate('There is no search condition. Insert at least one item.'), 'error');
        }


    } else {

        if (readOnlyConditions.length > 0) 
            $.each(readOnlyConditions, (i, v) => { result.Items.push(v) });

        await getTableData(new PageDataModel(lastSortColumn == '' ? 'reset' : lastSortColumn, tbl.data('sort-type'), tbl.data('page-size'), 1, tbl.data('edit-controller'), JSON.stringify(result)));
    }

    selectedLookupIdList = [];
}

function refreshTable(table) {

    //using reset at column name for refresh
    const
        tbl = $(table),
        colName = 'reset',
        sortType = 'desc',
        input = tbl.next().val(),
        modelName = tbl.data('model'),
        pageNumber = tbl.data('page'),
        pageSize = tbl.data('page-size'),
        editController = tbl.data('edit-controller');

    lastSortColumn = colName;

    getTableData(modelName, input, pageNumber, pageSize, colName, sortType, editController);
}

async function changePageSize(tag) {
    const tbl = $(`#${currentTableId}`),
        data = new PageDataModel(lastSortColumn == '' ? 'reset' : lastSortColumn, 'desc', $(tag).val(), 1, tbl.data('edit-controller'), tbl.next().val());

    await getTableData(data);
}

function advancedSearchPagingHandler(data, status, xhr) {

    let htmlObject = $($.parseHTML(data)),
        appendArea = $(`#${currentTableId}`).parents('.card'),
        cardHeader = htmlObject.find('.card-header'),
        cardBody = htmlObject.find('.card-body'),
        cardFooter = htmlObject.find('.card-footer');

    //appending arrow template
    let colName = cardBody.find('table').data('sort-column');
    if (colName != 'reset' && lastSortColumn != '' && lastSortColumn != 'reset')
        if (cardBody.find('table').data('sort-type') == 'asc')
            cardBody.find('table.sortable th[data-col=' + colName + ']').append(ascIcon);
        else
            cardBody.find('table.sortable th[data-col=' + colName + ']').append(descIcon);

    if (activeModalCount <= 1 && currentSearchType == GlobalSearchType.initial) {

        if (cardHeader.length > 0)
            appendArea.find('.card-header').html(cardHeader.html());

        if (cardBody.length > 0)
            appendArea.find('.card-body').html(cardBody.html());

        if (cardFooter.length > 0)
            appendArea.find('.card-footer').html(cardFooter.html());

        if (activeModal != undefined)
            closeActiveModal();

        goUp();

    } else {

        cardBody.find('table').addClass(['table-hover', 'mt-3', 'mb-0']).removeClass('m-0');
        cardBody.find('table .d-none').removeClass('d-none');

        if (currentSearchType == GlobalSearchType.initialLookup)
            $.each(cardBody.find('table tbody input[type=checkbox]'), (i, v) => {
                $(v).replaceWith(`<input class="form-check-input" type="radio" onchange="finishLookup(this)" name="Id" value="${$(v).val()}">`);
            });
        else
            $.each(cardBody.find('table tbody input[type=checkbox]'), (i, v) => {
                $(v).attr('onchange', 'tableCheckboxHandler(this)');
            });

        let htmlStr = '<div class="body mt-3">' + cardBody.html() + '</div>';

        if (cardFooter.length > 0) {
            //removing page size select
            cardFooter.find('.w45p').parent().remove();
            //
            htmlStr += '<div class="footer mt-3">' + cardFooter.html() + '</div>';
        }

        activeModal.find('#append-result').html('<div id="append">' + htmlStr + '</div>');

        //processing selected Ids
        if (selectedLookupIdList.length > 0) {
            let checkBoxes = activeModal.find('#append table tbody input[type=checkbox]');
            $.each(checkBoxes, (i, v) => {
                if (selectedLookupIdList.findIndex(a => a == $(v).val()) > -1)
                    $(v).attr('checked', true);
            });
        }
    }

}

async function paginationHandler(pageNumber) {
    const tbl = $(`#${currentTableId}`),
        data = new PageDataModel(lastSortColumn == '' ? 'reset' : lastSortColumn, tbl.data('sort-type'), tbl.data('page-size'), pageNumber, tbl.data('edit-controller'), tbl.next().val());

    await getTableData(data);
}

async function resetAdvancedSearch() {
    $(activeModal).modal('hide');

    if (currentSearchType == GlobalSearchType.initialTree) {
        $.ajax({
            type: 'DELETE',
            url: treeSearchUrl,
            data: {
                'cacheId': sessionStorage.getItem('serverCacheId')
            },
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
                searchButtonHandler();
            }
        });
    } else {

        let inputData = $(`#${currentTableId}`).next().val(),
            localStorageCacheInput = '';

        //extracting readonly conditions (They should not be removed)
        if (inputData != '') {
            let inputArr = JSON.parse(inputData),
                readOnlyInputs = inputArr.Items.filter(a => a.ConditionType == GlobalSearchConditionType.readOnly);

            if (readOnlyInputs.length > 0) {

                let containerNode = new ContainerNodeModel('');
                $.each(readOnlyInputs, (i, v) => {
                    containerNode.setItems(v);
                });

                localStorageCacheInput = JSON.stringify(containerNode);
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
        let input = localStorageCacheInput,
            data = new PageDataModel(cache.SortColumn, cache.sortType, cache.PageSize, 1, cache.EditController, input);

        await getTableData(data);
    }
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
                await getTableData(new PageDataModel(cache.SortColumn, cache.SortType, cache.PageSize, 1, cache.EditController, cache.Input));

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
                    await getTableData(new PageDataModel(cache.SortColumn, cache.SortType, cache.PageSize, 1, cache.EditController, cache.Input));
                else
                    await getTableData(new PageDataModel(cache.SortColumn, cache.SortType, cache.PageSize, 1, cache.EditController, null));
        } else
            setToLocalStorageWithExpiry(tableCacheName,
                {
                    Input: '',
                    PageSize: table.data('page-size'),
                    SortColumn: table.data('sort-column'),
                    SortType: table.data('sort-type'),
                    EditController: table.data('edit-controller')
                },
                20);

    }

    searchButtonHandler();
}

//This function changes the appearance of the search button based on existing conditions
function searchButtonHandler() {
    let btn = $(`#${currentTableId}`).parents('.card').find('button.search-btn');

    if (currentSearchType == GlobalSearchType.initialTree) {
        if ($(`#${currentTableId}`).next().val() != '' && !btn.hasClass('active'))
            btn.addClass('active');

        if ($(`#${currentTableId}`).next().val() == '')
            btn.removeClass('active');
    }
    else {
        let cache = getLocalStorageValueWithExpiry(tableCacheName);

        if (cache != null && cache.Input != '' && !btn.hasClass('active'))
            btn.addClass('active');

        if (cache == null || cache.Input == '')
            btn.removeClass('active');
    }
}

function searchOperatorChangeHandler(select, type) {

    //saving last value entered by user to lastKeywordBeforeOperatorChange variable
    if (activeModal.find('.keyword input').length > 0 || activeModal.find('.keyword select').length > 0) {
        if (activeModal.find('select[name=Column]').find(':selected').data('type') == 'DateTime') {
            let year = activeModal.find('select[name=Year]').val(),
                month = activeModal.find('select[name=Month]').val(),
                day = activeModal.find('select[name=Day]').val();

            lastKeywordBeforeOperatorChange = year;
            if (month > 0)
                lastKeywordBeforeOperatorChange += `/${month}`;
            if (day > 0)
                lastKeywordBeforeOperatorChange += `/${day}`;

        } else if (activeModal.find('.keyword select').length == 1)
            lastKeywordBeforeOperatorChange = activeModal.find('.keyword select').val();
        else
            lastKeywordBeforeOperatorChange = activeModal.find('input[name=Keyword]').val();
    }
    //

    const val = $(select).val();

    if (val == 'null') {

        if (type == SearchFormContentType.SearchForm)
            activeModal.find('form .keyword').html(`<div class="row">
                            <div class="col text-center">
                                <button type="button" class="btn btn-primary btn-sm" onclick="newSearchCondition()">${translate('Add condition')}</button>
                            </div>
                        </div>`);
        else
            activeModal.find('form .keyword').html('');

    } else {
        let columnSelect = activeModal.find('select[name=Column]');
        let result = makeTypeSelectOptions(columnSelect.find(':selected').data('type'), columnSelect.find(':selected').data('rel-type'));

        if (type == SearchFormContentType.SearchForm)
            activeModal.find('form .keyword').html(`<div class="row">
                                    <div class="col">
                                        ${result.input}
                                    </div>
                                    <div class="col-auto">
                                        <button type="button" class="btn btn-primary btn-sm" onclick="newSearchCondition()">${translate('Add condition')}</button>
                                    </div>
                                </div>`);
        else
            activeModal.find('form .keyword').html(result.input);


        //loading last value entered by user to lastKeywordBeforeOperatorChange variable
        if (columnSelect.find(':selected').data('rel-type') == SystemModelPropertyRelationType.enum)
            activeModal.find('.keyword select').val(lastKeywordBeforeOperatorChange);
        else {
            if (activeModal.find('.keyword input').length > 0)
                activeModal.find('.keyword input').val(lastKeywordBeforeOperatorChange);
            else if (activeModal.find('.keyword select').length > 0) {
                if (lastKeywordBeforeOperatorChange.indexOf('/') > -1) {
                    let valueArr = lastKeywordBeforeOperatorChange.split('/');
                    activeModal.find('select[name=Year]').val(valueArr[0]);
                    activeModal.find('select[name=Month]').val(valueArr[1]);
                    if (valueArr.length > 2)
                        activeModal.find('select[name=Day]').val(valueArr[2]);
                } else {
                    activeModal.find('select[name=Year]').val(lastKeywordBeforeOperatorChange);
                }
            }
        }
        //
    }
}

function makeNewGsConditionContainer(item, targetItem) {
    let itemId = `gs-container-${Date.now()}`,
        targetParentGsContainer = targetItem.closest('.gs-condition-container .gs-body > div');
    targetParentGsContainer.append(`
<div class="gs-condition-container" id="${itemId}">
    <div class="gs-head" draggable="true" ondragstart="dragContainer(event, '${itemId}')" ondragend="containerDragEndHandler(event)">
            <div class="gs-glue" data-glue="and" onclick="changeGlue(this)">${translate('and')}</div>
    </div>
    <div class="gs-body">
        <div class="h-container">
            ${targetItem.prop('outerHTML') + item}
        </div>
    </div>
</div>`);
    containerRemoveButtonHandler();
    targetParentGsContainer.find('.condition-title').not('move').addClass('move').attr('draggable', true).attr('ondragstart', 'dragItem(event)').attr('ondragend', 'itemDragEndHandler(event)');
}

function addToPlayGround(item) {
    let itemId = `gs-container-${Date.now()}`,
        pgArea = activeModal.find('#playground .h-container'),
        currentItemCount = pgArea.find('.min-con-container').length,
        gsContainer = `
<div class="gs-condition-container" id="${itemId}">
    <div class="gs-head" draggable="true" ondragstart="dragContainer(event, '${itemId}')" ondragend="containerDragEndHandler(event)">
        <div class="gs-glue" data-glue="and" onclick="changeGlue(this)">${translate('and')}</div>
    </div>
    <div class="gs-body">
        <div class="h-container">
            [Content]
        </div>
    </div>
</div>`;

    if (currentItemCount == 0) {
        if (activeModal.find('#playground hr').length == 0)
            activeModal.find('#playground').prepend('<hr />');

        pgArea.append(item);
    } else if (currentItemCount == 1) {
        let lastCondition = pgArea.html();
        pgArea.html(gsContainer.replace('[Content]', item + lastCondition));

        activeContainerHandler();
    } else {
        let activeContainer = $('.gs-head.active').closest('.gs-condition-container').find('> .gs-body > div');
        activeContainer.prepend(item);
        pgArea.find('.condition-title').not('move').addClass('move').attr('draggable', true).attr('ondragstart', 'dragItem(event)').attr('ondragend', 'itemDragEndHandler(event)');
    }

    containerRemoveButtonHandler();
}

function allowDrop(e) {
    e.preventDefault();
    e.dataTransfer.dropEffect = 'move'
}

function dragContainer(e, itemId) {
    let currentContainer = $(e.currentTarget).parent(),
        currentContainerChildren = currentContainer.find('.gs-condition-container'),
        currentContainerParentContainer = currentContainer.parent().closest('.gs-condition-container'),
        droppableContainers = $('#playground .gs-condition-container').not(currentContainer).not(currentContainerParentContainer).not(currentContainerChildren);

    e.dataTransfer.effectAllowed = 'move';
    e.dataTransfer.setData('item-id', itemId);

    $.each(droppableContainers, (i, v) => {
        $(v).find('.gs-head').first().attr('ondrop', `dropContainer(event)`).attr('ondragover', `allowDrop(event)`).addClass('blink-2');
    });
}

function dragItem(e) {
    let itemParent = $(e.currentTarget).parents('.min-con-container'),
        itemGsContainer = $(e.currentTarget).closest('.gs-condition-container'),
        otherItems = $('#playground .min-con-container').not(itemParent),
        otherGsContainers = $('#playground .gs-condition-container').find('.gs-head').not(itemGsContainer.find('.gs-head').first());

    if (itemGsContainer.find('.min-con-container').length == 2)
        otherItems = otherItems.not(itemGsContainer.find('.min-con-container'));

    e.dataTransfer.effectAllowed = 'move';
    e.dataTransfer.setData('item-id', itemParent.attr('id'));

    otherGsContainers.attr('ondrop', `dropItem(event, 'container')`).attr('ondragover', `allowDrop(event)`);
    otherGsContainers.addClass('blink-2');

    otherItems.attr('ondrop', `dropItem(event, 'item')`).attr('ondragover', `allowDrop(event)`).addClass('pulsate-bck');

}

function dropContainer(e) {
    let containerObj = $(`#${e.dataTransfer.getData('item-id')}`),
        containerParentContainer = containerObj.parent().closest('.gs-condition-container'),
        targetItem = $(e.currentTarget).parent(),
        targetItemBody = targetItem.find('> .gs-body > div');

    if (containerObj == targetItem)
        return false;

    if (!targetItemBody.children().hasClass('gs-condition-container')) {
        let itemId = `gs-container-${Date.now()}`,
            targetItemConditionGlue = targetItem.find('> .gs-head > .gs-glue').data('glue'),
            newContainer = `
<div class="gs-condition-container" id="${itemId}">
    <div class="gs-head" draggable="true" ondragstart="dragContainer(event, '${itemId}')" ondragend="containerDragEndHandler(event)">
        ${targetItemConditionGlue == 'and' ?
                    '<div class="gs-glue" data-glue="and" onclick="changeGlue(this)">' + translate('and') + '</div>' :
                    '<div class="gs-glue" data-glue="or" onclick="changeGlue(this)">' + translate('or') + '</div>'
                }
    </div>
    <div class="gs-body">
        <div class="h-container">
            ${targetItem.prop('outerHTML')} ${containerObj.prop('outerHTML')}
        </div>
    </div>
</div>`;
        targetItem.replaceWith(newContainer);
    } else {
        targetItemBody.append(containerObj.prop('outerHTML'));
    }
    containerObj.remove();

    if (containerParentContainer.find('> .gs-body > div').children().length == 1)
        containerParentContainer.replaceWith(containerParentContainer.find('> .gs-body > div').children().prop('outerHTML'));

    sortPlaygroundItems()
    activeContainerHandler();
    containerRemoveButtonHandler();
}

function dropItem(e, type) {
    let itemId = e.dataTransfer.getData('item-id'),
        itemObj = $(`#${itemId}`),
        itemParentGsContainer = itemObj.closest('.gs-condition-container'),
        itemParentGsContainerBody = itemObj.closest('.gs-body > div'),
        targetItem = $(e.currentTarget);

    if (type == 'item') {

        makeNewGsConditionContainer(itemObj.prop('outerHTML'), targetItem);

        itemObj.remove();
        targetItem.remove();

    } else {

        targetItem.parent().find('.gs-body .h-container').first().prepend(itemObj.prop('outerHTML'));
        itemObj.remove();

    }

    if (itemParentGsContainerBody.children().length == 1) {
        itemParentGsContainer.replaceWith(itemParentGsContainerBody.children().prop('outerHTML'));
        activeContainerHandler();
    }

    sortPlaygroundItems()
    containerRemoveButtonHandler();
}

function containerDragEndHandler(e) {
    $('.blink-2').attr('ondrop', '').attr('ondragover', '').removeClass('blink-2');
}

function itemDragEndHandler(e) {
    $('.blink-2').attr('ondrop', '').attr('ondragover', '');
    $('.blink-2').removeClass('blink-2');

    $('.pulsate-bck').attr('ondrop', '').attr('ondragover', '').removeClass('pulsate-bck');
}

function removeContainer(removeBtn) {

    let container = $(removeBtn).closest('.gs-condition-container');
    container.replaceWith(container.find('> .gs-body > div').html());

    sortPlaygroundItems()
    activeContainerHandler();
}

//to review all containers and check remove button
function containerRemoveButtonHandler() {
    $.each($('#playground .gs-condition-container'), (i, v) => {
        let containerHead = $(v).find('> .gs-head');

        if (i > 0) {
            if (containerHead.find('.gs-remove').length == 0)
                containerHead.append(`<div class="gs-remove" onclick="removeContainer(this)"><i class="fa fa-trash"></i></div>`);
        } else if (i == 0 && containerHead.find('.gs-remove').length > 0) {
            containerHead.find('.gs-remove').remove();
        }
    });
}

//make last container head active
function activeContainerHandler() {

    let containerHeads = $('.gs-head');

    if ($('.gs-head.clicked').length == 0) {
        containerHeads.removeClass('active');
        $(containerHeads[0]).addClass('active');
    }

    if ($('.gs-head.active').length == 0)
        $(containerHeads[0]).addClass('active');
}

function sortPlaygroundItems() {
    let itemContainers = $('.gs-body > div');
    $.each(itemContainers, (i, v) => {
        let items = $(v).find('> .min-con-container'),
            containers = $(v).find('> .gs-condition-container');

        if (containers.length > 0) {
            $(v).html(items);
            $(v).append(containers);
        }
    });
}

function changeGlue(tag) {
    const glue = $(tag).data('glue');
    if (glue == 'and') {
        $(tag).data('glue', 'or');
        $(tag).text(translate('or'));
    } else {
        $(tag).data('glue', 'and');
        $(tag).text(translate('and'));
    }
}

function fetchData() {
    let result;
    if (activeModal.find('#playground > .h-container > .gs-condition-container').length == 0)
        result = JSON.stringify(convertSearchHtmlToJson(activeModal.find('#playground > .h-container > .min-con-container')));
    else
        result = JSON.stringify(convertSearchHtmlToJson(activeModal.find('#playground > .h-container > .gs-condition-container')));

    console.log(convertObjectToHtml(JSON.parse(result), 0));
}

function convertSearchHtmlToJson(dom) {

    let result = {};

    //if we have 2 or more condition
    if (dom.hasClass('gs-condition-container')) {

        result = new ContainerNodeModel(dom.find('> .gs-head > .gs-glue').data('glue'));

        dom.find('> .gs-body > div > .min-con-container').each((i, v) => {
            let itemObject = $(v),
                item = new ItemsModel(itemObject.data('column'), itemObject.data('status'), itemObject.data('relation-type'), itemObject.data('operator'), itemObject.data('keyword'), itemObject.data('condition-type'), itemObject.data('column-type'));
            result.setItems(item);
        });

        dom.find('> .gs-body > div > .gs-condition-container').each((i, v) => {
            result.setContainers(convertSearchHtmlToJson($(v)));
        });
    } else if (dom.hasClass('min-con-container')) {
        result = new ContainerNodeModel('');
        result.setItems(new ItemsModel(dom.data('column'), dom.data('status'), dom.data('relation-type'), dom.data('operator'), dom.data('keyword'), dom.data('condition-type'), dom.data('column-type')))
    }

    return result;
}

function convertObjectToHtml(obj, containerIndex) {
    //if data object has one condition
    obj.Items = obj.Items.filter(a => a.ConditionType == GlobalSearchConditionType.normal);
    if (obj.Glue == '' && obj.Items.length == 1 && obj.Containers.length == 0) {
        let v = obj.Items[0];
        return `<div class="min-con-container" id="condition-${getRndomInteger(1000000000, 9999999999)}"
                                            data-column="${v.Column}" data-status="${v.Status}" data-operator="${v.Operator}" data-relation-type="${v.RelationType}" data-keyword="${v.Keyword}" data-condition-type="${v.ConditionType}" data-column-type="${v.ColumnType}">
                                            <div class="minimized-condition">
                                                <span class="condition-title">${generateMinimizedConditionTitle(v.Column, v.ColumnType, v.RelationType, v.Status, v.Operator, v.Keyword)}</span>
                                                <span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span>
                                                <span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span>
                                            </div>
                                        </div>`
    } else {
        let containerId = `gs-container-${getRndomInteger(1000000000, 9999999999)}`,
            html = `<div class="gs-condition-container" id="${containerId}">
    <div class="gs-head" draggable="true" ondragstart="dragContainer(event, '${containerId}')" ondragend="containerDragEndHandler(event)">
        <div class="gs-glue" data-glue="${obj.Glue}" onclick="changeGlue(this)">${obj.Glue == 'and' ? translate('and') : translate('or')}</div>
        ${containerIndex == 0 ? `<div class="gs-remove" onclick="removeContainer(this)"><i class="fa fa-trash"></i></div>` : ''}
    </div>
    <div class="gs-body">
        <div class="h-container">
            [Items]
            [Containers]
        </div>
    </div>
</div>`;

        if (obj.Items.length > 0) {
            itemsHtml = '';
            $.each(obj.Items, (i, v) => {

                if (v.ConditionType == GlobalSearchConditionType.normal) {
                    itemsHtml += `<div class="min-con-container" id="condition-${getRndomInteger(1000000000, 9999999999)}"
                                            data-column="${v.Column}" data-status="${v.Status}" data-operator="${v.Operator}" data-relation-type="${v.RelationType}" data-keyword="${v.Keyword}" data-condition-type="${v.ConditionType}" data-column-type=${v.ColumnType}>
                                            <div class="minimized-condition">
                                                <span class="condition-title">${generateMinimizedConditionTitle(v.Column, v.ColumnType, v.RelationType, v.Status, v.Operator, v.Keyword)}</span>
                                                <span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span>
                                                <span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span>
                                            </div>
                                        </div>`;
                }
            });

            html = html.replace('[Items]', itemsHtml);
        } else
            html = html.replace('[Items]', '');

        if (obj.Containers.length > 0) {
            containersHtml = '';
            $.each(obj.Containers, (i, v) => {
                containersHtml += convertObjectToHtml(v, i + 1);
            });
            html = html.replace('[Containers]', containersHtml);
        } else
            html = html.replace('[Containers]', '');

        return html;
    }
}

//switch active container
$(document).on('click', '.gs-head', function (e) {
    if ($(e.target).hasClass('gs-head')) {
        $('.gs-head').removeClass('active').removeClass('clicked');
        $(this).addClass('active').addClass('clicked');
    }
});

if (isTree) {
    currentSearchType = GlobalSearchType.initialTree;
    //click event for table row of result table and toggle checkbox in the table
    $(document).on('click', '.table-sm.table-hover tbody tr', function () {
        $(this).find('input[type=checkbox]').prop("checked", !$(this).find('input[type=checkbox]').prop("checked"));
    });

    //tracking tree container changes
    elementToObserve = treeContainer.get(0);
    // create a new instance of 'MutationObserver' named 'observer', 
    // passing it a callback function
    observer = new MutationObserver(function (mutationsList, observer) {
        currentTableId = treeContainer.find('table').attr('id');
        treeSearchUrl = treeContainer.find('table').data('url');
        searchButtonHandler();
    });
    // call 'observe' on that MutationObserver instance, 
    // passing it the element to observe, and the options object
    observer.observe(elementToObserve, { characterData: false, childList: true, attributes: false });
} else {

    //click event for table head (th) to sort the result
    $(document).on('click', 'table.sortable th', async function () {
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
            if (sortType == 'desc') {
                sortType = 'asc';
            } else
                sortType = 'desc';
        }

        let input = table.next().val();

        await getTableData(new PageDataModel(colName, sortType, pageSize, pageNumber, editController, input));
    });

    $(document).ready(() => {
        //cheking sortable table exist in page to proccess local storage cache
        if ($('table.sortable').length > 0) {

            currentTableId = $('table.sortable').attr('id');
            tableCacheHandler();

        }
    });
}