const form = $('#create-form');

function notEditable() {
    return false;
}

$('#form-submit-btn').click(function () {
    var userId = form.find('#UserId').val();

    if (userId == '' || userId == null) {
        $('#Users').focus();
        notify($('#no-user-selected-error').val(), 'error');
        return false;
    }


    var functionIdHiddenField = form.find('#FunctionIds');
    var functionIds = [];

    var treeList = $('#SystemFunctionTree').data('kendoTreeList');

    var rows = treeList.select();
    if (rows.length > 0) {

        rows.each(function (i, row) {
            var data = treeList.dataItem(row);
            var functionId = data.Id;
            if (functionId > 0) {
                functionIds.push(functionId);
            }
        });

        functionIdHiddenField.val(functionIds);

    } else {
        notify($('#no-function-selected-error').val(), 'error');
        return false;
    }

    form.submit();

});

$(document).ready(function () {
    $('.select2').select2(
        {
            width: '100%',
            theme: 'bootstrap'
        }
    );
});