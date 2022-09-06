class ReportParameterModel {
    constructor(sequence, systemReportParameterId, filterColumn, filterOperator, isSystemic, defaultValue, parameterType, row = '', column = '', lookupPlaceholder = '') {
        this.Sequence = sequence;
        this.SystemReportParameterId = systemReportParameterId;
        this.FilterColumn = filterColumn;
        this.FilterOperator = filterOperator;
        this.IsSystemic = isSystemic;
        this.DefaultValue = defaultValue;
        this.ParameterType = parameterType;
        this.Row = row;
        this.Column = column;
        this.LookupPlaceholder = lookupPlaceholder;
    }
}

let selectedQueryDataProperties = [],
    selectedStoredProcedureParameters = [],
    systemNavigationMapTypes = [],
    systemNavigationMaps = [],
    reportDataParamterList = [],
    selectedEditTreeNodes,
    step3ParametersCache = [],
    currentQueryDataId = 0,
    currentSpName = '',
    initialReportParameters,
    activeReportModalStr = '',
    activeConnectionId = 0,
    activeReportParameterCount = 1,
    initialMaximumParameterDisplayColumn = 0,
    reportParameterLookupTemplate = `<div class="col-12">
    <form class="report-step-3-item">
        <div class="row d-flex align-items-center">
            <div class="form-group col-md-2 sequence">
                <label>#</label>
                <input class="form-control form-control-sm" id="Sequence" name="Sequence" value="10" type="number" min="1" />
            </div>
            <div class="form-group col-md-10 report-parameter">
                <label>${translate('Report parameter')}</label>
                <div class="input-group">
                    <input id="SystemReportParameterId" name="SystemReportParameterId" type="hidden" />
                    <div class="input-group-prepend" onclick="globalLookup('SystemReportParameterSearchModel', $(this).next(), $(this).prev())">
                        <div class="input-group-text"><i class="fa fa-search"></i></div>
                    </div>
                    <input type="text" class="form-control form-control-sm" readonly>
                </div>
            </div>
            <div class="form-group col-md-8 filter-column">
                <label>${translate('Filter column')}</label>
                <select class="form-control form-control-sm" id="FilterColumn" name="FilterColumn" onchange="filterColumnChangeHandler(this)"></select>
                <input type="hidden" name="FilterColumnType" />
            </div>
            <div class="form-group col-md-4 filter-op">
                <label>${translate('Filter operator')}</label>
                <select class="form-control form-control-sm" id="FilterOperator" name="FilterOperator">
                    <option value="${ReportFilterOperator.Contains}">${translate('Contains')}</option>
                    <option value="${ReportFilterOperator.EndsWith}">${translate('Ends with')}</option>
                    <option value="${ReportFilterOperator.Equals}">${translate('Equals')}</option>
                    <option value="${ReportFilterOperator.GreaterThan}">${translate('Greater than')}</option>
                    <option value="${ReportFilterOperator.GreaterThanOrEqual}">${translate('Greater than or equal')}</option>
                    <option value="${ReportFilterOperator.LessThan}">${translate('Less than')}</option>
                    <option value="${ReportFilterOperator.LessThanOrEqual}">${translate('Less than or equal')}</option>
                    <option value="${ReportFilterOperator.StartsWith}">${translate('Starts with')}</option>
                </select>
            </div>
        </div>
    </form>
</div>`;

async function callreportParameterLookup(placeHolderObj, hiddenInputObj) {
    //await globalLookup('SystemReportParameterSearchModel', placeHolderObj, hiddenInputObj, selectedReportParameters);
}

