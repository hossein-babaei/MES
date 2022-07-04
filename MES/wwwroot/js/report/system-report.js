function createReport(step) {
    let form = $('#create-modal form'),
        progress = $('#create-modal .progress'),
        prevBtn = $('#create-modal .modal-footer .btn-secondary'),
        nextBtn = $('#create-modal .modal-footer .btn-primary');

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
            prevBtn.replaceWith(`<button class="btn btn-secondary" type="button" onclick="createReport(1)">${translate('Back')}</button>`);
            nextBtn.replaceWith(`<button class="btn btn-primary submit-btn" type="button" onclick="createReport(3)">${translate('Next')}</button>`);

            progress.prev().text(translate('Step 2'));
            progress.find('.two').show();
            progress.find('.three').hide();

            form.find('> div').not('.step-2').hide();
            if (form.find('.step-2').length == 0) {
                form.append(`
<div class="step-2">
    <div class="row d-flex align-items-end">
        <div class="form-group col-12">
            <label>${translate('Choose database connection')}</label>
            <div class="input-group mb-2">
                <input name="SystemReportConnectionId" type="hidden" />
                <div class="input-group-prepend" onclick="globalLookup('SystemReportConnectionSearchModel', $(this).next(), $(this).prev())">
                    <div class="input-group-text"><i class="fa fa-search"></i></div>
                </div>
                <input type="text" class="form-control">
             </div>
        </div>
        <div class="form-group col-12">
            <label>${translate('Choose query data')}</label>
            <div class="input-group mb-2">
                <input name="SystemReportQueryDataId" type="hidden" />
                <div class="input-group-prepend" onclick="globalLookup('SystemReportQueryDataSearchModel', $(this).next(), $(this).prev())">
                    <div class="input-group-text"><i class="fa fa-search"></i></div>
                </div>
                <input type="text" class="form-control">
             </div>
        </div>
    </div>
</div>`);
            }
            else
                form.find('.step-2').show();

            break;
        case 3:
            prevBtn.attr('onclick', 'createReport(2)');
            nextBtn.replaceWith(`<button class="btn btn-primary submit-btn" type="button" onclick="submitReport()">${translate('Submit')}</button>`);

            progress.prev().text(translate('Step 3'));
            progress.find('.three').show();

            form.find('> div').not('.step-3').hide();
            form.find('.step-3').show();
            break;
        default:
            $('#create-modal').modal('show');
            createReport(1);
            break;
    }
}