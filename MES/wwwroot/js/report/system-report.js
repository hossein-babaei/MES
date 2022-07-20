let selectedReportParameters = [],
    selectedQueryDataProperties = [],
    activeConnectionId = 0,
    activeReportParameterCount = 1,
    reportParameterLookupTemplate = `
<div class="col-12">
    <div class="report-step-3-item">
        <div class="row d-flex align-items-center">
            <div class="form-group col-12 report-parameter">
                <label>${translate('Report parameter')}</label>
                <div class="input-group mb-2">
                    <input name="SystemReportParameterId[]" type="hidden" />
                    <div class="input-group-prepend" onclick="callreportParameterLookup($(this).next(), $(this).prev())">
                        <div class="input-group-text"><i class="fa fa-search"></i></div>
                    </div>
                    <input type="text" class="form-control form-control-sm" readonly>
                </div>
            </div>
            <div class="form-group col-md-8 filter-column">
                <label>${translate('Filter column')}</label>
                <select class="form-control form-control-sm" name="FilterColumn"></select>
            </div>
            <div class="form-group col-md-4 filter-op">
                <label>${translate('Filter operator')}</label>
                <select class="form-control form-control-sm" name="FilterOperator">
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
            <div class="col-12 add-button">
                <button class="btn btn-primary btn-sm" type="button" onclick="addNewReportParameter(this)">${translate('Add new')}</button>
            </div>
        </div>
    </div>
</div>
`;

async function callreportParameterLookup(placeHolderObj, hiddenInputObj) {
    await globalLookup('SystemReportParameterSearchModel', placeHolderObj, hiddenInputObj, selectedReportParameters);
}

function addNewReportParameter(btn) {
    let reportParameterInputs = $('.step-3 input[type=hidden]');
    if ($(reportParameterInputs[reportParameterInputs.length - 1]).val() != '') {
        $(btn).parent().remove();

        let template = reportParameterLookupTemplate;
        //let template = reportParameterLookupTemplate.substr(0, reportParameterLookupTemplate.indexOf('<label>')) +
        //    reportParameterLookupTemplate.substr(reportParameterLookupTemplate.indexOf('</label>') + 8, reportParameterLookupTemplate.length);

        //if (template.indexOf('<label>') > -1)
        //    template = template.substr(0, template.indexOf('<label>')) + template.substr(template.indexOf('</label>') + 8, template.length);

        let options = '';
        $.each(selectedQueryDataProperties.find(a => a.ConnectionId == activeConnectionId).Data, (i, v) => {
            options += `<option value="${v.Item1}" data-col-type="${v.Item2}">${v.Item1}</option>`;
        });

        template = template.substr(0, template.indexOf('name="FilterColumn"') + 20)
            + options +
            template.substr(template.indexOf('name="FilterColumn"') + 20, template.length - 1);

        $('.step-3 > div').append(template);

        activeReportParameterCount++;
    }
}

