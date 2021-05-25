const form = $('#edit-form');

function onAdditionalData() {
    return {
        text: $("#Users").val()
    };
}

function userSelect(e) {
    var DataItem = this.dataItem(e.item.index());
    const userId = DataItem.Id;
    form.find('#UserId').val(userId);
}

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

function onDataBound() {
    var treeList = $('#SystemFunctionTree').data('kendoTreeList');

    var items = treeList.items();
    items.each(function (index) {
        var dataItem = treeList.dataItem(this);
        if (dataItem.IsSelected == true) {
            this.className += ' selected';
        }
    })

    var tr = $('#SystemFunctionTree .k-grid-content tr.selected'); // The row
    console.log(tr);
    if (tr.length > 0) {
        $.each(tr, function (i, v) {
            treeList.select($(v));
        });
    }
}