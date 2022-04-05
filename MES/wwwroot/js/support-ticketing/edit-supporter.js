const form = $('#edit-form');

$('#form-submit-btn').click(function () {
    var userId = form.find('#UserId').val();

    if (userId == '' || userId == null) {
        $('#Users').focus();
        notify($('#no-user-selected-error').val(), 'error');
        return false;
    }

    var functionIdHiddenField = form.find('#FunctionIds');

    var treeList = $('#EditSupporterFunctionTree');
    var idList = [];
    var selectedFunctions = treeList.find('input[type=checkbox]:checked');
    if (selectedFunctions.length > 0) {

        $.each(selectedFunctions, (i, v) => {
            idList.push($(v).val());
        })

        let data = idList.join(',');
        functionIdHiddenField.val(data);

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