function getEdit(id) {
    activeReportModalStr = '#edit-modal';

    $.ajax({
        type: 'Get',
        url: '/Report/EditSystemReport',
        data: {
            'id': id
        },
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {
            $('#edit-modal').html(r);
            initialMaximumParameterDisplayColumn =
                $(`${activeReportModalStr} #MaximumParameterDisplayColumn`).length > 0 ?
                    $(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val() : 0;
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
            $('#edit-modal').modal('show');
        }
    });
}

function calculateSequence() {
    let finalSequence = 10,
        sequences = $(`${activeReportModalStr} #parameters .minimized-condition form #Sequence`);

    if (sequences.length == 0)
        return finalSequence;

    $.each(sequences, (i, v) => {
        var value = $(v).val();

        if (value > finalSequence)
            finalSequence = value;
    })

    finalSequence = Math.round(finalSequence / 10) * 10;
    return finalSequence + 10;
}

function sortMinimizedParameters() {
    var paramList = $(`${activeReportModalStr} #parameters > div`);
    paramList.sort(function (a, b) {
        return $(a).find('.min-con-container').data('sequence') - $(b).find('.min-con-container').data('sequence');
    });
    $(`${activeReportModalStr} #parameters`).html(paramList);
}

//data is ReportParameterModel
function validateStepThreeItem(data) {

    let isNumberRegex = /^[0-9]+$/,
        maximumColumn = $(`${activeReportModalStr} #MaximumParameterDisplayColumn`);

    if (maximumColumn.length > 0 && !$('#edit-condition-modal').hasClass('show')) {
        if (data.Row == '' || !data.Row.match(isNumberRegex))
            return { 'message': translate('Please enter a number on the row.'), status: 'error' };

        if (data.Column == '' || !data.Column.match(isNumberRegex))
            return { 'message': translate('Please enter a number on the column.'), status: 'error' };

        let max = maximumColumn.val();
        if (parseInt(data.Column) > parseInt(max))
            return { 'message': translate('The inserted column is larger than the maximum number of inserted columns.'), status: 'error' };

        let currentRowColumns = [];
        $.each($(`${activeReportModalStr} #step-3 #parameters > div`), (i, v) => {
            currentRowColumns.push({ 'r': $(v).find('#Row').val(), 'c': $(v).find('#Column').val() });
        });

        if (currentRowColumns.findIndex(a => a.r == data.Row && a.c == data.Column) > -1)
            return { 'message': translate('Your selected row and column have already been inserted.'), status: 'error' };
    }

    if (data.SystemReportParameterId == '')
        return { 'message': translate('Please select report parameter.'), status: 'error' };

    if (data.ParameterType == 'Lookup' && (data.LookupPlaceholder == '' || typeof (data.DefaultValue) == 'undefined') || data.DefaultValue == '') {
        return { 'message': translate('Please add default value.'), status: 'error' };
    }

    if (!data.IsSystemic) {

        if ($.trim(data.DefaultValue) == '' && data.ParameterType != 'Datepicker') //datepicker is nullable
            return { 'message': translate('Please add default value.'), status: 'error' };

        if (data.ParameterType == 'Numberbox') {
            if (!data.DefaultValue.match(isNumberRegex))
                return { 'message': translate('Please type number.'), status: 'error' };
        }

        if (data.ParameterType == 'Datepicker' && $.trim(data.DefaultValue) != '') {
            let regex = /^[1-4]\d{3}\/((0[1-6]\/((3[0-1])|([1-2][0-9])|(0[1-9])))|((1[0-2]|(0[7-9]))\/(30|31|([1-2][0-9])|(0[1-9]))))$/;
            if (!data.DefaultValue.match(regex))
                return { 'message': translate('Please enter date.'), status: 'error' };
        }
    }
    return { message: '', status: 'success' };
}

function addNewReportParameter(btn) {

    activeReportParameterCount++;

    //convert to minimized parameter
    let item = $(btn).parents('.step-3').find('.report-step-3-item'),
        data = new ReportParameterModel(item.find('#Sequence').val(), item.find('#SystemReportParameterId').val(), item.find('#FilterColumn').val(), item.find('#FilterOperator').val(), item.find('input[name=IsSystemic]').is(':checked'), item.find('#DefaultValue').val(), item.find('#parameter-type').val(),
            item.find('#Row').length == 0 ? '' : item.find('#Row').val(), item.find('#Column').length == 0 ? '' : item.find('#Column').val(), item.find('#LookupPlaceholder').length == 0 ? '' : item.find('#LookupPlaceholder').val());

    //validation
    let validationResult = validateStepThreeItem(data);

    if (validationResult.status == 'error') {
        notify(validationResult.message, validationResult.status);
        return false;
    }

    item.find('input').each(function () {
        if ($(this).attr('type') == 'checkbox') {
            if ($(this).is(':checked')) {
                $(this).attr('checked', true);
            }
        }
        else
            $(this).attr('value', $(this).val());
    });

    item.find('select').each(function (i, v) {
        let selectedValue = $(v).find('option:selected').val();
        $(v).find('option[value="' + selectedValue + '"]').attr('selected', 'selected');
    });

    //clone form into memory
    let copy = item.clone();

    minimizedParameter = makeMinimizedReportParameter(`<form>${copy.html()}</form>`, data, item.find('#SystemReportParameterId').next().next().val());

    let paramAppendArea = $(btn).parents('.step-3').find('#parameters');
    paramAppendArea.append(minimizedParameter);
    if (paramAppendArea.find('> .col-auto').length > 1 && paramAppendArea.prev('hr').length == 0) {
        $('<hr />').insertBefore(paramAppendArea);
        $('<hr class="mt-0" />').insertAfter(paramAppendArea);
    }

    if (paramAppendArea.find('> .col-auto').length > 0 && $(`${activeReportModalStr} #step-3-btn-container .search-button`).length == 0) {
        $(`${activeReportModalStr} #step-3-btn-container`).append(`
                <div class="search-button col-auto">
                    <button class="btn btn-secondary btn-sm" type="button" onclick="searchReportParameters('open')">${translate('Search')}</button>
                </div>
`);
    }
    sortMinimizedParameters();
    //

    let template = getStep3ItemTemplateWithRowAndColumn(),
        options = makeFilterColumnOptions(parseInt($(`${activeReportModalStr} #ReportDataType`).val()));

    template = template.substr(0, template.indexOf('name="FilterColumn"') + 20)
        + options +
        template.substr(template.indexOf('name="FilterColumn"') + 20, template.length - 1);

    template = template.substr(0, template.indexOf('name="Sequence"') + 23)
        + calculateSequence() +
        template.substr(template.indexOf('name="Sequence"') + 24, template.length - 1);

    $(`${activeReportModalStr} .step-3 #append`).html(template);

    $(`${activeReportModalStr} .report-step-3-item #Sequence`).val(calculateSequence());

    //stepRemoveButtonHandler();
}

async function createReport() {
    activeReportModalStr = '#create-modal';
    await reportWizard(0)
}

async function reportWizard(step) {

    let form = $(`${activeReportModalStr} .modal-body > form`),
        progress = $(`${activeReportModalStr} .progress`),
        prevBtn = $(`${activeReportModalStr} .modal-footer .btn-secondary`),
        nextBtn = $(`${activeReportModalStr} .modal-footer .btn-primary`);

    $.validator.setDefaults({ ignore: '' });
    switch (step) {
        case 1:

            nextBtn.replaceWith(`<button class="btn btn-primary" type="button" onclick="reportWizard(2)">${translate('Next')}</button>`);
            prevBtn.replaceWith(`<button class="btn btn-secondary" type="button" data-dismiss="modal">${translate('Close')}</button>`);
            nextBtn.attr('onclick', 'reportWizard(2)');

            progress.prev().text(translate('Step 1'));
            progress.find('.progress-bar').not('.one').hide();
            $(`${activeReportModalStr} #step-3`).hide();

            form.find('> div').not('.step-1').hide();
            form.find('.step-1').show();
            break;
        case 2:

            $.validator.setDefaults({ ignore: ':hidden' });

            form.data('validator', null);
            $.validator.unobtrusive.parse(form);

            if (form.valid()) {

                $.validator.setDefaults({ ignore: '' });

                prevBtn.replaceWith(`<button class="btn btn-secondary" type="button" onclick="reportWizard(1)">${translate('Back')}</button>`);
                nextBtn.replaceWith(`<button class="btn btn-primary" type="button" onclick="reportWizard(3)">${translate('Next')}</button>`);

                progress.prev().text(translate('Step 2'));
                progress.find('.two').show();
                progress.find('.three').hide();

                if (form.find('.step-2').length == 0) {
                    form.append($('#query-type-step-2').html());
                    form.find('.step-2 input').attr('value', null);
                }

                if (activeReportModalStr == '#create-modal') {
                    //getting single connection info ready for user (pre selected)
                    await $.ajax({
                        type: 'Post',
                        url: '/Report/GetReportWizardSingleConnection',
                        data: {},
                        dataType: 'json',
                        beforeSend: function () {
                            blockUserAction();
                        },
                        success: function (r) {
                            if (r.Id > 1) {
                                form.find('.step-2 #SystemReportConnectionId').val(r.Id);
                                form.find('.step-2 #SystemReportConnectionId').next().next().val(r.Title);
                            }
                        },
                        error: function (e) {
                            notify(e.responseText, 'error');
                        },
                        complete: function () {
                            blockUserAction();
                        }
                    });
                } else {
                    currentSpName = form.find('.step-2 #StoredProcedureName').val();
                    currentQueryDataId = parseInt(form.find('.step-2 #SystemReportQueryDataId').val());
                }

                //#region Handling step 2 report data type
                let dataTypeTemplate = '',
                    reportDataType = parseInt(form.find('#ReportDataType').val());

                if (
                    (
                        activeReportModalStr == '#edit-modal' &&
                        reportDataType != parseInt($(`${activeReportModalStr} #step-2-append > div`).data('type'))
                    ) ||
                    (
                        activeReportModalStr == '#create-modal' &&
                        (
                            $(`${activeReportModalStr} #step-2-append`).html() == '') ||
                        (
                            $(`${activeReportModalStr} #step-2-append`).html() != '' &&
                            reportDataType != parseInt($(`${activeReportModalStr} #step-2-append > div`).data('type'))
                        )
                    )
                ) {

                    switch (reportDataType) {
                        case SystemReportDataType.Query:
                            dataTypeTemplate = `
                            <label>${translate('Choose query data')}</label>
                            <div class="input-group mb-2" data-type="${SystemReportDataType.Query}">
                                <input name="SystemReportQueryDataId" id="SystemReportQueryDataId" type="hidden" />
                                <div class="input-group-prepend" onclick="globalLookup('SystemReportQueryDataSearchModel', $(this).next(), $(this).prev())">
                                    <div class="input-group-text"><i class="fa fa-search"></i></div>
                                </div>
                                <input type="text" class="form-control" readonly>
                            </div>`;
                            break;
                        case SystemReportDataType.StoredProcedures:
                            dataTypeTemplate = `
                            <label>${translate('Choose stored procedure')}</label>
                            <div class="input-group mb-2" data-type="${SystemReportDataType.StoredProcedures}">
                                <input name="StoredProcedureName" id="StoredProcedureName" type="hidden" />
                                <div class="input-group-prepend" onclick="globalLookup('StoredProcedureMasterSearchModel', $(this).next(), $(this).prev())">
                                    <div class="input-group-text"><i class="fa fa-search"></i></div>
                                </div>
                                <input type="text" class="form-control" readonly>
                            </div>`;
                            break;
                        case SystemReportDataType.Model:
                            return false;
                        default:
                            return false;
                    }

                    $(`${activeReportModalStr} #step-2-append`).html(dataTypeTemplate);
                }
                //#endregion 

                form.find('> div').not('.step-2').hide();
                $(`${activeReportModalStr} #step-3`).hide();
                form.find('.step-2').show();

                form.data('validator', null);
                $.validator.unobtrusive.parse(form);
            }

            break;
        case 3:

            if (form.valid()) {
                prevBtn.attr('onclick', 'reportWizard(2)');
                nextBtn.replaceWith(`<button class="btn btn-primary" type="button" onclick="reportWizard(4)">${translate('Submit')}</button>`);

                progress.prev().text(translate('Step 3'));
                progress.find('.three').show();

                let appendArea = form.parent().find('#step-3');

                form.find('> div').not('.step-3').hide();
                $(`${activeReportModalStr} #step-4`).hide();

                //#region => Handling Row and Column inputs when step 3 template not created before
                if (appendArea.find('.step-3').length == 0) {

                    let template = getStep3ItemTemplateWithRowAndColumn();
                    //#endregion

                    appendArea.html(`
<div class="step-3">
    <div id="append" class="row d-flex">
        ${template}
    </div>
            <div id="step-3-btn-container" class="row mt-2">
                <div class="add-button col-auto">
                    <button class="btn btn-primary btn-sm" type="button" onclick="addNewReportParameter(this)">${translate('Add new')}</button>
                </div>
            </div>

    <div id="parameters" class="row d-flex mt-2"></div>
</div>`);

                    appendArea.find('.report-step-3-item .report-parameter input[type=hidden]').attr('value', null);

                    //form.data('validator', null);
                    //$.validator.unobtrusive.parse(form);
                } else {

                    //#region => handling Row and Column inputs when step 3 template created before
                    let rowInput = $(`${activeReportModalStr} .step-3 #append #Row`),
                        columnInput = $(`${activeReportModalStr} .step-3 #append #Column`),
                        maxColumnInput = $(`${activeReportModalStr} #MaximumParameterDisplayColumn`);

                    if (maxColumnInput.length > 0 && columnInput.length == 0) {
                        $(`${activeReportModalStr} #append .report-step-3-item > div`).append(`
            <div class="col-12"></div>
            <div class="form-group col-md-6 row-number">
                <label>${translate('Row Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Row" name="Row" type="number" min="1" />
            </div>
            <div class="form-group col-md-6 column">
                <label>${translate('Column Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Column" name="Column" type="number" min="1" max="${$(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val()}" />
            </div>
`);
                    } else if (maxColumnInput.length == 0 && columnInput.length > 0) {
                        columnInput.parent().remove();
                        rowInput.parent().remove();
                    } else
                        columnInput.attr('max', $(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val());
                    //#endregion

                }

                let reportDataType = parseInt(form.find('#ReportDataType').val());
                activeConnectionId = form.find('#SystemReportConnectionId').val();

                if (reportDataType == SystemReportDataType.Query) {
                    //#region => getting model properties based on SystemReportQueryDataId
                    if (selectedQueryDataProperties.findIndex(a => a.ConnectionId == activeConnectionId && a.QueryDataId == currentQueryDataId) == -1) {
                        await $.ajax({
                            type: 'Post',
                            url: '/Report/GetQueryProperties',
                            data: {
                                'reportQueryDataId': form.find('#SystemReportQueryDataId').val(),
                                'reportConnectionId': activeConnectionId
                            },
                            dataType: 'json',
                            beforeSend: function () {
                                blockUserAction();
                            },
                            success: function (r) {
                                selectedQueryDataProperties.push({ 'ConnectionId': activeConnectionId, 'QueryDataId': currentQueryDataId, 'Data': r });

                                let options = '';
                                $.each(r, (i, v) => {

                                    if (i == 0)
                                        appendArea.find('.report-step-3-item input[name=FilterColumnType]').val(v.Item2);

                                    options += `<option value="${v.Item1}" data-col-type="${v.Item2}">${v.Item1}</option>`;
                                });
                                appendArea.find('.report-step-3-item select[name=FilterColumn]').html(options);
                            },
                            error: function (e) {
                                notify(e.responseText, 'error');
                            },
                            complete: function () {
                                blockUserAction();
                            }
                        });
                    } else {
                        let options = '';
                        $.each(selectedQueryDataProperties.find(a => a.ConnectionId == activeConnectionId && a.QueryDataId == currentQueryDataId).Data, (i, v) => {

                            if (i == 0)
                                appendArea.find('.report-step-3-item input[name=FilterColumnType]').val(v.Item2);

                            options += `<option value="${v.Item1}" data-col-type="${v.Item2}">${v.Item1}</option>`;
                        });
                        appendArea.find('.report-step-3-item select[name=FilterColumn]').html(options);
                    }
                    //#endregion
                } else if (reportDataType == SystemReportDataType.StoredProcedures) {
                    //#region => getting sp parameters based on sp name
                    if (selectedStoredProcedureParameters.findIndex(a => a.ConnectionId == activeConnectionId && a.StoredProcedureName == currentSpName) == -1) {
                        await $.ajax({
                            type: 'Post',
                            url: '/Home/GetStoredProcedureDetailByName',
                            data: {
                                'spName': currentSpName
                            },
                            dataType: 'json',
                            beforeSend: function () {
                                blockUserAction();
                            },
                            success: function (r) {
                                selectedStoredProcedureParameters.push({ 'ConnectionId': activeConnectionId, 'StoredProcedureName': currentSpName, 'Data': r });

                                let options = '';
                                $.each(r, (i, v) => {

                                    if (i == 0)
                                        appendArea.find('.report-step-3-item input[name=FilterColumnType]').val(v.ParameterType);

                                    options += `<option value="${v.ParameterName}" data-col-type="${v.ParameterType}">${v.ParameterName}</option>`;
                                });
                                appendArea.find('.report-step-3-item select[name=FilterColumn]').html(options);
                            },
                            error: function (e) {
                                notify(e.responseText, 'error');
                            },
                            complete: function () {
                                blockUserAction();
                            }
                        });
                    } else {
                        let options = '';
                        $.each(selectedStoredProcedureParameters.find(a => a.ConnectionId == activeConnectionId && a.StoredProcedureName == currentSpName).Data, (i, v) => {

                            if (i == 0)
                                appendArea.find('.report-step-3-item input[name=FilterColumnType]').val(v.ParameterType);

                            options += `<option value="${v.ParameterName}" data-col-type="${v.ParameterType}">${v.ParameterName}</option>`;
                        });
                        appendArea.find('.report-step-3-item select[name=FilterColumn]').html(options);
                    }
                    //#endregion
                }

                //#region => handling edit scenario
                if (activeReportModalStr == '#edit-modal' && reportDataParamterList.length == 0) {

                    let reportId = form.find('#Id').val(),
                        ajaxUrl = '/Report/GetReportDataParamterList',
                        ajaxData = {
                            'reportId': reportId,
                            'param': currentQueryDataId,
                            'type': SystemReportDataType.Query
                        };

                    if (parseInt($(`${activeReportModalStr} #ReportDataType`).val()) == SystemReportDataType.StoredProcedures) {
                        ajaxUrl = '/Report/GetReportDataParamterList';
                        ajaxData = {
                            'reportId': reportId,
                            'param': currentSpName,
                            'type': SystemReportDataType.StoredProcedures
                        };
                    }

                    await $.ajax({
                        type: 'Post',
                        url: ajaxUrl,
                        data: ajaxData,
                        dataType: 'json',
                        beforeSend: function () {
                            blockUserAction();
                        },
                        success: async function (r) {

                            reportDataParamterList = r;
                            let minimizedParams = [];

                            let i = 0;
                            for (let v of r) {
                                // making hidden form template by values from server
                                let formTemplate = $.parseHTML(reportParameterLookupTemplate);
                                formTemplate = $($.parseHTML($(formTemplate).html().trim())).removeAttr('class');

                                formTemplate.append(`<input type="hidden" name="RowId" value="${v.RowId}" />`);
                                formTemplate.find('#Sequence').attr('value', v.Sequence);
                                formTemplate.find('#SystemReportParameterId').attr('value', v.SystemReportParameterId);
                                formTemplate.find('#SystemReportParameterId').next().next().attr('value', v.SystemReportParameterTitle);


                                let options = '';
                                try {
                                    options = makeFilterColumnOptions(reportDataType);
                                } catch (e) {
                                    setTimeout(1000, () => {
                                        options = makeFilterColumnOptions(reportDataType);
                                    });
                                }
                                formTemplate.find('select[name=FilterColumn]').html(options);

                                let filterColumnOptions = formTemplate.find('select[name=FilterColumn] option'),
                                    filterOperatorOptions = formTemplate.find('#FilterOperator option');

                                organizeFilterColumnsAndOptions(filterColumnOptions, filterOperatorOptions, v.SystemReportParameterTypeTitle);

                                formTemplate.find(`select[name=FilterColumn] option[value=${v.FilterColumn}]`).attr('selected', 'selected');
                                formTemplate.find('input[name=FilterColumnType]').val(v.FilterColumnType);

                                formTemplate.find('#FilterOperator').attr('value', v.FilterOperator);
                                formTemplate.find(`#FilterOperator option[value=${v.FilterOperator}]`).attr('selected', 'selected');

                                let isSystemic = false;
                                if (v.SystemicValueId != null)
                                    isSystemic = true;

                                //bottom section of form depends on IsSystemic or not
                                if (isSystemic) {
                                    formTemplate.find('> .row').append(`
<input type="hidden" value="${v.SystemReportParameterTypeTitle}" id="parameter-type" />
<div class="form-group col-auto">
        <div class="custom-control custom-switch">
            <input type="checkbox" class="custom-control-input" name="IsSystemic" id="isSystemic-${i}" checked="checked" onchange="systemicValueChangeHandler(this)">
            <label class="custom-control-label" for="isSystemic-${i}">${translate('Systemic Value')}</label>
        </div>
        <div class="custom-control custom-switch mt-2">
            <input type="checkbox" class="custom-control-input" name="SystemicValueVisibility" ${v.SystemicValueVisibility ? `checked` : ``} value="${v.SystemicValueVisibility ? true : false}" onchange="systemicValueVisibilityChange(this)" id="value-visibility-${i}">
            <label class="custom-control-label" for="value-visibility-${i}">${translate('Value Visibility')}</label>
        </div>
    </div>
`);

                                    let appendArea = formTemplate.find('> .row');
                                    await $.ajax({
                                        type: 'Post',
                                        url: '/Report/GetReportDataParameterSystemicValueByParameterId',
                                        data: {
                                            'reportParameterId': v.SystemReportParameterId
                                        },
                                        dataType: 'json',
                                        beforeSend: function () {
                                            blockUserAction();
                                        },
                                        success: function (r2) {

                                            let options = '';
                                            $.each(r2, (i2, v2) => {
                                                options += `<option value="${v2.Id}">${v2.ValueTitle}</option>`;
                                            });

                                            let template = `
<div class="form-group col">
<label>${translate('Choose value')}</label>
<select name="SystemicValueId" class="form-control form-control-sm">${options}</select>
</div>
`;
                                            appendArea.append(template);

                                        },
                                        error: function (e) {
                                            notify(e.responseText, 'error');
                                        },
                                        complete: function () {
                                            blockUserAction();
                                        }
                                    });
                                } else {
                                    let type = v.SystemReportParameterType;
                                    formTemplate.find('> .row').append(`
<input type="hidden" value="${v.SystemReportParameterTypeTitle}" id="parameter-type" />
${(type != SystemReportParameterType.List && type != SystemReportParameterType.Lookup) ?
                                            `<div class="form-group col-auto">
        <div class="custom-control custom-switch">
            <input type="checkbox" class="custom-control-input" name="IsSystemic-${i}" id="isSystemic-${i}" onchange="systemicValueChangeHandler(this)">
            <label class="custom-control-label" for="isSystemic-${i}">${translate('Systemic Value')}</label>
        </div>
    </div>` : ''
                                        }
<div class="form-group col">
    ${type == SystemReportParameterType.List ? `
            <label>${translate('Choose default list (optional)')}</label>
            <div class="input-group mb-2">
                <input id="DefaultValue" name="DefaultValue" type="hidden" value="${v.DefaultValue}" />
                <div class="input-group-prepend" onclick="globalLookup('SystemReportListParameterDetailSearchModel', $(this).next(), $(this).prev())">
                    <div class="input-group-text"><i class="fa fa-search"></i></div>
                </div>
                <input type="text" class="form-control form-control-sm" readonly>
            </div>
` : type == SystemReportParameterType.Numberbox ? `
            <label>${translate('Default number value')}</label>
            <input class="form-control form-control-sm" id="DefaultValue" name="DefaultValue" type="number" value="${v.DefaultValue}" />
` : type == SystemReportParameterType.Datepicker ? `
                <label>${translate('Default value')}</label>
                <input class="form-control form-control-sm date-picker" id="DefaultValue" name="DefaultValue" type="text" value="${v.DefaultValue}" readonly />
` : type == SystemReportParameterType.Lookup ? `
            <label>${translate('Choose lookup')}</label>
            <div class="input-group">
                <input id="LookupPlaceholder" name="LookupPlaceholder" type="hidden" onchange="selectedParameterLookupChangeHandler(this)" value=${v.LookupPlaceholder} />
                <div class="input-group-prepend" onclick="globalLookup('SystemSearchModelSearchModel', $(this).next(), $(this).prev())">
                    <div class="input-group-text"><i class="fa fa-search"></i></div>
                </div>
                <input type="text" class="form-control form-control-sm" value="${v.LookupPlaceholder.split('**')[0]}" readonly>
            </div>
` : SystemReportParameterType.Textbox ? `
            <label>${translate('Default value')}</label>
            <input class="form-control form-control-sm" id="DefaultValue" name="DefaultValue" type="text" value="${v.DefaultValue}" />
` : ``}
</div>
${type == SystemReportParameterType.Lookup ? `
            <div class="form-group col-12 lookup-default-value">
                <label>${translate('Default value')}</label>
                <div class="input-group">
                    <input id="DefaultValue" name="DefaultValue" type="hidden" value="${v.DefaultValue}" />
                    <div class="input-group-prepend" onclick="globalLookup('${v.LookupPlaceholder.split('**')[0]}', $(this).next(), $(this).prev())">
                        <div class="input-group-text"><i class="fa fa-search"></i></div>
                    </div>
                    <input type="text" class="form-control form-control-sm" readonly>
                </div>
            </div>
` : ''}
`);
                                }



                                if ($(`${activeReportModalStr} #MaximumParameterDisplayColumn`).length > 0) {
                                    formTemplate.find('> .row').append(`
            <div class="col-12"></div>
            <div class="form-group col-md-6 row-number">
                <label>${translate('Row Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Row" name="Row" value="${v.Row}" type="number" min="1" />
            </div>
            <div class="form-group col-md-6 column">
                <label>${translate('Column Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Column" name="Column" value=${v.Column} type="number" min="1" max="${$(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val()}" />
            </div>
                    `);
                                }

                                let data = new ReportParameterModel(v.Sequence, v.SystemReportParameterId, v.FilterColumn, v.FilterOperator, isSystemic, v.DefaultValue, v.SystemReportParameterTypeTitle, v.Row, v.Column, v.LookupPlaceholder);

                                minimizedParams.push(makeMinimizedReportParameter(`<form>${formTemplate.html()}</form>`, data, v.SystemReportParameterTitle));

                                i++;
                            }

                            let paramAppendArea = appendArea.find('#parameters');
                            $.each(minimizedParams, (i, v) => {
                                activeReportParameterCount++;
                                paramAppendArea.append(v);
                            });
                            if (activeReportParameterCount > 1) {
                                $('<hr />').insertBefore(paramAppendArea);
                                $('<hr class="mt-0" />').insertAfter(paramAppendArea);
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

                if (reportDataParamterList.length > 0) {
                    if ($(`${activeReportModalStr} #MaximumParameterDisplayColumn`).length > 0 && appendArea.find('input[name=Row]').length == 0) {
                        let currentMaximum = $(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val();

                        $.each(appendArea.find('.report-step-3-item > div'), (i, v) => {

                            let rowId = $(v).parents('.min-con-container').data('row-id'),
                                data = reportDataParamterList.find(a => a.RowId == rowId);

                            $(v).append(`
            <div class="col-12"></div>
            <div class="form-group col-md-6 row-number">
                <label>${translate('Row Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Row" name="Row" value="${data.Row}" type="number" min="1" />
            </div>
            <div class="form-group col-md-6 column">
                <label>${translate('Column Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Column" name="Column" value=${data.Column > currentMaximum ? '' : data.Column} type="number" min="1" max="${currentMaximum}" />
            </div>
                            `);
                        });

                    } else if ($(`${activeReportModalStr} #MaximumParameterDisplayColumn`).length == 0 && appendArea.find('input[name=Row]').length > 0) {

                        appendArea.find('.report-step-3-item .row-number').remove();
                        appendArea.find('.report-step-3-item .column').remove();
                        $.each(appendArea.find('form'), (i, v) => {

                            $(v).find('.row-number').remove();
                            $(v).find('.column').remove();

                        });
                    }
                }

                let paramAppendArea = appendArea.find('#parameters');
                if (paramAppendArea.find('> .col-auto').length > 0 && $(`${activeReportModalStr} #step-3-btn-container .search-button`).length == 0) {
                    $(`${activeReportModalStr} #step-3-btn-container`).append(`
                <div class="search-button col-auto">
                    <button class="btn btn-secondary btn-sm" type="button" onclick="searchReportParameters('open')">${translate('Search')}</button>
                </div>
`);
                    $(`${activeReportModalStr} .report-step-3-item #Sequence`).val(calculateSequence());

                } else if (paramAppendArea.find('> .col-auto').length == 0) {

                    $(`${activeReportModalStr} #step-3-btn-container .search-button`).remove();
                    $(`${activeReportModalStr} .report-step-3-item #Sequence`).val(calculateSequence());
                }

                if ($(`${activeReportModalStr} #MaximumParameterDisplayColumn`).length > 0 && $(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val() != initialMaximumParameterDisplayColumn) {
                    setDefaultRowAndColumn();
                }
                //#endregion

                appendArea.show();
            }
            break;
        case 4:
            let result = (typeof ($(`${activeReportModalStr} #step-4`).data('row-id')) == 'undefined' || $(`${activeReportModalStr} #step-4`).data('row-id') == '' || activeReportModalStr == '#edit-modal') ? await submitWizard() : true;
            if (result != false) {
                if (typeof (result) != 'boolean')
                    $.each(result, (i, v) => {
                        if (v.Title == 'RowId')
                            $(`${activeReportModalStr} #step-4`).data('row-id', v.Description);
                        else
                            notify(v.Description, v.Type == 0 ? 'success' : 'error');
                    });

                let appendArea = $(`${activeReportModalStr} #step-4`);

                prevBtn.replaceWith(`<button class="btn btn-secondary" type="button" onclick="reportWizard(3)">${translate('Back')}</button>`);
                nextBtn.replaceWith(`<button class="btn btn-primary" type="button" onclick="finalizeWizard()">${translate('Finalize')}</button>`);

                progress.prev().text(translate('Step 4'));
                progress.find('.four').show();

                $(`${activeReportModalStr} #step-3`).hide();
                $(`${activeReportModalStr} #step-4`).show();

                if (systemNavigationMapTypes.length == 0) {
                    await $.ajax({
                        type: 'Post',
                        url: '/NavigationMap/GetNavigationMapTypeListJson',
                        data: {},
                        dataType: 'JSON',
                        beforeSend: function () {
                            blockUserAction();
                        },
                        success: function (r) {
                            systemNavigationMapTypes = r;
                        },
                        error: function (e) {
                            notify(e.responseText, 'error');
                        },
                        complete: function () {
                            blockUserAction();
                        }
                    });
                }
                if (systemNavigationMaps.length == 0) {
                    await $.ajax({
                        type: 'Post',
                        url: '/NavigationMap/GetNavigationMapListJson',
                        data: {},
                        dataType: 'JSON',
                        beforeSend: function () {
                            blockUserAction();
                        },
                        success: function (r) {
                            $.each(r, (i, v) => {
                                let treeIdSlashes = v.TreeId.split('/');
                                v.LevelNumber = treeIdSlashes.length - 2;
                            });
                            systemNavigationMaps = r;
                        },
                        error: function (e) {
                            notify(e.responseText, 'error');
                        },
                        complete: function () {
                            blockUserAction();
                        }
                    });
                }

                let navigationMapTypeOptions = '';
                $.each(systemNavigationMapTypes, (i, v) => {
                    navigationMapTypeOptions += `<option value="${v.Id}" ${i == 0 ? 'selected="selected"' : ''}>${v.Title}</option>`;
                });


                appendArea.html(`<div class="row">
    <div class="col-12">
        <label>${translate('Navigation Map Type')}</label>
        <select class="form-control form-control-sm" onchange="navigationMapTypeChangeHandler(this)">
            ${navigationMapTypeOptions}
        </select>
    </div>
    <div class="col-12"><hr /></div>
    <div class="col-12" id="append-tree"></div>
</div>`);

                //creating tree for each navigation map type and just show first item
                $.each(systemNavigationMapTypes, (i, v) => {
                    const templateResult = createNavigationMapTreeForWizard(systemNavigationMaps.filter(a => a.TypeId == v.Id && a.ParentId == 0), v.Id);
                    appendArea.find('#append-tree').append(`<div class="n-tree-container" id="tree-${v.Id}" data-type-id="${v.Id}" ${i > 0 ? 'style="display: none"' : ''}>${templateResult}</div>`);
                });

                //preselect nodes in edit mode
                if (activeReportModalStr == '#edit-modal' && typeof (selectedEditTreeNodes) == 'undefined') {
                    selectedEditTreeNodes = await $.ajax({
                        type: 'Post',
                        url: '/NavigationMap/GetNavigationMapIdListRelatedToReport',
                        data: { 'reportRowId': $(`${activeReportModalStr} #step-4`).data('row-id') },
                        dataType: 'JSON',
                        beforeSend: function () {
                            blockUserAction();
                        },
                        success: function (r) {
                            return r;
                        },
                        error: function (e) {
                            notify(e.responseText, 'error');
                        },
                        complete: function () {
                            blockUserAction();
                        }
                    });
                }

                if (typeof (selectedEditTreeNodes) == 'object') {
                    $.each(selectedEditTreeNodes, (i, v) => {
                        let node = $(`#append-tree [data-id="${v}"] > div > .n-tree-title`);
                        if (!node.hasClass('active'))
                            node.addClass('active');
                    });
                }
            }
            break;
        default:
            $(activeReportModalStr).modal('show');
            await reportWizard(1);
            break;
    }
}

function makeFilterColumnOptions(reportDataType) {
    let options = '';
    if (reportDataType == SystemReportDataType.Query) {
        $.each(selectedQueryDataProperties.find(a => a.ConnectionId == activeConnectionId && a.QueryDataId == currentQueryDataId).Data, (i, v) => {
            options += `<option value="${v.Item1}" data-col-type="${v.Item2}">${v.Item1}</option>`;
        });
    } else if (reportDataType == SystemReportDataType.StoredProcedures) {
        $.each(selectedStoredProcedureParameters.find(a => a.ConnectionId == activeConnectionId && a.StoredProcedureName == currentSpName).Data, (i, v) => {
            options += `<option value="${v.ParameterName}" data-col-type="${v.ParameterType}">${v.ParameterName}</option>`;
        });
    }
    return options;
}

function createNavigationMapTreeForWizard(navigationMapList, typeId) {
    let treeTemplate = '';

    $.each(navigationMapList, (i, v) => {
        let directChilds = systemNavigationMaps.filter(a => a.TypeId == typeId && a.ParentId == v.Id && a.LevelNumber == v.LevelNumber + 1);
        treeTemplate += `<div class="n-tree-node" data-id="${v.Id}">
            <div style="margin-${isRtl == 0 ? 'left' : 'right'}: ${(v.LevelNumber - 1) * 10}px;">
                ${directChilds.length > 0 ? `<span class="pointer fa fa-caret-down" onclick="toggleNavTreeNode(this, ${typeId})"></span>` : ''}
                <span class="n-tree-title pointer ${isRtl == 0 ? 'ml-2' : 'mr-2'}" onclick="setActiveNode(this, ${typeId})">${v.Title} ${directChilds.length > 0 ? `<span class="xs">(${directChilds.length})</span>` : ''}</span>
                ${directChilds.length > 0 ? createNavigationMapTreeForWizard(directChilds, typeId) : ''}
            </div>
        </div>`;
    });

    return treeTemplate;
}

function toggleNavTreeNode(t) {
    $(t).toggleClass('fa-caret-down').toggleClass(isRtl == 0 ? 'fa-caret-right' : 'fa-caret-left');
    $(t).parent().find('> .n-tree-node').slideToggle(100);
}

function setActiveNode(t, typeId) {
    $(`${activeReportModalStr} #tree-${typeId} .n-tree-title`).removeClass('active');
    $(t).addClass('active');
}

function navigationMapTypeChangeHandler(select) {
    $(`${activeReportModalStr} #append-tree`).find('> div').hide();
    $(`${activeReportModalStr} #tree-${$(select).val()}`).show();
}

async function submitWizard() {
    let finalObject,
        mainForm = $(`${activeReportModalStr} .modal-body > form`),
        parameterForms = $(`${activeReportModalStr} #step-3 #parameters form`);


    if (mainForm.valid() && parameterForms.length > 0) {
        finalObject = mainForm.serializeJSON();
        finalObject['Parameters'] = [];

        $.each(parameterForms, (i, v) => {
            finalObject['Parameters'][i] = $(v).serializeJSON();
        });

        return await $.ajax({
            type: 'Post',
            url: mainForm.attr('action'),
            data: {
                'input': finalObject
            },
            dataType: 'JSON',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                return r;
            },
            error: function (e) {
                notify(e.responseText, 'error');
                return false;
            },
            complete: function () {
                preloader();
            }
        });
    } else
        return false;
}

function finalizeWizard() {

    let data = [];
    $.each($(`${activeReportModalStr} #step-4 .n-tree-title.active`), (i, v) => {
        let nodeId = $(v).parents('.n-tree-node').data('id');
        let typeId = $(v).parents('.n-tree-container').data('type-id');
        data.push({ 'Id': nodeId, 'TypeId': typeId });
    });

    $.ajax({
        type: 'Post',
        url: '/Report/CreateSystemReportNavigationMap',
        data: {
            'reportRowId': $(`${activeReportModalStr} #step-4`).data('row-id'),
            'input': data
        },
        dataType: 'JSON',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            if (r)
                window.location.reload(true);
        },
        error: function (e) {
            notify(e.responseText, 'error');
            return false;
        },
        complete: function () {
            preloader();
        }
    });
}

function systemicValueChangeHandler(checkbox) {

    let isEditModalActive = $('#edit-condition-modal').hasClass('show'),
        reportParameterId = $(checkbox).parents('.report-step-3-item').find('#SystemReportParameterId').val();

    //condition for edit modal
    if (isEditModalActive)
        reportParameterId = $(checkbox).parents('.modal-body').find('#SystemReportParameterId').val();

    if ($(checkbox).is(":checked")) {
        let appendArea = $(checkbox).parents('.col-auto').next();
        $.ajax({
            type: 'Post',
            url: '/Report/GetReportDataParameterSystemicValueByParameterId',
            data: {
                'reportParameterId': reportParameterId
            },
            dataType: 'json',
            beforeSend: function () {
                blockUserAction();
            },
            success: function (r) {

                let options = '';
                $.each(r, (i, v) => {
                    options += `<option value="${v.Id}">${v.ValueTitle}</option>`;
                });

                let template = `
<label>${translate('Choose value')}</label>
<select name="SystemicValueId" class="form-control form-control-sm">${options}</select>
`;
                appendArea.html(template);

                $(checkbox).parents('.col-auto').append(`<div class="custom-control custom-switch mt-2">
        <input type="checkbox" class="custom-control-input" name="SystemicValueVisibility" value="false" onchange="systemicValueVisibilityChange(this)" id="value-visibility-${activeReportParameterCount}${isEditModalActive ? '-edit' : ''}">
        <label class="custom-control-label" for="value-visibility-${activeReportParameterCount}${isEditModalActive ? '-edit' : ''}">${translate('Value Visibility')}</label>
    </div>`);

            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                blockUserAction();
            }
        });
    }
    else {
        let appendArea = $(checkbox).parents('.report-step-3-item');

        //condition for edit modal
        if (isEditModalActive)
            appendArea = $(checkbox).parents('.modal-body');

        $.ajax({
            type: 'Post',
            url: '/Report/GetReportWizardParameterType',
            data: {
                'reportParameterId': reportParameterId
            },
            dataType: 'html',
            beforeSend: function () {
                blockUserAction();
            },
            success: function (r) {

                let template = $($.parseHTML(r)),
                    checkbox = template.find('#isSystemic');

                checkbox.next().attr('for', `isSystemic-${activeReportParameterCount}`);
                checkbox.attr('id', `isSystemic-${activeReportParameterCount}`);

                appendArea.find('#parameter-type').remove();
                appendArea.find('.col').remove();
                appendArea.find('.col-auto').remove();
                template.insertAfter(appendArea.find('.filter-op'));

                if (template.find('.date-picker').length > 0)
                    initializeDateTimePicker(DateTimePickerType.nullableDate, '.date-picker', false);

            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                blockUserAction();
            }
        });
    }
}

function systemicValueVisibilityChange(checkbox) {
    $(checkbox).val($(checkbox).is(':checked'));
}

function stepRemoveButtonHandler() {
    let items = $('.report-step-3-item');
    for (var i = 0; i < items.length; i++) {
        if (i > 0) {
            let item = $(items[i]);
            item.prepend(`<div class="report-step-3-remove" onclick="removeStepItem(this)"><span class="fa fa-times"></span></div>`);
        }
    }
}

function removeStepItem(btn) {
    $(btn).parent().fadeOut(250, () => { $(btn).parent().remove(); });
}

function removeMinimizedParameter(btn) {

    let itemToDeleteId = $(btn).parents('.min-con-container').attr('id');
    $(btn).parents('.min-con-container').parent().fadeOut(200, () => {
        let paramAppendArea = $(btn).parents('.step-3').find('#parameters'),
            searchBtn = $(`${activeReportModalStr} #step-3-btn-container .search-button`);
        $(btn).parents('.min-con-container').parent().remove();

        if (paramAppendArea.find('> .col-auto').length == 0) {
            if (typeof (initialReportParameters) === 'undefined' || initialReportParameters.length <= 1) {
                paramAppendArea.prev().remove();
                paramAppendArea.next().remove();

                searchBtn.remove();
            }
        }

        sortMinimizedParameters();

        $(`${activeReportModalStr} .report-step-3-item #Sequence`).val(calculateSequence());

        if (typeof (initialReportParameters) !== 'undefined') {
            indexOfDeletedItem = -1;
            $.each(initialReportParameters, (i, v) => {
                if ($(v).find(`#${itemToDeleteId}`).length > 0)
                    indexOfDeletedItem = i;
            });
            initialReportParameters.splice(indexOfDeletedItem, 1);

            searchReportParameters('refresh');
            getParameterSearchResult();
        }
    });

    activeReportParameterCount--;
}

function editMinimizedParameter(btn) {
    let modal = $('#edit-condition-modal'),
        form = $(btn).parent().find('.d-none form');

    form.find('input').each(function () {
        if ($(this).attr('type') == 'checkbox') {
            if ($(this).is(':checked')) {
                $(this).attr('checked', true);
            }
        }
        else
            $(this).attr('value', $(this).val());
    });

    form.find('select').each(function (i, v) {
        let selectedValue = $(v).val();
        $(v).find('option').removeAttr('selected');
        $(v).find('option[value="' + selectedValue + '"]').attr('selected', 'selected');
    });

    //clone form into memory
    let copy = form.clone();

    copy.find('[id^="isSystemic"]').attr('id', `${copy.find('[id^="isSystemic"]').attr('id')}-edit`);
    copy.find('[for^="isSystemic"]').attr('for', `${copy.find('[for^="isSystemic"]').attr('for')}-edit`);

    copy.find('[id^="value-visibility"]').attr('id', `${copy.find('[id^="value-visibility"]').attr('id')}-edit`);
    copy.find('[for^="value-visibility"]').attr('for', `${copy.find('[for^="value-visibility"]').attr('for')}-edit`);

    modal.find('.modal-body').html(copy[0]);
    modal.find('.modal-dialog').addClass('modal-lg');
    modal.find('.modal-title').text(translate('Edit report parameter'));
    modal.find('.modal-footer .btn-primary').attr('onclick', `saveEditMinimizedParameter('${$(btn).parents('.min-con-container').attr('id')}')`);
    modal.modal('show');

    if (activeReportModalStr == '#edit-modal' && modal.find('.date-picker').length > 0)
        initializeDateTimePicker(DateTimePickerType.nullableDate, modal.find('.date-picker'), false);
}

function saveEditMinimizedParameter(id) {
    let isNumberRegex = /^[0-9]+$/,
        modal = $('#edit-condition-modal'),
        form = modal.find('.modal-body form'),
        maximumColumn = $(`${activeReportModalStr} #MaximumParameterDisplayColumn`);

    maximumColumn = $(`${activeReportModalStr} #MaximumParameterDisplayColumn`);
    if (maximumColumn.length > 0) {
        let column = form.find('#Column').val(),
            row = form.find('#Row').val();
        if (row == '' || !row.match(isNumberRegex)) {
            notify(translate('Please enter a number on the row.'), 'error');
            return false;
        }

        if (column == '' || !column.match(isNumberRegex)) {
            notify(translate('Please enter a number on the column.'), 'error');
            return false;
        }

        let max = maximumColumn.val();
        if (parseInt(column) > parseInt(max)) {
            notify(translate('The inserted column is larger than the maximum number of inserted columns.'), 'error');
            return false;
        }

        let currentRowColumns = [];
        $.each($(`${activeReportModalStr} #step-3 #parameters > div`), (i, v) => {
            if ($(v).find(`#${id}`).length == 0)
                currentRowColumns.push({ 'r': $(v).find('#Row').val(), 'c': $(v).find('#Column').val() });
        });

        if (currentRowColumns.findIndex(a => a.r == row && a.c == column) > -1) {
            notify(translate('Your selected row and column have already been inserted.'), 'error');
            return false;
        }
    }

    form.find('input').each(function () {
        if ($(this).attr('type') == 'checkbox') {
            if ($(this).is(':checked')) {
                $(this).attr('checked', true);
            }
        }
        else
            $(this).attr('value', $(this).val());
    });

    form.find('select').each(function (i, v) {
        let selectedValue = $(v).val();
        $(v).find('option').removeAttr('selected');
        $(v).find('option[value="' + selectedValue + '"]').attr('selected', 'selected');
    });

    //clone form into memory
    let copy = form.clone(),
        data = new ReportParameterModel(copy.find('#Sequence').val(), copy.find('#SystemReportParameterId').val(), copy.find('#FilterColumn').val(), copy.find('#FilterOperator').val(), copy.find('input[name=IsSystemic]').is(':checked'), copy.find('#DefaultValue').val(), copy.find('#parameter-type').val(),
            copy.find('#Row').length == 0 ? '' : copy.find('#Row').val(), copy.find('#Column').length == 0 ? '' : copy.find('#Column').val(), copy.find('#LookupPlaceholder').length == 0 ? '' : copy.find('#LookupPlaceholder').val()),
        minimizedParameter = makeMinimizedReportParameter(`<form>${copy.html()}</form>`, data, copy.find('#SystemReportParameterId').next().next().val())

    //validation
    let validationResult = validateStepThreeItem(data);

    if (validationResult.status == 'error') {
        notify(validationResult.message, validationResult.status);
        return false;
    }

    //replacing new minimized condition with old one
    $(`#${id}`).parent().replaceWith(minimizedParameter);

    sortMinimizedParameters();

    $(`${activeReportModalStr} .report-step-3-item #Sequence`).val(calculateSequence());

    if (typeof (initialReportParameters) !== 'undefined') {
        indexOfEditedItem = -1;
        $.each(initialReportParameters, (i, v) => {
            if ($(v).find(`#${id}`).length > 0)
                indexOfEditedItem = i;
        });
        initialReportParameters[indexOfEditedItem] = $(minimizedParameter)[0];

        searchReportParameters('refresh');
        getParameterSearchResult();
    }

    modal.modal('hide');
}

function searchReportParameters(mode) {
    let searchBtn = $(`${activeReportModalStr} #step-3-btn-container .search-button`);
    if (mode == 'close') {

        $(`${activeReportModalStr} #search-container`).fadeOut(250, () => { $(`${activeReportModalStr} #search-container`).remove(); });
        searchBtn.find('button').attr('onclick', `searchReportParameters('open')`).text(translate('Search'));

        $(`${activeReportModalStr} #parameters`).html(initialReportParameters);
        return true;

    } else if (mode == 'open') {

        searchBtn.find('button').text(translate('Close Search'));
        searchBtn.find('button').attr('onclick', `searchReportParameters('close')`);
        let paramList = $(`${activeReportModalStr} #parameters > div`);
        initialReportParameters = paramList;

    }

    let columns = [], parameterTitles = [], parameterTypes = [], operators = [];

    $.each(initialReportParameters, (i, v) => {
        let dataDiv = $(v).find('.min-con-container'),
            column = dataDiv.data('column'),
            parameterTitle = dataDiv.data('parameter-title'),
            parameterType = dataDiv.data('parameter-type'),
            operator = dataDiv.data('operator');

        if (columns.findIndex(a => a == column) == -1)
            columns.push(column);

        if (parameterTitles.findIndex(a => a == parameterTitle) == -1)
            parameterTitles.push(parameterTitle);

        if (parameterTypes.findIndex(a => a == parameterType) == -1)
            parameterTypes.push(parameterType);

        if (operators.findIndex(a => a == operator) == -1)
            operators.push(operator);
    });

    let columnOptions = '', operatorOptions = '', parameterTitleOptions = '', parameterTypeOptions = '';

    if (mode == 'refresh') {

        let currentColumn = $($(`${activeReportModalStr} #search-container select`)[0]).val();
        $.each(columns, (i, v) => { columnOptions += `<option value="${v}" ${currentColumn == v ? 'selected="selected"' : ''}>${v}</option>` });

        let currentOperator = $($(`${activeReportModalStr} #search-container select`)[1]).val();
        $.each(operators, (i, v) => { operatorOptions += `<option value="${v}" ${currentOperator == v ? 'selected="selected"' : ''}>${getFilterOperatorName(parseInt(v))}</option>` });

        let currentParameterTitle = $($(`${activeReportModalStr} #search-container select`)[2]).val();
        $.each(parameterTitles, (i, v) => { parameterTitleOptions += `<option value="${v}" ${currentParameterTitle == v ? 'selected="selected"' : ''}>${v}</option>` });

        let currentParameterType = $($(`${activeReportModalStr} #search-container select`)[3]).val();
        $.each(parameterTypes, (i, v) => { parameterTypeOptions += `<option value="${v}" ${currentParameterType == v ? 'selected="selected"' : ''}>${v}</option>` });

    } else {

        $.each(columns, (i, v) => { columnOptions += `<option value="${v}">${v}</option>` });
        $.each(operators, (i, v) => { operatorOptions += `<option value="${v}">${getFilterOperatorName(parseInt(v))}</option>` });
        $.each(parameterTitles, (i, v) => { parameterTitleOptions += `<option value="${v}">${v}</option>` });
        $.each(parameterTypes, (i, v) => { parameterTypeOptions += `<option value="${v}">${v}</option>` });

    }

    let searchTemplate = `<div id="search-container" style="position: absolute; width:100%; height:100%; top:0; right:0; background: #fff; border-radius:5px">
            <div style="display: flex; justify-content: center; align-content: center; gap: 10px 15px; flex-wrap: wrap; height: 100%">
                <div class="w-100"><h5 class="m-0 text-center">${translate('Search Parameters')}</h5></div>
                <div style="width: calc(50% - 30px)">
                    <label class="m-0">${translate('Column')}</label>
                    <select class="form-control form-control-sm" onchange="getParameterSearchResult()">
                        <option value="all">${translate('All')}</option> ${columnOptions}
                    </select>
                </div>
                <div style="width: calc(50% - 30px)">
                    <label class="m-0">${translate('Operator')}</label>
                    <select class="form-control form-control-sm" onchange="getParameterSearchResult()">
                        <option value="all">${translate('All')}</option> ${operatorOptions}
                    </select>
                </div>
                <div style="width: calc(50% - 30px)">
                    <label class="m-0">${translate('Parameter Title')}</label>
                    <select class="form-control form-control-sm" onchange="getParameterSearchResult()">
                        <option value="all">${translate('All')}</option> ${parameterTitleOptions}
                    </select>
                </div>
                <div style="width: calc(50% - 30px)">
                    <label class="m-0">${translate('Parameter Type')}</label>
                    <select class="form-control form-control-sm" onchange="getParameterSearchResult()">
                        <option value="all">${translate('All')}</option> ${parameterTypeOptions}
                    </select>
                </div>
            </div>
        </div>`;

    let searchContainer = $(`${activeReportModalStr} #search-container`);
    if (initialReportParameters.length > 0) {
        if (searchContainer.length == 0)
            $(`${activeReportModalStr} .report-step-3-item`).append(searchTemplate);
        else
            searchContainer.replaceWith(searchTemplate);
    } else {
        searchContainer.fadeOut(250, () => {
            searchContainer.remove();
        });
    }
}

function getParameterSearchResult() {
    if (typeof (initialReportParameters) == 'undefined')
        return false;

    let parameters = initialReportParameters.find('.min-con-container'),
        selectTags = $(`${activeReportModalStr} #search-container select`);

    if (selectTags.length > 0) {

        let columnSelect = $(selectTags[0]),
            operatorSelect = $(selectTags[1]),
            paramTitleSelect = $(selectTags[2]),
            paramTypeSelect = $(selectTags[3]);

        if (columnSelect.val() != 'all') {
            parameters = parameters.filter(function (index) {
                return $(this).data('column') == columnSelect.val();
            });
        }

        if (operatorSelect.val() != 'all') {
            parameters = parameters.filter(function (index) {
                return $(this).data('operator') == operatorSelect.val();
            });
        }

        if (paramTitleSelect.val() != 'all') {
            parameters = parameters.filter(function (index) {
                return $(this).data('parameter-title') == paramTitleSelect.val();
            });
        }

        if (paramTypeSelect.val() != 'all') {
            parameters = parameters.filter(function (index) {
                return $(this).data('parameter-type') == paramTypeSelect.val();
            });
        }

        let params = '';
        $.each(parameters, (i, v) => {
            params += `<div class="col-auto form-group">${$(v)[0].outerHTML}</div>`;
        });

        $(`${activeReportModalStr} #parameters`).html(params);
    }
}

function getFilterOperatorName(op) {
    let filterOpName = '';
    switch (op) {
        case ReportFilterOperator.Contains:
            filterOpName = translate('Contains');
            break;
        case ReportFilterOperator.EndsWith:
            filterOpName = translate('Ends With');
            break;
        case ReportFilterOperator.Equals:
            filterOpName = '(=)';
            break;
        case ReportFilterOperator.GreaterThan:
            filterOpName = '(>)';
            break;
        case ReportFilterOperator.GreaterThanOrEqual:
            filterOpName = '(>=)';
            break;
        case ReportFilterOperator.LessThan:
            filterOpName = '(<)';
            break;
        case ReportFilterOperator.LessThanOrEqual:
            filterOpName = '(<=)';
            break;
        case ReportFilterOperator.StartsWith:
            filterOpName = translate('Starts With');
            break;
        default:
            break;
    }
    return filterOpName;
}

function organizeFilterColumnsAndOptions(filterColumnOptions, filterOperatorOptions, parameterType) {
    filterColumnOptions.removeClass('d-none').addClass('d-block');
    filterOperatorOptions.removeClass('d-none').addClass('d-block');
    switch (parameterType) {
        case 'Lookup':
            filterColumnOptions.filter(function (index) {
                return $(this).data('col-type') !== 'Int64';
            }).removeClass('d-block').addClass('d-none');

            filterOperatorOptions.filter(function (index) {
                let value = $(this).val();
                if (value != '3')
                    return $(this);
            }).removeClass('d-block').addClass('d-none');
            break;
        case 'Textbox':
            filterColumnOptions.filter(function (index) {
                return $(this).data('col-type') !== 'String';
            }).removeClass('d-block').addClass('d-none');
            break;
        case 'Datepicker':
            filterColumnOptions.filter(function (index) {
                return $(this).data('col-type') !== 'DateTime';
            }).removeClass('d-block').addClass('d-none');

            filterOperatorOptions.filter(function (index) {
                let value = $(this).val();
                if (value == '0' || value == '1' || value == '2')
                    return $(this);
            }).removeClass('d-block').addClass('d-none');
            break;
        case 'Numberbox':
            filterColumnOptions.filter(function (index) {
                return $(this).data('col-type') !== 'Int32' && $(this).data('col-type') !== 'Int16';
            }).removeClass('d-block').addClass('d-none');

            filterOperatorOptions.filter(function (index) {
                let value = $(this).val();
                if (value == '0' || value == '1' || value == '2')
                    return $(this);
            }).removeClass('d-block').addClass('d-none');
            break;
        case 'List':
            filterColumnOptions.filter(function (index) {
                return $(this).data('col-type') !== 'Int32' && $(this).data('col-type') !== 'Int16';
            }).removeClass('d-block').addClass('d-none');
            break;
        default:
            break;
    }
}

//data is ReportParameterModel
function makeMinimizedReportParameter(formTemplate, data, parameterTitle) {

    return `<div class="col-auto form-group">
                <div class="min-con-container" id="parameter-${Date.now()}" data-row-id="${data.RowId}"
                                        data-column="${data.FilterColumn}" data-parameter-title="${parameterTitle}" data-parameter-type="${data.ParameterType}" data-operator="${data.FilterOperator}" data-sequence="${data.Sequence}" >
                                            <div class="minimized-condition">
                                                <div class="d-none">${formTemplate}</div>
                                                <span class="condition-title">#${data.Sequence} - ${parameterTitle} (${data.FilterColumn} ${getFilterOperatorName(parseInt(data.FilterOperator))})</span>
                                                <span class="fa fa-times" title="Remove" onclick="removeMinimizedParameter(this)"></span>
                                                <span class="fa fa-pencil" title="Edit" onclick="editMinimizedParameter(this)"></span>
                                            </div>
                                        </div>
            </div>`;
}

function systemReportParameterIdChangeHandler(reportParameterId, itemContainer) {

    let appendArea = itemContainer.find('.filter-op'),
        filterColumnOptions = itemContainer.find('select[name=FilterColumn] option'),
        filterOperatorOptions = itemContainer.find('select[name=FilterOperator] option');

    $.ajax({
        type: 'Post',
        url: '/Report/GetReportWizardParameterType',
        data: {
            'reportParameterId': reportParameterId
        },
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {

            let template = $($.parseHTML(r)),
                checkbox = template.find('#isSystemic');

            checkbox.next().attr('for', `isSystemic-${activeReportParameterCount}`);
            checkbox.attr('id', `isSystemic-${activeReportParameterCount}`);

            if (appendArea.next().attr('id') == 'parameter-type') {

                let lastParameterType = appendArea.next().val();
                if (lastParameterType == 'Lookup' && appendArea.next().next().next().hasClass('lookup-default-value'))
                    appendArea.next().next().next().remove();

                if (lastParameterType != 'Lookup' && !appendArea.next().next().next().hasClass('col-12'))
                    appendArea.next().next().next().remove();

                appendArea.next().next().replaceWith(template);
                appendArea.next().remove();
            }
            else
                template.insertAfter(appendArea);

            if (template.find('.date-picker').length > 0)
                initializeDateTimePicker(DateTimePickerType.nullableDate, '.date-picker', false);

            //filtering filter column select options based on selected parameter type
            let paramType = itemContainer.find('#parameter-type').val();

            organizeFilterColumnsAndOptions(filterColumnOptions, filterOperatorOptions, paramType);

            //set all options selected attribute to false
            filterColumnOptions.attr('selected', false);
            filterOperatorOptions.attr('selected', false);
            //set first visible option selected attribute to true
            $(itemContainer.find('select[name=FilterColumn]').find('option.d-block')[0]).attr('selected', true);
            $(itemContainer.find('select[name=Filteroperator]').find('option.d-block')[0]).attr('selected', true);
            //select first item and set to select value with it
            $(itemContainer.find('select[name=FilterColumn]'))
                .val($(itemContainer.find('select[name=FilterColumn]').find('option.d-block')[0]).attr('value'));
            $(itemContainer.find('select[name=FilterOperator]'))
                .val($(itemContainer.find('select[name=FilterOperator]').find('option.d-block')[0]).attr('value'));

            //change FilterColumnType value
            $(itemContainer.find('input[name=FilterColumnType]').val($(itemContainer.find('select[name=FilterColumn] option:selected')).data('col-type')));

        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}

function selectedParameterLookupChangeHandler(t) {
    setTimeout(() => {
        let lookupName = $(t).next().next().val(),
            template = `
<div class="form-group col-12 lookup-default-value">
    <label>${translate('Default value')}</label>
    <div class="input-group">
                <input id="DefaultValue" name="DefaultValue" type="hidden" />
                <div class="input-group-prepend" onclick="globalLookup('${lookupName}', $(this).next(), $(this).prev())">
                    <div class="input-group-text"><i class="fa fa-search"></i></div>
                </div>
                <input type="text" class="form-control form-control-sm" readonly>
            </div>
</div>
`;
        $(t).val(`${lookupName}**${$(t).val()}`);

        if ($(t).parent().parent().next().hasClass('lookup-default-value'))
            $(t).parent().parent().next().replaceWith(template);
        else
            $(template).insertAfter($(t).parent().parent());

    }, 200);
}

function copyReport(id) {
    const copyModal = '#copy-modal';
    $(`${copyModal} input[name="id"]`).val(id);
    $(copyModal).modal('show');
}

function submitCopyReport() {
    $('#copy-modal form').submit();
}

function manualColumnArrangeChangeHandler(checkbox) {

    if ($(checkbox).is(':checked')) {
        if ($(checkbox).parent().parent().parent().find('#MaximumParameterDisplayColumn').length == 0)
            $(checkbox).parent().parent().parent().append(`
                                            <div class="col">
                                                <div class="input-group mb-2">
                                                    <div class="input-group-prepend">
                                                        <div class="input-group-text">${translate('Viewer Maximum Column')}</div>
                                                    </div>
                                                    <select class="form-control" id="MaximumParameterDisplayColumn" name="MaximumParameterDisplayColumn"
                                                            data-last-value="2" data-last-selected="2" onchange="maxColumnChangeHandler(this)">
                                                        <option value="2">2</option>
                                                        <option value="3">3</option>
                                                        <option value="4">4</option>
                                                        <option value="6">6</option>
                                                    </select>
                                                </div>
                                            </div>
        `);

        if ($(`${activeReportModalStr} #step-3 #parameters .min-con-container`).length > 0) {
            setDefaultRowAndColumn();
        }

    } else {

        if ($(`${activeReportModalStr} #step-3 #parameters .min-con-container`).length > 0 || activeReportModalStr == '#edit-modal') {
            makePromptModalForArrange('manualColumnArrangeConfirm');

            $('#prompt-modal').modal('show');
            $(checkbox).prop('checked', true);
        } else {
            $(checkbox).parent().parent().next().remove();
        }

    }
}

function maxColumnChangeHandler(select) {
    $(select).data('last-selected', $(select).val());
    if ($(`${activeReportModalStr} #step-3 #parameters .min-con-container`).length > 0 || activeReportModalStr == '#edit-modal') {
        makePromptModalForArrange('maxColumnChangeConfirm');
        $('#prompt-modal').modal('show');
        $(select).val($(select).data('last-value'));
    }
}

function maxColumnChangeConfirm() {
    let select = $(`${activeReportModalStr} #MaximumParameterDisplayColumn`);
    select.val(select.data('last-selected'));
    select.data('last-value', select.data('last-selected'));
    $('#prompt-modal').modal('hide');
    setDefaultRowAndColumn();
}

function setDefaultRowAndColumn() {

    $.each($(`${activeReportModalStr} #step-3 #parameters .min-con-container form`), (index, item) => {

        index += 1;
        let maxCol = parseInt($(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val()),
            row = Math.ceil(index / maxCol),
            col = index - ((row - 1) * maxCol);

        $(item).find('.row-number').remove();
        $(item).find('.column').remove();

        $(item).find('> div').append(`
            ${activeReportModalStr == '#edit-modal' ? '<div class="col-12"></div>' : ''}
            <div class="form-group col-md-6 row-number">
                <label>${translate('Row Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Row" name="Row" type="number" value="${row}" min="1" />
            </div>
            <div class="form-group col-md-6 column">
                <label>${translate('Column Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Column" name="Column" type="number" value="${col}" min="1" max="${maxCol}" />
            </div>
`);
    });

}

function makePromptModalForArrange(confirmFunction) {
    if ($('#modal-section #prompt-modal').length == 0) {
        $('#modal-section').append(`
    <div class="modal fade" id="prompt-modal" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-body">
                    <h4>${translate('The parameters you added in the third step will lose their rows and columns. Are you sure?')}</h4>
                </div>
                <div class="modal-footer">
                    <button class="btn btn-secondary" type="button" data-dismiss="modal">${translate('No')}</button>
                    <button class="btn btn-primary" type="button" onclick="${confirmFunction}()">${translate('Yes')}</button>
                </div>
            </div>
        </div>
    </div>`);
    } else
        $('#modal-section #prompt-modal .btn-primary').attr('onclick', `${confirmFunction}()`);
}

function manualColumnArrangeConfirm() {
    let checkbox = $(`${activeReportModalStr} #arrange${activeReportModalStr == '#edit-modal' ? '-edit' : ''}`);
    checkbox.prop('checked', false);
    checkbox.parent().parent().next().remove();
    $('#prompt-modal').modal('hide');
}

function getStep3ItemTemplateWithRowAndColumn() {
    let template = reportParameterLookupTemplate;

    if ($(`${activeReportModalStr} #MaximumParameterDisplayColumn`).length > 0) {
        let htmlTemplate = $($.parseHTML(template));
        htmlTemplate.find('.report-step-3-item > div').append(`
            <div class="col-12"></div>
            <div class="form-group col-md-6 row-number">
                <label>${translate('Row Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Row" name="Row" type="number" min="1" />
            </div>
            <div class="form-group col-md-6 column">
                <label>${translate('Column Number In Viewer')}</label>
                <input class="form-control form-control-sm" id="Column" name="Column" type="number" min="1" max="${$(`${activeReportModalStr} #MaximumParameterDisplayColumn`).val()}" />
            </div>
                    `);
        template = htmlTemplate[0].outerHTML;
    }
    return template;
}

function filterColumnChangeHandler(select) {
    let columnType = $(select).find('option:selected').data('col-type');
    $(select).next().val(columnType);
}

$(document).on('change', '#edit-condition-modal input[name=SystemReportParameterId]', function () {

    let reportParameterId = $(this).val(),
        itemContainer = $(this).parents('.modal-body');

    systemReportParameterIdChangeHandler(reportParameterId, itemContainer);
});

$(document).on('change', '.step-3 input[name=SystemReportParameterId]', function () {

    let reportParameterId = $(this).val(),
        itemContainer = $(this).parents('.report-step-3-item');

    systemReportParameterIdChangeHandler(reportParameterId, itemContainer);

    //selectedReportParameters = [];
    //$.each($(this).parents('.step-3').find('.report-parameter'), (i, v) => {
    //    selectedReportParameters.push(new ItemsModel('Id', 0, SystemModelPropertyRelationType.none, 'eq', `${$(v).find('input[type=hidden]').val()}`, GlobalSearchConditionType.readOnly, 'long'));
    //});

});

$(document).on('submit', '.modal-dialog form', function (e) {
    if (e.delegateTarget.activeElement.localName != 'button')
        e.preventDefault();
});

$(document).on('change', '#SystemReportQueryDataId', function () {
    let newQueryDataId = parseInt($(this).val());

    //saving current parameters if exist
    if (currentQueryDataId > 0 && $(`${activeReportModalStr} #parameters`).length > 0
        && step3ParametersCache.findIndex(a => a.QueryDataId == currentQueryDataId && a.Modal == activeReportModalStr) > -1) {

        let currentData = step3ParametersCache.find(a => a.QueryDataId == currentQueryDataId && a.Modal == activeReportModalStr);
        currentData.ParametersTemplate = $(`${activeReportModalStr} #parameters`).html();
        currentData.ParametersCount = $(`${activeReportModalStr} #parameters > div`).length;

    } else if (currentQueryDataId > 0 && $(`${activeReportModalStr} #parameters`).length > 0
        && step3ParametersCache.findIndex(a => a.QueryDataId == currentQueryDataId && a.Modal == activeReportModalStr) == -1) {

        step3ParametersCache.push({
            'QueryDataId': currentQueryDataId,
            'StoredProcdureName': '',
            'Modal': activeReportModalStr,
            'ParametersTemplate': $(`${activeReportModalStr} #parameters`).html(),
            'ParametersCount': $(`${activeReportModalStr} #parameters > div`).length
        });
    }
    //

    if ($(`${activeReportModalStr} #parameters`).length > 0) {
        $(`${activeReportModalStr} #parameters`).html('');

        if ($(`${activeReportModalStr} #parameters`).prev('hr').length > 0) {
            $(`${activeReportModalStr} #parameters`).prev().remove();
            $(`${activeReportModalStr} #parameters`).next().remove();
        }

        if (step3ParametersCache.findIndex(a => a.QueryDataId == newQueryDataId && a.Modal == activeReportModalStr) > -1) {
            let currentData = step3ParametersCache.find(a => a.QueryDataId == newQueryDataId && a.Modal == activeReportModalStr);
            $(`${activeReportModalStr} #parameters`).html(currentData.ParametersTemplate);

            if (currentData.ParametersCount > 1) {
                $('<hr />').insertBefore($(`${activeReportModalStr} #parameters`));
                $('<hr class="mt-0" />').insertAfter($(`${activeReportModalStr} #parameters`));
            }

            activeReportParameterCount = currentData.ParametersCount;
        }
    }

    currentQueryDataId = newQueryDataId;

});

$(document).on('change', '#StoredProcedureName', function () {
    let newSpName = $(this).val();

    //saving current parameters if exist
    if (currentSpName != '' && $(`${activeReportModalStr} #parameters`).length > 0
        && step3ParametersCache.findIndex(a => a.StoredProcdureName == currentSpName && a.Modal == activeReportModalStr) > -1) {

        let currentData = step3ParametersCache.find(a => a.StoredProcdureName == currentSpName && a.Modal == activeReportModalStr);
        currentData.ParametersTemplate = $(`${activeReportModalStr} #parameters`).html();
        currentData.ParametersCount = $(`${activeReportModalStr} #parameters > div`).length;

    } else if (currentSpName != '' && $(`${activeReportModalStr} #parameters`).length > 0
        && step3ParametersCache.findIndex(a => a.StoredProcdureName == currentSpName && a.Modal == activeReportModalStr) == -1) {

        step3ParametersCache.push({
            'QueryDataId': -1,
            'StoredProcdureName': currentSpName,
            'Modal': activeReportModalStr,
            'ParametersTemplate': $(`${activeReportModalStr} #parameters`).html(),
            'ParametersCount': $(`${activeReportModalStr} #parameters > div`).length
        });
    }
    //

    if ($(`${activeReportModalStr} #parameters`).length > 0) {
        $(`${activeReportModalStr} #parameters`).html('');

        if ($(`${activeReportModalStr} #parameters`).prev('hr').length > 0) {
            $(`${activeReportModalStr} #parameters`).prev().remove();
            $(`${activeReportModalStr} #parameters`).next().remove();
        }

        if (step3ParametersCache.findIndex(a => a.StoredProcdureName == newSpName && a.Modal == activeReportModalStr) > -1) {
            let currentData = step3ParametersCache.find(a => a.StoredProcdureName == newSpName && a.Modal == activeReportModalStr);
            $(`${activeReportModalStr} #parameters`).html(currentData.ParametersTemplate);

            if (currentData.ParametersCount > 1) {
                $('<hr />').insertBefore($(`${activeReportModalStr} #parameters`));
                $('<hr class="mt-0" />').insertAfter($(`${activeReportModalStr} #parameters`));
            }

            activeReportParameterCount = currentData.ParametersCount;
        }
    }

    currentSpName = newSpName;

});