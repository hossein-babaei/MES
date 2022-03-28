function getEdit(rowId) {
    $('#edit-form input[name="rowId"]').val(rowId);
    $('#edit-modal').modal('show');
}