function createReport(step) {

    let form = $('#create-modal form'),
        progress = $('#create-modal .progress'),
        prevBtn = $('#create-modal .modal-footer .btn-secondary'),
        nextBtn = $('#create-modal .modal-footer .btn-primary');

    $.validator.setDefaults({ ignore: '' });
    switch (step) {
        case 1:

            prevBtn.replaceWith(`<button class="btn btn-secondary" type="button" data-dismiss="modal">${translate('Close')}</button>`);
            nextBtn.attr('onclick', 'createReport(2)');

            progress.prev().text(translate('Step 1'));
            progress.find('.progress-bar').not('.one').hide();

            form.find('> div').not('.step-1').hide();
            form.find('.step-1').show();
            break;
        case 2:

            $.validator.setDefaults({ ignore: ':hidden' });

            form.data('validator', null);
            $.validator.unobtrusive.parse(form);

            if (form.valid()) {

                //getting single connection info ready for user (pre selected)
                $.ajax({
                    type: 'Post',
                    url: '/Report/GetReportWizardSingleConnection',
                    data: { },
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


                $.validator.setDefaults({ ignore: '' });

                prevBtn.replaceWith(`<button class="btn btn-secondary" type="button" onclick="createReport(1)">${translate('Back')}</button>`);
                nextBtn.replaceWith(`<button class="btn btn-primary" type="button" onclick="createReport(3)">${translate('Next')}</button>`);

                progress.prev().text(translate('Step 2'));
                progress.find('.two').show();
                progress.find('.three').hide();

                form.find('> div').not('.step-2').hide();
                if (form.find('.step-2').length == 0) {
                    form.append($('#query-type-step-2').html());
                    form.find('.step-2 input').attr('value', null);
                }
                else
                    form.find('.step-2').show();

                form.data('validator', null);
                $.validator.unobtrusive.parse(form);
            }

            break;
        case 3:

            if (form.valid()) {
                prevBtn.attr('onclick', 'createReport(2)');
                nextBtn.replaceWith(`<button class="btn btn-primary" type="button" onclick="submitWizard(this)">${translate('Submit')}</button>`);

                progress.prev().text(translate('Step 3'));
                progress.find('.three').show();

                form.find('> div').not('.step-3').hide();

                if (form.find('.step-3').length == 0) {
                    form.append(`
<div class="step-3">
    <div class="row d-flex">
        ${reportParameterLookupTemplate}
    </div>
</div>`);

                    form.find('.step-3 input').attr('value', null);

                    form.data('validator', null);
                    $.validator.unobtrusive.parse(form);
                }

                activeConnectionId = form.find('#SystemReportConnectionId').val();
                if (selectedQueryDataProperties.findIndex(a => a.ConnectionId == activeConnectionId) == -1) {
                    $.ajax({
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
                            selectedQueryDataProperties.push({ 'ConnectionId': activeConnectionId, 'Data': r });
                            console.log(r);
                            let options = '';
                            $.each(r, (i, v) => {
                                options += `<option value="${v.Item1}" data-col-type="${v.Item2}">${v.Item1}</option>`;
                            });
                            form.find('.step-3 select[name=FilterColumn]').html(options);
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
                    $.each(selectedQueryDataProperties.find(a => a.ConnectionId == activeConnectionId).Data, (i, v) => {
                        options += `<option value="${v.Item1}" data-col-type="${v.Item2}">${v.Item1}</option>`;
                    });
                    form.find('.step-3 select[name=FilterColumn]').html(options);
                }

                form.find('.step-3').show();
            }
            break;
        default:
            $('#create-modal').modal('show');
            createReport(1);
            break;
    }
}

function submitWizard(submitBtn) {
    let formValid = false,
        form = $(submitBtn).parents('.modal-content').find('form');

    $.each(form.find('.step-3 .report-parameter'), (i, v) => {
        let idInput = $(v).find('input[type=hidden]');
        if (idInput.val() != '') {
            formValid = true;
            idInput.val(`${idInput.val()}-${$(v).next().find('input').val()}`);
        }
    });

    if (formValid)
        form.submit();
}

function systemicValueChangeHandler(checkbox) {

    const reportParameterId = $(checkbox).parents('.report-step-3-item').find('.report-parameter input[type=hidden]').val();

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
<select class="form-control form-control-sm">${options}</select>
`;
                appendArea.html(template);

                $(checkbox).parents('.col-auto').append(`<div class="custom-control custom-switch mt-2">
        <input type="checkbox" class="custom-control-input" name="ValueVisibility" id="value-visibility">
        <label class="custom-control-label" for="value-visibility">${translate('Value Visibility')}</label>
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
    else
    {
        let appendArea = $(checkbox).parents('.report-step-3-item');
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
                    initializeDateTimePicker(DateTimePickerType.date, '.date-picker');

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

$(document).on('change', '.step-3 input[type=hidden]', function () {

    const reportParameterId = $(this).val(),
        itemContainer = $(this).parents('.report-step-3-item'),
        appendArea = itemContainer.find('.filter-op'),
        filterColumnOptions = itemContainer.find('select[name=FilterColumn] option');

    selectedReportParameters = [];
    $.each($(this).parents('.step-3').find('.report-parameter'), (i, v) => {
        selectedReportParameters.push(new ItemsModel('Id', 0, SystemModelPropertyRelationType.none, 'eq', `${$(v).find('input[type=hidden]').val()}`, GlobalSearchConditionType.readOnly, 'long'));
    });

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
                appendArea.next().next().next().remove();
                appendArea.next().next().replaceWith(template.html());
                appendArea.next().remove();
            }
            else
                template.insertAfter(appendArea);

            if (template.find('.date-picker').length > 0)
                initializeDateTimePicker(DateTimePickerType.date, '.date-picker');

            //filtering filter column select options based on selected parameter type
            let paramType = itemContainer.find('#parameter-type').val();

            filterColumnOptions.removeClass('d-none').addClass('d-block');
            switch (paramType) {
                case 'Lookup':
                    filterColumnOptions.filter(function (index) {
                        return $(this).data('col-type') !== 'Int64';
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
                    break;
                case 'Numberbox':
                    filterColumnOptions.filter(function (index) {
                        return $(this).data('col-type') !== 'Int32' && $(this).data('col-type') !== 'Int16';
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

            //select first item and set to select value with it
            $(itemContainer.find('select[name=FilterColumn]'))
                .val($(itemContainer.find('select[name=FilterColumn]').find('option.d-block')[0]).attr('value'));

        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
});

$(document).on('submit', '.modal-dialog form', function (e) {
    if (e.delegateTarget.activeElement.localName != 'button')
        e.preventDefault();
});