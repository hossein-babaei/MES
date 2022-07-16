let selectedReportParameters = [],
    selectedQueryDataProperties = [],
    reportParameterLookupTemplate = `
<div class="col-12">
    <div class="report-step-3-item">
        <div class="row">
            <div class="form-group col-12 report-parameter">
                <label>${translate('Report parameter')}</label>
                <div class="input-group mb-2">
                    <input name="SystemReportParameterId[]" type="hidden" />
                    <div class="input-group-prepend" onclick="callreportParameterLookup($(this).next(), $(this).prev())">
                        <div class="input-group-text"><i class="fa fa-search"></i></div>
                    </div>
                    <input type="text" class="form-control" readonly>
                </div>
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

        let template = reportParameterLookupTemplate.substr(0, reportParameterLookupTemplate.indexOf('<label>')) +
            reportParameterLookupTemplate.substr(reportParameterLookupTemplate.indexOf('</label>') + 8, reportParameterLookupTemplate.length);

        if (template.indexOf('<label>') > -1)
            template = template.substr(0, template.indexOf('<label>')) + template.substr(template.indexOf('</label>') + 8, template.length);

        $('.step-3 > div').append(template);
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
                form.find('.step-3').show();

                if (selectedQueryDataProperties == []) {
                    $.ajax({
                        type: 'Post',
                        url: '/Report/GetQueryProperties',
                        data: {
                            'reportQueryDataId': form.find('#SystemReportQueryDataId').val()
                        },
                        dataType: 'json',
                        beforeSend: function () {
                            blockUserAction();
                        },
                        success: function (r) {
                            selectedQueryDataProperties.push(r);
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
<select class="form-control">${options}</select>
`;
                appendArea.html(template);

                $(checkbox).parents('.col-auto').append(`<div class="custom-control custom-switch mt-2">
        <input type="checkbox" class="custom-control-input" name="ValueVisibility" id="isSystemic">
        <label class="custom-control-label" for="isSystemic">${translate('Value Visibility')}</label>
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
        let appendArea = $(checkbox).parents('.report-step-3-item').find('.row');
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

                appendArea.find('.col').remove();
                appendArea.find('.col-auto').remove();
                $(r).insertAfter(appendArea.find('.report-parameter'));

                if (r.indexOf('date-picker') > -1)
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
        appendArea = $(this).parents('.report-parameter');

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

            if (appendArea.next().hasClass('col-auto')) {
                appendArea.next().next().remove();
                appendArea.next().replaceWith(r);
            }
            else
                $(r).insertAfter(appendArea);

            if (r.indexOf('date-picker') > -1)
                initializeDateTimePicker(DateTimePickerType.date, '.date-picker');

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