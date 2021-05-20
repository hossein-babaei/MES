function getEdit(t) {
    var rowId = $(t).data('rowid');
    $('#edit-form input[name="rowId"]').val(rowId);
    $('#edit-modal').modal('show');
}